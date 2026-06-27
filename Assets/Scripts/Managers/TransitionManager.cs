using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance { get; private set; }

    [Header("Fade")]
    [SerializeField] private Animator fadeAnimator;
    [SerializeField] private string fadeOutTrigger = "FadeOut";
    [SerializeField] private string fadeInTrigger = "FadeIn";

    [Header("Dialogue (single line only)")]
    [SerializeField] private GameObject dialogueRoot;
    [SerializeField] private DialogueTyper dialogueTyper;
    [SerializeField] private InputActionReference interactAction;

    [SerializeField] private GameObject spacebarCanvas;

    public bool IsTransitioning { get; private set; }

    private UniTaskCompletionSource fadeOutTcs;
    private UniTaskCompletionSource fadeInTcs;
    private UniTaskCompletionSource dialogueAdvanceTcs;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (dialogueRoot != null)
        {
            dialogueRoot.SetActive(false);
        }

        if (spacebarCanvas != null)
        {
            spacebarCanvas.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (interactAction != null)
        {
            interactAction.action.Enable();
            interactAction.action.performed += OnAdvanceDialogueInput;
        }
    }

    private void OnDisable()
    {
        if (interactAction != null)
        {
            interactAction.action.performed -= OnAdvanceDialogueInput;
        }
    }

    public void DoTransition(TransitionRequest request)
    {
        if (IsTransitioning)
        {
            Debug.LogWarning("TransitionManager: DoTransition called while already transitioning. Ignoring.");
            return;
        }

        RunTransitionAsync(request).Forget();
    }

    private async UniTaskVoid RunTransitionAsync(TransitionRequest request)
    {
        IsTransitioning = true;
        Player.Instance?.SetFrozen(true);

        await FadeOut();

        if (!string.IsNullOrEmpty(request.sceneName))
        {
            await SceneManager.LoadSceneAsync(request.sceneName).ToUniTask();
        }

        request.onBlackScreen?.Invoke();

        if (!string.IsNullOrEmpty(request.dialogueLine))
        {
            await PlayDialogueLine(request.dialogueLine);
        }

        spacebarCanvas?.SetActive(false); // make sure it's off before the screen fades back in

        await FadeIn();

        Player.Instance?.SetFrozen(false);
        IsTransitioning = false;

        request.onComplete?.Invoke();
    }

    private async UniTask FadeOut()
    {
        fadeOutTcs = new UniTaskCompletionSource();
        fadeAnimator.SetTrigger(fadeOutTrigger);
        await fadeOutTcs.Task;
    }

    private async UniTask FadeIn()
    {
        fadeInTcs = new UniTaskCompletionSource();
        fadeAnimator.SetTrigger(fadeInTrigger);
        await fadeInTcs.Task;
    }

    public void OnFadeOutComplete()
    {
        fadeOutTcs?.TrySetResult();
    }

    public void OnFadeInComplete()
    {
        fadeInTcs?.TrySetResult();
    }

    private async UniTask PlayDialogueLine(string line)
    {
        dialogueRoot.SetActive(true);
        dialogueAdvanceTcs = new UniTaskCompletionSource();

        dialogueTyper.Play(line);
        SFXManager.Instance.PlaySound(SFXType.Typing);

        MonitorTypingSFX().Forget();

        await dialogueAdvanceTcs.Task;

        SFXManager.Instance.StopLoop(SFXType.Typing);
        spacebarCanvas?.SetActive(false); // input was just consumed, hide the prompt immediately
        dialogueTyper.Clear();
        dialogueRoot.SetActive(false);
    }

    private async UniTaskVoid MonitorTypingSFX()
    {
        while (dialogueTyper.IsTyping)
        {
            await UniTask.Yield();
        }
        SFXManager.Instance.StopLoop(SFXType.Typing);
        spacebarCanvas?.SetActive(true); // typing just finished, prompt the player to advance
    }

    private void OnAdvanceDialogueInput(InputAction.CallbackContext ctx)
    {
        if (dialogueAdvanceTcs == null)
        {
            return;
        }

        if (dialogueTyper.IsTyping)
        {
            dialogueTyper.SkipToEnd();
            return;
        }

        var tcs = dialogueAdvanceTcs;
        dialogueAdvanceTcs = null;
        tcs.TrySetResult();
    }
}