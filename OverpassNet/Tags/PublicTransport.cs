namespace OverpassNet.Tags;

/// <summary>
/// Public transport stops, for any type of vehicle. Common values of the <c>public_transport</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(PublicTransport.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:public_transport</remarks>
public static class PublicTransport
{
    /// <summary>
    /// <c>public_transport</c>, to match any value
    /// </summary>
    public const string Key = "public_transport";

    /// <summary>
    /// Where passengers wait. <c>public_transport=platform</c>
    /// </summary>
    public static Tag Platform => new(Key, "platform");

    /// <summary>
    /// Where the vehicle stops. <c>public_transport=stop_position</c>
    /// </summary>
    public static Tag StopPosition => new(Key, "stop_position");

    /// <summary>
    /// <c>public_transport=station</c>
    /// </summary>
    public static Tag Station => new(Key, "station");

    /// <summary>
    /// Groups everything at a stop. <c>public_transport=stop_area</c>
    /// </summary>
    public static Tag StopArea => new(Key, "stop_area");

    /// <summary>
    /// <c>public_transport=stop_area_group</c>
    /// </summary>
    public static Tag StopAreaGroup => new(Key, "stop_area_group");
}
