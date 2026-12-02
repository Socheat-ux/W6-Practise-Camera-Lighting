using UnityEngine;

// When the player first enters, opens or closes a list of SlideDoors (e.g. gate slams, boss rises).
public class AreaTrigger : MonoBehaviour
{
    public SlideDoor[] targets;
    public bool setOpen = false;

    bool done;

    void OnTriggerEnter(Collider other)
    {
        if (done || !other.CompareTag("Player")) return;
        done = true;
        foreach (var t in targets)
            if (t != null) t.SetOpen(setOpen);
    }
}
