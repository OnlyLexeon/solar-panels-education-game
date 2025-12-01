using UnityEngine;

public class RandomTile : MonoBehaviour
{
    public GameObject[] tilemaps; // Assign your 3 tilemap GameObjects here

    public static RandomTile instance;

    private void Awake()
    {
        instance = this;
    }

    public int SpawnMap()
    {
        // Disable all first
        foreach (GameObject map in tilemaps)
        {
            map.SetActive(false);
        }

        // Pick random one
        int randomIndex = Random.Range(0, tilemaps.Length);
        tilemaps[randomIndex].SetActive(true);

        Debug.Log($"Loaded Tilemap: {tilemaps[randomIndex].name}");

        return randomIndex;
    }

    public void SpawnMap(int number)
    {
        // Disable all first
        foreach (GameObject map in tilemaps)
        {
            map.SetActive(false);
        }

        tilemaps[number].SetActive(true);

        Debug.Log($"Loaded Tilemap: {tilemaps[number].name}");
    }
}
