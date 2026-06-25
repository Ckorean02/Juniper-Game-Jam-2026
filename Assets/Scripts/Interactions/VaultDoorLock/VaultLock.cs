using UnityEngine;
using UnityEngine.Events;

/// Manager for the whole vault lock UI. Put this on the lock panel root.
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

    void Update()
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

        if (lockUIPanel != null)
            lockUIPanel.SetActive(false);

        if (vaultDoor != null)
            vaultDoor.SetUnlocked(true);
    }

    // Call this when the player opens the lock UI, in case they re-enter after failing
    public void ResetLockState()
    {
        unlocked = false;
    }
}