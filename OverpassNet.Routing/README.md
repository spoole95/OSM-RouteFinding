# OverpassNet.Routing

Find the shortest route over OpenStreetMap data loaded with `OverpassNet`, in memory.

This is an unofficial project, not affiliated with or endorsed by Overpass API or OpenStreetMap.

```csharp
var client = new OverpassClient(new HttpClient());
var network = await RoadNetwork.LoadAsync(client, new BoundingBox(52.46, -0.96, 52.50, -0.88));

List<Node>? route = RouteFinder.AStar(network.Nodes[startId], network.Nodes[goalId], network);
```

The route is null when the nodes aren't connected. Keep the `RoadNetwork` and use it for every route, as preparing it is
slower than finding a route.

`LoadAsync` includes every type of highway, even paths. To choose, give it a filter instead of a box, or prepare the result
of any `OverpassNet` query with `new RoadNetwork(result)`:

```csharp
var mainRoads = await RoadNetwork.LoadAsync(client, way => way
    .WithTag(Highway.Primary | Highway.Secondary)
    .InAreaOfRelation(8485220));
```

Routes are the shortest distance along the ways in the map. One-way streets, access restrictions, speeds and turns are
not taken into account yet, so don't use them for navigation.

Works with .NET 8 and later.

## Licence

The code is MIT licensed. **Map data is not:** it is © OpenStreetMap contributors, under the
[ODbL](https://opendatacommons.org/licenses/odbl/1-0/). That includes routes. If you show one, credit
"© OpenStreetMap contributors" with a link to https://www.openstreetmap.org/copyright.
