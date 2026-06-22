using System;
using System.Collections.Generic;
using UnityEngine;

public class ChoiceUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;          // parent ChoiceScroll object, toggled on/off
    [SerializeField] private ChoiceButton buttonPrefab;  // prefab with a ChoiceButton component on it
    [SerializeField] private Transform contentParent;   // the ScrollRect's "Content" transform that buttons get spawned into

    private readonly List<ChoiceButton> spawnedButtons = new();

    private void Awake()
    {
        Hide();
    }

    public void Hide()
    {
        panel.SetActive(false);
        ClearButtons();
    }

    // Called by ConversationManager once it's decided the choices should be visible
    // (i.e. the current line has finished typing).
    public void Show(DialogueChoice[] choices, Action<int> onPicked)
    {
        ClearButtons();
        panel.SetActive(true);

        foreach (var choice in choices)
        {
            ChoiceButton button = Instantiate(buttonPrefab, contentParent);
            int capturedIndex = choice.nextLineIndex; // avoid closure-over-loop-variable bug
            button.Setup(choice.choiceText, () =>
            {
                Hide();
                onPicked(capturedIndex);
            });
            spawnedButtons.Add(button);
        }
    }

    private void ClearButtons()
    {
        foreach (var button in spawnedButtons)
        {
            if (button != null) Destroy(button.gameObject);
        }
        spawnedButtons.Clear();
    }
}