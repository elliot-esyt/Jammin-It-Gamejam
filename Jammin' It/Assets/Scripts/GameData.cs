using UnityEngine.InputSystem;

public static class GameData
{
    // handles all the data, it stays between scenes but isnt saved when the game closes
    public static int coins;
    public static int bestStreak;
    public static int bestRun;
    public static float bestAccuracy; 
    public static float audioOffset;
    // volume, can be changed in settings ui 
    public static float masterVolume = 1f;
    public static float sfxVolume = 1f;
    public static float musicVolume = 1f;
    // keystrokes, can be changed in settings ui
    public static Key[] laneKeys = { Key.D, Key.F, Key.J, Key.K }; // d,f,j,k default controls 
}
