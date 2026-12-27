using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector.EditorTools
{
    /// <summary>
    /// The page on which residents are made in the middle of the game (Scripts/Menu/ResidentMaker.cs), one step after the other. The first
    /// begins in a station, without the save, or opens the page in whatever is being played.
    /// </summary>
    static class ResidentPreview
    {
        const string Entry = "Tools/Nostravector/Make a resident/", Space = "Assets/Nostravector/Scenes/" + SpaceDirector.Here + ".unity", Watching = "Nostravector.Resident.Watching";
        const BindingFlags All = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        [UnityEditor.MenuItem(Entry + "1 Residents")]
        static void Open()
        {
            if (Pause != null) { Pause.See(); return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetBool(SpaceDirector.Preview, true);
            SessionState.SetBool(Watching, true);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Space);
            EditorApplication.EnterPlaymode();
        }

        [UnityEditor.MenuItem(Entry + "2 Somebody new")] static void New() => Press("NEW RESIDENT");
        [UnityEditor.MenuItem(Entry + "3 The next people")]
        static void Next()
        {
            if (!(Of(Maker, "creator") is CreatorView creator)) return;
            var next = (Species)(((int)creator.Draft.species + 1) % System.Enum.GetNames(typeof(Species)).Length);
            typeof(CreatorView).GetMethod("SetSpecies", All).Invoke(creator, new object[] { (int)next });
            creator.Callsign.value = "Newcomer";
        }

        [UnityEditor.MenuItem(Entry + "4 Who they are")] static void Mind() => Press("NEXT");
        [UnityEditor.MenuItem(Entry + "5 Into the world")] static void Send() => Press("SEND ");

        static object Of(object from, string field) => from?.GetType().GetField(field, All)?.GetValue(from);
        static MonoBehaviour Director => !EditorApplication.isPlaying ? null : (MonoBehaviour)Object.FindAnyObjectByType<SpaceDirector>() ?? Object.FindAnyObjectByType<FrontierDirector>();
        static PauseMenu Pause => Of(Director, "pause") as PauseMenu;
        static ResidentMaker Maker => Of(Pause, "maker") as ResidentMaker;

        static void Press(string label)
        {
            if (Maker is not { Open: true } maker || maker.Lines.OfType<MenuItem>().FirstOrDefault(i => i.label.StartsWith(label)) is not MenuItem item) return;
            using var e = NavigationSubmitEvent.GetPooled();
            e.target = item;
            item.SendEvent(e);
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
