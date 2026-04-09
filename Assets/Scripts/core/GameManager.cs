using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Keys Tracking")]
    public int keysCollected = 0; // total keys collected across levels
    public int totalKeysPerLevel = 1; // change per level if needed

    [Header("UI")]
    public Text messageText; // message display (key obtained, died, etc.)

    [Header("Settings")]
    public float messageDisplayTime = 2f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    // Called by Key script
    public void AddKey()
    {
        keysCollected++;
        if (messageText != null)
        {
            messageText.text = $"You got Key {keysCollected}!";
            messageText.gameObject.SetActive(true);
            CancelInvoke(nameof(HideMessage));
            Invoke(nameof(HideMessage), messageDisplayTime);
        }
    }

    private void HideMessage()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    // Called by Key to move to next level
    public void GoToNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // Check if this is Level 3 (the final level)
        bool isFinalLevel = (currentSceneIndex == 3); // Level 3 is at build index 3

        if (!isFinalLevel && nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            // Not the final level - show level complete and go to next
            if (messageText != null)
            {
                messageText.text = "Level Complete!";
                messageText.gameObject.SetActive(true);
                CancelInvoke(nameof(HideMessage));
                Invoke(nameof(HideMessage), messageDisplayTime);
            }
            
            // Load next level after delay
            Invoke(nameof(LoadNextLevel), messageDisplayTime);
        }
        else
        {
            // Final level flow is handled from Key (VictoryScreenUI); keep fallback text only
            if (messageText != null)
            {
                messageText.text = "Congratulations!";
                messageText.gameObject.SetActive(true);
            }
        }
    }

    /// <summary>Reset key count when returning to main menu from victory or menus.</summary>
    public void ResetProgressForMainMenu()
    {
        keysCollected = 0;
    }

    /// <summary>Undo the key increment from the final key so replaying the last level stays consistent.</summary>
    public void UndoLastKeyPickup()
    {
        keysCollected = Mathf.Max(0, keysCollected - 1);
    }

    private void LoadNextLevel()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextSceneIndex);
    }

    public void ReturnToMainMenu()
    {
        ResetProgressForMainMenu();
        SceneManager.LoadScene(0);
    }

    // Called by Player when dying
    public void RestartCurrentLevel()
    {
        if (messageText != null)
        {
            messageText.text = "You Died! Restarting...";
            messageText.gameObject.SetActive(true);
            CancelInvoke(nameof(HideMessage));
            Invoke(nameof(HideMessage), messageDisplayTime);
        }

        // Restart the scene after delay
        Invoke(nameof(ReloadScene), messageDisplayTime);
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}