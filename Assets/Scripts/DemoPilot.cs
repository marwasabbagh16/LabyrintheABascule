using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Pilote automatique pour enregistrer la vidéo : calcule un chemin (Dijkstra) jusqu'à
/// l'arrivée en évitant les trous, et pilote le plateau.
/// Niveau 1 : tombe volontairement dans un trou (démo du respawn), puis ouvre la pause.
/// F2 : bascule entre pilote automatique et jeu manuel.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class DemoPilot : MonoBehaviour
{
    [SerializeField] private BoardTilt board;
    [SerializeField] private string[] map;
    [SerializeField] private bool autoPlay = true;
    [SerializeField] private float maxSpeed = 1.8f;
    [SerializeField] private float gain = 0.6f;

    private static bool didFall, pauseShown;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { didFall = false; pauseShown = false; }

    private Rigidbody rb;
    private PauseMenu pauseMenu;
    private GameManager gm;
    private InputAction toggle;
    private int rows, cols;
    private Vector2Int goal;
    private bool useHole;

    private Vector2Int cachedCur = new Vector2Int(-1, -1), cachedDest, cachedNext;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (board == null) Debug.LogError($"{name} : 'board' non assigné.", this);
        if (map == null || map.Length == 0) { Debug.LogError($"{name} : 'map' vide.", this); enabled = false; return; }
        rows = map.Length; cols = map[0].Length;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (map[r][c] == 'G') goal = new Vector2Int(c, r);
        toggle = new InputAction("ToggleDemo", InputActionType.Button, "<Keyboard>/f2");
    }

    private void OnEnable() => toggle.Enable();
    private void OnDisable() => toggle.Disable();
    private void OnDestroy() => toggle.Dispose();

    private void Start()
    {
        gm = GameManager.Instance;
        pauseMenu = FindFirstObjectByType<PauseMenu>();
        useHole = !didFall && gm != null && gm.LevelIndex == 0;
    }

    private void Update()
    {
        if (toggle.WasPressedThisFrame()) autoPlay = !autoPlay;
        board.UseExternalInput = autoPlay;
        if (!autoPlay) return;

        board.ExternalInput = ComputeInput();

        if (useHole && transform.position.y < -0.25f) { didFall = true; useHole = false; }
        if (didFall && !pauseShown && pauseMenu != null)
        {
            pauseShown = true;
            StartCoroutine(PauseDemo());
        }
    }

    private IEnumerator PauseDemo()
    {
        yield return new WaitForSecondsRealtime(2.5f);
        pauseMenu.Pause();
        yield return new WaitForSecondsRealtime(4f);
        pauseMenu.Resume();
    }

    private Vector3 CellLocal(Vector2Int cell) =>
        new Vector3(cell.x - (cols - 1) / 2f, 0f, (rows - 1) / 2f - cell.y);

    private Vector2 ComputeInput()
    {
        Transform bt = board.transform;
        Vector3 lp = bt.InverseTransformPoint(transform.position);
        var cur = new Vector2Int(
            Mathf.Clamp(Mathf.RoundToInt(lp.x + (cols - 1) / 2f), 0, cols - 1),
            Mathf.Clamp(Mathf.RoundToInt((rows - 1) / 2f - lp.z), 0, rows - 1));

        Vector2Int dest = useHole ? NearestHole(cur) : goal;
        if (cur != cachedCur || dest != cachedDest)
        {
            cachedNext = NextStep(cur, dest);
            cachedCur = cur; cachedDest = dest;
        }

        Vector3 target = CellLocal(cachedNext);
        Vector2 toTarget = new Vector2(target.x - lp.x, target.z - lp.z);
        Vector3 vl = bt.InverseTransformDirection(rb.linearVelocity);
        Vector2 v = new Vector2(vl.x, vl.z);

        Vector2 desired = toTarget.sqrMagnitude > 0.0001f
            ? toTarget.normalized * Mathf.Min(maxSpeed, toTarget.magnitude * 2.5f)
            : Vector2.zero;
        return Vector2.ClampMagnitude((desired - v) * gain, 1f);
    }

    private Vector2Int NearestHole(Vector2Int from)
    {
        Vector2Int best = goal;
        int bestD = int.MaxValue;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (map[r][c] == 'O')
                {
                    int d = Mathf.Abs(c - from.x) + Mathf.Abs(r - from.y);
                    if (d < bestD) { bestD = d; best = new Vector2Int(c, r); }
                }
        return best;
    }

    private bool NearHole(int r, int c)
    {
        for (int dr = -1; dr <= 1; dr++)
            for (int dc = -1; dc <= 1; dc++)
            {
                int nr = r + dr, nc = c + dc;
                if (nr < 0 || nc < 0 || nr >= rows || nc >= cols) continue;
                if (map[nr][nc] == 'O') return true;
            }
        return false;
    }

    private static readonly Vector2Int[] Dirs =
        { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };

    // Dijkstra sur la grille ; retourne la prochaine case à viser.
    private Vector2Int NextStep(Vector2Int from, Vector2Int to)
    {
        if (from == to) return to;
        int n = rows * cols;
        var dist = new float[n];
        var prev = new int[n];
        var done = new bool[n];
        for (int i = 0; i < n; i++) { dist[i] = float.MaxValue; prev[i] = -1; }
        int s = from.y * cols + from.x, t = to.y * cols + to.x;
        dist[s] = 0f;

        while (true)
        {
            int u = -1; float best = float.MaxValue;
            for (int i = 0; i < n; i++)
                if (!done[i] && dist[i] < best) { best = dist[i]; u = i; }
            if (u < 0) break;
            done[u] = true;
            if (u == t) break;

            int ur = u / cols, uc = u % cols;
            foreach (var d in Dirs)
            {
                int nr = ur + d.y, nc = uc + d.x;
                if (nr < 0 || nc < 0 || nr >= rows || nc >= cols) continue;
                char ch = map[nr][nc];
                if (ch == '#') continue;
                if (ch == 'O' && !(nr == to.y && nc == to.x)) continue;
                float cost = 1f + (NearHole(nr, nc) ? 4f : 0f);
                int v = nr * cols + nc;
                if (dist[u] + cost < dist[v]) { dist[v] = dist[u] + cost; prev[v] = u; }
            }
        }

        if (prev[t] < 0) return from;
        int cur = t;
        while (prev[cur] != s && prev[cur] >= 0) cur = prev[cur];
        return new Vector2Int(cur % cols, cur / cols);
    }
}
