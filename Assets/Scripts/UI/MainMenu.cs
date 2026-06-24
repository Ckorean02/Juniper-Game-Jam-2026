using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string itchGameURL = "https://g2ggames.itch.io/a-heist-worth-remembering";
   
    public void StartButton()
    {
        SceneManager.LoadScene("HeistScene");
        InputManager.Instance.EnableGameplay();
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
