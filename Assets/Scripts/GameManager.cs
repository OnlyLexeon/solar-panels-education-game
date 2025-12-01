using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework.Interfaces;
using static UnityEditor.Rendering.CameraUI;

[System.Serializable]
public class SaveData
{
    //basic
    public int currentMap;
    public int coins;
    public float batteryCurrent;
    public float batteryMax;
    public float pollution;
    public int daysSurvived;
    public Difficulty difficulty;
    public int blackoutFreeDays;
    public int blackouts;

    //Game Time
    public float gameTime;
    public float dayTimer;

    //weather
    public List<int> forecastSlots = new List<int>();
    public int currentWeatherSlot;
    public float nextWeatherChangeTime;
    public WeatherState currentWeather;

    //appliances
    public List<bool> appliancesOn = new List<bool>();
    public List<bool> appliancesLocked = new List<bool>();

    //panels + motor
    public int currentPanelCount;
    public List<SolarPanelSave> solarPanels = new List<SolarPanelSave>();
    public List<MotorEngineSave> motorEngines = new List<MotorEngineSave>();
}

[System.Serializable]
public class SolarPanelSave
{
    public float posX;
    public float posY;
    public float posZ;

    public int level;
    public int maintenance;
}

[System.Serializable]
public class MotorEngineSave
{
    public float posX;
    public float posY;
    public float posZ;

    public bool isRunning;
    public float runningTimer;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public SolarPanel solarPanelPrefab;
    public MotorEngine motorEnginePrefab;
    public Grid grid; //Grid component for placement

    public Battery battery;
    public Pollution pollution;
    public Economy economy;
    public WeatherSimulation weather;

    public TextMeshProUGUI timeText, coinText, resultsText, gameOvertext, DayText, BatteryText, PollutionText, energyProducedText;

    public Image batteryImage, pollutionImage;
    public Sprite batteryEmpty, batteryQuarter, batteryHalf, batteryThreeQuarters, batteryFull;
    public Sprite pollutionEmpty, pollutionQuarter, pollutionHalf, pollutionThreeQuarters, pollutionFull;

    public Image[] forecastIcons; // Array for forecast bar

    public GameObject warningPanel, warningCarbon,dailyResult,gameOver; // For low battery warning

    //Grid tracking
    public Vector2Int gridSize = new Vector2Int(3, 3);
    public bool isPlacementMode = false;
    public float gameTime = 0f; // Simulated time in seconds (1 day = 60 seconds for fast sim)
    public int blackoutFreeDays = 0; // <-- new tracker

    //Solar Panel Placement Limit
    public int maxPanels = 9;
    public int currentPanelCount = 0;
    public TextMeshProUGUI limitText;

    private int currentMapNumber;
    public Difficulty difficulty;
    private bool blackoutOccurredToday = false;
    private float dayTimer = 0f;
    private float dayLength = 60f;
    private bool isGameOver = false;
    private float totalEnergyProduced = 0f;
    private int blackouts = 0;
    private int daysSurvived = 0;
    private float dailyEnergyProduced;
    private int coinsAtStartOfDay;
    private float carbonWarningTimer = 0f;

    //prevent opening solar panel panel when click through ui
    public GameObject shopUI;
    public bool isShopOpen = false;

    public GameObject homeUI;
    public bool isHomeOpen = false;

    private int starterCoins;
    private float starterBattery;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void StartDay(int starterCoins, float maxBattery, Difficulty _difficulty) //called by scene loader
    {
        //load map
        currentMapNumber = RandomTile.instance.SpawnMap();

        difficulty = _difficulty;
        economy.coins = starterCoins;
        battery.SetStartBattery(maxBattery);

        //save settings just in case player restarts at pause
        this.starterCoins = starterCoins;
        starterBattery = maxBattery;

        UpdateUI();
        HouseApplianceManager.Instance.RecalculatePower();
        StartCoroutine(GameLoop());
    }

