using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private AudioClip flamesound;

    [Header("References")]
    [SerializeField] private Transform attackPoint;

    private Animator anim;
    private SpriteRenderer sr;
    private BoxCollider2D bodyCollider;
    private Player player;
    private float cooldownTimer;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
        bodyCollider = GetComponent<BoxCollider2D>();
        player = GetComponent<Player>();

        if (attackPoint == null)
        {
            GameObject point = new GameObject("AttackPoint");
            point.transform.SetParent(transform);
            point.transform.localPosition = new Vector3(1f, 0, 0);
            attackPoint = point.transform;
        }
    }

    private void Update()
    {
        cooldownTimer += Time.deltaTime;

        if (Input.GetMouseButtonDown(0) && cooldownTimer >= attackCooldown && player.CanAttack())
        {
            cooldownTimer = 0f;
            Attack();
        }
    }

    private void Attack()
    {
        if (SoundManager.instance != null && flamesound != null)
            SoundManager.instance.PlaySound(flamesound);

        if (anim != null)
            anim.SetTrigger("attack");

        float direction = (sr != null && sr.flipX) ? -1f : 1f;

        // 🔥 FIX: flip attack point correctly
        attackPoint.localPosition = new Vector3(direction * Mathf.Abs(attackPoint.localPosition.x), attackPoint.localPosition.y, 0);

        float boxHeight = bodyCollider != null ? Mathf.Max(bodyCollider.bounds.size.y, 5f) : 5f;

        Vector2 boxCenter = new Vector2(
            transform.position.x + direction * attackRange * 0.5f,
            bodyCollider.bounds.center.y
        );

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            boxCenter,
            new Vector2(attackRange, boxHeight),
            0f,
            enemyLayer
        );

        foreach (Collider2D hit in hits)
        {
            Health enemyHealth = hit.GetComponentInParent<Health>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(damage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        var spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        float direction = (spriteRenderer != null && spriteRenderer.flipX) ? -1f : 1f;

        var col = GetComponent<BoxCollider2D>();
        float h = col != null ? Mathf.Max(col.bounds.size.y, 3f) : 3f;

        Vector3 center = new Vector3(
            transform.position.x + direction * attackRange * 0.5f,
            transform.position.y,
            0f
        );

        Gizmos.DrawWireCube(center, new Vector3(attackRange, h, 0.1f));
    }
}