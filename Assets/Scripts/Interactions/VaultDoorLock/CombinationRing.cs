using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

/// Serializable wrapper so OnDigitChanged shows up configurable in the Inspector,
/// with the int (new digit) parameter exposed to hook up things like a click SFX.
[System.Serializable]
public class IntUnityEvent : UnityEvent<int> { }

/// Attach to each ring's RectTransform (the rotating Image).
/// Handles drag-to-rotate input and snaps to the nearest digit on release.
/// Fires OnDigitChanged whenever the snapped digit changes.
public class CombinationRing : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Setup")]
    [Tooltip("How many positions on the dial (digits 0-9 = 10)")]
    public int segmentCount = 10;

    [Tooltip("If your ring's sprite has '0' rotated away from straight up, offset here (degrees)")]
    public float angleOffset = 0f;

    [Tooltip("Flip if clockwise drag should DECREASE the number instead of increase")]
    public bool invertDirection = false;

    [Header("Events")]
    [Tooltip("Fires with the new digit whenever the ring snaps to a different value. Hook up a click SFX here.")]
    public IntUnityEvent OnDigitChanged;

    private RectTransform rt;
    private Vector2 lastDragDir;
    private bool dragging;

    public int CurrentDigit { get; private set; }

    void Awake()
    {
        rt = GetComponent<RectTransform>();

        CurrentDigit = CalculateDigitFromAngle();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        dragging = true;
        lastDragDir = GetDirectionFromCenter(eventData.position);

        SFXManager.Instance.PlaySound(SFXType.Clicking);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging) return;

        Vector2 currentDir = GetDirectionFromCenter(eventData.position);

        float deltaAngle = Vector2.SignedAngle(lastDragDir, currentDir);
        if (invertDirection) deltaAngle = -deltaAngle;

        rt.localEulerAngles = new Vector3(0, 0, rt.localEulerAngles.z + deltaAngle);

        lastDragDir = currentDir;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        dragging = false;
        SnapToNearestSegment();

        SFXManager.Instance.StopLoop(SFXType.Clicking);
    }

    private Vector2 GetDirectionFromCenter(Vector2 screenPos)
    {
        Vector2 screenCenter = RectTransformUtility.WorldToScreenPoint(null, rt.position);
        return (screenPos - screenCenter).normalized;
    }

    private void SnapToNearestSegment()
    {
        float step = 360f / segmentCount;
        float current = NormalizeAngle(rt.localEulerAngles.z);
        float snapped = Mathf.Round(current / step) * step;

        rt.localEulerAngles = new Vector3(0, 0, snapped);

        int newDigit = CalculateDigitFromAngle();
        if (newDigit != CurrentDigit)
        {
            CurrentDigit = newDigit;
            OnDigitChanged?.Invoke(CurrentDigit);
        }
    }

    private int CalculateDigitFromAngle()
    {
        float step = 360f / segmentCount;
        float angle = NormalizeAngle(rt.localEulerAngles.z - angleOffset);

        int index = Mathf.RoundToInt(angle / step) % segmentCount;
        if (index < 0) index += segmentCount;

        // Clockwise rotation visually DECREASES Unity's z angle (z is counter-clockwise positive),
        // so we flip here to make clockwise = increasing digit, matching how a real dial reads.
        return invertDirection ? index : (segmentCount - index) % segmentCount;
    }

    private float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle < 0) angle += 360f;
        return angle;
    }

    // Call this if you want to drive the ring from buttons instead of drag (see notes below)
    public void StepDigit(int direction)
    {
        float step = 360f / segmentCount;
        float delta = invertDirection ? -direction * step : direction * step;
        rt.localEulerAngles = new Vector3(0, 0, rt.localEulerAngles.z + delta);

        int newDigit = CalculateDigitFromAngle();
        if (newDigit != CurrentDigit)
        {
            CurrentDigit = newDigit;
            OnDigitChanged?.Invoke(CurrentDigit);
        }
    }
}