using UnityEditor;
using UnityEditor.SceneManagement;

namespace Nostravector.EditorTools
{
    /// <summary>Carax ore being mined on Carax, live (Scripts/Space/SpaceFootage.cs). Afterwards whoever watches can play on there. No save is touched.</summary>
    static class FootagePreview
    {
        const string Entry = "Tools/Nostravector/Watch Carax ore", Space = "Assets/Nostravector/Scenes/" + SpaceDirector.Here + ".unity", Watching = "Nostravector.Footage.Watching";

        [UnityEditor.MenuItem(Entry)]
        static void Watch()
        {
            SessionState.SetBool(SpaceDirector.Footage, true);
            SessionState.SetBool(Watching, true);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Space);
            EditorApplication.EnterPlaymode();
        }
        [UnityEditor.MenuItem(Entry, true)] static bool Can() => !EditorApplication.isPlayingOrWillChangePlaymode && AssetDatabase.LoadAssetAtPath<SceneAsset>(Space) != null;

        /// <summary>Afterwards the Play button starts the game as usual.</summary>
        [InitializeOnLoadMethod]
        static void Listen() => EditorApplication.playModeStateChanged += change =>
        {
            if (change != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(Watching, false)) return;
            SessionState.EraseBool(Watching);
            EditorSceneManager.playModeStartScene = null;
        };
    }
}
