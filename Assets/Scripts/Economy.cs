using UnityEngine;
using TMPro;
public class Economy : MonoBehaviour
{
    public int coins = 0;
    public float coinPerEnergy = 1.0f; // Coins earned per unit of excess energy sold
    private float excessBuffer = 0f;
    [Header("UI")]
    public TextMeshProUGUI coinGainText;

    private float coinPopupCooldown = 0f;
    private int coinsGainedBuffer = 0;

    private void Start()
    {
      coinGainText.gameObject.SetActive(false);
    }
    public void SellEnergy(float excess)
    {
        excessBuffer += excess;

        while (excessBuffer >= coinPerEnergy)
        {
            coins += 1;
            coinsGainedBuffer += 1; // store temporarily instead of spamming UI
            excessBuffer -= coinPerEnergy;
        }

        if (coinPopupCooldown <= 0f && coinsGainedBuffer > 0)
        {
            ShowCoinGainPopup();
            coinPopupCooldown = 0.3f; // cooldown before next popup/SFX
        }

        if (coinPopupCooldown > 0f)
            coinPopupCooldown -= Time.deltaTime;
    }

    void ShowCoinGainPopup()
    {
        if (coinGainText != null)
        {
            coinGainText.text = $"+{coinsGainedBuffer}";
            coinGainText.gameObject.SetActive(true);

            AudioManager.Instance.PlaySFX("coin");

            CancelInvoke(nameof(HideCoinGainText));
            Invoke(nameof(HideCoinGainText), 1f);

            TutorialScript.Instance.ShowCoinsTip();
        }

        coinsGainedBuffer = 0;
    }

    private void HideCoinGainText()
    {
        if (coinGainText != null)
        {
            coinGainText.gameObject.SetActive(false);
        }
    }
    public bool SpendCoins(int amount)
    {
        if (coins >= amount)
        {
            coins -= amount;
            return true;
        }
        return false;
    }
}
