using System.Collections;

namespace OverpassNet.Tags;

/// <summary>
/// Several tags, to match any one of them. Combine tags and sets with <c>|</c>
/// </summary>
/// <example><code>way.WithTag(Highway.Paths | Highway.Pedestrian)</code></example>
public sealed class TagSet : IReadOnlyCollection<Tag>
{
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

    public IEnumerator<Tag> GetEnumerator() => ((IEnumerable<Tag>)_tags).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => string.Join(" | ", _tags);
}
