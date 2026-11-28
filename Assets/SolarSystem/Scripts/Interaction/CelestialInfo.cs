using UnityEngine;

public class CelestialInfo : MonoBehaviour
{
    public string displayName;
    [TextArea(2, 6)] public string description;
    public int planetIndex = -1;
    public bool isPlanet;
}
