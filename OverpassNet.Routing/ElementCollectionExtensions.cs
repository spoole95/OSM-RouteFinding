using OverpassNet.Entities;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OverpassNet.Routing;
internal static class ElementCollectionExtensions
{
    //Neighbours of every node by node id, for each map. Entries are removed when their map is garbage collected
    private static readonly ConditionalWeakTable<ElementCollection, Dictionary<ulong, Node[]>> NeighbourCache = new();

    /// <summary>
    /// Get the nodes directly linked to a node by any way.
    /// The first call for a map finds the neighbours of all its nodes, as looking through every way for each node is
    /// slow. Changes made to the map after that are not included.
    /// </summary>
    public static IReadOnlyList<Node> Neighbours(this ElementCollection map, Node current)
    {
        var neighbours = NeighbourCache.GetValue(map, FindAllNeighbours);
        return neighbours.TryGetValue((ulong)current.Id, out var result) ? result : [];
    }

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
