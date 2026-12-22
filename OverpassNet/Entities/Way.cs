namespace OverpassNet.Entities;

public class Way(long id) : Element(ElementType.Way, id)
{
    /// <summary>
    /// Ids of the nodes along the way, in order. Empty when the query did not output them
    /// </summary>
    public ulong[] Nodes { get; set; } = [];

    /// <summary>
    /// Position of each node along the way, when output with <see cref="Query.OutputGeometry.Full"/>.
    /// Positions outside the box the output was limited to are null.
    /// </summary>
    public IReadOnlyList<Coordinate?>? Geometry { get; set; }
}
