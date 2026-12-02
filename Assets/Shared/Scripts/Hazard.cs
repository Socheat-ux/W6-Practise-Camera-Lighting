using UnityEngine;

// Touching this trigger fails the level (lasers, guards).
public class Hazard : MonoBehaviour
{
    public string message = "Caught!";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && StarterGameManager.Instance != null)
            StarterGameManager.Instance.Fail(message);
    }
}
