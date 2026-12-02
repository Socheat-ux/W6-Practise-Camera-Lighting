using UnityEditor;
using UnityEngine;

// 03 Sunrise to Sunset: a rice-field village with stilt houses. Collect 5 baskets before the timer ends.
// Students make the sun move with DayNight.cs.
public static class Theme03_SunriseToSunset
{
    [MenuItem("Tools/Starter Projects/03 Sunrise to Sunset")]
    static void Menu() { if (SB.ConfirmSave()) Build(); }

    static Material grass, dirt, water, dike, wood, darkWood, roof, window, trunk, palm, leaves, lampPost, lampGlass, basket, stone;

    public static void Build()
    {
        var scene = SB.Begin("03_SunriseToSunset");
        grass = SB.Mat("Grass", SB.Hex("#5C8C40"));
        dirt = SB.Mat("DirtPath", SB.Hex("#9C7A52"));
        water = SB.Mat("PaddyWater", SB.Hex("#5C8C7A"), 0.85f);
        dike = SB.Mat("PaddyDike", SB.Hex("#7A6B45"));
        wood = SB.Mat("HouseWood", SB.Hex("#8C5E38"));
        darkWood = SB.Mat("DarkWood", SB.Hex("#4D3321"));
        roof = SB.Mat("RoofTile", SB.Hex("#994028"));
        window = SB.Mat("Window", SB.Hex("#40331F"));
        trunk = SB.Mat("PalmTrunk", SB.Hex("#6B5438"));
        palm = SB.Mat("PalmLeaf", SB.Hex("#3D7A2E"));
        leaves = SB.Mat("TreeLeaf", SB.Hex("#4F8C38"));
        lampPost = SB.Mat("LampPost", SB.Hex("#33302B"));
        lampGlass = SB.Mat("LampGlass", SB.Hex("#E6D9A6"));
        basket = SB.Mat("Basket", SB.Hex("#C79A4D"));
        stone = SB.Mat("Stone", SB.Hex("#8A857A"));

        Transform level = SB.Group("Level");
        SB.Box("Ground", new Vector3(0, -0.25f, 0), new Vector3(90, 0.5f, 90), grass, level);
        Transform paths = SB.Group("Paths", level);
        SB.Box("Path_NS", new Vector3(0, 0.01f, 0), new Vector3(4, 0.02f, 80), dirt, paths);
        SB.Box("Path_EW", new Vector3(0, 0.01f, 0), new Vector3(80, 0.02f, 4), dirt, paths);

        // Rice paddies: 4 fields of 2x2 plots, each plot with low dikes and rice rows
        Transform paddies = SB.Group("RicePaddies", level);
        int p = 0;
        foreach (var fx in new[] { -1, 1 })
            foreach (var fz in new[] { -1, 1 })
                for (int i = 0; i < 2; i++)
                    for (int j = 0; j < 2; j++)
                        Paddy($"Paddy_{++p:00}", new Vector3(fx * (20 + i * 10), 0, fz * (20 + j * 10)), paddies);

        Transform houses = SB.Group("StiltHouses", level);
        House("House_01", new Vector3(-9, 0, 9), houses);
        House("House_02", new Vector3(9, 0, 9), houses);
        House("House_03", new Vector3(-9, 0, -9), houses);
        House("House_04", new Vector3(10, 0, -11), houses);

        // Well at the crossroads
        Transform well = SB.Group("Well", level);
        SB.Prim(PrimitiveType.Cylinder, "Wall", new Vector3(4, 0.45f, 4), new Vector3(1.6f, 0.45f, 1.6f), stone, well);
        SB.Box("PostL", new Vector3(3.3f, 1.3f, 4), new Vector3(0.12f, 1.4f, 0.12f), darkWood, well);
        SB.Box("PostR", new Vector3(4.7f, 1.3f, 4), new Vector3(0.12f, 1.4f, 0.12f), darkWood, well);
        SB.Box("Beam", new Vector3(4, 2, 4), new Vector3(1.6f, 0.12f, 0.12f), darkWood, well);

        // Street lamps along the paths (sockets only, no lights)
        Transform lamps = SB.Group("StreetLamps", level);
        int l = 0;
        foreach (var z in new[] { -30f, -18f, 18f, 30f }) Lamp($"Lamp_{++l:00}", new Vector3(2.6f, 0, z), lamps);
        foreach (var x in new[] { -30f, -18f, 18f, 30f }) Lamp($"Lamp_{++l:00}", new Vector3(x, 0, -2.6f), lamps);

        // Palms and trees around the village edge
        Transform trees = SB.Group("Trees", level);
        var rng = new System.Random(3);
        for (int i = 0; i < 26; i++)
        {
            float a = i / 26f * Mathf.PI * 2f;
            float r = 38f + (float)rng.NextDouble() * 4f;
            Vector3 pos = new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
            if (i % 2 == 0) Palm($"Palm_{i:00}", pos, 5f + (float)rng.NextDouble() * 2f, trees);
            else SB.Tree($"Tree_{i:00}", pos, 4.5f + (float)rng.NextDouble() * 2f, trunk, leaves, trees);
        }
        foreach (var pos in new[] { new Vector3(-4, 0, 14), new Vector3(14, 0, 4), new Vector3(-14, 0, -4), new Vector3(5, 0, -15) })
            Palm($"Palm_Village_{pos.x}_{pos.z}", pos, 6f, trees);

        // Low fence keeps the player inside
        Transform fence = SB.Group("Fence", level);
        SB.Box("Fence_N", new Vector3(0, 0.6f, 44), new Vector3(88, 1.2f, 0.3f), darkWood, fence);
        SB.Box("Fence_S", new Vector3(0, 0.6f, -44), new Vector3(88, 1.2f, 0.3f), darkWood, fence);
        SB.Box("Fence_E", new Vector3(44, 0.6f, 0), new Vector3(0.3f, 1.2f, 88), darkWood, fence);
        SB.Box("Fence_W", new Vector3(-44, 0.6f, 0), new Vector3(0.3f, 1.2f, 88), darkWood, fence);

        // ---------- Gameplay ----------
        Transform gameplay = SB.Group("Gameplay");
        Vector3[] baskets = { new Vector3(-20, 0.35f, 6), new Vector3(24, 0.35f, -6), new Vector3(-5, 0.35f, -26), new Vector3(5, 0.35f, 27), new Vector3(16, 0.35f, 16) };
        for (int i = 0; i < baskets.Length; i++)
            SB.PickupItem(PrimitiveType.Cylinder, $"Basket_{i + 1}", baskets[i], new Vector3(0.7f, 0.3f, 0.7f), basket, gameplay, 30f, false);

        var player = SB.Player(new Vector3(0, 1.1f, -34), 0, SB.Hex("#D94D33"), false, 6f, 130f,
                               new Vector3(0, 3f, -6f), new Vector3(15, 0, 0));
        SB.Manager(player.transform, "Baskets", 5, null, true, "", "Harvest done before dark!", 150f)
          .transform.SetParent(gameplay);
        SB.SunAngle(new Vector3(20, -60, 0));
        SB.Finish(scene);
    }

