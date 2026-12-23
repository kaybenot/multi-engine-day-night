using MultiEngine;

namespace Samples.StreetLamps;

/// <summary>A lamp that is lit at night (the Street Lamps sample of the package Day and Night).</summary>
[Component]
public partial struct StreetLamp : IComponent
{
    /// <summary>Lumens while it is lit.</summary>
    public float Intensity;
}
