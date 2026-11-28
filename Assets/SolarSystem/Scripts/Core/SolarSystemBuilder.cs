using UnityEngine;

public class SolarSystemBuilder : MonoBehaviour
{
    public Transform Build(SolarSystemManager manager)
    {
        GameObject root = new GameObject("Solar System Model");
        root.transform.SetParent(manager.ARCamera.transform, false);
        root.transform.localPosition = new Vector3(0, 0, manager.SpawnDistance);
        root.transform.localScale = Vector3.one * manager.ModelScale;

        CreateSun(root.transform);
        Transform[] pivots = new Transform[PlanetData.Planets.Length];

        for (int i = 0; i < PlanetData.Planets.Length; i++)
        {
            PlanetInfo data = PlanetData.Planets[i];
            CreateOrbit(root.transform, data.orbitDistance);

            GameObject pivot = new GameObject(data.planetName + " Orbit Pivot");
            pivot.transform.SetParent(root.transform, false);
            pivots[i] = pivot.transform;

            PlanetOrbit orbit = pivot.AddComponent<PlanetOrbit>();
            orbit.speed = data.orbitSpeed;
            orbit.manager = manager;

            GameObject planet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            planet.name = data.planetName;
            planet.transform.SetParent(pivot.transform, false);
            planet.transform.localPosition = new Vector3(data.orbitDistance, 0, 0);
            planet.transform.localScale = Vector3.one * data.size;
            planet.GetComponent<Renderer>().material = MakeMaterial(data.color);

            PlanetSpin spin = planet.AddComponent<PlanetSpin>();
            spin.manager = manager;
            CelestialInfo info = planet.AddComponent<CelestialInfo>();
            info.displayName = data.planetName;
            info.description = data.description;
            info.planetIndex = i;
            info.isPlanet = true;
            manager.RegisterPlanet(i, planet.transform, orbit);

            if (i == 5) CreateSaturnRings(planet.transform);
        }

        CreateMoons(manager, pivots);
        CreateAsteroidBelt(root.transform);
        return root.transform;
    }

