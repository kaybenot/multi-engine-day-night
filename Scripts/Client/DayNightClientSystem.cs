using System.Numerics;
using MultiEngine;

namespace DayNightCycle;

/// <summary>
/// Turns and colors the sun (at night the moon) every frame, dims the ambient light and emits <see cref="DayStarted"/>
/// and <see cref="NightStarted"/> on the client.
/// </summary>
public sealed class DayNightClientSystem : ClientSystem
{
    private static readonly Color32 s_noon = new(255, 242, 229);
    private static readonly Color32 s_horizon = new(255, 138, 64);
    private static readonly Color32 s_moon = new(158, 184, 255);

    private EntityId _clock;
    private bool _night;

    /// <inheritdoc/>
    public override void OnTick(float dt)
    {
        if (!World.TryGetSingleton<DayNight>(out var entity)) return;
        var clock = World.Get<DayNight>(entity);
        float hour = clock.HourAt(NetTime.Now);
        bool night = WorldClock.IsNight(hour);
        Light(clock, hour);

        if (entity == _clock && night != _night)
        {
            if (night) Events.Emit(new NightStarted { Clock = entity });
            else Events.Emit(new DayStarted { Clock = entity });
        }
        _clock = entity;
        _night = night;
    }

    private void Light(in DayNight clock, float hour)
    {
        Vector3 sun = clock.SunDirection(hour);
        bool moon = sun.Y < 0;  // one light is both: they change places at the horizon, where both are dark
        float height = Smooth(MathF.Abs(sun.Y) / 0.25f);  // 0 at the horizon, 1 from about 15 degrees up

        foreach (var e in World.Query<DirectionalLight, Transform>())
        {
            // a ClientOnly light; one from the server is drawn as the server turns it (DayNightServerSystem)
            World.Get<Transform>(e).Rotation = clock.LightRotation(hour);
            ref var light = ref World.Get<DirectionalLight>(e);
            light.Color = moon ? s_moon : Color32.Lerp(s_horizon, s_noon, height);
            light.Intensity = (moon ? clock.MoonIntensity : clock.SunIntensity) * height;
            break;  // the renderer uses the first one too
        }
        // the sky is still bright a while after sunset
        float day = Smooth((sun.Y + 0.15f) / 0.4f);
        foreach (var e in World.Query<AmbientLight>())
        {
            World.Get<AmbientLight>(e).Intensity = clock.NightAmbient + (clock.DayAmbient - clock.NightAmbient) * day;
            break;
        }
    }

    private static float Smooth(float x)
    {
        x = Math.Clamp(x, 0f, 1f);
        return x * x * (3 - 2 * x);
    }
}
