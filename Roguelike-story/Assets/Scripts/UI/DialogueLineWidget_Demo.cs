using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueLineWidget_Demo : MonoBehaviour
{
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text textLabel;

    public void Set(Sprite portrait, string text)
    {
        if (portraitImage)
        {
            portraitImage.sprite = portrait;
            portraitImage.enabled = portrait != null;
        }

        if (textLabel)
            textLabel.text = text;
    }
}