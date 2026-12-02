using UnityEngine;

// HELPER (not attached). Put on the Directional Light to rotate the sun or moon.
public class DayNight : MonoBehaviour
{
    public float degreesPerSecond = 10f;

    void Update()
    {
        transform.Rotate(Vector3.right, degreesPerSecond * Time.deltaTime);
    }
}
