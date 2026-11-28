using UnityEngine;

[System.Serializable]
public class PlanetInfo
{
    public string planetName;
    public string description;
    public float orbitDistance;
    public float size;
    public float orbitSpeed;
    public float mass;
    public Color color;
}

public static class PlanetData
{
    public static readonly PlanetInfo[] Planets =
    {
        new PlanetInfo { planetName="MERCURY", description="The smallest planet and closest to the Sun. Diameter: 4,879 km. Year: 88 Earth days.", orbitDistance=.25f, size=.050f, orbitSpeed=48f, mass=.055f, color=new Color(.58f,.55f,.50f) },
        new PlanetInfo { planetName="VENUS", description="A rocky planet with a very thick, hot atmosphere. Diameter: 12,104 km. Year: 225 Earth days.", orbitDistance=.39f, size=.067f, orbitSpeed=36f, mass=.815f, color=new Color(.88f,.58f,.30f) },
        new PlanetInfo { planetName="EARTH", description="Our home planet. Diameter: 12,742 km. One natural moon. Year: 365.25 days.", orbitDistance=.55f, size=.073f, orbitSpeed=29f, mass=1f, color=new Color(.10f,.35f,.90f) },
        new PlanetInfo { planetName="MARS", description="The Red Planet. Diameter: 6,779 km. It has two small moons: Phobos and Deimos.", orbitDistance=.73f, size=.061f, orbitSpeed=23f, mass=.107f, color=new Color(.78f,.25f,.12f) },
        new PlanetInfo { planetName="JUPITER", description="The largest planet. Diameter: 139,820 km. Its four large moons are Io, Europa, Ganymede and Callisto.", orbitDistance=1.18f, size=.150f, orbitSpeed=13f, mass=317.8f, color=new Color(.75f,.48f,.29f) },
        new PlanetInfo { planetName="SATURN", description="The ringed gas giant. Diameter: 116,460 km. Titan is its largest moon.", orbitDistance=1.68f, size=.132f, orbitSpeed=10f, mass=95.2f, color=new Color(.82f,.70f,.46f) },
        new PlanetInfo { planetName="URANUS", description="An ice giant that rotates on its side. Diameter: 50,724 km.", orbitDistance=2.22f, size=.105f, orbitSpeed=7f, mass=14.5f, color=new Color(.36f,.76f,.82f) },
        new PlanetInfo { planetName="NEPTUNE", description="The outermost planet. Diameter: 49,244 km. Triton is its largest moon.", orbitDistance=2.76f, size=.105f, orbitSpeed=5f, mass=17.1f, color=new Color(.13f,.27f,.86f) }
    };
}
