using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// GameManager unique (DontDestroyOnLoad) : chrono, meilleurs temps (PlayerPrefs,
/// une clé par niveau) et enchaînement des niveaux. Les doublons des scènes suivantes
/// se détruisent eux-mêmes.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    /// <summary>(temps, nouveau record ?)</summary>
    public event Action<float, bool> LevelFinished;

    [SerializeField] private float gravity = 20f;
    [SerializeField] private float nextLevelDelay = 2.5f;

    private const string KeyPrefix = "BestTime_Level_";

    public float CurrentTime { get; private set; }
    public bool IsFinished { get; private set; }
    public int LevelIndex => SceneManager.GetActiveScene().buildIndex;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Physics.gravity = new Vector3(0f, -gravity, 0f);
        GoalTrigger.LevelCompleted += OnLevelCompleted;
        SceneManager.sceneLoaded += OnSceneLoaded;
        BeginLevel();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        GoalTrigger.LevelCompleted -= OnLevelCompleted;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => BeginLevel();

    private void BeginLevel()
    {
        CurrentTime = 0f;
        IsFinished = false;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (!IsFinished) CurrentTime += Time.deltaTime;   // 0 quand le jeu est en pause
    }

    private void OnLevelCompleted()
    {
        if (IsFinished) return;
        IsFinished = true;

        bool record = false;
        string key = KeyPrefix + LevelIndex;
        if (!PlayerPrefs.HasKey(key) || CurrentTime < PlayerPrefs.GetFloat(key))
        {
            PlayerPrefs.SetFloat(key, CurrentTime);
            PlayerPrefs.Save();
            record = true;
        }

        LevelFinished?.Invoke(CurrentTime, record);
        StartCoroutine(LoadNextAfterDelay());
    }

    private IEnumerator LoadNextAfterDelay()
    {
        yield return new WaitForSecondsRealtime(nextLevelDelay);
        LevelLoader.LoadNext();
    }

    public bool TryGetBestTime(int levelIndex, out float time)
    {
        string key = KeyPrefix + levelIndex;
        time = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetFloat(key) : 0f;
        return PlayerPrefs.HasKey(key);
    }

    public string BuildBestTimesText()
    {
        var sb = new System.Text.StringBuilder("Meilleurs temps\n");
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            sb.Append("Niveau ").Append(i + 1).Append(" : ");
            sb.AppendLine(TryGetBestTime(i, out float t) ? FormatTime(t) : "--");
        }
        return sb.ToString();
    }

    public static string FormatTime(float t)
    {
        int minutes = (int)(t / 60f);
        float seconds = t - minutes * 60f;
        return $"{minutes:00}:{seconds:00.00}";
    }
}
