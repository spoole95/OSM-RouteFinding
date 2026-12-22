namespace OverpassNet.Tags;

/// <summary>
/// Types of building. Most only have the value yes. Common values of the <c>building</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Building.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:building</remarks>
public static class Building
{
    /// <summary>
    /// <c>building</c>, to match any value
    /// </summary>
    public const string Key = "building";

    /// <summary>
    /// Any type. <c>building=yes</c>
    /// </summary>
    public static Tag Yes => new(Key, "yes");

    /// <summary>
    /// <c>building=house</c>
    /// </summary>
    public static Tag House => new(Key, "house");

    /// <summary>
    /// <c>building=detached</c>
    /// </summary>
    public static Tag Detached => new(Key, "detached");

    /// <summary>
    /// <c>building=semidetached_house</c>
    /// </summary>
    public static Tag SemidetachedHouse => new(Key, "semidetached_house");

    /// <summary>
    /// Row of joined houses. <c>building=terrace</c>
    /// </summary>
    public static Tag Terrace => new(Key, "terrace");

    /// <summary>
    /// <c>building=bungalow</c>
    /// </summary>
    public static Tag Bungalow => new(Key, "bungalow");

    /// <summary>
    /// <c>building=apartments</c>
    /// </summary>
    public static Tag Apartments => new(Key, "apartments");

    /// <summary>
    /// <c>building=residential</c>
    /// </summary>
    public static Tag Residential => new(Key, "residential");

    /// <summary>
    /// <c>building=dormitory</c>
    /// </summary>
    public static Tag Dormitory => new(Key, "dormitory");

    /// <summary>
    /// <c>building=static_caravan</c>
    /// </summary>
    public static Tag StaticCaravan => new(Key, "static_caravan");

    /// <summary>
    /// <c>building=cabin</c>
    /// </summary>
    public static Tag Cabin => new(Key, "cabin");

    /// <summary>
    /// <c>building=hut</c>
    /// </summary>
    public static Tag Hut => new(Key, "hut");

    /// <summary>
    /// <c>building=shed</c>
    /// </summary>
    public static Tag Shed => new(Key, "shed");

    /// <summary>
    /// <c>building=garage</c>
    /// </summary>
    public static Tag Garage => new(Key, "garage");

    /// <summary>
    /// <c>building=garages</c>
    /// </summary>
    public static Tag Garages => new(Key, "garages");

    /// <summary>
    /// <c>building=carport</c>
    /// </summary>
    public static Tag Carport => new(Key, "carport");

    /// <summary>
    /// <c>building=outbuilding</c>
    /// </summary>
    public static Tag Outbuilding => new(Key, "outbuilding");

    /// <summary>
    /// <c>building=commercial</c>
    /// </summary>
    public static Tag Commercial => new(Key, "commercial");

    /// <summary>
    /// <c>building=office</c>
    /// </summary>
    public static Tag Office => new(Key, "office");

    /// <summary>
    /// <c>building=retail</c>
    /// </summary>
    public static Tag Retail => new(Key, "retail");

    /// <summary>
    /// <c>building=supermarket</c>
    /// </summary>
    public static Tag Supermarket => new(Key, "supermarket");

    /// <summary>
    /// <c>building=kiosk</c>
    /// </summary>
    public static Tag Kiosk => new(Key, "kiosk");

    /// <summary>
    /// <c>building=industrial</c>
    /// </summary>
    public static Tag Industrial => new(Key, "industrial");

    /// <summary>
    /// <c>building=warehouse</c>
    /// </summary>
    public static Tag Warehouse => new(Key, "warehouse");

    /// <summary>
    /// Factory. <c>building=manufacture</c>
    /// </summary>
    public static Tag Manufacture => new(Key, "manufacture");

    /// <summary>
    /// <c>building=hangar</c>
    /// </summary>
    public static Tag Hangar => new(Key, "hangar");

