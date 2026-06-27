using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private InputActionReference pause;
    [SerializeField] private GameObject container;

    private void OnEnable()
    {
        pause.action.Enable();
        pause.action.performed += OnPause;
    }

    private void OnDisable()
    {
        pause.action.performed -= OnPause;
    }
    private void OnPause(InputAction.CallbackContext obj)
    {
        MusicManager.Instance.AdjustVolume(0.1f);

        container.SetActive(true);
        Time.timeScale = 0;
        InputManager.Instance.EnableUI();
    }

    public void ResumeButton()
    {
        MusicManager.Instance.AdjustVolume(0.4f);

        container.SetActive(false);
        Time.timeScale = 1;
        InputManager.Instance.EnableGameplay();
    }

    public void MainMenuButton()
    {
        TransitionManager.Instance.DoTransition(new TransitionRequest
        {
            sceneName = "MainMenu",
        });

        Time.timeScale = 1;
    }
}
