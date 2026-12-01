using System.Net;
using System.Text;
using DTRest.Models;

namespace DTRest.Tests;

public sealed class DirectTakeInfrastructureTests
{
    [Fact]
    public async Task WritesDtoWithTheExistingPascalCaseContract()
    {
        using var http = CreateHttpClient(async (request, _) =>
        {
            Assert.Equal(HttpMethod.Put, request.Method);
            Assert.Equal("/api/app/save", request.RequestUri!.AbsolutePath);
            Assert.Equal("application/json", request.Content!.Headers.ContentType?.MediaType);
            Assert.Equal("""{"Path":"test.dt"}""", await request.Content.ReadAsStringAsync());
            return Response(HttpStatusCode.OK, "");
        });

        var client = new DirectTakeClient(http);
        var api = new DirectTakeApi(client);

        Assert.Equal("OK", await api.SaveProjectAsync(new ProjectRequest("test.dt")));
    }

    [Theory]
    [InlineData("../app/state")]
    [InlineData("/api/app/state")]
    [InlineData("https://example.test/api/app/state")]
    [InlineData("//other.test/api/app/state")]
    public async Task RejectsRoutesThatCanOverrideTheApiRoot(string route)
    {
        using var http = CreateHttpClient((_, _) => throw new InvalidOperationException("No request expected."));
        var client = new DirectTakeClient(http);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            client.SendAsync(HttpMethod.Get, route, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task PreservesFailureStatusAndReportsMethodAndRouteWithoutDumpingTheBody()
    {
        using var http = CreateHttpClient((_, _) =>
            Task.FromResult(Response(HttpStatusCode.Conflict, "private response content")));
        var client = new DirectTakeClient(http);

        var response = await client.SendAsync(HttpMethod.Put, "app/new", cancellationToken: TestContext.Current.CancellationToken);
        var error = Assert.Throws<HttpRequestException>(() => response.EnsureSuccess());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, error.StatusCode);
        Assert.Contains("PUT app/new", error.Message);
        Assert.DoesNotContain(response.Body, error.Message);
    }

    [Fact]
    public async Task FailsBeforeMutationWhenTheProjectContainsExistingData()
    {
        using var http = CreateHttpClient((request, _) =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("/api/destinations/", request.RequestUri!.AbsolutePath);
            return Task.FromResult(Response(HttpStatusCode.OK, """[{"Index":0,"Name":"existing"}]"""));
        });
        var client = new DirectTakeClient(http);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => TestProject.OpenAsync(client, new DirectTakeApi(client)));
        Assert.Contains("must start empty", error.Message);
    }

    [Fact]
    public async Task AcceptsTheApiSentinelForAnUnassignedChannelAndLeavesItAlone()
    {
        using var http = CreateHttpClient((request, _) =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            var content = request.RequestUri!.AbsolutePath switch
            {
                "/api/channels/" => """[{"Index":0,"SourceName":"Not Specified","Destinations":[],"IsRecording":false}]""",
                "/api/app/schedule" => """{"IsEnabled":false}""",
                "/api/app/settings" or "/api/app/conversion-config" => "{}",
                _ => "[]"
            };
            return Task.FromResult(Response(HttpStatusCode.OK, content));
        });
        var client = new DirectTakeClient(http);

        await using var project = await TestProject.OpenAsync(client, new DirectTakeApi(client));
    }

    [Fact]
    public async Task RestoresTheScheduleStopsRecordingAndRemovesResourcesInDescendingOrder()
    {
        bool scheduleEnabled = false;
        bool recording = false;
        var sourceIndices = new List<int>();
        var writes = new List<string>();
        using var http = CreateHttpClient(async (request, _) =>
        {
            var route = request.RequestUri!.AbsolutePath;
            if (request.Method == HttpMethod.Get)
            {
                string content = route switch
                {
                    "/api/app/schedule" => scheduleEnabled ? """{"IsEnabled":true}""" : """{"IsEnabled":false}""",
                    "/api/app/settings" or "/api/app/conversion-config" => "{}",
                    "/api/channels/" when recording => """[{"Index":0,"SourceName":"Not Specified","Destinations":[],"IsRecording":true}]""",
                    "/api/channels/" => """[{"Index":0,"SourceName":"Not Specified","Destinations":[],"IsRecording":false}]""",
                    "/api/sources" => System.Text.Json.JsonSerializer.Serialize(sourceIndices.Select(index => new { Index = index })),
                    _ => "[]"
                };
                return Response(HttpStatusCode.OK, content);
            }

            writes.Add($"{request.Method} {route}");
            switch (route)
            {
                case "/api/app/schedule":
                    Assert.Equal("""{"IsEnabled":false}""", await request.Content!.ReadAsStringAsync());
                    scheduleEnabled = false;
                    break;
                case "/api/channels/0/rec-stop":
                    Assert.False(scheduleEnabled);
                    recording = false;
                    break;
                case "/api/sources/0":
                case "/api/sources/1":
                    Assert.False(recording);
                    sourceIndices.Remove(route[^1] - '0');
                    break;
                default:
                    throw new InvalidOperationException("Unexpected mutation: " + route);
            }
            return Response(HttpStatusCode.OK, "");
        });
        var client = new DirectTakeClient(http);

        await using (await TestProject.OpenAsync(client, new DirectTakeApi(client)))
        {
            scheduleEnabled = true;
            recording = true;
            sourceIndices.AddRange([0, 1]);
        }

        Assert.Equal(
            ["PUT /api/app/schedule", "PUT /api/channels/0/rec-stop", "DELETE /api/sources/1", "DELETE /api/sources/0"],
            writes);
    }

    [Fact]
    public async Task PollingCancelsAnInFlightReadAtTheDeadline()
    {
        var exception = await Assert.ThrowsAsync<TimeoutException>(() => Eventually.UntilAsync(async cancellationToken =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            return false;
        }, "Expected channel state was not observed.", TimeSpan.FromMilliseconds(20)));

        Assert.Contains("Expected channel state", exception.Message);
        Assert.IsAssignableFrom<OperationCanceledException>(exception.InnerException);
    }

    private static HttpClient CreateHttpClient(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) =>
        new(new StubHandler(send)) { BaseAddress = new Uri("https://example.test/api/") };

    private static HttpResponseMessage Response(HttpStatusCode status, string content) =>
        new(status) { Content = new StringContent(content, Encoding.UTF8, "application/json") };

    private sealed class StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            send(request, cancellationToken);
    }
}
