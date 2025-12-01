using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadGameScene(int starterCoins, float startBattery, Difficulty difficulty)
    {
        StartCoroutine(LoadGameRoutine(starterCoins, startBattery, difficulty));
    }

    private IEnumerator LoadGameRoutine(int starterCoins, float startBattery, Difficulty difficulty)
    {
        // Start loading scene
        AsyncOperation load = SceneManager.LoadSceneAsync("gameScene");
        yield return new WaitUntil(() => load.isDone);

        // Wait 1 frame so GameManager can Awake/Start
        yield return null;

        // Find GameManager in the loaded scene
        GameManager gm = FindAnyObjectByType<GameManager>();

        if (gm != null)
        {
            gm.StartDay(starterCoins, startBattery, difficulty);
        }
        else
        {
            Debug.LogError("GameManager not found in gameScene!");
        }
    }

    //LOADING A SAVED GAME =====
    public void LoadSavedGameScene(SaveData data)
    {
        StartCoroutine(LoadSavedRoutine(data));
    }

    private IEnumerator LoadSavedRoutine(SaveData data)
    {
        AsyncOperation load = SceneManager.LoadSceneAsync("gameScene");
        yield return new WaitUntil(() => load.isDone);
        yield return null; // wait 1 frame for GameManager Awake()

        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null)
        {
            gm.StartDayContinueGame(data);
        }
        else
        {
            Debug.LogError("GameManager not found in gameScene!");
        }
    }

    public void LoadSavedGameScene()
    {
        string path = Application.persistentDataPath + "/savegame.json";
        if (!System.IO.File.Exists(path))
        {
            Debug.Log("No save file found!");
            return;
        }

        string json = System.IO.File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        SceneLoader.Instance.LoadSavedGameScene(data);
    }
}
