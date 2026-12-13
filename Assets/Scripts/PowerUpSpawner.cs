using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Power Up Settings")]
    [SerializeField] private GameObject cratePrefab;
    [SerializeField] private GameObject shieldCratePrefab;
    [SerializeField] private float baseInterval = 12f;
    [SerializeField] private float spawnY = 6.5f;
    [SerializeField] private float spawnXMin = -3.2f;
    [SerializeField] private float spawnXMax = 3.2f;

    private float _nextSpawnTime;
    private bool _spawnShieldNext = true; // Agar di awal shield bisa segera dicoba

    private void Start()
    {
        if (cratePrefab == null)
        {
            cratePrefab = Resources.Load<GameObject>("PowerUpCratePrefab");
        }
        if (shieldCratePrefab == null)
        {
            shieldCratePrefab = Resources.Load<GameObject>("ShieldCratePrefab");
        }

        // Jadwalkan kemunculan power up pertama di tengah gameplay
        _nextSpawnTime = Time.time + 6f;
    }

    private void Update()
    {
        if (Time.time >= _nextSpawnTime)
        {
            SpawnCrate();
            SetNextSpawnTime();
        }
    }

    private void SetNextSpawnTime()
    {
        float diff = GameScore.Instance != null ? GameScore.Instance.DifficultyFactor : 0f;

        // Semakin sulit permainan, kotak power-up akan turun lebih sering untuk membantu pemain
        float effectiveInterval = Mathf.Max(7f, baseInterval / (1f + diff * 0.25f));
        _nextSpawnTime = Time.time + Random.Range(effectiveInterval * 0.85f, effectiveInterval * 1.25f);
    }

    private void SpawnCrate()
    {
        if (cratePrefab == null)
        {
            cratePrefab = Resources.Load<GameObject>("PowerUpCratePrefab");
        }
        if (shieldCratePrefab == null)
        {
            shieldCratePrefab = Resources.Load<GameObject>("ShieldCratePrefab");
        }

        GameObject toSpawn = null;
        if (cratePrefab != null && shieldCratePrefab != null)
        {
            // Bergantian antara kotak shield dan kotak peluru spread
            toSpawn = _spawnShieldNext ? shieldCratePrefab : cratePrefab;
            _spawnShieldNext = !_spawnShieldNext;
        }
        else if (shieldCratePrefab != null)
        {
            toSpawn = shieldCratePrefab;
        }
        else
        {
            toSpawn = cratePrefab;
        }

        if (toSpawn == null) return;

        Vector3 spawnPos = new Vector3(Random.Range(spawnXMin, spawnXMax), spawnY, 0f);
        Instantiate(toSpawn, spawnPos, Quaternion.identity);
    }
}
