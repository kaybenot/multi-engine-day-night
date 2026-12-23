using System.Numerics;
using MultiEngine;

namespace DayNightCycle;

/// <summary>
/// The clock of a map: put it on one entity of the scene. The server owns the time; clients work out the hour
/// themselves from a moment the server sent, so a running clock costs almost no traffic.
/// Read it with <see cref="WorldClock"/>.
/// </summary>
/// <remarks>
/// The map's DirectionalLight becomes the sun (at night the moon) and its AmbientLight dims. Both are optional: without
/// them the clock and its events still work. A ClientOnly light turns every frame without any traffic; one the server
/// owns is turned by the server and smoothed like any moving entity.
/// </remarks>
[Component(Category = "Day and Night")]
public partial struct DayNight : IComponent
{
    /// <summary>The hour (0 to 24). In the scene: when the map starts. While it runs: the hour at <see cref="HourTime"/>.</summary>
    [Sync(SyncMode.Reliable)] [Range(0, 24)] public float Hour;
    /// <summary>The network time at which it was <see cref="Hour"/> (set by the server).</summary>
    [Sync(SyncMode.Reliable)] [HideInInspector] public long HourTime;
    /// <summary>Real seconds a whole day takes. Change it at run time with <see cref="WorldClock.SetDayLength"/>.</summary>
    [Sync(SyncMode.Reliable)] public float DayLength;
    /// <summary>The clock stands still. Change it at run time with <see cref="WorldClock.SetPaused"/>.</summary>
    [Sync(SyncMode.Reliable)] public bool Paused;
    /// <summary>How far from the equator the map is, in degrees: 0 = the sun passes overhead, 60 = it stays low.</summary>
    [Sync(SyncMode.Reliable)] [Range(0, 85)] public float Latitude;
    /// <summary>Turns the sun's path around the map, in degrees. 0: it rises in +X and stands over +Z at noon.</summary>
    [Sync(SyncMode.Reliable)] [Range(-180, 180)] public float Heading;
    /// <summary>The sun high in the sky, in lux.</summary>
    [Sync(SyncMode.Reliable)] public float SunIntensity;
    /// <summary>The moon high in the sky, in lux. Far brighter than a real one (0.3), so that nights can be played.</summary>
    [Sync(SyncMode.Reliable)] public float MoonIntensity;
    /// <summary>The AmbientLight by day, in lux.</summary>
    [Sync(SyncMode.Reliable)] public float DayAmbient;
    /// <summary>The AmbientLight at night, in lux.</summary>
    [Sync(SyncMode.Reliable)] public float NightAmbient;

    /// <summary>Eight in the morning, a day of 20 minutes, 45 degrees from the equator.</summary>
    public DayNight()
    {
        Hour = 8;
        HourTime = 0;
        DayLength = 1200;
        Paused = false;
        Latitude = 45;
        Heading = 0;
        SunIntensity = 100000;
        MoonIntensity = 3000;
        DayAmbient = 100000;
        NightAmbient = 5000;
    }

    /// <summary>The hour (0 to 24) at a moment of network time.</summary>
    /// <param name="time">Network time (<see cref="NetTime.Now"/>).</param>
    public readonly float HourAt(long time)
    {
        double hour = Hour;
        if (!Paused && DayLength > 0) hour += NetTime.ToSeconds(time - HourTime) / DayLength * 24;
        hour %= 24;
        return (float)(hour < 0 ? hour + 24 : hour);
    }

    /// <summary>The direction from the ground to the sun at an hour, length 1. Below the horizon at night.</summary>
    /// <param name="hour">0 to 24; the sun rises at 6 and sets at 18.</param>
    public readonly Vector3 SunDirection(float hour)
    {
        float angle = (hour - 12) / 24 * MathF.Tau;
        float latitude = Latitude * MathF.PI / 180;
        var direction = new Vector3(-MathF.Sin(angle), MathF.Cos(latitude) * MathF.Cos(angle), MathF.Sin(latitude) * MathF.Cos(angle));
        return Vector3.Transform(direction, Quaternion.CreateFromAxisAngle(Vector3.UnitY, Heading * MathF.PI / 180));
    }

    /// <summary>The rotation of the DirectionalLight at an hour: from the sun, at night from the moon opposite to it.</summary>
    /// <param name="hour">0 to 24.</param>
    public readonly Quaternion LightRotation(float hour)
    {
        Vector3 source = SunDirection(hour);
        if (source.Y < 0) source = -source;
        return Transform.FromYawPitchRoll(MathF.Atan2(source.X, source.Z), MathF.Asin(Math.Clamp(-source.Y, -1f, 1f)));
    }
}

/// <summary>The sun came up: in the server's world and in every client's (<c>[Handler] void OnDay(in DayStarted e)</c>).</summary>
[Event]
public partial struct DayStarted : IEvent
{
    /// <summary>The entity with the <see cref="DayNight"/> clock.</summary>
    public EntityId Clock;
}

/// <summary>The sun went down: in the server's world and in every client's.</summary>
[Event]
public partial struct NightStarted : IEvent
{
    /// <summary>The entity with the <see cref="DayNight"/> clock.</summary>
    public EntityId Clock;
}
