using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isGrounded = false;
    private bool canDoubleJump = false;

    [Header("Jump Settings")]
    public float jumpForce = 10f;
    public float higherJumpMultiplier = 1.5f;

    [Header("Slide Settings")]
    public CapsuleCollider2D normalCollider;
    public CapsuleCollider2D slideCollider;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        normalCollider.enabled = true;
        slideCollider.enabled = false;
    }

    void Update()
    {
        HandleJump();
        HandleSlide();
    }

    void HandleJump()
    {
        // Tap chuột trái hoặc phím Space để nhảy
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                canDoubleJump = true;
            }
            else if (canDoubleJump) // Double Jump
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                canDoubleJump = false;
            }
        }

        // Giữ chuột hoặc Space để nhảy cao hơn
        if ((Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space)) && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity += Vector2.up * higherJumpMultiplier * Time.deltaTime;
        }
    }

    void HandleSlide()
    {
        // Nhấn phím mũi tên xuống để cúi
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            normalCollider.enabled = false;
            slideCollider.enabled = true;
        }
        if (Input.GetKeyUp(KeyCode.DownArrow))
        {
            normalCollider.enabled = true;
            slideCollider.enabled = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}