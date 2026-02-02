using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueLineWidget_Demo : MonoBehaviour
{
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text textLabel;

    public void Set(string portraitKey, string text)
    {
        if (portraitImage)
        {
            portraitImage.sprite = string.IsNullOrEmpty(portraitKey)
                ? null
                : Resources.Load<Sprite>($"Portraits/{portraitKey}");
            portraitImage.enabled = portraitImage.sprite;
        }

        if (textLabel)
            textLabel.text = text;
    }
}