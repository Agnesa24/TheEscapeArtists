using UnityEngine;

public class Collectible : MonoBehaviour
{
    public CollectibleSpawner spawner;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.AddScore(1);

            if (spawner != null)
                spawner.OnCollected();

            Destroy(gameObject);
        }
    }
}
