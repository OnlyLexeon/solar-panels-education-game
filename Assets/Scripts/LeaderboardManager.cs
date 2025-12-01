using UnityEngine;
using System.Collections.Generic;   
public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;
    public List<LeaderboardEntry> leaderboard = new List<LeaderboardEntry>();
    private const string SaveKey = "LeaderboardData";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadLeaderboard();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void OnApplicationQuit()
    {
        SaveLeaderboard(); // Ensure data is saved when the app quits
    }
    public void SaveLeaderboard()
    {
        string json = JsonUtility.ToJson(new LeaderboardWrapper(leaderboard));
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }
    public void AddEntry(string name, int days, int coins)
    {
        LeaderboardEntry newEntry = new LeaderboardEntry(name, days, coins);
        leaderboard.Add(newEntry);

        // Sort by days survived (you can change to coins or energy)
        leaderboard.Sort((a, b) => b.daysSurvived.CompareTo(a.daysSurvived));

        // Keep top 10
        if (leaderboard.Count > 10)
            leaderboard.RemoveAt(leaderboard.Count - 1);

        SaveLeaderboard();
    }
    public void LoadLeaderboard()
    {
        leaderboard.Clear();
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            LeaderboardWrapper wrapper = JsonUtility.FromJson<LeaderboardWrapper>(json);
            if (wrapper != null && wrapper.list != null)
            {
                leaderboard = wrapper.list;
            }
            else
            {
                leaderboard = new List<LeaderboardEntry>();
            }
        }
    }
}

[System.Serializable]
public class LeaderboardWrapper
{
    public List<LeaderboardEntry> list;
    public LeaderboardWrapper(List<LeaderboardEntry> list) { this.list = list; }
}