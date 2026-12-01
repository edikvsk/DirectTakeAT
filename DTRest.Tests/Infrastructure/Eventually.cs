namespace DTRest.Tests;

internal static class Eventually
{
    public static async Task UntilAsync(Func<CancellationToken, Task<bool>> condition, string failure, TimeSpan? timeout = null)
    {
        using var deadline = new CancellationTokenSource(timeout ?? TimeSpan.FromSeconds(10));
        try
        {
            while (!await condition(deadline.Token))
                await Task.Delay(TimeSpan.FromMilliseconds(200), deadline.Token);
        }
        catch (OperationCanceledException error) when (deadline.IsCancellationRequested)
        {
            throw new TimeoutException(failure, error);
        }
    }
}
