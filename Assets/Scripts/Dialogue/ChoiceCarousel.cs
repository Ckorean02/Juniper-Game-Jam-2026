using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// A vertical, infinitely-looping picker wheel. A fixed pool of slot buttons
// is recycled and relabeled as the wheel scrolls; choices wrap via modulo so
// scrolling past the start/end of the list loops seamlessly. Snaps to center
// one item at a time, and scales items based on distance from center for a
// "pop" effect. Drives drag + scroll wheel input itself (no ScrollRect).
//
// The centered slot is the "selected" choice and is highlighted. Clicking any
// slot scrolls it to center (selecting it) but does NOT confirm it. Confirming
// is done externally by calling Confirm() (e.g. wired up from a separate UI
// "Confirm" button's onClick), which locks in whichever choice is centered.
public class ChoiceCarousel : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IScrollHandler
{
    [Header("Refs")]
    [SerializeField] private GameObject panel;
    [SerializeField] private ChoiceButton buttonPrefab;
    [SerializeField] private RectTransform slotParent; // fixed-size area the wheel lives in; slots are children of this

    [Header("Layout")]
    [SerializeField] private float slotSpacing = 90f;     // vertical distance between adjacent slots, in UI units
    [SerializeField] private int visibleRadius = 3;        // how many slots above/below center are kept alive (3 -> 7 total slots)

    [Header("Scale / pop")]
    [SerializeField] private float centerScale = 1.3f;
    [SerializeField] private float edgeScale = 0.8f;
    [SerializeField] private AnimationCurve scaleByDistance = AnimationCurve.EaseInOut(0, 1, 1, 0); // x: 0=center,1=edge -> y: 0..1 lerp factor

    [Header("Feel")]
    [SerializeField] private float dragSensitivity = 0.01f; // pixels dragged -> fractional index units
    [SerializeField] private float scrollSensitivity = 0.15f;
    [SerializeField] private float snapSpeed = 12f;         // higher = snaps faster
    //[SerializeField] private float snapVelocityThreshold = 0.01f;

    private class Slot
    {
        public RectTransform rect;
        public ChoiceButton button;
        public int lastChoiceIndex = int.MinValue; // avoid re-Setup() every frame if the same choice is still in this slot
    }

    private readonly List<Slot> slots = new();
    private DialogueChoice[] choices;
    private Action<int> onPicked;

    private float scrollOffset;     // fractional "index" currently centered (e.g. 2.35)
    //private float dragVelocity;     // for momentum/snap detection
    private bool dragging;
    private bool snapping;
    private float snapTarget;

    // True once the wheel is at rest exactly on a choice (not mid-drag or mid-snap-animation).
    // Useful for an external Confirm button to gate its own interactable state.
    public bool IsSettled => !dragging && !snapping;

    // The choice currently centered in the wheel. Valid any time choices are shown.
    public int SelectedChoiceIndex => choices != null ? Wrap(Mathf.RoundToInt(scrollOffset), choices.Length) : -1;

    private void Awake()
    {
        BuildSlotPool();
        Hide();
    }

    public void Hide()
    {
        panel.SetActive(false);
        choices = null;
        onPicked = null;
        dragging = false;
        snapping = false;
    }

    // Called by ConversationManager once the line has finished typing.
    public void Show(DialogueChoice[] choices, Action<int> onPicked)
    {
        this.choices = choices;
        this.onPicked = onPicked;
        scrollOffset = 0f;
        //dragVelocity = 0f;
        snapping = false;

        panel.SetActive(true);
        RefreshSlots(force: true);
    }

    // Locks in whichever choice is currently centered and fires the onPicked callback.
    // Intended to be wired to a separate "Confirm" UI button's onClick.
    public void Confirm()
    {
        if (choices == null || choices.Length == 0) return;
        if (!IsSettled) return; // don't confirm while the wheel is still moving/snapping

        DialogueChoice picked = choices[SelectedChoiceIndex];
        onPicked?.Invoke(picked.nextLineIndex);
        Hide();
    }

