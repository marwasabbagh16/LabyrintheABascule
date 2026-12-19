#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Génère automatiquement au premier lancement : matériaux, PhysicsMaterials,
/// 3 scènes (Niveau1..3), UI, et la liste des scènes du Build Profile.
/// Menu manuel : Tools > Labyrinthe > Générer le projet.
/// </summary>
[InitializeOnLoad]
public static class ProjectBuilder
{
    private const string ScenesDir = "Assets/Scenes";
    private const string MatDir = "Assets/Materials";
    private const string PhysDir = "Assets/Physics";

    // # mur  . sol  O trou  S départ  G arrivée  C point de passage
    private static readonly string[][] Levels =
    {
        new[] {
            "#############",
            "#S....#....G#",
            "#.....#.....#",
            "#..O..#..O..#",
            "#.....#.....#",
            "#.....#..O..#",
            "#..O..#.....#",
            "#.....C.....#",
            "#.....O.....#",
            "#############" },
        new[] {
            "###############",
            "#S....O.......#",
            "#.........O...#",
            "#############.#",
            "#.....O......C#",
            "#..O.......O..#",
            "#.#############",
            "#.......O.....#",
            "#..O....C..O.G#",
            "###############" },
        new[] {
            "#############",
            "#S.#....C#.G#",
            "#..#..#..#..#",
            "#O.#..#O.#O.#",
            "#..#.O#..#..#",
            "#..#..#.O#.O#",
            "#.O#..#..#..#",
            "#..#O.#..#..#",
            "#..#..#O.#O.#",
            "#....C#...C.#",
            "#############" },
    };

    private class Assets3
    {
        public Material floor, wall, start, checkpoint, goal, pit, ball;
        public PhysicsMaterial ballPhys, floorPhys, wallPhys;
    }

    static ProjectBuilder()
    {
        EditorApplication.delayCall += AutoRun;
    }

