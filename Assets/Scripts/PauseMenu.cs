using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private TMP_Text scoreText;

    private bool isPaused = false;

    void Update()
    {
        if (scoreText != null && ScoreManager.Instance != null)
            scoreText.text = "Score: " + ScoreManager.Instance.GetScore();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (pausePanel != null)
            pausePanel.SetActive(isPaused);

        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ResumeButton()
    {
        isPaused = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void NewGameButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void HighScoreButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("HighScoreScene");
    }

    public void ExitButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LandingScene");
    }
}