    public void StartDayContinueGame(SaveData data)
    {
        currentMapNumber = data.currentMap;
        RandomTile.instance.SpawnMap(currentMapNumber);

        //restore basic stats
        economy.coins = data.coins;
        battery.maxCharge = data.batteryMax;
        battery.currentCharge = data.batteryCurrent;
        pollution.currentValue = data.pollution;
        daysSurvived = data.daysSurvived;
        difficulty = data.difficulty;
        blackoutFreeDays = data.blackoutFreeDays;
        blackouts = data.blackouts;
        gameTime = data.gameTime;
        dayTimer = data.dayTimer;

        //restore weather
        weather.currentSlot = data.currentWeatherSlot;
        weather.nextChangeTime = data.nextWeatherChangeTime;
        weather.currentWeather = data.currentWeather;

        //restore forecast
        weather.forecast.Clear();
        foreach (var s in data.forecastSlots)
        {
            weather.forecast.Add((WeatherState)s);
        }

        weather.ActiveCurrentWeather();

        //restore appliances settings
        for (int i = 0; i < HouseApplianceManager.Instance.appliances.Count; i++)
        {
            HouseAppliance a = HouseApplianceManager.Instance.appliances[i];

            a.isOn = data.appliancesOn[i];
            a.isLocked = data.appliancesLocked[i];
            a.UpdateVisual();
        }
        HouseApplianceManager.Instance.RecalculatePower();

        //destroy current solar panel and engines
        foreach (SolarPanel sp in Object.FindObjectsByType<SolarPanel>(FindObjectsSortMode.None))
            Destroy(sp.gameObject);

        foreach (MotorEngine me in Object.FindObjectsByType<MotorEngine>(FindObjectsSortMode.None))
            Destroy(me.gameObject);

        //restore panel
        foreach (SolarPanelSave save in data.solarPanels)
        {
            SolarPanel sp = Instantiate(solarPanelPrefab);
            sp.transform.position = new Vector3(save.posX, save.posY, save.posZ);

            sp.panelLevel = (PanelLevel)save.level;
            sp.maintanenceNeeded = (MaintanenceNeeded)save.maintenance;
            sp.UpdateUI();
        }

        //restore moto
        foreach (MotorEngineSave save in data.motorEngines)
        {
            MotorEngine me = Instantiate(motorEnginePrefab);
            me.transform.position = new Vector3(save.posX, save.posY, save.posZ);

            me.isRunning = save.isRunning;
            me.SetRunningTimer(save.runningTimer);
        }

        UpdateUI();
        StartCoroutine(GameLoop());
    }

    private void Update()
    {
        isShopOpen = shopUI.activeSelf;
        isHomeOpen = homeUI.activeSelf;
    }

    void StartNewDay() //called every end of day
    {
        coinsAtStartOfDay = economy.coins;
        dailyEnergyProduced = 0f;

        SolarPanelMaintanence(); //break a couple of solar panels
    }

    IEnumerator GameLoop()
    {
        while (!isGameOver)
        {
            gameTime += Time.deltaTime;
            dayTimer += Time.deltaTime;
            weather.UpdateWeather(gameTime);

            foreach (SolarPanel panel in Object.FindObjectsByType<SolarPanel>(FindObjectsSortMode.None))
            {
                panel.UpdateUI();
            }

            ProduceEnergy();
            ProduceCarbon();

            battery.Discharge(); //discharge depending on discharge rate (increases daily)
            pollution.DecreasePollution(); //0.5 per second

            CheckBlackout();
            CheckPollution();

            // Replace the time calculation and formatting block with this:
            float timeOfDay = (dayTimer / dayLength) * 24f;
            int hour = Mathf.FloorToInt(timeOfDay);
            int minute = Mathf.FloorToInt((timeOfDay - hour) * 60f);
            string period = hour < 12 ? "AM" : "PM";
            int displayHour = hour % 12;
            if (displayHour == 0) displayHour = 12;
            if (hour == 0)
            {
                displayHour = 0;
                period = "AM";
            }
            timeText.text = $"{displayHour}:{minute:00} {period}";

            if (dayTimer >= dayLength)
            {
                daysSurvived++;
                EndOfDay();
                dayTimer = 0f; // reset for next day
            }

            UpdateUI();
            yield return null;
        }
    }

