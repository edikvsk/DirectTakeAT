using System.Runtime.CompilerServices;

namespace DTRest.Tests;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class DirectTakeCollection : ICollectionFixture<DirectTakeStand>
{
    public const string Name = "Direct Take stand";
}

public sealed class DirectTakeStand : IDisposable
{
    private HttpClient? httpClient;
    private DirectTakeClient? client;
    private StandSettings? settings;
    private Exception? cleanupFailure;

    internal StandSettings Settings => settings ??= new StandSettings();

    internal DirectTakeClient Client
    {
        get
        {
            if (client is not null)
                return client;
            var configuration = Settings;
            httpClient = new HttpClient(new SocketsHttpHandler
            {
                AllowAutoRedirect = false,
                UseCookies = false,
                PooledConnectionLifetime = TimeSpan.FromMinutes(5)
            })
            {
                BaseAddress = configuration.ApiRoot,
                Timeout = TimeSpan.FromSeconds(30)
            };
            if (!httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", configuration.Token))
                throw new InvalidOperationException("Could not configure the Direct Take Authorization header.");
            return client = new DirectTakeClient(httpClient);
        }
    }

    internal void EnsureClean()
    {
        if (cleanupFailure is not null)
            throw new InvalidOperationException("A previous test could not restore this stand. Inspect that failure before continuing.", cleanupFailure);
    }

    internal void RecordCleanupFailure(Exception error) => cleanupFailure = error;

    public void Dispose() => httpClient?.Dispose();
}

public sealed class DirectTakeFactAttribute : FactAttribute
{
    private bool media;

    public DirectTakeFactAttribute(string[]? requiredSettings = null,
        [CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
        : base(sourceFilePath, sourceLineNumber)
    {
        Skip = StandSettings.SkipReason;
        if (Skip is null && requiredSettings?.FirstOrDefault(setting => !StandSettings.IsSet(setting)) is { } missing)
            Skip = $"This scenario requires DIRECTTAKE_TEST_{missing}.";
    }

    public bool Media
    {
        get => media;
        set
        {
            media = value;
            if (value && Skip is null && (!OperatingSystem.IsWindows() || !StandSettings.Enabled("MEDIA")))
                Skip = "This scenario needs a Windows media stand and DIRECTTAKE_TEST_MEDIA=1.";
        }
    }
}

public sealed class DirectTakeTheoryAttribute : TheoryAttribute
{
    public DirectTakeTheoryAttribute([CallerFilePath] string? sourceFilePath = null,
        [CallerLineNumber] int sourceLineNumber = -1) : base(sourceFilePath, sourceLineNumber)
    {
        Skip = StandSettings.SkipReason;
    }
}
