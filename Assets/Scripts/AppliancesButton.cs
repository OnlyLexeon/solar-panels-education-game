using UnityEngine;

public class AppliancesButton : MonoBehaviour
{
    public GameObject HouseMenu;

    public void onClick()
    {
        HouseMenu.SetActive(true);
        TutorialScript.Instance.ShowHouseTip();
    }
}
