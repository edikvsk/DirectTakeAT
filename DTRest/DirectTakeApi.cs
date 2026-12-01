using DTRest.Models;

namespace DTRest;

public sealed class DirectTakeApi(DirectTakeClient client)
{
    // Application
    public Task<string> GetAppStateAsync() =>
        client.GetTextAsync("app/state");

    public Task<string> GetConversionSettingsAsync() =>
        client.GetTextAsync("app/conversion-lists");

    public Task<string> SetConversionSettingsAsync(ConversionSettings convSettings) =>
        SendCommandAsync(HttpMethod.Put, "app/conversion-config", convSettings);

    public Task<string> GetConversionConfigAsync() =>
        client.GetTextAsync("app/conversion-config");

    public Task<string> GetPreferencesAsync() =>
        client.GetTextAsync("app/settings");

    public Task<string> UpdatePreferencesAsync(Preferences preferences) =>
        SendCommandAsync(HttpMethod.Put, "app/settings", preferences);

    public Task<string> StartProjectAsync() =>
        SendCommandAsync(HttpMethod.Put, "app/new");

    public Task<string> SaveProjectAsync(ProjectRequest project) =>
        SendCommandAsync(HttpMethod.Put, "app/save", project);

    public Task<string> LoadProjectAsync(ProjectRequest project) =>
        SendCommandAsync(HttpMethod.Put, "app/load", project);

    public Task<string> GetCurrentRecourcesAsync() =>
        client.GetTextAsync("app/resources");

    public Task<string> GetScheduleInfoAsync() =>
        client.GetTextAsync("app/schedule");

    public Task<string> SetScheduleParametersAsync(ScheduleRequest schedule) =>
        SendCommandAsync(HttpMethod.Put, "app/schedule", schedule);

    public Task<string> GetMessageStateAsync() =>
        client.GetTextAsync("app/dialog");

    public Task<string> TakeActionAsync() =>
        SendCommandAsync(HttpMethod.Put, "app/dialog/ok");

    public Task<string> GetAudioDevicesAsync() =>
        client.GetTextAsync("devices/audio");

    public Task<string> GetVideoDevicesAsync() =>
        client.GetTextAsync("devices/video");

    // Sources
    public Task<string> CreateNewSourceAsync(SourceRequest sourceRequest) =>
        SendCommandAsync(HttpMethod.Post, "sources", sourceRequest);

    public Task<string> CreateNDISourceAsync(NDISourceRequest ndiSourceRequest) =>
        SendCommandAsync(HttpMethod.Post, "sources", ndiSourceRequest);

    public Task<string> GetSourceAsync(int sourceIndex) =>
        client.GetTextAsync($"sources/{sourceIndex}");

    public Task<string> GetSourcesAsync() =>
        client.GetTextAsync("sources");

    public Task<string> UpdateSourceAsync(int sourceIndex, SourceRequest sourceRequest) =>
        SendCommandAsync(HttpMethod.Put, $"sources/{sourceIndex}", sourceRequest);

    public Task<string> RemoveSourceAsync(int sourceIndex) =>
        SendCommandAsync(HttpMethod.Delete, $"sources/{sourceIndex}");

    // Presets
    public Task<string> CreatePresetAsync(PresetRequest presetRequest) =>
        SendCommandAsync(HttpMethod.Post, "presets", presetRequest);

    public Task<string> UpdatePresetAsync(int presetIndex, PresetRequest presetRequest) =>
        SendCommandAsync(HttpMethod.Put, $"presets/{presetIndex}", presetRequest);

    public Task<string> GetPresetAsync(int presetIndex) =>
        client.GetTextAsync($"presets/{presetIndex}");

    public Task<string> GetPresetsAsync() =>
        client.GetTextAsync("presets");

    public Task<string> GetEncodingContainersAsync(int presetIndex) =>
        client.GetTextAsync($"presets/{presetIndex}/formats");

    public Task<string> GetVideoCodecsAsync(int presetIndex) =>
        client.GetTextAsync($"presets/{presetIndex}/videoCodecs");

    public Task<string> GetVideoCodecsResponceAsync(int presetIndex) =>
        SendCommandAsync(HttpMethod.Get, $"presets/{presetIndex}/videoCodecs");

