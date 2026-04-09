using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance { get; private set; }
    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// Level scenes parent looping BGM under this DontDestroyOnLoad object (e.g. MusicSource child).
    /// Stopping it on the main menu prevents level music from continuing over the menu.
    /// </summary>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (instance != this)
            return;

        var all = GetComponentsInChildren<AudioSource>(true);

        if (scene.buildIndex == 0)
        {
            foreach (var a in all)
            {
                if (a.loop)
                    a.Stop();
            }
        }
        else
        {
            foreach (var a in all)
            {
                if (a.loop && a.enabled && !a.isPlaying)
                    a.Play();
            }
        }
    }

    public void PlaySound(AudioClip _sound)
    {
        if (_sound == null || source == null) return;
        source.PlayOneShot(_sound);
    }
}
