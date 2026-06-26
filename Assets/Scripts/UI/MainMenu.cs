using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string itchGameURL = "https://g2ggames.itch.io/a-heist-worth-remembering";

    [TextArea(3,5)]
    [SerializeField] private string startGameDialogue;

    public void StartButton()
    {
        TransitionManager.Instance.DoTransition(new TransitionRequest
        {
            sceneName = "HeistScene",
            dialogueLine = startGameDialogue
        });

        GameFlags.ResetFlags();
    }

    public void QuitButton()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Application.OpenURL(itchGameURL);
#else
        Application.Quit();
#endif
    }
}
