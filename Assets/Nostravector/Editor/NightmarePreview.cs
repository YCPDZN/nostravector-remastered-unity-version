using UnityEditor;
using UnityEditor.SceneManagement;

namespace Nostravector.EditorTools
{
    /// <summary>Plays the nightmare of Chapter III, which nothing leads to yet, for a species that has one. No save is touched.</summary>
    static class NightmarePreview
    {
        const string Entry = "Tools/Nostravector/Preview a nightmare/", Scene = "Assets/Nostravector/Scenes/" + NightmareDirector.Here + ".unity";

        [UnityEditor.MenuItem(Entry + "Chompy")] static void Chompy() => Show(Species.Chompy);
        [UnityEditor.MenuItem(Entry + "Chompy", true)] static bool CanChompy() => Can(Species.Chompy);

        [UnityEditor.MenuItem(Entry + "Oilkoumene")] static void Oilkoumene() => Show(Species.Oilkoumene);
        [UnityEditor.MenuItem(Entry + "Oilkoumene", true)] static bool CanOilkoumene() => Can(Species.Oilkoumene);

        static bool Can(Species whose) => NightmareFile.Exists(whose) && AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene) != null && !EditorApplication.isPlayingOrWillChangePlaymode;

        static void Show(Species whose)
        {
            SessionState.SetInt(NightmareDirector.Preview, (int)whose);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene);
            EditorApplication.EnterPlaymode();
        }

        /// <summary>Afterwards the Play button starts whatever is open again.</summary>
        [InitializeOnLoadMethod]
        static void Listen() => EditorApplication.playModeStateChanged += change =>
        {
            if (change == PlayModeStateChange.EnteredEditMode && AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene) == Scene) EditorSceneManager.playModeStartScene = null;
        };
    }
}
