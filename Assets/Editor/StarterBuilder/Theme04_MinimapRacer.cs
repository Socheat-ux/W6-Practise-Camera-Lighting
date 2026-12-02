using UnityEditor;
using UnityEngine;

// 04 Minimap Racer: a city circuit around a central monument. Drive the tuk-tuk-style kart
// through 3 checkpoints and back over the finish line as fast as you can.
public static class Theme04_MinimapRacer
{
    [MenuItem("Tools/Starter Projects/04 Minimap Racer")]
    static void Menu() { if (SB.ConfirmSave()) Build(); }

    static Material road, line, red, white, grass, concrete, glass;

    public static void Build()
    {
        var scene = SB.Begin("04_MinimapRacer");
        road = SB.Mat("Asphalt", SB.Hex("#3A3A3F"), 0.3f);
        line = SB.Mat("RoadLine", SB.Hex("#F2F2E6"));
        red = SB.Mat("BarrierRed", SB.Hex("#CC2626"));
        white = SB.Mat("BarrierWhite", SB.Hex("#F2F2EE"));
        grass = SB.Mat("Grass", SB.Hex("#4F8038"));
        concrete = SB.Mat("Concrete", SB.Hex("#A6A399"));
        glass = SB.Mat("BuildingWindow", SB.Hex("#2E3D4F"), 0.8f);
        Material sandstone = SB.Mat("MonumentStone", SB.Hex("#B88C5C"));
        Material trunk = SB.Mat("TreeTrunk", SB.Hex("#5C4430"));
        Material leaves = SB.Mat("TreeLeaf", SB.Hex("#3F7A33"));
        Material banner = SB.Mat("CheckpointBanner", SB.Hex("#1F6FB2"));
        Material gantry = SB.Mat("Gantry", SB.Hex("#26262B"));
        Color[] wallColors = { SB.Hex("#E8D8B8"), SB.Hex("#C9D6DF"), SB.Hex("#E3C4A8"), SB.Hex("#D8E0C8"), SB.Hex("#F0E2D0") };

        Transform level = SB.Group("Level");
        SB.Box("Ground", new Vector3(0, -0.25f, 0), new Vector3(140, 0.5f, 110), grass, level);

        // Track: rectangle loop, centerline x = ±40, z = ±25, road width 10
        Transform track = SB.Group("Track", level);
        SB.Box("Road_S", new Vector3(0, 0.01f, -25), new Vector3(90, 0.02f, 10), road, track);
        SB.Box("Road_N", new Vector3(0, 0.01f, 25), new Vector3(90, 0.02f, 10), road, track);
        SB.Box("Road_W", new Vector3(-40, 0.012f, 0), new Vector3(10, 0.02f, 60), road, track);
        SB.Box("Road_E", new Vector3(40, 0.012f, 0), new Vector3(10, 0.02f, 60), road, track);
        // Dashed center lines
        for (float x = -32; x <= 32; x += 6)
        {
            SB.Deco(PrimitiveType.Cube, "Dash", new Vector3(x, 0.03f, -25), new Vector3(3, 0.01f, 0.25f), line, track);
            SB.Deco(PrimitiveType.Cube, "Dash", new Vector3(x, 0.03f, 25), new Vector3(3, 0.01f, 0.25f), line, track);
        }
        for (float z = -17; z <= 17; z += 6)
        {
            SB.Deco(PrimitiveType.Cube, "Dash", new Vector3(-40, 0.03f, z), new Vector3(0.25f, 0.01f, 3), line, track);
            SB.Deco(PrimitiveType.Cube, "Dash", new Vector3(40, 0.03f, z), new Vector3(0.25f, 0.01f, 3), line, track);
        }

        // Red/white barriers, outer and inner
        Transform barriers = SB.Group("Barriers", level);
        BarrierLine("Outer_S", new Vector3(-45.5f, 0, -30.5f), new Vector3(45.5f, 0, -30.5f), barriers);
        BarrierLine("Outer_N", new Vector3(-45.5f, 0, 30.5f), new Vector3(45.5f, 0, 30.5f), barriers);
        BarrierLine("Outer_W", new Vector3(-45.5f, 0, -30.5f), new Vector3(-45.5f, 0, 30.5f), barriers);
        BarrierLine("Outer_E", new Vector3(45.5f, 0, -30.5f), new Vector3(45.5f, 0, 30.5f), barriers);
        BarrierLine("Inner_S", new Vector3(-34.5f, 0, -19.5f), new Vector3(34.5f, 0, -19.5f), barriers);
        BarrierLine("Inner_N", new Vector3(-34.5f, 0, 19.5f), new Vector3(34.5f, 0, 19.5f), barriers);
        BarrierLine("Inner_W", new Vector3(-34.5f, 0, -19.5f), new Vector3(-34.5f, 0, 19.5f), barriers);
        BarrierLine("Inner_E", new Vector3(34.5f, 0, -19.5f), new Vector3(34.5f, 0, 19.5f), barriers);

        // Central monument in the infield (original stepped tower)
        Transform mon = SB.Group("Monument", level);
        SB.Box("Plaza", new Vector3(0, 0.1f, 0), new Vector3(16, 0.2f, 16), concrete, mon);
        float y = 0.2f;
        float[] tiers = { 8f, 6.4f, 4.8f, 3.4f };
        for (int i = 0; i < tiers.Length; i++)
        {
            float th = 1.6f - i * 0.2f;
            SB.Box($"Tier_{i + 1}", new Vector3(0, y + th / 2, 0), new Vector3(tiers[i], th, tiers[i]), sandstone, mon);
            y += th;
        }
        SB.Prim(PrimitiveType.Cylinder, "Spire", new Vector3(0, y + 2.5f, 0), new Vector3(1.2f, 2.5f, 1.2f), sandstone, mon);
        SB.Prim(PrimitiveType.Sphere, "SpireTop", new Vector3(0, y + 5.2f, 0), Vector3.one * 1f, sandstone, mon);
        foreach (var c in new[] { new Vector3(-6, 0, -6), new Vector3(6, 0, -6), new Vector3(-6, 0, 6), new Vector3(6, 0, 6) })
            SB.Prim(PrimitiveType.Sphere, "LampSocket", c + Vector3.up * 0.5f, Vector3.one * 0.6f, white, mon);
        // Infield trees
        Transform trees = SB.Group("Trees", level);
        foreach (var x in new[] { -26f, -16f, 16f, 26f })
            foreach (var z in new[] { -12f, 12f })
                SB.Tree($"Tree_{x}_{z}", new Vector3(x, 0, z), 5f, trunk, leaves, trees);

        // City blocks outside the track
        Transform city = SB.Group("City", level);
        var rng = new System.Random(4);
        int b = 0;
        for (float x = -60; x <= 60; x += 12)
        {
            Building(++b, new Vector3(x, 0, -42), rng, wallColors, city);
            Building(++b, new Vector3(x, 0, 42), rng, wallColors, city);
        }
        for (float z = -30; z <= 30; z += 12)
        {
            Building(++b, new Vector3(-58, 0, z), rng, wallColors, city);
            Building(++b, new Vector3(58, 0, z), rng, wallColors, city);
        }

        // Start / finish: checkered line + gantry
        Transform start = SB.Group("StartFinish", level);
        for (int i = 0; i < 10; i++)
            for (int j = 0; j < 2; j++)
                SB.Deco(PrimitiveType.Cube, "Check", new Vector3(-0.5f + j, 0.03f, -29.5f + i), new Vector3(1, 0.01f, 1), (i + j) % 2 == 0 ? white : gantry, start);
        SB.Box("Gantry_PostS", new Vector3(0, 3, -30.8f), new Vector3(0.4f, 6, 0.4f), gantry, start);
        SB.Box("Gantry_PostN", new Vector3(0, 3, -19.2f), new Vector3(0.4f, 6, 0.4f), gantry, start);
        SB.Box("Gantry_Top", new Vector3(0, 6.2f, -25), new Vector3(0.6f, 0.8f, 12), gantry, start);
        foreach (var z in new[] { -28f, -25f, -22f })
            SB.Prim(PrimitiveType.Sphere, "StartLightSocket", new Vector3(-0.4f, 5.6f, z), Vector3.one * 0.4f, white, start);

        // ---------- Gameplay ----------
        Transform gameplay = SB.Group("Gameplay");
        Checkpoint("Checkpoint_1_East", new Vector3(40, 0, 0), true, banner, gameplay);
        Checkpoint("Checkpoint_2_North", new Vector3(0, 0, 25), false, banner, gameplay);
        Checkpoint("Checkpoint_3_West", new Vector3(-40, 0, 0), true, banner, gameplay);
        SB.Trigger("FinishLine", new Vector3(0, 2, -25), new Vector3(2, 4, 10), gameplay).AddComponent<GoalZone>();

        var player = SB.Player(new Vector3(-6, 0.75f, -25), 90, SB.Hex("#E6A519"), true, 14f, 110f,
                               new Vector3(0, 3f, -7f), new Vector3(14, 0, 0));
        SB.Manager(player.transform, "Checkpoints", 3, null, false, "Head for the finish line!", "Finish! Check your time.", 0f, true)
          .transform.SetParent(gameplay);
        SB.SunAngle(new Vector3(40, 30, 0));
        SB.Finish(scene);
    }

