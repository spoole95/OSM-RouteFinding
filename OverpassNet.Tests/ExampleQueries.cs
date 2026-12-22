using OverpassNet.Entities;
using OverpassNet.Query;

namespace OverpassNet.Tests;

/// <summary>
/// The queries in docs/examples.md, which has to be updated when these change
/// </summary>
public static class ExampleQueries
{
    private static readonly BoundingBox box = new(South: 52.47, West: -0.93, North: 52.485, East: -0.91);

    public static OverpassQueryBuilder CafesNearby() => new OverpassQueryBuilder()
        .AllTypes(place => place.WithTag("amenity", "cafe").Around(1000, 52.4777, -0.9209))
        .Output(geometry: OutputGeometry.Center);

    public static OverpassQueryBuilder SupermarketsWithOpeningHours() => new OverpassQueryBuilder()
        .AllTypes(shop => shop.WithTag("shop", "supermarket").WithTag("opening_hours").InBox(box))
        .Output(OutputDetail.Tags, OutputGeometry.Center);

    public static OverpassQueryBuilder AccessibleToilets() => new OverpassQueryBuilder()
        .AllTypes(toilet => toilet
            .WithTag("amenity", "toilets")
            .WithTag("wheelchair", "yes", "designated")
            .WithoutTag("access", "private", "customers")
            .InAreaOfRelation(8485220))
        .Output(geometry: OutputGeometry.Center);

    public static OverpassQueryBuilder ChargingPoints() => new OverpassQueryBuilder()
        .AllTypes(point => point.WithTag("amenity", "charging_station").InAreaOfRelation(8485220))
        .Output(geometry: OutputGeometry.Center);

    public static OverpassQueryBuilder StreetsByName() => new OverpassQueryBuilder()
        .Ways(way => way.WithTag("highway").WithTagMatching("name", "church", ignoreCase: true).InBox(box))
        .Output(OutputDetail.Tags, OutputGeometry.Center);

    public static OverpassQueryBuilder PubsByTheCanal() => new OverpassQueryBuilder()
        .Ways(way => way.WithTag("waterway", "canal").InAreaOfRelation(8485220), into: "canals")
        .AllTypes(pub => pub.WithTag("amenity", "pub").AroundSet(100, "canals"))
        .Output(geometry: OutputGeometry.Center);

    public static OverpassQueryBuilder PlaygroundsInParks() => new OverpassQueryBuilder()
        .Ways(way => way.WithTag("leisure", "park").InAreaOfRelation(8485220))
        .ToAreas(into: "parks")
        .AllTypes(playground => playground.WithTag("leisure", "playground").InArea("parks"))
        .Output(geometry: OutputGeometry.Center);

    public static OverpassQueryBuilder WhereAmI() => new OverpassQueryBuilder()
        .AreasAt(52.4777, -0.9209, into: "here")
        .Areas(area => area.InSet("here").WithTag("admin_level").WithTag("name"))
        .Output(OutputDetail.Tags);

    public static OverpassQueryBuilder CountyOutline() => new OverpassQueryBuilder()
        .Relations(relation => relation.WithId(8485220))
        .Output(geometry: OutputGeometry.Full);

    public static OverpassQueryBuilder Buildings() => new OverpassQueryBuilder()
        .Ways(way => way.WithTag("building").InBox(box))
        .Output(geometry: OutputGeometry.Full);

    public static OverpassQueryBuilder CyclingRoutes() => new OverpassQueryBuilder()
        .Ways(way => way.WithTag("highway", "cycleway").InBox(box))
        .Union(other => other.Ways(way => way.WithTag("highway").WithTag("bicycle", "designated").InBox(box)))
        .OutputTotalLength()
        .Output(geometry: OutputGeometry.Full);

    public static OverpassQueryBuilder RoadsWithSpeedLimit() => new OverpassQueryBuilder()
        .Ways(way => way.WithTag("highway").WithTag("maxspeed", "20 mph").InAreaOfRelation(8485220))
        .Output(geometry: OutputGeometry.Full);

    public static OverpassQueryBuilder HeightLimits() => new OverpassQueryBuilder()
        .Ways(way => way.WithTag("highway").WithTag("maxheight").InAreaOfRelation(8485220))
        .Output(OutputDetail.Tags, OutputGeometry.Center);

    public static OverpassQueryBuilder DrivableRoads() => new OverpassQueryBuilder()
        .Ways(way => way
            .WithTag("highway")
            .WithoutTag("highway", "footway", "path", "cycleway", "bridleway", "steps", "pedestrian")
            .WithoutTag("access", "no", "private")
            .InBox(box))
        .IncludeMembers()
        .Output();

    public static OverpassQueryBuilder BusStopsOnRoutes() => new OverpassQueryBuilder()
        .Relations(route => route.WithTag("type", "route").WithTag("route", "bus").InBox(box))
        .Nodes(stop => stop.PartOfRelations().WithTag("highway", "bus_stop").InBox(box))
        .Output();

    public static OverpassQueryBuilder DeadEnds() => new OverpassQueryBuilder()
        .Ways(way => way.WithTag("highway").InBox(box), into: "roads")
        .Nodes(node => node.WithWayLinks(1, 1, set: "roads").InBox(box))
        .Output();

    public static OverpassQueryBuilder UnnamedStreets() => new OverpassQueryBuilder()
        .Ways(way => way.WithTag("highway", "residential").WithoutTag("name").InAreaOfRelation(8485220))
        .Output(OutputDetail.Tags, OutputGeometry.Center);

    public static OverpassQueryBuilder LongWalks() => new OverpassQueryBuilder()
        .Relations(route => route.WithTag("route", "hiking", "foot").LongerThan(10_000).InAreaOfRelation(8485220))
        .Output(OutputDetail.Tags);

    public static OverpassQueryBuilder BuildingCount() => new OverpassQueryBuilder()
        .WithTimeout(TimeSpan.FromSeconds(30))
        .Ways(way => way.WithTag("building").InAreaOfRelation(8485220))
        .OutputCount();
}
