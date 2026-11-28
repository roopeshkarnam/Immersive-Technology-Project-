using UnityEngine;
using UnityEngine.EventSystems;

public class PlanetSelectionController : MonoBehaviour
{
    Camera arCamera;
    SolarSystemManager manager;

    public void Setup(Camera cameraToUse, SolarSystemManager solarManager)
    {
        arCamera = cameraToUse;
        manager = solarManager;
    }

    public void SelectAt(Vector2 screenPosition)
    {
        if (arCamera == null || manager == null) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        Ray ray = arCamera.ScreenPointToRay(screenPosition);
        RaycastHit hit;
        if (!Physics.Raycast(ray, out hit, 100f)) return;

        CelestialInfo info = hit.collider.GetComponent<CelestialInfo>();
        if (info == null) info = hit.collider.GetComponentInParent<CelestialInfo>();
        if (info != null) manager.SelectCelestial(info);
    }
}
