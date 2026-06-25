using UnityEngine;

/// Minimal example door behavior - swap with whatever your door system already does.
public class VaultDoor : MonoBehaviour
{
    public bool isLocked = true;

    public void SetUnlocked(bool unlockedState)
    {
        isLocked = !unlockedState;
        // Hook into your existing door open/close logic here, e.g.:
        // GetComponent<Animator>().SetBool("IsLocked", isLocked);
    }

    public void TryOpen()
    {
        if (isLocked)
        {
            // maybe show the lock UI again
        }
        else
        {
            // normal door open behavior
        }
    }
}