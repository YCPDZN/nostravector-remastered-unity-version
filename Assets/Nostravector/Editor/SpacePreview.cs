using UnityEditor;
using UnityEditor.SceneManagement;

namespace Nostravector.EditorTools
{
    /// <summary>Plays the trial, Hawthorne on Mars, or space with a full purse, without having got there. No save is touched.</summary>
    static class SpacePreview
    {
        const string Space = "Assets/Nostravector/Scenes/" + SpaceDirector.Here + ".unity", Film = "Assets/Nostravector/Scenes/" + NightmareDirector.Here + ".unity";
        const string OfSpace = "Tools/Nostravector/Preview space", OfTrial = "Tools/Nostravector/Preview the trial", OfSol = "Tools/Nostravector/Preview Hawthorne on Mars";

        [UnityEditor.MenuItem(OfSpace)]
        static void Fly()
        {
            SessionState.SetBool(SpaceDirector.Preview, true);
            Play(Space);
        }
        [UnityEditor.MenuItem(OfSpace, true)] static bool CanFly() => Can(Space);

        [UnityEditor.MenuItem(OfTrial)]
        static void Watch() => Roll(NightmareDirector.Trial);
        [UnityEditor.MenuItem(OfSol)]
        static void Land() => Roll(NightmareDirector.Sol);
        [UnityEditor.MenuItem(OfSol, true)] static bool CanLand() => Can(Film);

        internal static void Roll(string film)
        {
            SessionState.SetInt(NightmareDirector.Preview, (int)Species.Human);
            SessionState.SetString(NightmareDirector.PreviewFrom, "");
            SessionState.SetString(NightmareDirector.PreviewFilm, film);
            Play(Film);
        }
        [UnityEditor.MenuItem(OfTrial, true)] static bool CanWatch() => Can(Film);

        static bool Can(string scene) => !EditorApplication.isPlayingOrWillChangePlaymode && AssetDatabase.LoadAssetAtPath<SceneAsset>(scene) != null;

        static void Play(string scene)
        {
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(scene);
            EditorApplication.EnterPlaymode();
        }

        /// <summary>Afterwards the Play button starts whatever is open again.</summary>
        [InitializeOnLoadMethod]
        static void Listen() => EditorApplication.playModeStateChanged += change =>
        {
            if (change != PlayModeStateChange.EnteredEditMode) return;
            string scene = AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene);
            if (scene == Space || scene == Film) EditorSceneManager.playModeStartScene = null;
        };
    }
}
