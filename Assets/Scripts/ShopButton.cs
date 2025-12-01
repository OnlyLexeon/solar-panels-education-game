using UnityEngine;

public class ShopButton : MonoBehaviour
{
    public GameObject Shop;
    public void onClick()
    {
        Shop.SetActive(true);
        TutorialScript.Instance.ShowshopTip();
    }
}
