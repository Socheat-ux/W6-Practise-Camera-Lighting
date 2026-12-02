using UnityEngine;

// Collectible or checkpoint. Counts once, then hides.
// Adds an extra "reach" trigger at runtime so items on pedestals or plinths
// can be collected just by walking up to them.
public class Pickup : MonoBehaviour
{
    public float spinSpeed = 60f;
    public bool bob = true;
    public float bobHeight = 0.15f;
    [Tooltip("How close (in metres) the player must get to collect this.")]
    public float reachRadius = 1.5f;

    Vector3 startPos;

    void Awake()
    {
        var reach = gameObject.AddComponent<SphereCollider>();
        reach.isTrigger = true;
        Vector3 s = transform.lossyScale;
        float maxScale = Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z), 0.0001f);
        reach.radius = reachRadius / maxScale;
    }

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
