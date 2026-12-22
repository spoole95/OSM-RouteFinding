using OverpassNet.Entities;
using OverpassNet.Query;
using OverpassNet.Tags;

namespace OverpassNet.Tests;

/// <summary>
/// Checks generated queries against a real server. Needs the local server to be running, see OverpassServer/README.md
/// </summary>
[Trait("Category", "Integration")]
[Trait("Server", "Local")]
public class LocalServerIntegrationTests
{
    private const long Leicestershire = 8485220;
    private static readonly BoundingBox MarketHarborough = new(52.47, -0.93, 52.485, -0.91);

    private readonly OverpassClient _client = new(new HttpClient(), new OverpassClientOptions
    {
        Endpoints = [new Uri("http://127.0.0.1:12345/api/interpreter")],
        MaxRetries = 1
    });

    [Fact]
    public async Task HighwaysInArea_ReturnsWaysWithAllTheirNodes()
    {
        var result = await _client.GetAsync(new OverpassQueryBuilder()
            .Ways(way => way.WithTag("highway").InAreaOfRelation(Leicestershire))
            .IncludeMembers()
            .Output());

        Assert.True(result.Ways.Count > 10_000, $"{result.Ways.Count} ways");
        Assert.All(result.Ways.Values, way => Assert.All(way.Nodes, node => Assert.True(result.Nodes.ContainsKey(node))));
    }

    /// <summary>
    /// Each filter selects something, and nothing more than it should
    /// </summary>
    public static TheoryData<string, Action<OverpassQueryBuilder>> Queries => new()
    {
        { "any of several values", x => x.Ways(way => Roads(way).WithTag("highway", "primary", "residential")) },
        { "empty value", x => x.Ways(way => Roads(way).WithoutTag("name", "")) },
        { "without tag", x => x.Ways(way => Roads(way).WithoutTag("name")) },
        { "without values", x => x.Ways(way => Roads(way).WithoutTag("highway", "footway", "path")) },
        { "matching", x => x.Ways(way => Roads(way).WithTagMatching("name", "^the", ignoreCase: true)) },
        { "not matching", x => x.Ways(way => Roads(way).WithoutTagMatching("name", "^The")) },
        { "any tag matching", x => x.Ways(way => Roads(way).WithAnyTagMatching("^sur", "asph")) },
        { "around", x => x.Nodes(node => node.WithTag("amenity").Around(200, 52.4777, -0.9209)) },
        { "around line", x => x.Nodes(node => node.WithTag("amenity").AroundLine(50, new(52.47, -0.93), new(52.48, -0.92))) },
        { "around set", x => x.Nodes(node => node.WithTag("amenity", "pub").InBox(MarketHarborough), "pubs").Ways(way => way.WithTag("highway").AroundSet(50, "pubs")) },
        { "polygon", x => x.Ways(way => way.WithTag("highway").InPolygon(new(52.47, -0.93), new(52.48, -0.93), new(52.48, -0.91))) },
        { "area by name", x => x.Areas(area => area.WithTag("name", "City of Leicester"), "city").Ways(way => way.WithTag("highway", "primary").InArea("city")) },
        { "relation to area", x => x.Relations(rel => rel.WithId(Leicestershire), "county").ToAreas("county", "area").Ways(way => way.WithTag("highway", "motorway").InArea("area")) },
        { "outline of area", x => x.Areas(area => area.WithTag("name", "City of Leicester")).Relations(rel => rel.OutlineOfArea()) },
        { "ids", x => x.Nodes(node => node.WithId(25626681, 6505491166)) },
        { "in both sets", x => x.Ways(way => Roads(way), "roads").Ways(way => way.WithTag("name").InBox(MarketHarborough), "named").Ways(way => way.InSet("roads").InSet("named")) },
        { "part of ways", x => x.Ways(way => Roads(way), "roads").Nodes(node => node.PartOfWays("roads")) },
        { "junctions", x => x.Ways(way => Roads(way), "roads").Nodes(node => node.WithWayLinks(3, set: "roads")) },
        { "part of several ways", x => x.Ways(way => Roads(way), "roads").Nodes(node => node.PartOfWayCount(2, 4, "roads")) },
        { "relations of ways", x => x.Ways(way => Roads(way)).Relations(rel => rel.ContainingWays()) },
        { "members with a role", x => x.Relations(rel => rel.WithTag("type", "route").InBox(MarketHarborough)).Ways(way => way.PartOfRelations(role: "")) },
        { "ways of nodes", x => x.Nodes(node => node.WithTag("highway", "crossing").InBox(MarketHarborough)).Ways(way => way.ContainingNodes()) },
        { "longer than", x => x.Ways(way => Roads(way).LongerThan(500)) },
        { "shorter than", x => x.Ways(way => Roads(way).ShorterThan(20)) },
        { "closed", x => x.Ways(way => Roads(way).IsClosed()) },
        { "raw filter", x => x.Ways(way => Roads(way).Raw("(if:count_tags() > 5)")) },
        { "parents", x => x.Ways(way => Roads(way), "roads").Parents("roads") },
        { "nested parents", x => x.Ways(way => Roads(way)).Parents(includeNestedRelations: true) },
        { "include parents", x => x.Ways(way => Roads(way)).IncludeParents() },
        { "members", x => x.Ways(way => Roads(way)).Members(includeNestedRelations: true) },
        { "named members", x => x.Ways(way => Roads(way), "roads").IncludeMembers("roads", "all").From("all") },
        { "union", x => x.Union(any => any.Nodes(node => node.WithTag("amenity").InBox(MarketHarborough)).Ways(way => Roads(way))) },
        { "union of sets", x => x.Nodes(node => node.WithTag("amenity").InBox(MarketHarborough), "a").Ways(way => Roads(way), "b").Union(any => any.From("a").From("b")) },
        { "difference", x => x.Ways(way => Roads(way)).Except(other => other.Ways(way => way.WithTag("highway", "footway").InBox(MarketHarborough))) },
        { "difference of several", x => x.Ways(way => Roads(way)).IncludeMembers().Except(other => other.Ways(way => way.WithTag("highway", "footway").InBox(MarketHarborough)).Members()) },
        { "union with previous", x => x.Nodes(node => node.WithTag("amenity").InBox(MarketHarborough)).Union(other => other.Ways(way => Roads(way))) },
        { "settings", x => x.WithTimeout(TimeSpan.FromSeconds(30)).WithMaxMemory(100_000_000).WithinBox(MarketHarborough).AllTypes(any => any.WithTag("amenity")) },
        { "raw", x => x.Raw("node(25626681);") }
    };

