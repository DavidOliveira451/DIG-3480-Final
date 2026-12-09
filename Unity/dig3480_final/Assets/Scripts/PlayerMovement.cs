
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;

    void Update()
    {
        Movement();
    }

    void Movement()
    {
        float speedX = 0f;
        float speedY = 0f;

        // Horizontal Movement
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = 1f;
        }

        // Vertical Movement
        if (Keyboard.current.wKey.isPressed)
        {
            speedY = 1f;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -1f;
        }

        Vector2 movement = new Vector2(speedX, speedY).normalized;
        rb.linearVelocity = movement * moveSpeed;
    }
}
