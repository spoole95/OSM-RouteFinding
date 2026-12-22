namespace OverpassNet.Entities;

/// <summary>
/// An area Overpass has created from a closed way or a boundary, such as a county.
/// Areas only have an id and tags, use the relation or way they came from to get their outline.
/// </summary>
public class Area(long id) : Element(ElementType.Area, id)
{
}
