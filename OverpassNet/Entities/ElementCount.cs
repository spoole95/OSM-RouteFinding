using System.Globalization;
using System.Text.Json.Serialization;

namespace OverpassNet.Entities;

/// <summary>
/// How many elements were selected, from <see cref="Query.OverpassQueryBuilder.OutputCount"/>
/// </summary>
public class ElementCount(long id) : Element(ElementType.Count, id)
{
    [JsonIgnore]
    public long Nodes => GetCount("nodes");

    [JsonIgnore]
    public long Ways => GetCount("ways");

    [JsonIgnore]
    public long Relations => GetCount("relations");

    [JsonIgnore]
    public long Areas => GetCount("areas");

    [JsonIgnore]
    public long Total => GetCount("total");

    private long GetCount(string tag) =>
        Tags != null && Tags.TryGetValue(tag, out var value) ? long.Parse(value, CultureInfo.InvariantCulture) : 0;
}
