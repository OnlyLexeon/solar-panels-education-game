using UnityEngine;
using UnityEngine.SceneManagement;

public enum Difficulty
{
    peaceful, easy, normal, hard,
}

public class StartGame : MonoBehaviour
{
    public void LoadSavedGame()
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


    public void StartGamePeaceful()
    {
        CheckGameDifficulty(Difficulty.peaceful);
    }

    public void StartGameEasy()
    {
        CheckGameDifficulty(Difficulty.easy);
    }

    public void StartGameNormal()
    {
        CheckGameDifficulty(Difficulty.normal);
    }

    public void StartGameHard()
    {
        CheckGameDifficulty(Difficulty.hard);
    }

    public void CheckGameDifficulty(Difficulty gameDiff) {
        int starterCoins = 200;
        float startBattery = 100;

        switch (gameDiff)
        {
            case Difficulty.peaceful:
                starterCoins = 400;
                startBattery = 200;
                break;
            case Difficulty.easy:
                starterCoins = 400;
                startBattery = 200;
                break;
            case Difficulty.normal:
                starterCoins = 200;
                startBattery = 100;
                break;
            case Difficulty.hard:
                starterCoins = 100;
                startBattery = 50;
                break;
        }

        SceneLoader.Instance.LoadGameScene(starterCoins, startBattery, gameDiff); 
    }

    public void quitGame()
    {
        Application.Quit();
    }
}
