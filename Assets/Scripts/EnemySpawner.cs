using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Respawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float baseRespawnDelay = 2.0f;
    [SerializeField] private float spawnY = 6.0f;
    [SerializeField] private float spawnXMin = -3.4f;
    [SerializeField] private float spawnXMax = 3.4f;

    private float _respawnTimer;

    private void Start()
    {
        if (enemyPrefab == null)
        {
            enemyPrefab = Resources.Load<GameObject>("EnemyPrefab");
        }

        // Spawn musuh pertama jika belum ada
        if (EnemyController.ActiveEnemies.Count == 0)
        {
            SpawnEnemy();
        }
    }

    private void Update()
    {
        // Bersihkan referensi yang sudah hancur
        EnemyController.ActiveEnemies.RemoveAll(e => e == null);

        float diff = GameScore.Instance != null ? GameScore.Instance.DifficultyFactor : 0f;

        // Seiring bertambah skor, jumlah musuh maksimal di layar bisa bertambah (hingga 3 musuh sekaligus!)
        int maxSimultaneousEnemies = 1;
        if (diff >= 0.8f) maxSimultaneousEnemies = 2;
        if (diff >= 2.0f) maxSimultaneousEnemies = 3;

        // Jeda respawn semakin cepat seiring skor
        float effectiveRespawnDelay = Mathf.Max(0.7f, baseRespawnDelay / (1f + diff * 0.5f));

        if (EnemyController.ActiveEnemies.Count < maxSimultaneousEnemies)
        {
            _respawnTimer -= Time.deltaTime;
            if (_respawnTimer <= 0f)
            {
                _respawnTimer = effectiveRespawnDelay;
                SpawnEnemy();
            }
        }
        else
        {
            _respawnTimer = effectiveRespawnDelay;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            enemyPrefab = Resources.Load<GameObject>("EnemyPrefab");
            if (enemyPrefab == null) return;
        }

        Vector3 spawnPos = new Vector3(Random.Range(spawnXMin, spawnXMax), spawnY, 0f);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
