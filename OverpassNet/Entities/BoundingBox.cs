using System.Text.Json.Serialization;

namespace OverpassNet.Entities;

/// <summary>
/// A rectangle on the map, in degrees
/// </summary>
/// <param name="South">Lowest latitude</param>
/// <param name="West">Lowest longitude</param>
/// <param name="North">Highest latitude</param>
/// <param name="East">Highest longitude</param>
public readonly record struct BoundingBox(
    [property: JsonPropertyName("minlat")] double South,
    [property: JsonPropertyName("minlon")] double West,
    [property: JsonPropertyName("maxlat")] double North,
    [property: JsonPropertyName("maxlon")] double East);
