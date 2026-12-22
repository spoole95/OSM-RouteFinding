# OverpassNet

Query [OpenStreetMap](https://www.openstreetmap.org) data from .NET, using the
[Overpass API](https://wiki.openstreetmap.org/wiki/Overpass_API) on a public server or your own.

This is an unofficial project, not affiliated with or endorsed by Overpass API or OpenStreetMap.

```csharp
var client = new OverpassClient(new HttpClient(), new OverpassClientOptions
{
    UserAgent = "MyApp/1.0",
    //Leave out to use the main public server. With several, the next is tried when one is busy
    Endpoints = [new Uri("http://my-server/api/interpreter")]
});

var result = await client.GetAsync(new OverpassQueryBuilder()
    .Ways(way => way.WithTag(Highway.Primary | Highway.Secondary).InBox(52.46, -0.96, 52.50, -0.88))
    .IncludeMembers() //the nodes, for their positions
    .Output());

foreach (var road in result.Ways.Values)
{
    Console.WriteLine($"{road} starts at {result.Nodes[road.Nodes[0]].Lat}");
}
```

**[Guide to writing queries](https://github.com/spoole95/OSM-RouteFinding/blob/master/docs/queries.md)**: every method, with examples.

**[Example queries](https://github.com/spoole95/OSM-RouteFinding/blob/master/docs/examples.md)** to copy, such as cafes nearby, EV charging points or the outline of a county.

Busy servers are retried with increasing delays. Pass an `ILogger<OverpassClient>` to see when that happens. Nothing is
written to disk, and no internet access is needed when you use your own server.

Every result has the licence details of its data in `Copyright`, `Attribution` and `License`.

## Aim

**Use OpenStreetMap data from .NET without having to learn the Overpass query language.**

- Methods are named for what they do, and work the way .NET developers expect. For example, `Union` and `Except` match LINQ.
- Common tags have names, such as `Highway.Primary` and `Amenity.Cafe`, so there's no need to look up the text. Combine them with `|`, as in
  `Highway.Primary | Highway.Secondary`.
- Mistakes are found in C#, before a query is sent, where possible.
- Text and values are escaped, so they are safe to use in every method that isn't raw.
- Anything C# can do just as well with the results, such as loops and grouping, is left to C#.
- Raw Overpass is always there for people who want it, or know it better: `Raw(...)` in a query, or
  `client.GetAsync("node(25626681);out;")`. **Never put text from users in these**, as it is sent as it is.
- This package only gets data, with general lookups to read it. Anything for finding routes is in `OverpassNet.Routing`.

Works with .NET 8 and later.

## Licence

The code is MIT licensed. **Map data is not:** it is © OpenStreetMap contributors, under the
[ODbL](https://opendatacommons.org/licenses/odbl/1-0/). If you show a map or route made from it, credit
"© OpenStreetMap contributors" with a link to https://www.openstreetmap.org/copyright.
