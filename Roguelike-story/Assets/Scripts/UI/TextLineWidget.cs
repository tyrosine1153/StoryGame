using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TextLineWidget : MonoBehaviour
{
    [Serializable]
    private struct TextLabel
    {
        public GameObject container;
        public TextMeshProUGUI text;
    }
    
    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI portraitText;
    [SerializeField] private TextLabel[] textLabels;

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
        
        if (textLabels != null && textLabels.Length > 0)
        {
            textLabels[0].container.SetActive(true);
            textLabels[0].text.text = text;
            for (int i = 1; i < textLabels.Length; i++)
            {
                textLabels[i].container.SetActive(false);
                textLabels[i].text.text = string.Empty;
            }
        }
    }
    
    public void AddText(string text)
    {
        foreach (var label in textLabels)
        {
            if (string.IsNullOrEmpty(label.text.text))
            {
                label.container.SetActive(true);
                label.text.text = text;
                return;
            }
        }

        Debug.LogWarning("[DialogueLineWidget] All text labels are full; cannot add more text.");
    }
}