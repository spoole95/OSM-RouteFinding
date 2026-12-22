namespace OverpassNet.Tags;

/// <summary>
/// Places to visit and stay. Common values of the <c>tourism</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Tourism.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:tourism</remarks>
public static class Tourism
{
    /// <summary>
    /// <c>tourism</c>, to match any value
    /// </summary>
    public const string Key = "tourism";

    /// <summary>
    /// <c>tourism=hotel</c>
    /// </summary>
    public static Tag Hotel => new(Key, "hotel");

    /// <summary>
    /// <c>tourism=motel</c>
    /// </summary>
    public static Tag Motel => new(Key, "motel");

    /// <summary>
    /// <c>tourism=hostel</c>
    /// </summary>
    public static Tag Hostel => new(Key, "hostel");

    /// <summary>
    /// Including bed and breakfast. <c>tourism=guest_house</c>
    /// </summary>
    public static Tag GuestHouse => new(Key, "guest_house");

    /// <summary>
    /// Holiday flat. <c>tourism=apartment</c>
    /// </summary>
    public static Tag Apartment => new(Key, "apartment");

    /// <summary>
    /// Holiday cottage. <c>tourism=chalet</c>
    /// </summary>
    public static Tag Chalet => new(Key, "chalet");

    /// <summary>
    /// <c>tourism=camp_site</c>
    /// </summary>
    public static Tag CampSite => new(Key, "camp_site");

    /// <summary>
    /// <c>tourism=caravan_site</c>
    /// </summary>
    public static Tag CaravanSite => new(Key, "caravan_site");

    /// <summary>
    /// Staffed mountain hut. <c>tourism=alpine_hut</c>
    /// </summary>
    public static Tag AlpineHut => new(Key, "alpine_hut");

    /// <summary>
    /// Basic hut without staff. <c>tourism=wilderness_hut</c>
    /// </summary>
    public static Tag WildernessHut => new(Key, "wilderness_hut");

    /// <summary>
    /// <c>tourism=attraction</c>
    /// </summary>
    public static Tag Attraction => new(Key, "attraction");

    /// <summary>
    /// <c>tourism=museum</c>
    /// </summary>
    public static Tag Museum => new(Key, "museum");

    /// <summary>
    /// <c>tourism=gallery</c>
    /// </summary>
    public static Tag Gallery => new(Key, "gallery");

    /// <summary>
    /// <c>tourism=artwork</c>
    /// </summary>
    public static Tag Artwork => new(Key, "artwork");

    /// <summary>
    /// <c>tourism=viewpoint</c>
    /// </summary>
    public static Tag Viewpoint => new(Key, "viewpoint");

    /// <summary>
    /// <c>tourism=zoo</c>
    /// </summary>
    public static Tag Zoo => new(Key, "zoo");

    /// <summary>
    /// <c>tourism=aquarium</c>
    /// </summary>
    public static Tag Aquarium => new(Key, "aquarium");

    /// <summary>
    /// <c>tourism=theme_park</c>
    /// </summary>
    public static Tag ThemePark => new(Key, "theme_park");

    /// <summary>
    /// <c>tourism=picnic_site</c>
    /// </summary>
    public static Tag PicnicSite => new(Key, "picnic_site");

    /// <summary>
    /// Such as a tourist office, map or signpost. <c>tourism=information</c>
    /// </summary>
    public static Tag Information => new(Key, "information");
}
