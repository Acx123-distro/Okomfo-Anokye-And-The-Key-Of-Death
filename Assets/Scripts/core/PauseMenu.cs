using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("Pause Panel")]
    [SerializeField] private GameObject pausePanel;

    [Header("Audio")]
    [SerializeField] private AudioClip buttonClickSound;

    private bool isPaused = false;

    private void Update()
    {
        // Toggle pause with Escape key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        PlaySound(buttonClickSound);
        isPaused = true;
        Time.timeScale = 0f;
        
        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void Resume()
    {
        PlaySound(buttonClickSound);
        isPaused = false;
        Time.timeScale = 1f;
        
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void RestartLevel()
    {
        PlaySound(buttonClickSound);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        PlaySound(buttonClickSound);
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // Load main menu
    }

    public void QuitGame()
    {
        PlaySound(buttonClickSound);
        Debug.Log("Quitting game...");
        Application.Quit();
        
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

    private void OnDisable()
    {
        // Make sure timeScale is restored when this object is disabled
        Time.timeScale = 1f;
    }
}
