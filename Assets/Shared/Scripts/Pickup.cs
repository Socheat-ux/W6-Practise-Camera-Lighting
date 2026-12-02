using UnityEngine;

// Collectible or checkpoint. Needs a trigger collider. Counts once, then hides.
public class Pickup : MonoBehaviour
{
    public float spinSpeed = 60f;
    public bool bob = true;
    public float bobHeight = 0.15f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (spinSpeed != 0f) transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        if (bob) transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * 2f) * bobHeight;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (StarterGameManager.Instance != null) StarterGameManager.Instance.Collect();
        gameObject.SetActive(false);
    }
}
