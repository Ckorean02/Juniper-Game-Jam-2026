using UnityEngine;

public class VaultDoor : BaseInteractable
{
    [SerializeField] private GameObject targetDoor;
    [SerializeField] private Transform targetBackground;
    [SerializeField] private VaultLockUI vaultLockUI;

    public override void Interact()
    {
        if (TransitionManager.Instance.IsTransitioning)
        {
            return;
        }

        if (!GameFlags.vaultUnlocked)
        {
            // Show the lock UI
            vaultLockUI.OpenLockUI();
        }
        else
        {
            SFXManager.Instance.PlaySound(SFXType.VaultOpen);
            OpenDoor();
        }
    }

    public void SetUnlocked(bool unlockedState)
    {
        GameFlags.vaultUnlocked = unlockedState;
        // Hook into your existing door open/close logic here, e.g.:
        // GetComponent<Animator>().SetBool("IsLocked", isLocked);
    }

    private void OpenDoor()
    {
        if (targetDoor == null || targetBackground == null)
        {
            Debug.LogWarning($"{name} has no target door or background assigned.", this);
            return;
        }

        TransitionManager.Instance.DoTransition(new TransitionRequest
        {
            // Same Scene - no sceneName set
            onBlackScreen = () =>
            {
                // Move player to other door
                Vector3 spawnPoint = targetDoor.transform.position;
                Player.Instance.TeleportTo(spawnPoint);
                MoveCamera();
            }
        });
    }

    private void MoveCamera()
    {
        float targetX = targetBackground.transform.position.x;
        float targetY = targetBackground.transform.position.y;
        float targetZ = Camera.main.transform.position.z;

        Camera.main.transform.position = new Vector3(targetX, targetY, targetZ);
    }
}