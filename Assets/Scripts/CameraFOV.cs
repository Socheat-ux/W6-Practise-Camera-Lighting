
using UnityEngine;

public class CameraFOV : MonoBehaviour
{
    private Camera playerCamera;

    void Awake()
    {
        playerCamera = GetComponent<Camera>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            playerCamera.fieldOfView = 60f;
            Debug.Log("Normal FOV: 60");
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            playerCamera.fieldOfView = 75f;
            Debug.Log("Open Field FOV: 75");
        }
    }
}