    public Task<string> GetAudioCodecsAsync(int presetIndex) =>
        client.GetTextAsync($"presets/{presetIndex}/audioCodecs");

    public Task<string> GetAudioCodecsResponceAsync(int presetIndex) =>
        SendCommandAsync(HttpMethod.Get, $"presets/{presetIndex}/audioCodecs");

    public Task<string> GetTimecodesAsync(int presetIndex) =>
        client.GetTextAsync($"presets/{presetIndex}/timecodes");

    public Task<string> RemovePresetAsync(int presetIndex) =>
        SendCommandAsync(HttpMethod.Delete, $"presets/{presetIndex}");

    // Destinations
    public Task<string> CreateDestinationAsync(DestinationRequest destinationRequest) =>
        SendCommandAsync(HttpMethod.Post, "destinations", destinationRequest);

    public Task<string> UpdateDestAsync(int destIndex, DestinationRequest destinationRequest) =>
        SendCommandAsync(HttpMethod.Put, $"destinations/{destIndex}", destinationRequest);

    public Task<string> GetDestinationAsync(int destIndex) =>
        client.GetTextAsync($"destinations/{destIndex}");

    public Task<string> GetDestinationsAsync() =>
        client.GetTextAsync("destinations/");

    public Task<string> RemoveDestAsync(int destIndex) =>
        SendCommandAsync(HttpMethod.Delete, $"destinations/{destIndex}");

    // Channels and recording
    public Task<string> GetAllChannelsAsync() =>
        client.GetTextAsync("channels/");

    public Task<string> SetSourceForChannelAsync(int channelIndex, string sourceName) =>
        SendCommandAsync(HttpMethod.Put, $"channels/{channelIndex}/set-source/{Uri.EscapeDataString(sourceName)}");

    public Task<string> RemoveSourceFromChannelAsync(int channelIndex) =>
        SendCommandAsync(HttpMethod.Put, $"channels/{channelIndex}/unset-source/");

    public Task<string> GetChannelStatAsync(int channelIndex) =>
        client.GetTextAsync($"channels/{channelIndex}");

    public Task<string> SetGridSizeAsync(int index) =>
        SendCommandAsync(HttpMethod.Put, $"channels/count/{index}");

    public Task<string> GetPreviewAsync(int index) =>
        client.GetTextAsync($"channels/{index}/preview");

    public Task<string> SetDestToChannelAsync(int channelIndex, string destName) =>
        SendCommandAsync(HttpMethod.Put, $"channels/{channelIndex}/add-dest/{Uri.EscapeDataString(destName)}");

    public Task<string> DeleteDestinationFromChannelAsync(int channelIndex, string destName) =>
        SendCommandAsync(HttpMethod.Put, $"channels/{channelIndex}/delete-dest/{Uri.EscapeDataString(destName)}");

    public Task<string> StartRecordAsync(int sourceIndex) =>
        SendCommandAsync(HttpMethod.Put, $"channels/{sourceIndex}/rec-start");

    public Task<string> PauseRecordAsync(int channelIndex) =>
        SendCommandAsync(HttpMethod.Put, $"channels/{channelIndex}/rec-pause");

    public Task<string> StopRecordAsync(int sourceIndex) =>
        SendCommandAsync(HttpMethod.Put, $"channels/{sourceIndex}/rec-stop");

    public Task<string> EnableInSyncAsync(int channel_index) =>
        SendCommandAsync(HttpMethod.Put, $"channels/{channel_index}/sync-on");

    public Task<string> DisableInSyncAsync(int channelIndex) =>
        SendCommandAsync(HttpMethod.Put, $"channels/{channelIndex}/sync-off");

    public Task<string> SyncRecStartAsync() =>
        SendCommandAsync(HttpMethod.Put, "channels/sync-rec-start");

    public Task<string> SyncRecPauseAsync() =>
        SendCommandAsync(HttpMethod.Put, "channels/sync-rec-pause");

    public Task<string> SyncRecStopAsync() =>
        SendCommandAsync(HttpMethod.Put, "channels/sync-rec-stop");

    private async Task<string> SendCommandAsync(HttpMethod method, string route, object? body = null) =>
        (await client.SendAsync(method, route, body).ConfigureAwait(false)).EnsureSuccess().StatusCode.ToString();
}
