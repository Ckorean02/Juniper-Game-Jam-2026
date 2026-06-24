using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Lives on the choice slot prefab in the carousel. Displays a choice as plain
// text and reports clicks (clicking a non-centered word scrolls it to the
// middle / selects it). Also shows a highlight when it is the currently
// centered/selected slot. Actually confirming a choice happens via a
// separate Confirm button wired to ChoiceCarousel.Confirm(), not via this click.
[RequireComponent(typeof(Button))]
public class ChoiceButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private GameObject highlight; // enabled when this slot is the centered/selected choice

    private Action onClicked;

    public void Setup(string text, Action onClicked)
    {
        label.text = text;
        this.onClicked = onClicked;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => this.onClicked?.Invoke());
    }

    public void SetHighlighted(bool isHighlighted)
    {
        if (highlight != null) highlight.SetActive(isHighlighted);
    }
}