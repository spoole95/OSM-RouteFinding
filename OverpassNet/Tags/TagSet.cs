using System.Collections;

namespace OverpassNet.Tags;

/// <summary>
/// Several tags, to match any one of them. Combine tags and sets with <c>|</c>,
/// and leave tags out with <c>&amp; ~</c>
/// </summary>
/// <example><code>way.WithTag(Highway.Paths | Highway.Pedestrian)</code></example>
public sealed class TagSet : IReadOnlyCollection<Tag>
{
    internal const string AndMessage = "An element can't have two values for the same key, so this would never match. For elements with both of two different tags, use WithTag(...) twice. To leave tags out, use & ~";

    private readonly Tag[] _tags;

    public TagSet(IEnumerable<Tag> tags)
    {
        _tags = tags.Distinct().ToArray();
    }

    public int Count => _tags.Length;

    public static implicit operator TagSet(Tag tag) => new([tag]);

    /// <summary>
    /// Any of the tags in either set
    /// </summary>
    public static TagSet operator |(TagSet left, TagSet right) => new(left._tags.Concat(right._tags));

    /// <summary>
    /// Everything except these tags, to take them out of a set with <c>&amp;</c>
    /// </summary>
    /// <example><code>way.WithTag(Highway.Paths &amp; ~(Highway.Steps | Highway.Corridor))</code></example>
    public static TagExclusion operator ~(TagSet tags) => new(tags);

    /// <summary>
    /// Not supported, this only exists to explain why
    /// </summary>
    [Obsolete(AndMessage, error: true)]
    public static TagSet operator &(TagSet left, TagSet right) => throw new NotSupportedException(AndMessage);

    public IEnumerator<Tag> GetEnumerator() => ((IEnumerable<Tag>)_tags).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => string.Join(" | ", _tags);
}
