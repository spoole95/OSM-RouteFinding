# Local Overpass server

Runs an [Overpass API](https://wiki.openstreetmap.org/wiki/Overpass_API) server in Docker, loaded with the East Midlands.
Use it for development and benchmarks, so they don't depend on the public servers.

## Start

    docker compose -f OverpassServer/docker-compose.yml up -d --wait

The first start downloads (196 MB) and imports the data, which took 17 minutes and uses 4.6 GB of disk and up to about
3 GB of memory. `--wait` returns once it is ready. The data is kept in a Docker volume, so later starts are quick. The address is `http://127.0.0.1:12345/api/interpreter`.

The WPF app uses this server when it is running, and the public one when it isn't. In code:

    var client = new OverpassClient(new HttpClient(), new OverpassClientOptions
    {
        Endpoints = [new Uri("http://127.0.0.1:12345/api/interpreter")]
    });

Test it with `dotnet test --filter "Server=Local"`.

## Stop

    docker compose -f OverpassServer/docker-compose.yml down

Add `-v` to delete the data too. Do that before the next start to fetch newer data, as it isn't updated automatically,
or to change the region.

## Settings

Set these as environment variables, or in an `OverpassServer/.env` file:

| Name | Default |
|---|---|
| `OVERPASS_EXTRACT_URL` | East Midlands. Any `.osm.pbf`, e.g. from [OpenStreetMap France](https://download.openstreetmap.fr/extracts/) or [Geofabrik](https://download.geofabrik.de/) |
| `OVERPASS_PORT` | `12345`. The WPF app and local tests expect the default |

Choose an extract bigger than the areas you will query. One for a single county cuts off its border, so Overpass can't
create the area for that county and queries inside it return nothing.

Queries only find data inside the loaded region, anything else comes back empty rather than failing.

Data is © OpenStreetMap contributors, available under the [ODbL](https://www.openstreetmap.org/copyright).
