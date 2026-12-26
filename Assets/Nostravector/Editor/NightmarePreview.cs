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

        [UnityEditor.MenuItem(Entry + "Conqrix")] static void Conqrix() => Show(Species.Conqrix);
        [UnityEditor.MenuItem(Entry + "Conqrix", true)] static bool CanConqrix() => Can(Species.Conqrix);

        [UnityEditor.MenuItem(Entry + "Conqrix, from the empire")] static void Empire() => Show(Species.Conqrix, NightmareSets.Empire);
        [UnityEditor.MenuItem(Entry + "Conqrix, from the empire", true)] static bool CanEmpire() => Can(Species.Conqrix);

        [UnityEditor.MenuItem(Entry + "Erisian")] static void Erisian() => Show(Species.Erisian);
        [UnityEditor.MenuItem(Entry + "Erisian", true)] static bool CanErisian() => Can(Species.Erisian);

        [UnityEditor.MenuItem(Entry + "Grek")] static void Grek() => Show(Species.Grek);
        [UnityEditor.MenuItem(Entry + "Grek", true)] static bool CanGrek() => Can(Species.Grek);

        [UnityEditor.MenuItem(Entry + "Grob")] static void Grob() => Show(Species.Grob);
        [UnityEditor.MenuItem(Entry + "Grob", true)] static bool CanGrob() => Can(Species.Grob);

        [UnityEditor.MenuItem(Entry + "Grob, from Haeca")] static void Haeca() => Show(Species.Grob, NightmareSets.Haeca);
        [UnityEditor.MenuItem(Entry + "Grob, from Haeca", true)] static bool CanHaeca() => Can(Species.Grob);

        [UnityEditor.MenuItem(Entry + "Grob, from the red button")] static void Arsenal() => Show(Species.Grob, NightmareSets.Arsenal);
        [UnityEditor.MenuItem(Entry + "Grob, from the red button", true)] static bool CanArsenal() => Can(Species.Grob);

        [UnityEditor.MenuItem(Entry + "Grob, from Javek")] static void Javek() => Show(Species.Grob, NightmareSets.Campaign);
        [UnityEditor.MenuItem(Entry + "Grob, from Javek", true)] static bool CanJavek() => Can(Species.Grob);

        [UnityEditor.MenuItem(Entry + "Hamadalian")] static void Hamadalian() => Show(Species.Hamadalian);
        [UnityEditor.MenuItem(Entry + "Hamadalian", true)] static bool CanHamadalian() => Can(Species.Hamadalian);

        [UnityEditor.MenuItem(Entry + "Human")] static void Human() => Show(Species.Human);
        [UnityEditor.MenuItem(Entry + "Human", true)] static bool CanHuman() => Can(Species.Human);

        [UnityEditor.MenuItem(Entry + "Human, from the Third World War")] static void War() => Show(Species.Human, NightmareSets.London);
        [UnityEditor.MenuItem(Entry + "Human, from the Third World War", true)] static bool CanWar() => Can(Species.Human);

        [UnityEditor.MenuItem(Entry + "Minotaurus")] static void Minotaurus() => Show(Species.Minotaurus);
        [UnityEditor.MenuItem(Entry + "Minotaurus", true)] static bool CanMinotaurus() => Can(Species.Minotaurus);

        [UnityEditor.MenuItem(Entry + "Minotaurus, from Mintropolis")] static void Gate() => Show(Species.Minotaurus, NightmareSets.Mintropolis);
        [UnityEditor.MenuItem(Entry + "Minotaurus, from Mintropolis", true)] static bool CanGate() => Can(Species.Minotaurus);

        [UnityEditor.MenuItem(Entry + "Oilkoumene")] static void Oilkoumene() => Show(Species.Oilkoumene);
        [UnityEditor.MenuItem(Entry + "Oilkoumene", true)] static bool CanOilkoumene() => Can(Species.Oilkoumene);

        [UnityEditor.MenuItem(Entry + "Taredesiban")] static void Taredesiban() => Show(Species.Taredesiban);
        [UnityEditor.MenuItem(Entry + "Taredesiban", true)] static bool CanTaredesiban() => Can(Species.Taredesiban);

        [UnityEditor.MenuItem(Entry + "Taredesiban, from the Confederation of Timpur")] static void Timpur() => Show(Species.Taredesiban, NightmareSets.Purge);
        [UnityEditor.MenuItem(Entry + "Taredesiban, from the Confederation of Timpur", true)] static bool CanTimpur() => Can(Species.Taredesiban);

        static bool Can(Species whose) => NightmareFile.Exists(whose) && AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene) != null && !EditorApplication.isPlayingOrWillChangePlaymode;

        static void Show(Species whose, string from = "")
        {
            SessionState.SetString(NightmareDirector.PreviewFrom, from);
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
