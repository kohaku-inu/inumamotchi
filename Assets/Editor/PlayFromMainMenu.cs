using UnityEditor;
using UnityEditor.SceneManagement;

// adds Inumamotchi > Play From Main Menu to the top menu:
// when ticked, Play always starts in MainMenu, whichever scene is open in the editor
public static class PlayFromMainMenu
{
    private const string MenuPath = "Inumamotchi/Play From Main Menu";
    private const string ScenePath = "Assets/Scenes/MainMenu.unity";
    private const string PrefKey = "Inumamotchi.PlayFromMainMenu";   // remembered on this computer

    // runs every time Unity reloads scripts, so the setting survives restarts
    [InitializeOnLoadMethod]
    private static void Apply() =>
        EditorApplication.delayCall += () => SetStartScene(EditorPrefs.GetBool(PrefKey, false));

    [MenuItem(MenuPath)]
    private static void Toggle()
    {
        bool on = !EditorPrefs.GetBool(PrefKey, false);
        EditorPrefs.SetBool(PrefKey, on);
        SetStartScene(on);
    }

    // shows the tick next to the menu item
    [MenuItem(MenuPath, true)]
    private static bool ToggleValidate()
    {
        Menu.SetChecked(MenuPath, EditorPrefs.GetBool(PrefKey, false));
        return true;
    }

    private static void SetStartScene(bool on)
    {
        // null = Unity's normal behaviour (play the open scene)
        EditorSceneManager.playModeStartScene = on ? AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) : null;
    }
}