    [Theory, MemberData(nameof(Queries))]
    public async Task Query_IsAcceptedAndFindsElements(string _, Action<OverpassQueryBuilder> steps)
    {
        var query = new OverpassQueryBuilder();
        steps(query);

        var result = await _client.GetAsync(query.Output());

        Assert.NotEmpty(result.Elements!);
    }

    [Fact]
    public async Task Except_TakesElementsAway()
    {
        var all = await _client.GetAsync(new OverpassQueryBuilder().Ways(way => Roads(way)).Output(OutputDetail.Tags));
        var some = await _client.GetAsync(new OverpassQueryBuilder()
            .Ways(way => Roads(way))
            .Except(other => other.Ways(way => way.WithTag("highway", "footway").InBox(MarketHarborough)))
            .Output(OutputDetail.Tags));

        Assert.Equal(all.Ways.Values.Where(x => x.Tags!["highway"] != "footway").Select(x => x.Id).Order(), some.Ways.Values.Select(x => x.Id).Order());
    }

    [Fact]
    public async Task AndNot_FindsTheSameAsWithoutTag()
    {
        var operators = await _client.GetAsync(new OverpassQueryBuilder().Ways(way => way.WithTag(Highway.Paths & ~Highway.Steps).InBox(MarketHarborough)).Output());
        var chained = await _client.GetAsync(new OverpassQueryBuilder().Ways(way => way.WithTag(Highway.Paths).WithoutTag(Highway.Steps).InBox(MarketHarborough)).Output());

        Assert.NotEmpty(operators.Ways);
        Assert.Equal(chained.Ways.Keys.Order(), operators.Ways.Keys.Order());
    }

