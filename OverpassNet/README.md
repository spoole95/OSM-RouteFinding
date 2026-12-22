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
    .Ways(way => way.WithTag("highway", "primary", "secondary").InBox(52.46, -0.96, 52.50, -0.88))
    .IncludeMembers() //the nodes, for their positions
    .Output());

foreach (var road in result.Ways.Values)
{
    Console.WriteLine($"{road} starts at {result.Nodes[road.Nodes[0]].Lat}");
}
```

**[Guide to writing queries](https://github.com/spoole95/OSM-RouteFinding/blob/master/docs/queries.md)**: every method with examples, and the Overpass QL it creates.

Hand-written queries work too: `await client.GetAsync("node(25626681);out;")`.

This package only wraps Overpass. To find routes, add `OverpassNet.Routing`.

Busy servers are retried with increasing delays. Pass an `ILogger<OverpassClient>` to see when that happens. Nothing is
written to disk, and no internet access is needed when you use your own server.

Every result has the licence details of its data in `Copyright`, `Attribution` and `License`.

## Licence

The code is MIT licensed. **Map data is not:** it is © OpenStreetMap contributors, under the
[ODbL](https://opendatacommons.org/licenses/odbl/1-0/). If you show a map or route made from it, credit
"© OpenStreetMap contributors" with a link to https://www.openstreetmap.org/copyright.
