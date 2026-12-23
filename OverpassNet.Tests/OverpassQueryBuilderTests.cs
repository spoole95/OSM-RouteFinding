using OverpassNet.Entities;
using OverpassNet.Query;
using System.Globalization;

namespace OverpassNet.Tests;

public class OverpassQueryBuilderTests
{
    private static readonly BoundingBox Box = new(1.5, -2.5, 3.5, 4.5);

    [Fact]
    public void HighwaysWithNodes_ShouldBuild()
    {
        var query = new OverpassQueryBuilder().Ways(way => way.WithTag("highway").InBox(Box)).IncludeMembers().Output();

        Assert.Equal("""
            [out:json];
            way["highway"](1.5,-2.5,3.5,4.5);
            (
              ._;
              ._ >;
            );
            out body qt;
            """.ReplaceLineEndings("\n"), query.Build());
    }

    public static TheoryData<string, Action<ElementFilter>> Filters => new()
    {
        { """["name"]""", x => x.WithTag("name") },
        { """["a"="b"]""", x => x.WithTag("a", "b") },
        { """["a"~"^(b\\.1|c)$"]""", x => x.WithTag("a", "b.1", "c") },
        { """["a"~"^()$"]""", x => x.WithTag("a", "") },
        { """["a"="\"b\""]""", x => x.WithTag("a", "\"b\"") },
        { """[!"a"]""", x => x.WithoutTag("a") },
        { """["a"!="b"]""", x => x.WithoutTag("a", "b") },
        { """["a"!~"^(b|c)$"]""", x => x.WithoutTag("a", "b", "c") },
        { """["a"~"^b",i]""", x => x.WithTagMatching("a", "^b", ignoreCase: true) },
        { """["a"!~"^b"]""", x => x.WithoutTagMatching("a", "^b") },
        { """[~"a"~"b"]""", x => x.WithAnyTagMatching("a", "b") },
        { "(1.5,-2.5,3.5,4.5)", x => x.InBox(Box) },
        { "(-20,170,-10,-170)", x => x.InBox(-20, 170, -10, -170) }, //Crosses the date line
        { "(-90,-180,90,180)", x => x.InBox(-90, -180, 90, 180) },
        { "", x => x.Anywhere() },
        { "(around:0,1.5,2.5)", x => x.Around(0, 1.5, 2.5) },
        { "(around:200,1.5,2.5)", x => x.Around(200, 1.5, 2.5) },
        { "(around:0.5,1,2,3,4)", x => x.AroundLine(0.5, new Coordinate(1, 2), new Coordinate(3, 4)) },
        { "(around.a:5)", x => x.AroundSet(5, "a") },
        { "(poly:\"1 2 3 4 5 6.5\")", x => x.InPolygon(new(1, 2), new(3, 4), new(5, 6.5)) },
        { "(area)", x => x.InArea() },
        { "(area.a)", x => x.InArea("a") },
        { "(area:3608485220)", x => x.InAreaOfRelation(8485220) },
        { "(pivot.a)", x => x.OutlineOfArea("a") },
        { "(id:1,2)", x => x.WithId(1, 2) },
        { """.a.b["c"]""", x => x.WithTag("c").InSet("a").InSet("b") },
        { "(w.a)", x => x.PartOfWays("a") },
        { """(r.a:"stop")""", x => x.PartOfRelations("a", "stop") },
        { """(r:"")""", x => x.PartOfRelations(role: "") },
        { "(bn.a)", x => x.ContainingNodes("a") },
        { """(bw:"outer")""", x => x.ContainingWays(role: "outer") },
        { "(br)", x => x.ContainingRelations() },
        { "(way_cnt.a:2-4)", x => x.PartOfWayCount(2, 4, "a") },
        { "(way_link:3-)", x => x.WithWayLinks(3) },
        { """(newer:"2026-01-01T00:00:00Z")""", x => x.ChangedSince(new DateTimeOffset(2026, 1, 1, 1, 0, 0, TimeSpan.FromHours(1))) },
        { """(changed:"2026-01-01T00:00:00Z","2026-02-01T00:00:00Z")""", x => x.ChangedBetween(Utc(2026, 1), Utc(2026, 2)) },
        { """(user:"a","b")""", x => x.LastChangedBy("a", "b") },
        { "(uid:1,2)", x => x.LastChangedBy(1, 2) },
        { "(if:length()>500.5)", x => x.LongerThan(500.5) },
        { "(if:length()<500)", x => x.ShorterThan(500) },
        { "(if:is_closed())", x => x.IsClosed() },
        { "(1)", x => x.Raw("(1)") }
    };

