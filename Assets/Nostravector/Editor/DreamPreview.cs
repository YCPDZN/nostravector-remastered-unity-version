using UnityEditor;
using UnityEditor.SceneManagement;

namespace Nostravector.EditorTools
{
    /// <summary>Starts the game in the dream of Chapter I, for whichever species is chosen. No save is touched.</summary>
    static class DreamPreview
    {
        const string Entry = "Tools/Nostravector/Preview a dream/", Station = "Assets/Nostravector/Scenes/Station.unity";

        [UnityEditor.MenuItem(Entry + "Human")] static void Human() => Show(Species.Human);
        [UnityEditor.MenuItem(Entry + "Erisian")] static void Erisian() => Show(Species.Erisian);
        [UnityEditor.MenuItem(Entry + "Chompy")] static void Chompy() => Show(Species.Chompy);
        [UnityEditor.MenuItem(Entry + "Grek")] static void Grek() => Show(Species.Grek);
        [UnityEditor.MenuItem(Entry + "Taredesiban")] static void Taredesiban() => Show(Species.Taredesiban);
        [UnityEditor.MenuItem(Entry + "Oilkoumene")] static void Oilkoumene() => Show(Species.Oilkoumene);
        [UnityEditor.MenuItem(Entry + "Hamadalian")] static void Hamadalian() => Show(Species.Hamadalian);
        [UnityEditor.MenuItem(Entry + "Minotaurus")] static void Minotaurus() => Show(Species.Minotaurus);
        [UnityEditor.MenuItem(Entry + "Grob")] static void Grob() => Show(Species.Grob);
        [UnityEditor.MenuItem(Entry + "Conqrix")] static void Conqrix() => Show(Species.Conqrix);

        static void Show(Species whose)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetInt(StationDirector.DreamPreview, (int)whose);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Station);
            EditorApplication.EnterPlaymode();
        }

        /// <summary>Afterwards the Play button starts whatever is open again.</summary>
        [InitializeOnLoadMethod]
        static void Listen() => EditorApplication.playModeStateChanged += change =>
        {
            if (change == PlayModeStateChange.EnteredEditMode && AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene) == Station) EditorSceneManager.playModeStartScene = null;
        };
    }
}
