using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    [Header("Movement Settings :")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpBufferTime = 0.1f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpCooldown = 0.2f;
    private bool isGrounded = false;
    private float jumpBufferCounter = 0f;
    private float coyoteTimer = 0f;
    private float jumpCooldownTimer = 0f;

    [Header("Wall Jump Settings :")]
    [SerializeField] private float wallJumpHorizontalForce = 5f;
    [SerializeField] private float wallJumpControlLockDuration = 0.2f;
    [SerializeField] private float wallSlideSpeed = 2f;
    private float wallJumpDirection;
    private float wallJumpControlLockTimer;
    private bool isTouchingWall = false;

    [SerializeField] private AudioSource jumpSound;

    [SerializeField] private Animator animator;

    [SerializeField] private GameObject jumpFX;
    [SerializeField] private GameObject wallJumpFX;

    [SerializeField] private float wallFXOffset = 0.3f;
    [SerializeField] private float groundFXOffset = 0.3f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private InputSystem_Actions inputActions;
    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private GameObject walkFX;
    [SerializeField] private float walkFXInterval = 0.15f;
    [SerializeField] private float walkFXZ = 0f;
    [SerializeField] private int maxJumps = 2;
    private int jumpsRemaining = 2;
    [SerializeField] private AudioSource walkSound;
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float stepInterval = 0.3f;

    private float stepTimer;

    private float walkFXTimer;

    public bool IsFacingLeft => playerSprite != null && playerSprite.flipX;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputActions = new InputSystem_Actions();
    }

    // Update is called once per frame
    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Update()
    {
        UpdateJumpTimers();
        PlayerInput();
        Jump();
        UpdateJumpAnimation();
        Footsteps();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void PlayerInput()
    {
        movement.x = inputActions.Movement.Move.ReadValue<Vector2>().x;
        movement.y = inputActions.Movement.Move.ReadValue<Vector2>().y;
        if (inputActions.Movement.Jump.triggered)
        {
            jumpBufferCounter = jumpBufferTime;
        }
        if (movement.x > 0f)
        {
            playerSprite.flipX = false;
        }
        else if (movement.x < 0f)
        {
            playerSprite.flipX = true;
        }

        animator.SetBool("isRunning", Mathf.Abs(movement.x) > 0f);
        walkFXTimer -= Time.deltaTime;

        if (isGrounded && Mathf.Abs(movement.x) > 0f
            && Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            if (walkFXTimer <= 0f)
            {
                Vector3 position = transform.position
                    + Vector3.down * groundFXOffset;
                position.z = walkFXZ;

                GameObject effect = Instantiate(
                    walkFX, position, Quaternion.identity);

                effect.GetComponent<SpriteRenderer>().flipX =
                    playerSprite.flipX;

                walkFXTimer = walkFXInterval;
            }
        }
    }

    private void MovePlayer()
    {
        if (wallJumpControlLockTimer > 0f)
        {
            wallJumpControlLockTimer -= Time.fixedDeltaTime;
            return;
        }

        float verticalVelocity = rb.linearVelocity.y;
        if (isTouchingWall && !isGrounded && verticalVelocity < -wallSlideSpeed)
        {
            verticalVelocity = -wallSlideSpeed;
        }

        float horizontalVelocity = movement.x * moveSpeed;
        if (isTouchingWall && movement.x * wallJumpDirection < 0f)
        {
            horizontalVelocity = 0f;
        }

        rb.linearVelocity = new Vector2(horizontalVelocity, verticalVelocity);
    }

    private void Jump()
    {
        if (jumpBufferCounter <= 0f)
        {
            return;
        }

        if (isTouchingWall && !isGrounded)
        {
            rb.linearVelocity = new Vector2(
                wallJumpDirection * wallJumpHorizontalForce,
                jumpForce);

            isTouchingWall = false;
            wallJumpControlLockTimer = wallJumpControlLockDuration;
            jumpBufferCounter = 0f;

            jumpSound.Play();
            SpawnWallJumpFX();
        }
        else if (jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            jumpsRemaining--;
            isGrounded = false;
            jumpBufferCounter = 0f;
            coyoteTimer = 0f;

            jumpSound.Play();
            SpawnJumpFX();
        }
    }

    private void UpdateJumpTimers()
    {
        if (jumpBufferCounter > 0f)
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (coyoteTimer > 0f)
        {
            coyoteTimer -= Time.deltaTime;

            if (coyoteTimer <= 0f && !isGrounded)
            {
                jumpsRemaining = Mathf.Min(jumpsRemaining, maxJumps - 1);
            }
        }
    }

    private void UpdateJumpAnimation()
    {
        float verticalVelocity = rb.linearVelocity.y;
        animator.SetBool("isJumping", verticalVelocity > 0f);
        animator.SetBool("isFalling", !isGrounded && verticalVelocity < 0f);
    }

    private bool IsGrounded()
    {
        return isGrounded;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        UpdateCollisionContacts(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        UpdateCollisionContacts(collision);
    }

    private void UpdateCollisionContacts(Collision2D collision)
    {
        Debug.Log("Collision avec : " + collision.gameObject.name, collision.gameObject);

        bool isGround = collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Wall");

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal;

            if (isGround && normal.y > 0.5f && rb.linearVelocity.y <= 0.01f)
            {
                isGrounded = true;
                jumpsRemaining = maxJumps;
                coyoteTimer = coyoteTime;
            }

            if (Mathf.Abs(normal.x) > 0.5f)
            {
                isTouchingWall = true;
                wallJumpDirection = Mathf.Sign(normal.x);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Wall"))
        {
            isGrounded = false;
         
        }

        isTouchingWall = false;
    }

    private void SpawnJumpFX()
    {
        Vector3 position = transform.position + Vector3.down * groundFXOffset;

        Instantiate(jumpFX, position, Quaternion.identity);
    }

    private void SpawnWallJumpFX()
    {
        Vector3 position = transform.position - Vector3.right * wallJumpDirection * wallFXOffset;

        GameObject effect = Instantiate(wallJumpFX, position, Quaternion.identity);

        SpriteRenderer sprite = effect.GetComponent<SpriteRenderer>();

        sprite.flipX = wallJumpDirection < 0;
    }

    public void ResetJumps()
    {
        jumpsRemaining = maxJumps;
        coyoteTimer = 0f;
        isGrounded = false;
    }

    public void ApplyBumpVelocity(Vector2 velocity, float controlLockDuration)
    {
        rb.linearVelocity = velocity;
        wallJumpControlLockTimer = Mathf.Max(
            wallJumpControlLockTimer,
            controlLockDuration);
    }

    void Footsteps()
    {
        if (isGrounded && Mathf.Abs(rb.linearVelocity.x) > 0.05f)
        {
            if (!walkSound.isPlaying)
            {
                walkSound.PlayOneShot(walkSound.clip);
            }
        }
        else
        {
            walkSound.Stop();
        }
    }
}
