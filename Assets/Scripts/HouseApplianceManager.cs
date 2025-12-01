using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HouseApplianceManager : MonoBehaviour
{
    public static HouseApplianceManager Instance;

    public TextMeshProUGUI totalPowerText;
    public TextMeshProUGUI currentPowerText;

    public List<HouseAppliance> appliances = new List<HouseAppliance>();

    private float totalPowerUsed = 0f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        foreach (HouseAppliance a in appliances)
        {
            a.toggleButton.onClick.AddListener(() =>
            {
                a.TogglePower();
                RecalculatePower();
            });

            a.UpdateVisual();
        }

        RecalculatePower();
    }

    public void RecalculatePower()
    {
        totalPowerUsed = 0;

        foreach (HouseAppliance a in appliances)
        {
            if (a.isOn)
                totalPowerUsed += a.powerUsageKWh;
        }

        UpdateUI();

        GameManager.Instance.UpdateDischargeRate(totalPowerUsed);
    }

    public void LockAndOnAppliance(HouseAppliance a)
    {
        a.isLocked = true;
        a.ForceOn();
        a.UpdateVisual();
    }

    public void LockFirstNAppliances(int n)
    {
        if (appliances == null || appliances.Count == 0)
            return;

        //tutorial
        TutorialScript.Instance.ShowDifficultyTip();

        int countToLock = Mathf.Clamp(n, 0, appliances.Count);

        for (int i = 0; i < countToLock; i++)
        {
            HouseAppliance a = appliances[i];

            LockAndOnAppliance(a);
        }

        RecalculatePower();
        UpdateUI();
    }


    private void UpdateUI()
    {
        if (totalPowerText != null)
            totalPowerText.text = $"   Total power on: {totalPowerUsed:0.00}kWh";

        if (currentPowerText) currentPowerText.text = $"Power Used: {totalPowerUsed:0.00} kWh";
    }

    public int GetOnCount()
    {
        int count = 0;
        foreach (HouseAppliance a in appliances)
            if (a.isOn) count++;
        return count;
    }

    public float GetTotalPower() => totalPowerUsed;
}
