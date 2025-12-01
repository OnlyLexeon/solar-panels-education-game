using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ShopUI : MonoBehaviour
{
    public Button buyButton, upgradeBattery, cancelPlacementButton, buyEngineButton, buyPanelLimitButton;
    public GameObject SolarPanel, MotorEngine;
    public PanelPlacement placementSystem;
    public TextMeshProUGUI batteryCostText, upgradeEffect;
    private int cost;
    public int costOfPanelUpgrade = 100;

    public static ShopUI instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        buyButton.onClick.AddListener(BuyPanel);
        upgradeBattery.onClick.AddListener(UpgradeBattery);
        buyEngineButton.onClick.AddListener(BuyEngine);
        buyPanelLimitButton.onClick.AddListener(BuyPanelLimit);
    }

    void BuyPanel()
    {
        placementSystem.StartPlacement(SolarPanel);
        TutorialScript.Instance.ShowPlacePanelTip();

        PlayerStatsManager.Instance.AddPanelsBought();
    }

    void BuyEngine()
    {
        placementSystem.StartPlacement(MotorEngine);
        TutorialScript.Instance.ShowMotorTip();

        PlayerStatsManager.Instance.AddEnginesBought();
    }

    void BuyPanelLimit()
    {
        if (GameManager.Instance.economy.SpendCoins(costOfPanelUpgrade))
        {
            AudioManager.Instance.PlaySFX("coin");
            GameManager.Instance.maxPanels += 3;

            PlayerStatsManager.Instance.AddPanelLimitUpgrade();
        }
    }

    public void Pay()
    {
        GameManager.Instance.economy.SpendCoins(GameManager.Instance.solarPanelPrefab.GetUpgradeCost());
        GameManager.Instance.UpdateUI();
    }

    public void UpgradeBattery()
    {
        if (GameManager.Instance.economy.SpendCoins(cost))
        {
            AudioManager.Instance.PlaySFX("coin");
            GameManager.Instance.battery.Upgrade();
            GameManager.Instance.UpdateUI();

            PlayerStatsManager.Instance.AddBatteryUpgrade();
        }
    }
    void Update()
    {
        cost = GameManager.Instance.battery.GetUpgradeCost();
        batteryCostText.text = $"{cost}";
        upgradeEffect.text = $"+{(GameManager.Instance.battery.maxCharge*1.5 - GameManager.Instance.battery.maxCharge):00.00}kWh";

        int coins = GameManager.Instance.economy.coins;

        if (coins < GameManager.Instance.battery.GetUpgradeCost())
            upgradeBattery.interactable = false;
        else
            upgradeBattery.interactable = true;

        if (coins < GameManager.Instance.solarPanelPrefab.GetUpgradeCost() || GameManager.Instance.IsReachedPanelLimit())
            buyButton.interactable = false;
        else
            buyButton.interactable = true;

        if (coins < GameManager.Instance.motorEnginePrefab.cost)
            buyEngineButton.interactable = false;
        else
            buyEngineButton.interactable = true;

        if (coins < costOfPanelUpgrade) buyPanelLimitButton.interactable = false;
        else buyPanelLimitButton.interactable = true;
    }
}
