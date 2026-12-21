using UnityEditor;
using UnityEditor.SceneManagement;

// EDITOR ONLY - not part of the built game.
// Pressing Play in Unity always starts from the Main Menu scene,
// even when Level 1, 2 or 3 is the scene that is open.
[InitializeOnLoad]
public static class StartFromMainMenu
{
    static StartFromMainMenu()
    {
        EditorSceneManager.playModeStartScene =
            AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Main Menu.unity");
    }
}
