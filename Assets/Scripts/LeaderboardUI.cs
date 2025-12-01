using UnityEngine;
using TMPro;

public class LeaderboardUI : MonoBehaviour
{
    public TextMeshProUGUI leaderboardText;
    void OnEnable()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {

        int rank = 1;
        foreach (var entry in LeaderboardManager.Instance.leaderboard)
        {
            leaderboardText.text += $"{rank}. {entry.playerName} - {entry.daysSurvived} Days, {entry.coinsEarned} Coins\n";
            rank++;
        }
    }
}
