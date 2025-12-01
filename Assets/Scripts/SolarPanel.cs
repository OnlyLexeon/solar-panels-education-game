using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.EventSystems;

public enum PanelLevel { lv1, lv2, lv3, lv4 }
public enum MaintanenceNeeded
{
    None,
    Repair,
    Wires,
    Clean,
}

public class SolarPanel : MonoBehaviour
{
    public PanelLevel panelLevel = PanelLevel.lv1;
    public MaintanenceNeeded maintanenceNeeded = MaintanenceNeeded.None;
    public TextMeshProUGUI levelText,outputText,costText;
    public GameObject panel;
    public float baseOutput = 1.0f;
    public float efficiency = 1.0f;
    public int cost = 50;

    [Header("Maintanence stuff")]
    public SpriteRenderer sprite;
    public Sprite repairSprite, wireSprite, cleanSprite, normalSprite;
    public GameObject electricParticles;
    public Transform cleanIcon, repairIcon, wireIcon;
    public GameObject repairPanel;
    public GameObject wirePanel;
    public GameObject cleanPanel;

    void Start()
    {
        panel.SetActive(false);
        UpdateUI();
    }

    public bool ShouldBeAbleToInteract()
    {
        return !(GameManager.Instance.isPlacementMode || CleaningSystem.instance.currentlyCleaning || GameManager.Instance.isShopOpen || WireMinigame.instance.currentlyFixing || GameManager.Instance.isHomeOpen);
    }

    //public void OnMouseDown()
    //{
    //    if (ShouldBeAbleToInteract() == false)
    //        return;

    //    TutorialScript.Instance.ShowClickPanelTip();
    //    panel.SetActive(!panel.activeSelf);
    //    AudioManager.Instance.PlaySFX("UIPop");
    //}

    public void OnClicked()
    {
        if (ShouldBeAbleToInteract() == false)
            return;

        Debug.Log("Clicked!");

        TutorialScript.Instance.ShowClickPanelTip();
        panel.SetActive(!panel.activeSelf);
        AudioManager.Instance.PlaySFX("UIPop");
    }


    public float GetOutput(WeatherState weather)
    {
        float multiplier = 1f;
        switch (weather)
        {
            case WeatherState.Sun: multiplier = 1f; break;
            case WeatherState.Cloud: multiplier = 0.5f; break;
            case WeatherState.Rain: multiplier = 0.2f; break;
            case WeatherState.Night: multiplier = 0f; break;
        }
        return baseOutput * ((int)panelLevel + 1) * efficiency * multiplier;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("high ground"))
        {
            efficiency = 1.5f;
        }
        else if (other.CompareTag("shadow area"))
        {
            efficiency = 0.5f;
        }

        UpdateUI();
    }

    public void UpgradePanel()
    {
        if (ShouldBeAbleToInteract() == false)
            return;

        if (panelLevel < PanelLevel.lv4)
        {
            int upgradeCost = GetUpgradeCost();
            if (GameManager.Instance.economy.SpendCoins(upgradeCost))
            {
                panelLevel = (PanelLevel)((int)panelLevel + 1);
                AudioManager.Instance.PlaySFX("levelUp");

                PlayerStatsManager.Instance.AddPanelsUpgraded();
            }
        }
    }

    public int GetUpgradeCost()
    {
        if (panelLevel < PanelLevel.lv4)
        {
            return cost * ((int)panelLevel + 1);
        }
        return 0; // Max level reached
    }

    public void UpdateUI()
    {
        if (levelText != null)
            levelText.text = $"Lv {(int)panelLevel + 1}";

        if (outputText != null)
        {
            if (maintanenceNeeded == MaintanenceNeeded.None) outputText.text = $"{GetOutput(GameManager.Instance.weather.currentWeather):0.0} kWh";
            else outputText.text = $"Need\nMaintanence!";
        }

        if (costText != null)
            costText.text = panelLevel < PanelLevel.lv4 ? $"{GetUpgradeCost()} Coins" : "Max Level";

        //Maintanence
        HideIcons();

        switch(maintanenceNeeded)
        {
            case MaintanenceNeeded.None:
                if (sprite != null) sprite.sprite = normalSprite;
                electricParticles.SetActive(false);
                break;
            case MaintanenceNeeded.Repair:
                if (sprite != null) sprite.sprite = repairSprite;
                repairIcon.gameObject.SetActive(true);
                repairPanel.gameObject.SetActive(true);
                break;
            case MaintanenceNeeded.Wires:
                if (sprite != null) sprite.sprite = wireSprite;
                electricParticles.SetActive(true);
                wireIcon.gameObject.SetActive(true);
                wirePanel.gameObject.SetActive(true);
                break;
            case MaintanenceNeeded.Clean:
                if (sprite != null) sprite.sprite = cleanSprite;
                cleanIcon.gameObject.SetActive(true);
                cleanPanel.gameObject.SetActive(true);
                break;
        }
    }

    public void HideIcons()
    {
        wireIcon.gameObject.SetActive(false);
        cleanIcon.gameObject.SetActive(false);
        repairIcon.gameObject.SetActive(false);

        cleanPanel.gameObject.SetActive(false);
        wirePanel.gameObject.SetActive(false);
        repairPanel.gameObject.SetActive(false);
    }

    public void UnderMaintanence()
    {
        if (maintanenceNeeded != MaintanenceNeeded.None) return;

        int random = Random.Range(1, 4); //1-3 (0 - none)
        maintanenceNeeded = (MaintanenceNeeded)random;

        UpdateUI();
    }

    // MINIGAMES=============================
    public void RepairPanel()
    {
        if (ShouldBeAbleToInteract() == false)
            return;

        if (GameManager.Instance.economy.SpendCoins(25))
        {
            AudioManager.Instance.PlaySFX("levelUp");
            FixSolarPanelMaintanence();

            PlayerStatsManager.Instance.AddPanelsRepaired();
        }
    }

    public void StartClean()
    {
        if (ShouldBeAbleToInteract() == false)
            return;

        CleaningSystem.instance.InitializeCleaning(this);
    }

    public void StartWires()
    {
        if (ShouldBeAbleToInteract() == false)
            return;

        WireMinigame.instance.StartMinigame(this);
    }

    public void FixSolarPanelMaintanence()
    {
        maintanenceNeeded = MaintanenceNeeded.None;
        UpdateUI();
    }

    public void StartMove()
    {
        if (ShouldBeAbleToInteract() == false)
            return;

        PanelPlacement.instance.StartMove(gameObject);
    }
}
