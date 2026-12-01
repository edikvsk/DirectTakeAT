namespace DTRest.Tests;

internal sealed class StandSettings
{
    private const string Prefix = "DIRECTTAKE_TEST_";

    public Uri ApiRoot { get; }
    public string Token { get; }
    public string Artifacts { get; }

    public StandSettings()
    {
        string url = Required("URL");
        if (!Uri.TryCreate(url, UriKind.Absolute, out var address) ||
            address.Scheme is not ("http" or "https") ||
            address.UserInfo.Length != 0 || address.Query.Length != 0 || address.Fragment.Length != 0)
            throw new InvalidOperationException($"{Prefix}URL must be the HTTP(S) API root without credentials, query or fragment.");

        ApiRoot = new Uri(address.AbsoluteUri.TrimEnd('/') + '/');
        Token = Required("TOKEN");
        Artifacts = Path.GetFullPath(Optional("ARTIFACTS", Path.Combine("TestResults", "directtake")));
    }

    public string Optional(string name, string fallback = "") =>
        System.Environment.GetEnvironmentVariable(Prefix + name) is { Length: > 0 } value ? value : fallback;

    private string Required(string name) =>
        Optional(name).Trim() is { Length: > 0 } value ? value
            : throw new InvalidOperationException($"Set {Prefix}{name} for the Direct Take test stand.");

    public static bool IsSet(string name) =>
        !string.IsNullOrWhiteSpace(System.Environment.GetEnvironmentVariable(Prefix + name));

    public static bool Enabled(string name) =>
        System.Environment.GetEnvironmentVariable(Prefix + name) == "1";

    internal static string? SkipReason
    {
        get
        {
            if (!IsSet("URL"))
                return "Set DIRECTTAKE_TEST_URL and DIRECTTAKE_TEST_TOKEN to run against Direct Take.";
            if (!Enabled("ISOLATED"))
                return "Set DIRECTTAKE_TEST_ISOLATED=1 for a dedicated, empty test instance.";
            return null;
        }
    }
}
