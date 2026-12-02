using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Shared helpers for the 7 theme scene builders.
// Every object is made from Unity primitives and plain-color materials, so there are no third-party assets.
public static class SB
{
    public static readonly string[] LayerNames = { "Player", "Environment", "Minimap", "Effects" };
    public static int Env, PlayerLayer, Effects;

    static string folder;
    static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

    // ---------- scene lifecycle ----------
    public static bool ConfirmSave()
    {
        return EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
    }

    public static Scene Begin(string themeFolder)
    {
        folder = themeFolder;
        cache.Clear();
        foreach (var l in LayerNames) EnsureLayer(l);
        Env = LayerMask.NameToLayer("Environment");
        PlayerLayer = LayerMask.NameToLayer("Player");
        Effects = LayerMask.NameToLayer("Effects");

        EnsureFolder("Assets", "Scenes");
        EnsureFolder("Assets", "Themes");
        EnsureFolder("Assets/Themes", folder);
        EnsureFolder($"Assets/Themes/{folder}", "Materials");
        return EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
    }

    public static void Finish(Scene scene)
    {
        string path = $"Assets/Scenes/{folder}.unity";
        EditorSceneManager.SaveScene(scene, path);
        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!list.Exists(s => s.path == path)) list.Add(new EditorBuildSettingsScene(path, true));
        list.Sort((a, b) => string.CompareOrdinal(a.path, b.path));
        EditorBuildSettings.scenes = list.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("Built " + path);
    }

    // ---------- materials ----------
    public static Material Mat(string name, Color c, float smoothness = 0.2f)
    {
        if (cache.TryGetValue(name, out var cached)) return cached;
        string path = $"Assets/Themes/{folder}/Materials/{name}.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, path);
        }
        m.color = c; // emission stays OFF: that is the students' job
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        else if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
        EditorUtility.SetDirty(m);
        cache[name] = m;
        return m;
    }

    public static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }

    // ---------- objects ----------
    public static Transform Group(string name, Transform parent = null)
    {
        Transform g = new GameObject(name).transform;
        if (parent != null) g.SetParent(parent);
        return g;
    }

    public static GameObject Box(string name, Vector3 pos, Vector3 size, Material m, Transform parent,
                                 bool isStatic = true, Vector3? euler = null)
    {
        return Prim(PrimitiveType.Cube, name, pos, size, m, parent, isStatic, euler);
    }

    public static GameObject Prim(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material m,
                                  Transform parent, bool isStatic = true, Vector3? euler = null)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = name;
        if (parent != null) g.transform.SetParent(parent);
        g.transform.position = pos;
        g.transform.rotation = Quaternion.Euler(euler ?? Vector3.zero);
        g.transform.localScale = scale;
        g.GetComponent<MeshRenderer>().sharedMaterial = m;
        g.layer = Env;

        // Unity's cylinder uses a capsule collider; swap it for an exact mesh collider on static scenery.
        if (type == PrimitiveType.Cylinder && isStatic)
        {
            Object.DestroyImmediate(g.GetComponent<CapsuleCollider>());
            g.AddComponent<MeshCollider>();
        }
        if (isStatic) MakeStatic(g);
        return g;
    }

    // Visual-only piece: no collider, not static.
    public static GameObject Deco(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material m,
                                  Transform parent, Vector3? euler = null)
    {
        GameObject g = Prim(type, name, pos, scale, m, parent, false, euler);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }

    public static GameObject Trigger(string name, Vector3 pos, Vector3 size, Transform parent)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        if (parent != null) g.transform.SetParent(parent);
        g.transform.position = pos;
        g.transform.localScale = size;
        g.GetComponent<BoxCollider>().isTrigger = true;
        Object.DestroyImmediate(g.GetComponent<MeshRenderer>());
        Object.DestroyImmediate(g.GetComponent<MeshFilter>());
        return g;
    }

    public static Pickup PickupItem(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material m,
                                    Transform parent, float spin = 60f, bool bob = true, Vector3? euler = null)
    {
        GameObject g = Prim(type, name, pos, scale, m, parent, false, euler);
        g.GetComponent<Collider>().isTrigger = true;
        var p = g.AddComponent<Pickup>();
        p.spinSpeed = spin;
        p.bob = bob;
        return p;
    }

    public static SlideDoor Door(GameObject g, float travel, bool startOpen = false, float time = 1.5f)
    {
        var d = g.AddComponent<SlideDoor>();
        d.travel = travel;
        d.startOpen = startOpen;
        d.moveTime = time;
        return d;
    }

    public static void MakeStatic(GameObject g)
    {
        GameObjectUtility.SetStaticEditorFlags(g,
            StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic |
            StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic |
            StaticEditorFlags.ReflectionProbeStatic);
    }

    // ---------- architecture ----------
    // Wall along X (side N/S) or along Z (side E/W), with an optional centered gap.
    public static void Wall(string name, Vector3 center, bool alongX, float length, float height, float gap,
                            Material m, Transform parent, float thickness = 0.5f)
    {
        if (gap <= 0f)
        {
            Box(name, center, alongX ? new Vector3(length, height, thickness) : new Vector3(thickness, height, length), m, parent);
            return;
        }
        float seg = (length - gap) / 2f;
        float off = gap / 2f + seg / 2f;
        Vector3 axis = alongX ? Vector3.right : Vector3.forward;
        Vector3 size = alongX ? new Vector3(seg, height, thickness) : new Vector3(thickness, height, seg);
        Box(name + "_A", center - axis * off, size, m, parent);
        Box(name + "_B", center + axis * off, size, m, parent);
    }

    // Rectangular room. gaps: any of "NSEW" = doorway of width gapWidth on that side.
    public static void Room(string name, float cx, float cz, float sx, float sz, float h, string gaps, float gapWidth,
                            Material floor, Material wall, Material ceil, Transform parent)
    {
        Transform r = Group(name, parent);
        Box("Floor", new Vector3(cx, -0.25f, cz), new Vector3(sx, 0.5f, sz), floor, r);
        if (ceil != null) Box("Ceiling", new Vector3(cx, h + 0.25f, cz), new Vector3(sx + 1f, 0.5f, sz + 1f), ceil, r);
        Wall("Wall_N", new Vector3(cx, h / 2f, cz + sz / 2f + 0.25f), true, sx + 1f, h, gaps.Contains("N") ? gapWidth : 0f, wall, r);
        Wall("Wall_S", new Vector3(cx, h / 2f, cz - sz / 2f - 0.25f), true, sx + 1f, h, gaps.Contains("S") ? gapWidth : 0f, wall, r);
        Wall("Wall_E", new Vector3(cx + sx / 2f + 0.25f, h / 2f, cz), false, sz, h, gaps.Contains("E") ? gapWidth : 0f, wall, r);
        Wall("Wall_W", new Vector3(cx - sx / 2f - 0.25f, h / 2f, cz), false, sz, h, gaps.Contains("W") ? gapWidth : 0f, wall, r);
    }

    // Axis-aligned corridor between two floor points (same x or same z). Ends are open.
    public static void Corridor(string name, Vector2 from, Vector2 to, float w, float h,
                                Material floor, Material wall, Material ceil, Transform parent)
    {
        Transform c = Group(name, parent);
        bool alongZ = Mathf.Approximately(from.x, to.x);
        float len = alongZ ? Mathf.Abs(to.y - from.y) : Mathf.Abs(to.x - from.x);
        Vector3 mid = new Vector3((from.x + to.x) / 2f, 0f, (from.y + to.y) / 2f);
        if (alongZ)
        {
            Box("Floor", mid + Vector3.down * 0.25f, new Vector3(w, 0.5f, len), floor, c);
            Box("Wall_W", mid + new Vector3(-w / 2f - 0.25f, h / 2f, 0), new Vector3(0.5f, h, len), wall, c);
            Box("Wall_E", mid + new Vector3(w / 2f + 0.25f, h / 2f, 0), new Vector3(0.5f, h, len), wall, c);
            if (ceil != null) Box("Ceiling", mid + Vector3.up * (h + 0.25f), new Vector3(w + 1f, 0.5f, len), ceil, c);
        }
        else
        {
            Box("Floor", mid + Vector3.down * 0.25f, new Vector3(len, 0.5f, w), floor, c);
            Box("Wall_S", mid + new Vector3(0, h / 2f, -w / 2f - 0.25f), new Vector3(len, h, 0.5f), wall, c);
            Box("Wall_N", mid + new Vector3(0, h / 2f, w / 2f + 0.25f), new Vector3(len, h, 0.5f), wall, c);
            if (ceil != null) Box("Ceiling", mid + Vector3.up * (h + 0.25f), new Vector3(len, 0.5f, w + 1f), ceil, c);
        }
    }

    // Simple tree: trunk + leafy blob.
    public static void Tree(string name, Vector3 basePos, float height, Material trunk, Material leaves, Transform parent)
    {
        Transform t = Group(name, parent);
        Prim(PrimitiveType.Cylinder, "Trunk", basePos + Vector3.up * height * 0.35f, new Vector3(0.3f, height * 0.35f, 0.3f), trunk, t);
        Prim(PrimitiveType.Sphere, "Leaves", basePos + Vector3.up * height * 0.8f, new Vector3(height * 0.5f, height * 0.45f, height * 0.5f), leaves, t);
    }

    // ---------- player, camera, manager, sun ----------
    public static GameObject Player(Vector3 pos, float yaw, Color color, bool kart, float speed, float turn,
                                    Vector3 camLocal, Vector3 camEuler)
    {
        Material body = Mat("Player", color);
        GameObject root;
        if (!kart)
        {
            root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Object.DestroyImmediate(root.GetComponent<CapsuleCollider>());
            root.GetComponent<MeshRenderer>().sharedMaterial = body;
            root.AddComponent<CharacterController>();
        }
        else
        {
            root = new GameObject();
            Material dark = Mat("Tyre", Hex("#1E1E22"));
            Material seat = Mat("KartSeat", Hex("#F2F2EE"));
            Transform r = root.transform;
            Deco(PrimitiveType.Cube, "Body", Vector3.zero, new Vector3(1.4f, 0.5f, 2.4f), body, r);
            Deco(PrimitiveType.Cube, "Canopy", new Vector3(0, 0.45f, -0.2f), new Vector3(1.1f, 0.5f, 1.1f), seat, r);
            Deco(PrimitiveType.Cube, "Roof", new Vector3(0, 1.05f, -0.2f), new Vector3(1.5f, 0.08f, 1.6f), body, r);
            foreach (var x in new[] { -0.75f, 0.75f })
                foreach (var z in new[] { -0.8f, 0.8f })
                    Deco(PrimitiveType.Cylinder, "Wheel", new Vector3(x, -0.25f, z), new Vector3(0.5f, 0.12f, 0.5f), dark, r, new Vector3(0, 0, 90));
            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.2f;
            cc.radius = 0.7f;
            cc.center = Vector3.zero;
        }
        root.name = "Player";
        root.tag = "Player";
        root.transform.position = pos;
        root.transform.rotation = Quaternion.Euler(0, yaw, 0);
        foreach (var t in root.GetComponentsInChildren<Transform>()) t.gameObject.layer = PlayerLayer;

        var move = root.AddComponent<PlayerMovement>();
        move.moveSpeed = speed;
        move.turnSpeed = turn;

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.SetParent(root.transform);
            cam.transform.localPosition = camLocal;
            cam.transform.localRotation = Quaternion.Euler(camEuler);
        }
        return root;
    }

    public static StarterGameManager Manager(Transform player, string itemName, int needed, SlideDoor door,
                                             bool winOnComplete, string hint, string win,
                                             float timeLimit = 0f, bool showTimer = false)
    {
        var gm = new GameObject("GameManager").AddComponent<StarterGameManager>();
        gm.player = player;
        gm.itemName = itemName;
        gm.itemsNeeded = needed;
        gm.doorToOpen = door;
        gm.winOnComplete = winOnComplete;
        gm.goalHint = hint;
        gm.winMessage = win;
        gm.timeLimit = timeLimit;
        gm.showTimer = showTimer;
        return gm;
    }

    // Only sets the angle. Color and intensity stay default: students design the light.
    public static void SunAngle(Vector3 euler)
    {
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional) l.transform.rotation = Quaternion.Euler(euler);
    }

    // ---------- project setup ----------
    public static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder($"{parent}/{child}")) AssetDatabase.CreateFolder(parent, child);
    }

    public static void EnsureLayer(string layerName)
    {
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");
        for (int i = 8; i < 32; i++)
            if (layers.GetArrayElementAtIndex(i).stringValue == layerName) return;
        for (int i = 8; i < 32; i++)
        {
            SerializedProperty p = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(p.stringValue))
            {
                p.stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                return;
            }
        }
        Debug.LogWarning("No free layer slot for " + layerName);
    }
}
