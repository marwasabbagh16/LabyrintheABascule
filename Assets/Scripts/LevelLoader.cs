using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Chargement des scènes (liste des scènes du Build Profile).</summary>
public static class LevelLoader
{
    public static void LoadNext()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings) next = 0;
        SceneManager.LoadScene(next);
    }

    public static void Reload() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    public static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
