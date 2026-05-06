using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 2f;

    [Header("Patrulla")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Header("Detección")]
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 4f;
    [SerializeField] private float attackRange = 1f;

    [Header("Ataque")]
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private float attack2Chance = 0.3f;

    [Header("Vida")]
    [SerializeField] private int maxHealth = 3;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Transform currentPoint;

    private int currentHealth;

    private bool isDead = false;
    private bool canAttack = true;
    private bool isFacingRight = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;

        currentPoint = pointB;
    }

    private void Update()
    {
        if (isDead) return;

        HandleBehaviour();
        UpdateAnimator();
    }

    // =========================================================
    // COMPORTAMIENTO GENERAL
    // =========================================================

    private void HandleBehaviour()
    {
        if (player == null)
        {
            Patrol();
            return;
        }

        PlayerController playerController = player.GetComponent<PlayerController>();

        if (playerController != null && playerController.IsDead())
        {
            Patrol();
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        // atacar
        if (distance <= attackRange)
        {
            StopMovement();
            TryAttack();
            return;
        }

        // perseguir
        if (distance <= detectionRange)
        {
            ChasePlayer();
            return;
        }

        // patrullar
        Patrol();
    }

    // =========================================================
    // PATRULLA
    // =========================================================

    private void Patrol()
    {
        if (pointA == null || pointB == null)
        {
            StopMovement();
            return;
        }

        float distanceToPoint = Vector2.Distance(
            transform.position,
            currentPoint.position
        );

        if (distanceToPoint < 0.2f)
        {
            currentPoint =
                currentPoint == pointA
                ? pointB
                : pointA;
        }

        MoveTowards(currentPoint.position);
    }

    // =========================================================
    // PERSECUCIÓN
    // =========================================================

    private void ChasePlayer()
    {
        MoveTowards(player.position);
    }

    // =========================================================
    // MOVIMIENTO
    // =========================================================

    private void MoveTowards(Vector3 targetPosition)
    {
        float directionX =
            Mathf.Sign(targetPosition.x - transform.position.x);

        rb.velocity = new Vector2(
            directionX * moveSpeed,
            rb.velocity.y
        );

        HandleFlip(directionX);
    }

    private void StopMovement()
    {
        rb.velocity = new Vector2(
            0f,
            rb.velocity.y
        );
    }

    // =========================================================
    // ATAQUE
    // =========================================================

    private void TryAttack()
    {
        if (!canAttack) return;

        canAttack = false;

        float randomValue = Random.value;

        if (randomValue <= attack2Chance)
        {
            animator.SetTrigger("Attack2");
        }
        else
        {
            animator.SetTrigger("Attack");
        }

        Invoke(nameof(ResetAttack), attackCooldown);
    }

    private void ResetAttack()
    {
        canAttack = true;
    }

    // =========================================================
    // VIDA
    // =========================================================

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        Debug.Log("Vida enemigo: " + currentHealth);

        animator.SetTrigger("Hit");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        animator.SetBool("IsDead", true);

        rb.velocity = Vector2.zero;

        rb.simulated = false;

        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
        {
            col.enabled = false;
        }

        Destroy(gameObject, 1.5f);
    }

    // =========================================================
    // FLIP
    // =========================================================

    private void HandleFlip(float directionX)
    {
        if (directionX > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (directionX < 0 && isFacingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;

        spriteRenderer.flipX = !spriteRenderer.flipX;
    }

    // =========================================================
    // ANIMATOR
    // =========================================================

    private void UpdateAnimator()
    {
        animator.SetFloat(
            "Speed",
            Mathf.Abs(rb.velocity.x)
        );
    }

    // =========================================================
    // DEBUG
    // =========================================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );
    }
}