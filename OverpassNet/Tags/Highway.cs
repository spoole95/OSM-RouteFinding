namespace OverpassNet.Tags;

/// <summary>
/// Roads, paths and things found along them. Common values of the <c>highway</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Highway.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:highway</remarks>
public static class Highway
{
    /// <summary>
    /// <c>highway</c>, to match any value
    /// </summary>
    public const string Key = "highway";

    /// <summary>
    /// Major road with restricted access, usually with a hard shoulder. <c>highway=motorway</c>
    /// </summary>
    public static Tag Motorway => new(Key, "motorway");

    /// <summary>
    /// The most important roads that aren't motorways. <c>highway=trunk</c>
    /// </summary>
    public static Tag Trunk => new(Key, "trunk");

    /// <summary>
    /// Links large towns, such as an A road in the UK. <c>highway=primary</c>
    /// </summary>
    public static Tag Primary => new(Key, "primary");

    /// <summary>
    /// Links towns, such as a B road in the UK. <c>highway=secondary</c>
    /// </summary>
    public static Tag Secondary => new(Key, "secondary");

    /// <summary>
    /// Links small towns and villages, or busy streets in a town. <c>highway=tertiary</c>
    /// </summary>
    public static Tag Tertiary => new(Key, "tertiary");

    /// <summary>
    /// Minor public road that isn't mainly for reaching homes. It doesn't mean the type is unknown. <c>highway=unclassified</c>
    /// </summary>
    public static Tag Unclassified => new(Key, "unclassified");

    /// <summary>
    /// Street lined with homes. <c>highway=residential</c>
    /// </summary>
    public static Tag Residential => new(Key, "residential");

    /// <summary>
    /// Road of unknown type, which needs checking. <c>highway=road</c>
    /// </summary>
    public static Tag Road => new(Key, "road");

    /// <summary>
    /// Slip road to or from a motorway. <c>highway=motorway_link</c>
    /// </summary>
    public static Tag MotorwayLink => new(Key, "motorway_link");

    /// <summary>
    /// Slip road to or from a trunk road. <c>highway=trunk_link</c>
    /// </summary>
    public static Tag TrunkLink => new(Key, "trunk_link");

    /// <summary>
    /// Slip road to or from a primary road. <c>highway=primary_link</c>
    /// </summary>
    public static Tag PrimaryLink => new(Key, "primary_link");

    /// <summary>
    /// Slip road to or from a secondary road. <c>highway=secondary_link</c>
    /// </summary>
    public static Tag SecondaryLink => new(Key, "secondary_link");

    /// <summary>
    /// Slip road to or from a tertiary road. <c>highway=tertiary_link</c>
    /// </summary>
    public static Tag TertiaryLink => new(Key, "tertiary_link");

    /// <summary>
    /// Street where people walking have priority over cars. <c>highway=living_street</c>
    /// </summary>
    public static Tag LivingStreet => new(Key, "living_street");

    /// <summary>
    /// Access road, such as a driveway, car park aisle or alley. <c>highway=service</c>
    /// </summary>
    public static Tag Service => new(Key, "service");

    /// <summary>
    /// Street or square mainly for walking, such as a shopping street. <c>highway=pedestrian</c>
    /// </summary>
    public static Tag Pedestrian => new(Key, "pedestrian");

    /// <summary>
    /// For farm or forestry vehicles. <c>highway=track</c>
    /// </summary>
    public static Tag Track => new(Key, "track");

    /// <summary>
    /// Road only for buses. <c>highway=busway</c>
    /// </summary>
    public static Tag Busway => new(Key, "busway");

    /// <summary>
    /// Track that steers buses, which other traffic can't use. <c>highway=bus_guideway</c>
    /// </summary>
    public static Tag BusGuideway => new(Key, "bus_guideway");

    /// <summary>
    /// Lane for stopping vehicles with failed brakes. <c>highway=escape</c>
    /// </summary>
    public static Tag Escape => new(Key, "escape");

    /// <summary>
    /// For motor racing. <c>highway=raceway</c>
    /// </summary>
    public static Tag Raceway => new(Key, "raceway");

    /// <summary>
    /// Mainly for walking, including pavements mapped separately. <c>highway=footway</c>
    /// </summary>
    public static Tag Footway => new(Key, "footway");

    /// <summary>
    /// For any use except cars, or of no specific type. <c>highway=path</c>
    /// </summary>
    public static Tag Path => new(Key, "path");

    /// <summary>
    /// Mainly for cycling. <c>highway=cycleway</c>
    /// </summary>
    public static Tag Cycleway => new(Key, "cycleway");

    /// <summary>
    /// Mainly for horse riding. <c>highway=bridleway</c>
    /// </summary>
    public static Tag Bridleway => new(Key, "bridleway");

    /// <summary>
    /// Outdoor steps. <c>highway=steps</c>
    /// </summary>
    public static Tag Steps => new(Key, "steps");

    /// <summary>
    /// Hallway inside a building. <c>highway=corridor</c>
    /// </summary>
    public static Tag Corridor => new(Key, "corridor");

    /// <summary>
    /// Climbing route with fixed cables. <c>highway=via_ferrata</c>
    /// </summary>
    public static Tag ViaFerrata => new(Key, "via_ferrata");

    /// <summary>
    /// Being built. The final type is in the construction tag. <c>highway=construction</c>
    /// </summary>
    public static Tag Construction => new(Key, "construction");

