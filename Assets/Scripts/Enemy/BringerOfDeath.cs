using UnityEngine;

public class BringerOfDeath : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float stopDistance = 2.5f;

    [Header("Combat Settings")]
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float meleeRange = 3f;
    [SerializeField] private float spellRange = 8f;
    [SerializeField] private int meleeDamage = 20;
    [SerializeField] private int spellDamage = 30;

    [Header("Layer Settings")]
    [SerializeField] private LayerMask playerLayer;

    [Header("References")]
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip spellSound;

    private Animator anim;
    private Health playerHealth;
    private float cooldownTimer = Mathf.Infinity;
    private bool damageAppliedThisCycle = false;
    private float initialScaleX;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        initialScaleX = Mathf.Abs(transform.localScale.x);
    }

    private void Update()
    {
        cooldownTimer += Time.deltaTime;

        if (PlayerInSight(detectionRange) && playerHealth != null)
        {
            HandleAutoDamage();

            float distance = Vector2.Distance(transform.position, playerHealth.transform.position);

            if (distance > stopDistance && !IsAttacking())
            {
                MoveTowardsPlayer();
            }
            else
            {
                if (cooldownTimer >= attackCooldown && !IsAttacking())
                {
                    if (distance <= meleeRange)
                        MeleeAttack();
                    else if (distance <= spellRange)
                        SpellAttack();
                }

                if (!IsAttacking())
                {
                    ForceAnimation("Idle");
                    FacePlayer();
                }
            }
        }
        else
        {
            ForceAnimation("Idle");
        }
    }

    private void MoveTowardsPlayer()
    {
        if (playerHealth == null) return;

        FacePlayer();

        float direction = playerHealth.transform.position.x > transform.position.x ? 1 : -1;
        transform.position += new Vector3(direction * speed * Time.deltaTime, 0, 0);

        ForceAnimation("Walk");
    }

    private void MeleeAttack()
    {
        cooldownTimer = 0;
        damageAppliedThisCycle = false;

        ForceAnimation("Attack");

        if (SoundManager.instance != null && attackSound != null)
            SoundManager.instance.PlaySound(attackSound);
    }

    private void SpellAttack()
    {
        cooldownTimer = 0;
        damageAppliedThisCycle = false;

        ForceAnimation("Cast");

        if (SoundManager.instance != null && spellSound != null)
            SoundManager.instance.PlaySound(spellSound);
    }

    private void HandleAutoDamage()
    {
        if (anim == null || playerHealth == null) return;

        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        float progress = stateInfo.normalizedTime % 1f;

        // ✅ MELEE DAMAGE
        if (stateInfo.IsName("Attack") || stateInfo.IsName("Attack-NoEffect"))
        {
            if (progress > 0.45f && progress < 0.6f && !damageAppliedThisCycle)
            {
                if (PlayerInSight(meleeRange * 1.2f) && playerHealth != null)
                    playerHealth.TakeDamage(meleeDamage);

                damageAppliedThisCycle = true;
            }
        }

        // ✅ SPELL DAMAGE
        else if (stateInfo.IsName("Cast") || stateInfo.IsName("Cast-NoEffect") ||
                 stateInfo.IsName("Spell") || stateInfo.IsName("Spell-NoEffect"))
        {
            if (progress > 0.55f && progress < 0.7f && !damageAppliedThisCycle)
            {
                if (PlayerInSight(spellRange) && playerHealth != null)
                    playerHealth.TakeDamage(spellDamage);

                damageAppliedThisCycle = true;
            }
        }
        else
        {
            damageAppliedThisCycle = false;
        }
    }

    private void ForceAnimation(string stateName)
    {
        if (anim == null) return;

        if (HasState(anim, stateName))
            anim.CrossFade(stateName, 0.1f);
        else if (HasState(anim, stateName + "-NoEffect"))
            anim.CrossFade(stateName + "-NoEffect", 0.1f);
    }

    private bool IsAttacking()
    {
        if (anim == null) return false;

        AnimatorStateInfo s = anim.GetCurrentAnimatorStateInfo(0);

        return s.IsName("Attack") || s.IsName("Attack-NoEffect") ||
               s.IsName("Cast") || s.IsName("Cast-NoEffect") ||
               s.IsName("Spell") || s.IsName("Spell-NoEffect");
    }

    private bool PlayerInSight(float range)
    {
        Vector2 center = boxCollider != null ? (Vector2)boxCollider.bounds.center : (Vector2)transform.position;

        Collider2D player = Physics2D.OverlapCircle(center, range, playerLayer);

        if (player != null)
        {
            playerHealth = player.GetComponentInParent<Health>();
            return playerHealth != null; // ✅ ONLY return true if Health component is actually found
        }

        playerHealth = null;
        return false;
    }

    private void FacePlayer()
    {
        if (playerHealth == null) return;

        float direction = playerHealth.transform.position.x > transform.position.x ? 1 : -1;

        transform.localScale = new Vector3(
            initialScaleX * direction,
            transform.localScale.y,
            transform.localScale.z
        );
    }

    private bool HasState(Animator animator, string stateName)
    {
        if (animator == null) return false;
        return animator.HasState(0, Animator.StringToHash(stateName));
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRange);
    }
}