    static void Paddy(string name, Vector3 c, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        SB.Box("Water", c + new Vector3(0, -0.02f, 0), new Vector3(9.2f, 0.06f, 9.2f), water, g);
        SB.Box("Dike_N", c + new Vector3(0, 0.15f, 4.8f), new Vector3(10, 0.3f, 0.4f), dike, g);
        SB.Box("Dike_S", c + new Vector3(0, 0.15f, -4.8f), new Vector3(10, 0.3f, 0.4f), dike, g);
        SB.Box("Dike_E", c + new Vector3(4.8f, 0.15f, 0), new Vector3(0.4f, 0.3f, 9.2f), dike, g);
        SB.Box("Dike_W", c + new Vector3(-4.8f, 0.15f, 0), new Vector3(0.4f, 0.3f, 9.2f), dike, g);
        for (int r = -3; r <= 3; r++)
            SB.Deco(PrimitiveType.Cube, $"RiceRow_{r + 4}", c + new Vector3(r * 1.2f, 0.2f, 0), new Vector3(0.25f, 0.4f, 8.5f), palm, g);
    }

    static void House(string name, Vector3 b, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        foreach (var x in new[] { -2.2f, 2.2f })
            foreach (var z in new[] { -1.7f, 1.7f })
                SB.Prim(PrimitiveType.Cylinder, "Post", b + new Vector3(x, 1.2f, z), new Vector3(0.25f, 1.2f, 0.25f), darkWood, g);
        SB.Box("Deck", b + new Vector3(0, 2.55f, 0), new Vector3(5.2f, 0.3f, 4.2f), wood, g);
        SB.Box("Walls", b + new Vector3(0, 3.7f, 0), new Vector3(4.4f, 2f, 3.4f), wood, g);
        // Gable roof: two panels meeting at a ridge along X
        SB.Box("Roof_N", b + new Vector3(0, 5.25f, 1.1f), new Vector3(5.6f, 0.18f, 2.7f), roof, g, true, new Vector3(30, 0, 0));
        SB.Box("Roof_S", b + new Vector3(0, 5.25f, -1.1f), new Vector3(5.6f, 0.18f, 2.7f), roof, g, true, new Vector3(-30, 0, 0));
        SB.Box("Gable_E", b + new Vector3(2.15f, 5.05f, 0), new Vector3(0.1f, 0.9f, 2.2f), wood, g);
        SB.Box("Gable_W", b + new Vector3(-2.15f, 5.05f, 0), new Vector3(0.1f, 0.9f, 2.2f), wood, g);
        // Windows + door on the south face (where the warm light will glow)
        SB.Box("Window_L", b + new Vector3(-1.2f, 3.9f, -1.72f), new Vector3(0.8f, 0.7f, 0.05f), window, g);
        SB.Box("Window_R", b + new Vector3(1.2f, 3.9f, -1.72f), new Vector3(0.8f, 0.7f, 0.05f), window, g);
        SB.Box("Door", b + new Vector3(0, 3.4f, -1.72f), new Vector3(0.9f, 1.4f, 0.05f), darkWood, g);
        SB.Box("Ladder", b + new Vector3(0, 1.3f, -3.1f), new Vector3(0.9f, 0.1f, 3f), darkWood, g, true, new Vector3(-50, 0, 0));
        SB.Prim(PrimitiveType.Sphere, "PorchLampSocket", b + new Vector3(0, 4.6f, -1.85f), Vector3.one * 0.2f, lampGlass, g);
    }

    static void Lamp(string name, Vector3 b, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        SB.Prim(PrimitiveType.Cylinder, "Post", b + new Vector3(0, 1.6f, 0), new Vector3(0.12f, 1.6f, 0.12f), lampPost, g);
        SB.Prim(PrimitiveType.Sphere, "LampSocket", b + new Vector3(0, 3.35f, 0), Vector3.one * 0.35f, lampGlass, g);
    }

    static void Palm(string name, Vector3 b, float h, Transform parent)
    {
        Transform g = SB.Group(name, parent);
        SB.Prim(PrimitiveType.Cylinder, "Trunk", b + new Vector3(0, h / 2, 0), new Vector3(0.3f, h / 2, 0.3f), trunk, g, true, new Vector3(4, 0, 3));
        for (int i = 0; i < 6; i++)
            SB.Deco(PrimitiveType.Cube, $"Frond_{i}", b + new Vector3(0, h, 0), new Vector3(3.2f, 0.08f, 0.7f), palm, g, new Vector3(0, i * 60f, -18));
        SB.Deco(PrimitiveType.Sphere, "Coconuts", b + new Vector3(0, h - 0.3f, 0), Vector3.one * 0.6f, darkWood, g);
    }
}
