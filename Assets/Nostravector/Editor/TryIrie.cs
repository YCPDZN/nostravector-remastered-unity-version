using UnityEditor;
using UnityEngine;

namespace Nostravector.EditorTools
{
    /// <summary>MC Irie joins in Chapter III, which is not in the game yet. This lets him come along in Play mode, without touching the save.</summary>
    static class TryIrie
    {
        const string Path = "Tools/Nostravector/Try MC Irie as a companion";

        [UnityEditor.MenuItem(Path)]
        static void Join()
        {
            var director = Object.FindAnyObjectByType<FrontierDirector>();
            string why = director == null ? "Load a wanderer who is out in the open world first." : director.TryIrie();
            if (why != null) Debug.LogWarning("MC Irie: " + why);
        }

        [UnityEditor.MenuItem(Path, true)]
        static bool CanJoin() => Application.isPlaying;
    }
}
