using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CleaningSystem : MonoBehaviour
{
    public GameObject cleaningUI;
    public Transform dustContainer;
    public GameObject dustPrefab;
    public int dustCount = 6;

    public Vector2 spawnArea = new Vector2(600f, 600f); // adjust based on your UI panel size

    [Header("Debug")]
    private List<GameObject> spawnedDust = new List<GameObject>();
    public bool cleaningComplete = false;

    public SolarPanel currentlyCleaning;

    public static CleaningSystem instance;

    private void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (cleaningComplete || !currentlyCleaning) return;

        // Remove null items
        spawnedDust.RemoveAll(d => d == null);

        // If list is empty -> cleaning done
        if (spawnedDust.Count <= 0)
        {
            cleaningComplete = true;
            CleaningDone();
        }
    }

    public void InitializeCleaning(SolarPanel target)
    {
        currentlyCleaning = target;
        cleaningComplete = false;

        //reset dust list
        foreach(var d in spawnedDust)
        if (d != null) Destroy(d);
        spawnedDust.Clear();

        cleaningUI.SetActive(true);

        //spawn dust
        for (int i = 0; i < dustCount; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-spawnArea.x / 2f, spawnArea.x / 2f),
                Random.Range(-spawnArea.y / 2f, spawnArea.y / 2f),
                0
            );

            GameObject dust = Instantiate(dustPrefab, dustContainer);
            dust.transform.localPosition = offset;
            dust.transform.localScale = Vector3.one;

            spawnedDust.Add(dust);
        }
    }

    void CleaningDone()
    {
        cleaningUI.SetActive(false);
        currentlyCleaning.FixSolarPanelMaintanence();
        currentlyCleaning = null;
        AudioManager.Instance.PlaySFX("levelUp");

        PlayerStatsManager.Instance.AddPanelsCleaned();
    }

    public void ExitCleaning()
    {
        cleaningUI.SetActive(false);

        // destroy any existing dust 
        foreach (var d in spawnedDust)
            if (d != null) Destroy(d);

        spawnedDust.Clear();
        cleaningComplete = false;

        currentlyCleaning = null;
    }
}
