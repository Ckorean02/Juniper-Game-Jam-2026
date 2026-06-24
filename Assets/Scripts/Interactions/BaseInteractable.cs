using System;
using UnityEngine;

public abstract class BaseInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject interactPrompt;

    private bool playerNearby;

    // Subscribe to interact event
    private void OnEnable()
    {
        Player.OnInteractAction += TryInteract;
    }

    private void OnDisable()
    {
        Player.OnInteractAction -= TryInteract;
    }

    // Attempt interaction only if player is close
    private void TryInteract()
    {
        if (playerNearby)
        {
            Interact();
        }
    }

    public abstract void Interact();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerNearby = true;
            SetPromptVisible(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerNearby = false;
            SetPromptVisible(false);
        }
    }

    private void SetPromptVisible(bool visible)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(visible);
        }
    }
}
