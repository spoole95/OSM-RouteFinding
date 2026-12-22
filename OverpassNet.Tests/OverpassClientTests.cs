using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Headers;

namespace OverpassNet.Tests;

public class OverpassClientTests
{
    private const string OneNode = """{"elements":[{"type":"node","id":1,"lat":1,"lon":2}]}""";

    [Fact]
    public async Task Get_SendsDefaultUserAgent()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.OK, OneNode));

        await CreateClient(server).GetAsync("query");

        Assert.Equal(["OverpassNet"], server.UserAgents);
    }

    [Fact]
    public async Task Get_KeepsUserAgentOfHttpClient()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.OK, OneNode));
        var http = new HttpClient(server);
        http.DefaultRequestHeaders.UserAgent.ParseAdd("MyApp/2.0");

        await new OverpassClient(http).GetAsync("query");

        Assert.Equal(["MyApp/2.0"], server.UserAgents);
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.BadGateway)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.GatewayTimeout)]
    public async Task Get_ServerBusy_RetriesUntilSuccess(HttpStatusCode status)
    {
        var server = new FakeServer(request => request < 3 ? Respond(status, "busy") : Respond(HttpStatusCode.OK, OneNode));

        var result = await CreateClient(server).GetAsync("query");

        Assert.Single(result.Elements!);
        Assert.Equal(3, server.UserAgents.Count);
    }

    [Fact]
    public async Task Get_Retries_AreLoggedToCallersLogger()
    {
        var server = new FakeServer(request => request < 3 ? Respond(HttpStatusCode.BadGateway, "busy") : Respond(HttpStatusCode.OK, OneNode));
        var logger = new FakeLogger();
        var options = new OverpassClientOptions { RetryDelay = TimeSpan.FromMilliseconds(1) };

        await new OverpassClient(new HttpClient(server), options, logger).GetAsync("query");

        Assert.Equal([LogLevel.Warning, LogLevel.Warning], logger.Levels);
    }

    [Fact]
    public async Task Get_ConnectionFails_Retries()
    {
        var server = new FakeServer(request => request < 2 ? throw new HttpRequestException("unreachable") : Respond(HttpStatusCode.OK, OneNode));

        await CreateClient(server).GetAsync("query");

        Assert.Equal(2, server.UserAgents.Count);
    }

    [Fact]
    public async Task Get_AlwaysBusy_ThrowsAfterMaxRetries()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.TooManyRequests, "busy"));

        var exception = await Assert.ThrowsAsync<OverpassException>(() => CreateClient(server).GetAsync("query"));

        Assert.Equal(HttpStatusCode.TooManyRequests, exception.StatusCode);
        Assert.Equal(3, server.UserAgents.Count); //First attempt + 2 retries
    }

    [Fact]
    public async Task Get_BadQuery_DoesNotRetry()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.BadRequest, "parse error"));

        var exception = await Assert.ThrowsAsync<OverpassException>(() => CreateClient(server).GetAsync("query"));

        Assert.Contains("parse error", exception.Message);
        Assert.Single(server.UserAgents);
    }

    [Fact]
    public async Task Get_WaitsForRetryAfter_AndCanBeCancelled()
    {
        var server = new FakeServer(_ =>
        {
            var response = Respond(HttpStatusCode.TooManyRequests, "busy");
            response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromMinutes(10));
            return response;
        });
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => CreateClient(server).GetAsync("query", cancellation.Token));

        Assert.Single(server.UserAgents);
    }

    [Fact]
    public async Task Get_RuntimeErrorRemark_ThrowsWithoutRetry()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.OK,
            """{"elements":[{"type":"node","id":1,"lat":1,"lon":2}],"remark":"runtime error: Query timed out"}"""));

        var exception = await Assert.ThrowsAsync<OverpassException>(() => CreateClient(server).GetAsync("query"));

        Assert.Contains("Query timed out", exception.Message);
        Assert.Single(server.UserAgents);
    }

    [Fact]
    public async Task Get_HtmlErrorWithOkStatus_RetriesThenThrowsServerMessage()
    {
        //As sent when the server's database is not running
        var server = new FakeServer(_ => Respond(HttpStatusCode.OK,
            """<?xml version="1.0"?><html><body><p><strong style="color:#FF0000">Error</strong>: runtime error: open64: 2 No such file &amp; directory </p></body></html>"""));

        var exception = await Assert.ThrowsAsync<OverpassException>(() => CreateClient(server).GetAsync("query"));

        Assert.EndsWith("runtime error: open64: 2 No such file & directory", exception.Message);
        Assert.Equal(3, server.UserAgents.Count);
    }

    [Theory]
    [InlineData("node(1);out;", "[out:json];node(1);out;")]
    [InlineData("[out:json];node(1);out;", "[out:json];node(1);out;")]
    [InlineData("[timeout:60];node(1);out;", "[out:json][timeout:60];node(1);out;")]
    [InlineData("[out:xml];node(1);out;", "[out:json];node(1);out;")]
    [InlineData("[timeout:60]\n[ out : csv(::id, name; true) ];node(1);out;", "[timeout:60]\n[out:json];node(1);out;")]
    [InlineData("// a [comment]\n/* another */ node(1);out;", "// a [comment]\n/* another */ [out:json];node(1);out;")]
    [InlineData("way[\"note\"=\"[out:xml]\"];out;", "[out:json];way[\"note\"=\"[out:xml]\"];out;")]
    [InlineData("<osm-script output=\"json\"/>", "<osm-script output=\"json\"/>")]
    public async Task Get_AlwaysAsksForJson(string query, string expected)
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.OK, OneNode));

        await CreateClient(server).GetAsync(query);

        Assert.Equal([expected], server.Queries);
    }

    [Fact]
    public async Task Get_XmlResult_ThrowsWithoutRetry()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.OK, """<?xml version="1.0"?><osm version="0.6"></osm>"""));

        var exception = await Assert.ThrowsAsync<OverpassException>(() => CreateClient(server).GetAsync("<osm-script/>"));

        Assert.Contains("did not return json", exception.Message);
        Assert.Single(server.UserAgents);
    }

    [Fact]
    public async Task Get_FirstServerBusy_UsesNextServer()
    {
        var server = new FakeServer(request => request == 1 ? Respond(HttpStatusCode.BadGateway, "busy") : Respond(HttpStatusCode.OK, OneNode));

        await CreateClient(server, "http://one/", "http://two/").GetAsync("query");

        Assert.Equal(["http://one/", "http://two/"], server.Addresses);
    }

    [Fact]
    public async Task Get_AllServersBusy_StartsAgainFromFirst()
    {
        var server = new FakeServer(request => request < 4 ? Respond(HttpStatusCode.BadGateway, "busy") : Respond(HttpStatusCode.OK, OneNode));

        await CreateClient(server, "http://one/", "http://two/").GetAsync("query");

        Assert.Equal(["http://one/", "http://two/", "http://one/", "http://two/"], server.Addresses);
    }

    [Fact]
    public async Task Get_BadQuery_DoesNotTryNextServer()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.BadRequest, "parse error"));

        await Assert.ThrowsAsync<OverpassException>(() => CreateClient(server, "http://one/", "http://two/").GetAsync("query"));

        Assert.Equal(["http://one/"], server.Addresses);
    }

    [Fact]
    public async Task Get_Timeout_TriesEachServerOnce()
    {
        var server = new FakeServer(_ => throw new TaskCanceledException("timeout", new TimeoutException()));

        await Assert.ThrowsAsync<TaskCanceledException>(() => CreateClient(server, "http://one/", "http://two/").GetAsync("query"));

        Assert.Equal(["http://one/", "http://two/"], server.Addresses);
    }

    [Fact]
    public async Task Get_Retries_DoubleTheDelay()
    {
        var times = new List<TimeSpan>();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var server = new FakeServer(_ =>
        {
            times.Add(clock.Elapsed);
            return Respond(HttpStatusCode.BadGateway, "busy");
        });
        var client = new OverpassClient(new HttpClient(server), new OverpassClientOptions { MaxRetries = 2, RetryDelay = TimeSpan.FromMilliseconds(200) });

        await Assert.ThrowsAsync<OverpassException>(() => client.GetAsync("query"));

        //Delays are 75% to 125% of 200ms then 400ms. Only minimums are checked, as a busy machine can add to them
        Assert.InRange((times[1] - times[0]).TotalMilliseconds, 130, double.MaxValue);
        Assert.InRange((times[2] - times[1]).TotalMilliseconds, 280, double.MaxValue);
    }

    [Fact]
    public async Task Get_BuiltQuery_UsesCancellationToken()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.OK, OneNode));
        var query = new Query.OverpassQueryBuilder().Nodes(node => node.WithId(1)).Output();

        await CreateClient(server).GetAsync(query);

        Assert.Single(server.Addresses);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => CreateClient(server).GetAsync(query, new CancellationToken(true)));
        Assert.Single(server.Addresses);
    }

    [Fact]
    public async Task Get_CancelledAfterFailure_DoesNotTryNextServer()
    {
        using var cancellation = new CancellationTokenSource();
        var server = new FakeServer(_ =>
        {
            cancellation.Cancel();
            return Respond(HttpStatusCode.BadGateway, "busy");
        });
        var client = new OverpassClient(new HttpClient(server), new OverpassClientOptions { Endpoints = [new Uri("http://first/"), new Uri("http://second/")] });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.GetAsync("query", cancellation.Token));

        Assert.Single(server.Addresses);
    }

    [Fact]
    public async Task Get_ResultWithoutLicence_IncludesOpenStreetMapLicence()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.OK, OneNode));

        var result = await CreateClient(server).GetAsync("query");

        Assert.Equal("© OpenStreetMap contributors", result.Copyright);
        Assert.Equal("https://www.openstreetmap.org/copyright", result.Attribution);
        Assert.Equal("https://opendatacommons.org/licenses/odbl/1-0/", result.License);
        Assert.Contains(OsmLicense.LicenseUrl, OsmSerializer.Serialize(result));
    }

    [Fact]
    public async Task Get_ResultWithLicence_KeepsIt()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.OK, """{"copyright":"a","attribution":"b","license":"c","elements":[]}"""));

        var result = await CreateClient(server).GetAsync("query");

        Assert.Equal(("a", "b", "c"), (result.Copyright, result.Attribution, result.License));
    }

    [Fact]
    public async Task Get_ElementsWithSameEditor_AreIndexedById()
    {
        var server = new FakeServer(_ => Respond(HttpStatusCode.OK,
            """{"elements":[{"type":"node","id":1,"lat":1,"lon":1,"uid":77},{"type":"node","id":2,"lat":2,"lon":2,"uid":77}]}"""));

        var result = await CreateClient(server).GetAsync("query");

        Assert.Equal([1UL, 2UL], result.Nodes.Keys.Order());
    }

    private static OverpassClient CreateClient(FakeServer server, params string[] endpoints)
    {
        var options = new OverpassClientOptions { MaxRetries = 2, RetryDelay = TimeSpan.FromMilliseconds(1) };
        if (endpoints.Length > 0)
        {
            options.Endpoints = endpoints.Select(x => new Uri(x)).ToList();
        }
        return new OverpassClient(new HttpClient(server), options);
    }

    private static HttpResponseMessage Respond(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body) };

    private class FakeLogger : ILogger<OverpassClient>
    {
        public List<LogLevel> Levels { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Levels.Add(logLevel);
    }

    /// <summary>
    /// Responds using the number of the request, starting from 1
    /// </summary>
    private class FakeServer(Func<int, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<string> UserAgents { get; } = [];
        public List<string> Addresses { get; } = [];
        public List<string> Queries { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            UserAgents.Add(request.Headers.UserAgent.ToString());
            Addresses.Add(request.RequestUri!.ToString());
            Queries.Add(await request.Content!.ReadAsStringAsync(cancellationToken));
            return respond(UserAgents.Count);
        }
    }
}
