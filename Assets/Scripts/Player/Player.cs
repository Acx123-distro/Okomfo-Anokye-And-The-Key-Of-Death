using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 10f;
    private Rigidbody2D body;
    private SpriteRenderer sr;
    private Animator anim;
    private BoxCollider2D boxCollider;
    [SerializeField] private LayerMask groundLayer;

    [Header("Jump SFX")]
    [SerializeField] private AudioClip jumpSound;

    private float horizontalInput;
    private Vector3 lastSafePosition;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Start()
    {
        lastSafePosition = transform.position;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        // Movement
        body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);

        // Flip
        if (horizontalInput > 0.01f) sr.flipX = false;
        else if (horizontalInput < -0.01f) sr.flipX = true;

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
            Jump();

        // Animations
        anim.SetBool("Run", horizontalInput != 0);
        anim.SetBool("grounded", IsGrounded());

        // Save safe position
        if (IsGrounded())
            lastSafePosition = transform.position;
    }

    private void Jump()
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
        anim.SetTrigger("Jump");

        if (SoundManager.instance != null && jumpSound != null)
            SoundManager.instance.PlaySound(jumpSound);
    }

    private bool IsGrounded()
    {
        return Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0f, Vector2.down, 0.1f, groundLayer);
    }

    public bool CanAttack()
    {
        return horizontalInput == 0 && IsGrounded();
    }

    public void ResetToLastSafePosition()
    {
        transform.position = lastSafePosition;
        body.linearVelocity = Vector2.zero;
    }
}