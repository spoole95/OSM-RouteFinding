# Example queries

Ready-made queries for common tasks. Copy one and change the tags and location. The [guide](queries.md) explains each method,
and [map features](https://wiki.openstreetmap.org/wiki/Map_features) lists the tags to look for.

- [Find places](#find-places): [nearby](#cafes-near-a-point), [opening hours](#supermarkets-with-opening-hours),
  [accessible toilets](#wheelchair-accessible-toilets), [EV charging](#electric-car-charging-points),
  [by a canal](#pubs-by-a-canal), [inside parks](#playgrounds-in-parks), [where am I](#what-area-is-a-point-in)
- [Draw a map](#draw-a-map): [county outline](#outline-of-a-county), [buildings](#buildings),
  [cycling routes](#cycling-routes-and-their-total-length)
- [Roads and transport](#roads-and-transport): [drivable roads](#roads-open-to-cars), [by name](#streets-by-name),
  [speed limits](#roads-with-a-speed-limit), [height limits](#height-limits), [bus stops](#stops-on-bus-routes),
  [dead ends](#dead-ends), [long walks](#long-walking-routes)
- [Check the data](#check-the-data): [size of a query](#size-of-a-query), [missing names](#streets-without-a-name)

The examples use these. `8485220` is the id of the Leicestershire boundary, see
[look inside a named place](queries.md#look-inside-a-named-place) to find others.

```csharp
using OverpassNet;
using OverpassNet.Entities;
using OverpassNet.Query;

var client = new OverpassClient(new HttpClient());
var box = new BoundingBox(South: 52.47, West: -0.93, North: 52.485, East: -0.91); //Market Harborough
```

Run any of them with `await client.GetAsync(query)`.

## Find places

Places can be mapped as a point or an outline, so these use `AllTypes`, and `Center` to get one position for either.

### Cafes near a point

Within 1000 metres, in a straight line:

```csharp
var query = new OverpassQueryBuilder()
    .AllTypes(place => place.WithTag("amenity", "cafe").Around(1000, 52.4777, -0.9209))
    .Output(geometry: OutputGeometry.Center);
```

```csharp
var result = await client.GetAsync(query);

foreach (var cafe in result.Elements!)
{
    var position = cafe is Node node ? new Coordinate(node.Lat, node.Lon) : cafe.Center!.Value;
    Console.WriteLine($"{cafe}: {position.Lat}, {position.Lon}");
}
```

### Supermarkets with opening hours

Each `WithTag` has to match, so this leaves out any without opening hours:

```csharp
var query = new OverpassQueryBuilder()
    .AllTypes(shop => shop.WithTag("shop", "supermarket").WithTag("opening_hours").InBox(box))
    .Output(OutputDetail.Tags, OutputGeometry.Center);
```

```csharp
var result = await client.GetAsync(query);

foreach (var shop in result.Elements!)
{
    Console.WriteLine($"{shop}: {shop.Tags!["opening_hours"]}");
}
```

### Wheelchair accessible toilets

`WithoutTag` with a value keeps places that don't have the tag at all, as most don't say who can use them:

```csharp
var query = new OverpassQueryBuilder()
    .AllTypes(toilet => toilet
        .WithTag("amenity", "toilets")
        .WithTag("wheelchair", "yes", "designated")
        .WithoutTag("access", "private", "customers")
        .InAreaOfRelation(8485220))
    .Output(geometry: OutputGeometry.Center);
```

### Electric car charging points

```csharp
var query = new OverpassQueryBuilder()
    .AllTypes(point => point.WithTag("amenity", "charging_station").InAreaOfRelation(8485220))
    .Output(geometry: OutputGeometry.Center);
```

### Pubs by a canal

Within 100 metres of any canal in the county:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("waterway", "canal").InAreaOfRelation(8485220), into: "canals")
    .AllTypes(pub => pub.WithTag("amenity", "pub").AroundSet(100, "canals"))
    .Output(geometry: OutputGeometry.Center);
```

### Playgrounds in parks

`ToAreas` turns outlines into areas you can look inside:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("leisure", "park").InAreaOfRelation(8485220))
    .ToAreas(into: "parks")
    .AllTypes(playground => playground.WithTag("leisure", "playground").InArea("parks"))
    .Output(geometry: OutputGeometry.Center);
```

### What area is a point in

The district, county and region around a point:

```csharp
var query = new OverpassQueryBuilder()
    .AreasAt(52.4777, -0.9209, into: "here")
    .Areas(area => area.InSet("here").WithTag("admin_level").WithTag("name"))
    .Output(OutputDetail.Tags);
```

```csharp
var result = await client.GetAsync(query);

//Higher levels are smaller areas
foreach (var area in result.Areas.Values.OrderByDescending(x => int.Parse(x.Tags!["admin_level"])))
{
    Console.WriteLine(area);
}
```

## Draw a map

These use `Full` geometry, so each element has every position needed to draw it. Remember to
[credit OpenStreetMap](../LICENSE-DATA.md) on the map.

### Outline of a county

```csharp
var query = new OverpassQueryBuilder()
    .Relations(relation => relation.WithId(8485220))
    .Output(geometry: OutputGeometry.Full);
```

```csharp
var result = await client.GetAsync(query);

//The outline is made of many ways, which aren't always in order
foreach (var line in result.Relations.Values.Single().Members!.Where(x => x.Role == "outer"))
{
    Console.WriteLine($"{line.Geometry!.Count} points");
}
```

### Buildings

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("building").InBox(box))
    .Output(geometry: OutputGeometry.Full);
```

```csharp
var result = await client.GetAsync(query);

foreach (var building in result.Ways.Values)
{
    var points = building.Geometry!.Select(x => $"{x!.Value.Lat},{x.Value.Lon}");
    Console.WriteLine($"{building}: {string.Join(" ", points)}");
}
```

### Cycling routes and their total length

A query can have several outputs. `Union` only includes a way once, even if it matches both:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway", "cycleway").InBox(box))
    .Union(other => other.Ways(way => way.WithTag("highway").WithTag("bicycle", "designated").InBox(box)))
    .OutputTotalLength()
    .Output(geometry: OutputGeometry.Full);
```

```csharp
var result = await client.GetAsync(query);

Console.WriteLine($"{result.Ways.Count} cycling routes, {result.TotalLengths.Single() / 1000:0.0} km");
```

## Roads and transport

### Roads open to cars

With their nodes, ready to prepare for finding routes with `OverpassNet.Routing`:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way
        .WithTag("highway")
        .WithoutTag("highway", "footway", "path", "cycleway", "bridleway", "steps", "pedestrian")
        .WithoutTag("access", "no", "private")
        .InBox(box))
    .IncludeMembers()
    .Output();
```

### Streets by name

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").WithTagMatching("name", "church", ignoreCase: true).InBox(box))
    .Output(OutputDetail.Tags, OutputGeometry.Center);
```

### Roads with a speed limit

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").WithTag("maxspeed", "20 mph").InAreaOfRelation(8485220))
    .Output(geometry: OutputGeometry.Full);
```

### Height limits

Mostly under bridges. The values are text people have entered, such as `4.2`, `13'6"` or `default`:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").WithTag("maxheight").InAreaOfRelation(8485220))
    .Output(OutputDetail.Tags, OutputGeometry.Center);
```

```csharp
var result = await client.GetAsync(query);

foreach (var limit in result.Ways.Values)
{
    Console.WriteLine($"{limit}: {limit.Tags!["maxheight"]}");
}
```

### Stops on bus routes

```csharp
var query = new OverpassQueryBuilder()
    .Relations(route => route.WithTag("type", "route").WithTag("route", "bus").InBox(box))
    .Nodes(stop => stop.PartOfRelations().WithTag("highway", "bus_stop").InBox(box))
    .Output();
```

### Dead ends

Points joined to only one other. The second `InBox` leaves out roads that only end because they leave the box:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").InBox(box), into: "roads")
    .Nodes(node => node.WithWayLinks(1, 1, set: "roads").InBox(box))
    .Output();
```

### Long walking routes

Over 10 km, and at least partly in the county:

```csharp
var query = new OverpassQueryBuilder()
    .Relations(route => route.WithTag("route", "hiking", "foot").LongerThan(10_000).InAreaOfRelation(8485220))
    .Output(OutputDetail.Tags);
```

## Check the data

### Size of a query

Count first, to see if an area is too big to load:

```csharp
var query = new OverpassQueryBuilder()
    .WithTimeout(TimeSpan.FromSeconds(30))
    .Ways(way => way.WithTag("building").InAreaOfRelation(8485220))
    .OutputCount();
```

```csharp
var result = await client.GetAsync(query);

Console.WriteLine($"{result.Counts.Single().Total} buildings");
```

### Streets without a name

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway", "residential").WithoutTag("name").InAreaOfRelation(8485220))
    .Output(OutputDetail.Tags, OutputGeometry.Center);
```