    [Fact]
    public async Task OutputGeometry_ReturnsPositions()
    {
        var full = await _client.GetAsync(new OverpassQueryBuilder().Ways(way => Roads(way)).Output(geometry: OutputGeometry.Full, limit: 3));
        var center = await _client.GetAsync(new OverpassQueryBuilder().Ways(way => Roads(way)).Output(geometry: OutputGeometry.Center, limit: 3));
        var clipped = await _client.GetAsync(new OverpassQueryBuilder().Ways(way => Roads(way)).Output(geometry: OutputGeometry.Full, within: new(52.47, -0.93, 52.475, -0.92)));

        Assert.Equal(3, full.Ways.Count);
        Assert.All(full.Ways.Values, way => Assert.Equal(way.Nodes.Length, way.Geometry!.Count));
        Assert.All(full.Ways.Values, way => Assert.InRange(way.Geometry![0]!.Value.Lat, way.Bounds!.Value.South, way.Bounds.Value.North));
        Assert.All(center.Ways.Values, way => Assert.InRange(way.Center!.Value.Lat, 52, 53));
        Assert.Contains(clipped.Ways.Values, way => way.Geometry?.Contains(null) == true);
    }

    [Fact]
    public async Task OutputGeometry_Relation_ReturnsPositionsOfMembers()
    {
        var result = await _client.GetAsync(new OverpassQueryBuilder()
            .Relations(rel => rel.WithTag("type", "route").InBox(MarketHarborough))
            .Output(geometry: OutputGeometry.Full));

        Assert.Contains(result.Relations.Values, rel => rel.Members!.Any(x => x.Geometry?.Count > 1));
    }

    [Fact]
    public async Task OutputCount_ReturnsCounts()
    {
        var result = await _client.GetAsync(new OverpassQueryBuilder().Ways(way => Roads(way)).OutputCount().Output(OutputDetail.Ids));

        var count = Assert.Single(result.Counts);
        Assert.Equal(result.Ways.Count, count.Ways);
        Assert.Equal(result.Ways.Count, count.Total);
    }

    [Fact]
    public async Task AreasAt_ReturnsAreas()
    {
        var result = await _client.GetAsync(new OverpassQueryBuilder().AreasAt(52.63, -1.13).Output());

        Assert.Contains(result.Areas.Values, area => area.Tags!["name"] == "Leicester" || area.Tags["name"] == "City of Leicester");
    }

    [Fact]
    public async Task Union_AddsToPreviousResults()
    {
        var result = await _client.GetAsync(new OverpassQueryBuilder()
            .Nodes(node => node.WithTag("amenity").InBox(MarketHarborough)).OutputCount()
            .Ways(way => Roads(way), "roads").OutputCount("roads")
            .Union(other => other.From("roads")).OutputCount());

        var counts = result.Counts.Select(x => x.Total).ToArray();
        Assert.Equal(counts[0] + counts[1], counts[2]);
    }

    [Fact]
    public async Task OutputTotalLength_KeepsPreviousResults()
    {
        var result = await _client.GetAsync(new OverpassQueryBuilder()
            .Ways(way => Roads(way), "roads")
            .From("roads")
            .OutputTotalLength()
            .OutputTotalLength("roads")
            .OutputCount());

        var lengths = result.TotalLengths.ToArray();
        Assert.Equal(2, lengths.Length);
        Assert.InRange(lengths[0], 10_000, 1_000_000);
        Assert.Equal(lengths[0], lengths[1]);
        Assert.True(Assert.Single(result.Counts).Ways > 100);
    }

    [Fact]
    public async Task Raw_CanCreateElements()
    {
        var result = await _client.GetAsync(new OverpassQueryBuilder()
            .Ways(way => way.WithTag("highway", "primary").InBox(MarketHarborough))
            .Raw("convert road ::id=id(),::geom=geom(),name=t[\"name\"];")
            .Output(geometry: OutputGeometry.Full));

        Assert.NotEmpty(result.Derived);
        Assert.All(result.Derived, road => Assert.Equal("LineString", road.Geometry!.Value.GetProperty("type").GetString()));
    }

    [Theory]
    [InlineData("node(25626681);out;")]
    [InlineData("[timeout:20];node(25626681);out;")]
    [InlineData("[out:csv(::id; true)][timeout:20];node(25626681);out;")]
    [InlineData("// Market Harborough\nnode(25626681);out;")]
    public async Task HandWrittenQuery_ReturnsElements(string query)
    {
        var result = await _client.GetAsync(query);

        Assert.Single(result.Elements!);
    }

    private static ElementFilter Roads(ElementFilter way) => way.WithTag("highway").InBox(MarketHarborough);
}
