namespace OverpassNet.Entities;

public enum ElementType : byte
{
    Node = 1,
    Way = 2,
    Relation = 3,

    /// <summary>
    /// Created by Overpass from a closed way or boundary
    /// </summary>
    Area = 4,

    /// <summary>
    /// The number of elements selected
    /// </summary>
    Count = 5,

    /// <summary>
    /// Created by the query
    /// </summary>
    Derived = 6
}
