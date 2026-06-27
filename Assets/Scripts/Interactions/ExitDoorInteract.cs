using UnityEngine;
using UnityEngine.UIElements;

public class ExitDoorInteract : BaseInteractable
{
    [SerializeField] private GameObject targetDoor;
    [SerializeField] private Transform targetBackground;

    [SerializeField] private bool isVaultDoor = false;

    public override void Interact()
    {
        if (TransitionManager.Instance.IsTransitioning)
        {
            return;
        }

        if (targetDoor == null || targetBackground == null)
        {
            Debug.LogWarning($"{name} has no target door or background assigned.", this);
            return;
        }

        SFXManager.Instance.PlaySound(isVaultDoor ? SFXType.VaultOpen : SFXType.DoorOpen);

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
