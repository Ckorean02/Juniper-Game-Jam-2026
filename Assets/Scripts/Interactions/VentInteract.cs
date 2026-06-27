using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VentInteract : BaseInteractable
{
    [TextArea(3,5)]
    [SerializeField] private string interrogationDialogue;
    [SerializeField] private TextMeshProUGUI ventText;

    private Coroutine textCoroutine;

    public override void Interact()
    {
        if (TransitionManager.Instance.IsTransitioning)
        {
            return;
        }

        if (GameFlags.moneyTaken)
        {
            SFXManager.Instance.PlaySound(SFXType.VentOpen);

            if (!GameFlags.interrogationUnlocked)
            {
                TransitionManager.Instance.DoTransition(new TransitionRequest
                {
                    sceneName = "InterrogationScene",
                    dialogueLine = interrogationDialogue,
                    onComplete = () => ConversationManager.Instance.BeginConversation()
                });

                GameFlags.interrogationUnlocked = true;
            }
            else
            {
                TransitionManager.Instance.DoTransition(new TransitionRequest
                {
                    sceneName = "InterrogationScene",
                    onComplete = () => ConversationManager.Instance.BeginConversation()
                });
            }
        }
        else
        {
            if (textCoroutine != null)
            {
                StopCoroutine(BrieflyShowText());
            }

            textCoroutine = StartCoroutine(BrieflyShowText());
        }
    }

    IEnumerator BrieflyShowText()
    {
        ventText.text = "TAKE MONEY FIRST";

        yield return new WaitForSeconds(2f);

        ventText.text = "";

        textCoroutine = null;
    }
}
