using UnityEngine;

public class PlanetSpin : MonoBehaviour
{
    public float speed = 18f;
    public SolarSystemManager manager;

    void Update()
    {
        if (manager == null || manager.IsPaused) return;
        transform.Rotate(Vector3.up, speed * manager.AnimationSpeed * Time.deltaTime);
    }
}
