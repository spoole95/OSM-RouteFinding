using System.Text.Json;
using System.Text.Json.Serialization;

namespace OverpassNet.Entities;

/// <summary>
/// An element created by the query rather than stored in OpenStreetMap,
/// by using <c>make</c> or <c>convert</c> in a raw query.
/// The calculated values are in <see cref="Element.Tags"/>.
/// </summary>
public class DerivedElement(long id) : Element(ElementType.Derived, id)
{
    /// <summary>
    /// The type name given in the query
    /// </summary>
    [JsonIgnore]
    public string DerivedType { get; set; } = "";

    /// <summary>
    /// GeoJSON geometry, when the query gave the element one and output it
    /// </summary>
    public JsonElement? Geometry { get; set; }
}
