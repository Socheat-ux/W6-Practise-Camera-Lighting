using UnityEngine;

// Turns renderer + collider on and off in a loop (blinking lasers).
public class Blinker : MonoBehaviour
{
    public float onTime = 2f;
    public float offTime = 1.5f;
    public float offset = 0f;

    Renderer rend;
    Collider col;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        col = GetComponent<Collider>();
    }

    void Update()
    {
        float t = Mathf.Repeat(Time.time + offset, onTime + offTime);
        bool on = t < onTime;
        if (rend != null) rend.enabled = on;
        if (col != null) col.enabled = on;
    }
}
