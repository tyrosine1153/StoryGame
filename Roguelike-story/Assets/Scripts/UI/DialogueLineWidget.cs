using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueLineWidget : MonoBehaviour
{
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text textLabel;

    public void Set(string portraitKey, string text)
    {
        if (portraitImage != null)
        {
            portraitImage.sprite = string.IsNullOrEmpty(portraitKey)
                ? null
                : Resources.Load<Sprite>($"Portraits/{portraitKey}");
            portraitImage.enabled = portraitImage.sprite != null;
        }

        if (textLabel != null)
            textLabel.text = text;
    }
}