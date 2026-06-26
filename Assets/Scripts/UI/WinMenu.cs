using UnityEngine;

public class WinMenu : MonoBehaviour
{
    [SerializeField] private GameObject container;

    public void Show()
    {
        container.SetActive(true);
        InputManager.Instance.EnableUI();
    }

    public void ResetButton()
    {
        GameFlags.ConversationResumeIndex = 0;

        TransitionManager.Instance.DoTransition(new TransitionRequest
        {
            sceneName = "InterrogationScene",
            onComplete = () => ConversationManager.Instance.BeginConversation()
        });

        InputManager.Instance.EnableGameplay();
    }
}
