using UnityEditor;
using UnityEngine;

// 05 Glow Cave: a mountain cave of tunnels and chambers. Collect 5 crystals to open the rock slab exit.
public static class Theme05_GlowCave
{
    [MenuItem("Tools/Starter Projects/05 Glow Cave")]
    static void Menu() { if (SB.ConfirmSave()) Build(); }

    static Material rock, rockDark, floor, cyan, purple, water, moss;
    static System.Random rng;

    public static void Build()
    {
        var scene = SB.Begin("05_GlowCave");
        rock = SB.Mat("Rock", SB.Hex("#3D383D"));
        rockDark = SB.Mat("RockDark", SB.Hex("#26232A"));
        floor = SB.Mat("CaveFloor", SB.Hex("#2E2A2D"));
        cyan = SB.Mat("CrystalCyan", SB.Hex("#4DE6F2"), 0.9f);
        purple = SB.Mat("CrystalPurple", SB.Hex("#9959E6"), 0.9f);
        water = SB.Mat("PoolWater", SB.Hex("#0D1F33"), 0.95f);
        moss = SB.Mat("Moss", SB.Hex("#3D5C33"));
        Material outside = SB.Mat("MountainGround", SB.Hex("#5C5447"));
        rng = new System.Random(5);

        Transform level = SB.Group("Level");
        float w = 6f, h = 5f;

        // Outside the cave mouth
        Transform mouth = SB.Group("CaveMouth", level);
        SB.Box("Ground_Outside", new Vector3(0, -0.25f, -9), new Vector3(30, 0.5f, 18), outside, mouth);
        // Cliff face with a doorway: left / right / top pieces
        SB.Box("Cliff_Left", new Vector3(-9, 6, 0.25f), new Vector3(12, 12, 0.5f), rock, mouth);
        SB.Box("Cliff_Right", new Vector3(9, 6, 0.25f), new Vector3(12, 12, 0.5f), rock, mouth);
        SB.Box("Cliff_Top", new Vector3(0, 8.5f, 0.25f), new Vector3(6, 7, 0.5f), rock, mouth);
        Boulders(mouth, new Vector3(0, 0, -9), new Vector2(24, 14), 12, rock, 0.8f, 2.2f, false);

        // Tunnels and chambers (axis-aligned)
        Transform cave = SB.Group("Cave", level);
        SB.Corridor("Tunnel_1", new Vector2(0, 0.5f), new Vector2(0, 18), w, h, floor, rock, null, cave);
        SB.Box("Tunnel_1_Ceiling", new Vector3(0, h + 0.25f, 11.5f), new Vector3(w + 1, 0.5f, 13), rock, cave); // open near mouth = light shaft
        SB.Room("Chamber_A", 0, 24, 12, 12, h, "SE", w, floor, rock, rock, cave);
        SB.Corridor("Tunnel_2", new Vector2(6.5f, 24), new Vector2(16.5f, 24), w, h, floor, rock, rock, cave);
        SB.Room("Chamber_B_Pool", 24, 24, 14, 14, h + 1, "WN", w, floor, rock, rock, cave);
        SB.Corridor("Tunnel_3", new Vector2(24, 31.5f), new Vector2(24, 41.5f), w, h, floor, rock, rock, cave);
        SB.Room("Chamber_C_Crystals", 24, 48, 12, 12, h + 2, "SN", w, floor, rock, rock, cave);
        SB.Corridor("Tunnel_Exit", new Vector2(24, 54.5f), new Vector2(24, 64), w, h, floor, rock, rock, cave);
        // Lintels where a taller chamber meets a 5 m tunnel
        SB.Box("Lintel_B_W", new Vector3(16.75f, h + 0.5f, 24), new Vector3(0.5f, 1, w), rock, cave);
        SB.Box("Lintel_B_N", new Vector3(24, h + 0.5f, 31.25f), new Vector3(w, 1, 0.5f), rock, cave);
        SB.Box("Lintel_C_S", new Vector3(24, h + 1, 41.75f), new Vector3(w, 2, 0.5f), rock, cave);
        SB.Box("Lintel_C_N", new Vector3(24, h + 1, 54.25f), new Vector3(w, 2, 0.5f), rock, cave);
        SB.Box("Tunnel_Exit_End", new Vector3(24, h / 2, 64.25f), new Vector3(w + 1, h, 0.5f), rock, cave);

        // Rough walls, stalactites, rubble
        Transform detail = SB.Group("RockDetail", level);
        Boulders(detail, new Vector3(0, 0, 24), new Vector2(11, 11), 10, rockDark, 0.4f, 1.2f);
        Boulders(detail, new Vector3(24, 0, 24), new Vector2(13, 13), 12, rockDark, 0.4f, 1.4f);
        Boulders(detail, new Vector3(24, 0, 48), new Vector2(11, 11), 8, rockDark, 0.4f, 1.0f);
        Stalactites(detail, new Vector3(0, h, 24), new Vector2(10, 10), 10);
        Stalactites(detail, new Vector3(24, h + 1, 24), new Vector2(12, 12), 14);
        Stalactites(detail, new Vector3(24, h + 2, 48), new Vector2(10, 10), 12);
        Stalactites(detail, new Vector3(0, h, 12), new Vector2(4, 10), 5);
        SB.Box("Moss_Mouth", new Vector3(0, 0.01f, 3), new Vector3(5, 0.02f, 5), moss, detail);

        // Underground pool in chamber B
        SB.Box("Pool", new Vector3(26, 0.02f, 26), new Vector3(7, 0.04f, 7), water, level);

        // Decorative crystal clusters (no light yet: students add point lights / emission)
        Transform clusters = SB.Group("CrystalClusters", level);
        Vector3[] spots = {
            new Vector3(-4.5f, 0, 28.5f), new Vector3(4.5f, 0, 19.5f), new Vector3(-2.2f, 0, 8),
            new Vector3(19, 0, 29.5f), new Vector3(29.5f, 0, 19), new Vector3(30, 0, 29.5f),
            new Vector3(19.5f, 0, 44), new Vector3(28.5f, 0, 52.5f), new Vector3(19.5f, 0, 52.5f), new Vector3(28.5f, 0, 43.5f),
            new Vector3(21.8f, 0, 36), new Vector3(26.2f, 0, 60) };
        for (int i = 0; i < spots.Length; i++)
            Cluster($"Cluster_{i + 1:00}", spots[i], i % 2 == 0 ? cyan : purple, clusters);

        // ---------- Gameplay ----------
        Transform gameplay = SB.Group("Gameplay");
        Vector3[] crystals = { new Vector3(1.5f, 1.2f, 12), new Vector3(3, 1.2f, 27), new Vector3(22, 1.2f, 20), new Vector3(24, 1.2f, 36), new Vector3(21, 1.2f, 50) };
        for (int i = 0; i < crystals.Length; i++)
            SB.PickupItem(PrimitiveType.Cube, $"Crystal_{i + 1}", crystals[i], new Vector3(0.4f, 0.8f, 0.4f), i % 2 == 0 ? cyan : purple, gameplay, 50f, true, new Vector3(0, 0, 45));

        var door = SB.Door(SB.Box("RockSlab", new Vector3(24, h / 2, 57), new Vector3(w, h, 0.8f), rockDark, gameplay, false), h + 0.2f, false, 2.5f);
        SB.Trigger("ExitZone", new Vector3(24, 2, 61.5f), new Vector3(5, 4, 4), gameplay).AddComponent<GoalZone>();

        var player = SB.Player(new Vector3(0, 1.1f, -6), 0, SB.Hex("#E6B84D"), false, 4.5f, 120f,
                               new Vector3(0, 2.4f, -4.2f), new Vector3(15, 0, 0));
        SB.Manager(player.transform, "Crystals", 5, door, false, "The rock slab moved. Find the way out!", "You found the hidden exit!")
          .transform.SetParent(gameplay);
        SB.SunAngle(new Vector3(30, 10, 0));
        SB.Finish(scene);
    }

