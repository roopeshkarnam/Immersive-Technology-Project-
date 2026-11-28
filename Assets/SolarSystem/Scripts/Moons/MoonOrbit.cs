using UnityEngine;

public class MoonOrbit : MonoBehaviour
{
    public float speed = 15f;
    public SolarSystemManager manager;
    public int planetIndex;

    void Update()
    {
        if (manager == null || manager.IsPaused) return;
        float massEffect = Mathf.Sqrt(manager.GetMassMultiplier(planetIndex));
        transform.Rotate(Vector3.up, speed * massEffect * manager.AnimationSpeed * Time.deltaTime);
    }
}
