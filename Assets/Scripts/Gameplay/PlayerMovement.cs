using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Simple tank controls: W/S (or Up/Down) move, A/D (or Left/Right) turn.
// Works with the new Input System and with the old Input Manager.
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float turnSpeed = 120f;
    public float gravity = -20f;

    CharacterController controller;
    float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float move = ReadAxis(true);
        float turn = ReadAxis(false);

        transform.Rotate(0f, turn * turnSpeed * Time.deltaTime, 0f);

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = transform.forward * move * moveSpeed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    float ReadAxis(bool vertical)
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if (k == null) return 0f;
        if (vertical)
            return (k.wKey.isPressed || k.upArrowKey.isPressed ? 1f : 0f)
                 - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1f : 0f);
        return (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f)
             - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f);
#else
        return Input.GetAxisRaw(vertical ? "Vertical" : "Horizontal");
#endif
    }
}
