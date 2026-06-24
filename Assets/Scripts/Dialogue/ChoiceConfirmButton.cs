using UnityEngine;
using UnityEngine.UI;

// Lives on the separate "Confirm" button that locks in whichever choice is
// currently centered in the ChoiceCarousel. Kept non-interactable while the
// wheel is still moving/snapping so players can't confirm mid-scroll.
public class ChoiceConfirmButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private ChoiceCarousel carousel;

    private void Awake()
    {
        button.onClick.AddListener(OnClicked);
    }

    private void Update()
    {
        // Only allow confirming once the wheel has settled on a choice.
        button.interactable = carousel != null && carousel.IsSettled;
    }

    private void OnClicked()
    {
        if (carousel == null) return;
        carousel.Confirm();
    }
}