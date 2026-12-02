using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// HELPER (not attached). Put on an empty object, drag cameras into the list.
// C = cycle cameras. P = toggle Perspective / Orthographic on the active camera.
public class CamSwitch : MonoBehaviour
{
    public Camera[] cams;
    int index;

    void Start()
    {
        for (int i = 0; i < cams.Length; i++) cams[i].enabled = i == 0;
    }

    void Update()
    {
        if (cams == null || cams.Length == 0) return;

        if (Pressed(true))
        {
            cams[index].enabled = false;
            index = (index + 1) % cams.Length;
            cams[index].enabled = true;
        }
        if (Pressed(false))
            cams[index].orthographic = !cams[index].orthographic;
    }

    bool Pressed(bool switchKey)
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if (k == null) return false;
        return switchKey ? k.cKey.wasPressedThisFrame : k.pKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(switchKey ? KeyCode.C : KeyCode.P);
#endif
    }
}
