namespace OverpassNet;

/// <summary>
/// The licence of OpenStreetMap data. It applies to query results and anything made from them, such as routes,
/// and is separate from the licence of this library.
/// </summary>
public static class OsmLicense
{
    /// <summary>
    /// Credit to show wherever the data, or something made from it, is displayed. It should link to <see cref="AttributionUrl"/>
    /// </summary>
    public const string Copyright = "\u00a9 OpenStreetMap contributors";

    /// <summary>
    /// Page explaining how to credit OpenStreetMap
    /// </summary>
    public const string AttributionUrl = "https://www.openstreetmap.org/copyright";

    /// <summary>
    /// The Open Database License (ODbL) 1.0
    /// </summary>
    public const string LicenseUrl = "https://opendatacommons.org/licenses/odbl/1-0/";
}
