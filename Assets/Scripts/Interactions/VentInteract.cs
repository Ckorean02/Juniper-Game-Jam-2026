using UnityEngine;
using UnityEngine.SceneManagement;

public class VentInteract : BaseInteractable
{
    [TextArea(3,5)]
    [SerializeField] private string interrogationDialogue;

    public override void Interact()
    {
        TransitionManager.Instance.DoTransition(new TransitionRequest
        {
            sceneName = "InterrogationScene",
            dialogueLine = interrogationDialogue
        });
    }
}
