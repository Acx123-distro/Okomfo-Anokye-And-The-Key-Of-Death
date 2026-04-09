using UnityEngine;
using TMPro;

public class KeyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI keyText;

    private void Update()
    {
        if (GameManager.instance != null)
            keyText.text = "Keys: " + GameManager.instance.keysCollected;
    }
}