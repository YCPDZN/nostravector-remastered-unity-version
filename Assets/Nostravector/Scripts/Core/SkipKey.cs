using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A whole scene is only skipped by whoever says so twice: the first press asks, and the second one within a few seconds does it. A finger on
    /// the word itself means it at once, and does not come through here.
    /// </summary>
    public static class SkipKey
    {
        const float Within = 3f;
        static float asked = -99f;
        static int first = -1, second = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() { asked = -99f; first = second = -1; }

        /// <summary>They have pressed it once.</summary>
        public static bool Asked => Time.unscaledTime - asked < Within && Time.unscaledTime >= asked;
        public static string Text => Asked ? "Press again to skip" : "Skip";

        /// <summary>The key went down in this frame. True if that is the second time. However often somebody asks in one frame, it is one press.</summary>
        public static bool Pressed()
        {
            int now = Time.frameCount;
            if (now == second) return true;
            if (now == first) return false;
            if (Asked) { asked = -99f; second = now; return true; }
            asked = Time.unscaledTime;
            first = now;
            return false;
        }
    }
}
