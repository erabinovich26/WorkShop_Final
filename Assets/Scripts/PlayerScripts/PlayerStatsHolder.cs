using UnityEngine;

public static class PlayerStatsHolder
{
    // player stats 
    public static int _maxHealth = 300;
    public static int maxHealth
    {
        get => _maxHealth;
        set
        {
            Debug.Log("maxHealth set to " + value + "\n" + System.Environment.StackTrace);
            _maxHealth = value;
        }
    }
    public static int currentHealth = 300;
    public static int roomsCleared;
    public static int maxDashes;

    // reward stats
    public static int nextReward;
}
