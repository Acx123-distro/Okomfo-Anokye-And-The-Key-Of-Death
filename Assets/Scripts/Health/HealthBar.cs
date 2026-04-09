using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health playerhealth;
    [SerializeField] private Image totalhealthbar;
    [SerializeField] private Image currenthealthbar;

    void Start()
    {
        // Total health bar background should stay full
        if (totalhealthbar != null) totalhealthbar.fillAmount = 1;
    }

    void Update()
    {
        // Update current health every frame
        if (playerhealth != null && currenthealthbar != null && playerhealth.StartingHealth > 0)
        {
            currenthealthbar.fillAmount = playerhealth.currentHealth / playerhealth.StartingHealth;
        }
    }
}