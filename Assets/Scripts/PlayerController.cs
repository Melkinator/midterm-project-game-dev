
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 7f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.5f;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 1.1f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Ice Sliding")]
    [SerializeField] private float iceAcceleration = 1.6f;
    [SerializeField] private float iceCoastDrag = 0.42f;
    [SerializeField] private float iceMaxSpeedMultiplier = 1.35f;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    private static readonly int SpeedParameter = Animator.StringToHash("Speed");
    private static readonly int GroundedParameter = Animator.StringToHash("Grounded");
    private static readonly int JumpParameter = Animator.StringToHash("Jump");

    private Rigidbody rb;
    private Animator animator;

    private Vector2 moveInput;
    private bool isGrounded;
    private bool isOnIce;
    private bool isDashing;

    private float nextDashTime;
    private float knockbackEndTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        Debug.Log("[PlayerController] ready.");
    }

    void Update()
    {
        // Read player input
        moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        CheckGround();

        HandleJump();
        HandleDashInput();
        HandleRotation();
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        if (!isDashing && Time.time >= knockbackEndTime)
        {
            HandleMovement();
        }
    }

    public void ApplyKnockback(Vector3 velocity, float duration = 0.35f)
    {
        knockbackEndTime = Time.time + duration;
        if (rb != null)
        {
            rb.linearVelocity = velocity;
        }
    }

    private Vector3 GetCameraDirection()
    {
        // Get camera forward and right directions
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        // Ignore vertical camera angle
        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        // Calculate movement relative to camera
        return (forward * moveInput.y + right * moveInput.x).normalized;
    }

    private void HandleMovement()
    {
        Vector3 movement = GetCameraDirection();

        if (isOnIce)
        {
            Vector3 currentHoriz = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            Vector3 targetHoriz = movement * (moveSpeed * iceMaxSpeedMultiplier);
            float blendRate = movement.sqrMagnitude > 0.01f ? iceAcceleration : iceCoastDrag;
            Vector3 nextHoriz = Vector3.Lerp(currentHoriz, targetHoriz, blendRate * Time.fixedDeltaTime);

            rb.linearVelocity = new Vector3(
                nextHoriz.x,
                rb.linearVelocity.y,
                nextHoriz.z
            );
            return;
        }

        rb.linearVelocity = new Vector3(
            movement.x * moveSpeed,
            rb.linearVelocity.y,
            movement.z * moveSpeed
        );
    }

    private void HandleRotation()
    {
        if (isDashing) return;

        Vector3 movement = GetCameraDirection();

        if (movement.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    private void CheckGround()
    {
        if (Physics.Raycast(
            transform.position,
            Vector3.down,
            out RaycastHit hit,
            groundCheckDistance,
            groundLayer))
        {
            isGrounded = true;
            PhysicsMaterial mat = hit.collider.sharedMaterial;
            isOnIce = mat != null && mat.dynamicFriction < 0.1f;
        }
        else
        {
            isGrounded = false;
            isOnIce = false;
        }
    }

    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded && !isDashing)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                0f,
                rb.linearVelocity.z
            );

            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.Impulse
            );

            if (animator != null)
            {
                animator.SetTrigger(JumpParameter);
            }
        }
    }

    private void UpdateAnimation()
    {
        if (animator == null)
        {
            return;
        }

        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;
        float speed = moveSpeed > 0f ? horizontalVelocity.magnitude / moveSpeed : 0f;

        animator.SetFloat(SpeedParameter, speed);
        animator.SetBool(GroundedParameter, isGrounded);
    }

    private void HandleDashInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) &&
            Time.time >= nextDashTime &&
            !isDashing)
        {
            Vector3 direction = GetCameraDirection();

            if (direction == Vector3.zero)
            {
                direction = transform.forward;
            }

            StartCoroutine(Dash(direction));

            nextDashTime = Time.time + dashCooldown;
        }
    }

    private IEnumerator Dash(Vector3 direction)
    {
        isDashing = true;

        float dashEndTime = Time.time + dashDuration;

        while (Time.time < dashEndTime)
        {
            rb.linearVelocity = new Vector3(
                direction.x * dashSpeed,
                rb.linearVelocity.y,
                direction.z * dashSpeed
            );

            yield return new WaitForFixedUpdate();
        }

        isDashing = false;
    }
}
