using System;
using UnityEngine;

public abstract class BaseInteractable : MonoBehaviour, IInteractable
{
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
            Debug.Log("Player can now interact with " + gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerNearby = false;
            Debug.Log("Player can no longer interact with " + gameObject);
        }
    }


}
