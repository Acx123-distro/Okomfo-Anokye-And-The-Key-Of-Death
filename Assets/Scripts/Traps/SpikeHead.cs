using Unity.VisualScripting;
using UnityEngine;

public class Spikehead : EnemyDamage
{
    [Header("SpikeHead Attributes")]
    [SerializeField] private float speed;
    [SerializeField] private float range;
    [SerializeField] private float checkDelay;
    [SerializeField] private LayerMask playerLayer;
    private Vector3[] directions = new Vector3[4];
    private Vector3 destination;
    private float checkTimer;
    private bool attacking;

    [Header("SFX")]
    [SerializeField] private AudioClip impactSound;

    private void OnEnable()
    {
        Stop();
        CalculateDirections(); // calculate directions once
    }

    private void Update()
    {
        if (attacking)
        {
            // Move toward the target position
            transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.deltaTime);

            // Stop when we reach the target
            if (Vector3.Distance(transform.position, destination) < 0.01f)
            {
                Stop();
            }
        }
        else
        {
            checkTimer += Time.deltaTime;
            if (checkTimer > checkDelay)
                CheckForPlayer();
        }
    }

    private void CheckForPlayer()
    {
        // Check if spikehead sees player in all 4 directions
        for (int i = 0; i < directions.Length; i++)
        {
            Debug.DrawRay(transform.position, directions[i], Color.red);
            RaycastHit2D hit = Physics2D.Raycast(transform.position, directions[i], range, playerLayer);

            if (hit.collider != null && !attacking)
            {
                attacking = true;
                destination = transform.position + directions[i]; // move toward a position
                checkTimer = 0;
            }
        }
    }

    private void CalculateDirections()
    {
        directions[0] = transform.right * range;  // Right direction
        directions[1] = -transform.right * range; // Left direction
        directions[2] = transform.up * range;    // Up direction
        directions[3] = -transform.up * range;   // Down direction
    }

    private void Stop()
    {
        destination = transform.position; // Set destination as current position so it doesn't move
        attacking = false;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
       SoundManager.instance.PlaySound(impactSound);
        base.OnTriggerEnter2D(collision);
        Stop();
    }
}