using System;
using UnityEngine;

public class WinMenu : MonoBehaviour
{
    [SerializeField] private GameObject container;
    [SerializeField] private AudioClip winMusic;
  //  [SerializeField] private AudioClip interrogationMusic;

    public void Show()
    {
        MusicManager.Instance.ChangeMusic(winMusic);

        container.SetActive(true);
        InputManager.Instance.EnableUI();

        WebGLLocalStorage.MetaGameComplete("G2Ggames/AHeistWorthRemembering");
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
