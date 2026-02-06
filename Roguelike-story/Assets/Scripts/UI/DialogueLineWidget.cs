using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueLineWidget : MonoBehaviour
{
    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI portraitText;
    [SerializeField] private TextMeshProUGUI[] textLabels;

    public void Set(Sprite portrait, string speakerName, string text)
    {
        if (portraitImage)
        {
            portraitImage.sprite = portrait;
            portraitImage.enabled = portrait;
        }

        if (portraitText)
        {
            portraitText.text = speakerName ?? string.Empty;
        }
    }
}