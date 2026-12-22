namespace OverpassNet.Tags;

/// <summary>
/// What a road, path or area is made of. Common values of the <c>surface</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Surface.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:surface</remarks>
public static class Surface
{
    /// <summary>
    /// <c>surface</c>, to match any value
    /// </summary>
    public const string Key = "surface";

    /// <summary>
    /// Any hard surface. <c>surface=paved</c>
    /// </summary>
    public static Tag Paved => new(Key, "paved");

    /// <summary>
    /// <c>surface=asphalt</c>
    /// </summary>
    public static Tag Asphalt => new(Key, "asphalt");

    /// <summary>
    /// <c>surface=concrete</c>
    /// </summary>
    public static Tag Concrete => new(Key, "concrete");

    /// <summary>
    /// <c>surface=paving_stones</c>
    /// </summary>
    public static Tag PavingStones => new(Key, "paving_stones");

    /// <summary>
    /// Cut stone blocks, often called cobbles. <c>surface=sett</c>
    /// </summary>
    public static Tag Sett => new(Key, "sett");

    /// <summary>
    /// <c>surface=cobblestone</c>
    /// </summary>
    public static Tag Cobblestone => new(Key, "cobblestone");

    /// <summary>
    /// Rounded natural stones. <c>surface=unhewn_cobblestone</c>
    /// </summary>
    public static Tag UnhewnCobblestone => new(Key, "unhewn_cobblestone");

    /// <summary>
    /// <c>surface=bricks</c>
    /// </summary>
    public static Tag Bricks => new(Key, "bricks");

    /// <summary>
    /// <c>surface=metal</c>
    /// </summary>
    public static Tag Metal => new(Key, "metal");

    /// <summary>
    /// <c>surface=wood</c>
    /// </summary>
    public static Tag Wood => new(Key, "wood");

    /// <summary>
    /// Any loose or natural surface. <c>surface=unpaved</c>
    /// </summary>
    public static Tag Unpaved => new(Key, "unpaved");

    /// <summary>
    /// Firm mix of stones. <c>surface=compacted</c>
    /// </summary>
    public static Tag Compacted => new(Key, "compacted");

    /// <summary>
    /// <c>surface=fine_gravel</c>
    /// </summary>
    public static Tag FineGravel => new(Key, "fine_gravel");

    /// <summary>
    /// <c>surface=gravel</c>
    /// </summary>
    public static Tag Gravel => new(Key, "gravel");

    /// <summary>
    /// <c>surface=pebblestone</c>
    /// </summary>
    public static Tag Pebblestone => new(Key, "pebblestone");

    /// <summary>
    /// Natural, of any type. <c>surface=ground</c>
    /// </summary>
    public static Tag Ground => new(Key, "ground");

    /// <summary>
    /// <c>surface=dirt</c>
    /// </summary>
    public static Tag Dirt => new(Key, "dirt");

    /// <summary>
    /// <c>surface=earth</c>
    /// </summary>
    public static Tag Earth => new(Key, "earth");

    /// <summary>
    /// <c>surface=grass</c>
    /// </summary>
    public static Tag Grass => new(Key, "grass");

    /// <summary>
    /// Grass growing through hard blocks. <c>surface=grass_paver</c>
    /// </summary>
    public static Tag GrassPaver => new(Key, "grass_paver");

    /// <summary>
    /// <c>surface=mud</c>
    /// </summary>
    public static Tag Mud => new(Key, "mud");

    /// <summary>
    /// <c>surface=sand</c>
    /// </summary>
    public static Tag Sand => new(Key, "sand");

    /// <summary>
    /// <c>surface=clay</c>
    /// </summary>
    public static Tag Clay => new(Key, "clay");

    /// <summary>
    /// <c>surface=rock</c>
    /// </summary>
    public static Tag Rock => new(Key, "rock");

    /// <summary>
    /// <c>surface=woodchips</c>
    /// </summary>
    public static Tag Woodchips => new(Key, "woodchips");

    /// <summary>
    /// <c>surface=artificial_turf</c>
    /// </summary>
    public static Tag ArtificialTurf => new(Key, "artificial_turf");

    /// <summary>
    /// Running track. <c>surface=tartan</c>
    /// </summary>
    public static Tag Tartan => new(Key, "tartan");

    /// <summary>
    /// <c>surface=rubber</c>
    /// </summary>
    public static Tag Rubber => new(Key, "rubber");
}
