# Day and Night

A clock of the game world that every player sees the same, a sun and a moon that follow it, and events when day and night
begin.

## Quick start

1. Install the package: Tools > Package Manager > Registry > Day and Night > **Install**.
2. Add a **DayNight** component (Add Component > Game (C#) > Day and Night) to one entity of the scene. It must be an
   entity of the server, so not a ClientOnly one.
3. Have a DirectionalLight and, for softer nights, an AmbientLight in the scene.
4. Press Play. A day takes 20 minutes; set **Day Length** to 60 to watch a whole one.

The sample **Street Lamps** (Package Manager > Day and Night > Samples) shows all of it, with a day that lasts a minute. It
needs an empty scene with a camera.

## Usage example

```csharp
using DayNightCycle;
using MultiEngine;

namespace MyGame;

public sealed class WolvesSystem : ServerSystem
{
    [Handler] void OnNight(in NightStarted e) => Log.Info("the wolves come out");
    [Handler] void OnDay(in DayStarted e) => Log.Info("the wolves go home");

    // everybody is in bed
    void SkipTheNight() => WorldClock.SetHour(World, WorldClock.Sunrise);
}
```

A clock on the screen reads the same hour on the client:

```csharp
using DayNightCycle;
using MultiEngine;

namespace MyGame;

public sealed class ClockSystem : ClientSystem
{
    public override void OnTick(float dt)
    {
        string text = WorldClock.Format(WorldClock.Hour(World));   // "07:05"
    }
}
```

## The clock

| Call | Where | What it does |
|---|---|---|
| `WorldClock.Hour(World)` | everywhere | the hour, 0 to 24 (noon when the map has no clock) |
| `WorldClock.IsNight(World)` | everywhere | from 18:00 to 6:00 |
| `WorldClock.Format(hour)` | everywhere | the hour as `"07:05"` |
| `WorldClock.SetHour(World, hour)` | server | jumps to an hour |
| `WorldClock.SetDayLength(World, seconds)` | server | how long a day takes from now on |
| `WorldClock.SetPaused(World, true)` | server | stops the clock |

`DayStarted` and `NightStarted` come in the server's world and in every client's, also when a jump passes sunrise or
sunset. They do not come when the map starts: ask `IsNight` in `OnStart`.

The clock follows the server's network time: a paused game stops it. A saved game continues at the hour it was saved at
(up to 5 seconds of real time earlier).

## The light

The first DirectionalLight of the map is the sun by day and the moon at night. The package sets its direction, color and
intensity; the scene's values of these do not matter while the game runs. The AmbientLight only changes its intensity.

- A light marked **ClientOnly** is turned on each client in every frame and costs no traffic. Prefer it for long days.
- A light the server owns is turned by the server and sent like any moving entity, so server code sees it as well.

| Field of DayNight | Default | |
|---|---|---|
| Hour | 8 | when the map starts |
| Day Length | 1200 | real seconds a day takes |
| Paused | off | |
| Latitude | 45 | 0: the sun passes overhead; 60: it stays low |
| Heading | 0 | turns the sun's path. 0: it rises in +X and stands over +Z at noon |
| Sun Intensity | 100000 | lux |
| Moon Intensity | 3000 | lux, far more than a real moon, so that nights can be played |
| Day Ambient, Night Ambient | 100000, 5000 | lux of the AmbientLight |

Days and nights are equally long all year. Seasons and weather are not part of the package.
