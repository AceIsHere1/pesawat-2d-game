using UnityEngine;

public class MeteorSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject meteorPrefab;
    [SerializeField] private float baseMinInterval = 1.3f;
    [SerializeField] private float baseMaxInterval = 2.4f;
    [SerializeField] private float spawnXMin = -3.8f;
    [SerializeField] private float spawnXMax = 3.8f;
    [SerializeField] private float spawnY = 6.5f;

    private float _nextSpawnTime;

    private void Start()
    {
        if (meteorPrefab == null)
        {
            meteorPrefab = Resources.Load<GameObject>("MeteorPrefab");
        }

        // Spawn awal saat game mulai agar pemain langsung merasakan efek terbang maju
        SpawnMeteorAt(new Vector3(Random.Range(spawnXMin, spawnXMax), 2.5f, 0f));
        SpawnMeteorAt(new Vector3(Random.Range(spawnXMin, spawnXMax), 5.0f, 0f));

        SetNextSpawnTime();
    }

    private void Update()
    {
        if (Time.time >= _nextSpawnTime)
        {
            SpawnWave();
            SetNextSpawnTime();
        }
    }

    private void SetNextSpawnTime()
    {
        float diff = GameScore.Instance != null ? GameScore.Instance.DifficultyFactor : 0f;

        // Seiring bertambah skor, interval kemunculan meteor semakin rapat
        float effectiveMin = Mathf.Max(0.5f, baseMinInterval / (1f + diff * 0.55f));
        float effectiveMax = Mathf.Max(0.9f, baseMaxInterval / (1f + diff * 0.55f));

        _nextSpawnTime = Time.time + Random.Range(effectiveMin, effectiveMax);
    }

    private void SpawnWave()
    {
        float diff = GameScore.Instance != null ? GameScore.Instance.DifficultyFactor : 0f;

        // Spawn 1 meteor
        SpawnMeteor();

        // Pada level kesulitan lebih tinggi, ada peluang muncul formasi meteor (2 atau 3 sekaligus!)
        if (diff >= 1.0f && Random.value < 0.4f)
        {
            SpawnMeteor();
        }
        if (diff >= 2.2f && Random.value < 0.35f)
        {
            SpawnMeteor();
        }
    }

    private void SpawnMeteor()
    {
        Vector3 spawnPos = new Vector3(Random.Range(spawnXMin, spawnXMax), spawnY, 0f);
        SpawnMeteorAt(spawnPos);
    }

    private void SpawnMeteorAt(Vector3 position)
    {
        if (meteorPrefab == null)
        {
            meteorPrefab = Resources.Load<GameObject>("MeteorPrefab");
            if (meteorPrefab == null) return;
        }

        GameObject meteor = Instantiate(meteorPrefab, position, Quaternion.identity);

        // Variasi ukuran meteor
        float randomScale = Random.Range(0.14f, 0.25f);
        meteor.transform.localScale = new Vector3(randomScale, randomScale, 1f);
    }
}
