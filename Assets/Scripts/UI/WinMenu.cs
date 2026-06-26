using UnityEngine;

public class WinMenu : MonoBehaviour
{
    [SerializeField] private GameObject container;

    public void Show()
    {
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
}