    void CreateSun(Transform parent)
    {
        GameObject sun = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sun.name = "SUN";
        sun.transform.SetParent(parent, false);
        sun.transform.localScale = Vector3.one * .23f;
        Material mat = MakeMaterial(new Color(1f, .48f, .04f));
        if (mat.HasProperty("_EmissionColor"))
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(1f, .35f, .015f) * 2.5f);
        }
        sun.GetComponent<Renderer>().material = mat;
        CelestialInfo info = sun.AddComponent<CelestialInfo>();
        info.displayName = "THE SUN";
        info.description = "The star at the centre of our Solar System. It is about 4.6 billion years old.";

        GameObject lightObject = new GameObject("Sun Light");
        lightObject.transform.SetParent(parent, false);
        Light sunLight = lightObject.AddComponent<Light>();
        sunLight.type = LightType.Point;
        sunLight.color = new Color(1f, .75f, .42f);
        sunLight.intensity = 2f;
        sunLight.range = 7f;
        sunLight.shadows = LightShadows.None;
    }

    void CreateOrbit(Transform parent, float radius)
    {
        GameObject path = new GameObject("Planet Orbit Path");
        path.transform.SetParent(parent, false);
        LineRenderer line = path.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 100;
        line.startWidth = .004f;
        line.endWidth = .004f;
        line.material = MakeMaterial(new Color(.35f, .60f, .95f));
        for (int i = 0; i < 100; i++)
        {
            float angle = i * Mathf.PI * 2f / 100f;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius));
        }
    }

    void CreateMoons(SolarSystemManager manager, Transform[] pivots)
    {
        AddMoon(manager, pivots[2], 2, "MOON", .10f, .038f, 20f, new Color(.85f,.85f,.82f), "Earth's natural satellite.");
        AddMoon(manager, pivots[3], 3, "PHOBOS", .085f, .022f, 28f, new Color(.78f,.64f,.52f), "The larger and closer moon of Mars.");
        AddMoon(manager, pivots[3], 3, "DEIMOS", .12f, .019f, -13f, new Color(.88f,.77f,.63f), "The smaller and more distant moon of Mars.");
        AddMoon(manager, pivots[4], 4, "IO", .13f, .034f, 25f, new Color(1f,.78f,.28f), "A volcanically active moon of Jupiter.");
        AddMoon(manager, pivots[4], 4, "EUROPA", .16f, .032f, 19f, new Color(.95f,.88f,.76f), "An icy moon of Jupiter; it may have an ocean beneath its surface.");
        AddMoon(manager, pivots[4], 4, "GANYMEDE", .19f, .040f, 14f, new Color(.78f,.70f,.60f), "The largest moon in the Solar System.");
        AddMoon(manager, pivots[4], 4, "CALLISTO", .22f, .037f, -10f, new Color(.68f,.60f,.52f), "An ancient, heavily cratered moon of Jupiter.");
        AddMoon(manager, pivots[5], 5, "TITAN", .12f, .038f, 12f, new Color(1f,.72f,.38f), "Saturn's largest moon, with a thick atmosphere.");
        AddMoon(manager, pivots[5], 5, "ENCELADUS", .15f, .025f, -17f, Color.white, "An icy moon of Saturn that ejects water-ice plumes.");
        AddMoon(manager, pivots[5], 5, "RHEA", .18f, .030f, 9f, new Color(.86f,.87f,.86f), "A large icy moon of Saturn.");
        AddMoon(manager, pivots[6], 6, "TITANIA", .11f, .030f, 13f, new Color(.82f,.83f,.88f), "The largest moon of Uranus.");
        AddMoon(manager, pivots[6], 6, "OBERON", .16f, .028f, -9f, new Color(.72f,.69f,.68f), "A dark, cratered moon of Uranus.");
        AddMoon(manager, pivots[7], 7, "TRITON", .13f, .034f, -12f, new Color(.92f,.82f,.78f), "Neptune's largest moon; it orbits in the opposite direction.");
    }

    void AddMoon(SolarSystemManager manager, Transform planetPivot, int planetIndex, string moonName, float distance, float size, float speed, Color color, string description)
    {
        Transform planet = planetPivot.Find(PlanetData.Planets[planetIndex].planetName);
        GameObject pivot = new GameObject(moonName + " Orbit Pivot");
        pivot.transform.SetParent(planetPivot, false);
        pivot.transform.localPosition = planet.localPosition;
        CreateMoonOrbitLine(pivot.transform, distance);

        GameObject moon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        moon.name = moonName;
        moon.transform.SetParent(pivot.transform, false);
        moon.transform.localPosition = new Vector3(distance, 0, 0);
        moon.transform.localScale = Vector3.one * size;
        moon.GetComponent<Renderer>().material = MakeMaterial(color);
        CelestialInfo info = moon.AddComponent<CelestialInfo>();
        info.displayName = moonName;
        info.description = description;
        info.planetIndex = planetIndex;

        MoonOrbit orbit = pivot.AddComponent<MoonOrbit>();
        orbit.speed = speed;
        orbit.manager = manager;
        orbit.planetIndex = planetIndex;
    }

    void CreateMoonOrbitLine(Transform parent, float radius)
    {
        GameObject path = new GameObject("Moon Orbit Path");
        path.transform.SetParent(parent, false);
        LineRenderer line = path.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 64;
        line.startWidth = .003f;
        line.endWidth = .003f;
        line.material = MakeMaterial(new Color(.45f,.85f,1f));
        for (int i = 0; i < 64; i++)
        {
            float angle = i * Mathf.PI * 2f / 64f;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius));
        }
    }

    void CreateSaturnRings(Transform planet)
    {
        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.name = "Saturn Rings";
        ring.transform.SetParent(planet, false);
        ring.transform.localRotation = Quaternion.Euler(90, 0, 0);
        ring.transform.localScale = new Vector3(2.1f, .008f, 2.1f);
        ring.GetComponent<Renderer>().material = MakeMaterial(new Color(.84f,.73f,.57f));
        Collider collider = ring.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
    }

    void CreateAsteroidBelt(Transform parent)
    {
        GameObject belt = new GameObject("ASTEROID BELT");
        belt.transform.SetParent(parent, false);
        Random.InitState(4826);
        for (int i = 0; i < 180; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(.88f, 1.07f);
            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Asteroid";
            rock.transform.SetParent(belt.transform, false);
            rock.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, Random.Range(-.025f,.025f), Mathf.Sin(angle) * radius);
            float size = Random.Range(.0035f,.0075f);
            rock.transform.localScale = Vector3.one * size;
            rock.GetComponent<Renderer>().material = MakeMaterial(new Color(.75f,.42f,.20f));
            Collider collider = rock.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }
        CelestialInfo info = belt.AddComponent<CelestialInfo>();
        info.displayName = "ASTEROID BELT";
        info.description = "A region of rocky bodies between Mars and Jupiter. Asteroids are enlarged in this educational model.";
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        Material material = new Material(shader);
        material.color = color;
        return material;
    }
}
