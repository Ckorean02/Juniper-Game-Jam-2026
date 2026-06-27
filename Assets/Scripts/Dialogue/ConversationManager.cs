using UnityEngine;
using UnityEngine.InputSystem;

public class ConversationManager : MonoBehaviour
{
    public static ConversationManager Instance { get; private set; }

    [SerializeField] private ConversationSO conversation;

    [Header("Speaker Boxes")]
    [SerializeField] private DialogueTyper officerBox;
    [SerializeField] private DialogueTyper playerBox;

    [Header("Choice UI")]
    [SerializeField] private ChoiceCarousel choiceCarousel;

    [Header("Input")]
    [SerializeField] private InputActionReference next;

    [Header("End Conditions")]
    [SerializeField] private LoseMenu loseMenu;
    [SerializeField] private WinMenu winMenu;

    // Sentinel values for nextLineIndex, matching DialogueLine/DialogueChoice convention
    private const int EndLose = -1;
    private const int EndWin = -2;

    private int currentIndex;
    private DialogueTyper activeBox;
    private bool waitingOnChoice;
    private bool isActive;

    private void OnEnable()
    {
        if (next != null) next.action.Enable();
    }

    private void OnDisable()
    {
        if (next != null) next.action.Disable();
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (choiceCarousel == null)
        {
            Debug.LogError($"ChoiceCarousel not found.");
            return;
        }

        officerBox.gameObject.SetActive(false);
        playerBox.gameObject.SetActive(false);

        // REMOVE WHEN BUILDING
      //  BeginConversation();
    }

    private void Update()
    {
        if (!isActive) return;
        if (next == null || !next.action.WasPressedThisFrame()) return;
        if (waitingOnChoice) return; // choices are advanced via button clicks only

        if (activeBox != null && activeBox.IsTyping)
        {
            activeBox.SkipToEnd();

            // If this line has choices, reveal them now that typing is finished
            // rather than waiting for a second press.
            DialogueLine current = conversation.lines[currentIndex];
            if (current.HasChoices)
            {
                ShowChoicesForCurrentLine(current);
            }
        }
        else
        {
            Advance();
        }
    }

    public void BeginConversation()
    {
        isActive = true;
        int resumeIndex = GameFlags.ConversationResumeIndex;
        bool hasResumePoint = resumeIndex >= 0 && conversation.IsValidIndex(resumeIndex);

        currentIndex = hasResumePoint ? resumeIndex : conversation.startLineIndex;
        ShowLine(currentIndex);
    }

    private void Advance()
    {
        DialogueLine current = conversation.lines[currentIndex];

        if (current.HasChoices)
        {
            // Already finished typing (we only reach this branch when not typing),
            // so make sure choices are visible.
            ShowChoicesForCurrentLine(current);
            return;
        }

        if (current.nextLineIndex == EndWin)
        {
            EndConversation(won: true);
            return;
        }

        if (current.nextLineIndex < 0 || !conversation.IsValidIndex(current.nextLineIndex))
        {
            EndConversation(won: false);
            return;
        }

        currentIndex = current.nextLineIndex;
        ShowLine(currentIndex);
    }

    private void ShowLine(int index)
    {
        if (!conversation.IsValidIndex(index))
        {
            Debug.LogError($"ConversationManager: line index {index} is out of range " +
                            $"(conversation has {conversation.lines.Length} lines). Ending conversation.");
            EndConversation(won: false);
            return;
        }

        DialogueLine line = conversation.lines[index];

        if (conversation.IsCorrectCheckpoint(index))
        {
            GameFlags.ConversationResumeIndex = index;
        }

        DialogueTyper speakerBox = line.speaker == Speaker.Officer ? officerBox : playerBox;
        DialogueTyper otherBox = line.speaker == Speaker.Officer ? playerBox : officerBox;

        otherBox.Clear();
        otherBox.gameObject.SetActive(false);

        // choiceCarousel.Hide();
        waitingOnChoice = false;
        activeBox = speakerBox;
        speakerBox.Play(line.text);
    }

    private void ShowChoicesForCurrentLine(DialogueLine current)
    {
        if (waitingOnChoice) return;
        waitingOnChoice = true;
        choiceCarousel.Show(current.choices, OnChoicePicked);
    }

    private void OnChoicePicked(int nextLineIndex)
    {
        waitingOnChoice = false;

        if (nextLineIndex == EndWin)
        {
            EndConversation(won: true);
            return;
        }

        if (nextLineIndex < 0 || !conversation.IsValidIndex(nextLineIndex))
        {
            EndConversation(won: false);
            return;
        }

        currentIndex = nextLineIndex;
        ShowLine(currentIndex);
    }

    private void EndConversation(bool won)
    {
        officerBox.gameObject.SetActive(false);
        playerBox.gameObject.SetActive(false);
        choiceCarousel.Hide();
        activeBox = null;
        gameObject.SetActive(false);
        isActive = false;

        if (won)
        {
            winMenu.Show();
        }
        else
        {
            loseMenu.Show();
        }
    }
}