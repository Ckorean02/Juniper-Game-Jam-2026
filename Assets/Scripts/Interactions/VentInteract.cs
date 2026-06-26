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
        if (GameFlags.moneyTaken)
        {
            TransitionManager.Instance.DoTransition(new TransitionRequest
            {
                sceneName = "InterrogationScene",
                dialogueLine = interrogationDialogue
            });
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
