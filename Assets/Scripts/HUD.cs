using UnityEngine;
using UnityEngine.UI;

/// <summary>Affiche niveau, chrono, meilleur temps et message de fin de niveau.</summary>
public class HUD : MonoBehaviour
{
    [SerializeField] private Text levelText;
    [SerializeField] private Text timeText;
    [SerializeField] private Text bestText;
    [SerializeField] private Text messageText;

    private GameManager gm;

    private void Awake()
    {
        if (levelText == null) Debug.LogError($"{name} : 'levelText' non assigné.", this);
        if (timeText == null) Debug.LogError($"{name} : 'timeText' non assigné.", this);
        if (bestText == null) Debug.LogError($"{name} : 'bestText' non assigné.", this);
        if (messageText == null) Debug.LogError($"{name} : 'messageText' non assigné.", this);
    }

    private void Start()
    {
        gm = GameManager.Instance;
        if (gm == null)
        {
            Debug.LogError($"{name} : aucun GameManager dans la scène.", this);
            enabled = false;
            return;
        }
        gm.LevelFinished += OnLevelFinished;
        levelText.text = "Niveau " + (gm.LevelIndex + 1);
        messageText.text = "";
    }

    private void OnDestroy()
    {
        if (gm != null) gm.LevelFinished -= OnLevelFinished;
    }

    private void Update()
    {
        timeText.text = "Temps : " + GameManager.FormatTime(gm.CurrentTime);
        bestText.text = gm.TryGetBestTime(gm.LevelIndex, out float best)
            ? "Record : " + GameManager.FormatTime(best)
            : "Record : --";
    }

    private void OnLevelFinished(float time, bool record)
    {
        messageText.text = "Niveau terminé !\n" + GameManager.FormatTime(time)
                           + (record ? "\nNouveau record !" : "");
    }
}
