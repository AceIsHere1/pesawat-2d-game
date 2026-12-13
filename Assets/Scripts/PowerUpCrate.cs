using UnityEngine;

public class PowerUpCrate : MonoBehaviour
{
    [Header("Crate Settings")]
    [SerializeField] private float fallSpeed = 2.2f;
    [SerializeField] private float buffDuration = 5.0f;
    [SerializeField] private float pickupRadius = 0.85f;

    [Header("Audio")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] [Range(0f, 1f)] private float pickupVolume = 0.85f;

    private PlayerController _player;
    private bool _collected;

    private void Start()
    {
        _player = FindAnyObjectByType<PlayerController>();
        if (pickupSound == null)
        {
            pickupSound = Resources.Load<AudioClip>("Power_Up_Collection_8bit");
        }
    }

    private void Update()
    {
        // Kotak power-up meluncur perlahan ke bawah
        transform.Translate(Vector3.down * (fallSpeed * Time.deltaTime), Space.World);

        // Hapus jika keluar batas bawah layar
        if (transform.position.y < -7f)
        {
            Destroy(gameObject);
            return;
        }

        if (_player == null)
        {
            _player = FindAnyObjectByType<PlayerController>();
        }

        // Cek jika pemain mengambil kotak ini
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
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Collect(player);
        }
    }

    private void Collect(PlayerController player)
    {
        if (_collected) return;
        _collected = true;

        player.ActivateSpreadBuff(buffDuration);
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
