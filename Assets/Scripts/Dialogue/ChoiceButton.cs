using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Lives on the choice button prefab. Just displays text and reports clicks;
[RequireComponent(typeof(Button))]
public class ChoiceButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI label;

    private Action onClicked;

    public void Setup(string text, Action onClicked)
    {
        label.text = text;
        this.onClicked = onClicked;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => this.onClicked?.Invoke());
    }
}