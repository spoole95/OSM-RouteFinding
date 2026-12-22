# OverpassNet.Routing

Find the shortest route over OpenStreetMap data loaded with `OverpassNet`, in memory.

This is an unofficial project, not affiliated with or endorsed by Overpass API or OpenStreetMap.

```csharp
//map is the result of an OverpassNet query for ways and their nodes
List<Node>? route = RouteFinder.AStar(map.Nodes[startId], map.Nodes[goalId], map);
```

The route is null when the nodes aren't connected. The first route on a map takes longer, as the links between all of
its nodes are found then.

Routes are the shortest distance along the ways in the map. One-way streets, access restrictions, speeds and turns are
not taken into account yet, so don't use them for navigation.

## Licence

The code is MIT licensed. **Map data is not:** it is © OpenStreetMap contributors, under the
[ODbL](https://opendatacommons.org/licenses/odbl/1-0/). That includes routes. If you show one, credit
"© OpenStreetMap contributors" with a link to https://www.openstreetmap.org/copyright.