    [Theory, MemberData(nameof(Filters))]
    public void Filter_ShouldBuild(string expected, Action<ElementFilter> filter)
    {
        Assert.Equal($"[out:json];\nnode{expected};", new OverpassQueryBuilder().Nodes(filter).ToString());
    }

    public static TheoryData<string, Action<OverpassQueryBuilder>> Steps => new()
    {
        { "node(id:1)->.a;", x => x.Nodes(One, "a") },
        { "way(id:1);", x => x.Ways(One) },
        { "rel(id:1);", x => x.Relations(One) },
        { "nwr(id:1);", x => x.AllTypes(One) },
        { "area(id:1);", x => x.Areas(One) },
        { "is_in(1,2)->.a;", x => x.AreasAt(1, 2, "a") },
        { ".a map_to_area->.b;", x => x.ToAreas("a", "b") },
        { "( .a; .a <; )->.b;", x => x.IncludeParents("a", "b") },
        { ">;", x => x.Members() },
        { ".a >>->.b;", x => x.Members("a", includeNestedRelations: true, into: "b") },
        { "<<;", x => x.Parents(includeNestedRelations: true) },
        { "( node(id:1); way(id:1); )->.a;", x => x.Union(any => any.Nodes(One).Ways(One), "a") },
        { "node(id:1); ( ._; way(id:1); );", x => x.Nodes(One).Union(other => other.Ways(One)) },
        { "node(id:1)->.a; ( way(id:1); );", x => x.Nodes(One, "a").Union(other => other.Ways(One)) },
        { "node(id:1); ( ._; - way(id:1); )->.a;", x => x.Nodes(One).Except(other => other.Ways(One), "a") },
        { "node(id:1); ( ._; - ( ( way(id:1); rel(id:1); ); ); );", x => x.Nodes(One).Except(other => other.Union(any => any.Ways(One).Relations(One))) },
        { "node(id:1); ( ._; - ( way(id:1); rel(id:1); ); );", x => x.Nodes(One).Except(other => other.Ways(One).Relations(One)) },
        { ".a->._;", x => x.From("a") },
        { "make total_length metres=sum(length())->.total_length; .total_length out tags;", x => x.OutputTotalLength() },
        { "make total_length metres=a.sum(length())->.total_length; .total_length out tags;", x => x.OutputTotalLength("a") },
        { ".a out meta geom(1.5,-2.5,3.5,4.5) asc 5;", x => x.Output(OutputDetail.Metadata, OutputGeometry.Full, OutputOrder.Id, 5, Box, "a") },
        { "out ids center qt;", x => x.Output(OutputDetail.Ids, OutputGeometry.Center) },
        { ".a out count;", x => x.OutputCount("a") },
        { "timeline(node,1);", x => x.Raw("timeline(node,1);") }
    };

    [Theory, MemberData(nameof(Steps))]
    public void Step_ShouldBuild(string expected, Action<OverpassQueryBuilder> step)
    {
        var builder = new OverpassQueryBuilder();
        step(builder);

        //Line breaks and indents only make queries easier to read
        var steps = string.Join(' ', builder.ToString().Split('\n').Skip(1).Select(x => x.Trim()));
        Assert.Equal(expected, steps);
    }

