using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 10f;

    [Header("Gravity")]
    public float normalGravity = -20f;
    public float fastFallGravity = -35f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 2f;
    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation = 0f;
    private float groundedTimer;
    public float coyoteTime = 0.15f;
    [Header("Camera Pitch Clamp")]
    public float minPitch = -10f;
    public float maxPitch = 20f;
    private Animator animator;



    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();


        // Lock and hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // If camera not assigned, try to find it
        if (cameraTransform == null)
        {
            cameraTransform = GetComponentInChildren<Camera>().transform;
        }
    }

    void Update()
    {
        HandleMouseLook();
        HandleMovement();
        HandleJump();
        ApplyGravity();
        UpdateAnimator();


        // Move the character
        controller.Move(velocity * Time.deltaTime);

        // Allow cursor unlock with Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * 100f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * 100f * Time.deltaTime;

        // Rotate player (yaw)
        transform.Rotate(Vector3.up * mouseX);

        // Rotate camera (pitch)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }


    void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Calculate movement direction relative to player rotation
        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        // Apply horizontal movement
        velocity.x = move.x * moveSpeed;
        velocity.z = move.z * moveSpeed;
    }

    void HandleJump()
    {
        if (controller.isGrounded)
        {
            groundedTimer = coyoteTime;
            if (velocity.y < 0)
                velocity.y = -5f;
        }
        else
        {
            groundedTimer -= Time.deltaTime;
        }

        if (Input.GetButtonDown("Jump") && groundedTimer > 0f)
        {
            velocity.y = jumpForce;
            groundedTimer = 0f;
        }
    }

    void ApplyGravity()
    {
        if (velocity.y > 0)
            velocity.y += normalGravity * 1.5f * Time.deltaTime;
        else
            velocity.y += fastFallGravity * Time.deltaTime;
    }
    void UpdateAnimator()
    {
        Vector3 horizontalVel = new Vector3(velocity.x, 0, velocity.z);
        float speedPercent = horizontalVel.magnitude / moveSpeed;

        animator.SetFloat("Speed", speedPercent);
        animator.SetFloat("VerticalVelocity", velocity.y);
        animator.SetBool("IsGrounded", controller.isGrounded);
    }


}