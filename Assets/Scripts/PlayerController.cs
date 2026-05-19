using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Controls { mobile, pc }

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float doubleJumpForce = 8f;

    public LayerMask groundLayer;
    public Transform groundCheck;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private bool isGroundedBool = false;
    private bool canDoubleJump = false;

    public Animator playeranim;
    public Controls controlmode;

    private float moveX;
    public bool isPaused = false;

    private bool wasOnGround;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (controlmode == Controls.mobile)
        {
            UIManager.instance.EnableMobileControls();
        }
    }

    void Update()
    {
        isGroundedBool = IsGrounded();

        // ===== MOVEMENT INPUT =====
        if (controlmode == Controls.pc)
        {
            moveX = Input.GetAxis("Horizontal");
        }

        // ===== JUMP =====
        if (isGroundedBool)
        {
            canDoubleJump = true;

            if (Input.GetButtonDown("Jump"))
            {
                Jump(jumpForce);
            }
        }
        else
        {
            if (canDoubleJump && Input.GetButtonDown("Jump"))
            {
                Jump(doubleJumpForce);
                canDoubleJump = false;
            }
        }

        // ===== FLIP =====
        if (moveX > 0)
            sr.flipX = false;
        else if (moveX < 0)
            sr.flipX = true;

        // ===== ANIMATION =====
        SetAnimations();

        wasOnGround = isGroundedBool;
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(moveX * moveSpeed, rb.velocity.y);
    }

    void Jump(float force)
    {
        rb.velocity = new Vector2(rb.velocity.x, 0);
        rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);

        if (playeranim != null)
        {
            playeranim.SetTrigger("jump");
        }
    }

    void SetAnimations()
    {
        if (playeranim == null) return;

        playeranim.SetBool("run", moveX != 0 && isGroundedBool);
        playeranim.SetBool("isGrounded", isGroundedBool);
    }

    bool IsGrounded()
    {
        if (groundCheck == null) return false;

        float rayLength = 0.3f;
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, rayLength, groundLayer);
        return hit.collider != null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("killzone"))
        {
            GameManager.instance.Death();
        }
    }

    // ===== MOBILE =====
    public void MobileMove(float value)
    {
        moveX = value;
    }

    public void MobileJump()
    {
        if (isGroundedBool)
        {
            Jump(jumpForce);
        }
        else if (canDoubleJump)
        {
            Jump(doubleJumpForce);
            canDoubleJump = false;
        }
    }
}