using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Points")]
    [SerializeField] private Transform leftEdge;
    [SerializeField] private Transform rightEdge;

    [Header("Enemy")]
    [SerializeField] private Transform enemy;

    [Header("Movement parameters")]
    [SerializeField] private float speed = 2f;
    private Vector3 initScale;
    private bool movingLeft = true;

    [Header("Idle Behaviour")]
    [SerializeField] private float idleDuration = 1f;
    private float idleTimer = 0;
    private bool isIdling = false;

    [Header("Enemy Animator")]
    [SerializeField] private Animator anim;

    private bool canMove = true;
    private int movingParamHash;
    private bool hasMovingParam;

    private void Awake()
    {
        if (enemy == null) enemy = transform;
        initScale = enemy.localScale;

        if (anim != null)
        {
            movingParamHash = Animator.StringToHash("Moving");
            hasMovingParam = HasBoolParameter(anim, movingParamHash);
        }
    }

    private void Update()
    {
        if (!canMove || leftEdge == null || rightEdge == null) return;

        if (isIdling)
        {
            idleTimer += Time.deltaTime;
            if (idleTimer >= idleDuration)
            {
                isIdling = false;
                idleTimer = 0;
                movingLeft = !movingLeft;
            }
        }
        else
        {
            if (movingLeft)
            {
                if (enemy.position.x > leftEdge.position.x)
                    MoveInDirection(-1);
                else
                    StartIdle();
            }
            else
            {
                if (enemy.position.x < rightEdge.position.x)
                    MoveInDirection(1);
                else
                    StartIdle();
            }
        }
    }

    private void StartIdle()
    {
        isIdling = true;
        idleTimer = 0;
        
        if (anim != null)
        {
            if (hasMovingParam) anim.SetBool(movingParamHash, false);
            
            // ✅ FORCE IDLE: Overrides any messy transitions
            if (HasState(anim, "Idle")) anim.CrossFade("Idle", 0.1f);
            else if (HasState(anim, "idle")) anim.CrossFade("idle", 0.1f);
        }
    }

    private void MoveInDirection(int _direction)
    {
        if (anim != null)
        {
            if (hasMovingParam) anim.SetBool(movingParamHash, true);
            
            // ✅ FORCE WALK: Overrides any messy transitions
            if (HasState(anim, "Walk")) anim.CrossFade("Walk", 0.1f);
            else if (HasState(anim, "walk")) anim.CrossFade("walk", 0.1f);
            else if (HasState(anim, "Run")) anim.CrossFade("Run", 0.1f);
        }

        // Face the correct direction
        enemy.localScale = new Vector3(Mathf.Abs(initScale.x) * _direction,
                                       initScale.y,
                                       initScale.z);

        // Move the enemy
        enemy.position = new Vector3(enemy.position.x + _direction * speed * Time.deltaTime,
                                     enemy.position.y,
                                     enemy.position.z);
    }

    // Allow external control
    public void SetCanMove(bool value)
    {
        canMove = value;
        if (!canMove && anim != null)
        {
            if (hasMovingParam) anim.SetBool(movingParamHash, false);
            if (HasState(anim, "Idle")) anim.CrossFade("Idle", 0.1f);
        }
    }

    private static bool HasBoolParameter(Animator animator, int nameHash)
    {
        if (animator == null) return false;
        foreach (var p in animator.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Bool && p.nameHash == nameHash)
                return true;
        }
        return false;
    }

    private static bool HasState(Animator animator, string stateName)
    {
        if (animator == null) return false;
        return animator.HasState(0, Animator.StringToHash(stateName));
    }

    private void OnDrawGizmos()
    {
        if (leftEdge != null && rightEdge != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(leftEdge.position, rightEdge.position);
        }
    }
}
