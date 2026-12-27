using UnityEditor;
using UnityEditor.SceneManagement;

namespace Nostravector.EditorTools
{
    /// <summary>The inside of a ship, live, out in space (Scripts/Space/SpaceDecks.cs). M opens the map of all her decks, and the lift goes to the others. No save is touched.</summary>
    static class DecksPreview
    {
        const string Entry = "Tools/Nostravector/Ship interiors/", Space = "Assets/Nostravector/Scenes/" + SpaceDirector.Here + ".unity", Watching = "Nostravector.Decks.Watching";

        [UnityEditor.MenuItem(Entry + "The Nostra", false, 0)] static void Nostra() => Watch(ShipDesign.Nostra);
        [UnityEditor.MenuItem(Entry + "The Jewel of Archamus", false, 1)] static void Jewel() => Watch(Decks.Jewel);
        [UnityEditor.MenuItem(Entry + "A courier", false, 20)] static void Courier() => Watch(Of(ShipDesign.Make.Courier));
        [UnityEditor.MenuItem(Entry + "An interceptor", false, 21)] static void Interceptor() => Watch(Of(ShipDesign.Make.Interceptor));
        [UnityEditor.MenuItem(Entry + "A freighter", false, 22)] static void Freighter() => Watch(Of(ShipDesign.Make.Freighter));
        [UnityEditor.MenuItem(Entry + "A pathfinder", false, 23)] static void Pathfinder() => Watch(Of(ShipDesign.Make.Pathfinder));
        [UnityEditor.MenuItem(Entry + "A flagship", false, 24)] static void Flagship() => Watch(Of(ShipDesign.Make.Flagship));

        /// <summary>Another one of that sort every time.</summary>
        static int Of(ShipDesign.Make make)
        {
            int from = UnityEngine.Random.Range(1, 5000);
            for (int n = from; n < from + 500; n++) if (ShipDesign.Of(n).make == make) return n;
            return ShipDesign.Nostra;
        }

        static void Watch(int number)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetString(SpaceDirector.DecksOf, number == Decks.Jewel ? "jewel" : number.ToString());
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
