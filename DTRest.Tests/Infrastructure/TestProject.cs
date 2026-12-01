using System.Text.Json;
using System.Text.Json.Serialization;

namespace DTRest.Tests;

internal sealed class TestProject : IAsyncDisposable
{
    private const string Channels = "channels/";
    private const string Schedule = "app/schedule";
    private static readonly string[] ResourceRoutes = ["destinations", "sources", "presets"];
    private static readonly string[] SettingsRoutes = [Schedule, "app/conversion-config", "app/settings"];

    private readonly DirectTakeClient client;
    private readonly DirectTakeApi api;
    private readonly Dictionary<string, JsonElement> settings;
    private readonly int channelCount;

    private TestProject(DirectTakeClient client, DirectTakeApi api, Dictionary<string, JsonElement> settings, int channelCount)
    {
        this.client = client;
        this.api = api;
        this.settings = settings;
        this.channelCount = channelCount;
    }

    internal static async Task<TestProject> OpenAsync(DirectTakeClient client, DirectTakeApi api)
    {
        foreach (var route in ResourceRoutes)
        {
            var items = await ReadResourcesAsync(client, route);
            if (items.Length != 0)
                throw new InvalidOperationException($"The test project must start empty. GET {route} returned {items.Length} item(s).");
        }

        var channels = await client.GetAsync<TestChannel[]>(Channels);
        if (channels.Length == 0 || channels.Any(channel => channel.Active || channel.IsInSync ||
            channel.HasSource || channel.Destinations is { Length: > 0 }))
            throw new InvalidOperationException("Use an idle Direct Take project with unassigned channels and no sync group.");

        var settings = new Dictionary<string, JsonElement>();
        foreach (var route in SettingsRoutes)
        {
            var value = await client.GetAsync<JsonElement>(route);
            if (value.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException($"GET {route} did not return a settings object.");
            settings.Add(route, value);
        }
        if (!settings[Schedule].TryGetProperty("IsEnabled", out var enabled) || enabled.ValueKind != JsonValueKind.False)
            throw new InvalidOperationException("Disable scheduled recording on the dedicated instance before running tests.");

        return new TestProject(client, api, settings, channels.Length);
    }

    public async ValueTask DisposeAsync()
    {
        var failures = new List<Exception>();
        // Restore the disabled baseline schedule before touching recording state.
        var scheduleRestored = await AttemptAsync(() => RestoreAsync(Schedule));
        if (await AttemptAsync(StopRecordingsAsync) && scheduleRestored)
        {
            await AttemptAsync(async () =>
            {
                foreach (var channel in await client.GetAsync<TestChannel[]>(Channels))
                {
                    if (channel.IsInSync)
                        await api.DisableInSyncAsync(channel.Index);
                    foreach (var destination in channel.Destinations ?? [])
                        await api.DeleteDestinationFromChannelAsync(channel.Index, destination);
                    if (channel.HasSource)
                        await api.RemoveSourceFromChannelAsync(channel.Index);
                }
            });

            foreach (var route in ResourceRoutes)
            {
                await AttemptAsync(async () =>
                {
                    foreach (var index in (await ReadResourcesAsync(client, route)).Select(item => item.Index).OrderDescending())
                    {
                        (await client.SendAsync(HttpMethod.Delete, $"{route}/{index}")).EnsureSuccess();
                    }
                    if ((await ReadResourcesAsync(client, route)).Length != 0)
                        throw new InvalidDataException($"Cleanup left items in {route}.");
                });
            }

            await AttemptAsync(async () =>
            {
                if ((await client.GetAsync<TestChannel[]>(Channels)).Length != channelCount)
                    await api.SetGridSizeAsync(channelCount);
            });
        }

        foreach (var route in SettingsRoutes.Skip(1))
            await AttemptAsync(() => RestoreAsync(route));
        if (failures.Count > 0)
            throw new AggregateException("The Direct Take test project could not be restored.", failures);

        async Task<bool> AttemptAsync(Func<Task> action)
        {
            try
            {
                await action();
                return true;
            }
            catch (Exception error)
            {
                failures.Add(error);
                return false;
            }
        }
    }

    private async Task StopRecordingsAsync()
    {
        var channels = await client.GetAsync<TestChannel[]>(Channels);
        if (channels.Any(channel => channel.IsInSyncRec))
            await api.SyncRecStopAsync();
        foreach (var channel in (await client.GetAsync<TestChannel[]>(Channels)).Where(channel => channel.Active))
            await api.StopRecordAsync(channel.Index);

        await Eventually.UntilAsync(async cancellationToken =>
            (await client.GetAsync<TestChannel[]>(Channels, cancellationToken)).All(channel => !channel.Active),
            "Direct Take still reports an active recording during cleanup.");
    }

    private async Task RestoreAsync(string route)
    {
        var original = settings[route];
        var current = await client.GetAsync<JsonElement>(route);
        if (!JsonElement.DeepEquals(original, current))
            (await client.SendAsync(HttpMethod.Put, route, original)).EnsureSuccess();
    }

    private static Task<TestResource[]> ReadResourcesAsync(DirectTakeClient client, string route) =>
        client.GetAsync<TestResource[]>(route == "destinations" ? "destinations/" : route);

    private sealed record TestResource([property: JsonRequired] int Index);

    private sealed record TestChannel(
        [property: JsonRequired] int Index, string? SourceName, string[]? Destinations,
        [property: JsonRequired] bool IsRecording, bool IsRecordingPause, bool IsInSync, bool IsInSyncRec)
    {
        public bool Active => IsRecording || IsRecordingPause || IsInSyncRec;
        public bool HasSource => !string.IsNullOrEmpty(SourceName) && SourceName != "Not Specified";
    }
}
