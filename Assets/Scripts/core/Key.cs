using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Key : MonoBehaviour
{
    [Header("Sound")]
    [SerializeField] private AudioClip victorySound;

    [Header("UI")]
    [SerializeField] private GameObject keyMessageUI;

    [Header("Level Settings")]
    [SerializeField] private float delayBeforeNextLevel = 2f;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null && !collected)
        {
            collected = true;

            // Detect current level
            int currentLevel = SceneManager.GetActiveScene().buildIndex;
            bool isFinalLevel = (currentLevel == 3); // Level 3 is final

            // Increment key counter
            if (GameManager.instance != null)
                GameManager.instance.AddKey();

            // Play victory sound
            if (SoundManager.instance != null && victorySound != null)
                SoundManager.instance.PlaySound(victorySound);

            // Hide key
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;

            if (isFinalLevel)
            {
                ShowKeyMessage(true);
                VictoryScreenUI.ShowForFinalKey();
                return;
            }

            ShowKeyMessage(false);

            float delay = delayBeforeNextLevel;
            StartCoroutine(NextLevelDelay(delay));
        }
    }

    private void ShowKeyMessage(bool isFinalLevel)
    {
        if (keyMessageUI == null) return;

        // Show the UI
        keyMessageUI.SetActive(true);
    }

    private IEnumerator NextLevelDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (GameManager.instance != null)
            GameManager.instance.GoToNextLevel();
    }
}