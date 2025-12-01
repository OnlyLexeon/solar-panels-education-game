using UnityEngine;
using System;

[Serializable]
public class PlayerStatsData
{
    //Stats
    public int daysSurvived = 0;
    public float energyProduced = 0;
    public float coinsEarned = 0;
    public float energyConsumed = 0;
    public int blackoutFreeDays = 0;
    public int blackouts = 0;
    public float pollutionProduced = 0;
    public float batteryDegraded = 0;

    //Purchases
    public int panelsUpgraded;
    public int panelsBought;
    public int enginesBought;
    public int batteryUpgrades;
    public int panelLimitUpgrades;

    //Maintanence
    public int panelsRepaired = 0;
    public int panelsCleaned = 0;
    public int wiresFixed = 0;

    //Loses
    public int blackoutLoses;
    public int pollutionLoses;
}

public class PlayerStatsManager : MonoBehaviour
{
    public static PlayerStatsManager Instance;

    public PlayerStatsData data = new PlayerStatsData();

    private const string SAVE_KEY = "PLAYER_STATS_DATA";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadStats();
        }
        else Destroy(gameObject);
    }

    // -------------------- SAVE / LOAD --------------------
    public void SaveStats()
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    public void LoadStats()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            string json = PlayerPrefs.GetString(SAVE_KEY);
            data = JsonUtility.FromJson<PlayerStatsData>(json);
        }
        else
        {
            data = new PlayerStatsData();
            SaveStats();
        }
    }

    public void ResetStats()
    {
        PlayerPrefs.DeleteKey(SAVE_KEY);
        PlayerPrefs.Save();

        data = new PlayerStatsData();

        SaveStats();
    }

    // -------------------- MODIFY STATS --------------------
    //Stats
    public void AddDaysSurvived(int value = 1)
    {
        data.daysSurvived += value;
        SaveStats();
    }
    public void AddEnergy(float value)
    {
        data.energyProduced += value;
        SaveStats();
    }
    public void AddCoins(float value)
    {
        data.coinsEarned += value;
        SaveStats();
    }
    public void AddBlackoutFreeDays(int value = 1)
    {
        data.blackoutFreeDays += value;
        SaveStats();
    }
    public void AddBlackouts(int value = 1)
    {
        data.blackouts += value;
        SaveStats();
    }
    public void AddEnergyConsumed(float value = 1)
    {
        data.energyConsumed += value;
        SaveStats();
    }
    public void AddBatteryDegraded(float value = 1)
    {
        data.batteryDegraded += value;
        SaveStats();
    }
    public void AddPollutionProduced(float value = 1)
    {
        data.pollutionProduced += value;
        SaveStats();
    }

    //Purchased
    public void AddPanelsUpgraded(int value = 1)
    {
        data.panelsUpgraded += value;
        SaveStats();
    }
    public void AddPanelsBought(int value = 1)
    {
        data.panelsBought += value;
        SaveStats();
    }
    public void AddEnginesBought(int value = 1)
    {
        data.enginesBought += value;
        SaveStats();
    }
    public void AddBatteryUpgrade(int value = 1)
    {
        data.batteryUpgrades += value;
        SaveStats();
    }
    public void AddPanelLimitUpgrade(int value = 1)
    {
        data.panelLimitUpgrades += value;
        SaveStats();
    }

    //Maintanence
    public void AddPanelsRepaired(int value = 1)
    {
        data.panelsRepaired += value;
        SaveStats();
    }
    public void AddPanelsCleaned(int value = 1)
    {
        data.panelsCleaned += value;
        SaveStats();
    }
    public void AddWiresFixed(int value = 1)
    {
        data.wiresFixed += value;
        SaveStats();
    }

    //Loses
    public void AddBlackoutLose(int value = 1)
    {
        data.blackoutLoses += value;
        SaveStats();
    }
    public void AddPollutionLose(int value = 1)
    {
        data.pollutionLoses += value;
        SaveStats();
    }
}
