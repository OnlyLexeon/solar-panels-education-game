using TMPro;
using UnityEngine;

public class DifficultyText : MonoBehaviour
{
    public TextMeshProUGUI text;
    private void OnEnable()
    {
        if (GameManager.Instance)
        {
            text.text = $"Difficulty: {GameManager.Instance.difficulty.ToString()}";
        }
    }
}
