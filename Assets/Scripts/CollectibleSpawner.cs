using UnityEngine;

public class CollectibleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject collectiblePrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int maxCollectibles = 5;

    private int activeCount = 0;

    void Start()
    {
        SpawnCollectibles();
    }

    private void SpawnCollectibles()
    {
        while (activeCount < maxCollectibles)
        {
            if (spawnPoints == null || spawnPoints.Length == 0) break;

            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject obj = Instantiate(collectiblePrefab, point.position, Quaternion.identity);

            Collectible c = obj.GetComponent<Collectible>();
            if (c != null)
                c.spawner = this;

            activeCount++;
        }
    }

    public void OnCollected()
    {
        activeCount--;
        SpawnCollectibles();
    }
}
