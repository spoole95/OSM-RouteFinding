using OverpassNet.Entities;

namespace OverpassNet.Routing.Tests;

public class RouteFinderTests
{
    [Fact]
    public void AStar_PrefersShorterDistanceOverFewerNodes()
    {
        //1 to 4 directly through a distant node, or through two nodes close to the straight line
        var map = CreateMap(
            [(1, 0, 0), (2, 0.001, 0.01), (3, 0.001, 0.02), (4, 0, 0.03), (5, 0.05, 0.015)],
            [1, 5, 4], [1, 2, 3, 4]);

        Assert.Equal([1L, 2L, 3L, 4L], Route(map, 1, 4));
    }

    [Fact]
    public void AStar_ShorterWayFoundLater_ReplacesFirst()
    {
        //Node 3 is first reached directly from 1 by a long detour, then by a shorter one through 2
        var map = CreateMap(
            [(1, 0, 0), (2, 0, 0.01), (3, 0, 0.02), (4, 0, 0.03), (5, 0.004, 0.01)],
            [1, 5, 3], [1, 2, 3], [3, 4]);

        Assert.Equal([1L, 2L, 3L, 4L], Route(map, 1, 4));
    }

    [Fact]
    public void AStar_NotConnected_ReturnsNull()
    {
        var map = CreateMap([(1, 0, 0), (2, 0, 1), (3, 1, 0), (4, 1, 1)], [1, 2], [3, 4]);

        Assert.Null(RouteFinder.AStar(map.Nodes[1], map.Nodes[4], new RoadNetwork(map)));
    }

    [Fact]
    public void AStar_StartIsGoal_ReturnsOneNode()
    {
        var map = CreateMap([(1, 0, 0), (2, 0, 1)], [1, 2]);

        Assert.Equal([1L], Route(map, 1, 1));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void AStar_RandomMaps_FindsShortestDistance(int seed)
    {
        const int nodeCount = 60;
        var random = new Random(seed);
        var nodes = Enumerable.Range(1, nodeCount).Select(id => ((long)id, random.NextDouble(), random.NextDouble())).ToArray();
        var ways = Enumerable.Range(0, 100).Select(_ => new[] { (ulong)random.Next(1, nodeCount + 1), (ulong)random.Next(1, nodeCount + 1) }).ToArray();
        var map = CreateMap(nodes, ways);
        var start = map.Nodes[1];
        var network = new RoadNetwork(map);
        var expected = ShortestDistances(map, start);

        foreach (var goal in map.Nodes.Values)
        {
            var route = RouteFinder.AStar(start, goal, network);

            if (double.IsPositiveInfinity(expected[goal.Id]))
            {
                Assert.Null(route);
            }
            else
            {
                Assert.NotNull(route);
                Assert.Equal(expected[goal.Id], route.Zip(route.Skip(1), Distance.Between).Sum(), 0.000001);
            }
        }
    }

    /// <summary>
    /// Shortest distance to every node by checking all links until nothing improves (Bellman-Ford).
    /// Too slow for real maps, but simple enough to trust
    /// </summary>
    private static Dictionary<long, double> ShortestDistances(ElementCollection map, Node start)
    {
        var distances = map.Nodes.Values.ToDictionary(x => x.Id, _ => double.PositiveInfinity);
        distances[start.Id] = 0;

        for (var improved = true; improved;)
        {
            improved = false;
            foreach (var way in map.Ways.Values)
            {
                foreach (var (from, to) in new[] { (map.Nodes[way.Nodes[0]], map.Nodes[way.Nodes[1]]), (map.Nodes[way.Nodes[1]], map.Nodes[way.Nodes[0]]) })
                {
                    var distance = distances[from.Id] + Distance.Between(from, to);
                    if (distance < distances[to.Id])
                    {
                        distances[to.Id] = distance;
                        improved = true;
                    }
                }
            }
        }

        return distances;
    }

    private static IEnumerable<long>? Route(ElementCollection map, ulong start, ulong goal) =>
        RouteFinder.AStar(map.Nodes[start], map.Nodes[goal], new RoadNetwork(map))?.Select(x => x.Id);

    private static ElementCollection CreateMap((long Id, double Lat, double Lon)[] nodes, params ulong[][] ways) => new()
    {
        Elements =
        [
            .. nodes.Select(x => new Node(x.Id) { Lat = x.Lat, Lon = x.Lon }),
            .. ways.Select((x, i) => new Way(i + 1) { Nodes = x })
        ]
    };
}
