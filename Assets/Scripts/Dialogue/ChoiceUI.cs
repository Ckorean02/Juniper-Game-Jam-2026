using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChoiceUI : MonoBehaviour
{
    [SerializeField] private GameObject panel; // parent object holding the buttons, toggled on/off
    [SerializeField] private Button[] buttons; // pre-placed buttons in the scene, sized for max choice count
    [SerializeField] private TextMeshProUGUI[] buttonLabels; // matching labels, same order as buttons

    private void Awake()
    {
        Hide();
    }

    public void Hide()
    {
        panel.SetActive(false);
        foreach (var b in buttons) b.onClick.RemoveAllListeners();
    }

    // Called by ConversationManager to show choices
    public void Show(DialogueChoice[] choices, Action<int> onPicked)
    {
        panel.SetActive(true);

        for (int i = 0; i < buttons.Length; i++)
        {
            bool inUse = i < choices.Length;
            buttons[i].gameObject.SetActive(inUse);
            if (!inUse) continue;

            buttonLabels[i].text = choices[i].choiceText;
            int capturedIndex = choices[i].nextLineIndex; // avoid closure-over-loop-variable bug
            buttons[i].onClick.RemoveAllListeners();
            buttons[i].onClick.AddListener(() =>
            {
                Hide();
                onPicked(capturedIndex);
            });
        }
    }
}