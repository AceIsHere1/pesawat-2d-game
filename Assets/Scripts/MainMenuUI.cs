using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MainMenuUI : MonoBehaviour
{
    [Header("Scene Configuration")]
    [SerializeField] private string gameplaySceneName = "GameplayScene";

    [Header("Main Menu UI References")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [Header("Settings UI References (Placeholder)")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button settingsBackButton;

    [Header("Settings UI Asset")]
    [SerializeField] private Texture2D settingsUITexture;
    [SerializeField] private Texture2D settingsKnobTexture;

    [Header("UI Sprites")]
    [SerializeField] private Sprite playSprite;
    [SerializeField] private Sprite settingsSprite;
    [SerializeField] private Sprite quitSprite;
    [SerializeField] private Sprite logoSprite;
    [SerializeField] private Sprite bgSprite;

    [Header("Disclaimer Screen Configuration")]
    [SerializeField] private Texture2D disclaimerTexture;
    [SerializeField] private Sprite disclaimerSprite;
    [SerializeField] private float disclaimerFadeInDuration = 0.5f;
    [SerializeField] private float disclaimerDuration = 4.5f;
    [SerializeField] private float disclaimerFadeDuration = 1.5f;
    [SerializeField] private bool allowSkipDisclaimer = true;
    [SerializeField] private float minSkipDelay = 2.0f;
    [SerializeField] private bool showDisclaimerOnlyOnce = false;

    private static bool _hasDisclaimerBeenShown = false;
    private bool _isDisclaimerActive = true;
    private float _disclaimerTimer = 0f;
    private float _disclaimerAlpha = 0f;
    private bool _disclaimerFadingOut = false;
    private int _startFrameCount = 0;

    private RectTransform _playRect;
    private RectTransform _settingsRect;
    private RectTransform _quitRect;
    private RectTransform _backRect;

    private Vector3 _playOriginalScale = Vector3.one;
    private Vector3 _settingsOriginalScale = Vector3.one;
    private Vector3 _quitOriginalScale = Vector3.one;
    private Vector3 _backOriginalScale = Vector3.one;

    private bool _isSettingsOpen = false;
    private bool _isDraggingSlider = false;
    private float _lastNonZeroVolume = 0.65f;
    private static Texture2D _pixelTexture;

    // Placeholder settings state
    private float _volume = 0.8f;
    private bool _sfxEnabled = true;

    private void Awake()
    {
        Time.timeScale = 1f;

        // 0. Putar BGM gameplay di lobby / main menu
        BGMManager bgm = BGMManager.EnsureInstance();
        if (bgm != null)
        {
            _volume = bgm.GetVolume();
        }

        // 1. Pastikan Canvas dan EventSystem siap
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas != null && canvas.transform.localScale == Vector3.zero)
        {
            canvas.transform.localScale = Vector3.one;
        }

        EventSystem es = FindAnyObjectByType<EventSystem>();
        if (es == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            es = esObj.AddComponent<EventSystem>();
            var module = esObj.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }
        else
        {
            var module = es.GetComponent<InputSystemUIInputModule>();
            if (module != null)
            {
                module.AssignDefaultActions();
            }
        }

        // 2. Load sprites dari Resources jika belum di-assign
        if (playSprite == null) playSprite = Resources.Load<Sprite>("Neon Pixel-Art PLAY Button");
        if (settingsSprite == null) settingsSprite = Resources.Load<Sprite>("Neon Blue Settings Button");
        if (quitSprite == null) quitSprite = Resources.Load<Sprite>("Futuristic Neon QUIT Button");
        if (logoSprite == null) logoSprite = Resources.Load<Sprite>("Galactic Jet Shooter Logo");
        if (bgSprite == null) bgSprite = Resources.Load<Sprite>("Retro Pixel-Art Space Odyssey");
        if (settingsUITexture == null)
        {
            Sprite s = Resources.Load<Sprite>("Neon Sci-Fi Volume Settings UI");
            if (s != null) settingsUITexture = s.texture;
        }
        if (settingsKnobTexture == null)
        {
            Sprite s = Resources.Load<Sprite>("Neon Sci-Fi Volume Knob");
            if (s != null) settingsKnobTexture = s.texture;
        }

        // 2b. Inisialisasi Disclaimer Screen
        if (showDisclaimerOnlyOnce && _hasDisclaimerBeenShown)
        {
            _isDisclaimerActive = false;
            _disclaimerAlpha = 0f;
        }
        else
        {
            if (disclaimerTexture == null && disclaimerSprite != null)
            {
                disclaimerTexture = disclaimerSprite.texture;
            }

            if (disclaimerTexture == null)
            {
                disclaimerTexture = Resources.Load<Texture2D>("Disclaimer");
            }

            if (disclaimerTexture == null)
            {
                Sprite s = Resources.Load<Sprite>("Disclaimer");
                if (s != null) disclaimerTexture = s.texture;
            }

            if (disclaimerTexture == null)
            {
                Sprite[] allSprites = Resources.LoadAll<Sprite>("Disclaimer");
                if (allSprites != null && allSprites.Length > 0 && allSprites[0] != null)
                {
                    disclaimerTexture = allSprites[0].texture;
                }
            }

            // Fallback: Muat langsung dari file gambar di disk jika Unity Resources belum merefresh
            if (disclaimerTexture == null)
            {
                string[] checkPaths = new string[]
                {
                    System.IO.Path.Combine(Application.dataPath, "Background", "Disclaimer.jpg"),
                    System.IO.Path.Combine(Application.dataPath, "Resources", "Disclaimer.jpg")
                };

                foreach (string path in checkPaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        try
                        {
                            byte[] fileData = System.IO.File.ReadAllBytes(path);
                            Texture2D directTex = new Texture2D(2, 2, TextureFormat.RGB24, false);
                            if (directTex.LoadImage(fileData))
                            {
                                directTex.name = "Disclaimer_Direct";
                                disclaimerTexture = directTex;
                                Debug.Log($"[MainMenuUI] Disclaimer berhasil dimuat langsung dari disk: {path} ({directTex.width}x{directTex.height})");
                                break;
                            }
                        }
                        catch (System.Exception ex)
                        {
                            Debug.LogWarning($"[MainMenuUI] Gagal membaca gambar dari '{path}': {ex.Message}");
                        }
                    }
                }
            }

            if (disclaimerTexture == null)
            {
                Debug.LogWarning("[MainMenuUI] Gambar Disclaimer tidak ditemukan di Inspector, Resources, maupun disk. Melewati disclaimer.");
                _isDisclaimerActive = false;
                _disclaimerAlpha = 0f;
            }
            else
            {
                Debug.Log($"[MainMenuUI] Disclaimer siap ditampilkan: {disclaimerTexture.name} ({disclaimerTexture.width}x{disclaimerTexture.height}).");
                _isDisclaimerActive = true;
                _disclaimerTimer = 0f;
                _disclaimerAlpha = 0f; // Mulai dari 0 agar terjadi fade-in halus
                _disclaimerFadingOut = false;
                _hasDisclaimerBeenShown = true;
                _startFrameCount = 0;
            }
        }

        // 3. Cari tombol & panel jika belum di-assign di Inspector
        if (menuPanel == null)
        {
            menuPanel = GameObject.Find("MenuPanel");
        }

        if (playButton == null)
        {
            GameObject playObj = GameObject.Find("PlayButton");
            if (playObj != null) playButton = playObj.GetComponent<Button>();
        }

        if (settingsButton == null)
        {
            GameObject setObj = GameObject.Find("SettingsButton");
            if (setObj != null) settingsButton = setObj.GetComponent<Button>();
        }

        if (quitButton == null)
        {
            GameObject quitObj = GameObject.Find("QuitButton");
            if (quitObj != null) quitButton = quitObj.GetComponent<Button>();
        }

        if (settingsPanel == null)
        {
            settingsPanel = GameObject.Find("SettingsPanel");
        }

        if (settingsBackButton == null && settingsPanel != null)
        {
            Transform backObj = settingsPanel.transform.Find("BackButton");
            if (backObj != null) settingsBackButton = backObj.GetComponent<Button>();
        }

        // 4. Pastikan sprite terpasang pada tombol
        ApplySpriteToButton(playButton, playSprite);
        ApplySpriteToButton(settingsButton, settingsSprite);
        ApplySpriteToButton(quitButton, quitSprite);

        // 5. Simpan RectTransform dan skala original untuk animasi hover
        if (playButton != null)
        {
            _playRect = playButton.GetComponent<RectTransform>();
            _playOriginalScale = _playRect.localScale;
        }

        if (settingsButton != null)
        {
            _settingsRect = settingsButton.GetComponent<RectTransform>();
            _settingsOriginalScale = _settingsRect.localScale;
        }

        if (quitButton != null)
        {
            _quitRect = quitButton.GetComponent<RectTransform>();
            _quitOriginalScale = _quitRect.localScale;
        }

        if (settingsBackButton != null)
        {
            _backRect = settingsBackButton.GetComponent<RectTransform>();
            _backOriginalScale = _backRect.localScale;
        }

        // Pastikan settings panel awalnya tersembunyi
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    private void Start()
    {
        // Hubungkan event onClick
        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(PlayGame);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveAllListeners();
            settingsButton.onClick.AddListener(OpenSettings);
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitGame);
        }

        if (settingsBackButton != null)
        {
            settingsBackButton.onClick.RemoveAllListeners();
            settingsBackButton.onClick.AddListener(CloseSettings);
        }

        // Sembunyikan panel menu utama selama disclaimer berlangsung
        if (_isDisclaimerActive && menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
    }

    private void ApplySpriteToButton(Button btn, Sprite sprite)
    {
        if (btn == null || sprite == null) return;

        Image img = btn.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = sprite;
            img.color = Color.white;
            img.type = Image.Type.Simple;
            img.preserveAspect = true;
        }

        // Kosongkan teks di dalam tombol jika tombol sudah menggunakan gambar neon berteks
        Text txt = btn.GetComponentInChildren<Text>();
        if (txt != null)
        {
            txt.text = "";
        }
    }

    private void UpdateDisclaimer(Keyboard kb, Mouse mouse)
    {
        // 1. Lewati frame-frame inisialisasi awal saat scene baru loading agar tidak terkena lonjakan delta time
        if (_startFrameCount < 10)
        {
            _startFrameCount++;
            return;
        }

        // Batasi delta time maksimal 0.05s agar lag startup tidak memotong durasi tampil
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);

        // 2. Fitur Skip: Hanya boleh skip setelah disclaimer tampil minimal minSkipDelay (2 detik),
        //    sehingga klik mouse saat menekan Play di Unity Editor tidak akan men-skip disclaimer secara tidak sengaja.
        if (allowSkipDisclaimer && !_disclaimerFadingOut && _disclaimerTimer >= minSkipDelay)
        {
            bool keyPressed = kb != null && (kb.anyKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame);
            bool mouseClicked = mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame);

            if (keyPressed || mouseClicked)
            {
                _disclaimerFadingOut = true;
                _disclaimerTimer = Mathf.Max(_disclaimerTimer, disclaimerDuration);
            }
        }

        _disclaimerTimer += dt;

        // 3. Fase Animasi: Fade-In (0 -> 1), Tampil Penuh (1), dan Fade-Out (1 -> 0)
        if (_disclaimerTimer < disclaimerFadeInDuration)
        {
            // Fade-In halus dari hitam
            float inProgress = Mathf.Clamp01(_disclaimerTimer / Mathf.Max(0.05f, disclaimerFadeInDuration));
            _disclaimerAlpha = inProgress;
        }
        else if (_disclaimerTimer < disclaimerDuration)
        {
            // Tampil penuh: player membaca gambar disclaimer dengan nyaman
            _disclaimerAlpha = 1f;
        }
        else
        {
            // Fade-Out halus ke Main Menu
            _disclaimerFadingOut = true;
            float fadeElapsed = _disclaimerTimer - disclaimerDuration;
            float progress = Mathf.Clamp01(fadeElapsed / Mathf.Max(0.1f, disclaimerFadeDuration));
            _disclaimerAlpha = 1f - progress;

            // Aktifkan panel menu utama saat disclaimer mulai memudar agar terjadi transisi crossfade yang mulus
            if (menuPanel != null && !menuPanel.activeSelf && progress > 0.05f)
            {
                menuPanel.SetActive(true);
            }

            if (progress >= 1f)
            {
                _isDisclaimerActive = false;
                _disclaimerAlpha = 0f;
                if (menuPanel != null && !menuPanel.activeSelf)
                {
                    menuPanel.SetActive(true);
                }
            }
        }
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;

        // --- 0. Disclaimer Screen Transition ---
        if (_isDisclaimerActive)
        {
            UpdateDisclaimer(kb, mouse);
            return;
        }

        // --- 1. Keyboard Shortcuts ---
        if (kb != null)
        {
            if (_isSettingsOpen)
            {
                // Jika menu setting sedang terbuka, tekan Escape atau Backspace untuk kembali
                if (kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame)
                {
                    CloseSettings();
                    return;
                }
                if (kb.leftArrowKey.wasPressedThisFrame || kb.minusKey.wasPressedThisFrame)
                {
                    _volume = Mathf.Clamp01(_volume - 0.05f);
                    if (BGMManager.Instance != null) BGMManager.Instance.SetVolume(_volume);
                }
                else if (kb.rightArrowKey.wasPressedThisFrame || kb.equalsKey.wasPressedThisFrame)
                {
                    _volume = Mathf.Clamp01(_volume + 0.05f);
                    if (BGMManager.Instance != null) BGMManager.Instance.SetVolume(_volume);
                }
                else if (kb.mKey.wasPressedThisFrame)
                {
                    ToggleMute();
                }
            }
            else
            {
                // Main Menu shortcuts
                if (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame)
                {
                    PlayGame();
                    return;
                }
                if (kb.sKey.wasPressedThisFrame)
                {
                    OpenSettings();
                    return;
                }
                if (kb.escapeKey.wasPressedThisFrame || kb.qKey.wasPressedThisFrame)
                {
                    QuitGame();
                    return;
                }
            }
        }

        // --- 2. Mouse Interaktif (Hover Animation & Click Detection) ---
        if (mouse != null)
        {
            Vector2 mousePos = mouse.position.ReadValue();

            if (_isSettingsOpen)
            {
                // Hover di tombol Back pada panel setting
                bool isOverBack = _backRect != null && RectTransformUtility.RectangleContainsScreenPoint(_backRect, mousePos);
                if (_backRect != null)
                {
                    Vector3 target = isOverBack ? _backOriginalScale * 1.08f : _backOriginalScale;
                    _backRect.localScale = Vector3.Lerp(_backRect.localScale, target, Time.unscaledDeltaTime * 15f);
                }

                if (mouse.leftButton.wasPressedThisFrame && isOverBack)
                {
                    CloseSettings();
                    return;
                }
            }
            else
            {
                // Hover di tombol main menu
                bool isOverPlay = _playRect != null && RectTransformUtility.RectangleContainsScreenPoint(_playRect, mousePos);
                bool isOverSettings = _settingsRect != null && RectTransformUtility.RectangleContainsScreenPoint(_settingsRect, mousePos);
                bool isOverQuit = _quitRect != null && RectTransformUtility.RectangleContainsScreenPoint(_quitRect, mousePos);

                // EventSystem raycast fallback
                if (!isOverPlay && !isOverSettings && !isOverQuit && EventSystem.current != null)
                {
                    PointerEventData pointerData = new PointerEventData(EventSystem.current) { position = mousePos };
                    List<RaycastResult> hits = new List<RaycastResult>();
                    EventSystem.current.RaycastAll(pointerData, hits);
                    for (int i = 0; i < hits.Count; i++)
                    {
                        GameObject hitObj = hits[i].gameObject;
                        if (hitObj == null) continue;

                        if (hitObj == playButton?.gameObject || (playButton != null && hitObj.transform.IsChildOf(playButton.transform)))
                            isOverPlay = true;
                        if (hitObj == settingsButton?.gameObject || (settingsButton != null && hitObj.transform.IsChildOf(settingsButton.transform)))
                            isOverSettings = true;
                        if (hitObj == quitButton?.gameObject || (quitButton != null && hitObj.transform.IsChildOf(quitButton.transform)))
                            isOverQuit = true;
                    }
                }

                // Animasi Hover scale
                if (_playRect != null)
                {
                    Vector3 target = isOverPlay ? _playOriginalScale * 1.06f : _playOriginalScale;
                    _playRect.localScale = Vector3.Lerp(_playRect.localScale, target, Time.unscaledDeltaTime * 15f);
                }

                if (_settingsRect != null)
                {
                    Vector3 target = isOverSettings ? _settingsOriginalScale * 1.06f : _settingsOriginalScale;
                    _settingsRect.localScale = Vector3.Lerp(_settingsRect.localScale, target, Time.unscaledDeltaTime * 15f);
                }

                if (_quitRect != null)
                {
                    Vector3 target = isOverQuit ? _quitOriginalScale * 1.06f : _quitOriginalScale;
                    _quitRect.localScale = Vector3.Lerp(_quitRect.localScale, target, Time.unscaledDeltaTime * 15f);
                }

                // Klik Mouse
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    if (isOverPlay)
                    {
                        PlayGame();
                        return;
                    }
                    if (isOverSettings)
                    {
                        OpenSettings();
                        return;
                    }
                    if (isOverQuit)
                    {
                        QuitGame();
                        return;
                    }
                }
            }
        }
    }

    public void PlayGame()
    {
        Debug.Log("[MainMenuUI] Memulai permainan... Memuat GameplayScene.");
        Time.timeScale = 1f;

        try
        {
            SceneManager.LoadScene(gameplaySceneName);
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[MainMenuUI] Gagal memuat '{gameplaySceneName}' ({ex.Message}), mencoba lewat indeks 1...");
            if (SceneManager.sceneCountInBuildSettings > 1)
            {
                SceneManager.LoadScene(1);
            }
            else
            {
                SceneManager.LoadScene(0);
            }
        }
    }

    public void OpenSettings()
    {
        Debug.Log("[MainMenuUI] Membuka menu Pengaturan (Settings)...");
        _isSettingsOpen = true;

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false); // Nonaktifkan UGUI placeholder agar UI neon aset baru tampil bersih
        }

        if (menuPanel != null)
        {
            // Sembunyikan panel menu utama agar tampilan setting bersih
            menuPanel.SetActive(false);
        }
    }

    public void CloseSettings()
    {
        Debug.Log("[MainMenuUI] Menutup menu Pengaturan, kembali ke Main Menu.");
        _isSettingsOpen = false;
        _isDraggingSlider = false;

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (menuPanel != null)
        {
            menuPanel.SetActive(true);
        }
    }

    public void ToggleMute()
    {
        if (_volume > 0.005f)
        {
            _lastNonZeroVolume = _volume;
            _volume = 0f;
        }
        else
        {
            _volume = _lastNonZeroVolume > 0.05f ? _lastNonZeroVolume : 0.65f;
        }

        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.SetVolume(_volume);
        }
    }

    private static void DrawSolidRect(Rect rect, Color color)
    {
        if (_pixelTexture == null)
        {
            _pixelTexture = new Texture2D(1, 1);
            _pixelTexture.SetPixel(0, 0, Color.white);
            _pixelTexture.Apply();
        }
        Color prevColor = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, _pixelTexture);
        GUI.color = prevColor;
    }

    public void QuitGame()
    {
        Debug.Log("[MainMenuUI] Keluar dari permainan.");
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnGUI()
    {
        float screenW = Screen.width;
        float screenH = Screen.height;

        // --- 0. Render Disclaimer Screen Transition ---
        if (_isDisclaimerActive)
        {
            GUI.depth = -5000; // Selalu di layer paling depan di atas seluruh elemen Canvas

            // Latar belakang hitam yang menutupi layar dan memudar bersama disclaimer
            DrawSolidRect(new Rect(0, 0, screenW, screenH), new Color(0f, 0f, 0f, Mathf.Max(0.01f, _disclaimerAlpha)));

            if (disclaimerTexture != null && _disclaimerAlpha > 0.005f)
            {
                // Gambar disclaimer sesuai aspek rasio aslinya (2752 x 1536 ~ 16:9)
                float imgAspect = (disclaimerTexture.height > 0) ? (float)disclaimerTexture.width / disclaimerTexture.height : (16f / 9f);
                float screenAspect = screenW / Mathf.Max(1f, screenH);

                float drawW, drawH, drawX, drawY;
                if (screenAspect > imgAspect)
                {
                    // Layar lebih lebar dari gambar (fit tinggi, pilar di kiri-kanan)
                    drawH = screenH;
                    drawW = drawH * imgAspect;
                    drawX = (screenW - drawW) * 0.5f;
                    drawY = 0f;
                }
                else
                {
                    // Layar lebih tinggi dari gambar (fit lebar, letterbox di atas-bawah)
                    drawW = screenW;
                    drawH = drawW / imgAspect;
                    drawX = 0f;
                    drawY = (screenH - drawH) * 0.5f;
                }

                Color prevColor = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, _disclaimerAlpha);
                GUI.DrawTexture(new Rect(drawX, drawY, drawW, drawH), disclaimerTexture, ScaleMode.StretchToFill, true);

                // Teks petunjuk skip halus di bawah layar (hanya muncul setelah player membaca minimal minSkipDelay detik)
                if (allowSkipDisclaimer && !_disclaimerFadingOut && _disclaimerTimer >= minSkipDelay)
                {
                    GUIStyle skipStyle = new GUIStyle(GUI.skin.label);
                    skipStyle.alignment = TextAnchor.LowerCenter;
                    skipStyle.fontSize = Mathf.Max(12, Mathf.RoundToInt(screenH * 0.022f));
                    skipStyle.fontStyle = FontStyle.Normal;
                    skipStyle.normal.textColor = new Color(0.7f, 0.85f, 1f, _disclaimerAlpha * 0.55f);
                    GUI.Label(new Rect(0, screenH - 45f, screenW, 35f), "[ Press Any Key or Click to Skip ]", skipStyle);
                }

                GUI.color = prevColor;
            }

            return;
        }

        if (!_isSettingsOpen) return;

        // 1. Overlay redup transparan di seluruh layar (dim backdrop)
        DrawSolidRect(new Rect(0, 0, screenW, screenH), new Color(0.01f, 0.02f, 0.06f, 0.88f));

        // 2. Render UI Pengaturan menggunakan Aset Baru (Neon Sci-Fi Volume Settings UI)
        if (settingsUITexture != null)
        {
            // Proporsi aspek rasio asli 1672 x 941 (~16:9)
            float panelW = Mathf.Min(840f, screenW * 0.94f);
            float panelH = panelW * (941f / 1672f);
            float panelX = (screenW - panelW) * 0.5f;
            float panelY = (screenH - panelH) * 0.5f;
            Rect panelRect = new Rect(panelX, panelY, panelW, panelH);

            // Gambar tekstur utama UI aset baru
            GUI.DrawTexture(panelRect, settingsUITexture, ScaleMode.StretchToFill, true);

            float sx = panelW / 1672f;
            float sy = panelH / 941f;

            Vector2 mousePos = Event.current.mousePosition;
            Event e = Event.current;

            // --- A. Tombol Minus [-] ---
            Rect minusRect = new Rect(panelX + 146f * sx, panelY + 428f * sy, 141f * sx, 142f * sy);
            bool isMinusHover = minusRect.Contains(mousePos);
            if (isMinusHover)
            {
                DrawSolidRect(minusRect, new Color(0f, 0.85f, 1f, 0.18f));
            }
            if (GUI.Button(minusRect, GUIContent.none, GUIStyle.none))
            {
                _volume = Mathf.Clamp01(_volume - 0.05f);
                if (BGMManager.Instance != null) BGMManager.Instance.SetVolume(_volume);
            }

            // --- B. Tombol Plus [+] ---
            Rect plusRect = new Rect(panelX + 1406f * sx, panelY + 428f * sy, 142f * sx, 142f * sy);
            bool isPlusHover = plusRect.Contains(mousePos);
            if (isPlusHover)
            {
                DrawSolidRect(plusRect, new Color(0f, 0.85f, 1f, 0.18f));
            }
            if (GUI.Button(plusRect, GUIContent.none, GUIStyle.none))
            {
                _volume = Mathf.Clamp01(_volume + 0.05f);
                if (BGMManager.Instance != null) BGMManager.Instance.SetVolume(_volume);
            }

            // --- C. Ikon Speaker (Mute / Unmute) ---
            Rect speakerRect = new Rect(panelX + 304f * sx, panelY + 413f * sy, 174f * sx, 171f * sy);
            bool isSpeakerHover = speakerRect.Contains(mousePos);
            if (isSpeakerHover)
            {
                DrawSolidRect(speakerRect, new Color(0f, 0.85f, 1f, 0.14f));
            }
            if (GUI.Button(speakerRect, GUIContent.none, GUIStyle.none))
            {
                ToggleMute();
            }

            // --- D. Slider Bar & Knob (Volume BGM Dinamis) ---
            float trackStartX = panelX + 504f * sx;
            float trackEndX = panelX + 1215f * sx;
            float trackW = trackEndX - trackStartX;
            float fillY = panelY + 490f * sy;
            float fillH = 24f * sy;

            Rect trackClickZone = new Rect(panelX + 480f * sx, panelY + 440f * sy, 755f * sx, 105f * sy);
            bool isSliderHover = trackClickZone.Contains(mousePos);

            // Interaksi klik & seret (drag) pada slider
            if (e.type == EventType.MouseDown && trackClickZone.Contains(e.mousePosition))
            {
                _isDraggingSlider = true;
                _volume = Mathf.Clamp01((e.mousePosition.x - trackStartX) / trackW);
                if (BGMManager.Instance != null) BGMManager.Instance.SetVolume(_volume);
            }
            else if (e.type == EventType.MouseDrag && _isDraggingSlider)
            {
                _volume = Mathf.Clamp01((e.mousePosition.x - trackStartX) / trackW);
                if (BGMManager.Instance != null) BGMManager.Instance.SetVolume(_volume);
            }
            else if (e.type == EventType.MouseUp)
            {
                _isDraggingSlider = false;
            }

            // Hitung posisi horizontal knob saat ini
            float knobCenterX = trackStartX + trackW * _volume;

            // Gambar bar biru cyan terisi dari ujung kiri slider hingga posisi knob
            if (_volume > 0.005f)
            {
                float currentFillW = Mathf.Max(0f, knobCenterX - trackStartX);
                DrawSolidRect(new Rect(trackStartX, fillY, currentFillW, fillH), new Color(0f, 0.82f, 1f, 0.95f));
                // Efek kilau glossy di bagian atas bar
                DrawSolidRect(new Rect(trackStartX, fillY, currentFillW, fillH * 0.38f), new Color(0.65f, 0.98f, 1f, 0.70f));
            }

            // Gambar Knob slider menggunakan aset 'Neon Sci-Fi Volume Knob.png'
            float knobW = 46f * sx;
            float knobH = knobW * (92f / 72f); // Aspek rasio asli knob 72x92
            float knobCenterY = panelY + 502f * sy;
            Rect knobRect = new Rect(knobCenterX - knobW * 0.5f, knobCenterY - knobH * 0.5f, knobW, knobH);

            if (settingsKnobTexture != null)
            {
                Color prevColor = GUI.color;
                if (_isDraggingSlider || isSliderHover)
                {
                    GUI.color = new Color(1.15f, 1.15f, 1.15f, 1f);
                }
                GUI.DrawTexture(knobRect, settingsKnobTexture, ScaleMode.StretchToFill, true);
                GUI.color = prevColor;
            }
            else
            {
                // Fallback jika tekstur belum termuat
                Rect knobBorder = new Rect(knobCenterX - knobW * 0.5f, panelY + 474f * sy, knobW, knobH);
                Color knobColor = (_isDraggingSlider || isSliderHover) ? new Color(0.4f, 1f, 1f, 1f) : new Color(0f, 0.85f, 1f, 1f);
                DrawSolidRect(knobBorder, knobColor);
                Rect knobInner = new Rect(knobCenterX - (knobW - 6f * sx) * 0.5f, panelY + 477f * sy, knobW - 6f * sx, knobH - 6f * sy);
                DrawSolidRect(knobInner, new Color(0.92f, 0.98f, 1f, 1f));
            }

            // --- E. Badge Persentase Dinamis ---
            Rect badgeRect = new Rect(panelX + 1250f * sx, panelY + 465f * sy, 140f * sx, 72f * sy);
            GUIStyle badgeStyle = new GUIStyle(GUI.skin.label);
            badgeStyle.fontSize = Mathf.Max(12, Mathf.RoundToInt(22f * sy));
            badgeStyle.fontStyle = FontStyle.Bold;
            badgeStyle.alignment = TextAnchor.MiddleCenter;
            badgeStyle.normal.textColor = _volume > 0.005f ? new Color(0f, 0.95f, 1f) : new Color(0.6f, 0.6f, 0.6f);
            GUI.Label(badgeRect, $"{Mathf.RoundToInt(_volume * 100f)}%", badgeStyle);

            // --- F. Tombol << BACK ---
            Rect backRect = new Rect(panelX + 562f * sx, panelY + 616f * sy, 588f * sx, 142f * sy);
            bool isBackHover = backRect.Contains(mousePos);
            if (isBackHover)
            {
                DrawSolidRect(backRect, new Color(0f, 0.85f, 1f, 0.22f));
            }
            if (GUI.Button(backRect, GUIContent.none, GUIStyle.none))
            {
                CloseSettings();
            }

            // --- G. Petunjuk Bantuan Kontrol ---
            GUIStyle hintStyle = new GUIStyle(GUI.skin.label);
            hintStyle.fontSize = Mathf.Max(11, Mathf.RoundToInt(13f * sy));
            hintStyle.alignment = TextAnchor.MiddleCenter;
            hintStyle.normal.textColor = new Color(0.6f, 0.75f, 0.9f);
            GUI.Label(new Rect(panelX, panelRect.yMax + 6f, panelW, 24f), "Petunjuk: Klik atau geser bar | Tekan tombol [-] / [+] | Tekan [ESC] untuk kembali", hintStyle);
        }
        else
        {
            // Fallback jika tekstur belum termuat
            float boxW = 440f;
            float boxH = 340f;
            Rect centerRect = new Rect((screenW - boxW) / 2f, (screenH - boxH) / 2f, boxW, boxH);
            GUI.Box(centerRect, GUIContent.none);
            GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 24;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.normal.textColor = new Color(0f, 0.9f, 1f);
            GUI.Label(new Rect(centerRect.x, centerRect.y + 20, boxW, 35), "PENGATURAN (SETTINGS)", titleStyle);

            GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.fontSize = 16;
            labelStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(centerRect.x + 40, centerRect.y + 95, 120, 30), $"Volume: {Mathf.RoundToInt(_volume * 100)}%", labelStyle);
            float newVol = GUI.HorizontalSlider(new Rect(centerRect.x + 170, centerRect.y + 102, 220, 20), _volume, 0f, 1f);
            if (Mathf.Abs(newVol - _volume) > 0.001f)
            {
                _volume = newVol;
                if (BGMManager.Instance != null) BGMManager.Instance.SetVolume(_volume);
            }

            GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
            btnStyle.fontSize = 16;
            btnStyle.fontStyle = FontStyle.Bold;
            if (GUI.Button(new Rect(centerRect.x + 120, centerRect.y + 260, 200, 45), "KEMBALI", btnStyle))
            {
                CloseSettings();
            }
        }
    }
}
