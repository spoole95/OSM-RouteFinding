namespace OverpassNet.Tags;

/// <summary>
/// A piece of information about an element, such as <c>highway=primary</c>.
/// Common ones are in classes such as <see cref="Highway"/>, <see cref="Amenity"/> and <see cref="Shop"/>
/// </summary>
/// <param name="Key">What it describes, such as <c>highway</c></param>
/// <param name="Value">Such as <c>primary</c></param>
public readonly record struct Tag(string Key, string Value)
{
    /// <summary>
    /// Either of two tags
    /// </summary>
    /// <example><code>way.WithTag(Highway.Primary | Highway.Secondary)</code></example>
    public static TagSet operator |(Tag left, Tag right) => new([left, right]);

    /// <summary>
    /// Everything except this tag, to take it out of a set with <c>&amp;</c>
    /// </summary>
    /// <example><code>way.WithTag(Highway.Paths &amp; ~Highway.Steps)</code></example>
    public static TagExclusion operator ~(Tag tag) => new(tag);

    /// <summary>
    /// Not supported, this only exists to explain why
    /// </summary>
    [Obsolete(TagSet.AndMessage, error: true)]
    public static TagSet operator &(Tag left, Tag right) => throw new NotSupportedException(TagSet.AndMessage);

    public override string ToString() => $"{Key}={Value}";
}
