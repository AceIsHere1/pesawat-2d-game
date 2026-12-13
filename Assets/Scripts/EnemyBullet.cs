using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float speed = 9f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float hitRadius = 0.5f;

    private static PlayerHealth _cachedPlayer;

    private void Start()
    {
        Destroy(gameObject, 4f);
        _cachedPlayer = FindAnyObjectByType<PlayerHealth>();
    }

    private void Update()
    {
        float diff = GameScore.Instance != null ? GameScore.Instance.DifficultyFactor : 0f;
        float currentSpeed = speed * (1f + diff * 0.15f);

        // Gerak ke bawah menuju player
        transform.Translate(Vector3.down * currentSpeed * Time.deltaTime, Space.World);

        // Hapus jika sudah melewati batas bawah layar
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
            return;
        }

        // Cek tabrakan jarak dengan player (fallback handal jika collider belum disetup)
        if (_cachedPlayer != null && !_cachedPlayer.IsDead)
        {
            float dist = Vector2.Distance(transform.position, _cachedPlayer.transform.position);
            if (dist <= hitRadius)
            {
                _cachedPlayer.TakeBulletDamage(damage);
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null && !health.IsDead)
        {
            health.TakeBulletDamage(damage);
            Destroy(gameObject);
        }
    }
}
