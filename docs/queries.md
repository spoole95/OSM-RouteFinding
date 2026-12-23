# Writing queries

How to ask for OpenStreetMap data with `OverpassQueryBuilder`. You only need C#, not the Overpass query language. If you
already know that language, see [for Overpass users](#for-overpass-users).

Looking for something to copy? See the [example queries](examples.md).

- [Quick start](#quick-start)
- [How a query works](#how-a-query-works)
- [Select elements](#select-elements)
- [Filter by tag](#filter-by-tag)
- [Filter by location](#filter-by-location)
- [Filter by id, link, shape or change](#filter-by-id-link-shape-or-change)
- [Follow links](#follow-links)
- [Combine results](#combine-results)
- [Choose what is returned](#choose-what-is-returned)
- [Read the results](#read-the-results)
- [Settings](#settings)
- [When a query goes wrong](#when-a-query-goes-wrong)
- [Raw Overpass queries](#raw-overpass-queries)
- [For Overpass users](#for-overpass-users)

The examples use these:

```csharp
using OverpassNet;
using OverpassNet.Entities;
using OverpassNet.Query;
using OverpassNet.Tags;

var client = new OverpassClient(new HttpClient());
var box = new BoundingBox(South: 52.47, West: -0.93, North: 52.485, East: -0.91);
```

## Quick start

Find the pubs in a town:

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .Nodes(node => node.WithTag(Amenity.Pub).InBox(box))
    .Output());

foreach (var pub in result.Nodes.Values)
{
    Console.WriteLine($"{pub} is at {pub.Lat}, {pub.Lon}");
}
```

To see a query on a map, paste the result of `query.Build()` into [overpass turbo](https://overpass-turbo.eu).

## How a query works

OpenStreetMap has three types of element. Each has an id and **tags**, which are pairs of text such as `highway=primary`.
The [map features](https://wiki.openstreetmap.org/wiki/Map_features) page lists the tags people use.

| Element | What it is | Examples |
|---|---|---|
| Node | A single point | Bus stop, tree, a bend in a road |
| Way | A line or outline, made of nodes | Road, river, building |
| Relation | A group of elements | Bus route, county boundary |

A query is a list of steps that run in order. **Each step replaces the previous results with its own**, and nothing is
returned until an `Output` step.

To keep results for later, give them a name with `into`. This stores them in a *set*, and leaves the previous results alone:

```csharp
var query = new OverpassQueryBuilder()
    .Nodes(node => node.WithTag(Amenity.Pub).InBox(box), into: "pubs")
    .Ways(way => way.WithTag("highway").AroundSet(50, "pubs"))
    .Output();
```

Methods that take a set use the previous results when you leave it out.

## Select elements

| Method | Selects |
|---|---|
| `Nodes(filter)` | Nodes |
| `Ways(filter)` | Ways |
| `Relations(filter)` | Relations |
| `AllTypes(filter)` | Nodes, ways and relations |
| `Areas(filter)` | [Areas](#look-inside-a-named-place) to look inside |
| `AreasAt(lat, lon)` | Every area around a point, such as its town and county |

Use `AllTypes` for places. A pub can be mapped as a node or as the outline of its building.

An element has to match **every** filter you chain. Always limit where to look, or give ids. Otherwise the server would
search the whole planet and probably time out, so you get an error before it is sent. To search
[everywhere on purpose](#search-everywhere), add `Anywhere()`.

## Filter by tag

Common tags are ready to use, with suggestions as you type:

| Class | For |
|---|---|
| `Highway` | Roads, paths and things found along them |
| `Amenity` | Useful places and facilities |
| `Shop` | Places that sell goods or services |
| `Tourism` | Places to visit and stay |
| `Leisure` | Places for sport and free time |
| `Natural` | Natural land and water features |
| `Waterway` | Flowing water, and things found along it |
| `Railway` | Railway lines, and things found along them |
| `PublicTransport` | Public transport stops, for any type of vehicle |
| `Building` | Types of building. Most only have the value yes |
| `Landuse` | What land is used for |
| `Barriers` | Things that block or control a way through |
| `Historic` | Places of historic interest |
| `Surface` | What a road, path or area is made of |
| `Access` | Who can use something. Kinds of transport also have their own tags, such as foot, bicycle and motor_vehicle |

Use `|` for any of several tags. `Highway` also has groups you can use the same way: `Roads`, `LinkRoads`, `ForCars`, `Paths`
and `SpecialRoads`.

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag(Highway.Paths | Highway.Pedestrian).WithoutTag(Surface.Mud | Surface.Grass).InBox(box))
    .Output();
```

To leave some out of a group, use `& ~`, the same as with C# flags. Or chain `WithoutTag`, which finds the same elements:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag(Highway.Paths & ~Highway.Steps).InBox(box))
    .Output();

var sameQuery = new OverpassQueryBuilder()
    .Ways(way => way.WithTag(Highway.Paths).WithoutTag(Highway.Steps).InBox(box))
    .Output();
```

**`&` only works with `~`.** An element has one value for each key, so nothing is both `Highway.Primary` and
`Highway.Secondary`. With flags, `&` between any two different tags would also leave nothing, even
`Highway.Residential & Surface.Asphalt`, which looks like it should find asphalt streets. It doesn't compile, so that it
can't quietly find nothing. To match two different tags, chain them:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag(Highway.Residential).WithTag(Surface.Asphalt).InBox(box))
    .Output();
```

| To match | Use |
|---|---|
| Either tag | `WithTag(a \| b)` |
| Both tags | `WithTag(a).WithTag(b)` |
| A group, without some of it | `WithTag(group & ~a)` or `WithTag(group).WithoutTag(a)` |
| Anything without a tag | `WithoutTag(a)` |

For anything else, use text. These are the same:

```csharp
var query = new OverpassQueryBuilder()
    .AllTypes(place => place.WithTag("amenity", "dojo").InBox(box))
    .Union(other => other.AllTypes(place => place.WithTag(new Tag("amenity", "dojo")).InBox(box)))
    .Output();
```

| Method | Matches elements |
|---|---|
| `WithTag("name")`, `WithTag(Highway.Key)` | With the tag, whatever its value |
| `WithTag(Highway.Primary)` | With this value. The same as `WithTag("highway", "primary")` |
| `WithTag(Highway.Primary \| Highway.Secondary)` | With either. They need the same key, otherwise use [`Union`](#combine-results) |
| `WithoutTag("name")` | Without the tag |
| `WithoutTag(Access.Private)` | Without this value, **including those without the tag** |
| `WithTagMatching("name", "^North")` | With a value matching a pattern |
| `WithoutTagMatching("name", "^North")` | Without a value matching a pattern |
| `WithAnyTagMatching("^name", "Leicester")` | With any key and value matching patterns |

Keys and values are case sensitive. The `Matching` methods can ignore case:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way
        .WithTag(Highway.Primary | Highway.Residential)
        .WithoutTag(Access.Private)
        .WithTagMatching("name", "road$", ignoreCase: true)
        .InBox(box))
    .Output();
```

Patterns are POSIX regular expressions, which run on the server. Use `[0-9]` rather than `\d`. Special characters in
ordinary values are escaped for you.

## Filter by location

| Method | Matches elements |
|---|---|
| `InBox(box)` | In a box |
| `InPolygon(corners)` | In a shape |
| `Around(200, lat, lon)` | Within 200 metres of a point |
| `AroundLine(200, points)` | Within 200 metres of a line, such as a route |
| `AroundSet(200, "pubs")` | Within 200 metres of anything in a set |
| `InArea("town")` | In the areas in a set |
| `InAreaOfRelation(8485220)` | In a boundary, by its relation id |
| `OutlineOfArea("town")` | The way or relation an area was made from |
| `Anywhere()` | On the whole planet. [Only for rare tags](#search-everywhere) |

Ways and relations only need to be partly inside to match.

Latitude must be from -90 to 90, longitude from -180 to 180, and distances can't be negative. For a box that crosses the
date line, west is greater than east, such as `InBox(-20, 170, -10, -170)` around Fiji.

### Look inside a named place

If you know the id of the boundary, use it. It is the number in its openstreetmap.org address, such as
`openstreetmap.org/relation/8485220` for Leicestershire:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag(Waterway.Canal).InAreaOfRelation(8485220))
    .Output();
```

Otherwise find it by name. Places can share a name, and every match is used, so add other tags where you can:

```csharp
var query = new OverpassQueryBuilder()
    .Areas(area => area.WithTag("name", "City of Leicester").WithTag("boundary", "administrative"), into: "city")
    .Nodes(node => node.WithTag(Amenity.Library).InArea("city"))
    .Output();
```

Not every place has an area. Many towns are only a node, so use a box or distance for those.

### Search everywhere

A query without a location is an error, as it is usually a mistake. `Areas` and [raw queries](#raw-overpass-queries) aren't
checked. If a tag is rare enough to search the whole planet for, allow it with `Anywhere()`:

```csharp
var query = new OverpassQueryBuilder()
    .AllTypes(place => place.WithTag("name", "Market Harborough").WithTag("railway", "station").Anywhere())
    .Output();
```

This is slow, and public servers are shared, so use a location whenever you can.

## Filter by id, link, shape or change

| Method | On | Matches elements |
|---|---|---|
| `WithId(1, 2)` | Any | With any of these ids |
| `InSet("a")` | Any | In a set. Use it twice for elements in both |
| `PartOfWays("roads")` | Nodes | Along the ways in a set |
| `PartOfRelations("route", "stop")` | Any | Members of the relations in a set, with an optional role |
| `ContainingNodes("stops")` | Ways, relations | That contain a node in a set |
| `ContainingWays("roads")` | Relations | That contain a way in a set |
| `ContainingRelations("routes")` | Relations | That contain a relation in a set |
| `PartOfWayCount(2, 4, "roads")` | Nodes | On 2 to 4 of the ways in a set |
| `WithWayLinks(3, set: "roads")` | Nodes | Joined to 3 or more others: junctions |
| `LongerThan(500)`, `ShorterThan(500)` | Ways, relations | Longer or shorter than 500 metres |
| `IsClosed()` | Ways | That end where they start, such as buildings |
| `ChangedSince(date)` | Any | Last changed after a date * |
| `ChangedBetween(from, to)` | Any | Changed between two dates ** |
| `LastChangedBy("name")` | Any | Last changed by a user, by name or id * |

\* Needs a server that stores metadata. ** Needs a server that stores history. The main public server has both.
The [local server](../OverpassServer/README.md) in this repository has neither.
Use the user and date filters with a small box, as they can need a lot of the server's memory.

Find the road junctions in a town:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").InBox(box), into: "roads")
    .Nodes(node => node.WithWayLinks(3, set: "roads"))
    .Output();
```

## Follow links

A way only has the **ids** of its nodes, not their positions. To draw it or find a route, you need the nodes as well.

| Method | Results |
|---|---|
| `IncludeMembers()` | The previous results **and** what they are made of |
| `Members()` | **Only** what they are made of |
| `IncludeParents()` | The previous results **and** the ways and relations containing them |
| `Parents()` | **Only** the ways and relations containing them |

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").InBox(box))
    .IncludeMembers()
    .Output();
```

`Members` and `Parents` can also follow relations inside relations, with `includeNestedRelations: true` (`>>` and `<<`).

If you only want to draw the ways, [full geometry](#choose-what-is-returned) is simpler.

## Combine results

`Union` and `Except` work like they do in LINQ, on the previous results:

| Method | Results |
|---|---|
| `Union(other)` | The previous results and everything the other steps find, once each |
| `Except(other)` | The previous results, without what the other steps find |
| `InSet("a").InSet("b")` | Elements in both sets |
| `From("a")` | Goes back to a stored set |
| `ToAreas()` | The areas made from relations or ways |

```csharp
var foodOrBeds = new OverpassQueryBuilder()
    .AllTypes(place => place.WithTag(Amenity.Restaurant | Amenity.Cafe).InBox(box))
    .Union(other => other.AllTypes(place => place.WithTag(Tourism.Hotel).InBox(box)))
    .Output();

var roadsAwayFromTheStation = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").InBox(box))
    .Except(other => other.Ways(way => way.WithTag("highway").Around(500, 52.4801, -0.9095)))
    .Output();
```

## Choose what is returned

`Output` returns the previous results. All of its options can be left out.

| `detail` | Returns |
|---|---|
| `Body` (default) | Tags, positions of nodes, node ids of ways and members of relations |
| `Ids` | Only ids |
| `Tags` | Ids and tags |
| `Skeleton` | `Body` without tags |
| `Metadata` | `Body`, and who last changed it and when. Needs a server that stores metadata |

| `geometry` | Adds to ways and relations |
|---|---|
| `None` (default) | Nothing |
| `Center` | One point in the middle, for a marker |
| `Bounds` | The box around it |
| `Full` | Every position, for drawing |

| Option | Does |
|---|---|
| `order: OutputOrder.Id` | Sorts by id. The default groups by location, which is faster |
| `limit: 10` | Returns up to 10 elements |
| `within: box` | With `Full`, only returns positions in a box |
| `from: "roads"` | Returns a stored set |

Put a marker on every place to eat:

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .AllTypes(place => place.WithTag(Amenity.Restaurant).InBox(box))
    .Output(OutputDetail.Tags, OutputGeometry.Center));

foreach (var place in result.Elements!)
{
    //Nodes already have a position, so only ways and relations have a center
    var position = place is Node node ? new Coordinate(node.Lat, node.Lon) : place.Center;
    Console.WriteLine($"{place}: {position}");
}
```

To get a total instead of the elements, which is much quicker for large areas:

| Method | Returns |
|---|---|
| `OutputCount()` | How many elements there are. Read it from `Counts` |
| `OutputTotalLength()` | Their total length in metres. Read it from `TotalLengths` |

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").InBox(box))
    .OutputCount()
    .OutputTotalLength());

Console.WriteLine($"{result.Counts.Single().Ways} roads, {result.TotalLengths.Single() / 1000:0.0} km");
```

## Read the results

| Property | Contains |
|---|---|
| `Elements` | Everything, in the order it was returned |
| `Nodes`, `Ways`, `Relations`, `Areas` | Elements of each type, by id |
| `Bounds` | The box around every node returned, such as to fit a map to it |
| `Counts`, `TotalLengths` | Result of each `OutputCount` and `OutputTotalLength` |
| `Derived` | Elements created by a [raw query](#raw-overpass-queries) |
| `Copyright`, `Attribution`, `License` | Credit for the data. [Show it with the data](../LICENSE-DATA.md) |

The lookups are worked out the first time you use them, then kept.

Check the tags of an element with `HasTag`, or read any of them from `Tags`:

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .Ways(way => way.WithTag(Highway.Key).InBox(box))
    .Output(OutputDetail.Tags));

var paths = result.Ways.Values.Count(way => way.HasTag(Highway.Paths));
var lit = result.Ways.Values.Count(way => way.HasTag(new Tag("lit", "yes")));
Console.WriteLine($"{paths} paths, {lit} ways with lights");
```

Get the positions along each road, using the lookup by id:

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .Ways(way => way.WithTag(Highway.Primary).InBox(box))
    .IncludeMembers()
    .Output());

foreach (var road in result.Ways.Values)
{
    var nodes = road.Nodes.Select(id => result.Nodes[id]);
    Console.WriteLine($"{road}: {string.Join(" > ", nodes.Select(x => $"{x.Lat},{x.Lon}"))}");
}
```

Once you have the elements, use C# and LINQ for the rest. Count the roads of each type:

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").InBox(box))
    .Output(OutputDetail.Tags));

foreach (var type in result.Ways.Values.GroupBy(way => way.Tags!["highway"]))
{
    Console.WriteLine($"{type.Key}: {type.Count()}");
}
```

## Settings

These apply to the whole query, wherever you put them.

| Method | Does |
|---|---|
| `WithTimeout(time)` | Lets the query run for longer than 180 seconds, or stops it sooner |
| `WithMaxMemory(bytes)` | Lets the query use more than 512MB of memory |
| `WithinBox(box)` | Limits every step that has no location of its own |
| `AsOf(date)` | Uses the map as it was on a date. Needs a server that stores history |

`WithTimeout` is how long the **server** may take. Your app stops waiting after `HttpClient.Timeout`, 100 seconds unless you
change it, so set that higher than the query's timeout.

## When a query goes wrong

| You see | Why |
|---|---|
| `ArgumentException` or `InvalidOperationException` | A mistake found before sending, such as an impossible latitude, no location, or no `Output` |
| `OverpassException` with `IsTransient` true | The server was still busy after several tries. Try again later |
| `OverpassException` with `IsTransient` false | The server rejected the query, or it ran out of time or memory. The message says which |
| No results | Check the tags on openstreetmap.org, and that the location is right. The server's data may also not cover it |

## Raw Overpass queries

You can write any part of a query, or all of it, in the
[Overpass query language](https://wiki.openstreetmap.org/wiki/Overpass_API/Overpass_QL). Use this for things that have no
method, such as loops and calculations:

```csharp
//A filter
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").InBox(box).Raw("(if:count_tags() > 5)"))
    .Output();

//A step. The elements it creates are in Derived
var names = await client.GetAsync(new OverpassQueryBuilder()
    .Ways(way => way.WithTag(Highway.Primary).InBox(box))
    .Raw("convert road name=t[\"name\"], metres=length();")
    .Output());

//A whole query
var result = await client.GetAsync("node(25626681); out;");
```

> **Never put text from your users in a raw query**, even with `$"..."`. It is sent as it is, so they could change what the
> query does. The other methods are safe, as they escape text for you.
>
> Raw queries aren't checked before they are sent. Overpass can only read data, so a bad one can't change the map. The
> server rejects mistakes with an `OverpassException`, but a very large query can still slow it down, or get your app
> blocked by a public server.

Results are always JSON, as that is all the client reads, so any `[out:...]` setting is replaced. The `diff` and `adiff`
settings are not supported, nor are overpass turbo shortcuts such as `{{bbox}}`.

## For Overpass users

What each method creates. `query.Build()` shows the whole query.

| Method | Overpass QL |
|---|---|
| `Nodes(filter)` | `node` |
| `Ways(filter)` | `way` |
| `Relations(filter)` | `rel` |
| `AllTypes(filter)` | `nwr` |
| `Areas(filter)` | `area` |
| `AreasAt(lat, lon)` | `is_in(lat,lon)` |
| `WithTag("name")` | `["name"]` |
| `WithTag(Highway.Primary)` | `["highway"="primary"]` |
| `WithTag(Highway.Primary \| Highway.Secondary)` | `["highway"~"^(primary\|secondary)$"]` |
| `WithoutTag("name")` | `[!"name"]` |
| `WithoutTag(Access.Private)` | `["access"!="private"]` |
| `WithTagMatching("name", "^North")` | `["name"~"^North"]` |
| `WithoutTagMatching("name", "^North")` | `["name"!~"^North"]` |
| `WithAnyTagMatching("^name", "Leicester")` | `[~"^name"~"Leicester"]` |
| `InBox(box)` | `(south,west,north,east)` |
| `InPolygon(corners)` | `(poly:"lat lon ...")` |
| `Around(200, lat, lon)` | `(around:200,lat,lon)` |
| `AroundLine(200, points)` | `(around:200,lat,lon,lat,lon)` |
| `AroundSet(200, "pubs")` | `(around.pubs:200)` |
| `InArea("town")` | `(area.town)` |
| `InAreaOfRelation(8485220)` | `(area:3608485220)` |
| `OutlineOfArea("town")` | `(pivot.town)` |
| `Anywhere()` | Nothing, it only allows a query without a location |
| `WithId(1, 2)` | `(id:1,2)` |
| `InSet("a")` | `.a` |
| `PartOfWays("roads")` | `(w.roads)` |
| `PartOfRelations("route", "stop")` | `(r.route:"stop")` |
| `ContainingNodes("stops")` | `(bn.stops)` |
| `ContainingWays("roads")` | `(bw.roads)` |
| `ContainingRelations("routes")` | `(br.routes)` |
| `PartOfWayCount(2, 4, "roads")` | `(way_cnt.roads:2-4)` |
| `WithWayLinks(3, set: "roads")` | `(way_link.roads:3-)` |
| `LongerThan(500)`, `ShorterThan(500)` | `(if:length()>500)` |
| `IsClosed()` | `(if:is_closed())` |
| `ChangedSince(date)` | `(newer:"date")` |
| `ChangedBetween(from, to)` | `(changed:"from","to")` |
| `LastChangedBy("name")` | `(user:"name")`, `(uid:1)` |
| `IncludeMembers()` | `(._;>;)` |
| `Members()` | `>` |
| `IncludeParents()` | `(._;<;)` |
| `Parents()` | `<` |
| `Union(other)` | `(._; ...;)` |
| `Except(other)` | `(._; - ...;)` |
| `InSet("a").InSet("b")` | `way.a.b` |
| `From("a")` | `.a->._` |
| `ToAreas()` | `map_to_area` |
| `Output(OutputDetail.Body)` | `out body` |
| `Output(OutputDetail.Ids)` | `out ids` |
| `Output(OutputDetail.Tags)` | `out tags` |
| `Output(OutputDetail.Skeleton)` | `out skel` |
| `Output(OutputDetail.Metadata)` | `out meta` |
| `Output(geometry: OutputGeometry.Center)` | `center` |
| `Output(geometry: OutputGeometry.Bounds)` | `bb` |
| `Output(geometry: OutputGeometry.Full)` | `geom` |
| `Output(order: OutputOrder.Id)` | `asc` instead of `qt` |
| `Output(limit: 10)` | `10` |
| `Output(within: box)` | `geom(box)` |
| `Output(from: "roads")` | `.roads out` |
| `OutputCount()` | `out count` |
| `OutputTotalLength()` | `make x metres=sum(length())` |
| `WithTimeout(time)` | `[timeout:60]` |
| `WithMaxMemory(bytes)` | `[maxsize:1073741824]` |
| `WithinBox(box)` | `[bbox:...]` |
| `AsOf(date)` | `[date:"..."]` |
