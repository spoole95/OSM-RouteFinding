namespace OverpassNet.Tags;

/// <summary>
/// Things that block or control a way through. Not named Barrier, as .NET has a class with that name. Common values of the <c>barrier</c> tag
/// </summary>
/// <remarks>For any other value, use <c>new Tag(Barriers.Key, "value")</c>. See https://wiki.openstreetmap.org/wiki/Key:barrier</remarks>
public static class Barriers
{
    /// <summary>
    /// <c>barrier</c>, to match any value
    /// </summary>
    public const string Key = "barrier";

    /// <summary>
    /// <c>barrier=gate</c>
    /// </summary>
    public static Tag Gate => new(Key, "gate");

    /// <summary>
    /// Barrier arm that lifts. <c>barrier=lift_gate</c>
    /// </summary>
    public static Tag LiftGate => new(Key, "lift_gate");

    /// <summary>
    /// Barrier arm that swings. <c>barrier=swing_gate</c>
    /// </summary>
    public static Tag SwingGate => new(Key, "swing_gate");

    /// <summary>
    /// <c>barrier=sliding_gate</c>
    /// </summary>
    public static Tag SlidingGate => new(Key, "sliding_gate");

    /// <summary>
    /// Lets people through, but not animals. <c>barrier=kissing_gate</c>
    /// </summary>
    public static Tag KissingGate => new(Key, "kissing_gate");

    /// <summary>
    /// Section of wire fence that opens. <c>barrier=hampshire_gate</c>
    /// </summary>
    public static Tag HampshireGate => new(Key, "hampshire_gate");

    /// <summary>
    /// Steps over a fence or wall. <c>barrier=stile</c>
    /// </summary>
    public static Tag Stile => new(Key, "stile");

    /// <summary>
    /// <c>barrier=turnstile</c>
    /// </summary>
    public static Tag Turnstile => new(Key, "turnstile");

    /// <summary>
    /// Gap with nothing to open. <c>barrier=entrance</c>
    /// </summary>
    public static Tag Entrance => new(Key, "entrance");

    /// <summary>
    /// <c>barrier=bollard</c>
    /// </summary>
    public static Tag Bollard => new(Key, "bollard");

    /// <summary>
    /// Slows or stops bicycles. <c>barrier=cycle_barrier</c>
    /// </summary>
    public static Tag CycleBarrier => new(Key, "cycle_barrier");

    /// <summary>
    /// Large block that stops vehicles. <c>barrier=block</c>
    /// </summary>
    public static Tag Block => new(Key, "block");

    /// <summary>
    /// <c>barrier=chain</c>
    /// </summary>
    public static Tag Chain => new(Key, "chain");

    /// <summary>
    /// <c>barrier=cattle_grid</c>
    /// </summary>
    public static Tag CattleGrid => new(Key, "cattle_grid");

    /// <summary>
    /// <c>barrier=height_restrictor</c>
    /// </summary>
    public static Tag HeightRestrictor => new(Key, "height_restrictor");

    /// <summary>
    /// <c>barrier=toll_booth</c>
    /// </summary>
    public static Tag TollBooth => new(Key, "toll_booth");

    /// <summary>
    /// <c>barrier=border_control</c>
    /// </summary>
    public static Tag BorderControl => new(Key, "border_control");

    /// <summary>
    /// <c>barrier=fence</c>
    /// </summary>
    public static Tag Fence => new(Key, "fence");

    /// <summary>
    /// <c>barrier=wall</c>
    /// </summary>
    public static Tag Wall => new(Key, "wall");

    /// <summary>
    /// <c>barrier=hedge</c>
    /// </summary>
    public static Tag Hedge => new(Key, "hedge");

    /// <summary>
    /// <c>barrier=ditch</c>
    /// </summary>
    public static Tag Ditch => new(Key, "ditch");

    /// <summary>
    /// Holds back earth. <c>barrier=retaining_wall</c>
    /// </summary>
    public static Tag RetainingWall => new(Key, "retaining_wall");

    /// <summary>
    /// <c>barrier=guard_rail</c>
    /// </summary>
    public static Tag GuardRail => new(Key, "guard_rail");

    /// <summary>
    /// Concrete or plastic blocks along a road. <c>barrier=jersey_barrier</c>
    /// </summary>
    public static Tag JerseyBarrier => new(Key, "jersey_barrier");

    /// <summary>
    /// <c>barrier=city_wall</c>
    /// </summary>
    public static Tag CityWall => new(Key, "city_wall");

    /// <summary>
    /// <c>barrier=kerb</c>
    /// </summary>
    public static Tag Kerb => new(Key, "kerb");
}
