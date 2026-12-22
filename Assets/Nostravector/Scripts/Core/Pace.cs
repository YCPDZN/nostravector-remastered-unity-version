namespace Nostravector
{
    /// <summary>
    /// Decides how sharp a phone draws the world. It looks at two seconds of frames at a time: too slow, and the next two seconds get
    /// fewer pixels; quick for a while, and it tries more again. Where fewer pixels do not help, it settles for a steady 60 or 30
    /// frames, which looks calmer than a rate that keeps changing. Knows nothing about Unity; PhoneGraphics.cs feeds it.
    /// </summary>
    public class Pace
    {
        const float Window = 2f, Hitch = 0.25f, Late = 1.12f, Step = 0.86f, Least = 0.6f, Helped = 0.95f;
        const int QuietWindows = 10, RestWindows = 90;

        /// <summary>How much of the usual sharpness is left, 0.6 to 1.</summary>
        public float Share { get; private set; } = 1f;
        /// <summary>The most frames a second it aims for: 60 or 30 when the phone cannot hold more whatever is done.</summary>
        public int Limit { get; private set; } = int.MaxValue;

        float time, before;
        int frames, late, quiet, rest;
        bool lowered, raised, stuck;

        /// <summary>One frame. True when Share or Limit has changed.</summary>
        /// <param name="seconds">How long the frame took.</param>
        /// <param name="wanted">Frames a second the player asked for.</param>
        public bool Feed(float seconds, int wanted)
        {
            if (seconds > Hitch) { time = 0f; frames = 0; return false; }     // loading, or back from another app
            time += seconds;
            frames++;
            if (time < Window) return false;
            float frame = time / frames, goal = 1f / System.Math.Min(wanted, Limit);
            time = 0f;
            frames = 0;
            return Judge(frame, goal, wanted);
        }

        bool Judge(float frame, float goal, int wanted)
        {
            if (rest > 0) rest--;
            bool slow = frame > goal * Late;
            if (lowered)
            {
                // Did that help? If not, the processor is the one that is behind, and blurring the picture was for nothing.
                lowered = false;
                if (slow && frame > before * Helped)
                {
                    Share /= Step;
                    if (Share > 0.99f) Share = 1f;
                    stuck = true;
                    late = 1;
                    return true;
                }
            }
            if (!slow)
            {
                late = 0;
                raised &= quiet < 3;
                if (Share >= 1f || rest > 0 || ++quiet < QuietWindows) return false;
                quiet = 0;
                raised = true;
                Share = Share / Step > 0.99f ? 1f : Share / Step;
                return true;
            }
            quiet = 0;
            if (++late < 2) return false;           // one slow moment is nothing
            late = 0;
            if (raised) { rest = RestWindows; raised = false; }      // sharper was too much; leave it for three minutes
            if (!stuck && Share * Step >= Least)
            {
                before = frame;
                Share *= Step;
                lowered = true;
                return true;
            }
            int now = System.Math.Min(wanted, Limit);
            if (now < 45) return false;
            Limit = now > 70 ? 60 : 30;
            stuck = false;
            return true;
        }

        /// <summary>Another scene or other settings: everything is open again.</summary>
        public void Reset()
        {
            Share = 1f;
            Limit = int.MaxValue;
            lowered = raised = stuck = false;
            time = before = 0f;
            frames = late = quiet = rest = 0;
        }
    }
}
