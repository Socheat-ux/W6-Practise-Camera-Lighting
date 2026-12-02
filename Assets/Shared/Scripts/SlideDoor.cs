using System.Collections;
using UnityEngine;

// Moves an object down (open) or back up (closed). The editor position is the CLOSED position.
// startOpen = begins lowered (used for a gate that slams shut, or a boss that rises).
public class SlideDoor : MonoBehaviour
{
    public float travel = 4.2f;
    public float moveTime = 1.5f;
    public bool startOpen = false;

    Vector3 closedPos;
    bool isOpen;
    Coroutine moving;

    void Awake()
    {
        closedPos = transform.position;
        isOpen = startOpen;
        if (isOpen) transform.position = closedPos + Vector3.down * travel;
    }

    public void SetOpen(bool open)
    {
        if (open == isOpen) return;
        isOpen = open;
        if (moving != null) StopCoroutine(moving);
        moving = StartCoroutine(Move(open ? closedPos + Vector3.down * travel : closedPos));
    }

    IEnumerator Move(Vector3 to)
    {
        Vector3 from = transform.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / moveTime;
            transform.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
    }
}
