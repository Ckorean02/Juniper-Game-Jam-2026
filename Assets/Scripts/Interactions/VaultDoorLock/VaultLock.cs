using UnityEngine;
using UnityEngine.Events;

/// Manager for the whole vault lock UI. Put this on the lock panel root.
/// Subscribes to each ring's OnDigitChanged event and only checks the
/// code when a ring actually settles on a new digit - no per-frame polling.
public class VaultLock : MonoBehaviour
{
    [Header("Rings - order matters: index 0 = leftmost/first digit")]
    public CombinationRing[] rings;

    [Header("The code - will NOT change at runtime, hardcoded for clarity")]
    private readonly int[] code = { 7, 1, 3 };

    [Header("Events")]
    public UnityEvent onUnlocked;

    public GameObject lockUIPanel;   // the popup UI, gets hidden on unlock
    public VaultDoor vaultDoor;      // the door this lock controls

    private bool unlocked = false;

    void OnEnable()
    {
        foreach (var ring in rings)
        {
            ring.OnDigitChanged.AddListener(OnAnyRingChanged);
        }
    }

    void OnDisable()
    {
        foreach (var ring in rings)
        {
            ring.OnDigitChanged.RemoveListener(OnAnyRingChanged);
        }
    }

    // Called whenever ANY ring snaps to a new digit. The int parameter
    // isn't needed here since we just re-check all rings, but it's
    // available if you want per-ring feedback later.
    private void OnAnyRingChanged(int _)
    {
        if (unlocked) return;
        if (IsCodeCorrect())
        {
            Unlock();
        }
    }

    private bool IsCodeCorrect()
    {
        if (rings.Length != code.Length) return false;

        for (int i = 0; i < rings.Length; i++)
        {
            if (rings[i].CurrentDigit != code[i])
                return false;
        }
        return true;
    }

    private void Unlock()
    {
        unlocked = true;
        onUnlocked?.Invoke();

        Hide();

        if (vaultDoor != null)
            vaultDoor.SetUnlocked(true);
    }

    // Call this when the player opens the lock UI, in case they re-enter after failing
    public void ResetLockState()
    {
        unlocked = false;
    }

    public void Show()
    {
        if (lockUIPanel != null)
            lockUIPanel.SetActive(true);

        // Freeze Player Movement
        Player.Instance.SetFrozen(true);
    }

    public void Hide()
    {
        if (lockUIPanel != null)
            lockUIPanel.SetActive(false);

        // Unfreeze Player Movement
        Player.Instance.SetFrozen(false);
    }

}