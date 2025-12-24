using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;

    [Header("Jump")]
    public float jumpForce = 7f;
    public float gravity = -30f;
    public float earlyFallMultiplier = 2.5f;
    public float coyoteTime = 0.15f;

    [Header("Rotation")]
    public float mouseSensitivity = 200f;

    private CharacterController controller;
    private Vector3 velocity;

    private float lastGroundedTime;
    private bool jumpConsumed;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleRotation();
        HandleMovement();
        HandleGroundTracking();
        HandleJump();
        ApplyGravity();
    }

    void HandleRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);
    }

    void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        Vector3 move = transform.right * h + transform.forward * v;

        controller.Move(move * speed * Time.deltaTime);
    }

    void HandleGroundTracking()
    {
        if (controller.isGrounded)
        {
            lastGroundedTime = Time.time;
            jumpConsumed = false;

            if (velocity.y < 0)
                velocity.y = -5f; // hard ground snap
        }
    }

    void HandleJump()
    {
        bool canJump =
            !jumpConsumed &&
            (Time.time - lastGroundedTime) <= coyoteTime;

        if (Input.GetButtonDown("Jump") && canJump)
        {
            velocity.y = jumpForce;
            jumpConsumed = true;
        }
    }

    void ApplyGravity()
    {
        // Apply stronger gravity immediately after jump
        if (velocity.y > 0)
            velocity.y += gravity * earlyFallMultiplier * Time.deltaTime;
        else
            velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}
