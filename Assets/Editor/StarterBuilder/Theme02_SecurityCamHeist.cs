using UnityEditor;
using UnityEngine;

// 02 Security Cam Heist: a museum hall at night. Take the golden statue, avoid lasers and the guard,
// escape through the east door. CCTV mounts mark where students place their cameras.
public static class Theme02_SecurityCamHeist
{
    [MenuItem("Tools/Starter Projects/02 Security Cam Heist")]
    static void Menu() { if (SB.ConfirmSave()) Build(); }

    public static void Build()
    {
        var scene = SB.Begin("02_SecurityCamHeist");
        Material marble = SB.Mat("Marble", SB.Hex("#D9D6CC"), 0.7f);
        Material wall = SB.Mat("WallCream", SB.Hex("#C7BCA8"));
        Material trim = SB.Mat("DarkWood", SB.Hex("#4D3324"));
        Material plinth = SB.Mat("Plinth", SB.Hex("#EDEBE6"));
        Material bronze = SB.Mat("Bronze", SB.Hex("#8C6633"), 0.5f);
        Material gold = SB.Mat("StatueGold", SB.Hex("#F2C233"), 0.8f);
        Material carpet = SB.Mat("Carpet", SB.Hex("#73141A"));
        Material glass = SB.Mat("WindowGlass", SB.Hex("#33405A"), 0.9f);
        Material laser = SB.Mat("Laser", SB.Hex("#FF1A1A"));
        Material guard = SB.Mat("Guard", SB.Hex("#262E40"));
        Material cctv = SB.Mat("CCTV", SB.Hex("#2B2B2B"));
        Material rope = SB.Mat("Rope", SB.Hex("#A61C1C"));

        Transform level = SB.Group("Level");
        float h = 5f;
        // Entrance corridor (south) -> hall -> exit room (east)
        SB.Corridor("EntranceCorridor", new Vector2(0, -16), new Vector2(0, 0), 4, h, marble, wall, wall, level);
        SB.Box("Corridor_EndWall", new Vector3(0, h / 2, -16.25f), new Vector3(5, h, 0.5f), wall, level);

        Transform hall = SB.Group("Hall", level);
        SB.Box("Floor", new Vector3(0, -0.25f, 10), new Vector3(24, 0.5f, 20), marble, hall);
        SB.Wall("Wall_S", new Vector3(0, h / 2, -0.25f), true, 25, h, 4, wall, hall);
        SB.Wall("Wall_N", new Vector3(0, h / 2, 20.25f), true, 25, h, 0, wall, hall);
        SB.Wall("Wall_W", new Vector3(-12.25f, h / 2, 10), false, 20, h, 0, wall, hall);
        SB.Box("Wall_E_South", new Vector3(12.25f, h / 2, 0.75f), new Vector3(0.5f, h, 2.5f), wall, hall);
        SB.Box("Wall_E_North", new Vector3(12.25f, h / 2, 13.25f), new Vector3(0.5f, h, 14.5f), wall, hall);
        SB.Box("Wall_E_Lintel", new Vector3(12.25f, 4.5f, 4), new Vector3(0.5f, 1, 4), wall, hall);
        // Ceiling with a skylight in the middle
        SB.Box("Ceiling_S", new Vector3(0, h + 0.25f, 3.5f), new Vector3(25, 0.5f, 7), wall, hall);
        SB.Box("Ceiling_N", new Vector3(0, h + 0.25f, 16.75f), new Vector3(25, 0.5f, 7.5f), wall, hall);
        SB.Box("Ceiling_W", new Vector3(-7.75f, h + 0.25f, 10), new Vector3(9.5f, 0.5f, 6), wall, hall);
        SB.Box("Ceiling_E", new Vector3(7.75f, h + 0.25f, 10), new Vector3(9.5f, 0.5f, 6), wall, hall);
        // Dark wood skirting
        SB.Box("Skirting_W", new Vector3(-11.95f, 0.2f, 10), new Vector3(0.1f, 0.4f, 20), trim, hall);
        SB.Box("Skirting_N", new Vector3(0, 0.2f, 19.95f), new Vector3(24, 0.4f, 0.1f), trim, hall);
        SB.Box("Carpet", new Vector3(0, 0.01f, 7), new Vector3(3, 0.02f, 12), carpet, hall);

        SB.Room("ExitRoom", 15.25f, 4, 6, 6, h, "W", 4, marble, wall, wall, level);

        // Tall windows (night outside) and skylight frame
        Transform windows = SB.Group("Windows", level);
        foreach (var z in new[] { 4f, 10f, 16f })
            SB.Box($"Window_W{z}", new Vector3(-11.97f, 2.8f, z), new Vector3(0.06f, 2.6f, 1.4f), glass, windows);
        foreach (var x in new[] { -6f, 6f })
            SB.Box($"Window_N{x}", new Vector3(x, 2.8f, 19.97f), new Vector3(1.4f, 2.6f, 0.06f), glass, windows);

        // Columns
        Transform cols = SB.Group("Columns", level);
        foreach (var x in new[] { -9f, 9f })
            foreach (var z in new[] { 4f, 10f, 16f })
            {
                SB.Prim(PrimitiveType.Cylinder, $"Column_{x}_{z}", new Vector3(x, h / 2, z), new Vector3(0.8f, h / 2, 0.8f), plinth, cols);
                SB.Box($"ColumnBase_{x}_{z}", new Vector3(x, 0.15f, z), new Vector3(1.1f, 0.3f, 1.1f), plinth, cols);
            }

        // Display cases with exhibits
        Transform cases = SB.Group("DisplayCases", level);
        PrimitiveType[] shapes = { PrimitiveType.Sphere, PrimitiveType.Cylinder, PrimitiveType.Cube };
        int k = 0;
        foreach (var x in new[] { -5.5f, 5.5f })
            foreach (var z in new[] { 3f, 9f, 15f })
            {
                Transform c = SB.Group($"Case_{++k:00}", cases);
                SB.Box("Plinth", new Vector3(x, 0.5f, z), new Vector3(1.2f, 1f, 1.2f), plinth, c);
                SB.Prim(shapes[k % 3], "Exhibit", new Vector3(x, 1.35f, z), Vector3.one * 0.5f, bronze, c, true, new Vector3(0, 20 * k, 0));
                SB.Box("Label", new Vector3(x, 0.8f, z - 0.62f), new Vector3(0.5f, 0.25f, 0.04f), trim, c);
            }
        // Benches
        SB.Box("Bench_W", new Vector3(-2.8f, 0.25f, 4), new Vector3(0.7f, 0.5f, 2.2f), trim, level);
        SB.Box("Bench_E", new Vector3(2.8f, 0.25f, 4), new Vector3(0.7f, 0.5f, 2.2f), trim, level);

        // CCTV mounts: students place cameras here
        Transform mounts = SB.Group("CCTV_Mounts", level);
        Vector3[] mountPos = { new Vector3(-11.4f, 4.5f, 0.6f), new Vector3(11.4f, 4.5f, 19.4f), new Vector3(-11.4f, 4.5f, 19.4f), new Vector3(1.4f, 4.5f, -15.4f) };
        for (int i = 0; i < mountPos.Length; i++)
        {
            Transform m = SB.Group($"CCTV_Mount_{i + 1:00}", mounts);
            SB.Box("Bracket", mountPos[i] + Vector3.up * 0.35f, new Vector3(0.15f, 0.5f, 0.15f), cctv, m);
            SB.Box("Body", mountPos[i], new Vector3(0.35f, 0.3f, 0.6f), cctv, m);
        }

        // ---------- Gameplay ----------
        Transform gameplay = SB.Group("Gameplay");
        // Golden statue on the central plinth, guarded by a rope barrier
        SB.Box("CentralPlinth", new Vector3(0, 0.6f, 16), new Vector3(2, 1.2f, 2), plinth, gameplay);
        SB.PickupItem(PrimitiveType.Capsule, "GoldenStatue", new Vector3(0, 2f, 16), new Vector3(0.5f, 0.6f, 0.5f), gold, gameplay, 40f);
        foreach (var x in new[] { -1.8f, 1.8f })
            foreach (var z in new[] { 14.2f, 17.8f })
                SB.Prim(PrimitiveType.Cylinder, "RopePost", new Vector3(x, 0.5f, z), new Vector3(0.12f, 0.5f, 0.12f), bronze, gameplay);
        SB.Box("Rope_E", new Vector3(1.8f, 0.9f, 16), new Vector3(0.05f, 0.05f, 3.6f), rope, gameplay);
        SB.Box("Rope_W", new Vector3(-1.8f, 0.9f, 16), new Vector3(0.05f, 0.05f, 3.6f), rope, gameplay);
        SB.Box("Rope_N", new Vector3(0, 0.9f, 17.8f), new Vector3(3.6f, 0.05f, 0.05f), rope, gameplay);

        // Blinking lasers (Effects layer = ready for the Culling Mask concept)
        Transform lasers = SB.Group("Lasers", gameplay);
        Laser("Laser_Corridor_1", new Vector3(0, 0.6f, -8), new Vector3(4, 0.05f, 0.05f), 0f, laser, lasers);
        Laser("Laser_Corridor_2", new Vector3(0, 1.3f, -4), new Vector3(4, 0.05f, 0.05f), 1.2f, laser, lasers);
        Laser("Laser_Statue_S", new Vector3(0, 0.5f, 13.5f), new Vector3(5, 0.05f, 0.05f), 0.6f, laser, lasers);
        Laser("Laser_Statue_Diag", new Vector3(0, 1.1f, 12.5f), new Vector3(6, 0.05f, 0.05f), 2f, laser, lasers);

        // Patrolling guard
        GameObject g = SB.Prim(PrimitiveType.Capsule, "Guard", new Vector3(-8, 1, 7), Vector3.one, guard, gameplay, false);
        g.GetComponent<Collider>().isTrigger = true;
        var rb = g.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        g.AddComponent<Hazard>().message = "Caught by the guard!";
        var patrol = g.AddComponent<Patrol>();
        patrol.pointA = new Vector3(-8, 1, 7);
        patrol.pointB = new Vector3(8, 1, 7);
        patrol.speed = 2.2f;
        SB.Deco(PrimitiveType.Sphere, "LampSocket", new Vector3(-8, 1.6f, 7.45f), Vector3.one * 0.18f, cctv, g.transform);

        var door = SB.Door(SB.Box("ExitDoor", new Vector3(12.25f, 2, 4), new Vector3(0.4f, 4, 4), trim, gameplay, false), 4.2f);
        SB.Trigger("ExitZone", new Vector3(16, 2, 4), new Vector3(3, 3, 4), gameplay).AddComponent<GoalZone>();

        var player = SB.Player(new Vector3(0, 1.1f, -11), 0, SB.Hex("#3D3D47"), false, 4.5f, 130f,
                               new Vector3(0, 2.6f, -4.5f), new Vector3(18, 0, 0));
        SB.Manager(player.transform, "Statue", 1, door, false, "Statue secured! Escape through the east door.", "Heist complete!")
          .transform.SetParent(gameplay);
        SB.SunAngle(new Vector3(35, 60, 0));
        SB.Finish(scene);
    }

    static void Laser(string name, Vector3 pos, Vector3 size, float offset, Material m, Transform parent)
    {
        GameObject l = SB.Prim(PrimitiveType.Cube, name, pos, size, m, parent, false);
        l.layer = SB.Effects;
        var col = l.GetComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(1, 6, 6); // easier to hit than the thin visual beam
        l.AddComponent<Hazard>().message = "Laser tripped!";
        var b = l.AddComponent<Blinker>();
        b.onTime = 2f;
        b.offTime = 1.6f;
        b.offset = offset;
    }
}
