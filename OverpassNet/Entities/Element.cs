using OverpassNet.Tags;
using System.Text.Json.Serialization;

namespace OverpassNet.Entities;

public abstract class Element
{
    public Element(ElementType type, long id)
    {
        Type = type;
        Id = id;
    }

    public ElementType Type { get; }
    public long Id { get; }
    public IReadOnlyDictionary<string, string>? Tags { get; set; }

    /// <summary>
    /// The middle of the bounding box, when output with <see cref="Query.OutputGeometry.Center"/>. Nodes have their own position instead
    /// </summary>
    public Coordinate? Center { get; set; }

    /// <summary>
    /// When output with <see cref="Query.OutputGeometry.Bounds"/> or <see cref="Query.OutputGeometry.Full"/>
    /// </summary>
    public BoundingBox? Bounds { get; set; }

    public DateTime? Timestamp { get; set; }
    public int? Version { get; set; }
    public int? Changeset { get; set; }
    public string? User { get; set; }
    [JsonPropertyName("uid")]
    public ulong? UId { get; set; }

    /// <summary>
    /// Whether it has a tag, with any value
    /// </summary>
    public bool HasTag(string key) => Tags?.ContainsKey(key) ?? false;

    /// <summary>
    /// Whether it has any one of these tags
    /// </summary>
    /// <example><code>way.HasTag(Highway.Primary | Highway.Secondary)</code></example>
    public bool HasTag(params Tag[] anyOf) => HasTag((IEnumerable<Tag>)anyOf);

    /// <inheritdoc cref="HasTag(Tag[])"/>
    /// <example><code>way.HasTag(Highway.Paths)</code></example>
    public bool HasTag(IEnumerable<Tag> anyOf) =>
        Tags is { } tags && anyOf.Any(x => tags.TryGetValue(x.Key, out var value) && value == x.Value);

    public override string ToString()
    {
        if (Tags?.TryGetValue("name", out var nameTag) ?? false)
        {
            return nameTag;
        }
        return $"{Type} {Id}";
    }
}
