using UnityEngine;
using TMPro;

public class TutorialTrigger : MonoBehaviour
{
    [TextArea]
    public string message;

    public GameObject tutorialUI;
    public TextMeshProUGUI tutorialText;

    public float displayTime = 3f;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;

        if (collision.CompareTag("Player"))
        {
            triggered = true;
            ShowTutorial();
        }
    }

    private void ShowTutorial()
    {
        tutorialUI.SetActive(true);
        tutorialText.text = message;

        Invoke(nameof(HideTutorial), displayTime);
    }

    private void HideTutorial()
    {
        tutorialUI.SetActive(false);
    }
}