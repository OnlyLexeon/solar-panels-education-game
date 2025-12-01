using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class HouseAppliance
{
    public string applianceName;
    public float powerUsageKWh = 0.5f;
    public bool isOn = false;

    public bool isLocked = false;

    public Button toggleButton;
    public Image statusIcon;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI powerText;
    public Image lockIcon;

    public Color onColor = Color.green;
    public Color offColor = Color.red;

    public void TogglePower()
    {
        if (isLocked) return;

        isOn = !isOn;
        UpdateVisual();
    }

    public void ForceOn()
    {
        isOn = true;
        UpdateVisual();
    }

    public void UpdateVisual()
    {
        if (statusIcon != null)
            statusIcon.color = isOn ? onColor : offColor;

        if (statusText != null) statusText.text = isOn ? "On" : "Off";

        if (powerText != null)
            powerText.text = $"{powerUsageKWh:0.0}" + "kWh";

        if (lockIcon != null)
            lockIcon.gameObject.SetActive(isLocked);
        if (toggleButton != null)
            toggleButton.interactable = !isLocked;
    }
}
