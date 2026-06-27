using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    private float footstepTimer;
    [SerializeField] private float footstepTimerMax = 0.5f;
    private bool isWalking;

    private void Update()
    {
        footstepTimer -= Time.deltaTime;
        if (footstepTimer < 0f)
        {
            footstepTimer = footstepTimerMax;

            if (isWalking)
            {
                SFXManager.Instance.PlaySound(SFXType.Footsteps);
            }
        }
    }
    private void OnEnable()
    {
        Player.OnMovement += Player_OnMovement;
    }

    private void OnDisable()
    {
        Player.OnMovement -= Player_OnMovement;
    }

    private void Player_OnMovement(bool isMoving, float direction)
    {
        isWalking = isMoving;
    }
}
