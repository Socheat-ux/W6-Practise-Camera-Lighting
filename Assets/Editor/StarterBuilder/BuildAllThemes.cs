using UnityEditor;
using UnityEditor.SceneManagement;

// Tools > Starter Projects > Build All 7 Themes
// Rebuilds every theme scene into Assets/Scenes and adds them to Build Settings.
public static class BuildAllThemes
{
    [MenuItem("Tools/Starter Projects/Build All 7 Themes", priority = 0)]
    static void BuildAll()
    {
        if (!SB.ConfirmSave()) return;
        Theme01_HauntedTemple.Build();
        Theme02_SecurityCamHeist.Build();
        Theme03_SunriseToSunset.Build();
        Theme04_MinimapRacer.Build();
        Theme05_GlowCave.Build();
        Theme06_BossArena.Build();
        Theme07_FlatWorldPuzzle.Build();
        EditorSceneManager.OpenScene("Assets/Scenes/01_HauntedTemple.unity");
        EditorUtility.DisplayDialog("Starter Projects", "All 7 theme scenes are built in Assets/Scenes.", "OK");
    }
}
