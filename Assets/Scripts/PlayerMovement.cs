using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 5f;
    public float jumpForce = 10f;
    public float stompBounceForce = 9f;

    [Header("Vida")]
    public int maxHealth = 3;
    public float invulnerabilityTime = 1.2f;
    public float knockbackForceX = 4f;
    public float knockbackForceY = 5f;

    private int currentHealth;
    private bool isInvulnerable = false;
    private bool isGrounded = false;
    private bool isDead = false;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;
    }

    void Update()
    {
        if (isDead) return;

        float move = 0f;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            move = -1f;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            move = 1f;

        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (animator != null)
            animator.SetFloat("speed", Mathf.Abs(move));

        if (sr != null)
        {
            if (move > 0)
                sr.flipX = false;
            else if (move < 0)
                sr.flipX = true;
        }
    }

    public void Bounce()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompBounceForce);
    }

    public void TakeDamage(Vector2 enemyPosition)
    {
        if (isInvulnerable || isDead) return;

        currentHealth--;

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        float knockbackDirection = transform.position.x < enemyPosition.x ? -1f : 1f;
        rb.linearVelocity = new Vector2(knockbackDirection * knockbackForceX, knockbackForceY);

        StartCoroutine(InvulnerabilityCoroutine());
    }

    IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;

        float elapsed = 0f;

        while (elapsed < invulnerabilityTime)
        {
            if (sr != null)
                sr.enabled = !sr.enabled;

            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        if (sr != null)
            sr.enabled = true;

        isInvulnerable = false;
    }

    public void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;

        if (sr != null)
            sr.enabled = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }
}