    private static void AutoRun()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(ScenesDir + "/Niveau1.unity")) return;
        if (EnsureInputHandler()) return;
        Build();
    }

    // Les scripts utilisent le nouveau Input System : on s'assure que la préférence est « Both ».
    private static bool EnsureInputHandler()
    {
        try
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets == null || assets.Length == 0)
            {
                Debug.LogWarning("Vérifiez Edit > Project Settings > Player > Active Input Handling = Both (ou Input System Package).");
                return false;
            }
            var so = new SerializedObject(assets[0]);
            var p = so.FindProperty("activeInputHandler");
            if (p == null || p.intValue == 1 || p.intValue == 2) return false;

            p.intValue = 2;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            if (EditorUtility.DisplayDialog("Labyrinthe à bascule",
                    "Le nouveau Input System doit être activé : Unity doit redémarrer (une seule fois).\nLes scènes seront générées au redémarrage.",
                    "Redémarrer", "Plus tard"))
            {
                EditorApplication.OpenProject(Directory.GetCurrentDirectory());
                return true;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Active Input Handling : réglez-le sur 'Both' à la main. " + e.Message);
        }
        return false;
    }

    [MenuItem("Tools/Labyrinthe/Générer le projet")]
    public static void Build()
    {
        Directory.CreateDirectory(ScenesDir);
        Directory.CreateDirectory(MatDir);
        Directory.CreateDirectory(PhysDir);
        AssetDatabase.Refresh();

        PlayerSettings.productName = "Labyrinthe à bascule";
        var a = CreateAssets();

        var paths = new List<string>();
        for (int i = 0; i < Levels.Length; i++)
            paths.Add(BuildLevel(i, Levels[i], a));

        // Liste des scènes (utilisée par le Build Profile actif)
        EditorBuildSettings.scenes = paths.Select(p => new EditorBuildSettingsScene(p, true)).ToArray();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(paths[0]);
        Debug.Log("Labyrinthe à bascule : 3 niveaux générés. Appuyez sur Play !");
    }

    // ---------------------------------------------------------------- assets
    private static Assets3 CreateAssets()
    {
        var a = new Assets3();
        a.floor = Mat("Sol", new Color(0.78f, 0.62f, 0.42f));
        a.wall = Mat("Mur", new Color(0.46f, 0.30f, 0.17f));
        a.start = Mat("Depart", new Color(0.25f, 0.5f, 0.95f));
        a.checkpoint = Mat("PointDePassage", new Color(0.98f, 0.82f, 0.2f));
        a.goal = Mat("Arrivee", new Color(0.25f, 0.8f, 0.35f));
        a.pit = Mat("Trou", new Color(0.03f, 0.03f, 0.04f));
        a.ball = Mat("Bille", new Color(0.82f, 0.84f, 0.9f));

        a.ballPhys = Phys("Bille", 0.15f, 0.15f, 0.6f);        // rebondissante, peu frottante
        a.floorPhys = Phys("Sol", 0.4f, 0.4f, 0.1f);
        a.wallPhys = Phys("Mur", 0.3f, 0.3f, 0.7f);
        return a;
    }

    private static Material Mat(string name, Color color)
    {
        string path = $"{MatDir}/{name}.mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var m = new Material(shader) { color = color };
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    private static PhysicsMaterial Phys(string name, float dyn, float stat, float bounce)
    {
        string path = $"{PhysDir}/{name}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
        if (existing != null) return existing;

        var pm = new PhysicsMaterial(name)
        {
            dynamicFriction = dyn,
            staticFriction = stat,
            bounciness = bounce,
            frictionCombine = PhysicsMaterialCombine.Average,
            bounceCombine = PhysicsMaterialCombine.Average
        };
        AssetDatabase.CreateAsset(pm, path);
        return pm;
    }

    // ---------------------------------------------------------------- niveau
    private static string BuildLevel(int index, string[] map, Assets3 a)
    {
        int rows = map.Length, cols = map[0].Length;
        foreach (var line in map)
            if (line.Length != cols) throw new System.Exception($"Niveau {index + 1} : lignes de longueurs différentes.");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.6f);

        Vector3 Cell(int r, int c) => new Vector3(c - (cols - 1) / 2f, 0f, (rows - 1) / 2f - r);

        // Lumière
        var lightGo = new GameObject("Directional Light");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.shadows = LightShadows.Soft;
        lightGo.transform.rotation = Quaternion.Euler(55f, -30f, 0f);

        // Caméra
        float camY = Mathf.Max(rows * 0.5f / 0.466f, cols * 0.5f / 0.84f) * 1.18f + 1.5f;
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        camGo.AddComponent<AudioListener>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.1f, 0.11f, 0.14f);
        cam.fieldOfView = 50f;
        camGo.transform.position = new Vector3(0f, camY, -camY * 0.17f);
        camGo.transform.rotation = Quaternion.Euler(80f, 0f, 0f);

        // Plateau (Rigidbody cinématique)
        var board = new GameObject("Board");
        var brb = board.AddComponent<Rigidbody>();
        brb.isKinematic = true;
        brb.useGravity = false;
        brb.interpolation = RigidbodyInterpolation.Interpolate;
        board.AddComponent<BoardTilt>();

        // Sol : bandes horizontales entre les trous
        for (int r = 0; r < rows; r++)
        {
            int c = 0;
            while (c < cols)
            {
                if (map[r][c] == 'O') { c++; continue; }
                int start = c;
                while (c < cols && map[r][c] != 'O') c++;
                int n = c - start;
                float x = (start + (c - 1)) / 2f - (cols - 1) / 2f;
                float z = (rows - 1) / 2f - r;
                Box(board.transform, "Sol", new Vector3(x, -0.2f, z), new Vector3(n, 0.4f, 1f), a.floor, a.floorPhys);
            }
        }

        // Murs : fusion gloutonne (horizontal ou vertical)
        var seen = new bool[rows, cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                if (map[r][c] != '#' || seen[r, c]) continue;
                int h = 0; while (c + h < cols && map[r][c + h] == '#' && !seen[r, c + h]) h++;
                int v = 0; while (r + v < rows && map[r + v][c] == '#' && !seen[r + v, c]) v++;
                int w, d;
                if (h >= v) { w = h; d = 1; } else { w = 1; d = v; }
                for (int i = 0; i < d; i++) for (int j = 0; j < w; j++) seen[r + i, c + j] = true;
                float x = c + (w - 1) / 2f - (cols - 1) / 2f;
                float z = (rows - 1) / 2f - (r + (d - 1) / 2f);
                Box(board.transform, "Mur", new Vector3(x, 0.4f, z), new Vector3(w, 0.8f, d), a.wall, a.wallPhys);
            }

        // Éléments : départ, trous, points de passage, arrivée
        Transform startT = null;
        var checkpointTransforms = new List<Transform>();
        int holeCount = 0;
        var cpGos = new List<GameObject>();

        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                Vector3 p = Cell(r, c);
                switch (map[r][c])
                {
                    case 'S':
                        startT = Box(board.transform, "Depart", p + Vector3.up * 0.011f, new Vector3(0.9f, 0.02f, 0.9f), a.start, null).transform;
                        break;
                    case 'C':
                    {
                        var cp = Trigger(board.transform, "Checkpoint_" + (cpGos.Count + 1), p, new Vector3(0f, 0.5f, 0f), new Vector3(0.9f, 1f, 0.9f));
                        Box(cp.transform, "Visuel", new Vector3(0f, 0.011f, 0f), new Vector3(0.9f, 0.02f, 0.9f), a.checkpoint, null);
                        cp.AddComponent<Checkpoint>();
                        SetInt(cp.GetComponent<Checkpoint>(), "index", cpGos.Count + 1);
                        cpGos.Add(cp);
                        break;
                    }
                    case 'G':
                    {
                        var g = Trigger(board.transform, "Arrivee", p, new Vector3(0f, 0.5f, 0f), new Vector3(0.8f, 1f, 0.8f));
                        Box(g.transform, "Visuel", new Vector3(0f, 0.011f, 0f), new Vector3(0.9f, 0.02f, 0.9f), a.goal, null);
                        g.AddComponent<GoalTrigger>();
                        break;
                    }
                    case 'O':
                    {
                        var h = Trigger(board.transform, "Hole_" + (++holeCount), p, new Vector3(0f, -0.25f, 0f), new Vector3(0.9f, 0.5f, 0.9f));
                        Box(h.transform, "Fond", new Vector3(0f, -0.4f, 0f), new Vector3(1f, 0.02f, 1f), a.pit, null);
                        h.AddComponent<HoleTrigger>();
                        break;
                    }
                }
            }

        if (startT == null) throw new System.Exception($"Niveau {index + 1} : pas de départ 'S'.");
        checkpointTransforms.Add(startT);
        checkpointTransforms.AddRange(cpGos.Select(g => g.transform));

        // Bille
        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Ball";
        ball.transform.localScale = Vector3.one * 0.6f;
        ball.transform.position = startT.position + Vector3.up * 0.5f;
        ball.GetComponent<Renderer>().sharedMaterial = a.ball;
        ball.GetComponent<Collider>().sharedMaterial = a.ballPhys;
        var rb = ball.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.linearDamping = 0.05f;
        rb.angularDamping = 0.1f;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        var respawn = ball.AddComponent<BallRespawn>();
        SetRefs(respawn, "checkpoints", checkpointTransforms.Cast<Object>().ToArray());

        // GameManager (les doublons se détruisent au chargement des niveaux suivants)
        new GameObject("GameManager").AddComponent<GameManager>();

        BuildUI();

        string path = $"{ScenesDir}/Niveau{index + 1}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    // ---------------------------------------------------------------- UI
    private static void BuildUI()
    {
        var es = new GameObject("EventSystem", typeof(EventSystem), typeof(UIInputBootstrap));

        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Vector2 tl = new Vector2(0, 1), c = new Vector2(0.5f, 0.5f);

        var hud = canvasGo.AddComponent<HUD>();
        var levelText = Text(canvasGo.transform, "LevelText", "Niveau", 44, TextAnchor.UpperLeft, tl, tl, new Vector2(40, -30), new Vector2(700, 60));
        var timeText = Text(canvasGo.transform, "TimeText", "Temps", 38, TextAnchor.UpperLeft, tl, tl, new Vector2(40, -90), new Vector2(700, 55));
        var bestText = Text(canvasGo.transform, "BestText", "Record", 32, TextAnchor.UpperLeft, tl, tl, new Vector2(40, -145), new Vector2(700, 50));
        var msgText = Text(canvasGo.transform, "MessageText", "", 72, TextAnchor.MiddleCenter, c, c, Vector2.zero, new Vector2(1400, 400));
        msgText.color = new Color(1f, 0.9f, 0.3f);
        SetRef(hud, "levelText", levelText);
        SetRef(hud, "timeText", timeText);
        SetRef(hud, "bestText", bestText);
        SetRef(hud, "messageText", msgText);

        // Menu pause
        var panel = new GameObject("PausePanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasGo.transform, false);
        var prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one;
        prt.offsetMin = Vector2.zero; prt.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);

        Text(panel.transform, "Titre", "PAUSE", 90, TextAnchor.MiddleCenter, c, c, new Vector2(0, 330), new Vector2(800, 120));
        var bests = Text(panel.transform, "MeilleursTemps", "", 36, TextAnchor.MiddleCenter, c, c, new Vector2(0, 160), new Vector2(800, 220));
        var resume = Button(panel.transform, "Reprendre", new Vector2(0, -50));
        var restart = Button(panel.transform, "Recommencer", new Vector2(0, -150));
        var quit = Button(panel.transform, "Quitter", new Vector2(0, -250));

        var pm = canvasGo.AddComponent<PauseMenu>();
        SetRef(pm, "panel", panel);
        SetRef(pm, "resumeButton", resume);
        SetRef(pm, "restartButton", restart);
        SetRef(pm, "quitButton", quit);
        SetRef(pm, "bestTimesText", bests);
        panel.SetActive(false);
    }

    private static Text Text(Transform parent, string name, string content, int size, TextAnchor align,
        Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 sizeDelta)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = sizeDelta;
        var t = go.GetComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = content;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        t.raycastTarget = false;
        return t;
    }

    private static Button Button(Transform parent, string label, Vector2 pos)
    {
        var go = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(460, 80);
        go.GetComponent<Image>().color = new Color(0.22f, 0.24f, 0.32f);
        var t = Text(go.transform, "Label", label, 44, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460, 80));
        return go.GetComponent<Button>();
    }

    // ---------------------------------------------------------------- helpers
    private static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, PhysicsMaterial pm)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (pm != null) go.GetComponent<Collider>().sharedMaterial = pm;
        else Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    private static GameObject Trigger(Transform parent, string name, Vector3 pos, Vector3 center, Vector3 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        var bc = go.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.center = center;
        bc.size = size;
        return go;
    }

    private static void SetRef(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        var p = so.FindProperty(field);
        if (p == null) throw new System.Exception($"Champ introuvable : {field}");
        p.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetRefs(Object target, string field, Object[] values)
    {
        var so = new SerializedObject(target);
        var p = so.FindProperty(field);
        if (p == null) throw new System.Exception($"Champ introuvable : {field}");
        p.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetInt(Object target, string field, int value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).intValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
