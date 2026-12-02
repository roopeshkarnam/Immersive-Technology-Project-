
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class SolarSystemUIController : MonoBehaviour
{
    Text infoText;
    Text statusText;
    Text radiusValueText;
    Text massValueText;
    Text speedValueText;

    GameObject controlsPanel;
    Button controlsButton;

    Slider radiusSlider;
    Slider massSlider;
    Slider speedSlider;

    SolarSystemManager manager;
    int currentPlanet = -1;

    public void Create(SolarSystemManager solarManager)
    {
        manager = solarManager;

        GameObject canvasObject = new GameObject(
            "Solar System UI",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        // TOP SECTION

        MakeText(canvasObject.transform,
            "SOLAR SYSTEM EXPLORER",
            new Vector2(.05f, .945f),
            new Vector2(.95f, .985f),
            34, TextAnchor.MiddleCenter, FontStyle.Bold);

        statusText = MakeText(canvasObject.transform,
            "Tap a planet to explore",
            new Vector2(.05f, .91f),
            new Vector2(.95f, .945f),
            21, TextAnchor.MiddleCenter, FontStyle.Normal);

        MakeButton(canvasObject.transform,
            "PAUSE",
            new Vector2(.04f, .85f),
            new Vector2(.33f, .895f),
            manager.TogglePause);

        MakeButton(canvasObject.transform,
            "RESET VIEW",
            new Vector2(.35f, .85f),
            new Vector2(.65f, .895f),
            manager.ResetView);

        controlsButton = MakeButton(canvasObject.transform,
            "CONTROLS",
            new Vector2(.67f, .85f),
            new Vector2(.96f, .895f),
            ToggleControls);

        controlsButton.gameObject.SetActive(false);

        // INFORMATION PANEL

        GameObject infoPanel = MakePanel(
            canvasObject.transform,
            "Planet Information",
            new Vector2(.04f, .025f),
            new Vector2(.96f, .235f),
            new Color(.01f, .025f, .07f, .94f)
        );

        infoText = MakeText(infoPanel.transform,
            "WELCOME TO THE SOLAR SYSTEM\n\nTap any planet to explore its information and properties.",
            new Vector2(.06f, .08f),
            new Vector2(.94f, .92f),
            25, TextAnchor.MiddleLeft, FontStyle.Normal);

        // COLLAPSIBLE CONTROLS PANEL

        controlsPanel = MakePanel(
            canvasObject.transform,
            "Planet Controls",
            new Vector2(.04f, .27f),
            new Vector2(.96f, .66f),
            new Color(.01f, .025f, .07f, .96f)
        );

        MakeText(controlsPanel.transform,
            "PLANET SIMULATION",
            new Vector2(.05f, .83f),
            new Vector2(.95f, .98f),
            27, TextAnchor.MiddleCenter, FontStyle.Bold);

        radiusSlider = MakeSlider(
            controlsPanel.transform,
            "RADIUS", .62f,
            out radiusValueText,
            value => manager.SetPlanetRadius(currentPlanet, value)
        );

        massSlider = MakeSlider(
            controlsPanel.transform,
            "MASS", .40f,
            out massValueText,
            value => manager.SetPlanetMass(currentPlanet, value)
        );

        speedSlider = MakeSlider(
            controlsPanel.transform,
            "ORBITAL SPEED", .18f,
            out speedValueText,
            value => manager.SetPlanetOrbitSpeed(currentPlanet, value)
        );

        MakeButton(controlsPanel.transform,
            "RESET VALUES",
            new Vector2(.20f, .015f),
            new Vector2(.80f, .13f),
            ResetCurrentPlanet);

        controlsPanel.SetActive(false);
    }

    // SHOW PLANET INFORMATION

    public void ShowInfo(string title, string description)
    {
        if (infoText != null)
            infoText.text = title.ToUpper() + "\n\n" + description;
    }

    // SHOW SELECTED PLANET CONTROLS

    public void ShowPlanetControls(
        int index, float radius, float mass, float speed)
    {
        currentPlanet = index;

        if (controlsButton != null)
            controlsButton.gameObject.SetActive(true);

        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        SetSlider(radiusSlider, radius, radiusValueText);
        SetSlider(massSlider, mass, massValueText);
        SetSlider(speedSlider, speed, speedValueText);
    }

    public void HidePlanetControls()
    {
        currentPlanet = -1;

        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        if (controlsButton != null)
            controlsButton.gameObject.SetActive(false);
    }

    // OPEN OR CLOSE CONTROLS

    void ToggleControls()
    {
        if (controlsPanel == null) return;

        bool showControls = !controlsPanel.activeSelf;
        controlsPanel.SetActive(showControls);

        if (controlsButton != null)
        {
            Text buttonText = controlsButton.GetComponentInChildren<Text>();
            if (buttonText != null)
                buttonText.text = showControls ? "HIDE CONTROLS" : "CONTROLS";
        }
    }

    // RESET SELECTED PLANET

    void ResetCurrentPlanet()
    {
        if (currentPlanet < 0) return;

        manager.ResetPlanet(currentPlanet);
    }

    public void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }

    // CREATE SLIDERS

    Slider MakeSlider(
        Transform parent,
        string label,
        float y,
        out Text valueText,
        UnityAction<float> action)
    {
        MakeText(parent, label,
            new Vector2(.05f, y),
            new Vector2(.34f, y + .14f),
            22, TextAnchor.MiddleLeft, FontStyle.Bold);

        Text displayText = MakeText(parent, "x1.00",
            new Vector2(.77f, y),
            new Vector2(.95f, y + .14f),
            21, TextAnchor.MiddleRight, FontStyle.Normal);

        valueText = displayText;

        GameObject sliderObject = new GameObject(
            label + " Slider",
            typeof(RectTransform),
            typeof(Slider)
        );

        sliderObject.transform.SetParent(parent, false);

        RectTransform sliderRect =
            sliderObject.GetComponent<RectTransform>();

        sliderRect.anchorMin = new Vector2(.36f, y + .035f);
        sliderRect.anchorMax = new Vector2(.74f, y + .105f);
        sliderRect.offsetMin = Vector2.zero;
        sliderRect.offsetMax = Vector2.zero;

        MakeImage(sliderObject.transform,
            "Background",
            new Color(.25f, .30f, .38f, 1f),
            new Vector2(0, .30f),
            new Vector2(1, .70f));

        Image fill = MakeImage(sliderObject.transform,
            "Fill",
            new Color(.10f, .60f, 1f, 1f),
            new Vector2(0, .30f),
            new Vector2(.5f, .70f));

        Image handle = MakeImage(sliderObject.transform,
            "Handle",
            Color.white,
            new Vector2(.45f, 0),
            new Vector2(.55f, 1));

        Slider slider = sliderObject.GetComponent<Slider>();

        slider.targetGraphic = handle;
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;

        slider.minValue = label == "ORBITAL SPEED" ? 0f : .5f;
        slider.maxValue = label == "ORBITAL SPEED" ? 3f : 2f;
        slider.value = 1f;

        slider.onValueChanged.AddListener(action);

        slider.onValueChanged.AddListener(
            value => displayText.text = "x" + value.ToString("0.00")
        );

        return slider;
    }

    // UPDATE SLIDER VALUES

    void SetSlider(Slider slider, float value, Text valueText)
    {
        if (slider == null) return;

        slider.SetValueWithoutNotify(value);
        valueText.text = "x" + value.ToString("0.00");
    }

    // CREATE UI IMAGE

    Image MakeImage(
        Transform parent,
        string objectName,
        Color color,
        Vector2 min,
        Vector2 max)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = obj.GetComponent<Image>();
        image.color = color;

        return image;
    }

    // CREATE UI PANEL

    GameObject MakePanel(
        Transform parent,
        string panelName,
        Vector2 min,
        Vector2 max,
        Color color)
    {
        GameObject panel = new GameObject(
            panelName,
            typeof(RectTransform),
            typeof(Image)
        );

        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.GetComponent<RectTransform>();

        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        panel.GetComponent<Image>().color = color;

        return panel;
    }

    // CREATE UI TEXT

    Text MakeText(
        Transform parent,
        string value,
        Vector2 min,
        Vector2 max,
        int size,
        TextAnchor align,
        FontStyle style)
    {
        GameObject obj = new GameObject(
            "Text",
            typeof(RectTransform),
            typeof(Text)
        );

        obj.transform.SetParent(parent, false);

        Text text = obj.GetComponent<Text>();

        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = value;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = Color.white;
        text.alignment = align;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 14;
        text.resizeTextMaxSize = size;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return text;
    }

    // CREATE BUTTON

    Button MakeButton(
        Transform parent,
        string caption,
        Vector2 min,
        Vector2 max,
        UnityAction action)
    {
        GameObject obj = new GameObject(
            caption,
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        obj.transform.SetParent(parent, false);

        Image image = obj.GetComponent<Image>();
        image.color = new Color(.04f, .23f, .52f, .96f);

        Button button = obj.GetComponent<Button>();

        button.targetGraphic = image;
        button.onClick.AddListener(action);

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = new Vector2(3, 3);
        rect.offsetMax = new Vector2(-3, -3);

        MakeText(obj.transform,
            caption,
            Vector2.zero,
            Vector2.one,
            20,
            TextAnchor.MiddleCenter,
            FontStyle.Bold);

        return button;
    }
}
