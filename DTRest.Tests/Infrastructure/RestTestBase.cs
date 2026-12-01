namespace DTRest.Tests;

public abstract class RestTestBase(DirectTakeStand stand, ITestOutputHelper output) : IAsyncLifetime
{
    private TestProject? project;
    private readonly Dictionary<object, Action> mediaResources = new(ReferenceEqualityComparer.Instance);

    protected DirectTakeApi Api { get; private set; } = null!;
    protected DirectTakeClient Client => stand.Client;
    private protected ScenarioData Data { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        stand.EnsureClean();
        Api = new DirectTakeApi(stand.Client);
        var workspace = await TestProject.OpenAsync(stand.Client, Api);
        project = workspace;

        var directory = Path.Combine(stand.Settings.Artifacts, GetType().Name, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        output.WriteLine($"Test artifacts: {directory}");
        Data = new ScenarioData(stand.Settings, directory);
    }

    public async ValueTask DisposeAsync()
    {
        var failures = new List<Exception>();
        try
        {
            if (project is not null)
                await project.DisposeAsync();
        }
        catch (Exception error)
        {
            failures.Add(error);
        }

        foreach (var resource in mediaResources.Keys.Reverse().ToArray())
        {
            try { CloseMedia(resource); }
            catch (Exception error) { failures.Add(error); }
        }

        if (failures.Count == 0)
            return;

        var failure = new AggregateException("Test cleanup failed.", failures);
        stand.RecordCleanupFailure(failure);
        throw failure;
    }

    protected T TrackMedia<T>(T resource, Action<T> close) where T : class
    {
        mediaResources.Add(resource, () => close(resource));
        return resource;
    }

    protected void CloseMedia(object resource)
    {
        if (mediaResources.TryGetValue(resource, out var close))
        {
            close();
            mediaResources.Remove(resource);
        }
    }
}
