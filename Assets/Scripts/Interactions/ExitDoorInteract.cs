using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoorInteract : BaseInteractable
{
    [SerializeField] private string nextSceneName;
    public override void Interact()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
