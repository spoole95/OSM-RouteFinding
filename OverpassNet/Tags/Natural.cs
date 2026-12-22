namespace OverpassNet.Tags;

/// <summary>
/// Natural land and water features. Common values of the <c>natural</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Natural.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:natural</remarks>
public static class Natural
{
    /// <summary>
    /// <c>natural</c>, to match any value
    /// </summary>
    public const string Key = "natural";

    /// <summary>
    /// Lake, pond or other water, including the area of a wide river. <c>natural=water</c>
    /// </summary>
    public static Tag Water => new(Key, "water");

    /// <summary>
    /// Trees. Managed woodland can also be Landuse.Forest. <c>natural=wood</c>
    /// </summary>
    public static Tag Wood => new(Key, "wood");

    /// <summary>
    /// <c>natural=tree</c>
    /// </summary>
    public static Tag Tree => new(Key, "tree");

    /// <summary>
    /// <c>natural=tree_row</c>
    /// </summary>
    public static Tag TreeRow => new(Key, "tree_row");

    /// <summary>
    /// <c>natural=scrub</c>
    /// </summary>
    public static Tag Scrub => new(Key, "scrub");

    /// <summary>
    /// <c>natural=shrub</c>
    /// </summary>
    public static Tag Shrub => new(Key, "shrub");

    /// <summary>
    /// <c>natural=heath</c>
    /// </summary>
    public static Tag Heath => new(Key, "heath");

    /// <summary>
    /// <c>natural=grassland</c>
    /// </summary>
    public static Tag Grassland => new(Key, "grassland");

    /// <summary>
    /// Such as marsh or bog. <c>natural=wetland</c>
    /// </summary>
    public static Tag Wetland => new(Key, "wetland");

    /// <summary>
    /// <c>natural=beach</c>
    /// </summary>
    public static Tag Beach => new(Key, "beach");

    /// <summary>
    /// <c>natural=sand</c>
    /// </summary>
    public static Tag Sand => new(Key, "sand");

    /// <summary>
    /// <c>natural=shingle</c>
    /// </summary>
    public static Tag Shingle => new(Key, "shingle");

    /// <summary>
    /// <c>natural=mud</c>
    /// </summary>
    public static Tag Mud => new(Key, "mud");

    /// <summary>
    /// <c>natural=coastline</c>
    /// </summary>
    public static Tag Coastline => new(Key, "coastline");

    /// <summary>
    /// <c>natural=bay</c>
    /// </summary>
    public static Tag Bay => new(Key, "bay");

    /// <summary>
    /// <c>natural=cape</c>
    /// </summary>
    public static Tag Cape => new(Key, "cape");

    /// <summary>
    /// <c>natural=reef</c>
    /// </summary>
    public static Tag Reef => new(Key, "reef");

    /// <summary>
    /// Top of a hill or mountain. <c>natural=peak</c>
    /// </summary>
    public static Tag Peak => new(Key, "peak");

    /// <summary>
    /// <c>natural=hill</c>
    /// </summary>
    public static Tag Hill => new(Key, "hill");

    /// <summary>
    /// <c>natural=ridge</c>
    /// </summary>
    public static Tag Ridge => new(Key, "ridge");

    /// <summary>
    /// Low point between two peaks. <c>natural=saddle</c>
    /// </summary>
    public static Tag Saddle => new(Key, "saddle");

    /// <summary>
    /// <c>natural=valley</c>
    /// </summary>
    public static Tag Valley => new(Key, "valley");

    /// <summary>
    /// <c>natural=cliff</c>
    /// </summary>
    public static Tag Cliff => new(Key, "cliff");

    /// <summary>
    /// <c>natural=rock</c>
    /// </summary>
    public static Tag Rock => new(Key, "rock");

    /// <summary>
    /// <c>natural=bare_rock</c>
    /// </summary>
    public static Tag BareRock => new(Key, "bare_rock");

    /// <summary>
    /// <c>natural=scree</c>
    /// </summary>
    public static Tag Scree => new(Key, "scree");

    /// <summary>
    /// Single large rock. <c>natural=stone</c>
    /// </summary>
    public static Tag Stone => new(Key, "stone");

    /// <summary>
    /// <c>natural=glacier</c>
    /// </summary>
    public static Tag Glacier => new(Key, "glacier");

    /// <summary>
    /// <c>natural=volcano</c>
    /// </summary>
    public static Tag Volcano => new(Key, "volcano");

    /// <summary>
    /// Where water comes out of the ground. <c>natural=spring</c>
    /// </summary>
    public static Tag Spring => new(Key, "spring");

    /// <summary>
    /// <c>natural=hot_spring</c>
    /// </summary>
    public static Tag HotSpring => new(Key, "hot_spring");

    /// <summary>
    /// <c>natural=cave_entrance</c>
    /// </summary>
    public static Tag CaveEntrance => new(Key, "cave_entrance");

    /// <summary>
    /// <c>natural=sinkhole</c>
    /// </summary>
    public static Tag Sinkhole => new(Key, "sinkhole");
}
