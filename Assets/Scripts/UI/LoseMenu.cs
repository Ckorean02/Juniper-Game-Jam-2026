using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseMenu : MonoBehaviour
{
    [SerializeField] private GameObject container;

    public void Show()
    {
        container.SetActive(true);
        InputManager.Instance.EnableUI();
    }

    public void RestartButton()
    {
        Loader.Load(Loader.Scene.HeistScene);
        InputManager.Instance.EnableGameplay();
    }
}