    void SolarPanelMaintanence()
    {
        SolarPanel[] panels = Object.FindObjectsByType<SolarPanel>(FindObjectsSortMode.None);

        if (panels.Length == 0) return;

        //break 33% of all panels
        int amountToBreak = Mathf.FloorToInt(panels.Length / 3f);
        if (amountToBreak <= 0) return;

        //shuffle
        List<SolarPanel> panelList = new List<SolarPanel>(panels);
        for (int i = 0; i < panelList.Count; i++)
        {
            SolarPanel temp = panelList[i];
            int randomIndex = Random.Range(i, panelList.Count);
            panelList[i] = panelList[randomIndex];
            panelList[randomIndex] = temp;
        }

        //break
        for (int i = 0; i < amountToBreak; i++)
        {
            var panel = panelList[i];
            panel.UnderMaintanence();
        }
    }

    void ProduceEnergy()
    {
        float output = 0f;

        foreach (SolarPanel panel in Object.FindObjectsByType<SolarPanel>(FindObjectsSortMode.None))
        {
            if (panel.gameObject.activeSelf && panel.maintanenceNeeded == MaintanenceNeeded.None) output += panel.GetOutput(weather.currentWeather);
        }
        foreach (MotorEngine engine in FindObjectsByType<MotorEngine>(FindObjectsSortMode.None))
        {
            if (engine.isRunning) output += engine.energyOutput;
        }

        float producedEnergy = output * Time.deltaTime;
        float excess = battery.Charge(producedEnergy);
        totalEnergyProduced += producedEnergy * Time.deltaTime;
        dailyEnergyProduced += producedEnergy;

        //ui
        energyProducedText.text = $"Energy Produced: {output:0.00} kWh";

        if (excess > 0.0)
        {
            economy.SellEnergy(excess);
            PlayerStatsManager.Instance.AddCoins(excess);
        }
    }

    void ProduceCarbon()
    {
        float carbon = 0f;

        foreach(MotorEngine engine in FindObjectsByType<MotorEngine>(FindObjectsSortMode.None))
        {
            if (engine.isRunning) carbon += engine.carbonOutput;
        }

        float producedCarbon = carbon * Time.deltaTime;
        pollution.IncreasePollution(producedCarbon);
    }

    void CheckBlackout()
    {
        if (battery.currentCharge <= 0f)
        {
            if (blackoutOccurredToday == false)
            {
                blackouts++;
                PlayerStatsManager.Instance.AddBlackouts();
            }
            blackoutOccurredToday = true;
            warningPanel.SetActive(true);
            if (blackouts >= 3)
            {
                PlayerStatsManager.Instance.AddBlackoutLose();
                GameOver();
            }
        }
        else if (battery.currentCharge < battery.maxCharge * 0.2f)
        {
            warningPanel.SetActive(true); // Show low battery warning
            TutorialScript.Instance.ShowBlackoutTip();
        }
        else
        {
            warningPanel.SetActive(false);
            blackouts = 0; // Reset if battery has charge
        }
    }

    void CheckPollution()
    {
        if (pollution.currentValue < 70)
        {
            warningCarbon.SetActive(false);
        }
        else if (pollution.currentValue >= 70 && pollution.currentValue < 80)
        {
            warningCarbon.SetActive(true);
        }
        else if (pollution.currentValue >= 80 && pollution.currentValue < 100) //start flashing
        {
            carbonWarningTimer -= Time.deltaTime;

            if (carbonWarningTimer <= 0)
            {
                warningCarbon.SetActive(!warningCarbon.activeSelf);

                if (pollution.currentValue < 90) carbonWarningTimer = 0.3f; //flash every 0.3s
                else carbonWarningTimer = 0.1f;
            }
        }
        else if (pollution.currentValue >= 100)
        {
            PlayerStatsManager.Instance.AddPollutionLose();
            GameOver();
        }
    }
    
    int CheckBattery()
    {
        if (daysSurvived >= 3)
        {
            int batteryAmountToDegrade = daysSurvived * 2;
            //show tip
            TutorialScript.Instance.ShowBatteryTip();
            battery.DegradeBattery(batteryAmountToDegrade);

            return batteryAmountToDegrade;
        }

        return 0;
    }

