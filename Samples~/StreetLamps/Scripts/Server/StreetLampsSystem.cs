using System.Numerics;
using DayNightCycle;
using MultiEngine;

namespace Samples.StreetLamps;

// Street Lamps - the sample of the package Day and Night.
//
// Press Play: a day lasts a minute, the shadows of the houses follow the sun, and the lamps are lit from dusk to dawn.
// The server creates a clock, a sun and an ambient light if the scene has none. The lamps only listen to the events.
public sealed class StreetLampsSystem : ServerSystem
{
    public override void OnStart()
    {
        if (!World.TryGetSingleton<DayNight>(out _)) World.Add(World.Create(), new DayNight { Hour = 15, DayLength = 60 });
        if (!World.TryGetSingleton<DirectionalLight>(out _))
        {
            var sun = World.Create();
            World.Add(sun, new Transform());
            World.Add(sun, new DirectionalLight());
        }
        if (!World.TryGetSingleton<AmbientLight>(out _)) World.Add(World.Create(), new AmbientLight());

        Box(new Vector3(0, -0.2f, 0), new Vector3(30, 0.2f, 16), new Color32(96, 100, 92));
        Box(new Vector3(0, 0, 0), new Vector3(30, 0.02f, 4), new Color32(58, 58, 62));
        for (int i = 0; i < 4; i++)
        {
            float x = -9 + i * 6;
            Box(new Vector3(x, 0, -5), new Vector3(3.5f, 3 + i % 2, 3), new Color32(206, 178, 150));
            Box(new Vector3(x + 2.8f, 0, -2.4f), new Vector3(0.12f, 3, 0.12f), new Color32(40, 42, 46));
            var lamp = Box(new Vector3(x + 2.8f, 3, -2.4f), new Vector3(0.35f), new Color32(255, 214, 150));
            World.Get<Model>(lamp).Flags = Model.FlagNoShadowCasting;
            World.Add(lamp, new PointLight { Color = new Color32(255, 196, 120), Intensity = 0, Range = 9 });
            World.Add(lamp, new StreetLamp { Intensity = 4e6f /* lumens: the exposure is set for daylight */ });
        }
        Switch(WorldClock.IsNight(World));
    }

    // what a player sees depends on their viewer (usually their character): here the middle of the street
    public override void OnPlayerConnected(Player player)
    {
        var viewer = World.Create();
        World.Add(viewer, new Transform());
        World.SetOwner(viewer, player);
        Net.SetViewer(player, viewer);
    }

    public override void OnPlayerDisconnected(Player player)
    {
        EntityId viewer = Net.ViewerOf(player);
        if (viewer.IsValid) World.Destroy(viewer);
    }

    [Handler] void OnNight(in NightStarted e) => Switch(true);
    [Handler] void OnDay(in DayStarted e) => Switch(false);

    void Switch(bool on)
    {
        foreach (var e in World.Query<StreetLamp, PointLight>())
            World.Get<PointLight>(e).Intensity = on ? World.Get<StreetLamp>(e).Intensity : 0;
        Log.Info($"[street lamps] {WorldClock.Format(WorldClock.Hour(World))}: lamps {(on ? "on" : "off")}");
    }

    EntityId Box(Vector3 position, Vector3 scale, Color32 tint)
    {
        var e = World.Create();
        World.Add(e, new Transform { Position = position, Scale = scale });
        World.Add(e, new Model { Tint = tint });
        return e;
    }
}
