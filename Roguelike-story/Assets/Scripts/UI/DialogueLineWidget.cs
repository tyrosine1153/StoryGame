using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueLineWidget : MonoBehaviour
{
    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI portraitText;
    [SerializeField] private TextMeshProUGUI[] textLabels;

    public void Set(string portraitKey, string text)
    {
        if (portraitImage)
        {
            portraitImage.sprite = string.IsNullOrEmpty(portraitKey)
                ? null
                : Resources.Load<Sprite>($"Portraits/{portraitKey}");
            portraitImage.enabled = portraitImage.sprite;
        }

        if (portraitText)
        {
            portraitText.text = portraitKey;
        }

        
    }
}