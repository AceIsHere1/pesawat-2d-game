using UnityEngine;

public class GameScore : MonoBehaviour
{
    public static GameScore Instance { get; private set; }

    public int Score { get; private set; }
    public int HighScore { get; private set; }

    [Header("UI Texture")]
    [SerializeField] private Texture2D scoreTexture;

    // Faktor kesulitan (0.0 bertambah seiring skor, mempengaruhi kecepatan dan jumlah musuh/meteor)
    public float DifficultyFactor
    {
        get
        {
            return Mathf.Min(Score / 800f, 3.5f);
        }
    }

    private float _timeScoreAccumulator;
    private const string HighScoreKey = "JetShooter_HighScore";

    private void Awake()
    {
        Instance = this;
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        // Pastikan BGM gameplay berputar saat gameplay dimulai
        BGMManager.EnsureInstance();

        if (scoreTexture == null)
        {
            Sprite s = Resources.Load<Sprite>("UI Skor");
            if (s != null)
            {
                scoreTexture = s.texture;
            }
        }
    }

    private void Update()
    {
        // Tambahkan skor pasif seiring waktu bertahan hidup (+10 skor per detik)
        PlayerHealth player = FindAnyObjectByType<PlayerHealth>();
        if (player != null && !player.IsDead)
        {
            _timeScoreAccumulator += Time.deltaTime * 10f;
            if (_timeScoreAccumulator >= 1f)
            {
                int points = Mathf.FloorToInt(_timeScoreAccumulator);
                _timeScoreAccumulator -= points;
                AddScore(points);
            }
        }
    }

    public void AddScore(int points)
    {
        Score += points;
        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
        }
    }

    private void OnGUI()
    {
        float screenW = Screen.width;

        if (scoreTexture != null)
        {
            // Frame UI Skor dari asset (1102x276 ~ 4:1)
            float boxW = 260f;
            float boxH = 65f;
            Rect scoreRect = new Rect(screenW - boxW - 15, 15, boxW, boxH);
            GUI.DrawTexture(scoreRect, scoreTexture, ScaleMode.StretchToFill, true);

            // Kotak slot angka di bagian kanan banner (32% - 95% lebar banner)
            // Pas masuk ke dalam kotak LED hitam UI Skor tanpa menimpa kata SCORE/SKOR di sisi kiri
            float slotX = scoreRect.x + scoreRect.width * 0.32f;
            float slotW = scoreRect.width * 0.63f;
            float slotY = scoreRect.y + scoreRect.height * 0.28f;
            float slotH = scoreRect.height * 0.56f;

            // Tampilkan Angka Skor tepat di dalam slot LED gelap
            GUIStyle scoreValStyle = new GUIStyle(GUI.skin.label);
            scoreValStyle.fontSize = 21;
            scoreValStyle.fontStyle = FontStyle.Bold;
            scoreValStyle.alignment = TextAnchor.MiddleCenter;
            scoreValStyle.richText = true;
            scoreValStyle.normal.textColor = new Color(0f, 0.95f, 1f);

            GUI.Label(new Rect(slotX, slotY, slotW, slotH), $"{Score:D6}", scoreValStyle);

            // Tampilkan Skor Tertinggi (High Score) dan Tingkat Bahaya di bawah banner
            GUIStyle subStyle = new GUIStyle(GUI.skin.label);
            subStyle.fontSize = 13;
            subStyle.fontStyle = FontStyle.Bold;
            subStyle.alignment = TextAnchor.MiddleRight;
            subStyle.richText = true;
            subStyle.normal.textColor = new Color(0.85f, 0.85f, 0.85f);

            Rect highBox = new Rect(screenW - boxW - 15, scoreRect.y + boxH + 4, boxW, 20);
            GUI.Label(highBox, $"TERBAIK: <color=#ffdd00>{HighScore:D6}</color>", subStyle);

            int dangerLevel = 1 + Mathf.FloorToInt(DifficultyFactor * 1.5f);
            string dangerColor = dangerLevel == 1 ? "#00ff66" : (dangerLevel == 2 ? "#ffcc00" : (dangerLevel == 3 ? "#ff6600" : "#ff0033"));
            string dangerText = dangerLevel >= 4 ? "BAHAYA: EKSTREM!" : $"BAHAYA: LV.{dangerLevel}";
            Rect dangerBox = new Rect(screenW - boxW - 15, highBox.y + 20, boxW, 20);
            GUI.Label(dangerBox, $"<color={dangerColor}>{dangerText}</color>", subStyle);
        }
        else
        {
            // Fallback UI Skor di pojok kanan atas
            float boxW = 230;
            float boxH = 80;
            Rect scoreBox = new Rect(screenW - boxW - 15, 15, boxW, boxH);

            GUI.Box(scoreBox, GUIContent.none);

            GUIStyle scoreStyle = new GUIStyle(GUI.skin.label);
            scoreStyle.fontSize = 19;
            scoreStyle.fontStyle = FontStyle.Bold;
            scoreStyle.alignment = TextAnchor.MiddleRight;
            scoreStyle.richText = true;
            scoreStyle.normal.textColor = Color.white;

            GUI.Label(new Rect(scoreBox.x + 10, scoreBox.y + 8, scoreBox.width - 25, 26), $"SKOR: <color=#00e5ff>{Score:D6}</color>", scoreStyle);

            GUIStyle subStyle = new GUIStyle(scoreStyle);
            subStyle.fontSize = 13;
            subStyle.fontStyle = FontStyle.Normal;
            subStyle.normal.textColor = new Color(0.85f, 0.85f, 0.85f);
            GUI.Label(new Rect(scoreBox.x + 10, scoreBox.y + 34, scoreBox.width - 25, 20), $"TERBAIK: {HighScore:D6}", subStyle);

            int dangerLevel = 1 + Mathf.FloorToInt(DifficultyFactor * 1.5f);
            string dangerColor = dangerLevel == 1 ? "#00ff66" : (dangerLevel == 2 ? "#ffcc00" : (dangerLevel == 3 ? "#ff6600" : "#ff0033"));
            string dangerText = dangerLevel >= 4 ? "BAHAYA: EKSTREM!" : $"BAHAYA: LV.{dangerLevel}";
            GUI.Label(new Rect(scoreBox.x + 10, scoreBox.y + 54, scoreBox.width - 25, 20), $"<color={dangerColor}>{dangerText}</color>", subStyle);
        }
    }
}
