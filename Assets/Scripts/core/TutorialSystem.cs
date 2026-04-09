using UnityEngine;
using TMPro;

public class TutorialSystem : MonoBehaviour
{
    [Header("Tutorial Settings")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private TextMeshProUGUI tutorialText;
    
    [Header("Tutorial Messages")]
    [SerializeField] private string[] tutorialMessages;
    [SerializeField] private float messageDisplayTime = 4f;
    [SerializeField] private float fadeInTime = 0.5f;

    [Header("Audio")]
    [SerializeField] private AudioClip tutorialSound;

    private int currentMessageIndex = 0;
    private bool tutorialActive = true;
    private CanvasGroup canvasGroup;

    private void Start()
    {
        if (tutorialPanel != null)
        {
            canvasGroup = tutorialPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = tutorialPanel.AddComponent<CanvasGroup>();
        }

        // Start tutorial
        if (tutorialMessages.Length > 0)
        {
            ShowMessage(0);
        }
        else
        {
            // Default tutorial messages
            tutorialMessages = new string[]
            {
                "Welcome to Okomfo Anokye And The Key Of Death!",
                "Use A/D or Arrow Keys to move",
                "Press SPACE to jump",
                "Click Left Mouse Button to attack",
                "Collect keys to unlock doors and progress!",
                "Watch out for enemies and traps!"
            };
            
            ShowMessage(0);
        }
    }

    private void ShowMessage(int index)
    {
        if (index >= tutorialMessages.Length)
        {
            EndTutorial();
            return;
        }

        currentMessageIndex = index;
        
        if (tutorialText != null)
        {
            tutorialText.text = tutorialMessages[index];
        }

        // Fade in
        if (canvasGroup != null)
        {
            StartCoroutine(FadeIn());
        }

        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);

        // Play sound
        if (SoundManager.instance != null && tutorialSound != null)
        {
            SoundManager.instance.PlaySound(tutorialSound);
        }

        // Auto advance to next message
        Invoke(nameof(NextMessage), messageDisplayTime);
    }

    private void NextMessage()
    {
        if (!tutorialActive) return;

        // Fade out first
        if (canvasGroup != null)
        {
            StartCoroutine(FadeOutAndNext());
        }
        else
        {
            ShowMessage(currentMessageIndex + 1);
        }
    }

    private System.Collections.IEnumerator FadeIn()
    {
        float elapsed = 0f;
        while (elapsed < fadeInTime)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0, 1, elapsed / fadeInTime);
            yield return null;
        }
        canvasGroup.alpha = 1;
    }

    private System.Collections.IEnumerator FadeOutAndNext()
    {
        float elapsed = 0f;
        float startAlpha = canvasGroup.alpha;
        
        while (elapsed < fadeInTime)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0, elapsed / fadeInTime);
            yield return null;
        }
        
        canvasGroup.alpha = 0;
        ShowMessage(currentMessageIndex + 1);
    }

    private void EndTutorial()
    {
        tutorialActive = false;
        
        if (tutorialPanel != null)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0;
            }
            tutorialPanel.SetActive(false);
        }

        Debug.Log("Tutorial completed!");
    }

    // Allow player to skip tutorial by pressing any key
    private void Update()
    {
        if (tutorialActive && Input.anyKeyDown)
        {
            EndTutorial();
        }
    }

    // Public method to manually end tutorial
    public void SkipTutorial()
    {
        EndTutorial();
    }
}
