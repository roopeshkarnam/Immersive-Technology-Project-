using UnityEngine;

public class SolarSystemZoomController : MonoBehaviour
{
private const float FocusZoomLevel = 2.2f;

    Transform root;
    Transform followTarget;
    float normalDistance;
    float modelScale;
    float zoom = 1f;
    float minZoom = .45f;
    float maxZoom = 5f;

    public void Setup(Transform solarRoot, float distance, float scale)
    {
        root = solarRoot;
        normalDistance = distance;
        modelScale = scale;
    }

    void LateUpdate()
    {
        KeepTargetCentered();
    }

    void KeepTargetCentered()
    {
        if (root == null || followTarget == null) return;
        Vector3 localTarget = root.InverseTransformPoint(followTarget.position);
        Vector3 offset = root.localRotation * Vector3.Scale(root.localScale, localTarget);
        root.localPosition = new Vector3(0, 0, normalDistance) - offset;
    }

    public void ChangeZoom(float amount)
    {
        SetZoom(zoom + amount);
    }

    public void SetZoom(float value)
    {
        if (root == null) return;
        zoom = Mathf.Clamp(value, minZoom, maxZoom);
        root.localScale = Vector3.one * modelScale * zoom;
    }

    public void Focus(Transform target)
    {
        if (root == null || target == null) return;
        followTarget = target;
        SetZoom(FocusZoomLevel);
        KeepTargetCentered();
    }

    public void ResetView()
    {
        if (root == null) return;
        followTarget = null;
        zoom = 1f;
        root.localScale = Vector3.one * modelScale;
        root.localPosition = new Vector3(0, 0, normalDistance);
        root.localRotation = Quaternion.identity;
    }
}
