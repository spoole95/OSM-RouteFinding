using OverpassNet.Entities;

namespace RouteFinding;
internal static class ElementCollectionExtensions
{
    public static HashSet<Node> Neighbours(this ElementCollection map, Node current)
    {
        var neighbours = new HashSet<Node>();
        var currentId = (ulong)current.Id;

        foreach (var way in map.Ways.Values)
        {
            //A way can visit a node more than once (closed ways such as roundabouts, or ways that cross themselves)
            for (var i = 0; i < way.Nodes.Length; i++)
            {
                if (way.Nodes[i] != currentId)
                {
                    continue;
                }

                if (i > 0 && map.Nodes.TryGetValue(way.Nodes[i - 1], out var previous))
                {
                    neighbours.Add(previous);
                }
                if (i < way.Nodes.Length - 1 && map.Nodes.TryGetValue(way.Nodes[i + 1], out var next))
                {
                    neighbours.Add(next);
                }
            }
        }

        return neighbours;
    }
}
