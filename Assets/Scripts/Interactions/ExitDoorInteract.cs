using UnityEngine;
using UnityEngine.UIElements;

public class ExitDoorInteract : BaseInteractable
{
    [SerializeField] private ExitDoorInteract targetDoor;
    [SerializeField] private Transform targetBackground;

    public override void Interact()
    {
        if (targetDoor == null || targetBackground == null)
        {
            Debug.LogWarning($"{name} has no target door or background assigned.", this);
            return;
        }

        // Move player to other door
        Vector3 spawnPoint = targetDoor.transform.position;
        Player.Instance.TeleportTo(spawnPoint);

        // Move camera to other background
        MoveCamera();
    }

    private void MoveCamera()
    {
        float targetX = targetBackground.transform.position.x;
        float targetY = targetBackground.transform.position.y;
        float targetZ = Camera.main.transform.position.z;

        Camera.main.transform.position = new Vector3(targetX, targetY, targetZ);
    }
}
