using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Nostravector.EditorTools
{
    /// <summary>Builds the scene of the nightmare of Chapter III. Runs by itself when it does not exist yet.</summary>
    public static partial class ProjectBuilder
    {
        const string NightmareScene = Root + "Scenes/" + NightmareDirector.Here + ".unity";

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild nightmare")]
        static void RebuildNightmareFromMenu()
        {
            if (EditorUtility.DisplayDialog("Rebuild nightmare", "This recreates the scene of the nightmare. Changes you made to it by hand are lost.", "Rebuild", "Cancel")
                && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                BuildNightmare();
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild nightmare", true)]
        static bool CanRebuildNightmare() => CanRebuild() && File.Exists(Generated + "Prologue/SpaceSky.mat");

        static void BuildNightmare() => BuildBeside(NightmareScene, FillNightmare);

        /// <summary>Only the eye, the light and the interface. The places and the people come when it runs.</summary>
        static void FillNightmare()
        {
            var (key, _) = NightLight(M("SpaceSky"), 1f);
            key.name = "Key";
            var camera = NightCamera();
            var director = NewUi("UI/Prologue.uxml").AddComponent<NightmareDirector>();
            Set(director, "view", camera); Set(director, "key", key);
            Set(director, "catalog", Load<SpeciesCatalog>("Data/SpeciesCatalog.asset")); Set(director, "files", Load<Nostrapedia>("Data/Nostrapedia.asset"));
            Set(director, "theme", Load<AudioClip>("Resources/Nightmare/Laniakea.mp3"));
        }
    }
}
