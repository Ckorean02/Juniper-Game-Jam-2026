using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Single entry point for every fade transition in the game - scene loads,
/// in-scene door transitions, and story beats with a line of dialogue in
/// between. Lives on a persistent bootstrap object (DontDestroyOnLoad).
///
/// Usage:
///   TransitionManager.Instance.DoTransition(new TransitionRequest {
///       sceneName = "HeistScene"
///   });
///
///   TransitionManager.Instance.DoTransition(new TransitionRequest {
///       onBlackScreen = () => { Player.Instance.TeleportTo(spawn); MoveCamera(); }
///   });
///
///   TransitionManager.Instance.DoTransition(new TransitionRequest {
///       sceneName = "InterrogationScene",
///       dialogueLine = "Three hours later, they finally let him talk."
///   });
/// </summary>
public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance { get; private set; }

    [Header("Fade")]
    [SerializeField] private Animator fadeAnimator;
    [SerializeField] private string fadeOutTrigger = "FadeOut";
    [SerializeField] private string fadeInTrigger = "FadeIn";

    [Header("Dialogue (single line only)")]
    [SerializeField] private GameObject dialogueRoot; // panel containing the typer, shown/hidden as a whole
    [SerializeField] private DialogueTyper dialogueTyper;
    // Bound directly here (not read through Player.OnInteractAction) because
    // TransitionManager is a persistent bootstrap object that must keep
    // listening for advance input even when the destination scene has no
    // Player at all (e.g. a player-less cutscene/interrogation scene).
    // Point this at the same interact action Player uses, so the hotkey
    // stays consistent across both.
    [SerializeField] private InputActionReference interactAction;

    /// <summary>True while a transition is in progress.</summary>
    public bool IsTransitioning { get; private set; }

    // Signaled by Animation Events placed on the fade clips - see OnFadeOutComplete / OnFadeInComplete below.
    private UniTaskCompletionSource fadeOutTcs;
    private UniTaskCompletionSource fadeInTcs;

    // Signaled when the player advances the single dialogue line.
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

    /// <summary>
    /// Runs a transition: fade out -> (load scene) -> (onBlackScreen) -> (dialogue) -> fade in -> onComplete.
    /// Fire-and-forget; call sites don't need to await this.
    /// </summary>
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

    /// <summary>
    /// Add an Animation Event on the fade-out clip, at the frame where the
    /// screen is fully black, calling this method.
    /// </summary>
    public void OnFadeOutComplete()
    {
        fadeOutTcs?.TrySetResult();
    }

    /// <summary>
    /// Add an Animation Event on the fade-in clip, at the final frame,
    /// calling this method.
    /// </summary>
    public void OnFadeInComplete()
    {
        fadeInTcs?.TrySetResult();
    }

    private async UniTask PlayDialogueLine(string line)
    {
        dialogueRoot.SetActive(true);
        dialogueAdvanceTcs = new UniTaskCompletionSource();

        dialogueTyper.Play(line);

        await dialogueAdvanceTcs.Task;

        dialogueTyper.Clear();
        dialogueRoot.SetActive(false);
    }

    private void OnAdvanceDialogueInput(InputAction.CallbackContext ctx)
    {
        if (dialogueAdvanceTcs == null)
        {
            return; // no dialogue active, ignore
        }

        if (dialogueTyper.IsTyping)
        {
            // First press: snap to full line instead of advancing.
            dialogueTyper.SkipToEnd();
            return;
        }

        // Second press: actually advance past the line.
        var tcs = dialogueAdvanceTcs;
        dialogueAdvanceTcs = null;
        tcs.TrySetResult();
    }
}