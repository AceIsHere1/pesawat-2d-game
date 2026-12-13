using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invulnerabilityDuration = 0.8f;

    [Header("Shield Settings")]
    [SerializeField] private Sprite shieldSprite;

    [Header("Audio")]
    [SerializeField] private AudioClip shieldHitSound;
    [SerializeField] [Range(0f, 1f)] private float shieldHitVolume = 0.85f;

    [Header("UI Texture")]
    [SerializeField] private Texture2D hpTexture;
    [SerializeField] private Texture2D gameOverBannerTexture;
    [SerializeField] private Texture2D restartButtonTexture;
    [SerializeField] private Texture2D quitButtonTexture;

    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    // --- Shield System ---
    private int _shieldHits;
    public bool HasShield => _shieldHits > 0;
    public int ShieldHitsRemaining => _shieldHits;

    private GameObject _shieldVFXObj;
    private SpriteRenderer _shieldSR;

    private float _invulnerableTimer;
    private SpriteRenderer _sr;
    private static Texture2D _dimTexture;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        _sr = GetComponent<SpriteRenderer>();

        if (shieldSprite == null)
        {
            shieldSprite = Resources.Load<Sprite>("Neon Hex Shield VFX");
        }

        if (hpTexture == null)
        {
            Sprite hpSprite = Resources.Load<Sprite>("UI HP");
            if (hpSprite != null)
            {
                hpTexture = hpSprite.texture;
            }
        }

        if (gameOverBannerTexture == null)
        {
            Sprite bannerSprite = Resources.Load<Sprite>("Neon Sci-Fi Game Over Banner");
            if (bannerSprite != null)
            {
                gameOverBannerTexture = bannerSprite.texture;
            }
        }

        if (restartButtonTexture == null)
        {
            Sprite restartSprite = Resources.Load<Sprite>("Neon Sci-Fi RESTART Button");
            if (restartSprite == null)
            {
                restartSprite = Resources.Load<Sprite>("Neon Sci‑Fi RESTART Button");
            }
            if (restartSprite != null)
            {
                restartButtonTexture = restartSprite.texture;
            }
        }

        if (quitButtonTexture == null)
        {
            Sprite quitSprite = Resources.Load<Sprite>("Futuristic Neon QUIT Button");
            if (quitSprite != null)
            {
                quitButtonTexture = quitSprite.texture;
            }
        }

        if (shieldHitSound == null)
        {
            shieldHitSound = Resources.Load<AudioClip>("Shield_Activate_8bit");
        }

        // Siapkan objek shield VFX lebih awal
        SetupShieldVFX();
    }

    private void Update()
    {
        if (IsDead)
        {
            // Kontrol keyboard setelah Game Over
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.rKey.wasPressedThisFrame)
                {
                    RestartGame();
                }
                else if (kb.qKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)
                {
                    QuitGame();
                }
            }
            return;
        }

        if (_invulnerableTimer > 0f)
        {
            _invulnerableTimer -= Time.deltaTime;
            // Efek berkedip saat kebal
            if (_sr != null)
            {
                float alpha = Mathf.PingPong(Time.time * 12f, 1f) > 0.5f ? 0.3f : 1f;
                Color c = _sr.color;
                c.a = alpha;
                _sr.color = c;
            }
        }
        else if (_sr != null && _sr.color.a < 1f)
        {
            Color c = _sr.color;
            c.a = 1f;
            _sr.color = c;
        }

        // Update visibilitas dan animasi shield VFX
        UpdateShieldVisual();
    }

    /// <summary>
    /// Aktifkan shield dengan jumlah hit tertentu.
    /// Shield menyerap 2 tembakan musuh atau 1 tabrakan meteor.
    /// </summary>
    public void ActivateShield(int hits)
    {
        _shieldHits = hits;
        if (_shieldVFXObj != null)
        {
            _shieldVFXObj.SetActive(true);
        }
        else
        {
            SetupShieldVFX();
            if (_shieldVFXObj != null) _shieldVFXObj.SetActive(true);
        }
    }

    /// <summary>
    /// Dipanggil oleh EnemyBullet ketika mengenai pemain.
    /// Shield kebal akan 2 tembakan musuh (1 hit diserap per tembakan).
    /// </summary>
    public void TakeBulletDamage(int damage)
    {
        if (IsDead || _invulnerableTimer > 0f) return;

        if (_shieldHits > 0)
        {
            // Shield menyerap tembakan musuh
            _shieldHits--;
            PlayShieldHitSound();
            if (_shieldHits <= 0)
            {
                RemoveShield();
            }
            else
            {
                // Flash shield warna kuning saat kena tembakan pertama
                if (_shieldSR != null)
                {
                    StopCoroutine("ShieldHitFlash");
                    StartCoroutine("ShieldHitFlash");
                }
            }
            return; // Kebal: damage diserap shield, nyawa HP tidak berkurang sama sekali
        }

        // Tidak ada shield, terkena damage normal
        TakeDamageInternal(damage);
    }

    /// <summary>
    /// Dipanggil oleh Meteor ketika menabrak pemain.
    /// Satu kali kena meteor, shield nya langsung hilang/hancur.
    /// </summary>
    public void TakeMeteorDamage(int damage)
    {
        if (IsDead || _invulnerableTimer > 0f) return;

        if (_shieldHits > 0)
        {
            // Meteor langsung menghancurkan shield seketika
            _shieldHits = 0;
            PlayShieldHitSound();
            RemoveShield();
            return; // Pesawat selamat/kebal dari hantaman meteor tersebut, nyawa HP tidak berkurang
        }

        // Tidak ada shield, terkena damage normal
        TakeDamageInternal(damage);
    }

    /// <summary>
    /// TakeDamage umum untuk backward compatibility.
    /// </summary>
    public void TakeDamage(int damage)
    {
        if (IsDead || _invulnerableTimer > 0f) return;

        if (_shieldHits > 0)
        {
            _shieldHits--;
            PlayShieldHitSound();
            if (_shieldHits <= 0)
            {
                RemoveShield();
            }
            return;
        }

        TakeDamageInternal(damage);
    }

    private void PlayShieldHitSound()
    {
        if (shieldHitSound == null)
        {
            shieldHitSound = Resources.Load<AudioClip>("Shield_Activate_8bit");
        }
        if (shieldHitSound != null)
        {
            SoundEffectHelper.Play2D(shieldHitSound, shieldHitVolume, Random.Range(0.96f, 1.04f));
        }
    }

    private void TakeDamageInternal(int damage)
    {
        CurrentHealth -= damage;
        _invulnerableTimer = invulnerabilityDuration;

        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            Die();
        }
    }

    private void Die()
    {
        IsDead = true;
        RemoveShield();
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }

    // --- Shield Visual Effects ---

    private void SetupShieldVFX()
    {
        if (_shieldVFXObj != null) return;

        // Cek apakah sudah ada child ShieldVFX
        Transform existing = transform.Find("ShieldVFX");
        if (existing != null)
        {
            _shieldVFXObj = existing.gameObject;
            _shieldSR = _shieldVFXObj.GetComponent<SpriteRenderer>();
            _shieldVFXObj.SetActive(false);
            return;
        }

        _shieldVFXObj = new GameObject("ShieldVFX");
        _shieldVFXObj.transform.SetParent(transform);
        _shieldVFXObj.transform.localPosition = Vector3.zero;
        _shieldVFXObj.transform.localRotation = Quaternion.identity;
        // Skala 1.18x ukuran pesawat agar pas mengitari bodi pesawat
        _shieldVFXObj.transform.localScale = new Vector3(1.18f, 1.18f, 1f);

        _shieldSR = _shieldVFXObj.AddComponent<SpriteRenderer>();

        if (shieldSprite == null)
        {
            shieldSprite = Resources.Load<Sprite>("Neon Hex Shield VFX");
        }

        if (shieldSprite != null)
        {
            _shieldSR.sprite = shieldSprite;
        }

        _shieldSR.color = new Color(1f, 1f, 1f, 0.85f);
        _shieldSR.sortingOrder = 5; // Tampil di atas pesawat
        _shieldVFXObj.SetActive(false);
    }

    private void RemoveShield()
    {
        _shieldHits = 0;
        if (_shieldVFXObj != null)
        {
            _shieldVFXObj.SetActive(false);
        }
    }

    private System.Collections.IEnumerator ShieldHitFlash()
    {
        if (_shieldSR != null)
        {
            _shieldSR.color = new Color(1f, 0.4f, 0.4f, 1f);
            yield return new WaitForSeconds(0.1f);
            if (_shieldSR != null)
            {
                _shieldSR.color = new Color(1f, 1f, 1f, 0.85f);
            }
        }
    }

    private void UpdateShieldVisual()
    {
        if (_shieldVFXObj == null) return;

        if (HasShield)
        {
            if (!_shieldVFXObj.activeSelf) _shieldVFXObj.SetActive(true);

            // Efek denyut halus pada shield
            if (_shieldSR != null)
            {
                float pulse = 0.7f + Mathf.PingPong(Time.time * 2f, 0.3f);
                Color c = _shieldSR.color;
                c.a = pulse;
                _shieldSR.color = c;
            }
        }
        else
        {
            if (_shieldVFXObj.activeSelf) _shieldVFXObj.SetActive(false);
        }
    }

    private void OnGUI()
    {
        float hpW = 216f;
        float hpH = 90f;

        // --- Render UI HP ---
        if (hpTexture != null)
        {
            Rect hpRect = new Rect(15, 15, hpW, hpH);
            GUI.DrawTexture(hpRect, hpTexture, ScaleMode.StretchToFill, true);

            // Tulisan text telah dihapus agar tidak tabrakan dengan gambar HP bawaan asset.
            // Sebagai gantinya, jika nyawa berkurang, hati yang hilang digelapkan secara visual dan rapi:
            if (_dimTexture == null)
            {
                _dimTexture = new Texture2D(1, 1);
                _dimTexture.SetPixel(0, 0, new Color(0.02f, 0.05f, 0.12f, 0.90f));
                _dimTexture.Apply();
            }

            float heartY = hpRect.y + hpRect.height * 0.54f;
            float heartW = hpRect.width * 0.13f;
            float heartH = hpRect.height * 0.28f;

            if (CurrentHealth < 3)
            {
                // Tutup hati ke-3 (paling kanan)
                GUI.DrawTexture(new Rect(hpRect.x + hpRect.width * 0.66f, heartY, heartW, heartH), _dimTexture);
            }
            if (CurrentHealth < 2)
            {
                // Tutup hati ke-2 (tengah)
                GUI.DrawTexture(new Rect(hpRect.x + hpRect.width * 0.505f, heartY, heartW, heartH), _dimTexture);
            }
            if (CurrentHealth < 1)
            {
                // Tutup hati ke-1 (paling kiri)
                GUI.DrawTexture(new Rect(hpRect.x + hpRect.width * 0.35f, heartY, heartW, heartH), _dimTexture);
            }
        }
        else
        {
            // Fallback UI Nyawa jika tekstur belum termuat
            GUI.Box(new Rect(15, 15, 230, 48), GUIContent.none);
            GUIStyle fallbackLabel = new GUIStyle(GUI.skin.label);
            fallbackLabel.fontSize = 20;
            fallbackLabel.fontStyle = FontStyle.Bold;
            fallbackLabel.richText = true;
            fallbackLabel.normal.textColor = Color.white;

            string hearts = "";
            for (int i = 0; i < maxHealth; i++)
            {
                hearts += (i < CurrentHealth) ? " <color=#ff3366>♥</color>" : " <color=#444444>♡</color>";
            }
            GUI.Label(new Rect(25, 22, 220, 36), $"HP: {hearts}  ({CurrentHealth}/{maxHealth})", fallbackLabel);
        }

        // --- Indikator Shield UI ---
        if (HasShield)
        {
            GUIStyle shieldStyle = new GUIStyle(GUI.skin.label);
            shieldStyle.fontSize = 15;
            shieldStyle.fontStyle = FontStyle.Bold;
            shieldStyle.alignment = TextAnchor.MiddleCenter;
            shieldStyle.richText = true;
            shieldStyle.normal.textColor = Color.white;

            float shieldY = hpTexture != null ? (15f + hpH + 8f) : 68f;
            float shieldBoxW = 210f;
            Rect shieldBox = new Rect(15, shieldY, shieldBoxW, 32);
            GUI.Box(shieldBox, GUIContent.none);
            GUI.Label(shieldBox, $"<color=#00e5ff>🛡 SHIELD: {_shieldHits} HIT</color>", shieldStyle);
        }

        // --- Layar Game Over jika Mati ---
        if (IsDead)
        {
            float screenW = Screen.width;
            float screenH = Screen.height;

            // 1. Overlay redup semi-transparan di seluruh layar (dim backdrop)
            if (_dimTexture == null)
            {
                _dimTexture = new Texture2D(1, 1);
                _dimTexture.SetPixel(0, 0, new Color(0.02f, 0.04f, 0.10f, 0.88f));
                _dimTexture.Apply();
            }
            GUI.DrawTexture(new Rect(0, 0, screenW, screenH), _dimTexture);

            // 2. Banner Game Over (Aspect ratio banner 3:1)
            float bannerW = Mathf.Min(480f, screenW * 0.90f);
            float bannerH = bannerW / 3f;

            float btnW = Mathf.Min(230f, screenW * 0.70f);
            float btnH = btnW / 3f;
            float totalH = bannerH + 110f + btnH + 12f + btnH;
            float startY = Mathf.Max(15f, (screenH - totalH) * 0.45f);

            Rect bannerRect = new Rect((screenW - bannerW) * 0.5f, startY, bannerW, bannerH);

            if (gameOverBannerTexture != null)
            {
                GUI.DrawTexture(bannerRect, gameOverBannerTexture, ScaleMode.StretchToFill, true);
            }
            else
            {
                GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
                titleStyle.fontSize = 36;
                titleStyle.fontStyle = FontStyle.Bold;
                titleStyle.alignment = TextAnchor.MiddleCenter;
                titleStyle.normal.textColor = new Color(1f, 0.2f, 0.3f);
                GUI.Label(bannerRect, "GAME OVER", titleStyle);
            }

            // 3. Info Skor & Petunjuk
            float contentY = bannerRect.yMax + 8f;

            int finalScore = GameScore.Instance != null ? GameScore.Instance.Score : 0;
            int bestScore = GameScore.Instance != null ? GameScore.Instance.HighScore : 0;

            GUIStyle scoreStyle = new GUIStyle(GUI.skin.label);
            scoreStyle.fontSize = 20;
            scoreStyle.fontStyle = FontStyle.Bold;
            scoreStyle.alignment = TextAnchor.MiddleCenter;
            scoreStyle.richText = true;
            scoreStyle.normal.textColor = new Color(0f, 0.95f, 1f);
            GUI.Label(new Rect((screenW - 420f) * 0.5f, contentY, 420f, 26f), $"SKOR AKHIR: <color=#ffffff>{finalScore:D6}</color>", scoreStyle);

            GUIStyle bestStyle = new GUIStyle(scoreStyle);
            bestStyle.fontSize = 15;
            bestStyle.normal.textColor = new Color(1f, 0.85f, 0.2f);
            GUI.Label(new Rect((screenW - 420f) * 0.5f, contentY + 28f, 420f, 22f), $"SKOR TERTINGGI: <color=#ffffff>{bestScore:D6}</color>", bestStyle);

            GUIStyle hintStyle = new GUIStyle(scoreStyle);
            hintStyle.fontSize = 12;
            hintStyle.fontStyle = FontStyle.Normal;
            hintStyle.normal.textColor = new Color(0.65f, 0.75f, 0.85f);
            GUI.Label(new Rect((screenW - 420f) * 0.5f, contentY + 52f, 420f, 20f), "Shortcut: Tekan [R] untuk Restart  |  [Q] / [ESC] untuk Keluar", hintStyle);

            // 4. Tombol RESTART (Asset UI baru)
            Vector2 mousePos = Event.current.mousePosition;
            float btnY = contentY + 80f;
            Rect restartRect = new Rect((screenW - btnW) * 0.5f, btnY, btnW, btnH);
            bool isRestartHovered = restartRect.Contains(mousePos);

            if (restartButtonTexture != null)
            {
                Rect drawRestartRect = isRestartHovered
                    ? new Rect(restartRect.x - 3f, restartRect.y - 1f, restartRect.width + 6f, restartRect.height + 2f)
                    : restartRect;

                Color prevColor = GUI.color;
                if (isRestartHovered) GUI.color = new Color(1.1f, 1.1f, 1.1f, 1f);
                GUI.DrawTexture(drawRestartRect, restartButtonTexture, ScaleMode.StretchToFill, true);
                GUI.color = prevColor;

                if (GUI.Button(restartRect, GUIContent.none, GUIStyle.none))
                {
                    RestartGame();
                }
            }
            else
            {
                GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
                btnStyle.fontSize = 18;
                btnStyle.fontStyle = FontStyle.Bold;
                if (GUI.Button(restartRect, "RESTART", btnStyle))
                {
                    RestartGame();
                }
            }

            // 5. Tombol QUIT (Asset UI baru)
            Rect quitRect = new Rect((screenW - btnW) * 0.5f, restartRect.yMax + 12f, btnW, btnH);
            bool isQuitHovered = quitRect.Contains(mousePos);

            if (quitButtonTexture != null)
            {
                Rect drawQuitRect = isQuitHovered
                    ? new Rect(quitRect.x - 3f, quitRect.y - 1f, quitRect.width + 6f, quitRect.height + 2f)
                    : quitRect;

                Color prevColor = GUI.color;
                if (isQuitHovered) GUI.color = new Color(1.1f, 1.1f, 1.1f, 1f);
                GUI.DrawTexture(drawQuitRect, quitButtonTexture, ScaleMode.StretchToFill, true);
                GUI.color = prevColor;

                if (GUI.Button(quitRect, GUIContent.none, GUIStyle.none))
                {
                    QuitGame();
                }
            }
            else
            {
                GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
                btnStyle.fontSize = 18;
                btnStyle.fontStyle = FontStyle.Bold;
                if (GUI.Button(quitRect, "QUIT", btnStyle))
                {
                    QuitGame();
                }
            }
        }
    }
}
