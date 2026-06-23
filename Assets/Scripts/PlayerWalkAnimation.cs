using UnityEngine;

public class PlayerWalkAnimation : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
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
        animator.SetBool("IsWalking", isMoving);

        if (direction > 0f)
        {
            spriteRenderer.flipX = false;
        } else if (direction < 0f)
        {
            spriteRenderer.flipX = true;
        }
    }
}
