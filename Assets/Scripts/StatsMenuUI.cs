using UnityEngine;
using TMPro;

public class StatsMenuUI : MonoBehaviour
{
    //Stats
    public TextMeshProUGUI daysSurvivedText;
    public TextMeshProUGUI energyProducedText;
    public TextMeshProUGUI coinsEarnedText;
    public TextMeshProUGUI energyConsumedText;
    public TextMeshProUGUI blackoutFreeText;
    public TextMeshProUGUI totalBlackoutsText;
    public TextMeshProUGUI pollutionProduced;
    public TextMeshProUGUI batteryDegradedText;

    //Purchases
    public TextMeshProUGUI panelsUpgraded;
    public TextMeshProUGUI panelsBoughtText;
    public TextMeshProUGUI enginesBoughtText;
    public TextMeshProUGUI batteryUpgradesText;
    public TextMeshProUGUI panelLimitUpgradesText;

    //Maintanence
    public TextMeshProUGUI panelsRepairedText;
    public TextMeshProUGUI panelsCleanedText;
    public TextMeshProUGUI wiresFixedText;

    //Loses
    public TextMeshProUGUI blackoutLosesText;
    public TextMeshProUGUI pollutionLosesText;

    private void OnEnable()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        var data = PlayerStatsManager.Instance.data;

        daysSurvivedText.text = $"Days Survived:\t\t{data.daysSurvived} days";
        energyProducedText.text = $"Energy Produced:\t{data.energyProduced:0.00} kWh produced";
        coinsEarnedText.text = $"Coins Earned:\t\t{data.coinsEarned:0.00} $";
        energyConsumedText.text = $"Energy Consumed:\t{data.energyConsumed:0.00} kWh used";
        blackoutFreeText.text = $"Blackout-Free Days:\t{data.blackoutFreeDays} days";
        totalBlackoutsText.text = $"Blackouts Occured:\t{data.blackouts} blackouts";
        pollutionProduced.text = $"Pollution Produced:\t{data.pollutionProduced} kg";
        batteryDegradedText.text = $"Battery Degraded:\t{data.batteryDegraded} kW";

        panelsUpgraded.text = $"Panels Upgraded:\t{data.panelsUpgraded} times";
        panelsBoughtText.text = $"Panels Bought:\t\t{data.panelsBought} units";
        enginesBoughtText.text = $"Engines Bought:\t\t{data.enginesBought} units";
        batteryUpgradesText.text = $"Battery Upgrades:\t{data.batteryUpgrades} times";
        panelLimitUpgradesText.text = $"Panel Limit Upgrades:\t{data.panelLimitUpgrades} times";

        panelsRepairedText.text = $"Panels Repaired:\t {data.panelsRepaired} repaired";
        panelsCleanedText.text = $"Panels Cleaned:\t {data.panelsCleaned} cleaned";
        wiresFixedText.text = $"Wires Fixed:\t {data.wiresFixed} fixed";

        blackoutLosesText.text = $"Blackout Loses:\t{data.blackoutLoses} loses";
        pollutionLosesText.text = $"Pollution Loses:\t{data.pollutionLoses} loses";
    }
}
