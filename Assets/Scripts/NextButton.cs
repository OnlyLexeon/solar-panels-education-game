using UnityEngine;
using UnityEngine.UI;

public class NextButton : MonoBehaviour
{
    public GameObject[] panels;
    public bool resumeWhenFinished = false; 

    int step= 0;
    public void Next()
    {
        if (step >= panels.Length)
            return; // Prevent out-of-bounds

        panels[step].SetActive(false);
        step++;

        if (step >= panels.Length)
        {
            TutorialScript.Instance.HideAll();

            if (resumeWhenFinished) GameManager.Instance.ResumeGame();

            gameObject.SetActive(false);
            return;
        }

        panels[step].SetActive(true);
    }
}
