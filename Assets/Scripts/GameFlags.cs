using UnityEngine;

public static class GameFlags
{
    public static bool interrogationUnlocked;
    public static bool vaultUnlocked;
    public static bool moneyTaken;

    public static void ResetFlags()
    {
        interrogationUnlocked = false;
        vaultUnlocked = false;
        moneyTaken = false;
    }
}
