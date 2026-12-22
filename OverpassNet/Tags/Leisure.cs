namespace OverpassNet.Tags;

/// <summary>
/// Places for sport and free time. Common values of the <c>leisure</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Leisure.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:leisure</remarks>
public static class Leisure
{
    /// <summary>
    /// <c>leisure</c>, to match any value
    /// </summary>
    public const string Key = "leisure";

    /// <summary>
    /// <c>leisure=park</c>
    /// </summary>
    public static Tag Park => new(Key, "park");

    /// <summary>
    /// <c>leisure=garden</c>
    /// </summary>
    public static Tag Garden => new(Key, "garden");

    /// <summary>
    /// <c>leisure=playground</c>
    /// </summary>
    public static Tag Playground => new(Key, "playground");

    /// <summary>
    /// Marked area for a sport, which is in the sport tag. <c>leisure=pitch</c>
    /// </summary>
    public static Tag Pitch => new(Key, "pitch");

    /// <summary>
    /// For running, cycling or horse racing. <c>leisure=track</c>
    /// </summary>
    public static Tag Track => new(Key, "track");

    /// <summary>
    /// <c>leisure=sports_centre</c>
    /// </summary>
    public static Tag SportsCentre => new(Key, "sports_centre");

    /// <summary>
    /// <c>leisure=sports_hall</c>
    /// </summary>
    public static Tag SportsHall => new(Key, "sports_hall");

    /// <summary>
    /// <c>leisure=stadium</c>
    /// </summary>
    public static Tag Stadium => new(Key, "stadium");

    /// <summary>
    /// Gym. <c>leisure=fitness_centre</c>
    /// </summary>
    public static Tag FitnessCentre => new(Key, "fitness_centre");

    /// <summary>
    /// Outdoor exercise equipment. <c>leisure=fitness_station</c>
    /// </summary>
    public static Tag FitnessStation => new(Key, "fitness_station");

    /// <summary>
    /// <c>leisure=swimming_pool</c>
    /// </summary>
    public static Tag SwimmingPool => new(Key, "swimming_pool");

    /// <summary>
    /// Natural water set aside for swimming. <c>leisure=swimming_area</c>
    /// </summary>
    public static Tag SwimmingArea => new(Key, "swimming_area");

    /// <summary>
    /// <c>leisure=water_park</c>
    /// </summary>
    public static Tag WaterPark => new(Key, "water_park");

    /// <summary>
    /// <c>leisure=golf_course</c>
    /// </summary>
    public static Tag GolfCourse => new(Key, "golf_course");

    /// <summary>
    /// <c>leisure=miniature_golf</c>
    /// </summary>
    public static Tag MiniatureGolf => new(Key, "miniature_golf");

    /// <summary>
    /// <c>leisure=ice_rink</c>
    /// </summary>
    public static Tag IceRink => new(Key, "ice_rink");

    /// <summary>
    /// <c>leisure=bowling_alley</c>
    /// </summary>
    public static Tag BowlingAlley => new(Key, "bowling_alley");

    /// <summary>
    /// <c>leisure=horse_riding</c>
    /// </summary>
    public static Tag HorseRiding => new(Key, "horse_riding");

    /// <summary>
    /// <c>leisure=nature_reserve</c>
    /// </summary>
    public static Tag NatureReserve => new(Key, "nature_reserve");

    /// <summary>
    /// Land open to the public. <c>leisure=common</c>
    /// </summary>
    public static Tag Common => new(Key, "common");

    /// <summary>
    /// <c>leisure=dog_park</c>
    /// </summary>
    public static Tag DogPark => new(Key, "dog_park");

    /// <summary>
    /// <c>leisure=marina</c>
    /// </summary>
    public static Tag Marina => new(Key, "marina");

    /// <summary>
    /// For launching boats. <c>leisure=slipway</c>
    /// </summary>
    public static Tag Slipway => new(Key, "slipway");

    /// <summary>
    /// <c>leisure=fishing</c>
    /// </summary>
    public static Tag Fishing => new(Key, "fishing");

    /// <summary>
    /// <c>leisure=bird_hide</c>
    /// </summary>
    public static Tag BirdHide => new(Key, "bird_hide");

    /// <summary>
    /// <c>leisure=picnic_table</c>
    /// </summary>
    public static Tag PicnicTable => new(Key, "picnic_table");

    /// <summary>
    /// <c>leisure=bandstand</c>
    /// </summary>
    public static Tag Bandstand => new(Key, "bandstand");

    /// <summary>
    /// <c>leisure=dance</c>
    /// </summary>
    public static Tag Dance => new(Key, "dance");

    /// <summary>
    /// <c>leisure=amusement_arcade</c>
    /// </summary>
    public static Tag AmusementArcade => new(Key, "amusement_arcade");

    /// <summary>
    /// <c>leisure=resort</c>
    /// </summary>
    public static Tag Resort => new(Key, "resort");

    /// <summary>
    /// <c>leisure=sauna</c>
    /// </summary>
    public static Tag Sauna => new(Key, "sauna");

    /// <summary>
    /// <c>leisure=firepit</c>
    /// </summary>
    public static Tag Firepit => new(Key, "firepit");
}
