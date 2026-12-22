using OverpassNet.Query;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OverpassNet.Tests;
public class OverpassQueryBuilderTests
{
    [Fact]
    public void HighwaysInAnArea_ShouldBuild()
    {
        var query = new OverpassQueryBuilder()
            .Way(52.463465, -0.962827, 52.499166, -0.887756)
            .WithTag("highway")
            .Output()
            .RecurseDown()
            .Output()
            .BuildQuery();

        Assert.Equal("[out:json];way[\"highway\"](52.463465, -0.962827, 52.499166, -0.887756);out body qt;>;out body qt;", query);
    }

    [Fact]
    public void CanalsInArea_ShouldBuild()
    {
        var query = new OverpassQueryBuilder()
                .Relation(8485220)
                .ToArea(".lei")
                .Union((qb) => 
                    qb.WayByTag("area.lei")
                    .WithTag("waterway", "canal")
                    .RecurseDown()
                    ) 
                .Output()
                .BuildQuery();

        var expected = $"[out:json];" +
            $"relation(8485220);" +
            $"map_to_area -> .lei;" +
            $"(" +
                $"way[\"waterway\"=\"canal\"](area.lei);" +
                $">;" +
            $");" +
            $"out body qt;";

        Assert.Equal(expected, query);
    }

    [Fact]
    public void AreaByName_ShouldFilterOnNameTag()
    {
        var query = new OverpassQueryBuilder().Area("The \"Old\" Town").BuildQuery();

        Assert.Equal("""[out:json];area["name"="The \"Old\" Town"];""", query);
    }

    [Fact]
    public void WithTag_EmptyValue_ShouldCloseFilter()
    {
        var query = new OverpassQueryBuilder().Way(1.5, 2.5, 3.5, 4.5).WithTag("name", "").BuildQuery();

        Assert.Equal("""[out:json];way["name"~"^$"](1.5, 2.5, 3.5, 4.5);""", query);
    }

    [Fact]
    public void WithTags_MultipleValues_ShouldMatchAnyValue()
    {
        var query = new OverpassQueryBuilder()
            .Way(1.5, 2.5, 3.5, 4.5)
            .WithTags(new Dictionary<string, List<string>>
            {
                ["highway"] = ["primary", "secondary"],
                ["surface"] = ["asphalt"],
                ["ref"] = ["A.1", "B 2"]
            })
            .BuildQuery();

        Assert.Equal("""[out:json];way["highway"~"^(primary|secondary)$"]["surface"="asphalt"]["ref"~"^(A\\.1|B 2)$"](1.5, 2.5, 3.5, 4.5);""", query);
    }

    [Fact]
    public void Way_DecimalCommaCulture_ShouldUseDecimalPoints()
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            var query = new OverpassQueryBuilder().Way(1.5, 2.5, 3.5, 4.5).BuildQuery();

            Assert.Equal("[out:json];way(1.5, 2.5, 3.5, 4.5);", query);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }
}
