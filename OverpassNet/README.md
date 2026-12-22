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

var map = await new OverpassQueryBuilder()
    .Union(query => query
        .Way(52.463465, -0.962827, 52.499166, -0.887756)
        .WithTag("highway")
        .RecurseDown())
    .Output()
    .GetAsync(client);
```

Hand-written queries work too: `await client.Get("node(25626681);out;")`.

Busy servers are retried with increasing delays. Pass an `ILogger<OverpassClient>` to see when that happens. Nothing is
written to disk, and no internet access is needed when you use your own server.

Every result has the licence details of its data in `Copyright`, `Attribution` and `License`.

## Licence

The code is MIT licensed. **Map data is not:** it is © OpenStreetMap contributors, under the
[ODbL](https://opendatacommons.org/licenses/odbl/1-0/). If you show a map or route made from it, credit
"© OpenStreetMap contributors" with a link to https://www.openstreetmap.org/copyright.
