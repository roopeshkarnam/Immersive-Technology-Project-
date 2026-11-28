using UnityEngine;

[DisallowMultipleComponent]
public class SolarSystemManager : MonoBehaviour
{
    [Header("AR Camera")]
    [SerializeField] Camera arCamera;
    [Header("Solar System Size")]
    [SerializeField] float spawnDistance = 1.8f;
    [SerializeField] float modelScale = .22f;
    [Header("Controls")]
    [SerializeField] float rotationSensitivity = .25f;
    [SerializeField] float animationSpeed = 1f;

    Transform solarRoot;
    bool paused;
    SolarSystemZoomController zoomController;
    PlanetSelectionController selectionController;
    SolarSystemInputController inputController;
    SolarSystemUIController uiController;
    PlanetOrbit[] planetOrbits = new PlanetOrbit[8];
    Transform[] planetObjects = new Transform[8];
    float[] radiusMultipliers = new float[8];
    float[] massMultipliers = new float[8];
    float[] speedMultipliers = new float[8];
    int selectedPlanet = -1;

    public bool IsPaused { get { return paused; } }
    public float AnimationSpeed { get { return animationSpeed; } }
    public Camera ARCamera { get { return arCamera; } }
    public float SpawnDistance { get { return spawnDistance; } }
    public float ModelScale { get { return modelScale; } }

    void Awake()
    {
        for (int i = 0; i < 8; i++)
        {
            radiusMultipliers[i] = 1f;
            massMultipliers[i] = 1f;
            speedMultipliers[i] = 1f;
        }
    }

    void Start()
    {
        if (arCamera == null) arCamera = Camera.main;
        if (arCamera == null)
        {
            Debug.LogError("Assign the AR Main Camera to SolarSystemManager.");
            enabled = false;
            return;
        }

        SolarSystemBuilder builder = gameObject.AddComponent<SolarSystemBuilder>();
        solarRoot = builder.Build(this);

        zoomController = gameObject.AddComponent<SolarSystemZoomController>();
        zoomController.Setup(solarRoot, spawnDistance, modelScale);

        selectionController = gameObject.AddComponent<PlanetSelectionController>();
        selectionController.Setup(arCamera, this);

        inputController = gameObject.AddComponent<SolarSystemInputController>();
        inputController.Setup(this);

        uiController = gameObject.AddComponent<SolarSystemUIController>();
        uiController.Create(this);
    }

    public void RegisterPlanet(int index, Transform planet, PlanetOrbit orbit)
    {
        if (index < 0 || index >= 8) return;
        planetObjects[index] = planet;
        planetOrbits[index] = orbit;
    }

    public float GetMassMultiplier(int index)
    {
        if (index < 0 || index >= 8) return 1f;
        return massMultipliers[index];
    }

    public void SelectCelestial(CelestialInfo info)
    {
        if (info == null) return;
        ShowInformation(info.displayName, info.description);

        if (info.isPlanet && info.planetIndex >= 0)
        {
            selectedPlanet = info.planetIndex;
            if (zoomController != null) zoomController.Focus(info.transform);
            if (uiController != null)
                uiController.ShowPlanetControls(selectedPlanet, radiusMultipliers[selectedPlanet], massMultipliers[selectedPlanet], speedMultipliers[selectedPlanet]);
        }
        else
        {
            selectedPlanet = -1;
            if (zoomController != null) zoomController.Focus(info.transform);
            if (uiController != null) uiController.HidePlanetControls();
        }
    }

    public void SetPlanetRadius(int index, float multiplier)
    {
        if (index < 0 || index >= 8 || planetObjects[index] == null) return;
        radiusMultipliers[index] = Mathf.Clamp(multiplier, .5f, 2f);
        planetObjects[index].localScale = Vector3.one * PlanetData.Planets[index].size * radiusMultipliers[index];
    }

    public void SetPlanetMass(int index, float multiplier)
    {
        if (index < 0 || index >= 8) return;
        massMultipliers[index] = Mathf.Clamp(multiplier, .5f, 2f);
        // At the same moon-orbit radius, circular orbital speed varies with sqrt(central mass).
    }

    public void SetPlanetOrbitSpeed(int index, float multiplier)
    {
        if (index < 0 || index >= 8 || planetOrbits[index] == null) return;
        speedMultipliers[index] = Mathf.Clamp(multiplier, 0f, 3f);
        planetOrbits[index].speed = PlanetData.Planets[index].orbitSpeed * speedMultipliers[index];
    }

    public void ResetPlanet(int index)
    {
        if (index < 0 || index >= 8) return;
        SetPlanetRadius(index, 1f);
        SetPlanetMass(index, 1f);
        SetPlanetOrbitSpeed(index, 1f);
        if (uiController != null) uiController.ShowPlanetControls(index, 1f, 1f, 1f);
    }

    public void RotateSystem(Vector2 delta)
    {
        if (paused || solarRoot == null) return;
        solarRoot.Rotate(Vector3.up, delta.x * rotationSensitivity, Space.Self);
        solarRoot.Rotate(Vector3.right, -delta.y * rotationSensitivity, Space.Self);
    }

    public void ZoomBy(float amount)
    {
        if (!paused && zoomController != null) zoomController.ChangeZoom(amount);
    }

    public void SelectAt(Vector2 position)
    {
        if (selectionController != null) selectionController.SelectAt(position);
    }

    public void ShowInformation(string title, string description)
    {
        if (uiController != null) uiController.ShowInfo(title, description);
    }

    public void TogglePause()
    {
        paused = !paused;
        if (uiController != null) uiController.SetStatus(paused ? "PAUSED" : "Drag to rotate | Pinch to zoom | Tap a planet");
    }

    public void ResetView()
    {
        paused = false;
        selectedPlanet = -1;
        for (int i = 0; i < 8; i++) ResetPlanet(i);
        if (zoomController != null) zoomController.ResetView();
        ShowInformation("SOLAR SYSTEM", "Tap a planet to inspect it. Change its radius, mass and orbital speed using the controls.");
        if (uiController != null)
        {
            uiController.HidePlanetControls();
            uiController.SetStatus("Drag to rotate | Pinch to zoom | Tap a planet");
        }
    }
}
