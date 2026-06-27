using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseMenu : MonoBehaviour
{
    [SerializeField] private GameObject container;

    public void Show()
    {
        MusicManager.Instance.ChangeMusic(null);
        SFXManager.Instance.PlaySound(SFXType.SadNoise);

        container.SetActive(true);
        InputManager.Instance.EnableUI();
    }

    public void RestartButton()
    {
        TransitionManager.Instance.DoTransition(new TransitionRequest
        {
            sceneName = "HeistScene",
        });

        InputManager.Instance.EnableGameplay();
    }

    public void RetryButton()
    {
        TransitionManager.Instance.DoTransition(new TransitionRequest
        {
            sceneName = SceneManager.GetActiveScene().name,
            onComplete = () => ConversationManager.Instance.BeginConversation()
        });

        InputManager.Instance.EnableGameplay();
    }
}
