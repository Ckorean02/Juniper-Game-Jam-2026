using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(menuName = "Dialogue/Conversation")]
public class ConversationSO : ScriptableObject
{
    public DialogueLine[] lines;

    // Index of the starting line
    public int startLineIndex = 0;

    public bool IsValidIndex(int i) => i >= 0 && i < lines.Length;
}
