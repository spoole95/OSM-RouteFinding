using OverpassNet.Entities;
using OverpassNet.Query;
using System.Runtime.InteropServices;

namespace OverpassNet.Routing;

/// <summary>
/// A map prepared for finding routes quickly. Preparing it takes a moment, so keep it and use it for every route.
/// It can be used by several threads at once.
/// </summary>
public class RoadNetwork
{
    //Neighbours of every linked node by node id. Looking through every way for each node is slow
    private readonly Dictionary<ulong, Node[]> _neighbours;

    /// <summary>
    /// Prepare a map that is already loaded. Changes made to it afterwards are not included
    /// </summary>
    /// <param name="map">Ways to route along, with their nodes. Ways are not checked, so leave out any that can't be travelled, such as rivers</param>
    public RoadNetwork(ElementCollection map)
    {
        ArgumentNullException.ThrowIfNull(map);
        Map = map;
        _neighbours = FindAllNeighbours(map);
    }

    /// <summary>
    /// The map this was made from
    /// </summary>
    public ElementCollection Map { get; }

    /// <summary>
    /// Nodes by id
    /// </summary>
    public IReadOnlyDictionary<ulong, Node> Nodes => Map.Nodes;

    /// <summary>
    /// Load every highway in a box, including paths
    /// </summary>
    public static Task<RoadNetwork> LoadAsync(OverpassClient client, BoundingBox box, CancellationToken cancellationToken = default) =>
        LoadAsync(client, way => way.WithTag("highway").InBox(box), cancellationToken);

    /// <summary>
    /// Load the ways that match a filter
    /// </summary>
    /// <example><code>RoadNetwork.LoadAsync(client, way => way.WithTag("highway").InAreaOfRelation(8485220))</code></example>
    public static async Task<RoadNetwork> LoadAsync(OverpassClient client, Action<ElementFilter> ways, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        var query = new OverpassQueryBuilder().Ways(ways).IncludeMembers().Output();
        return new RoadNetwork(await client.GetAsync(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Get the nodes directly linked to a node by any way
    /// </summary>
    internal IReadOnlyList<Node> Neighbours(Node node) => _neighbours.TryGetValue((ulong)node.Id, out var result) ? result : [];

    private static Dictionary<ulong, Node[]> FindAllNeighbours(ElementCollection map)
    {
        var neighbours = new Dictionary<ulong, Node[]>(map.Nodes.Count);

        foreach (var way in map.Ways.Values)
        {
            //Linking each pair in turn includes every visit when a way passes a node more than once
            //(closed ways such as roundabouts, or ways that cross themselves)
            for (var i = 1; i < way.Nodes.Length; i++)
            {
                if (map.Nodes.TryGetValue(way.Nodes[i - 1], out var previous) && map.Nodes.TryGetValue(way.Nodes[i], out var next))
                {
                    AddNeighbour(neighbours, previous, next);
                    AddNeighbour(neighbours, next, previous);
                }
            }
        }

        return neighbours;
    }

    private static void AddNeighbour(Dictionary<ulong, Node[]> neighbours, Node node, Node neighbour)
    {
        ref var existing = ref CollectionsMarshal.GetValueRefOrAddDefault(neighbours, (ulong)node.Id, out _);

        //Nodes only have a few neighbours, so small arrays use much less memory than a set for each node
        if (existing == null)
        {
            existing = [neighbour];
        }
        else if (!existing.Contains(neighbour))
        {
            existing = [.. existing, neighbour];
        }
    }
}
