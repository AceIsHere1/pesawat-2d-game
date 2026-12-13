using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("BGM Settings")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] [Range(0f, 1f)] private float volume = 0.65f;
    [SerializeField] private bool loop = true;
    [SerializeField] private bool playOnAwake = true;

    private AudioSource _audioSource;

    /// <summary>
    /// Memastikan BGMManager selalu ada di scene mana pun, baik saat mulai dari Main Menu
    /// maupun saat langsung menekan Play di GameplayScene.
    /// </summary>
    public static BGMManager EnsureInstance()
    {
        if (Instance != null) return Instance;

        BGMManager existing = FindAnyObjectByType<BGMManager>();
        if (existing != null)
        {
            Instance = existing;
            return Instance;
        }

        GameObject obj = new GameObject("BGMManager");
        BGMManager manager = obj.AddComponent<BGMManager>();
        return manager;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
        }

        _audioSource.spatialBlend = 0f; // 2D Audio
        _audioSource.loop = loop;
        _audioSource.playOnAwake = false;

        if (bgmClip == null)
        {
            bgmClip = Resources.Load<AudioClip>("Starfighter_Rush_Dark_SciFi_Combat_BGM");
        }

        if (playOnAwake)
        {
            PlayBGM();
        }
    }

    public void PlayBGM()
    {
        if (bgmClip == null)
        {
            bgmClip = Resources.Load<AudioClip>("Starfighter_Rush_Dark_SciFi_Combat_BGM");
        }

        if (_audioSource == null)
        {
            _audioSource = GetComponent<AudioSource>();
            if (_audioSource == null) _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.spatialBlend = 0f;
            _audioSource.loop = loop;
        }

        _audioSource.clip = bgmClip;
        _audioSource.volume = volume;

        if (!_audioSource.isPlaying)
        {
            _audioSource.Play();
        }
    }

    public void StopBGM()
    {
        if (_audioSource != null && _audioSource.isPlaying)
        {
            _audioSource.Stop();
        }
    }

    public void PauseBGM()
    {
        if (_audioSource != null && _audioSource.isPlaying)
        {
            _audioSource.Pause();
        }
    }

    public void ResumeBGM()
    {
        if (_audioSource != null && !_audioSource.isPlaying)
        {
            _audioSource.UnPause();
        }
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (_audioSource != null)
        {
            _audioSource.volume = volume;
        }
    }

    public float GetVolume()
    {
        return volume;
    }
}
