using System.Text.Json;
using System.Text.Json.Serialization;

namespace OverpassNet.Entities;

/// <summary>
/// An element created by the query rather than stored in OpenStreetMap,
/// from <see cref="Query.OverpassQueryBuilder.Make"/> or <see cref="Query.OverpassQueryBuilder.Convert"/>.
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
