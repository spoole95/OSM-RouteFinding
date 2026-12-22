namespace OverpassNet.Tags;

/// <summary>
/// Flowing water, and things found along it. Common values of the <c>waterway</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Waterway.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:waterway</remarks>
public static class Waterway
{
    /// <summary>
    /// <c>waterway</c>, to match any value
    /// </summary>
    public const string Key = "waterway";

    /// <summary>
    /// <c>waterway=river</c>
    /// </summary>
    public static Tag River => new(Key, "river");

    /// <summary>
    /// Narrow enough to jump across. <c>waterway=stream</c>
    /// </summary>
    public static Tag Stream => new(Key, "stream");

    /// <summary>
    /// <c>waterway=canal</c>
    /// </summary>
    public static Tag Canal => new(Key, "canal");

    /// <summary>
    /// Artificial and lined, such as with concrete. <c>waterway=drain</c>
    /// </summary>
    public static Tag Drain => new(Key, "drain");

    /// <summary>
    /// Small and artificial, usually unlined. <c>waterway=ditch</c>
    /// </summary>
    public static Tag Ditch => new(Key, "ditch");

    /// <summary>
    /// <c>waterway=tidal_channel</c>
    /// </summary>
    public static Tag TidalChannel => new(Key, "tidal_channel");

    /// <summary>
    /// Marked route for boats. <c>waterway=fairway</c>
    /// </summary>
    public static Tag Fairway => new(Key, "fairway");

    /// <summary>
    /// <c>waterway=rapids</c>
    /// </summary>
    public static Tag Rapids => new(Key, "rapids");

    /// <summary>
    /// <c>waterway=waterfall</c>
    /// </summary>
    public static Tag Waterfall => new(Key, "waterfall");

    /// <summary>
    /// <c>waterway=weir</c>
    /// </summary>
    public static Tag Weir => new(Key, "weir");

    /// <summary>
    /// <c>waterway=dam</c>
    /// </summary>
    public static Tag Dam => new(Key, "dam");

    /// <summary>
    /// <c>waterway=lock_gate</c>
    /// </summary>
    public static Tag LockGate => new(Key, "lock_gate");

    /// <summary>
    /// <c>waterway=sluice_gate</c>
    /// </summary>
    public static Tag SluiceGate => new(Key, "sluice_gate");

    /// <summary>
    /// <c>waterway=dock</c>
    /// </summary>
    public static Tag Dock => new(Key, "dock");

    /// <summary>
    /// <c>waterway=boatyard</c>
    /// </summary>
    public static Tag Boatyard => new(Key, "boatyard");

    /// <summary>
    /// <c>waterway=fish_pass</c>
    /// </summary>
    public static Tag FishPass => new(Key, "fish_pass");

    /// <summary>
    /// Fuel for boats. <c>waterway=fuel</c>
    /// </summary>
    public static Tag Fuel => new(Key, "fuel");
}
