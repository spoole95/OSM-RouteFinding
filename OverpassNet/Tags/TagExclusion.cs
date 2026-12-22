namespace OverpassNet.Tags;

/// <summary>
/// Tags to take out of a set, made with <c>~</c>. It can only be used with <c>&amp;</c>, to leave out tags with no set
/// use <see cref="Query.ElementFilter.WithoutTag(Tag[])"/>
/// </summary>
/// <example><code>way.WithTag(Highway.Paths &amp; ~Highway.Steps)</code></example>
public sealed class TagExclusion
{
    private readonly TagSet _tags;

    internal TagExclusion(TagSet tags)
    {
        _tags = tags;
    }

    /// <summary>
    /// The tags in the set, without the excluded ones
    /// </summary>
    public static TagSet operator &(TagSet tags, TagExclusion excluded) => new(tags.Except(excluded._tags));

    /// <inheritdoc cref="op_BitwiseAnd(TagSet, TagExclusion)"/>
    public static TagSet operator &(TagExclusion excluded, TagSet tags) => tags & excluded;
}
