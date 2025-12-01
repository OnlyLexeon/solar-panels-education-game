using UnityEngine;

public class LeaderboardEntry
{
    public string playerName;
    public int daysSurvived;
    public int coinsEarned;

    public LeaderboardEntry(string name, int days, int coins)
    {
        playerName = name;
        daysSurvived = days;
        coinsEarned = coins;
    }
}
