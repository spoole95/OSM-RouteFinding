namespace OverpassNet.Entities;

/// <summary>
/// A position in degrees
/// </summary>
/// <param name="Lat">Latitude, north is positive</param>
/// <param name="Lon">Longitude, east is positive</param>
public readonly record struct Coordinate(double Lat, double Lon);
