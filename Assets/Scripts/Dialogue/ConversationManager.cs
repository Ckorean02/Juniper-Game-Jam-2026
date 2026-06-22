using UnityEngine;
using UnityEngine.InputSystem;

public class ConversationManager : MonoBehaviour
{
    [SerializeField] private ConversationSO conversation;

    [Header("Speaker Boxes")]
    [SerializeField] private DialogueTyper officerBox;
    [SerializeField] private DialogueTyper playerBox;

    [Header("Choice UI")]
    [SerializeField] private MonoBehaviour choicePresenterBehaviour; // must implement IChoicePresenter (ChoiceUI or ChoiceCarousel)
    private IChoicePresenter choiceUI;

    [Header("Input")]
    [SerializeField] private InputActionReference next;

    private int currentIndex;
    private DialogueTyper activeBox;
    private bool waitingOnChoice;

    private void OnEnable()
    {
        if (next != null) next.action.Enable();
    }

    private void OnDisable()
    {
        if (next != null) next.action.Disable();
    }

    private void Start()
    {
        InputManager.Instance.EnableUI();

        choiceUI = choicePresenterBehaviour as IChoicePresenter;
        if (choiceUI == null)
        {
            Debug.LogError($"ConversationManager: {choicePresenterBehaviour.name} does not implement IChoicePresenter.");
            return;
        }

        officerBox.gameObject.SetActive(false);
        playerBox.gameObject.SetActive(false);
        choiceUI.Hide();

        BeginConversation(conversation);
    }

    private void Update()
    {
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

    public void BeginConversation(ConversationSO newConversation)
    {
        conversation = newConversation;
        currentIndex = conversation.startLineIndex;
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

        if (current.nextLineIndex < 0 || !conversation.IsValidIndex(current.nextLineIndex))
        {
            EndConversation();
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
            EndConversation();
            return;
        }

        DialogueLine line = conversation.lines[index];
        DialogueTyper speakerBox = line.speaker == Speaker.Officer ? officerBox : playerBox;
        DialogueTyper otherBox = line.speaker == Speaker.Officer ? playerBox : officerBox;

        otherBox.Clear();
        otherBox.gameObject.SetActive(false);

        choiceUI.Hide();
        waitingOnChoice = false;
        activeBox = speakerBox;
        speakerBox.Play(line.text);
    }

    private void ShowChoicesForCurrentLine(DialogueLine current)
    {
        if (waitingOnChoice) return;
        waitingOnChoice = true;
        choiceUI.Show(current.choices, OnChoicePicked);
    }

    private void OnChoicePicked(int nextLineIndex)
    {
        waitingOnChoice = false;

        if (nextLineIndex < 0 || !conversation.IsValidIndex(nextLineIndex))
        {
            EndConversation();
            return;
        }

        currentIndex = nextLineIndex;
        ShowLine(currentIndex);
    }

    private void EndConversation()
    {
        officerBox.gameObject.SetActive(false);
        playerBox.gameObject.SetActive(false);
        choiceUI.Hide();
        activeBox = null;
        gameObject.SetActive(false);
    }
}