using UnityEngine;

// Flat World Puzzle: bridge pieces drift apart in Perspective view
// and snap into one straight path when the Main Camera is Orthographic.
public class ViewBridge : MonoBehaviour
{
    public Transform[] pieces;
    public Vector3[] scatterOffsets;
    public float speed = 6f;

    Vector3[] aligned;

    void Start()
    {
        aligned = new Vector3[pieces.Length];
        for (int i = 0; i < pieces.Length; i++)
        {
            aligned[i] = pieces[i].position;
            pieces[i].position = aligned[i] + Offset(i);
        }
    }

    void Update()
    {
        Camera cam = Camera.main;
        bool flat = cam != null && cam.orthographic;
        for (int i = 0; i < pieces.Length; i++)
        {
            Vector3 target = flat ? aligned[i] : aligned[i] + Offset(i);
            pieces[i].position = Vector3.MoveTowards(pieces[i].position, target, speed * Time.deltaTime);
        }
    }

    Vector3 Offset(int i)
    {
        return scatterOffsets != null && i < scatterOffsets.Length ? scatterOffsets[i] : Vector3.zero;
    }
}
