using UnityEditor;
using UnityEngine;

// 06 Boss Arena: walk into a round arena; the gate slams shut and a stone giant rises.
// Collect the 3 seal stones to seal the giant back into the ground.
public static class Theme06_BossArena
{
    [MenuItem("Tools/Starter Projects/06 Boss Arena")]
    static void Menu() { if (SB.ConfirmSave()) Build(); }

    static Material redStone, darkStone, floorStone, bronze, ember, banner, gold;

    public static void Build()
    {
        var scene = SB.Begin("06_BossArena");
        redStone = SB.Mat("RedSandstone", SB.Hex("#99543D"));
        darkStone = SB.Mat("DarkStone", SB.Hex("#3D3533"));
        floorStone = SB.Mat("ArenaFloor", SB.Hex("#6B5447"));
        bronze = SB.Mat("Bronze", SB.Hex("#73522E"), 0.5f);
        ember = SB.Mat("Ember", SB.Hex("#D9591A"));
        banner = SB.Mat("Banner", SB.Hex("#8C1A1F"));
        gold = SB.Mat("SealGold", SB.Hex("#F2CC4D"), 0.8f);
        Material giantSkin = SB.Mat("GiantStone", SB.Hex("#4D5259"));
        Material eyes = SB.Mat("GiantEyes", SB.Hex("#F2E04D"));

        Transform level = SB.Group("Level");
        Vector3 center = new Vector3(0, 0, 16);
        float radius = 16f;

        // Approach corridor (open sky)
        Transform approach = SB.Group("Approach", level);
        SB.Box("Floor", new Vector3(0, -0.25f, -10), new Vector3(5, 0.5f, 20), floorStone, approach);
        SB.Box("Wall_W", new Vector3(-2.75f, 3, -10), new Vector3(0.5f, 6, 20), redStone, approach);
        SB.Box("Wall_E", new Vector3(2.75f, 3, -10), new Vector3(0.5f, 6, 20), redStone, approach);
        SB.Box("Wall_Start", new Vector3(0, 3, -20.25f), new Vector3(6, 6, 0.5f), redStone, approach);
        foreach (var z in new[] { -16f, -10f, -4f })
            Brazier($"Brazier_Approach_{z}", new Vector3(-1.9f, 0, z), approach);

        // Arena: round floor + ring of wall segments with a gap at the south entrance
        Transform arena = SB.Group("Arena", level);
        SB.Prim(PrimitiveType.Cylinder, "Floor", center + Vector3.down * 0.25f, new Vector3(radius * 2, 0.25f, radius * 2), floorStone, arena);
        SB.Prim(PrimitiveType.Cylinder, "InnerRing", center + Vector3.up * 0.01f, new Vector3(18, 0.02f, 18), darkStone, arena);
        int segments = 20;
        for (int i = 0; i < segments; i++)
        {
            float a = i * 360f / segments;
            if (Mathf.Approximately(a, 180f)) continue; // entrance
            float rad = a * Mathf.Deg2Rad;
            Vector3 p = center + new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad)) * (radius + 0.5f);
            SB.Box($"Wall_{i:00}", p + Vector3.up * 4, new Vector3(5.6f, 8, 1), redStone, arena, true, new Vector3(0, a, 0));
            SB.Box($"Crenel_{i:00}", p + Vector3.up * 8.5f, new Vector3(2.2f, 1, 1), redStone, arena, true, new Vector3(0, a, 0));
            if (i % 2 == 0)
            {
                Vector3 inward = new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad)) * (radius - 0.05f);
                SB.Box($"Banner_{i:00}", center + inward + Vector3.up * 5, new Vector3(1.6f, 3f, 0.08f), banner, arena, true, new Vector3(0, a, 0));
            }
        }
        // Entrance pillars + braziers around the ring
        SB.Box("EntrancePillar_W", new Vector3(-3.2f, 4.5f, 0), new Vector3(1.2f, 9, 1.2f), darkStone, arena);
        SB.Box("EntrancePillar_E", new Vector3(3.2f, 4.5f, 0), new Vector3(1.2f, 9, 1.2f), darkStone, arena);
        for (int i = 0; i < 8; i++)
        {
            float rad = (22.5f + i * 45f) * Mathf.Deg2Rad;
            Brazier($"Brazier_{i + 1}", center + new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad)) * 13.5f, arena);
        }

        // ---------- Gameplay ----------
        Transform gameplay = SB.Group("Gameplay");

        // Entrance gate starts lowered (open) and rises when the player enters
        var gate = SB.Door(SB.Box("EntranceGate", new Vector3(0, 3, 0.2f), new Vector3(5.2f, 6, 0.6f), bronze, gameplay, false), 6.2f, true, 0.6f);

        // The stone giant (original design) starts sunk in the ground and rises
        Transform giant = SB.Group("StoneGiant", gameplay);
        Vector3 g = center + new Vector3(0, 0, 8);
        giant.position = g;
        SB.Prim(PrimitiveType.Capsule, "Body", g + Vector3.up * 5, new Vector3(4, 5, 3), giantSkin, giant, false);
        SB.Prim(PrimitiveType.Sphere, "Head", g + Vector3.up * 11.3f, new Vector3(3.2f, 3f, 3f), giantSkin, giant, false);
        SB.Deco(PrimitiveType.Sphere, "Eye_L", g + new Vector3(-0.7f, 11.6f, -1.35f), Vector3.one * 0.55f, eyes, giant);
        SB.Deco(PrimitiveType.Sphere, "Eye_R", g + new Vector3(0.7f, 11.6f, -1.35f), Vector3.one * 0.55f, eyes, giant);
        SB.Deco(PrimitiveType.Cube, "Arm_L", g + new Vector3(-3, 6, 0), new Vector3(1.4f, 6, 1.4f), giantSkin, giant, new Vector3(0, 0, -18));
        SB.Deco(PrimitiveType.Cube, "Arm_R", g + new Vector3(3, 6, 0), new Vector3(1.4f, 6, 1.4f), giantSkin, giant, new Vector3(0, 0, 18));
        SB.Deco(PrimitiveType.Cylinder, "Horn_L", g + new Vector3(-1, 13.2f, 0), new Vector3(0.35f, 0.8f, 0.35f), darkStone, giant, new Vector3(0, 0, 25));
        SB.Deco(PrimitiveType.Cylinder, "Horn_R", g + new Vector3(1, 13.2f, 0), new Vector3(0.35f, 0.8f, 0.35f), darkStone, giant, new Vector3(0, 0, -25));
        SB.Deco(PrimitiveType.Cube, "Belt", g + Vector3.up * 4.2f, new Vector3(4.2f, 0.6f, 3.2f), bronze, giant);
        var giantMove = giant.gameObject.AddComponent<SlideDoor>();
        giantMove.travel = 15f;
        giantMove.startOpen = true;
        giantMove.moveTime = 3f;

        // Reveal trigger: gate shuts + giant rises
        var reveal = SB.Trigger("RevealTrigger", new Vector3(0, 2, 5), new Vector3(10, 4, 2), gameplay).AddComponent<AreaTrigger>();
        reveal.targets = new[] { gate, giantMove };
        reveal.setOpen = false;

        // 3 seal stones on pedestals around the arena
        float[] angles = { 120f, 240f, 0f };
        for (int i = 0; i < angles.Length; i++)
        {
            float rad = angles[i] * Mathf.Deg2Rad;
            Vector3 p = center + new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad)) * 11f;
            if (i == 2) p = center + new Vector3(0, 0, 12.5f); // behind the giant
            SB.Prim(PrimitiveType.Cylinder, $"SealPedestal_{i + 1}", p + Vector3.up * 0.6f, new Vector3(1.2f, 0.6f, 1.2f), darkStone, gameplay);
            SB.PickupItem(PrimitiveType.Cube, $"SealStone_{i + 1}", p + Vector3.up * 1.8f, Vector3.one * 0.6f, gold, gameplay, 70f, true, new Vector3(45, 0, 45));
        }

        var player = SB.Player(new Vector3(0, 1.1f, -16), 0, SB.Hex("#3373CC"), false, 5f, 130f,
                               new Vector3(0, 2.8f, -5f), new Vector3(15, 0, 0));
        SB.Manager(player.transform, "Seal stones", 3, giantMove, true, "", "The giant is sealed again!")
          .transform.SetParent(gameplay);
        SB.SunAngle(new Vector3(12, -30, 0));
        SB.Finish(scene);
    }

    static void Brazier(string name, Vector3 b, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        SB.Prim(PrimitiveType.Cylinder, "Post", b + Vector3.up * 0.8f, new Vector3(0.35f, 0.8f, 0.35f), bronze, g);
        SB.Prim(PrimitiveType.Cylinder, "Bowl", b + Vector3.up * 1.7f, new Vector3(1.1f, 0.15f, 1.1f), bronze, g);
        SB.Prim(PrimitiveType.Sphere, "EmberSocket", b + Vector3.up * 1.85f, new Vector3(0.8f, 0.35f, 0.8f), ember, g);
    }
}
