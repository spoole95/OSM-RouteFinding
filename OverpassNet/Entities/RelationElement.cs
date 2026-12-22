namespace OverpassNet.Entities;

public class RelationElement
{
    public ElementType Type { get; }
    public ulong? Ref { get; set; }
    public string? Role { get; set; }

    /// <summary>
    /// Position of a member node, when output with <see cref="Query.OutputGeometry.Full"/>
    /// </summary>
    public double? Lat { get; set; }

    /// <summary>
    /// Position of a member node, when output with <see cref="Query.OutputGeometry.Full"/>
    /// </summary>
    public double? Lon { get; set; }

    /// <summary>
    /// Positions along a member way, when output with <see cref="Query.OutputGeometry.Full"/>
    /// </summary>
    public IReadOnlyList<Coordinate?>? Geometry { get; set; }

    public RelationElement(ElementType type)
    {
        Type = type;
    }
}
