using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HighScoreDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreText;

    void Start()
    {
        ShowScores();
    }

    public void ShowScores()
    {
        List<(string name, int score)> scores = GameData.GetScores();

        if (scores.Count == 0)
        {
            if (highScoreText != null)
                highScoreText.text = "No scores yet!\nBe the first to escape!";
            return;
        }

        string display = "--- High Scores ---\n\n";
        for (int i = 0; i < scores.Count; i++)
            display += $"{i + 1}. {scores[i].name}  -  {scores[i].score}\n";

        if (highScoreText != null)
            highScoreText.text = display;
    }

    public void ClearScores()
    {
        GameData.ClearScores();
        ShowScores();
    }
}
