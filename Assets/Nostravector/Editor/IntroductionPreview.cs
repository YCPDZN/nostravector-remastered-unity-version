using UnityEditor;
using UnityEditor.SceneManagement;

namespace Nostravector.EditorTools
{
    /// <summary>The introduction (Scripts/Prologue/Introduction.cs) and the prologue after it, as they are in a new game. No save is touched.</summary>
    static class IntroductionPreview
    {
        const string Entry = "Tools/Nostravector/Preview the introduction", Scene = "Assets/Nostravector/Scenes/Prologue.unity", Watching = "Nostravector.Introduction.Watching";

        [UnityEditor.MenuItem(Entry)]
        static void Watch()
        {
            SessionState.SetBool(Introduction.Preview, true);
            SessionState.SetBool(Watching, true);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene);
            EditorApplication.EnterPlaymode();
        }
        [UnityEditor.MenuItem(Entry, true)] static bool Can() => !EditorApplication.isPlayingOrWillChangePlaymode && AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene) != null;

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
