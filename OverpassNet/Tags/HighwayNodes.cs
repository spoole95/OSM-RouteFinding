using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OverpassNet.Tags;

/// <summary>
/// Node specific tags for highways
/// </summary>
public enum HighwayNodes : ulong
{
    BusStop = 1UL << 30,
    Crossing = 1UL << 31,
    CyclistWaitingAid = 1UL << 32,
    Elevator = 1UL << 33,
    EmergencyBay = 1UL << 34,
    EmergencyAccessPoint = 1UL << 35,
    GiveWay = 1UL << 36,
    Hitchiking = 1UL << 37,
    Ladder = 1UL << 38,
    Milestone = 1UL << 39,
    MiniRoundabout = 1UL << 40,
    MotorwayJunction = 1UL << 41,
    PassingPlace = 1UL << 42,
    Platform = 1UL << 43,
    RestArea = 1UL << 44,
    Services = 1UL << 45,
    SpeedCamera = 1UL << 46,
    SpeedDisplay = 1UL << 47,
    /// <summary>
    /// A stop sign.	
    /// Node
    /// </summary>
    Stop = 1UL << 48,

    /// <summary>
    /// A street light, lamppost, street lamp, light standard, or lamp standard is a raised source of light on the edge of a road, which is turned on or lit at a certain time every night
    /// Node
    /// </summary>
    StreetLamp = 1UL << 49,

    /// <summary>
    /// A toll gantry is a gantry suspended over a way, usually a motorway, as part of a system of electronic toll collection. For a toll booth with any kind of barrier or booth see: barrier=toll_booth
    /// Node
    /// </summary>
    TollGantry = 1UL << 50,

    /// <summary>
    /// Mirror that reflects the traffic on one road when direct view is blocked.	
    /// Node
    /// </summary>
    TrafficMirror = 1UL << 51,

    /// <summary>
    /// Lights that control the traffic	
    /// Node
    /// </summary>
    TrafficSignals = 1UL << 52,

    /// <summary>
    /// Designated place to start on a trail or route	
    /// Node
    /// </summary>
    Trailhead = 1UL << 53,

    /// <summary>
    /// A turning circle is a rounded, widened area usually, but not necessarily, at the end of a road to facilitate easier turning of a vehicle. Also known as a cul de sac.
    /// Node
    /// </summary>
    TurningCircle = 1UL << 54,

    /// <summary>
    /// A widened area of a highway with a non-traversable island for turning around, often circular and at the end of a road.
    /// Node
    /// </summary>
    TurningLoop = 1UL << 55,
}
