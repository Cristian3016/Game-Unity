using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMove : MonoBehaviour
{
    public float runSpeed = 1.5f;
    public float jumpSpeed = 3f;

    public bool betterJump = false;
    public float fallMultiplier = 0.5f;
    public float lowJumpMultiplier = 1f;

    public SpriteRenderer spriteRenderer;
    public Animator animator;

    private Rigidbody2D rb2D;
    private float horizontalInput;
    private bool jumpRequested;
    private bool jumpHeld;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        horizontalInput = 0f;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            horizontalInput = 1f;
        }
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            horizontalInput = -1f;
        }

        if (Time.timeScale == 0f)
        {
            jumpRequested = false;
            jumpHeld = false;
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }

        jumpHeld = Input.GetKey(KeyCode.Space);
    }

    private void FixedUpdate()
    {
        bool isGrounded = CheckGround.isGrounded;

        rb2D.linearVelocity = new Vector2(
            horizontalInput * runSpeed,
            rb2D.linearVelocity.y
        );

        if (horizontalInput != 0f)
        {
            spriteRenderer.flipX = horizontalInput < 0f;
        }

        if (jumpRequested && isGrounded)
        {
            rb2D.linearVelocity = new Vector2(
                rb2D.linearVelocity.x,
                jumpSpeed
            );

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayJump();
            }

            isGrounded = false;
        }

        jumpRequested = false;

        if (betterJump)
        {
            if (rb2D.linearVelocity.y < 0f)
            {
                rb2D.linearVelocity += Vector2.up
                    * Physics2D.gravity.y
                    * fallMultiplier
                    * Time.fixedDeltaTime;
            }
            else if (rb2D.linearVelocity.y > 0f && !jumpHeld)
            {
                rb2D.linearVelocity += Vector2.up
                    * Physics2D.gravity.y
                    * lowJumpMultiplier
                    * Time.fixedDeltaTime;
            }
        }

        animator.SetBool("Run", isGrounded && horizontalInput != 0f);
        animator.SetBool("Jump", !isGrounded);
    }
}