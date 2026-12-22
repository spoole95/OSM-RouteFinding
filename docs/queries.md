# Writing queries

How to ask for OpenStreetMap data with `OverpassQueryBuilder`. You don't need to know Overpass QL, but the equivalent is
shown beside each method so you can follow the
[Overpass wiki](https://wiki.openstreetmap.org/wiki/Overpass_API/Overpass_QL) too.

- [Quick start](#quick-start)
- [How a query works](#how-a-query-works)
- [Select elements](#select-elements)
- [Filter by tag](#filter-by-tag)
- [Filter by location](#filter-by-location)
- [Filter by id, link or change](#filter-by-id-link-or-change)
- [Follow links](#follow-links)
- [Combine results](#combine-results)
- [Choose what is returned](#choose-what-is-returned)
- [Read the results](#read-the-results)
- [Calculate values](#calculate-values)
- [Loops and conditions](#loops-and-conditions)
- [Settings](#settings)
- [When a query goes wrong](#when-a-query-goes-wrong)
- [Anything else in Overpass](#anything-else-in-overpass)

The examples use these:

```csharp
using OverpassNet;
using OverpassNet.Entities;
using OverpassNet.Query;

var client = new OverpassClient(new HttpClient());
var box = new BoundingBox(South: 52.47, West: -0.93, North: 52.485, East: -0.91);
```

## Quick start

Find the pubs in a town:

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .Nodes(node => node.WithTag("amenity", "pub").InBox(box))
    .Output());

foreach (var pub in result.Nodes.Values)
{
    Console.WriteLine($"{pub} is at {pub.Lat}, {pub.Lon}");
}
```

To see the Overpass QL, use `query.Build()`. You can paste it into [overpass turbo](https://overpass-turbo.eu) to see the
results on a map.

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
    .Nodes(node => node.WithTag("amenity", "pub").InBox(box), into: "pubs")
    .Ways(way => way.WithTag("highway").AroundSet(50, "pubs"))
    .Output();
```

Methods that take a set use the previous results when you leave it out.

## Select elements

| Method | Selects | Overpass QL |
|---|---|---|
| `Nodes(filter)` | Nodes | `node` |
| `Ways(filter)` | Ways | `way` |
| `Relations(filter)` | Relations | `rel` |
| `AllTypes(filter)` | Nodes, ways and relations | `nwr` |
| `Areas(filter)` | [Areas](#look-inside-a-named-place) to look inside | `area` |
| `AreasAt(lat, lon)` | Every area around a point, such as its town and county | `is_in(lat,lon)` |

Use `AllTypes` for places. A pub can be mapped as a node or as the outline of its building.

An element has to match **every** filter you chain. Always limit where to look, or give ids. Otherwise the server searches
the whole planet and will probably time out.

## Filter by tag

| Method | Matches elements | Overpass QL |
|---|---|---|
| `WithTag("name")` | With the tag, whatever its value | `["name"]` |
| `WithTag("highway", "primary")` | With this value | `["highway"="primary"]` |
| `WithTag("highway", "primary", "secondary")` | With any of these values | `["highway"~"^(primary\|secondary)$"]` |
| `WithoutTag("name")` | Without the tag | `[!"name"]` |
| `WithoutTag("access", "private")` | Without this value, **including those without the tag** | `["access"!="private"]` |
| `WithTagMatching("name", "^North")` | With a value matching a pattern | `["name"~"^North"]` |
| `WithoutTagMatching("name", "^North")` | Without a value matching a pattern | `["name"!~"^North"]` |
| `WithAnyTagMatching("^name", "Leicester")` | With any key and value matching patterns | `[~"^name"~"Leicester"]` |

Keys and values are case sensitive. The `Matching` methods can ignore case:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way
        .WithTag("highway", "primary", "residential")
        .WithoutTag("access", "private")
        .WithTagMatching("name", "road$", ignoreCase: true)
        .InBox(box))
    .Output();
```

Patterns are POSIX regular expressions, which run on the server. Use `[0-9]` rather than `\d`. Special characters in
ordinary values are escaped for you.

## Filter by location

| Method | Matches elements | Overpass QL |
|---|---|---|
| `InBox(box)` | In a box | `(south,west,north,east)` |
| `InPolygon(corners)` | In a shape | `(poly:"lat lon ...")` |
| `Around(200, lat, lon)` | Within 200 metres of a point | `(around:200,lat,lon)` |
| `AroundLine(200, points)` | Within 200 metres of a line, such as a route | `(around:200,lat,lon,lat,lon)` |
| `AroundSet(200, "pubs")` | Within 200 metres of anything in a set | `(around.pubs:200)` |
| `InArea("town")` | In the areas in a set | `(area.town)` |
| `InAreaOfRelation(8485220)` | In a boundary, by its relation id | `(area:3608485220)` |
| `OutlineOfArea("town")` | The way or relation an area was made from | `(pivot.town)` |

Ways and relations only need to be partly inside to match.

### Look inside a named place

If you know the id of the boundary, use it. It is the number in its openstreetmap.org address, such as
`openstreetmap.org/relation/8485220` for Leicestershire:

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("waterway", "canal").InAreaOfRelation(8485220))
    .Output();
```

Otherwise find it by name. Places can share a name, and every match is used, so add other tags where you can:

```csharp
var query = new OverpassQueryBuilder()
    .Areas(area => area.WithTag("name", "City of Leicester").WithTag("boundary", "administrative"), into: "city")
    .Nodes(node => node.WithTag("amenity", "library").InArea("city"))
    .Output();
```

Not every place has an area. Many towns are only a node, so use a box or distance for those.

## Filter by id, link or change

| Method | On | Matches elements | Overpass QL |
|---|---|---|---|
| `WithId(1, 2)` | Any | With any of these ids | `(id:1,2)` |
| `InSet("a")` | Any | In a set. Use it twice for elements in both | `.a` |
| `PartOfWays("roads")` | Nodes | Along the ways in a set | `(w.roads)` |
| `PartOfRelations("route", "stop")` | Any | Members of the relations in a set, with an optional role | `(r.route:"stop")` |
| `ContainingNodes("stops")` | Ways, relations | That contain a node in a set | `(bn.stops)` |
| `ContainingWays("roads")` | Relations | That contain a way in a set | `(bw.roads)` |
| `ContainingRelations("routes")` | Relations | That contain a relation in a set | `(br.routes)` |
| `PartOfWayCount(2, 4, "roads")` | Nodes | On 2 to 4 of the ways in a set | `(way_cnt.roads:2-4)` |
| `WithWayLinks(3, set: "roads")` | Nodes | Joined to 3 or more others: junctions | `(way_link.roads:3-)` |
| `Where("length() > 500")` | Any | Matching an [expression](#calculate-values) | `(if:length()>500)` |
| `ChangedSince(date)` | Any | Last changed after a date * | `(newer:"date")` |
| `ChangedBetween(from, to)` | Any | Changed between two dates ** | `(changed:"from","to")` |
| `LastChangedBy("name")` | Any | Last changed by a user, by name or id * | `(user:"name")`, `(uid:1)` |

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

| Method | Results | Overpass QL |
|---|---|---|
| `IncludeMembers()` | The previous results **and** what they are made of | `(._;>;)` |
| `Members()` | **Only** what they are made of | `>` |
| `IncludeParents()` | The previous results **and** the ways and relations containing them | `(._;<;)` |
| `Parents()` | **Only** the ways and relations containing them | `<` |

```csharp
var query = new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").InBox(box))
    .IncludeMembers()
    .Output();
```

`Members` and `Parents` can also follow relations inside relations, with `includeNestedRelations: true` (`>>` and `<<`).

If you only want to draw the ways, [full geometry](#choose-what-is-returned) is simpler.

## Combine results

| Method | Results | Overpass QL |
|---|---|---|
| `Union(steps)` | Everything found by any of the steps, once each | `(...; ...;)` |
| `Difference(steps, except)` | What the first steps find, without what the others do | `(...; - ...;)` |
| `InSet("a").InSet("b")` | Elements in both sets | `way.a.b` |
| `Set("a")` | Goes back to a stored set | `.a->._` |
| `ToAreas()` | The areas made from relations or ways | `map_to_area` |

```csharp
var foodOrBeds = new OverpassQueryBuilder()
    .Union(any => any
        .AllTypes(place => place.WithTag("amenity", "restaurant", "cafe").InBox(box))
        .AllTypes(place => place.WithTag("tourism", "hotel").InBox(box)))
    .Output();

var roadsAwayFromTheStation = new OverpassQueryBuilder()
    .Difference(
        roads => roads.Ways(way => way.WithTag("highway").InBox(box)),
        except => except.Ways(way => way.WithTag("highway").Around(500, 52.4801, -0.9095)))
    .Output();
```

## Choose what is returned

`Output` returns the previous results. All of its options can be left out.

| `detail` | Returns | Overpass QL |
|---|---|---|
| `Body` (default) | Tags, positions of nodes, node ids of ways and members of relations | `out body` |
| `Ids` | Only ids | `out ids` |
| `Tags` | Ids and tags | `out tags` |
| `Skeleton` | `Body` without tags | `out skel` |
| `Metadata` | `Body`, and who last changed it and when. Needs a server that stores metadata | `out meta` |

| `geometry` | Adds to ways and relations | Overpass QL |
|---|---|---|
| `None` (default) | Nothing | |
| `Center` | One point in the middle, for a marker | `center` |
| `Bounds` | The box around it | `bb` |
| `Full` | Every position, for drawing | `geom` |

| Option | Does | Overpass QL |
|---|---|---|
| `order: OutputOrder.Id` | Sorts by id. The default groups by location, which is faster | `asc` instead of `qt` |
| `limit: 10` | Returns up to 10 elements | `10` |
| `within: box` | With `Full`, only returns positions in a box | `geom(box)` |
| `from: "roads"` | Returns a stored set | `.roads out` |

Put a marker on every place to eat:

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .AllTypes(place => place.WithTag("amenity", "restaurant").InBox(box))
    .Output(OutputDetail.Tags, OutputGeometry.Center));

foreach (var place in result.Elements!)
{
    //Nodes already have a position, so only ways and relations have a center
    var position = place is Node node ? new Coordinate(node.Lat, node.Lon) : place.Center;
    Console.WriteLine($"{place}: {position}");
}
```

Check how big a query is before running it in full, with `OutputCount` (`out count`):

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .Ways(way => way.WithTag("building").InBox(box))
    .OutputCount());

Console.WriteLine($"{result.Counts.Single().Ways} buildings");
```

## Read the results

| Property | Contains |
|---|---|
| `Elements` | Everything, in the order it was returned |
| `Nodes`, `Ways`, `Relations`, `Areas` | Elements of each type, by id |
| `Bounds` | The box around every node returned, such as to fit a map to it |
| `Counts` | Result of each `OutputCount` |
| `Derived` | Elements made by [`Make` and `Convert`](#calculate-values) |
| `Copyright`, `Attribution`, `License` | Credit for the data. [Show it with the data](../LICENSE-DATA.md) |

The lookups are worked out the first time you use them, then kept.

Get the positions along each road, using the lookup by id:

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway", "primary").InBox(box))
    .IncludeMembers()
    .Output());

foreach (var road in result.Ways.Values)
{
    var nodes = road.Nodes.Select(id => result.Nodes[id]);
    Console.WriteLine($"{road}: {string.Join(" > ", nodes.Select(x => $"{x.Lat},{x.Lon}"))}");
}
```

## Calculate values

The server can calculate values, so you don't have to download the elements. `Make` creates one element from everything,
and `Convert` creates one for each element:

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").InBox(box))
    .Make("total", ("roads", "count(ways)"), ("metres", "sum(length())"))
    .Output());

Console.WriteLine(result.Derived.Single().Tags!["metres"]);
```

The second half of each pair is an Overpass *expression*, sent to the server as it is. `Where`, `If` and `ForEachGroup` use
them too. These are the most useful:

| Expression | Value |
|---|---|
| `t["name"]` | A tag. In C# write `"t[\"name\"]"` |
| `id()`, `type()` | The id or type |
| `length()` | Length in metres |
| `is_closed()` | Whether a way ends where it starts |
| `count(ways)`, `roads.count(ways)` | How many ways are in the previous results, or in a set |
| `sum(length())`, `min(...)`, `max(...)` | Combine a value from every element |
| `geom()`, `center(geom())` | The shape, or its middle. Store it in `::geom` |
| `==`, `!=`, `<`, `>`, `&&`, `\|\|`, `!` | Compare and combine |

See [the full list](https://wiki.openstreetmap.org/wiki/Overpass_API/Overpass_QL#Evaluators).

## Loops and conditions

| Method | Does | Overpass QL |
|---|---|---|
| `ForEach(steps)` | Runs steps for each element | `foreach{...}` |
| `ForEachGroup(expression, steps)` | Runs steps for each group with the same value, which is `_.val` | `for(...){...}` |
| `If(expression, then, otherwise)` | Runs steps if something is true | `if(...){...}else{...}` |
| `RepeatUntilComplete(steps)` | Repeats steps until they find nothing new | `complete{...}` |

Count the roads of each type:

```csharp
var result = await client.GetAsync(new OverpassQueryBuilder()
    .Ways(way => way.WithTag("highway").InBox(box))
    .ForEachGroup("t[\"highway\"]", group => group
        .Make("group", ("highway", "_.val"), ("count", "count(ways)"))
        .Output()));

foreach (var group in result.Derived)
{
    Console.WriteLine($"{group.Tags!["highway"]}: {group.Tags["count"]}");
}
```

These run on the server. If you already have the elements, a C# loop is easier.

## Settings

These apply to the whole query, wherever you put them.

| Method | Does | Overpass QL |
|---|---|---|
| `WithTimeout(time)` | Lets the query run for longer than 180 seconds, or stops it sooner | `[timeout:60]` |
| `WithMaxMemory(bytes)` | Lets the query use more than 512MB of memory | `[maxsize:1073741824]` |
| `WithinBox(box)` | Limits every step that has no location of its own | `[bbox:...]` |
| `AsOf(date)` | Uses the map as it was on a date. Needs a server that stores history | `[date:"..."]` |

`WithTimeout` is how long the **server** may take. Your app stops waiting after `HttpClient.Timeout`, 100 seconds unless you
change it, so set that higher than the query's timeout.

## When a query goes wrong

| You see | Why |
|---|---|
| `ArgumentException` or `InvalidOperationException` | A mistake found before sending, such as latitude and longitude swapped, or no `Output` |
| `OverpassException` with `IsTransient` true | The server was still busy after several tries. Try again later |
| `OverpassException` with `IsTransient` false | The server rejected the query, or it ran out of time or memory. The message says which |
| No results | Check the tags on openstreetmap.org, and that the location is right. The server's data may also not cover it |

## Anything else in Overpass

`Raw` adds any statement or filter as it is, or you can send a whole query you have written:

```csharp
var query = new OverpassQueryBuilder()
    .Raw("node(25626681);")
    .Output();

var result = await client.GetAsync("node(25626681); out;");
```

These have no method of their own:

- `timeline`, `retro`, `compare` and `local`: use `Raw`
- `diff` and `adiff`, which compare two dates: not supported
- `[out:...]`: always JSON, as that is all the client reads
- Overpass turbo shortcuts such as `{{bbox}}`: they only work on that website
