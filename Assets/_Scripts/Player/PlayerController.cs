
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 25f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float coyoteTime = 0.15f;
    [SerializeField] private float jumpBufferTime = 0.15f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;

    private Rigidbody rb;
    private StarUpgrade starUpgrade;

    private float horizontalInput;
    private float coyoteCounter;
    private float jumpBufferCounter;

    private bool isGrounded;
    private bool jumpHeld;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        starUpgrade = GetComponent<StarUpgrade>();
        Cursor.visible = false;
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpBufferCounter = jumpBufferTime;
            jumpHeld = true;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            jumpHeld = false;

            if (rb.linearVelocity.y > 0f)
            {
                rb.linearVelocity = new Vector3(
                    rb.linearVelocity.x,
                    rb.linearVelocity.y * jumpCutMultiplier,
                    rb.linearVelocity.z
                );
            }
        }

        if (jumpBufferCounter > 0f)
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (isGrounded)
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            starUpgrade.RestoreHealthWithStars();
        }
    }

    void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;

        float targetSpeed = horizontalInput * moveSpeed;

        //Плавное ускорение
        velocity.x = Mathf.MoveTowards(
            velocity.x,
            targetSpeed,
            acceleration * Time.fixedDeltaTime
        );

        velocity.z = 0f;

        rb.linearVelocity = velocity;

        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            Jump();
        }
    }

    void Jump()
    {
        Vector3 velocity = rb.linearVelocity;

        velocity.y = 0f;
        rb.linearVelocity = velocity;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        jumpBufferCounter = 0f;
        coyoteCounter = 0f;
        isGrounded = false;
    }

    void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}
