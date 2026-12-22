namespace OverpassNet.Query;

/// <summary>
/// Which details of each element to return
/// </summary>
public enum OutputDetail
{
    /// <summary>
    /// Everything needed to use the data: ids, positions of nodes, nodes of ways, members of relations and tags. <c>out body</c>
    /// </summary>
    Body,

    /// <summary>
    /// Only ids. <c>out ids</c>
    /// </summary>
    Ids,

    /// <summary>
    /// Like <see cref="Body"/> without tags. <c>out skel</c>
    /// </summary>
    Skeleton,

    /// <summary>
    /// Only ids and tags. <c>out tags</c>
    /// </summary>
    Tags,

    /// <summary>
    /// <see cref="Body"/> plus who last changed each element and when. Needs a server that stores it. <c>out meta</c>
    /// </summary>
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
    /// One point in the middle of each element, such as for a marker. It may not be on the element. <c>center</c>
    /// </summary>
    Center,

    /// <summary>
    /// The box around each element. <c>bb</c>
    /// </summary>
    Bounds,

    /// <summary>
    /// Every position along each element, for drawing without fetching the nodes. <c>geom</c>
    /// </summary>
    Full
}

/// <summary>
/// The order elements are returned in
/// </summary>
public enum OutputOrder
{
    /// <summary>
    /// Grouped by location. Much faster for large results. <c>qt</c>
    /// </summary>
    Location,

    /// <summary>
    /// By type then id. <c>asc</c>
    /// </summary>
    Id
}
