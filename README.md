# OSM-RouteFinding

[![Build](https://github.com/spoole95/OSM-RouteFinding/actions/workflows/build.yml/badge.svg)](https://github.com/spoole95/OSM-RouteFinding/actions/workflows/build.yml)

Query OpenStreetMap data and find routes over it in .NET, designed to work on large (county sized) areas.

| Project | |
|---|---|
| [OverpassNet](OverpassNet/README.md) | Client and query builder for the [Overpass API](https://wiki.openstreetmap.org/wiki/Overpass_API) |
| [OverpassNet.Routing](OverpassNet.Routing/README.md) | A* route finding |
| RouteFinding.WPF | Demo that draws a map and a route |
| [OverpassServer](OverpassServer/README.md) | Local Overpass server in Docker, for development and offline use |

This is an unofficial project, not affiliated with or endorsed by Overpass API or OpenStreetMap.

See the **[guide to writing queries](docs/queries.md)** and **[example queries](docs/examples.md)**.

## Tests

`dotnet test --filter "Category!=Integration"` runs the tests that don't need a server. GitHub runs
these for every pull request, on .NET 8 and .NET 10.

## Licence

The code is [MIT licensed](LICENSE). Map data is © OpenStreetMap contributors, under the
[ODbL](https://opendatacommons.org/licenses/odbl/1-0/), see [LICENSE-DATA.md](LICENSE-DATA.md).