    /// <summary>
    /// Farmhouse. <c>building=farm</c>
    /// </summary>
    public static Tag Farm => new(Key, "farm");

    /// <summary>
    /// Farm building that isn't a home. <c>building=farm_auxiliary</c>
    /// </summary>
    public static Tag FarmAuxiliary => new(Key, "farm_auxiliary");

    /// <summary>
    /// <c>building=barn</c>
    /// </summary>
    public static Tag Barn => new(Key, "barn");

    /// <summary>
    /// <c>building=stable</c>
    /// </summary>
    public static Tag Stable => new(Key, "stable");

    /// <summary>
    /// <c>building=greenhouse</c>
    /// </summary>
    public static Tag Greenhouse => new(Key, "greenhouse");

    /// <summary>
    /// <c>building=silo</c>
    /// </summary>
    public static Tag Silo => new(Key, "silo");

    /// <summary>
    /// <c>building=school</c>
    /// </summary>
    public static Tag School => new(Key, "school");

    /// <summary>
    /// <c>building=kindergarten</c>
    /// </summary>
    public static Tag Kindergarten => new(Key, "kindergarten");

    /// <summary>
    /// <c>building=college</c>
    /// </summary>
    public static Tag College => new(Key, "college");

    /// <summary>
    /// <c>building=university</c>
    /// </summary>
    public static Tag University => new(Key, "university");

    /// <summary>
    /// <c>building=hospital</c>
    /// </summary>
    public static Tag Hospital => new(Key, "hospital");

    /// <summary>
    /// <c>building=hotel</c>
    /// </summary>
    public static Tag Hotel => new(Key, "hotel");

    /// <summary>
    /// <c>building=public</c>
    /// </summary>
    public static Tag Public => new(Key, "public");

    /// <summary>
    /// <c>building=civic</c>
    /// </summary>
    public static Tag Civic => new(Key, "civic");

    /// <summary>
    /// <c>building=government</c>
    /// </summary>
    public static Tag Government => new(Key, "government");

    /// <summary>
    /// <c>building=fire_station</c>
    /// </summary>
    public static Tag FireStation => new(Key, "fire_station");

    /// <summary>
    /// <c>building=train_station</c>
    /// </summary>
    public static Tag TrainStation => new(Key, "train_station");

    /// <summary>
    /// <c>building=church</c>
    /// </summary>
    public static Tag Church => new(Key, "church");

    /// <summary>
    /// <c>building=chapel</c>
    /// </summary>
    public static Tag Chapel => new(Key, "chapel");

    /// <summary>
    /// <c>building=cathedral</c>
    /// </summary>
    public static Tag Cathedral => new(Key, "cathedral");

    /// <summary>
    /// <c>building=mosque</c>
    /// </summary>
    public static Tag Mosque => new(Key, "mosque");

    /// <summary>
    /// <c>building=synagogue</c>
    /// </summary>
    public static Tag Synagogue => new(Key, "synagogue");

    /// <summary>
    /// <c>building=temple</c>
    /// </summary>
    public static Tag Temple => new(Key, "temple");

    /// <summary>
    /// <c>building=sports_hall</c>
    /// </summary>
    public static Tag SportsHall => new(Key, "sports_hall");

    /// <summary>
    /// <c>building=boathouse</c>
    /// </summary>
    public static Tag Boathouse => new(Key, "boathouse");

    /// <summary>
    /// <c>building=bunker</c>
    /// </summary>
    public static Tag Bunker => new(Key, "bunker");

    /// <summary>
    /// Open sided, such as over fuel pumps. <c>building=roof</c>
    /// </summary>
    public static Tag Roof => new(Key, "roof");

    /// <summary>
    /// <c>building=ruins</c>
    /// </summary>
    public static Tag Ruins => new(Key, "ruins");

    /// <summary>
    /// <c>building=construction</c>
    /// </summary>
    public static Tag Construction => new(Key, "construction");
}
