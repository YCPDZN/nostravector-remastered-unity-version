using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Nostravector.EditorTools
{
    /// <summary>Builds the scene of space, from Chapter III on. Runs by itself when it does not exist yet.</summary>
    public static partial class ProjectBuilder
    {
        const string SpaceScene = Root + "Scenes/" + SpaceDirector.Here + ".unity";

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild space")]
        static void RebuildSpaceFromMenu()
        {
            if (EditorUtility.DisplayDialog("Rebuild space", "This recreates the scene of space. Changes you made to it by hand are lost.", "Rebuild", "Cancel")
                && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                BuildSpace();
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild space", true)]
        static bool CanRebuildSpace() => CanRebuild() && File.Exists(Generated + "Prologue/SpaceSky.mat");

        static void BuildSpace() => BuildBeside(SpaceScene, FillSpace);

        /// <summary>Only the eye, the light, the music and the interface. The stars come when it runs.</summary>
        static void FillSpace()
        {
            var (key, _) = NightLight(M("SpaceSky"), 1f);
            key.name = "Star";
            var camera = NightCamera();
            var director = NewUi("UI/Space.uxml").AddComponent<SpaceDirector>();
            Set(director, "view", camera); Set(director, "key", key);
            Set(director, "catalog", Load<SpeciesCatalog>("Data/SpeciesCatalog.asset"));
            var audio = new GameObject("Audio Director").AddComponent<AudioDirector>();
            Set(audio, "music", Load<AudioClip>("Audio/Space/Space_Theme_1.mp3"));
            Set(audio, "others", new Object[] { Load<AudioClip>("Audio/Space/Space_Theme_2.mp3"), Load<AudioClip>("Audio/Space/Space_Tranquility.mp3"), Load<AudioClip>("Audio/Space/Space_Wonders.mp3"), Load<AudioClip>("Audio/Space/Space_Freeroam.mp3") });
            foreach (var cue in new[] { "Hover", "Confirm", "Back", "Adjust", "Launch" }) Set(audio, cue.ToLowerInvariant(), Load<AudioClip>($"Audio/UI_{cue}.wav"));
        }
    }
}
