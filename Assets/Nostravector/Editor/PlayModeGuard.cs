using UnityEditor;

namespace Nostravector.EditorTools
{
    /// <summary>
    /// A script that is saved while the game runs waits until Play is stopped. Otherwise Unity loads all scripts anew in the middle of the
    /// game, which forgets everything that is not in a scene, and the console fills up with errors in every frame until Play is stopped.
    /// </summary>
    [InitializeOnLoad]
    static class PlayModeGuard
    {
        static bool locked;

        static PlayModeGuard()
        {
            // A shader that is not ready yet is shown as a plain colour for a moment. The game used to stand still until it was, for minutes.
            if (!EditorSettings.asyncShaderCompilation) EditorSettings.asyncShaderCompilation = true;
            EditorApplication.playModeStateChanged += change =>
            {
                if (change == PlayModeStateChange.EnteredPlayMode) Hold(true);
                else if (change == PlayModeStateChange.ExitingPlayMode || change == PlayModeStateChange.EnteredEditMode) Hold(false);
            };
        }

        static void Hold(bool on)
        {
            if (on == locked) return;
            locked = on;
            if (on) EditorApplication.LockReloadAssemblies(); else EditorApplication.UnlockReloadAssemblies();
        }
    }
}
