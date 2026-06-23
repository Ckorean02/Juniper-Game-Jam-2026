using UnityEngine;
using UnityEngine.SceneManagement;

public class VentInteract : BaseInteractable
{
    public override void Interact()
    {
        SceneManager.LoadScene("InterrogationScene");
    }
}
