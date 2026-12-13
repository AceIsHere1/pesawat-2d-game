using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float forwardSpeed = 1.1f;
    [SerializeField] private float leftLimit = -3.8f;
    [SerializeField] private float rightLimit = 3.8f;

    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float baseFireRate = 1.3f;
    [SerializeField] private Vector3 shootOffset = new Vector3(0f, -0.9f, 0f);

    [Header("Health & Score")]
    [SerializeField] private int maxHealth = 7;
    [SerializeField] private int scoreValue = 150;

    [Header("Audio")]
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] [Range(0f, 1f)] private float explosionVolume = 0.85f;

    public int CurrentHealth { get; private set; }

    private int _direction = 1;
    private float _fireCooldown;
    private SpriteRenderer _sr;

    public static System.Collections.Generic.List<EnemyController> ActiveEnemies = new System.Collections.Generic.List<EnemyController>();

    private void Awake()
    {
        CurrentHealth = maxHealth;
        _sr = GetComponent<SpriteRenderer>();
        _direction = Random.value > 0.5f ? 1 : -1;
        _fireCooldown = Random.Range(0.6f, baseFireRate);
    }

    private void OnEnable()
    {
        ActiveEnemies.RemoveAll(e => e == null);
        if (!ActiveEnemies.Contains(this)) ActiveEnemies.Add(this);
    }

    private void OnDisable()
    {
        ActiveEnemies.Remove(this);
    }

    private void Start()
    {
        if (bulletPrefab == null)
        {
            bulletPrefab = Resources.Load<GameObject>("EnemyBulletPrefab");
        }
        if (explosionSound == null)
        {
            explosionSound = Resources.Load<AudioClip>("Enemy_Explosion_8bit");
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleShooting();
    }

    private void HandleMovement()
    {
        float diff = GameScore.Instance != null ? GameScore.Instance.DifficultyFactor : 0f;

        // Gerak horizontal (berkelit ke kiri dan kanan)
        float currentHMoveSpeed = moveSpeed * (1f + diff * 0.25f);
        transform.Translate(Vector3.right * (_direction * currentHMoveSpeed * Time.deltaTime), Space.World);

        if (transform.position.x >= rightLimit)
        {
            _direction = -1;
        }
        else if (transform.position.x <= leftLimit)
        {
            _direction = 1;
        }

        // Ilusi maju: Musuh meluncur perlahan ke bawah menuju pemain
        float currentForwardSpeed = forwardSpeed * (1f + diff * 0.35f);
        transform.Translate(Vector3.down * (currentForwardSpeed * Time.deltaTime), Space.World);

        // Kalau pemain berhasil melewati musuh (musuh lewat ke bawah layar), hapus dan beri skor bonus
        if (transform.position.y < -6.5f)
        {
            if (GameScore.Instance != null)
            {
                GameScore.Instance.AddScore(50); // Bonus berhasil melewati musuh
            }
            Destroy(gameObject);
        }
    }

    private void HandleShooting()
    {
        float diff = GameScore.Instance != null ? GameScore.Instance.DifficultyFactor : 0f;

        // Seiring bertambah skor, frekuensi tembakan musuh semakin rapat/cepat
        float effectiveFireRate = Mathf.Max(0.45f, baseFireRate / (1f + diff * 0.6f));

        _fireCooldown -= Time.deltaTime;
        if (_fireCooldown <= 0f)
        {
            _fireCooldown = effectiveFireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null)
        {
            bulletPrefab = Resources.Load<GameObject>("EnemyBulletPrefab");
            if (bulletPrefab == null) return;
        }

        Vector3 spawnPos = transform.position + shootOffset;
        Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;

        // Efek visual terkena tembakan (kedip merah)
        if (_sr != null)
        {
            StopAllCoroutines();
            StartCoroutine(FlashRed());
        }

        if (CurrentHealth <= 0)
        {
            // Berikan skor saat berhasil menghancurkan musuh
            if (GameScore.Instance != null)
            {
                GameScore.Instance.AddScore(scoreValue);
            }

            // Putar efek suara ledakan musuh
            PlayExplosionSound();

            // Hancurkan musuh (EnemySpawner akan otomatis spawn musuh baru)
            Destroy(gameObject);
        }
    }

    private void PlayExplosionSound()
    {
        if (explosionSound == null)
        {
            explosionSound = Resources.Load<AudioClip>("Enemy_Explosion_8bit");
        }
        if (explosionSound != null)
        {
            SoundEffectHelper.Play2D(explosionSound, explosionVolume, Random.Range(0.95f, 1.05f));
        }
    }

    private System.Collections.IEnumerator FlashRed()
    {
        if (_sr != null)
        {
            _sr.color = new Color(1f, 0.4f, 0.4f, 1f);
            yield return new WaitForSeconds(0.08f);
            if (_sr != null) _sr.color = Color.white;
        }
    }
}