    static void Cluster(string name, Vector3 b, Material m, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        for (int i = 0; i < 4; i++)
        {
            float s = 0.25f + (float)rng.NextDouble() * 0.25f;
            float len = 0.8f + (float)rng.NextDouble() * 1.2f;
            Vector3 off = new Vector3((float)rng.NextDouble() - 0.5f, len * 0.4f, (float)rng.NextDouble() - 0.5f);
            Vector3 rot = new Vector3((float)rng.NextDouble() * 40f - 20f, (float)rng.NextDouble() * 360f, (float)rng.NextDouble() * 40f - 20f);
            SB.Box($"Shard_{i}", b + off, new Vector3(s, len, s), m, g, true, rot);
        }
    }

    static void Boulders(Transform parent, Vector3 center, Vector2 area, int count, Material m, float min, float max, bool allowSwap = true)
    {
        for (int i = 0; i < count; i++)
        {
            // keep the walking line (x near the room center) mostly clear by pushing rocks to the edges
            float u = (float)rng.NextDouble() < 0.5f ? -1f : 1f;
            float x = u * (area.x * 0.3f + (float)rng.NextDouble() * area.x * 0.2f);
            float z = ((float)rng.NextDouble() - 0.5f) * area.y;
            if (allowSwap && i % 2 == 1) { float t = x; x = z; z = t; }
            float s = min + (float)rng.NextDouble() * (max - min);
            SB.Box("Boulder", center + new Vector3(x, s * 0.35f, z), new Vector3(s, s * 0.8f, s * 1.1f), m, parent, true,
                   new Vector3((float)rng.NextDouble() * 30f, (float)rng.NextDouble() * 360f, (float)rng.NextDouble() * 30f));
        }
    }

    static void Stalactites(Transform parent, Vector3 ceilingCenter, Vector2 area, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float x = ((float)rng.NextDouble() - 0.5f) * area.x;
            float z = ((float)rng.NextDouble() - 0.5f) * area.y;
            float len = 0.6f + (float)rng.NextDouble() * 1.2f;
            SB.Deco(PrimitiveType.Capsule, "Stalactite", ceilingCenter + new Vector3(x, -len * 0.5f, z), new Vector3(0.3f, len * 0.5f, 0.3f), rock, parent);
        }
    }
}
