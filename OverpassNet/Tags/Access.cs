namespace OverpassNet.Tags;

/// <summary>
/// Who can use something. Kinds of transport also have their own tags, such as foot, bicycle and motor_vehicle. Common values of the <c>access</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Access.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:access</remarks>
public static class Access
{
    /// <summary>
    /// <c>access</c>, to match any value
    /// </summary>
    public const string Key = "access";

    /// <summary>
    /// Everyone has a right to. <c>access=yes</c>
    /// </summary>
    public static Tag Yes => new(Key, "yes");

    /// <summary>
    /// Open to everyone, but permission can be withdrawn. <c>access=permissive</c>
    /// </summary>
    public static Tag Permissive => new(Key, "permissive");

    /// <summary>
    /// Only with a permit. <c>access=permit</c>
    /// </summary>
    public static Tag Permit => new(Key, "permit");

    /// <summary>
    /// Only to get to somewhere along it. <c>access=destination</c>
    /// </summary>
    public static Tag Destination => new(Key, "destination");

    /// <summary>
    /// <c>access=customers</c>
    /// </summary>
    public static Tag Customers => new(Key, "customers");

    /// <summary>
    /// <c>access=delivery</c>
    /// </summary>
    public static Tag Delivery => new(Key, "delivery");

    /// <summary>
    /// <c>access=designated</c>
    /// </summary>
    public static Tag Designated => new(Key, "designated");

    /// <summary>
    /// <c>access=agricultural</c>
    /// </summary>
    public static Tag Agricultural => new(Key, "agricultural");

    /// <summary>
    /// <c>access=forestry</c>
    /// </summary>
    public static Tag Forestry => new(Key, "forestry");

    /// <summary>
    /// <c>access=residents</c>
    /// </summary>
    public static Tag Residents => new(Key, "residents");

    /// <summary>
    /// <c>access=private</c>
    /// </summary>
    public static Tag Private => new(Key, "private");

    /// <summary>
    /// Nobody, unless another tag allows it. <c>access=no</c>
    /// </summary>
    public static Tag No => new(Key, "no");

    /// <summary>
    /// <c>access=military</c>
    /// </summary>
    public static Tag Military => new(Key, "military");

    /// <summary>
    /// <c>access=discouraged</c>
    /// </summary>
    public static Tag Discouraged => new(Key, "discouraged");

    /// <summary>
    /// <c>access=unknown</c>
    /// </summary>
    public static Tag Unknown => new(Key, "unknown");
}