    public void CheckDifficultyLockAppliances()
    {
        int appliancesCount = HouseApplianceManager.Instance.appliances.Count;
        int appliancesToLock = 0;

        switch (difficulty)
        {
            case Difficulty.peaceful:
                appliancesToLock = 0;
                break;

            case Difficulty.easy:
                appliancesToLock = Mathf.FloorToInt(daysSurvived / 3f);
                break;

            case Difficulty.normal:
                appliancesToLock = Mathf.FloorToInt(daysSurvived / 2f);
                break;

            case Difficulty.hard:
                appliancesToLock = daysSurvived; // 1 per day
                break;
        }
        appliancesToLock = Mathf.Min(appliancesToLock, appliancesCount);

        HouseApplianceManager.Instance.LockFirstNAppliances(appliancesToLock);
    }

    public bool IsReachedPanelLimit()
    {
        int totalPanels = 0;

        foreach (SolarPanel panel in Object.FindObjectsByType<SolarPanel>(FindObjectsSortMode.None))
        {
            totalPanels++;
        }

        currentPanelCount = totalPanels;

        return totalPanels >= maxPanels;
    }

    void EndOfDay()
    {
        SaveGame();

        CheckDifficultyLockAppliances();

        int degraded = CheckBattery();
        int dailyReward = GetFibonacci(daysSurvived);
        economy.coins += dailyReward;

        PauseGame();
        int coinsEarnedToday = economy.coins - coinsAtStartOfDay;
        if (!blackoutOccurredToday)
        {
            blackoutFreeDays++;
            PlayerStatsManager.Instance.AddBlackoutFreeDays();
        }
            
        blackoutOccurredToday = false;
        resultsText.text =
            $"Day {daysSurvived} Summary:\n" +
            $"Produced {dailyEnergyProduced:0.1} kWh\n" +
            $"Earned {coinsEarnedToday} coins\n" +
            $"Blackouts today: {(blackoutOccurredToday ? 1 : 0)}\n" +
            $"Total Battery Degraded: {degraded}kWh";
        dailyEnergyProduced = 0f;
        dailyResult.SetActive(true);

        PlayerStatsManager.Instance.AddDaysSurvived();

        StartNewDay();
    }
    int GetFibonacci(int n)
    {
        if (n <= 1) return 10; // Day 1 or below → 10 coins
        if (n == 2) return 15; // Day 2 → 15 coins (arbitrary next step, adjustable)
        int a = 10, b = 15, c = 0;
        for (int i = 3; i <= n; i++)
        {
            c = a + b;
            a = b;
            b = c;
        }
        return b;
    }
    void GameOver()
    {
        isGameOver = true;

        gameOvertext.text = 
            $"Survived {daysSurvived} days\n" +
            $"Total Energy Produced: {totalEnergyProduced:0.1} kWh\n" +
            $"Total Coins Earned: {economy.coins}\n"+
            $"Blackout-Free Days: {blackoutFreeDays}";
        gameOver.SetActive(true);

        //LeaderboardManager.Instance.AddEntry("Player1", daysSurvived, economy.coins);

    }

    public void UpdateUI()
    {
        coinText.text = $"{economy.coins}";
        DayText.text = $"Day {daysSurvived+1}";
        BatteryText.text = $" {((int)battery.currentCharge)}/{((int)battery.maxCharge)}kwh ";

        float percentage = battery.currentCharge / battery.maxCharge;
        if (batteryImage != null)
        {
            if (percentage <= 0.2f) batteryImage.sprite = batteryEmpty;
            else if (percentage <= 0.4f) batteryImage.sprite = batteryQuarter;
            else if (percentage <= 0.6f) batteryImage.sprite = batteryHalf;
            else if (percentage <= 0.8f) batteryImage.sprite = batteryThreeQuarters;
            else batteryImage.sprite = batteryFull;
        }

        PollutionText.text = $" {(int)pollution.currentValue}% ";
        float carbonPercentage = pollution.currentValue / pollution.maxValue;
        if (pollutionImage != null)
        {
            if (carbonPercentage <= 0.2f) pollutionImage.sprite = pollutionEmpty;
            else if (carbonPercentage <= 0.4f) pollutionImage.sprite = pollutionQuarter;
            else if (carbonPercentage <= 0.6f) pollutionImage.sprite = pollutionHalf;
            else if (carbonPercentage <= 0.8f) pollutionImage.sprite = pollutionThreeQuarters;
            else pollutionImage.sprite = pollutionFull;
        }

        // Update forecast icons
        for (int i = 0; i < forecastIcons.Length; i++)
        {
            if (i < weather.forecast.Count)
                forecastIcons[i].sprite = GetWeatherSprite(weather.forecast[i]);
        }

        //panel limit
        limitText.text = $" {currentPanelCount}/{maxPanels}";
    }

