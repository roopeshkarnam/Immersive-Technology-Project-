using UnityEngine;

public class PlanetOrbit : MonoBehaviour
{
    public float speed = 10f;
    public SolarSystemManager manager;

    void Update()
    {
        if (manager == null || manager.IsPaused) return;
        transform.Rotate(Vector3.up, speed * manager.AnimationSpeed * Time.deltaTime);
    }
}