    [Fact]
    public void Settings_ShouldBuildBeforeSteps()
    {
        var query = new OverpassQueryBuilder()
            .Nodes(One)
            .WithTimeout(TimeSpan.FromSeconds(30))
            .WithMaxMemory(1000)
            .WithinBox(Box)
            .AsOf(Utc(2020, 1));

        Assert.StartsWith("""[out:json][timeout:30][maxsize:1000][bbox:1.5,-2.5,3.5,4.5][date:"2020-01-01T00:00:00Z"];""", query.ToString());
    }

    [Fact]
    public void Numbers_DecimalCommaCulture_ShouldUseDecimalPoints()
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            Assert.Contains("(1.5,-2.5,3.5,4.5)", new OverpassQueryBuilder().Ways(way => way.InBox(Box)).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact]
    public void Build_WithoutOutput_ShouldThrow()
    {
        Assert.Throws<InvalidOperationException>(() => new OverpassQueryBuilder().Nodes(One).Build());
    }

    public static TheoryData<Action<OverpassQueryBuilder>> Mistakes => new()
    {
        x => x.Nodes(One, "a b"),
        x => x.Nodes(One, ".a"),
        x => x.Nodes(node => node.InBox(3.5, 1, 1.5, 2)),
        x => x.Nodes(node => node.InBox(double.NaN, 1, 2, 2)),
        x => x.Nodes(node => node.InBox(-90.1, 1, 2, 2)),
        x => x.Nodes(node => node.InBox(1, 1, 90.1, 2)),
        x => x.Nodes(node => node.InBox(1, -180.1, 2, 2)),
        x => x.Nodes(node => node.InBox(1, 1, 2, 180.1)),
        x => x.Nodes(node => node.Around(200, 90.1, 1)),
        x => x.Nodes(node => node.Around(200, 1, double.NaN)),
        x => x.Nodes(node => node.Around(-1, 1, 2)),
        x => x.Nodes(node => node.Around(double.NaN, 1, 2)),
        x => x.Nodes(node => node.AroundLine(200, new(1, 2), new(1, 180.1))),
        x => x.Nodes(node => node.AroundSet(-1)),
        x => x.Nodes(node => node.InPolygon(new(1, 2), new(3, 4), new(-90.1, 6))),
        x => x.Ways(way => way.LongerThan(-1)),
        x => x.Ways(way => way.ShorterThan(-1)),
        x => x.AreasAt(90.1, 1),
        x => x.AreasAt(1, 180.1),
        x => x.WithinBox(1, 1, 90.1, 2),
        x => x.Output(geometry: OutputGeometry.Full, within: new(1, 1, 90.1, 2)),
        x => x.Nodes(node => node.WithId()),
        x => x.Nodes(node => node.InPolygon(new(1, 2), new(3, 4))),
        x => x.Union(any => { }),
        x => x.Output(within: Box),
        x => x.Output(limit: 0),
        x => x.WithTimeout(TimeSpan.Zero)
    };

    [Theory, MemberData(nameof(Mistakes))]
    public void Mistake_ShouldThrowBeforeQuerying(Action<OverpassQueryBuilder> step)
    {
        Assert.ThrowsAny<ArgumentException>(() => step(new OverpassQueryBuilder()));
    }

    [Fact]
    public void SettingInsideStep_ShouldThrow()
    {
        Assert.Throws<InvalidOperationException>(() => new OverpassQueryBuilder().Union(any => any.WithMaxMemory(1)));
    }

    [Fact]
    public void OutputInsideStep_ShouldThrow()
    {
        Assert.Throws<InvalidOperationException>(() => new OverpassQueryBuilder().Union(any => any.Nodes(One).Output()));
    }

    [Fact]
    public void Except_NothingSelected_ShouldThrow()
    {
        Assert.Throws<InvalidOperationException>(() => new OverpassQueryBuilder().Nodes(One, "a").Except(other => other.Ways(One)));
    }

