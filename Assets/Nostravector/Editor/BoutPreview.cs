using UnityEditor;
using UnityEditor.SceneManagement;

namespace Nostravector.EditorTools
{
    /// <summary>A bout on the ice by the station, with somebody new after every one (Scripts/Frontier/Rehearsal.cs). No save is read or written.</summary>
    static class BoutPreview
    {
        const string Entry = "Tools/Nostravector/Preview a bout/", Scene = "Assets/Nostravector/Scenes/Antarctica.unity";

        [UnityEditor.MenuItem(Entry + "Fight")] static void Fight() => Begin(1);
        [UnityEditor.MenuItem(Entry + "Fight", true)] static bool CanFight() => Can;
        [UnityEditor.MenuItem(Entry + "Watch")] static void Watch() => Begin(2);
        [UnityEditor.MenuItem(Entry + "Watch", true)] static bool CanWatch() => Can;

        static bool Can => AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene) != null && !EditorApplication.isPlayingOrWillChangePlaymode;

        static void Begin(int how)
        {
            SessionState.SetInt(FrontierDirector.Trial, how);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene);
            EditorApplication.EnterPlaymode();
        }

        /// <summary>Afterwards the Play button starts the game as usual.</summary>
        [InitializeOnLoadMethod]
        static void Listen() => EditorApplication.playModeStateChanged += change =>
        {
            if (change != PlayModeStateChange.EnteredEditMode || SessionState.GetInt(FrontierDirector.Trial, 0) == 0) return;
            SessionState.SetInt(FrontierDirector.Trial, 0);
            EditorSceneManager.playModeStartScene = null;
        };
    }
}
