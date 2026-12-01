using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace DTRest;

public sealed class DirectTakeClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<DirectTakeResponse> SendAsync(
        HttpMethod method, string route, object? body = null, CancellationToken cancellationToken = default)
    {
        var baseAddress = httpClient.BaseAddress ??
            throw new InvalidOperationException("Set HttpClient.BaseAddress to the Direct Take API root.");
        if (!baseAddress.AbsolutePath.EndsWith('/') ||
            !Uri.TryCreate(route, UriKind.Relative, out _) ||
            !Uri.TryCreate(baseAddress, route, out var address) ||
            !baseAddress.IsBaseOf(address) || route.StartsWith('/'))
            throw new ArgumentException("Expected a relative route within the Direct Take API root.", nameof(route));

        using var request = new HttpRequestMessage(method, address);
        if (body is not null)
            request.Content = JsonContent.Create(body, options: JsonOptions);

        using var response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        return new DirectTakeResponse(method, route, response.StatusCode, content);
    }

    public async Task<string> GetTextAsync(string route, CancellationToken cancellationToken = default) =>
        (await SendAsync(HttpMethod.Get, route, cancellationToken: cancellationToken).ConfigureAwait(false))
            .EnsureSuccess().Body;

    public async Task<T> GetAsync<T>(string route, CancellationToken cancellationToken = default) =>
        (await SendAsync(HttpMethod.Get, route, cancellationToken: cancellationToken).ConfigureAwait(false))
            .EnsureSuccess().ReadJson<T>();

    public sealed record DirectTakeResponse(HttpMethod Method, string Route, HttpStatusCode StatusCode, string Body)
    {
        public DirectTakeResponse EnsureSuccess()
        {
            if ((int)StatusCode is < 200 or >= 300)
                throw new HttpRequestException($"{Method} {Route} returned {(int)StatusCode} ({StatusCode}).",
                    null, StatusCode);
            return this;
        }

        public T ReadJson<T>() =>
            JsonSerializer.Deserialize<T>(Body, JsonOptions) ??
            throw new JsonException($"Expected {typeof(T).Name} in {Method} {Route} response.");
    }
}