    public static TheoryData<Action<OverpassQueryBuilder>> UnlimitedQueries => new()
    {
        x => x.Nodes(Pubs),
        x => x.Ways(Pubs),
        x => x.Relations(Pubs),
        x => x.AllTypes(Pubs, "pubs"),
        x => x.Nodes(node => { }),
        x => x.Nodes(node => node.LastChangedBy("a").ChangedSince(Utc(2026, 1))),
        x => x.Ways(way => way.LongerThan(500).IsClosed()),
        x => x.Nodes(One).Nodes(Pubs).Nodes(One),
        x => x.Nodes(One).Union(other => other.Nodes(Pubs)),
        x => x.Nodes(One).Except(other => other.Union(any => any.Nodes(One).Nodes(Pubs))),
        x => x.Raw("node(1);").Nodes(Pubs)
    };

    [Theory, MemberData(nameof(UnlimitedQueries))]
    public void Build_NoLocation_ShouldThrow(Action<OverpassQueryBuilder> steps)
    {
        var query = new OverpassQueryBuilder();
        steps(query);

        var error = Assert.Throws<InvalidOperationException>(() => query.Output().Build());
        Assert.Contains("whole planet", error.Message);
    }

    [Fact]
    public void Build_NoLocation_ShouldSayWhichStep()
    {
        var error = Assert.Throws<InvalidOperationException>(() => new OverpassQueryBuilder().Nodes(One).Ways(Pubs, "pubs").Output().Build());

        Assert.Contains("""way["amenity"="pub"]->.pubs;""", error.Message);
    }

    public static TheoryData<Action<OverpassQueryBuilder>> LimitedQueries => new()
    {
        x => x.Nodes(node => node.InBox(Box)),
        x => x.Nodes(node => node.InPolygon(new(1, 2), new(3, 4), new(5, 6))),
        x => x.Nodes(node => node.Around(1, 2, 3)),
        x => x.Nodes(node => node.AroundSet(1)),
        x => x.Nodes(node => node.InArea()),
        x => x.Nodes(node => node.InAreaOfRelation(1)),
        x => x.Relations(relation => relation.OutlineOfArea()),
        x => x.Nodes(One),
        x => x.Nodes(node => node.InSet("a")),
        x => x.Nodes(node => node.PartOfWays()),
        x => x.Nodes(node => node.PartOfRelations()),
        x => x.Ways(way => way.ContainingNodes()),
        x => x.Relations(relation => relation.ContainingWays()),
        x => x.Relations(relation => relation.ContainingRelations()),
        x => x.Nodes(node => node.PartOfWayCount(2)),
        x => x.Nodes(node => node.WithWayLinks(3)),
        x => x.Nodes(node => node.Raw("(1)")),
        x => x.Nodes(node => node.WithTag("rare").Anywhere()),
        x => x.Nodes(One).Union(other => other.Nodes(node => node.WithTag("rare").Anywhere())),
        x => x.WithinBox(Box).Nodes(Pubs),
        x => x.Nodes(Pubs).Union(other => other.Ways(Pubs)).WithinBox(Box),
        x => x.Areas(area => area.WithTag("name", "Leicester")),
        x => x.AreasAt(1, 2),
        x => x.Raw("node[amenity=pub];")
    };

    [Theory, MemberData(nameof(LimitedQueries))]
    public void Build_LimitedOrAllowed_ShouldBuild(Action<OverpassQueryBuilder> steps)
    {
        var query = new OverpassQueryBuilder();
        steps(query);

        Assert.Equal(query.Output().ToString(), query.Build());
    }

    private static void Pubs(ElementFilter filter) => filter.WithTag("amenity", "pub");

    private static void One(ElementFilter filter) => filter.WithId(1);

    private static DateTimeOffset Utc(int year, int month) => new(year, month, 1, 0, 0, 0, TimeSpan.Zero);
}
