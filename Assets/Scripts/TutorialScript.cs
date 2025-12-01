using System.Collections.Generic;
using UnityEngine;
public class TutorialScript : MonoBehaviour
{
    public static TutorialScript Instance;

    [Header("Tutorial Popups")]
    public GameObject placePanelTip;
    public GameObject clickPanelTip;
    public GameObject shopTip;
    public GameObject coinsTip;
    public GameObject blackoutTip;
    public GameObject weatherTip;
    public GameObject pollutionTip;
    public GameObject batteryTip;
    public GameObject houseTip;
    public GameObject difficultyTip;

    // Track which tips have been shown
    private HashSet<string> shownTips = new HashSet<string>();

    private void Awake()
    {
        if (Instance == null) {Instance = this; DontDestroyOnLoad(this.gameObject); }
        else Destroy(gameObject);

        HideAll();
    }

    public void HideAll()
    {
        placePanelTip?.SetActive(false);
        clickPanelTip?.SetActive(false);
        shopTip?.SetActive(false);
        coinsTip?.SetActive(false);   
        blackoutTip?.SetActive(false);
        weatherTip?.SetActive(false);
        pollutionTip?.SetActive(false);
        batteryTip?.SetActive(false);
        houseTip?.SetActive(false);
        difficultyTip?.SetActive(false);
    }

    private void ShowTip(GameObject tip, string key)
    {
        if (shownTips.Contains(key)) return; // already shown, skip

        HideAll();
        tip?.SetActive(true);
        GameManager.Instance.PauseGame();
        shownTips.Add(key);
    }

    private void HideTip(GameObject tip)
    {
        if (!AnyTipActive() && !GameManager.Instance.isPlacementMode)
            GameManager.Instance.ResumeGame();

        tip?.SetActive(false);
    }

    private bool AnyTipActive()
    {
        return (placePanelTip?.activeSelf ?? false) ||
               (clickPanelTip?.activeSelf ?? false) ||
               (shopTip?.activeSelf ?? false) ||
               (coinsTip?.activeSelf ?? false) ||
               (blackoutTip?.activeSelf ?? false) ||
               (weatherTip?.activeSelf ?? false) ||
               (pollutionTip?.activeSelf ?? false) ||
               (batteryTip?.activeSelf ?? false) ||
               (houseTip?.activeSelf ?? false) ||
               (difficultyTip?.activeSelf ?? false);
    }

    public void ShowPlacePanelTip() => ShowTip(placePanelTip, "PlacePanel");
    public void HidePlacePanelTip() => HideTip(placePanelTip);

    public void ShowClickPanelTip() => ShowTip(clickPanelTip, "ClickPanel");
    public void HideClickPanelTip() => HideTip(clickPanelTip);

    public void ShowshopTip() => ShowTip(shopTip, "shop");
    public void HideshopTip() => HideTip(shopTip);

    public void ShowCoinsTip() => ShowTip(coinsTip, "Coins");
    public void HideCoinsTip() => HideTip(coinsTip);

    public void ShowBlackoutTip() => ShowTip(blackoutTip, "Blackout");
    public void HideBlackoutTip() => HideTip(blackoutTip);

    public void ShowWeatherTip() => ShowTip(weatherTip, "Weather");
    public void HideWeatherTip() => HideTip(weatherTip);

    public void ShowMotorTip() => ShowTip(pollutionTip, "Pollution");
    public void HideMotorTip() => HideTip(pollutionTip);

    public void ShowBatteryTip() => ShowTip(batteryTip, "Battery");
    public void HideBatteryTip() => HideTip(batteryTip);


    public void ShowHouseTip() => ShowTip(houseTip, "House");
    public void HideHouseTip() => HideTip(houseTip);

    public void ShowDifficultyTip() => ShowTip(difficultyTip, "Difficulty");
    public void HideDifficultyTip() => HideTip(difficultyTip);
}
