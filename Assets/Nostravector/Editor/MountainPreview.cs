using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Nostravector.EditorTools
{
    /// <summary>Khazglar's part of Chapter III, live, from wherever one likes (Scripts/Space/SpaceMountain.cs). Orion and Nico are along. No save is touched.</summary>
    static class MountainPreview
    {
        const string Entry = "Tools/Nostravector/Olympus Mons/", Space = "Assets/Nostravector/Scenes/" + SpaceDirector.Here + ".unity", Watching = "Nostravector.Mountain.Watching";
        const BindingFlags All = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        [UnityEditor.MenuItem(Entry + "The hut", false, 0)] static void Hut() => Watch("hut");
        [UnityEditor.MenuItem(Entry + "1 The Lava Tubes", false, 20)] static void One() => Watch("1");
        [UnityEditor.MenuItem(Entry + "2 The Ash Galleries", false, 21)] static void Two() => Watch("2");
        [UnityEditor.MenuItem(Entry + "3 The Obsidian Halls", false, 22)] static void Three() => Watch("3");
        [UnityEditor.MenuItem(Entry + "4 The Ember Vaults", false, 23)] static void Four() => Watch("4");
        [UnityEditor.MenuItem(Entry + "5 The Glass Gardens", false, 24)] static void Five() => Watch("5");
        [UnityEditor.MenuItem(Entry + "6 The Magma Gallery", false, 25)] static void Six() => Watch("6");
        [UnityEditor.MenuItem(Entry + "7 The Hermit\u2019s Stair", false, 26)] static void Seven() => Watch("7");
        [UnityEditor.MenuItem(Entry + "8 The Caldera Throne", false, 27)] static void Eight() => Watch("throne");
        // What comes after him, at the edge of Sol (Scripts/Space/SpaceErrands.cs)
        [UnityEditor.MenuItem("Tools/Nostravector/The edge of Sol/Charon", false, 0)] static void Moon() => Watch("charon");
        [UnityEditor.MenuItem("Tools/Nostravector/The edge of Sol/The Citadel el Erisconos", false, 1)] static void Citadel_() => Watch("citadel");
        /// <summary>While it plays: through the curtain, and later on one blow from the end.</summary>
        [UnityEditor.MenuItem(Entry + "Go to him", false, 40)] static void Meets() => Do("feet", new Vector3(0f, 0f, 41f));
        [UnityEditor.MenuItem(Entry + "He has nearly had enough", false, 41)]
        static void Ends()
        {
            var him = Of("khaz");
            if (him != null) him.GetType().GetField("health", All).SetValue(him, 60f);
        }

        static SpaceDirector Director => EditorApplication.isPlaying ? Object.FindAnyObjectByType<SpaceDirector>() : null;
        static object Of(string field) => Director is SpaceDirector d ? typeof(SpaceDirector).GetField(field, All)?.GetValue(d) : null;
        static void Do(string field, object to)
        {
            if (!(Director is SpaceDirector d) || Of("khaz") == null) return;
            if (Of("cave") is Cavern cave) cave.shut = false;
            typeof(SpaceDirector).GetField(field, All).SetValue(d, to);
        }

        static void Watch(string where)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetString(SpaceDirector.MountainAt, where);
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
