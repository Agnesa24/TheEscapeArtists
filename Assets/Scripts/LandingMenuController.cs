using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LandingMenuController : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private string highScoreSceneName = "HighScoreScene";

    public void StartNewGame()
    {
        string playerName = nameInput != null ? nameInput.text.Trim() : "";
        if (string.IsNullOrEmpty(playerName))
            playerName = "Unknown";

        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save();

        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenHighScores()
    {
        SceneManager.LoadScene(highScoreSceneName);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game exited");
    }
}
