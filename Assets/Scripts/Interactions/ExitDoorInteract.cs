using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoorInteract : BaseInteractable
{
    [SerializeField] private string sceneName;
    public override void Interact()
    {
        SceneManager.LoadScene(sceneName);
    }
}
