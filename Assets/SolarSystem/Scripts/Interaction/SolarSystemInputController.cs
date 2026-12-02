using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class SolarSystemInputController : MonoBehaviour
{
    private const float MouseDragThreshold = 5f;
    SolarSystemManager manager;
    Vector2 previousPosition;
    Vector2 startPosition;
    bool dragging;
    bool overUI;
    float previousPinch;

    public void Setup(SolarSystemManager solarManager) { manager = solarManager; }

    void Update()
    {
        if (manager == null) return;
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            HandleTouch();
            return;
        }
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
        {
            HandleTouch();
            return;
        }
        HandleMouse();
    }

    void HandleTouch()
    {
        var touches = Touchscreen.current.touches;
        if (touches.Count >= 2 && touches[0].press.isPressed && touches[1].press.isPressed)
        {
            float distance = Vector2.Distance(touches[0].position.ReadValue(), touches[1].position.ReadValue());
            if (previousPinch > 0f) manager.ZoomBy((distance - previousPinch) * .005f);
            previousPinch = distance;
            dragging = false;
            return;
        }

        previousPinch = 0f;
        var touch = Touchscreen.current.primaryTouch;
        Vector2 position = touch.position.ReadValue();
        if (touch.press.wasPressedThisFrame)
        {
            startPosition = previousPosition = position;
            dragging = false;
            overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.touchId.ReadValue());
        }
        if (touch.press.isPressed && !overUI)
        {
            Vector2 delta = position - previousPosition;
            if (Vector2.Distance(position, startPosition) > 12f) dragging = true;
            if (dragging) manager.RotateSystem(delta);
            previousPosition = position;
        }
        if (touch.press.wasReleasedThisFrame)
        {
            if (!dragging && !overUI) manager.SelectAt(position);
            dragging = false;
            overUI = false;
        }
    }

    void HandleMouse()
    {
        if (Mouse.current == null) return;
        Vector2 position = Mouse.current.position.ReadValue();
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            startPosition = previousPosition = position;
            dragging = false;
            overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
        if (Mouse.current.leftButton.isPressed && !overUI)
        {
            Vector2 delta = position - previousPosition;
            if (Vector2.Distance(position, startPosition) > MouseDragThreshold) dragging = true;
            if (dragging) manager.RotateSystem(delta);
            previousPosition = position;
        }
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (!dragging && !overUI) manager.SelectAt(position);
            dragging = false;
            overUI = false;
        }
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > .01f) manager.ZoomBy(scroll * .002f);
    }
}
