using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;

    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject spreadBulletPrefab;
    [SerializeField] private float fireRate = 0.18f;
    [SerializeField] private bool autoShoot = true;
    [SerializeField] private Vector3 shootOffset = new Vector3(0f, 0.9f, 0f);

    [Header("Audio")]
    [SerializeField] private AudioClip shootSound;
    [SerializeField] [Range(0f, 1f)] private float shootVolume = 0.65f;
    [SerializeField] private float singleShootPitch = 1.0f;
    [SerializeField] private float spreadShootPitch = 1.25f;

    private Camera _cam;
    private float _fireCooldown;
    private PlayerHealth _health;
    private float _spreadBuffTimer;
    private AudioSource _audioSource;

    public bool IsSpreadActive => _spreadBuffTimer > 0f;

    private void Awake()
    {
        _cam = Camera.main;
        _health = GetComponent<PlayerHealth>();

        // Siapkan AudioSource untuk efek suara tembakan
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
        }
        _audioSource.playOnAwake = false;
        _audioSource.loop = false;
        _audioSource.spatialBlend = 0f; // 2D Sound
    }

    private void Start()
    {
        if (bulletPrefab == null)
        {
            bulletPrefab = Resources.Load<GameObject>("BulletPrefab");
        }
        if (spreadBulletPrefab == null)
        {
            spreadBulletPrefab = Resources.Load<GameObject>("SpreadBulletPrefab");
        }
        if (shootSound == null)
        {
            shootSound = Resources.Load<AudioClip>("Laser_Shot_8bit");
        }
    }

    private void Update()
    {
        if (_health != null && _health.IsDead) return;

        // Hitung mundur durasi buff spread
        if (_spreadBuffTimer > 0f)
        {
            _spreadBuffTimer -= Time.deltaTime;
        }

        HandleMovement();
        HandleShooting();
        ClampPosition();
    }

    public void ActivateSpreadBuff(float duration)
    {
        _spreadBuffTimer = duration;
    }

    private void HandleMovement()
    {
        float h = 0f;
        float v = 0f;
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) h -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h += 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v -= 1f;
        }

        Vector3 delta = new Vector3(h * moveSpeed * Time.deltaTime, v * moveSpeed * Time.deltaTime, 0f);
        transform.Translate(delta, Space.World);
    }

    private void HandleShooting()
    {
        _fireCooldown -= Time.deltaTime;

        bool manualShoot = false;
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.spaceKey.isPressed || kb.jKey.isPressed) manualShoot = true;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.isPressed)
        {
            manualShoot = true;
        }

        if ((autoShoot || manualShoot) && _fireCooldown <= 0f)
        {
            _fireCooldown = fireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        // Gunakan spread bullet jika buff aktif, jika tidak kembali ke tembakan normal
        GameObject prefabToSpawn = bulletPrefab;
        if (IsSpreadActive)
        {
            if (spreadBulletPrefab == null)
            {
                spreadBulletPrefab = Resources.Load<GameObject>("SpreadBulletPrefab");
            }
            if (spreadBulletPrefab != null)
            {
                prefabToSpawn = spreadBulletPrefab;
            }
        }
        else
        {
            if (bulletPrefab == null)
            {
                bulletPrefab = Resources.Load<GameObject>("BulletPrefab");
            }
            prefabToSpawn = bulletPrefab;
        }

        if (prefabToSpawn == null) return;

        Vector3 spawnPos = transform.position + shootOffset;
        Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

        // Putar suara tembakan (mendukung single shoot & bullet spread)
        PlayShootSound();
    }

    private void PlayShootSound()
    {
        if (shootSound == null)
        {
            shootSound = Resources.Load<AudioClip>("Laser_Shot_8bit");
        }
        if (shootSound == null || _audioSource == null) return;

        // Bedakan karakteristik audio:
        // - Single shoot: pitch normal (1.0f)
        // - Bullet spread: pitch lebih tinggi & energik (1.25f)
        float basePitch = IsSpreadActive ? spreadShootPitch : singleShootPitch;
        _audioSource.pitch = basePitch + Random.Range(-0.03f, 0.03f);
        _audioSource.PlayOneShot(shootSound, shootVolume);
    }

    private void ClampPosition()
    {
        if (_cam == null) return;
        Vector3 pos = transform.position;
        Vector3 minScreen = _cam.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 maxScreen = _cam.ViewportToWorldPoint(new Vector3(1, 1, 0));
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float halfW = sr.bounds.extents.x;
        float halfH = sr.bounds.extents.y;
        pos.x = Mathf.Clamp(pos.x, minScreen.x + halfW, maxScreen.x - halfW);
        pos.y = Mathf.Clamp(pos.y, minScreen.y + halfH, maxScreen.y - halfH);
        pos.z = 0f;
        transform.position = pos;
    }

    private void OnGUI()
    {
        // Tampilkan indikator durasi buff saat aktif
        if (IsSpreadActive && (_health == null || !_health.IsDead))
        {
            float screenW = Screen.width;
            float boxW = 230;
            float boxH = 34;
            Rect buffBox = new Rect((screenW - boxW) / 2f, 15, boxW, boxH);

            GUI.Box(buffBox, GUIContent.none);

            GUIStyle buffStyle = new GUIStyle(GUI.skin.label);
            buffStyle.fontSize = 15;
            buffStyle.fontStyle = FontStyle.Bold;
            buffStyle.alignment = TextAnchor.MiddleCenter;
            buffStyle.richText = true;
            buffStyle.normal.textColor = Color.white;

            GUI.Label(buffBox, $"<color=#00e5ff>★ SPREAD SHOT: {_spreadBuffTimer:F1}s</color>", buffStyle);
        }
    }
}
