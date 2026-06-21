using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoorInteract : BaseInteractable
{
    public override void Interact()
    {
        SceneManager.LoadScene("InterrogationScene");
    }
}
