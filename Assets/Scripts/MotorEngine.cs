using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;

public class MotorEngine : MonoBehaviour
{
    public Slider fuelSlider;
    public TextMeshProUGUI outputText, costText;
    public GameObject panel;

    public AudioSource audioSource;

    public float energyOutput = 2.0f;
    public float carbonOutput = 1f;

    public bool isRunning = true;
    public float runningPeriod = 30; //seconds

    public int refuelCost = 30;
    public int cost = 30;

    private float runningTimer;

    void Start()
    {
        panel.SetActive(false);
        UpdateUI();

        fuelSlider.maxValue = runningPeriod;
        fuelSlider.value = 0f;
    }

    void Update()
    {
        UpdateUI();

        if (!isRunning) return;

        runningTimer -= Time.deltaTime;

        if (runningTimer <= 0)
        {
            isRunning = false;
            audioSource.Stop();
            runningTimer = 0;
        }
    }

    public bool ShouldBeAbleToInteract()
    {
        return !(GameManager.Instance.isPlacementMode || CleaningSystem.instance.currentlyCleaning || GameManager.Instance.isShopOpen || WireMinigame.instance.currentlyFixing || GameManager.Instance.isHomeOpen);
    }
    private void OnMouseDown() // called when object is clicked/tapped
    {
        if (ShouldBeAbleToInteract() == false)
            return;

        TutorialScript.Instance.ShowClickPanelTip();

        panel.SetActive(!panel.activeSelf);

        AudioManager.Instance.PlaySFX("UIPop");
    }

    public void Refuel()
    {
        if (ShouldBeAbleToInteract() == false)
            return;

        if (GameManager.Instance.economy.SpendCoins(refuelCost))
        {
            runningTimer = runningPeriod;
            isRunning = true;

            audioSource.Play();

            AudioManager.Instance.PlaySFX("levelUp");
        }
    }

    public void StartMove()
    {
        PanelPlacement.instance.StartMove(gameObject);
    }

    void UpdateUI()
    {
        fuelSlider.value = runningTimer;

        if (isRunning) outputText.text = $"{energyOutput:0.0} kWh";
        else outputText.text = "0.0 kWh";

        costText.text = $"{refuelCost}$";
    }

    public float GetRunningTimer()
    {
        return runningTimer;
    }

    public void SetRunningTimer(float value)
    {
        runningTimer = value;
        fuelSlider.value = value;
    }
}
