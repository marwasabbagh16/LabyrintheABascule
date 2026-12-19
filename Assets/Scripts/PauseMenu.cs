using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Menu pause : Time.timeScale = 0, boutons Reprendre / Recommencer / Quitter.</summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Text bestTimesText;

    public static bool IsPaused { get; private set; }

    private InputAction pause;
    private GameManager gm;

    private void Awake()
    {
        if (panel == null) Debug.LogError($"{name} : 'panel' non assigné.", this);
        if (resumeButton == null) Debug.LogError($"{name} : 'resumeButton' non assigné.", this);
        if (restartButton == null) Debug.LogError($"{name} : 'restartButton' non assigné.", this);
        if (quitButton == null) Debug.LogError($"{name} : 'quitButton' non assigné.", this);
        if (bestTimesText == null) Debug.LogError($"{name} : 'bestTimesText' non assigné.", this);

        pause = GameInput.CreatePause();
        resumeButton.onClick.AddListener(Resume);
        restartButton.onClick.AddListener(Restart);
        quitButton.onClick.AddListener(LevelLoader.Quit);

        IsPaused = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }

    private void Start() => gm = GameManager.Instance;

    private void OnEnable() => pause.Enable();
    private void OnDisable() => pause.Disable();

    private void OnDestroy()
    {
        pause.Dispose();
        if (IsPaused)
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }
    }

    private void Update()
    {
        if (!pause.WasPressedThisFrame()) return;
        if (gm != null && gm.IsFinished) return;
        if (IsPaused) Resume(); else Pause();
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        if (gm != null) bestTimesText.text = gm.BuildBestTimesText();
        panel.SetActive(true);
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);  // navigation manette
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }

    private void Restart()
    {
        Resume();
        LevelLoader.Reload();
    }
}
