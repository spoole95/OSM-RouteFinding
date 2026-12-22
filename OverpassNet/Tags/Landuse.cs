namespace OverpassNet.Tags;

/// <summary>
/// What land is used for. Common values of the <c>landuse</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Landuse.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:landuse</remarks>
public static class Landuse
{
    /// <summary>
    /// <c>landuse</c>, to match any value
    /// </summary>
    public const string Key = "landuse";

    /// <summary>
    /// <c>landuse=residential</c>
    /// </summary>
    public static Tag Residential => new(Key, "residential");

    /// <summary>
    /// Offices and services. <c>landuse=commercial</c>
    /// </summary>
    public static Tag Commercial => new(Key, "commercial");

    /// <summary>
    /// <c>landuse=retail</c>
    /// </summary>
    public static Tag Retail => new(Key, "retail");

    /// <summary>
    /// <c>landuse=industrial</c>
    /// </summary>
    public static Tag Industrial => new(Key, "industrial");

    /// <summary>
    /// Fields for crops or animals. <c>landuse=farmland</c>
    /// </summary>
    public static Tag Farmland => new(Key, "farmland");

    /// <summary>
    /// <c>landuse=farmyard</c>
    /// </summary>
    public static Tag Farmyard => new(Key, "farmyard");

    /// <summary>
    /// <c>landuse=meadow</c>
    /// </summary>
    public static Tag Meadow => new(Key, "meadow");

    /// <summary>
    /// <c>landuse=orchard</c>
    /// </summary>
    public static Tag Orchard => new(Key, "orchard");

    /// <summary>
    /// <c>landuse=vineyard</c>
    /// </summary>
    public static Tag Vineyard => new(Key, "vineyard");

    /// <summary>
    /// <c>landuse=plant_nursery</c>
    /// </summary>
    public static Tag PlantNursery => new(Key, "plant_nursery");

    /// <summary>
    /// <c>landuse=greenhouse_horticulture</c>
    /// </summary>
    public static Tag GreenhouseHorticulture => new(Key, "greenhouse_horticulture");

    /// <summary>
    /// Trees, usually managed. <c>landuse=forest</c>
    /// </summary>
    public static Tag Forest => new(Key, "forest");

    /// <summary>
    /// <c>landuse=grass</c>
    /// </summary>
    public static Tag Grass => new(Key, "grass");

    /// <summary>
    /// <c>landuse=flowerbed</c>
    /// </summary>
    public static Tag Flowerbed => new(Key, "flowerbed");

    /// <summary>
    /// <c>landuse=village_green</c>
    /// </summary>
    public static Tag VillageGreen => new(Key, "village_green");

    /// <summary>
    /// <c>landuse=recreation_ground</c>
    /// </summary>
    public static Tag RecreationGround => new(Key, "recreation_ground");

    /// <summary>
    /// <c>landuse=allotments</c>
    /// </summary>
    public static Tag Allotments => new(Key, "allotments");

    /// <summary>
    /// <c>landuse=cemetery</c>
    /// </summary>
    public static Tag Cemetery => new(Key, "cemetery");

    /// <summary>
    /// <c>landuse=religious</c>
    /// </summary>
    public static Tag Religious => new(Key, "religious");

    /// <summary>
    /// <c>landuse=education</c>
    /// </summary>
    public static Tag Education => new(Key, "education");

    /// <summary>
    /// <c>landuse=military</c>
    /// </summary>
    public static Tag Military => new(Key, "military");

    /// <summary>
    /// <c>landuse=railway</c>
    /// </summary>
    public static Tag Railway => new(Key, "railway");

    /// <summary>
    /// <c>landuse=garages</c>
    /// </summary>
    public static Tag Garages => new(Key, "garages");

    /// <summary>
    /// <c>landuse=construction</c>
    /// </summary>
    public static Tag Construction => new(Key, "construction");

    /// <summary>
    /// Cleared for new buildings. <c>landuse=brownfield</c>
    /// </summary>
    public static Tag Brownfield => new(Key, "brownfield");

    /// <summary>
    /// Planned for building, but not built on before. <c>landuse=greenfield</c>
    /// </summary>
    public static Tag Greenfield => new(Key, "greenfield");

    /// <summary>
    /// <c>landuse=quarry</c>
    /// </summary>
    public static Tag Quarry => new(Key, "quarry");

    /// <summary>
    /// <c>landuse=landfill</c>
    /// </summary>
    public static Tag Landfill => new(Key, "landfill");

    /// <summary>
    /// <c>landuse=reservoir</c>
    /// </summary>
    public static Tag Reservoir => new(Key, "reservoir");

    /// <summary>
    /// Holds water, such as to prevent flooding. <c>landuse=basin</c>
    /// </summary>
    public static Tag Basin => new(Key, "basin");

    /// <summary>
    /// <c>landuse=aquaculture</c>
    /// </summary>
    public static Tag Aquaculture => new(Key, "aquaculture");

    /// <summary>
    /// <c>landuse=salt_pond</c>
    /// </summary>
    public static Tag SaltPond => new(Key, "salt_pond");
}
