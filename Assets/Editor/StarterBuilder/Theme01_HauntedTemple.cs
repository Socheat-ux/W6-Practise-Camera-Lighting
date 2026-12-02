using UnityEditor;
using UnityEngine;

// 01 Haunted Temple: night inside an Angkor-style stone temple. Find 3 relics, escape through the gate.
public static class Theme01_HauntedTemple
{
    [MenuItem("Tools/Starter Projects/01 Haunted Temple")]
    static void Menu() { if (SB.ConfirmSave()) Build(); }

    public static void Build()
    {
        var scene = SB.Begin("01_HauntedTemple");
        Material stone = SB.Mat("Stone", SB.Hex("#736E66"));
        Material floor = SB.Mat("StoneFloor", SB.Hex("#4D4742"));
        Material sand = SB.Mat("Sandstone", SB.Hex("#9E8561"));
        Material moss = SB.Mat("Moss", SB.Hex("#4F6B3A"));
        Material wood = SB.Mat("TorchWood", SB.Hex("#59381F"));
        Material socket = SB.Mat("FlameSocket", SB.Hex("#E68C33"));
        Material gold = SB.Mat("RelicGold", SB.Hex("#F2BF33"), 0.7f);
        Material gate = SB.Mat("GateStone", SB.Hex("#3F3D3A"));

        Transform level = SB.Group("Level");
        Transform floors = SB.Group("Floors", level);
        SB.Box("Floor_A", new Vector3(0, -0.25f, 13), new Vector3(4, 0.5f, 26), floor, floors);
        SB.Box("Floor_B", new Vector3(13, -0.25f, 28), new Vector3(30, 0.5f, 4), floor, floors);

        Transform walls = SB.Group("Walls", level);
        SB.Box("Wall_Start", new Vector3(0, 2, -0.25f), new Vector3(5, 4, 0.5f), stone, walls);
        SB.Box("Wall_A_Left", new Vector3(-2.25f, 2, 15), new Vector3(0.5f, 4, 31), stone, walls);
        SB.Box("Wall_A_Right", new Vector3(2.25f, 2, 12.75f), new Vector3(0.5f, 4, 26.5f), stone, walls);
        SB.Box("Wall_B_North", new Vector3(13, 2, 30.25f), new Vector3(31, 4, 0.5f), stone, walls);
        SB.Box("Wall_B_South", new Vector3(15.25f, 2, 25.75f), new Vector3(26.5f, 4, 0.5f), stone, walls);
        SB.Box("Wall_End", new Vector3(28.25f, 2, 28), new Vector3(0.5f, 4, 4), stone, walls);
        // Stone trim along wall bases
        SB.Box("Trim_A_Left", new Vector3(-1.95f, 0.15f, 15), new Vector3(0.12f, 0.3f, 30), sand, walls);
        SB.Box("Trim_B_North", new Vector3(13, 0.15f, 29.95f), new Vector3(30, 0.3f, 0.12f), sand, walls);

        // Ceiling with 2 open gaps = moonlight shafts over relic 1 and relic 3
        Transform ceiling = SB.Group("Ceiling", level);
        SB.Box("Ceiling_A1", new Vector3(0, 4.25f, 5.75f), new Vector3(5, 0.5f, 12.5f), stone, ceiling);
        SB.Box("Ceiling_A2", new Vector3(0, 4.25f, 23.25f), new Vector3(5, 0.5f, 14.5f), stone, ceiling);
        SB.Box("Ceiling_B1", new Vector3(6.25f, 4.25f, 28), new Vector3(7.5f, 0.5f, 5), stone, ceiling);
        SB.Box("Ceiling_B2", new Vector3(21.25f, 4.25f, 28), new Vector3(14.5f, 0.5f, 5), stone, ceiling);
        // Collapsed stones under the gaps + moss
        SB.Box("Rubble_01", new Vector3(1.2f, 0.25f, 15.2f), new Vector3(0.9f, 0.5f, 0.7f), stone, ceiling, true, new Vector3(0, 25, 8));
        SB.Box("Rubble_02", new Vector3(11, 0.2f, 26.8f), new Vector3(0.8f, 0.4f, 1f), stone, ceiling, true, new Vector3(0, -15, 0));
        SB.Box("Moss_01", new Vector3(0, 0.01f, 14), new Vector3(3.5f, 0.02f, 3.5f), moss, ceiling);
        SB.Box("Moss_02", new Vector3(12, 0.01f, 28), new Vector3(3.5f, 0.02f, 3.5f), moss, ceiling);

        Transform carvings = SB.Group("ApsaraCarvings", level);
        foreach (var z in new[] { 4f, 24f })
            Carving($"Carving_W{z}", new Vector3(-1.97f, 2, z), false, sand, carvings);
        foreach (var x in new[] { 8f, 19f })
            Carving($"Carving_N{x}", new Vector3(x, 2, 29.97f), true, sand, carvings);

        Transform statues = SB.Group("NagaStatues", level);
        Naga("Naga_01", new Vector3(-1.4f, 0, 1.5f), stone, sand, statues);
        Naga("Naga_02", new Vector3(1.4f, 0, 1.5f), stone, sand, statues);
        Naga("Naga_03", new Vector3(20.5f, 0, 26.6f), stone, sand, statues);
        Naga("Naga_04", new Vector3(20.5f, 0, 29.4f), stone, sand, statues);

        // Torches: pole + flame socket. NO lights: students add a Point Light to each socket.
        Transform torches = SB.Group("Torches", level);
        int t = 1;
        foreach (var z in new[] { 4f, 10f, 18f, 23f }) Torch(t++, new Vector3(1.85f, 0, z), wood, socket, torches);
        foreach (var z in new[] { 7f, 20f }) Torch(t++, new Vector3(-1.85f, 0, z), wood, socket, torches);
        foreach (var x in new[] { 5f, 16f }) Torch(t++, new Vector3(x, 0, 29.85f), wood, socket, torches);
        foreach (var x in new[] { 8f, 18f }) Torch(t++, new Vector3(x, 0, 26.15f), wood, socket, torches);

        Transform gameplay = SB.Group("Gameplay");
        Relic("Relic_01", new Vector3(-1.3f, 0, 14), stone, gold, gameplay);
        Relic("Relic_02", new Vector3(-1.2f, 0, 29.2f), stone, gold, gameplay);
        Relic("Relic_03", new Vector3(12, 0, 29.2f), stone, gold, gameplay);

        var door = SB.Door(SB.Box("ExitGate", new Vector3(22, 2, 28), new Vector3(0.5f, 4, 4), gate, gameplay, false), 4.2f);
        SB.Trigger("ExitZone", new Vector3(26, 2, 28), new Vector3(3, 3.5f, 3.5f), gameplay).AddComponent<GoalZone>();

        var player = SB.Player(new Vector3(0, 1.1f, 5), 0, SB.Hex("#3366BF"), false, 4f, 120f,
                               new Vector3(0, 2.4f, -4.2f), new Vector3(15, 0, 0));
        SB.Manager(player.transform, "Relics", 3, door, false, "The gate is open. Find the exit!", "You escaped the temple!")
          .transform.SetParent(gameplay);
        SB.SunAngle(new Vector3(50, -30, 0));
        SB.Finish(scene);
    }

