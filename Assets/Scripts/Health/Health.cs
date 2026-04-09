using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float startingHealth = 10f;
    public float currentHealth { get; private set; }
    public float StartingHealth => startingHealth; // ✅ ADDED: Public property for the bar to read

    private Animator anim;
    private SpriteRenderer spriteRend;
    private bool dead;

    [Header("iFrames")]
    [SerializeField] private float iFrameDuration = 0.5f;
    [SerializeField] private int numberFlashes = 3;

    [Header("Sounds")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip hurtSound;

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponentInChildren<Animator>();
        spriteRend = GetComponentInChildren<SpriteRenderer>();
    }

    public void TakeDamage(float amount)
    {
        if (dead) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0, startingHealth);

        if (currentHealth > 0)
        {
            anim?.SetTrigger("Hurt");

            if (SoundManager.instance != null && hurtSound != null)
                SoundManager.instance.PlaySound(hurtSound);

            StartCoroutine(Invisibility());
        }
        else
        {
            dead = true;

            anim?.SetTrigger("Die");

            if (CompareTag("Player") && GameManager.instance != null)
                GameManager.instance.RestartCurrentLevel();

            if (SoundManager.instance != null && deathSound != null)
                SoundManager.instance.PlaySound(deathSound);

            Destroy(gameObject, 1f);
        }
    }

    public void AddHealth(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, startingHealth);
    }

    private IEnumerator Invisibility()
    {
        Physics2D.IgnoreLayerCollision(10, 11, true);

        for (int i = 0; i < numberFlashes; i++)
        {
            spriteRend.color = new Color(1, 0, 0, 0.5f);
            yield return new WaitForSeconds(iFrameDuration / (numberFlashes * 2));

            spriteRend.color = Color.white;
            yield return new WaitForSeconds(iFrameDuration / (numberFlashes * 2));
        }

        Physics2D.IgnoreLayerCollision(10, 11, false);
    }
}