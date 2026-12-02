using UnityEngine;

// Walks back and forth between two world points and faces where it goes.
public class Patrol : MonoBehaviour
{
    public Vector3 pointA;
    public Vector3 pointB;
    public float speed = 2.5f;

    bool toB = true;

    void Update()
    {
        Vector3 target = toB ? pointB : pointA;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir);
        if ((transform.position - target).sqrMagnitude < 0.01f) toB = !toB;
    }
}
