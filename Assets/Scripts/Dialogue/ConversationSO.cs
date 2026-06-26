using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Conversation")]
public class ConversationSO : ScriptableObject
{
    public DialogueLine[] lines;

    // Index of the starting line
    public int startLineIndex = 0;

    // Save points
    public int[] correctLineIndices;

    public bool IsValidIndex(int i) => i >= 0 && i < lines.Length;
    public bool IsCorrectCheckpoint(int i)
    {
        if (correctLineIndices == null) return false;
        for (int n = 0; n < correctLineIndices.Length; n++)
        {
            if (correctLineIndices[n] == i) return true;
        }
        return false;
    }
}
