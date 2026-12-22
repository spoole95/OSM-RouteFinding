using OverpassNet.Query;

namespace OverpassNet.Tests;

/// <summary>
/// Checks generated queries against a real server. Needs the local server to be running, see OverpassServer/README.md
/// </summary>
[Trait("Category", "Integration")]
[Trait("Server", "Local")]
public class LocalServerIntegrationTests
{
    private const ulong Leicestershire = 8485220;

    private readonly OverpassClient _client = new(new HttpClient(), new OverpassClientOptions
    {
        Endpoints = [new Uri("http://127.0.0.1:12345/api/interpreter")],
        MaxRetries = 1
    });

    [Fact]
    public async Task HighwaysInArea_ReturnsWaysWithAllTheirNodes()
    {
        var result = await new OverpassQueryBuilder()
            .Relation(Leicestershire)
            .ToArea("lei")
            .Union(qb => qb.WayByTag("area.lei").WithTag("highway").RecurseDown())
            .Output()
            .GetAsync(_client);

        Assert.True(result.Ways.Count > 10_000, $"{result.Ways.Count} ways");
        Assert.All(result.Ways.Values, way => Assert.All(way.Nodes, node => Assert.True(result.Nodes.ContainsKey(node))));
    }

    [Fact]
    public async Task WithTags_MultipleValues_ReturnsEachValue()
    {
        var result = await new OverpassQueryBuilder()
            .Way(52.463465, -0.962827, 52.499166, -0.887756) //Market Harborough
            .WithTags(new Dictionary<string, List<string>> { ["highway"] = ["primary", "residential"] })
            .Output()
            .GetAsync(_client);

        Assert.Equal(["primary", "residential"], result.Ways.Values.Select(x => x.Tags!["highway"]).Distinct().Order());
    }

    [Fact]
    public async Task AreaByName_FindsArea()
    {
        //There is no entity for areas, so output the main roads inside it
        var query = new OverpassQueryBuilder().Area("City of Leicester").BuildQuery() + "way(area)[highway=primary];out body qt;";

        var result = await _client.Get(query);

        Assert.NotEmpty(result.Ways);
    }

    [Theory]
    [InlineData("node(25626681);out;")]
    [InlineData("[timeout:20];node(25626681);out;")]
    [InlineData("[out:csv(::id; true)][timeout:20];node(25626681);out;")]
    [InlineData("// Market Harborough\nnode(25626681);out;")]
    public async Task HandWrittenQuery_ReturnsElements(string query)
    {
        var result = await _client.Get(query);

        Assert.Single(result.Elements!);
    }

    [Fact]
    public async Task WithTag_EmptyValue_IsAccepted()
    {
        var query = new OverpassQueryBuilder().Way(52.463465, -0.962827, 52.499166, -0.887756).WithTag("name", "").Output().BuildQuery();

        var result = await _client.Get(query);

        Assert.NotNull(result.Elements);
    }
}
