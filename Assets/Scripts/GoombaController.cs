using System.Collections;
using UnityEngine;

public class GoombaController : MonoBehaviour
{
    public float patrolSpeed = 2f;
    public float chaseSpeed = 3f;
    public float chaseDistance = 4f;
    public float stompOffset = 0.2f;
    public float fallSideForce = 2f;
    public float fallDownForce = -6f;

    public Transform leftPoint;
    public Transform rightPoint;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;
    private Collider2D bodyCol;

    private Transform player;
    private PlayerMovement playerMovement;

    private int direction = 1;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        bodyCol = GetComponent<Collider2D>();

        GameObject mario = GameObject.FindGameObjectWithTag("Player");
        if (mario != null)
        {
            player = mario.transform;
            playerMovement = mario.GetComponent<PlayerMovement>();
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;

        float moveDir = direction;
        float currentSpeed = patrolSpeed;

        if (player != null)
        {
            float distanceToPlayer = Mathf.Abs(player.position.x - transform.position.x);

            if (distanceToPlayer <= chaseDistance)
            {
                moveDir = player.position.x < transform.position.x ? -1f : 1f;
                currentSpeed = chaseSpeed;
            }
            else
            {
                if (leftPoint != null && transform.position.x <= leftPoint.position.x)
                    direction = 1;

                if (rightPoint != null && transform.position.x >= rightPoint.position.x)
                    direction = -1;

                moveDir = direction;
            }
        }

        rb.linearVelocity = new Vector2(moveDir * currentSpeed, rb.linearVelocity.y);

        if (sr != null)
            sr.flipX = moveDir < 0f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D marioRb = collision.gameObject.GetComponent<Rigidbody2D>();

            bool stomp =
                collision.transform.position.y > transform.position.y + stompOffset &&
                marioRb != null &&
                marioRb.linearVelocity.y < 0f;

            if (stomp)
            {
                if (playerMovement != null)
                    playerMovement.Bounce();

                StartCoroutine(DieRoutine());
            }
            else
            {
                if (playerMovement != null)
                    playerMovement.TakeDamage(transform.position);
            }
        }
    }

    IEnumerator DieRoutine()
    {
        isDead = true;

        rb.linearVelocity = Vector2.zero;

        if (animator != null)
            animator.SetTrigger("Squash");

        yield return new WaitForSeconds(0.25f);

        if (bodyCol != null)
            bodyCol.enabled = false;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 3f;

        float side = sr != null && sr.flipX ? -fallSideForce : fallSideForce;
        rb.linearVelocity = new Vector2(side, fallDownForce);

        Destroy(gameObject, 1.5f);
    }
}