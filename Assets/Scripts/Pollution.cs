using UnityEngine;

public class Pollution : MonoBehaviour
{
    public float maxValue = 100f;
    public float currentValue = 0f; //0 - clean, 100 - bad

    public float cleanPerSecond = 0.5f;

    void Start()
    {
        currentValue = 0; // Start fully charged
    }

    public void IncreasePollution(float amount)
    {
        currentValue += amount;

        PlayerStatsManager.Instance.AddPollutionProduced(amount);
    }

    public void DecreasePollution()
    {
        currentValue -= cleanPerSecond * Time.deltaTime;
        currentValue = Mathf.Max(currentValue, 0f);
    }
}
