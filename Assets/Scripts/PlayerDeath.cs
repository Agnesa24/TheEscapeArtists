using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        string playerName = PlayerPrefs.GetString("PlayerName", "Unknown");
        int finalScore = ScoreManager.Instance != null ? ScoreManager.Instance.GetScore() : 0;

        GameData.SaveScore(playerName, finalScore);

        Time.timeScale = 1f;
        SceneManager.LoadScene("HighScoreScene");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Guard"))
            Die();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Guard"))
            Die();
    }
}
