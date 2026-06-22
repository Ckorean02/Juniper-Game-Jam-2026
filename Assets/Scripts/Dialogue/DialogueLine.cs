using JetBrains.Annotations;
using UnityEngine;

public enum Speaker
{
    Officer,
    Player
}

[System.Serializable]
public class DialogueChoice
{
    [TextArea(1, 3)]
    public string choiceText;

    // Index into ConversationSO.lines. -1 means "end conversation"
    public int nextLineIndex = -1;
} 

[System.Serializable]
public class DialogueLine
{
    public Speaker speaker;

    [TextArea(2, 5)]
    public string text;

    // Used when this line just auto-advances to one specific next line
    // -1 means "end conversation"
    public int nextLineIndex = -1;

    // If non-empty, ConversationManager shows these as player-pickable
    // options instead of auto-advancing via nextLineIndex
    public DialogueChoice[] choices;

    public bool HasChoices => choices != null && choices.Length > 0;
}
