using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float moveSpeed = 2f;
    public Vector2 moveInput;
    public Transform groundCheck;
    private int facingDirection;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (!groundCheck)
        {
            GameObject gc = new GameObject("groundCheck");
            gc.transform.SetParent(transform);
            gc.transform.position = new Vector3(-0.1f, -0.89f, 0);
            groundCheck = gc.transform;
        }
    }
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocityY);
    }
    void Update()
    {
        Flip();
    }
    public void Flip()
    {
        if (moveInput.x > 0.1f) facingDirection = 1;
        else if (moveInput.x < -0.1f) facingDirection = -1;
        transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    public void MoveInput(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    public void JumpInput(InputAction.CallbackContext context)
    {
        
    }
    

    
}
