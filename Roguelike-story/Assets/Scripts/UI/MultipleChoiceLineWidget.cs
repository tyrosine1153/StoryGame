using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI
{
    public class MultipleChoiceLineWidget : MonoBehaviour
    {
        [Serializable]
        private struct ChoiceButton
        {
            public GameObject container;
            public Button button;
            public TextMeshProUGUI text;
        }
        
        public struct MultipleChoiceLineData
        {
            public string ChoiceText;
            public bool ChoiceEnabled;
            public UnityAction ChoiceAction;
        }

        [SerializeField] private TextMeshProUGUI questionText;
        [SerializeField] private ChoiceButton[] choiceButtons;

        public void DisableAllButtons()
        {
            foreach (var choiceButton in choiceButtons)
                choiceButton.button.interactable = false;
        }

        public void Set(string question, List<MultipleChoiceLineData> data)
        {
            if (questionText)
                questionText.text = question;

            for (var i = 0; i < choiceButtons.Length; i++)
            {
                var choiceButton = choiceButtons[i];
                if (i < data.Count)
                {
                    var choice = data[i];
                    choiceButton.container.SetActive(true);
                    choiceButton.text.text = choice.ChoiceText;
                    choiceButton.button.interactable = choice.ChoiceEnabled;
                    choiceButton.button.onClick.RemoveAllListeners();
                    choiceButton.button.onClick.AddListener(choice.ChoiceAction);
                }
                else
                {
                    choiceButton.container.SetActive(false);
                }
            }
        }
    }
}