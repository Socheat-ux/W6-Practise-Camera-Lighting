using UnityEditor;
using UnityEngine;

// 07 Flat World Puzzle: floating sky islands. The bridge pieces drift apart in Perspective view
// and line up into a path when the Main Camera is Orthographic (students add the P toggle via CamSwitch).
public static class Theme07_FlatWorldPuzzle
{
    [MenuItem("Tools/Starter Projects/07 Flat World Puzzle")]
    static void Menu() { if (SB.ConfirmSave()) Build(); }

    static Material grassTop, earth, rock, bridge, trunk, leaves, cloud, flagPole, flagCloth, arch;

    public static void Build()
    {
        var scene = SB.Begin("07_FlatWorldPuzzle");
        grassTop = SB.Mat("IslandGrass", SB.Hex("#8CD9A6"));
        earth = SB.Mat("IslandEarth", SB.Hex("#C7A68C"));
        rock = SB.Mat("FloatingRock", SB.Hex("#A699BF"));
        bridge = SB.Mat("BridgeTile", SB.Hex("#F2B8A6"));
        trunk = SB.Mat("TreeTrunk", SB.Hex("#A6806B"));
        leaves = SB.Mat("TreePastel", SB.Hex("#F2A6C7"));
        cloud = SB.Mat("Cloud", SB.Hex("#F7F5FA"));
        flagPole = SB.Mat("FlagPole", SB.Hex("#5A5266"));
        flagCloth = SB.Mat("FlagCloth", SB.Hex("#FFD966"));
        arch = SB.Mat("TempleArch", SB.Hex("#E6D9BF"));

        Transform level = SB.Group("Level");
        Island("Island_Start", new Vector3(0, 0, 0), 8, level);
        Island("Island_Middle", new Vector3(0, 0, 16), 6, level);
        Island("Island_Goal", new Vector3(0, 0, 32), 8, level);

        // Decoration: trees, broken temple arches, small floating rocks, clouds
        Transform deco = SB.Group("Decoration", level);
        SB.Tree("Tree_Start_1", new Vector3(-2.8f, 0, -2.5f), 3.5f, trunk, leaves, deco);
        SB.Tree("Tree_Start_2", new Vector3(2.8f, 0, -2.8f), 3f, trunk, leaves, deco);
        SB.Tree("Tree_Goal", new Vector3(-2.8f, 0, 34.5f), 3.5f, trunk, leaves, deco);
        Arch("Arch_Start", new Vector3(0, 0, 3.4f), deco);
        Arch("Arch_Goal", new Vector3(0, 0, 28.6f), deco);
        // Broken bridge stubs (decor only) hint where the path should be
        SB.Box("Stub_Start", new Vector3(0, -0.25f, 4.4f), new Vector3(2.4f, 0.5f, 0.8f), bridge, deco);
        SB.Box("Stub_Goal", new Vector3(0, -0.25f, 27.6f), new Vector3(2.4f, 0.5f, 0.8f), bridge, deco);

        var rng = new System.Random(7);
        for (int i = 0; i < 14; i++)
        {
            Vector3 p = new Vector3(((float)rng.NextDouble() - 0.5f) * 40f, -6f + (float)rng.NextDouble() * 10f, -6f + (float)rng.NextDouble() * 44f);
            if (Mathf.Abs(p.x) < 6f) p.x += Mathf.Sign(p.x == 0 ? 1 : p.x) * 7f;
            float s = 0.6f + (float)rng.NextDouble() * 1.6f;
            SB.Box($"FloatingRock_{i:00}", p, Vector3.one * s, rock, deco, true, new Vector3(45, (float)rng.NextDouble() * 90f, 35));
        }
        for (int i = 0; i < 10; i++)
        {
            Vector3 p = new Vector3(((float)rng.NextDouble() - 0.5f) * 70f, 6f + (float)rng.NextDouble() * 10f, -10f + (float)rng.NextDouble() * 60f);
            Transform c = SB.Group($"Cloud_{i:00}", deco);
            for (int k = 0; k < 3; k++)
                SB.Deco(PrimitiveType.Sphere, "Puff", p + new Vector3(k * 1.8f - 1.8f, k == 1 ? 0.6f : 0f, 0), new Vector3(3f, 1.8f, 2.4f), cloud, c);
        }

        // ---------- Gameplay ----------
        Transform gameplay = SB.Group("Gameplay");
        Transform pieces = SB.Group("BridgePieces", gameplay);
        float[] zs = { 5.5f, 8.5f, 11.5f, 20.5f, 23.5f, 26.5f };
        Vector3[] scatter = {
            new Vector3(2.5f, 1.5f, 0), new Vector3(-3f, -1.5f, 0), new Vector3(1.5f, 2.5f, 0),
            new Vector3(-2.5f, 2f, 0), new Vector3(3f, -1f, 0), new Vector3(-1.5f, -2.5f, 0) };
        var bridgePieces = new Transform[zs.Length];
        for (int i = 0; i < zs.Length; i++)
        {
            GameObject piece = SB.Box($"Piece_{i + 1}", new Vector3(0, -0.25f, zs[i]), new Vector3(3, 0.5f, 3), bridge, pieces, false);
            bridgePieces[i] = piece.transform;
        }
        var vb = pieces.gameObject.AddComponent<ViewBridge>();
        vb.pieces = bridgePieces;
        vb.scatterOffsets = scatter;

        // Goal flag
        Transform flag = SB.Group("GoalFlag", gameplay);
        SB.Prim(PrimitiveType.Cylinder, "Pole", new Vector3(1.5f, 2, 33), new Vector3(0.15f, 2, 0.15f), flagPole, flag);
        SB.Deco(PrimitiveType.Cube, "Cloth", new Vector3(2.3f, 3.5f, 33), new Vector3(1.5f, 0.9f, 0.05f), flagCloth, flag);
        SB.Trigger("GoalZone", new Vector3(0, 2, 33), new Vector3(4, 4, 4), gameplay).AddComponent<GoalZone>();

        var player = SB.Player(new Vector3(0, 1.1f, -1.5f), 0, SB.Hex("#5966D9"), false, 4f, 120f,
                               new Vector3(0, 3.5f, -7f), new Vector3(20, 0, 0));
        var gm = SB.Manager(player.transform, "", 0, null, false, "Flatten the world (P) to line up the bridge!", "You crossed the flat world!");
        gm.killY = -12f;
        gm.transform.SetParent(gameplay);

        // Main camera starts in Perspective; orthographic size ready for the toggle
        if (Camera.main != null) Camera.main.orthographicSize = 9f;
        SB.SunAngle(new Vector3(55, -40, 0));
        SB.Finish(scene);
    }

    static void Island(string name, Vector3 top, float size, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        SB.Box("Grass", top + Vector3.down * 0.25f, new Vector3(size, 0.5f, size), grassTop, g);
        SB.Box("Earth", top + Vector3.down * 1.5f, new Vector3(size * 0.9f, 2f, size * 0.9f), earth, g);
        SB.Box("Root_1", top + Vector3.down * 3.3f, new Vector3(size * 0.6f, 1.6f, size * 0.6f), earth, g, true, new Vector3(0, 20, 0));
        SB.Box("Root_2", top + Vector3.down * 4.6f, new Vector3(size * 0.3f, 1.2f, size * 0.3f), rock, g, true, new Vector3(0, 45, 0));
    }

    static void Arch(string name, Vector3 b, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        SB.Box("Pillar_L", b + new Vector3(-1.7f, 1.6f, 0), new Vector3(0.5f, 3.2f, 0.5f), arch, g);
        SB.Box("Pillar_R", b + new Vector3(1.7f, 1.6f, 0), new Vector3(0.5f, 3.2f, 0.5f), arch, g);
        SB.Box("Lintel", b + new Vector3(0, 3.4f, 0), new Vector3(4.2f, 0.4f, 0.6f), arch, g);
    }
}
