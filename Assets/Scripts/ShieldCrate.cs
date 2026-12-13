using UnityEngine;

public class ShieldCrate : MonoBehaviour
{
    [Header("Crate Settings")]
    [SerializeField] private float fallSpeed = 2.2f;
    [SerializeField] private float pickupRadius = 0.85f;
    [SerializeField] private int shieldHits = 2; // Jumlah tembakan musuh yang bisa ditahan shield

    [Header("Audio")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] [Range(0f, 1f)] private float pickupVolume = 0.85f;

    private PlayerHealth _player;
    private bool _collected;

    private void Start()
    {
        _player = FindAnyObjectByType<PlayerHealth>();
        if (pickupSound == null)
        {
            pickupSound = Resources.Load<AudioClip>("Power_Up_Collection_8bit");
        }
    }

    private void Update()
    {
        // Kotak shield meluncur perlahan ke bawah
        transform.Translate(Vector3.down * (fallSpeed * Time.deltaTime), Space.World);

        // Hapus jika keluar batas bawah layar
        if (transform.position.y < -7f)
        {
            Destroy(gameObject);
            return;
        }

        if (_player == null)
        {
            _player = FindAnyObjectByType<PlayerHealth>();
        }

        // Cek jika pemain mengambil kotak shield ini
        if (_player != null)
        {
            float dist = Vector2.Distance(transform.position, _player.transform.position);
            if (dist <= pickupRadius)
            {
                Collect(_player);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player != null)
        {
            Collect(player);
        }
    }

    private void Collect(PlayerHealth player)
    {
        if (_collected) return;
        _collected = true;

        player.ActivateShield(shieldHits);
        PlayPickupSound();
        Destroy(gameObject);
    }

    private void PlayPickupSound()
    {
        if (pickupSound == null)
        {
            pickupSound = Resources.Load<AudioClip>("Power_Up_Collection_8bit");
        }
        if (pickupSound != null)
        {
            SoundEffectHelper.Play2D(pickupSound, pickupVolume);
        }
    }
}
