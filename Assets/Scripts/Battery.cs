using UnityEngine;

public class Battery : MonoBehaviour
{
    public float maxBaseCharge = 100f;
    public float maxCharge = 100f;
    public float currentCharge = 0f;
    public float dischargeRate = 0f; // Energy used per second
    public int batteryLevel = 0;
    int cost = 100;
    void Start()
    {
        maxCharge = maxBaseCharge;
        currentCharge = maxCharge; // Start fully charged
        batteryLevel = 0;
    }

    public float Charge(float amount) // Returns excess energy if overcharged
    {
        currentCharge += amount;
        PlayerStatsManager.Instance.AddEnergy(amount);

        if (currentCharge > maxCharge)
        {
            float excess = currentCharge - maxCharge;
            currentCharge = maxCharge;
            return excess; // Sell excess
        }
        return 0f;
    }

    public void Discharge()
    {
        float amount = dischargeRate * Time.deltaTime;
        currentCharge -= amount;
        currentCharge = Mathf.Max(currentCharge, 0f);

        PlayerStatsManager.Instance.AddEnergyConsumed(amount);
    }

    public void Upgrade()
    {
        maxBaseCharge *= 1.5f;
        maxCharge *= 1.5f; // Increase capacity
        batteryLevel++;
    }

    public void SetStartBattery(float amount)
    {
        maxBaseCharge = amount;
        maxCharge = amount;
        currentCharge = amount;
    }

    public void DegradeBattery(int amount)
    {
        maxCharge = maxBaseCharge - amount;

        PlayerStatsManager.Instance.AddBatteryDegraded(amount);
    }

    public int GetUpgradeCost() { return cost * (int)Mathf.Pow(2, batteryLevel); }

}
