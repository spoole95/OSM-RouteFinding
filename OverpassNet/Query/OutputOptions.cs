namespace OverpassNet.Query;

/// <summary>
/// Which details of each element to return
/// </summary>
public enum OutputDetail
{
    /// <summary>
    /// Everything needed to use the data: ids, positions of nodes, nodes of ways, members of relations and tags.
    /// </summary>
    /// <remarks>In Overpass: <c>out body</c></remarks>
    Body,

    /// <summary>
    /// Only ids.
    /// </summary>
    /// <remarks>In Overpass: <c>out ids</c></remarks>
    Ids,

    /// <summary>
    /// Like <see cref="Body"/> without tags.
    /// </summary>
    /// <remarks>In Overpass: <c>out skel</c></remarks>
    Skeleton,

    /// <summary>
    /// Only ids and tags.
    /// </summary>
    /// <remarks>In Overpass: <c>out tags</c></remarks>
    Tags,

    /// <summary>
    /// <see cref="Body"/> plus who last changed each element and when. Needs a server that stores it.
    /// </summary>
    /// <remarks>In Overpass: <c>out meta</c></remarks>
    Metadata
}

/// <summary>
/// Positions to add to ways and relations. Nodes always have their own, unless only ids or tags are output
/// </summary>
public enum OutputGeometry
{
    /// <summary>
    /// None. Ways only have the ids of their nodes
    /// </summary>
    None,

    /// <summary>
    /// One point in the middle of each element, such as for a marker. It may not be on the element.
    /// </summary>
    /// <remarks>In Overpass: <c>center</c></remarks>
    Center,

    /// <summary>
    /// The box around each element.
    /// </summary>
    /// <remarks>In Overpass: <c>bb</c></remarks>
    Bounds,

    /// <summary>
    /// Every position along each element, for drawing without fetching the nodes.
    /// </summary>
    /// <remarks>In Overpass: <c>geom</c></remarks>
    Full
}

/// <summary>
/// The order elements are returned in
/// </summary>
public enum OutputOrder
{
    /// <summary>
    /// Grouped by location. Much faster for large results.
    /// </summary>
    /// <remarks>In Overpass: <c>qt</c></remarks>
    Location,

    /// <summary>
    /// By type then id.
    /// </summary>
    /// <remarks>In Overpass: <c>asc</c></remarks>
    Id
}
