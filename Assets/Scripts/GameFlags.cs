using System;
using UnityEngine;

public static class GameFlags
{
    public static event Action<int> OnConversationResumeIndexChanged;

    public static bool interrogationUnlocked;
    public static bool vaultUnlocked;
    public static bool moneyTaken;
    public static bool gameWon;

    private static int conversationResumeIndex = -1;
    public static int ConversationResumeIndex
    {
        get => conversationResumeIndex;
        set
        {
            if (conversationResumeIndex == value) return;
            conversationResumeIndex = value;
            OnConversationResumeIndexChanged?.Invoke(value);
        }
    }

    public static void ResetFlags()
    {
        interrogationUnlocked = false;
        vaultUnlocked = false;
        moneyTaken = false;
        gameWon = false;
        ConversationResumeIndex = -1;
    }
}
