using UnityEngine;

public class MeleeEnemy : MonoBehaviour
{
    [Header("Attack Parameters")]
    [SerializeField] private float attackCooldown;
    [SerializeField] private float range;
    [SerializeField] private int damage;

    [Header("Collider Parameters")]
    [SerializeField] private float colliderDistance;
    [SerializeField] private BoxCollider2D boxCollider;

    [Header("Player Layer")]
    [SerializeField] private LayerMask playerLayer;
    private float cooldownTimer = Mathf.Infinity;

    [Header("Attack Sound")]
    [SerializeField] private AudioClip attacksound;

    // References
    private Animator anim;
    private Health playerHealth;
    private EnemyPatrol enemyPatrol;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponentInParent<EnemyPatrol>();
    }

    private void Update()
    {
        cooldownTimer += Time.deltaTime;

        bool playerDetected = PlayerInSight();

        // Control patrol movement
        if (enemyPatrol != null)
            enemyPatrol.SetCanMove(!playerDetected);

        // Attack if player detected
        if (playerDetected && cooldownTimer >= attackCooldown)
        {
            cooldownTimer = 0;

            if (anim != null)
                anim.SetTrigger("MeleeAttack");
        }
    }

    private bool PlayerInSight()
    {
        if (boxCollider == null) return false;

        Vector2 direction = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
        Vector2 boxSize = new Vector2(range, boxCollider.bounds.size.y);

        RaycastHit2D hit = Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxSize,
            0,
            direction,
            colliderDistance,
            playerLayer
        );

        if (hit.collider != null)
            playerHealth = hit.transform.GetComponent<Health>();

        // Debug visuals
        Debug.DrawRay(boxCollider.bounds.center, direction * colliderDistance, Color.red);
        Debug.DrawLine(
            boxCollider.bounds.center - (Vector3)boxSize / 2,
            boxCollider.bounds.center + (Vector3)boxSize / 2,
            Color.green
        );

        return hit.collider != null;
    }

    // Called by animation event
    private void DamagePlayer()
    {
        if (playerHealth != null && PlayerInSight())
            playerHealth.TakeDamage(damage);
    }

    private void PlayAttackSound()
    {
           // ✅ FIX: Play sound at attack moment (NOT in PlayerInSight)
            if (SoundManager.instance != null && attacksound != null)
                SoundManager.instance.PlaySound(attacksound);
    }
}