    /// <summary>
    /// Planned. The final type is in the proposed tag. <c>highway=proposed</c>
    /// </summary>
    public static Tag Proposed => new(Key, "proposed");

    /// <summary>
    /// Where people can cross the road. <c>highway=crossing</c>
    /// </summary>
    public static Tag Crossing => new(Key, "crossing");

    /// <summary>
    /// <c>highway=bus_stop</c>
    /// </summary>
    public static Tag BusStop => new(Key, "bus_stop");

    /// <summary>
    /// Where passengers wait for a bus. <c>highway=platform</c>
    /// </summary>
    public static Tag Platform => new(Key, "platform");

    /// <summary>
    /// Traffic lights. <c>highway=traffic_signals</c>
    /// </summary>
    public static Tag TrafficSignals => new(Key, "traffic_signals");

    /// <summary>
    /// Stop sign. <c>highway=stop</c>
    /// </summary>
    public static Tag Stop => new(Key, "stop");

    /// <summary>
    /// Give way sign. <c>highway=give_way</c>
    /// </summary>
    public static Tag GiveWay => new(Key, "give_way");

    /// <summary>
    /// Roundabout that large vehicles can drive over. <c>highway=mini_roundabout</c>
    /// </summary>
    public static Tag MiniRoundabout => new(Key, "mini_roundabout");

    /// <summary>
    /// Where a motorway exit starts, often with a junction number. <c>highway=motorway_junction</c>
    /// </summary>
    public static Tag MotorwayJunction => new(Key, "motorway_junction");

    /// <summary>
    /// Widened area for turning round, usually at the end of a road. <c>highway=turning_circle</c>
    /// </summary>
    public static Tag TurningCircle => new(Key, "turning_circle");

    /// <summary>
    /// Turning area with an island in the middle. <c>highway=turning_loop</c>
    /// </summary>
    public static Tag TurningLoop => new(Key, "turning_loop");

    /// <summary>
    /// Widened part of a narrow road, for passing. <c>highway=passing_place</c>
    /// </summary>
    public static Tag PassingPlace => new(Key, "passing_place");

    /// <summary>
    /// <c>highway=speed_camera</c>
    /// </summary>
    public static Tag SpeedCamera => new(Key, "speed_camera");

    /// <summary>
    /// <c>highway=street_lamp</c>
    /// </summary>
    public static Tag StreetLamp => new(Key, "street_lamp");

    /// <summary>
    /// <c>highway=milestone</c>
    /// </summary>
    public static Tag Milestone => new(Key, "milestone");

    /// <summary>
    /// Lift for people. <c>highway=elevator</c>
    /// </summary>
    public static Tag Elevator => new(Key, "elevator");

    /// <summary>
    /// <c>highway=ladder</c>
    /// </summary>
    public static Tag Ladder => new(Key, "ladder");

    /// <summary>
    /// Place to stop by the road if you break down. <c>highway=emergency_bay</c>
    /// </summary>
    public static Tag EmergencyBay => new(Key, "emergency_bay");

    /// <summary>
    /// Sign with a number to give the emergency services. <c>highway=emergency_access_point</c>
    /// </summary>
    public static Tag EmergencyAccessPoint => new(Key, "emergency_access_point");

    /// <summary>
    /// Place to stop and rest, without fuel. <c>highway=rest_area</c>
    /// </summary>
    public static Tag RestArea => new(Key, "rest_area");

    /// <summary>
    /// Service station with fuel and food. <c>highway=services</c>
    /// </summary>
    public static Tag Services => new(Key, "services");

    /// <summary>
    /// Electronic toll collection above the road. <c>highway=toll_gantry</c>
    /// </summary>
    public static Tag TollGantry => new(Key, "toll_gantry");

    /// <summary>
    /// <c>highway=traffic_mirror</c>
    /// </summary>
    public static Tag TrafficMirror => new(Key, "traffic_mirror");

    /// <summary>
    /// Start of a walking or cycling route. <c>highway=trailhead</c>
    /// </summary>
    public static Tag Trailhead => new(Key, "trailhead");

    /// <summary>
    /// Public roads of any size, not including <see cref="LinkRoads"/>
    /// </summary>
    public static TagSet Roads { get; } = Motorway | Trunk | Primary | Secondary | Tertiary | Unclassified | Residential | Road;

    /// <summary>
    /// Slip roads
    /// </summary>
    public static TagSet LinkRoads { get; } = MotorwayLink | TrunkLink | PrimaryLink | SecondaryLink | TertiaryLink;

    /// <summary>
    /// Every type usually open to cars: <see cref="Roads"/>, <see cref="LinkRoads"/>, <see cref="LivingStreet"/> and <see cref="Service"/>.
    /// Some are private, which is in the access tag
    /// </summary>
    public static TagSet ForCars { get; } = Roads | LinkRoads | LivingStreet | Service;

    /// <summary>
    /// For walking, cycling or riding, not including <see cref="Pedestrian"/> streets
    /// </summary>
    public static TagSet Paths { get; } = Footway | Path | Cycleway | Bridleway | Steps | Corridor | ViaFerrata;

    /// <summary>
    /// For particular uses, rather than general traffic
    /// </summary>
    public static TagSet SpecialRoads { get; } = LivingStreet | Service | Pedestrian | Track | Busway | BusGuideway | Escape | Raceway;
}
