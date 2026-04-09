using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Audio")]
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip backgroundMusic;

    private void Start()
    {
        // Show main panel by default
        if (mainPanel != null) mainPanel.SetActive(true);
        if (instructionsPanel != null) instructionsPanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(false);

        // Play background music
        if (SoundManager.instance != null && backgroundMusic != null)
        {
            SoundManager.instance.PlaySound(backgroundMusic);
        }

        Time.timeScale = 1f;
    }

    public void PlayGame()
    {
        PlaySound(buttonClickSound);
        SceneManager.LoadScene(1); // Load Level 1
    }

    public void ShowInstructions()
    {
        PlaySound(buttonClickSound);
        mainPanel.SetActive(false);
        instructionsPanel.SetActive(true);
    }

    public void ShowControls()
    {
        PlaySound(buttonClickSound);
        mainPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void BackToMain()
    {
        PlaySound(buttonClickSound);
        mainPanel.SetActive(true);
        instructionsPanel.SetActive(false);
        controlsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        PlaySound(buttonClickSound);
        Debug.Log("Quitting game...");
        Application.Quit();
        
        // This will only work in build, not in editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    private void PlaySound(AudioClip clip)
    {
        if (SoundManager.instance != null && clip != null)
        {
            SoundManager.instance.PlaySound(clip);
        }
    }
}
