using UnityEngine;
using UnityEngine.UI;
using System.IO;
using TMPro;

public class LoadGameButton : MonoBehaviour
{
    public Button loadButton;
    public StartGame startGameScript;
    public TextMeshProUGUI text;

    private string savePath;

    void Awake()
    {
        savePath = Application.persistentDataPath + "/savegame.json";

        if (loadButton == null)
        {
            loadButton = GetComponent<Button>();
        }
    }

    void Start()
    {
        RefreshButton();
        loadButton.onClick.AddListener(OnLoadClicked);
    }

    public void RefreshButton()
    {
        bool saveExists = File.Exists(savePath);
        
        if (saveExists)
        {
            loadButton.gameObject.SetActive(saveExists);

            string path = Application.persistentDataPath + "/savegame.json";
            if (!System.IO.File.Exists(path))
            {
                Debug.Log("No save file found!");
                return;
            }

            string json = System.IO.File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            text.text = $"Day {data.daysSurvived} | Difficulty: {data.difficulty.ToString()}";
        }
    }

    private void OnLoadClicked()
    {
        if (startGameScript != null)
        {
            startGameScript.LoadSavedGame();
        }
        else
        {
            Debug.LogError("StartGame reference missing on LoadGameButton!");
        }
    }
}
