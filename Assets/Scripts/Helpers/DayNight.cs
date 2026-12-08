using UnityEngine;

// HELPER (not attached). Put on the Directional Light to rotate the sun or moon.
public class DayNight : MonoBehaviour
{
    public float degreesPerSecond = 10f;

    [Header("Color Shift")]
    public Color dayColor = Color.white;
    public Color sunsetColor = new Color(1f, 0.5f, 0.2f);
    public Color nightColor = new Color(0.1f, 0.1f, 0.3f);

    private Light sun;

    void Start()
    {
        sun = GetComponent<Light>();
    }

    void Update()
    {
        // Rotate the sun
        transform.Rotate(Vector3.right, degreesPerSecond * Time.deltaTime);

        // Calculate color transition
        float cycle = Mathf.PingPong(Time.time / 20f, 1f);

        if (cycle < 0.5f)
        {
            sun.color = Color.Lerp(
                dayColor,
                sunsetColor,
                cycle * 2f
            );
        }
        else
        {
            sun.color = Color.Lerp(
                sunsetColor,
                nightColor,
                (cycle - 0.5f) * 2f
            );
        }
    }

}