    static void Carving(string name, Vector3 pos, bool alongX, Material m, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        Vector3 panel = alongX ? new Vector3(1.4f, 1.8f, 0.06f) : new Vector3(0.06f, 1.8f, 1.4f);
        SB.Box("Panel", pos, panel, m, g);
        // Simple dancer silhouette in relief: head, body, two arms
        Vector3 n = alongX ? new Vector3(0, 0, -0.06f) : new Vector3(0.06f, 0, 0);
        SB.Box("Head", pos + n + Vector3.up * 0.55f, Vector3.one * 0.22f, m, g);
        SB.Box("Body", pos + n, alongX ? new Vector3(0.25f, 0.8f, 0.06f) : new Vector3(0.06f, 0.8f, 0.25f), m, g);
        Vector3 side = alongX ? Vector3.right : Vector3.forward;
        SB.Box("ArmL", pos + n + Vector3.up * 0.25f - side * 0.3f, alongX ? new Vector3(0.5f, 0.08f, 0.06f) : new Vector3(0.06f, 0.08f, 0.5f), m, g, true, alongX ? new Vector3(0, 0, 30) : new Vector3(30, 0, 0));
        SB.Box("ArmR", pos + n + Vector3.up * 0.25f + side * 0.3f, alongX ? new Vector3(0.5f, 0.08f, 0.06f) : new Vector3(0.06f, 0.08f, 0.5f), m, g, true, alongX ? new Vector3(0, 0, -30) : new Vector3(-30, 0, 0));
    }

    static void Naga(string name, Vector3 p, Material stone, Material sand, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        SB.Box("Base", p + new Vector3(0, 0.2f, 0), new Vector3(0.7f, 0.4f, 0.7f), stone, g);
        SB.Prim(PrimitiveType.Cylinder, "Body", p + new Vector3(0, 1.1f, 0), new Vector3(0.35f, 0.7f, 0.35f), sand, g);
        // Fan of heads
        for (int i = -2; i <= 2; i++)
            SB.Prim(PrimitiveType.Sphere, $"Head_{i + 3}", p + new Vector3(i * 0.22f, 2.0f - Mathf.Abs(i) * 0.12f, 0), Vector3.one * 0.3f, sand, g);
        SB.Box("Hood", p + new Vector3(0, 1.95f, -0.12f), new Vector3(1.2f, 0.7f, 0.1f), sand, g);
    }

    static void Torch(int i, Vector3 p, Material wood, Material socket, Transform parent)
    {
        Transform g = SB.Group($"Torch_{i:00}", parent);
        SB.Box("Pole", p + new Vector3(0, 1.9f, 0), new Vector3(0.15f, 0.6f, 0.15f), wood, g);
        SB.Prim(PrimitiveType.Sphere, "FlameSocket", p + new Vector3(0, 2.3f, 0), Vector3.one * 0.2f, socket, g);
    }

    static void Relic(string name, Vector3 p, Material stone, Material gold, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        SB.Box("Pedestal", p + new Vector3(0, 0.5f, 0), new Vector3(0.8f, 1f, 0.8f), stone, g);
        SB.PickupItem(PrimitiveType.Sphere, "Relic", p + new Vector3(0, 1.4f, 0), Vector3.one * 0.45f, gold, g);
    }
}
