using UnityEngine;

// HELPER (not attached). Put on a Point Light to make it flicker like fire or a broken lamp.
[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    public float minIntensity = 1.4f;
    public float maxIntensity = 2.4f;
    public float speed = 8f;

    Light torchLight;
    float seed;

    void Awake()
    {
        torchLight = GetComponent<Light>();
        seed = Random.value * 100f;
    }

    void Update()
    {
        float n = Mathf.PerlinNoise(seed, Time.time * speed);
        torchLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, n);
    }
}
