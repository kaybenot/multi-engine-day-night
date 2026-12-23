using MultiEngine;

namespace DayNightCycle;

/// <summary>
/// The time of day in a world. Reading works on the server and on clients; only the server may change it. In a map
/// without a <see cref="DayNight"/> clock it is always noon.
/// </summary>
/// <example>
/// <code>
/// if (WorldClock.IsNight(World)) SpawnWolves();
/// WorldClock.SetHour(World, 6);   // server: everybody slept until the morning
/// </code>
/// </example>
public static class WorldClock
{
    /// <summary>The sun rises at this hour.</summary>
    public const float Sunrise = 6;
    /// <summary>The sun sets at this hour.</summary>
    public const float Sunset = 18;

    /// <summary>The hour now, 0 to 24 (13.5 = half past one in the afternoon).</summary>
    /// <param name="world">The system's World.</param>
    public static float Hour(World world) =>
        world.TryGetSingleton<DayNight>(out var clock) ? world.Get<DayNight>(clock).HourAt(NetTime.Now) : 12;

    /// <summary>The sun is below the horizon.</summary>
    /// <param name="world">The system's World.</param>
    public static bool IsNight(World world) => IsNight(Hour(world));

    /// <summary>The sun is below the horizon at this hour.</summary>
    /// <param name="hour">0 to 24.</param>
    public static bool IsNight(float hour) => hour < Sunrise || hour >= Sunset;

    /// <summary>The time as text, "07:05".</summary>
    /// <param name="hour">0 to 24.</param>
    public static string Format(float hour)
    {
        int minutes = (int)(hour * 60) % (24 * 60);
        return $"{minutes / 60:00}:{minutes % 60:00}";
    }

    /// <summary>Server: jumps to an hour. Passing sunrise or sunset this way starts the day or the night.</summary>
    /// <param name="world">The system's World.</param>
    /// <param name="hour">0 to 24.</param>
    public static void SetHour(World world, float hour) => Change(world, hour, null, null);

    /// <summary>Server: how many real seconds a day takes, from now on (the hour stays).</summary>
    /// <param name="world">The system's World.</param>
    /// <param name="seconds">More than 0.</param>
    public static void SetDayLength(World world, float seconds) => Change(world, null, seconds, null);

    /// <summary>Server: stops the clock or lets it run again (the hour stays).</summary>
    /// <param name="world">The system's World.</param>
    /// <param name="paused">True: stop.</param>
    public static void SetPaused(World world, bool paused) => Change(world, null, null, paused);

    private static void Change(World world, float? hour, float? dayLength, bool? paused)
    {
        if (!world.TryGetSingleton<DayNight>(out var entity)) return;
        ref var clock = ref world.Get<DayNight>(entity);
        long now = NetTime.Now;
        clock.Hour = hour ?? clock.HourAt(now);
        clock.HourTime = now;
        if (dayLength is { } seconds) clock.DayLength = seconds;
        if (paused is { } p) clock.Paused = p;
    }
}
