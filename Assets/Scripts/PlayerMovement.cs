using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public InputSystem_Actions actions;
    private Animator anim;

    public float speed;
    public float jumpForce;
    public Transform groundCheckTransform;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    bool isGrounded;
    float move;
    SpriteRenderer spriteRenderer;
    Rigidbody2D rb;
    public CoinManager cm;

    private void Awake()
    {
        actions = new InputSystem_Actions();
        anim = GetComponent<Animator>();
    }
    void OnEnable()
    {
        if (actions == null) actions = new InputSystem_Actions();

        actions.Player.Enable();
        actions.Player.Move.performed += Movement;
        actions.Player.Jump.performed += Jumping;

        actions.Player.Move.canceled += Movement;
        actions.Player.Jump.canceled += Jumping;
    }

    void OnDisable()
    {
        if (actions != null)
        {
            actions.Player.Disable();
            actions.Player.Move.performed -= Movement;
            actions.Player.Jump.performed -= Jumping;

            actions.Player.Move.canceled -= Movement;
            actions.Player.Jump.canceled -= Jumping;
        }
    }

    void Movement(InputAction.CallbackContext ctx)
    {
        move = ctx.ReadValue<Vector2>().x;
        anim.SetBool("run", move != 0);
    }

    void Jumping(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (isGrounded)
            {
                rb.linearVelocityY = jumpForce;
                isGrounded = false;
                anim.SetBool("grounded", false);
                anim.SetTrigger("jump");
            }
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        cm = GameObject.Find("GameManager").GetComponent<CoinManager>();
    }

    private void Update()
    {
        bool physicalCheck = Physics2D.OverlapCircle(groundCheckTransform.position, groundCheckRadius, groundLayer);
        if (rb.linearVelocityY <= 0.1f)
        {
            isGrounded = physicalCheck;
        }
        rb.linearVelocityX = move * speed;
        if (move > 0) spriteRenderer.flipX = false;
        else if (move < 0) spriteRenderer.flipX = true;
        anim.SetBool("grounded", isGrounded);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheckTransform.position, groundCheckRadius);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);

            if (cm != null)
            {
                cm.AddCoin(1);
            }
            else
            {
                cm = GameObject.Find("GameManager").GetComponent<CoinManager>();
                cm.AddCoin(1);
            }
        }
    }
}