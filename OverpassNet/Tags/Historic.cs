namespace OverpassNet.Tags;

/// <summary>
/// Places of historic interest. Common values of the <c>historic</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Historic.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:historic</remarks>
public static class Historic
{
    /// <summary>
    /// <c>historic</c>, to match any value
    /// </summary>
    public const string Key = "historic";

    /// <summary>
    /// <c>historic=memorial</c>
    /// </summary>
    public static Tag Memorial => new(Key, "memorial");

    /// <summary>
    /// Large memorial. <c>historic=monument</c>
    /// </summary>
    public static Tag Monument => new(Key, "monument");

    /// <summary>
    /// <c>historic=archaeological_site</c>
    /// </summary>
    public static Tag ArchaeologicalSite => new(Key, "archaeological_site");

    /// <summary>
    /// <c>historic=castle</c>
    /// </summary>
    public static Tag Castle => new(Key, "castle");

    /// <summary>
    /// <c>historic=fort</c>
    /// </summary>
    public static Tag Fort => new(Key, "fort");

    /// <summary>
    /// <c>historic=manor</c>
    /// </summary>
    public static Tag Manor => new(Key, "manor");

    /// <summary>
    /// <c>historic=city_gate</c>
    /// </summary>
    public static Tag CityGate => new(Key, "city_gate");

    /// <summary>
    /// <c>historic=citywalls</c>
    /// </summary>
    public static Tag CityWalls => new(Key, "citywalls");

    /// <summary>
    /// <c>historic=ruins</c>
    /// </summary>
    public static Tag Ruins => new(Key, "ruins");

    /// <summary>
    /// <c>historic=church</c>
    /// </summary>
    public static Tag Church => new(Key, "church");

    /// <summary>
    /// <c>historic=monastery</c>
    /// </summary>
    public static Tag Monastery => new(Key, "monastery");

    /// <summary>
    /// <c>historic=building</c>
    /// </summary>
    public static Tag Building => new(Key, "building");

    /// <summary>
    /// <c>historic=tomb</c>
    /// </summary>
    public static Tag Tomb => new(Key, "tomb");

    /// <summary>
    /// <c>historic=wayside_cross</c>
    /// </summary>
    public static Tag WaysideCross => new(Key, "wayside_cross");

    /// <summary>
    /// <c>historic=wayside_shrine</c>
    /// </summary>
    public static Tag WaysideShrine => new(Key, "wayside_shrine");

    /// <summary>
    /// <c>historic=boundary_stone</c>
    /// </summary>
    public static Tag BoundaryStone => new(Key, "boundary_stone");

    /// <summary>
    /// <c>historic=milestone</c>
    /// </summary>
    public static Tag Milestone => new(Key, "milestone");

    /// <summary>
    /// <c>historic=battlefield</c>
    /// </summary>
    public static Tag Battlefield => new(Key, "battlefield");

    /// <summary>
    /// <c>historic=mine</c>
    /// </summary>
    public static Tag Mine => new(Key, "mine");

    /// <summary>
    /// <c>historic=mine_shaft</c>
    /// </summary>
    public static Tag MineShaft => new(Key, "mine_shaft");

    /// <summary>
    /// <c>historic=roman_road</c>
    /// </summary>
    public static Tag RomanRoad => new(Key, "roman_road");

    /// <summary>
    /// <c>historic=wreck</c>
    /// </summary>
    public static Tag Wreck => new(Key, "wreck");

    /// <summary>
    /// <c>historic=aircraft</c>
    /// </summary>
    public static Tag Aircraft => new(Key, "aircraft");

    /// <summary>
    /// <c>historic=locomotive</c>
    /// </summary>
    public static Tag Locomotive => new(Key, "locomotive");

    /// <summary>
    /// <c>historic=cannon</c>
    /// </summary>
    public static Tag Cannon => new(Key, "cannon");
}
