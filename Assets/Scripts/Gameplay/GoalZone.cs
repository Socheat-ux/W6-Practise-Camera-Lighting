using UnityEngine;

// Invisible trigger. Wins the level if the goal items are complete.
public class GoalZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && StarterGameManager.Instance != null)
            StarterGameManager.Instance.Win();
    }
}
