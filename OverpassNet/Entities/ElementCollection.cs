using System.Globalization;
using System.Text.Json.Serialization;

namespace OverpassNet.Entities;

/// <summary>
/// The results of a query. Lookups such as <see cref="Nodes"/> and <see cref="Bounds"/> are worked out the first time they
/// are used, then kept, so later changes to <see cref="Elements"/> are not included.
/// </summary>
public class ElementCollection
{
    internal const string TotalLengthType = "total_length";

    private Dictionary<ulong, Node>? _nodes;
    private Dictionary<ulong, Way>? _ways;
    private Dictionary<ulong, Relation>? _relations;
    private Dictionary<ulong, Area>? _areas;
    private BoundingBox? _bounds;

    public object? Version { get; set; }

    public string? Generator { get; set; }

    [JsonPropertyName("osm3s")]
    public OSM3SInfo? OSM3S { get; set; }

    public string? Copyright { get; set; }

    public string? Attribution { get; set; }

    public string? License { get; set; }

    /// <summary>
    /// Message from the Overpass server about how the query ran, e.g. a warning
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// Everything returned, in the order the server sent it
    /// </summary>
    public IReadOnlyCollection<Element>? Elements { get; set; }

    /// <summary>
    /// Nodes by id
    /// </summary>
    [JsonIgnore]
    public IReadOnlyDictionary<ulong, Node> Nodes => _nodes ??= ById<Node>();

    /// <summary>
    /// Ways by id
    /// </summary>
    [JsonIgnore]
    public IReadOnlyDictionary<ulong, Way> Ways => _ways ??= ById<Way>();

    /// <summary>
    /// Relations by id
    /// </summary>
    [JsonIgnore]
    public IReadOnlyDictionary<ulong, Relation> Relations => _relations ??= ById<Relation>();

    /// <summary>
    /// Areas by id, see <see cref="Query.OverpassQueryBuilder.Areas"/>
    /// </summary>
    [JsonIgnore]
    public IReadOnlyDictionary<ulong, Area> Areas => _areas ??= ById<Area>();

    /// <summary>
    /// The box around every node, or null when there are none. Ways and relations are not included, unless their nodes are too
    /// </summary>
    [JsonIgnore]
    public BoundingBox? Bounds => _bounds ??= FindBounds();

    /// <summary>
    /// Results of each <see cref="Query.OverpassQueryBuilder.OutputCount"/> in the query, in order
    /// </summary>
    [JsonIgnore]
    public IEnumerable<ElementCount> Counts => Elements?.OfType<ElementCount>() ?? [];

    /// <summary>
    /// Results of each <see cref="Query.OverpassQueryBuilder.OutputTotalLength"/> in the query in metres, in order
    /// </summary>
    [JsonIgnore]
    public IEnumerable<double> TotalLengths => Derived
        .Where(x => x.DerivedType == TotalLengthType)
        .Select(x => double.Parse(x.Tags!["metres"], CultureInfo.InvariantCulture));

    /// <summary>
    /// Elements created by a raw query, in order
    /// </summary>
    [JsonIgnore]
    public IEnumerable<DerivedElement> Derived => Elements?.OfType<DerivedElement>() ?? [];

    private BoundingBox? FindBounds()
    {
        if (Nodes.Count == 0)
        {
            return null;
        }

        var (south, west, north, east) = (double.MaxValue, double.MaxValue, double.MinValue, double.MinValue);
        foreach (var node in Nodes.Values)
        {
            south = Math.Min(south, node.Lat);
            west = Math.Min(west, node.Lon);
            north = Math.Max(north, node.Lat);
            east = Math.Max(east, node.Lon);
        }
        return new BoundingBox(south, west, north, east);
    }

    private Dictionary<ulong, T> ById<T>() where T : Element
    {
        var result = new Dictionary<ulong, T>();
        foreach (var element in Elements?.OfType<T>() ?? [])
        {
            //The same element can be returned more than once, when a query has several outputs
            result.TryAdd((ulong)element.Id, element);
        }
        return result;
    }
}
