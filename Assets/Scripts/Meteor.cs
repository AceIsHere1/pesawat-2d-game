using UnityEngine;

public class Meteor : MonoBehaviour
{
    [Header("Meteor Settings")]
    [SerializeField] private float minSpeed = 3.2f;
    [SerializeField] private float maxSpeed = 5.5f;
    [SerializeField] private int damage = 1;
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int scoreValue = 40;

    [Header("Audio")]
    [SerializeField] private AudioClip destroySound;
    [SerializeField] [Range(0f, 1f)] private float destroyVolume = 0.85f;

    public int CurrentHealth { get; private set; }

    private float _speed;
    private float _rotSpeed;
    private float _hitRadius;
    private SpriteRenderer _sr;
    private static PlayerHealth _cachedPlayer;

    public static System.Collections.Generic.List<Meteor> ActiveMeteors = new System.Collections.Generic.List<Meteor>();

    private void Awake()
    {
        CurrentHealth = maxHealth;
        _sr = GetComponent<SpriteRenderer>();

        float diff = GameScore.Instance != null ? GameScore.Instance.DifficultyFactor : 0f;
        // Kecepatan meteor semakin kencang seiring bertambahnya skor
        _speed = Random.Range(minSpeed, maxSpeed) * (1f + diff * 0.25f);
        _rotSpeed = Random.Range(-50f, 50f) * (1f + diff * 0.2f);

        _hitRadius = 0.75f * (transform.localScale.x / 0.2f);
    }

    private void OnEnable()
    {
        ActiveMeteors.RemoveAll(m => m == null);
        if (!ActiveMeteors.Contains(this)) ActiveMeteors.Add(this);
    }

    private void OnDisable()
    {
        ActiveMeteors.Remove(this);
    }

    private void Start()
    {
        if (_cachedPlayer == null)
        {
            _cachedPlayer = FindAnyObjectByType<PlayerHealth>();
        }
        if (destroySound == null)
        {
            destroySound = Resources.Load<AudioClip>("Meteor_Destroy_8bit");
        }
    }

    private void Update()
    {
        // Meteor bergerak ke bawah (menciptakan ilusi pesawat kita melaju maju ke depan)
        transform.Translate(Vector3.down * _speed * Time.deltaTime, Space.World);

        // Rotasi melayang
        transform.Rotate(0f, 0f, _rotSpeed * Time.deltaTime);

        // Hapus jika sudah melewati batas bawah layar
        if (transform.position.y < -7f)
        {
            if (GameScore.Instance != null)
            {
                GameScore.Instance.AddScore(10); // Skor kecil bonus berhasil menghindar
            }
            Destroy(gameObject);
            return;
        }

        // Cek tabrakan dengan pesawat pemain
        if (_cachedPlayer != null && !_cachedPlayer.IsDead)
        {
            float dist = Vector2.Distance(transform.position, _cachedPlayer.transform.position);
            if (dist <= _hitRadius)
            {
                _cachedPlayer.TakeMeteorDamage(damage);
                Destroy(gameObject);
            }
        }
    }

    public void TakeDamage(int dmg)
    {
        CurrentHealth -= dmg;
        if (_sr != null)
        {
            StopAllCoroutines();
            StartCoroutine(FlashEffect());
        }

        if (CurrentHealth <= 0)
        {
            if (GameScore.Instance != null)
            {
                GameScore.Instance.AddScore(scoreValue);
            }

            // Putar efek suara saat meteor dihancurkan
            PlayDestroySound();
            Destroy(gameObject);
        }
    }

    private void PlayDestroySound()
    {
        if (destroySound == null)
        {
            destroySound = Resources.Load<AudioClip>("Meteor_Destroy_8bit");
        }
        if (destroySound != null)
        {
            SoundEffectHelper.Play2D(destroySound, destroyVolume, Random.Range(0.92f, 1.08f));
        }
    }

    private System.Collections.IEnumerator FlashEffect()
    {
        if (_sr != null)
        {
            _sr.color = new Color(1f, 0.5f, 0.5f, 1f);
            yield return new WaitForSeconds(0.06f);
            if (_sr != null) _sr.color = Color.white;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player != null && !player.IsDead)
        {
            player.TakeMeteorDamage(damage);
            Destroy(gameObject);
        }
    }
}
