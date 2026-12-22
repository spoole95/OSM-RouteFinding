namespace OverpassNet.Tags;

/// <summary>
/// Railway lines, and things found along them. Common values of the <c>railway</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Railway.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:railway</remarks>
public static class Railway
{
    /// <summary>
    /// <c>railway</c>, to match any value
    /// </summary>
    public const string Key = "railway";

    /// <summary>
    /// Full size railway. <c>railway=rail</c>
    /// </summary>
    public static Tag Rail => new(Key, "rail");

    /// <summary>
    /// <c>railway=light_rail</c>
    /// </summary>
    public static Tag LightRail => new(Key, "light_rail");

    /// <summary>
    /// Underground or metro. <c>railway=subway</c>
    /// </summary>
    public static Tag Subway => new(Key, "subway");

    /// <summary>
    /// <c>railway=tram</c>
    /// </summary>
    public static Tag Tram => new(Key, "tram");

    /// <summary>
    /// <c>railway=narrow_gauge</c>
    /// </summary>
    public static Tag NarrowGauge => new(Key, "narrow_gauge");

    /// <summary>
    /// <c>railway=monorail</c>
    /// </summary>
    public static Tag Monorail => new(Key, "monorail");

    /// <summary>
    /// <c>railway=funicular</c>
    /// </summary>
    public static Tag Funicular => new(Key, "funicular");

    /// <summary>
    /// <c>railway=miniature</c>
    /// </summary>
    public static Tag Miniature => new(Key, "miniature");

    /// <summary>
    /// Heritage railway. <c>railway=preserved</c>
    /// </summary>
    public static Tag Preserved => new(Key, "preserved");

    /// <summary>
    /// <c>railway=construction</c>
    /// </summary>
    public static Tag Construction => new(Key, "construction");

    /// <summary>
    /// <c>railway=proposed</c>
    /// </summary>
    public static Tag Proposed => new(Key, "proposed");

    /// <summary>
    /// Not used, but the track is still there. <c>railway=disused</c>
    /// </summary>
    public static Tag Disused => new(Key, "disused");

    /// <summary>
    /// The track has gone, but the route can still be seen. <c>railway=abandoned</c>
    /// </summary>
    public static Tag Abandoned => new(Key, "abandoned");

    /// <summary>
    /// Nothing is left. <c>railway=razed</c>
    /// </summary>
    public static Tag Razed => new(Key, "razed");

    /// <summary>
    /// <c>railway=station</c>
    /// </summary>
    public static Tag Station => new(Key, "station");

    /// <summary>
    /// Small station. <c>railway=halt</c>
    /// </summary>
    public static Tag Halt => new(Key, "halt");

    /// <summary>
    /// <c>railway=tram_stop</c>
    /// </summary>
    public static Tag TramStop => new(Key, "tram_stop");

    /// <summary>
    /// <c>railway=subway_entrance</c>
    /// </summary>
    public static Tag SubwayEntrance => new(Key, "subway_entrance");

    /// <summary>
    /// <c>railway=platform</c>
    /// </summary>
    public static Tag Platform => new(Key, "platform");

    /// <summary>
    /// Where a road crosses. <c>railway=level_crossing</c>
    /// </summary>
    public static Tag LevelCrossing => new(Key, "level_crossing");

    /// <summary>
    /// Where people can cross on foot. <c>railway=crossing</c>
    /// </summary>
    public static Tag Crossing => new(Key, "crossing");

    /// <summary>
    /// <c>railway=signal</c>
    /// </summary>
    public static Tag Signal => new(Key, "signal");

    /// <summary>
    /// Points. <c>railway=switch</c>
    /// </summary>
    public static Tag Switch => new(Key, "switch");

    /// <summary>
    /// <c>railway=buffer_stop</c>
    /// </summary>
    public static Tag BufferStop => new(Key, "buffer_stop");

    /// <summary>
    /// <c>railway=signal_box</c>
    /// </summary>
    public static Tag SignalBox => new(Key, "signal_box");

    /// <summary>
    /// <c>railway=turntable</c>
    /// </summary>
    public static Tag Turntable => new(Key, "turntable");
}