    static void BarrierLine(string name, Vector3 a, Vector3 b, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        Vector3 dir = b - a;
        float len = dir.magnitude;
        int n = Mathf.CeilToInt(len / 4f);
        float seg = len / n;
        bool alongX = Mathf.Abs(dir.x) > Mathf.Abs(dir.z);
        for (int i = 0; i < n; i++)
        {
            Vector3 c = a + dir.normalized * (seg * (i + 0.5f)) + Vector3.up * 0.5f;
            Vector3 size = alongX ? new Vector3(seg, 1f, 0.6f) : new Vector3(0.6f, 1f, seg);
            SB.Box($"Seg_{i:00}", c, size, i % 2 == 0 ? red : white, g);
        }
    }

    static void Building(int i, Vector3 p, System.Random rng, Color[] colors, Transform parent)
    {
        Transform g = SB.Group($"Building_{i:00}", parent);
        float w = 7f + (float)rng.NextDouble() * 3f;
        float d = 7f + (float)rng.NextDouble() * 3f;
        float h = 6f + (float)rng.NextDouble() * 14f;
        Material wall = SB.Mat($"BuildingWall_{i % colors.Length}", colors[i % colors.Length]);
        SB.Box("Block", p + Vector3.up * h / 2, new Vector3(w, h, d), wall, g);
        SB.Box("RoofTrim", p + Vector3.up * (h + 0.15f), new Vector3(w + 0.4f, 0.3f, d + 0.4f), concrete, g);
        // Window strips on all four sides
        for (float wy = 2.5f; wy < h - 1f; wy += 3f)
        {
            SB.Deco(PrimitiveType.Cube, "WinS", p + new Vector3(0, wy, -d / 2 - 0.03f), new Vector3(w * 0.8f, 1.2f, 0.05f), glass, g);
            SB.Deco(PrimitiveType.Cube, "WinN", p + new Vector3(0, wy, d / 2 + 0.03f), new Vector3(w * 0.8f, 1.2f, 0.05f), glass, g);
            SB.Deco(PrimitiveType.Cube, "WinE", p + new Vector3(w / 2 + 0.03f, wy, 0), new Vector3(0.05f, 1.2f, d * 0.8f), glass, g);
            SB.Deco(PrimitiveType.Cube, "WinW", p + new Vector3(-w / 2 - 0.03f, wy, 0), new Vector3(0.05f, 1.2f, d * 0.8f), glass, g);
        }
    }

    // Arch over the road + invisible trigger that counts as a pickup.
    static void Checkpoint(string name, Vector3 c, bool roadAlongZ, Material banner, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        Vector3 side = roadAlongZ ? Vector3.right : Vector3.forward;
        SB.Box("PostA", c - side * 5.6f + Vector3.up * 2.5f, new Vector3(0.5f, 5, 0.5f), banner, g);
        SB.Box("PostB", c + side * 5.6f + Vector3.up * 2.5f, new Vector3(0.5f, 5, 0.5f), banner, g);
        SB.Box("Banner", c + Vector3.up * 5.2f, roadAlongZ ? new Vector3(11.7f, 0.8f, 0.3f) : new Vector3(0.3f, 0.8f, 11.7f), banner, g);
        GameObject t = SB.Trigger("Trigger", c + Vector3.up * 2, roadAlongZ ? new Vector3(10, 4, 2) : new Vector3(2, 4, 10), g);
        var p = t.AddComponent<Pickup>();
        p.spinSpeed = 0f;
        p.bob = false;
    }
}
