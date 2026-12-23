using MultiEngine;

namespace DayNightCycle;

/// <summary>
/// Keeps the clock's moment fresh, so that a saved game continues at its hour, turns a sun the server owns and emits
/// <see cref="DayStarted"/> and <see cref="NightStarted"/> on the server.
/// </summary>
public sealed class DayNightServerSystem : ServerSystem
{
    // how old the moment in the component may get: what a saved game can be behind
    private const double RefreshSeconds = 5;

    private EntityId _clock;
    private bool _night;

    /// <inheritdoc/>
    public override void OnTick(float dt)
    {
        if (!World.TryGetSingleton<DayNight>(out var entity)) return;
        ref var clock = ref World.Get<DayNight>(entity);
        if (!World.Has<AlwaysRelevant>(entity))
        {
            World.Add<AlwaysRelevant>(entity);  // every player needs the clock, wherever its entity stands
            clock = ref World.Get<DayNight>(entity);  // adding a component may move the others
        }
        long now = NetTime.Now;
        // a clock from the scene has no moment yet, one from a saved game has another world's: it starts at its hour
        if (clock.HourTime <= 0 || clock.HourTime > now) clock.HourTime = now;
        else if (NetTime.ToSeconds(now - clock.HourTime) >= RefreshSeconds)
        {
            clock.Hour = clock.HourAt(now);
            clock.HourTime = now;
        }

        float hour = clock.HourAt(now);
        foreach (var e in World.Query<DirectionalLight, Transform>())
        {
            World.Get<Transform>(e).Rotation = clock.LightRotation(hour);
            break;  // the renderer uses the first one too
        }

        bool night = WorldClock.IsNight(hour);
        if (entity == _clock && night != _night)
        {
            if (night) Events.Emit(new NightStarted { Clock = entity });
            else Events.Emit(new DayStarted { Clock = entity });
        }
        _clock = entity;
        _night = night;
    }
}