    public Sprite sunSprite, cloudSprite, rainSprite, nightSprite;
    Sprite GetWeatherSprite(WeatherState state)
    {
        return state switch
        {
            WeatherState.Sun => sunSprite,
            WeatherState.Cloud => cloudSprite,
            WeatherState.Rain => rainSprite,
            WeatherState.Night => nightSprite,
            _ => null,
        };
    }

    public void UpdateDischargeRate(float amount)
    {
        battery.dischargeRate = amount;
    }

    // Menu buttons
    public void PauseGame() { Time.timeScale = 0f; }
    public void ResumeGame() { Time.timeScale = 1f; }
    public void BackToMainMenu() {
        SaveGame();

        SceneManager.LoadScene("main menu"); 
    }
    public void RestartGame() {
        SaveGame();
        SceneLoader.Instance.LoadSavedGameScene();
    }
    public void Quit() { Application.Quit(); }

    //SAVING DATA
    public void OnClick_SaveButton()
    {
        SaveGame();
    }
    public void SaveGame()
    {
        SaveData data = new SaveData();

        data.currentMap = currentMapNumber;

        //BASIC STATS
        data.coins = economy.coins;
        data.batteryCurrent = battery.currentCharge;
        data.batteryMax = battery.maxCharge;
        data.pollution = pollution.currentValue;
        data.daysSurvived = daysSurvived;
        data.difficulty = difficulty;
        data.blackoutFreeDays = blackoutFreeDays;
        data.blackouts = blackouts;
        data.gameTime = gameTime;
        data.dayTimer = dayTimer;

        //save weather
        data.currentWeatherSlot = weather.currentSlot;
        data.nextWeatherChangeTime = weather.nextChangeTime;
        data.currentWeather = weather.currentWeather;

        //save forecast list
        data.forecastSlots.Clear();
        foreach (var state in weather.forecast)
        {
            data.forecastSlots.Add((int)state);
        }

        //APPLIANCES
        foreach (HouseAppliance a in HouseApplianceManager.Instance.appliances)
        {
            data.appliancesOn.Add(a.isOn);
            data.appliancesLocked.Add(a.isLocked);
        }

        //Solar panels
        SolarPanel[] panels = Object.FindObjectsByType<SolarPanel>(FindObjectsSortMode.None);
        foreach (SolarPanel sp in panels)
        {
            SolarPanelSave save = new SolarPanelSave();

            save.posX = sp.transform.position.x;
            save.posY = sp.transform.position.y;
            save.posZ = sp.transform.position.z;

            save.level = (int)sp.panelLevel;
            save.maintenance = (int)sp.maintanenceNeeded;

            data.solarPanels.Add(save);
        }
        //motor
        MotorEngine[] engines = Object.FindObjectsByType<MotorEngine>(FindObjectsSortMode.None);
        foreach (MotorEngine me in engines)
        {
            MotorEngineSave save = new MotorEngineSave();

            save.posX = me.transform.position.x;
            save.posY = me.transform.position.y;
            save.posZ = me.transform.position.z;

            save.isRunning = me.isRunning;
            save.runningTimer = me.GetRunningTimer();

            data.motorEngines.Add(save);
        }

        //SAVE TO JSON FILE!!!!
        string json = JsonUtility.ToJson(data, true);
        string path = Application.persistentDataPath + "/savegame.json";
        System.IO.File.WriteAllText(path, json);

        Debug.Log("Game Saved to: " + path);
    }
}
