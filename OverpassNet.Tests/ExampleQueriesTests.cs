using OverpassNet.Query;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace OverpassNet.Tests;

public class ExampleQueriesTests
{
    public static TheoryData<string, string> Expected => new()
    {
        { nameof(ExampleQueries.CafesNearby), """[out:json]; nwr["amenity"="cafe"](around:1000,52.4777,-0.9209); out body center qt;""" },
        { nameof(ExampleQueries.SupermarketsWithOpeningHours), """[out:json]; nwr["shop"="supermarket"]["opening_hours"](52.47,-0.93,52.485,-0.91); out tags center qt;""" },
        { nameof(ExampleQueries.AccessibleToilets), """[out:json]; nwr["amenity"="toilets"]["wheelchair"~"^(yes|designated)$"]["access"!~"^(private|customers)$"](area:3608485220); out body center qt;""" },
        { nameof(ExampleQueries.ChargingPoints), """[out:json]; nwr["amenity"="charging_station"](area:3608485220); out body center qt;""" },
        { nameof(ExampleQueries.StreetsByName), """[out:json]; way["highway"]["name"~"church",i](52.47,-0.93,52.485,-0.91); out tags center qt;""" },
        { nameof(ExampleQueries.PubsByTheCanal), """[out:json]; way["waterway"="canal"](area:3608485220)->.canals; nwr["amenity"="pub"](around.canals:100); out body center qt;""" },
        { nameof(ExampleQueries.PlaygroundsInParks), """[out:json]; way["leisure"="park"](area:3608485220); map_to_area->.parks; nwr["leisure"="playground"](area.parks); out body center qt;""" },
        { nameof(ExampleQueries.WhereAmI), """[out:json]; is_in(52.4777,-0.9209)->.here; area.here["admin_level"]["name"]; out tags qt;""" },
        { nameof(ExampleQueries.CountyOutline), """[out:json]; rel(id:8485220); out body geom qt;""" },
        { nameof(ExampleQueries.Buildings), """[out:json]; way["building"](52.47,-0.93,52.485,-0.91); out body geom qt;""" },
        { nameof(ExampleQueries.CyclingRoutes), """[out:json]; way["highway"="cycleway"](52.47,-0.93,52.485,-0.91); ( ._; way["highway"]["bicycle"="designated"](52.47,-0.93,52.485,-0.91); ); make total_length metres=sum(length())->.total_length; .total_length out tags; out body geom qt;""" },
        { nameof(ExampleQueries.RoadsWithSpeedLimit), """[out:json]; way["highway"]["maxspeed"="20 mph"](area:3608485220); out body geom qt;""" },
        { nameof(ExampleQueries.HeightLimits), """[out:json]; way["highway"]["maxheight"](area:3608485220); out tags center qt;""" },
        { nameof(ExampleQueries.DrivableRoads), """[out:json]; way["highway"~"^(motorway|trunk|primary|secondary|tertiary|unclassified|residential|road|motorway_link|trunk_link|primary_link|secondary_link|tertiary_link|living_street|service)$"]["access"!~"^(no|private)$"](52.47,-0.93,52.485,-0.91); ( ._; ._ >; ); out body qt;""" },
        { nameof(ExampleQueries.BusStopsOnRoutes), """[out:json]; rel["type"="route"]["route"="bus"](52.47,-0.93,52.485,-0.91); node(r)["highway"="bus_stop"](52.47,-0.93,52.485,-0.91); out body qt;""" },
        { nameof(ExampleQueries.DeadEnds), """[out:json]; way["highway"](52.47,-0.93,52.485,-0.91)->.roads; node(way_link.roads:1-1)(52.47,-0.93,52.485,-0.91); out body qt;""" },
        { nameof(ExampleQueries.UnnamedStreets), """[out:json]; way["highway"="residential"][!"name"](area:3608485220); out tags center qt;""" },
        { nameof(ExampleQueries.LongWalks), """[out:json]; rel["route"~"^(hiking|foot)$"](if:length()>10000)(area:3608485220); out tags qt;""" },
        { nameof(ExampleQueries.BuildingCount), """[out:json][timeout:30]; way["building"](area:3608485220); out count;""" },
    };

    public static IEnumerable<object[]> Names => typeof(ExampleQueries).GetMethods()
        .Where(x => x.ReturnType == typeof(OverpassQueryBuilder)).Select(x => new object[] { x.Name });

    [Theory, MemberData(nameof(Expected))]
    public void Example_ShouldBuild(string name, string expected)
    {
        //Line breaks and indents only make queries easier to read
        Assert.Equal(expected, string.Join(' ', GetQuery(name).Build().Split('\n').Select(x => x.Trim())));
    }

    [Fact]
    public void EveryExample_ShouldHaveExpectedQuery()
    {
        Assert.Equal(Names.Select(x => x[0]).Order(), Expected.Select(x => x[0]).Order());
    }

    [Theory, MemberData(nameof(Names))]
    [Trait("Category", "Integration")]
    [Trait("Server", "Local")]
    public async Task Example_FindsElements(string name)
    {
        var client = new OverpassClient(new HttpClient(), new OverpassClientOptions
        {
            Endpoints = [new Uri("http://127.0.0.1:12345/api/interpreter")],
            MaxRetries = 1
        });

        var result = await client.GetAsync(GetQuery(name));

        Assert.NotEmpty(result.Elements!);
        Assert.All(result.Counts, count => Assert.True(count.Total > 0));
        Assert.All(result.TotalLengths, length => Assert.True(length > 0));
    }

    /// <summary>
    /// The examples people copy are the ones that are tested
    /// </summary>
    [Fact]
    public void Documentation_ShouldHaveTheSameExamples()
    {
        var code = Regex.Matches(Read("ExampleQueries.cs"), @"\(\) => (new OverpassQueryBuilder.*?;)\n\n?(?=    public|\})", RegexOptions.Singleline);
        var documentation = Regex.Matches(Read("../docs/examples.md"), @"```csharp\nvar query = (.*?;)\n```", RegexOptions.Singleline);

        Assert.Equal(Names.Count(), code.Count);
        Assert.Equal(code.Select(x => x.Groups[1].Value.Replace("\n    ", "\n")).Order(), documentation.Select(x => x.Groups[1].Value).Order());
    }

    private static OverpassQueryBuilder GetQuery(string name) => (OverpassQueryBuilder)typeof(ExampleQueries).GetMethod(name)!.Invoke(null, null)!;

    private static string Read(string path, [CallerFilePath] string thisFile = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(thisFile)!, path)).ReplaceLineEndings("\n");
}
