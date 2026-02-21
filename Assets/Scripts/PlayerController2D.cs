using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 11f;

    private Rigidbody2D body;
    private float moveInput;
    private bool jumpQueued;
    private bool grounded;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        moveInput = GetMoveInput();

        if ((Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) && grounded)
        {
            jumpQueued = true;
        }
    }

    private void FixedUpdate()
    {
        body.linearVelocity = new Vector2(moveInput * moveSpeed, body.linearVelocity.y);

        if (jumpQueued)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            grounded = false;
            jumpQueued = false;
        }
    }

    private static float GetMoveInput()
    {
        if (Keyboard.current == null)
        {
            return 0f;
        }

        float input = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            input -= 1f;
        }
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            input += 1f;
        }

        return Mathf.Clamp(input, -1f, 1f);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                grounded = true;
                return;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        grounded = false;
    }
}
