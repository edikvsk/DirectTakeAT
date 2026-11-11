namespace DTDCTests
{
    public enum UiCheckStatus { Passed, Failed, Skipped }

    public sealed record UiCheckResult(
        string Name, UiCheckStatus Status, string Message, string[] Artifacts)
    {
        public static UiCheckResult Pass(string name, string message, params string[] artifacts) =>
            new(name, UiCheckStatus.Passed, message, artifacts);
        public static UiCheckResult Fail(string name, string message, params string[] artifacts) =>
            new(name, UiCheckStatus.Failed, message, artifacts);
        public static UiCheckResult Skip(string name, string message) =>
            new(name, UiCheckStatus.Skipped, message, Array.Empty<string>());
    }
}