    private void BuildSlotPool()
    {
        int slotCount = visibleRadius * 2 + 1;
        for (int i = 0; i < slotCount; i++)
        {
            ChoiceButton button = Instantiate(buttonPrefab, slotParent);
            var slot = new Slot { rect = (RectTransform)button.transform, button = button };
            slots.Add(slot);
        }
    }

    private void Update()
    {
        if (choices == null || choices.Length == 0) return;

        if (snapping)
        {
            scrollOffset = Mathf.Lerp(scrollOffset, snapTarget, 1f - Mathf.Exp(-snapSpeed * Time.deltaTime));
            if (Mathf.Abs(scrollOffset - snapTarget) < 0.001f)
            {
                scrollOffset = snapTarget;
                snapping = false;
            }
        }

        RefreshSlots(force: false);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (choices == null || choices.Length == 0) return;
        dragging = true;
        snapping = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        float delta = eventData.delta.y * dragSensitivity; // drag up -> content follows the drag upward, same sense as scroll
        scrollOffset += delta;
        //dragVelocity = delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        dragging = false;
        BeginSnap();
    }

    public void OnScroll(PointerEventData eventData)
    {
        if (choices == null || choices.Length == 0) return;
        snapping = false;
        scrollOffset += eventData.scrollDelta.y * scrollSensitivity;
        BeginSnap();
    }

    private void BeginSnap()
    {
        snapTarget = Mathf.Round(scrollOffset);
        snapping = true;
    }

    // Positions/scales/relabels every pooled slot based on the current scrollOffset.
    private void RefreshSlots(bool force)
    {
        int centerIndex = Mathf.RoundToInt(scrollOffset);
        int selectedChoiceIndex = SelectedChoiceIndex;

        for (int s = 0; s < slots.Count; s++)
        {
            int slotOffset = s - visibleRadius; // -visibleRadius .. +visibleRadius
            int choiceIndex = Wrap(centerIndex + slotOffset, choices.Length);

            float distanceFromCenter = (centerIndex + slotOffset) - scrollOffset; // signed, in index units
            float y = -distanceFromCenter * slotSpacing;

            float normalizedDistance = Mathf.Clamp01(Mathf.Abs(distanceFromCenter) / (visibleRadius + 1));
            float curveT = scaleByDistance.Evaluate(normalizedDistance);
            float scale = Mathf.Lerp(centerScale, edgeScale, 1f - curveT);

            Slot slot = slots[s];
            slot.rect.anchoredPosition = new Vector2(0f, y);
            slot.rect.localScale = Vector3.one * scale;

            // Closer-to-center slots render above farther ones (pop effect reads correctly).
            slot.rect.SetSiblingIndex(slots.Count - 1 - Mathf.RoundToInt(Mathf.Abs(distanceFromCenter) * 10f));

            if (force || slot.lastChoiceIndex != choiceIndex)
            {
                slot.lastChoiceIndex = choiceIndex;
                DialogueChoice choice = choices[choiceIndex];
                slot.button.Setup(choice.choiceText, () => OnSlotClicked(choiceIndex, slotOffset));
            }

            // Highlight whichever slot currently holds the selected/centered choice.
            slot.button.SetHighlighted(choiceIndex == selectedChoiceIndex && Mathf.Abs(distanceFromCenter) < 0.5f);
        }
    }

    // Clicking a slot just scrolls it to center (selecting it) - it never confirms by itself.
    // Confirming a selection is always done via the separate Confirm() call.
    private void OnSlotClicked(int choiceIndex, int slotOffsetAtBindTime)
    {
        int centerIndex = Mathf.RoundToInt(scrollOffset);
        scrollOffset = centerIndex + slotOffsetAtBindTime;
        BeginSnap();
    }

    private static int Wrap(int value, int length)
    {
        int m = value % length;
        return m < 0 ? m + length : m;
    }
}