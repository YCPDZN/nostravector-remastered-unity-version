using UnityEditor;
using UnityEditor.SceneManagement;

namespace Nostravector.EditorTools
{
    /// <summary>Every kind of storm, live, on a world that has it (Scripts/Space/SpaceStorms.cs). It comes a few seconds after the warning, and one can walk about in it. No save is touched.</summary>
    static class StormPreview
    {
        const string Entry = "Tools/Nostravector/Watch a storm/", Space = "Assets/Nostravector/Scenes/" + SpaceDirector.Here + ".unity", Watching = "Nostravector.Storm.Watching";

        [UnityEditor.MenuItem(Entry + "Singularity storm (Carax)")] static void Singularity() => Watch("carax");
        [UnityEditor.MenuItem(Entry + "Dust storm (Mars)")] static void Dust() => Watch("mars");
        [UnityEditor.MenuItem(Entry + "Toxic storm (Venus)")] static void Toxic() => Watch("venus");
        [UnityEditor.MenuItem(Entry + "Methane rain (Titan)")] static void Methane() => Watch("titan");
        [UnityEditor.MenuItem(Entry + "Blizzard (Nadir I)")] static void Blizzard() => Watch("nadir");
        [UnityEditor.MenuItem(Entry + "Firestorm (Vey)")] static void Fire() => Watch("vey");
        [UnityEditor.MenuItem(Entry + "Ash storm (Steca)")] static void Ash() => Watch("steca");
        [UnityEditor.MenuItem(Entry + "Superstorm (Siren)")] static void Super() => Watch("siren");
        [UnityEditor.MenuItem(Entry + "Rain (Thalassa)")] static void Rain() => Watch("thalassa");

        /// <summary>Over a field in France. That is the other scene, and BoutPreview.cs tidies up after it.</summary>
        [UnityEditor.MenuItem(Entry + "Rain (Earth)")]
        static void Earth()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetInt(FrontierDirector.Trial, FrontierDirector.Rainy);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Nostravector/Scenes/Antarctica.unity");
            EditorApplication.EnterPlaymode();
        }

        static void Watch(string world)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetString(SpaceDirector.StormAt, world);
            SessionState.SetBool(Watching, true);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Space);
            EditorApplication.EnterPlaymode();
        }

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
