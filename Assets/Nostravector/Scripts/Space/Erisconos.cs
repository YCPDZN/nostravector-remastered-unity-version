using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The far edge of Sol in Chapter III, after Hawthorne has come down on Mars: where the Citadel el Erisconos stands on Eris and what shape
    /// it gives the ground there, what Charon and Kizna say on Charon, and what Nyrexia says. The words and the recordings are those of the
    /// browser game. Nothing here touches the scene, so it can be asked from any thread.
    /// </summary>
    public static class Erisconos
    {
        public const string Name = "Citadel el Erisconos";
        public const double Latitude = 28, Longitude = 14;
        const float Radius = 2460f, Flat = 100f, Slope = 60f;
        public const float Level = 6f;
        /// <summary>From the middle of the world to the middle of the level ground.</summary>
        public static readonly Vector3 Way = Turned(Latitude, Longitude);
        /// <summary>A level place on Charon in the light, for the preview.</summary>
        public static readonly Vector3 Landing = Turned(46, 156);
        /// <summary>Metres north of the middle: the ship, the gate, the middle of the ring of blades, and the great spire. The hall looks north.</summary>
        public const float Pad = 76f, Gate = 20f, Middle = -28f, Spire = -46f, Ring = 48f;

        static Vector3 Turned(double latitude, double longitude)
        {
            var d = Terra.Direction(latitude, longitude);
            return new Vector3((float)d.x, (float)d.y, (float)d.z).normalized;
        }

        /// <summary>So many metres north and east of the middle.</summary>
        public static Vector3 At(float north, float east = 0f)
        {
            Vector3 up = Way, n = Vector3.ProjectOnPlane(Vector3.up, up).normalized, e = Vector3.Cross(up, n);
            return (up + n * (north / Radius) + e * (east / Radius)).normalized;
        }

        /// <summary>The ground of Eris, with a level place in it.</summary>
        /// <param name="metres">What the ground would be without it.</param>
        public static float Raise(Vector3 p, float metres)
        {
            float d = (p - Way).sqrMagnitude;
            const float Edge = (Flat + Slope) / Radius;
            if (d > Edge * Edge) return metres;
            float u = Mathf.Clamp01((Mathf.Sqrt(d) * Radius - Flat) / Slope);
            return Mathf.Lerp(Level, metres, u * u * (3f - 2f * u));
        }

        /// <summary>At the Citadel, or right in front of it.</summary>
        public static bool Covers(Vector3 p) => (p - Way).magnitude * Radius < Flat + Slope + 70f;

        // ------------------------------------------------------------ what they say

        public struct Line { public string who, text, recording; }
        static Line C(int n, string text) => new Line { who = "charon", text = text, recording = $"Charon/Chn_{n}" };
        static Line K(int n, string text) => new Line { who = "kizna", text = text, recording = $"Charon/Chn_{n}" };
        static Line N(int n, string text) => new Line { who = "nyrexia", text = text, recording = $"Nyrexia/Nyx_{n}" };

        /// <summary>Beside the reactor of Charon.</summary>
        public static readonly Line[] Robots =
        {
            C(1, "Visitors. On Charon. Kizna, put the kettle on. Oh, wait. We don\u2019t drink, and we don\u2019t own a kettle."),
            K(2, "Ignore him. You\u2019re the wanderer from Hawthorne\u2019s broadcast. His people came through here a month ago, drilling under the ice for something."),
            C(3, "They didn\u2019t find it. I may have dropped a small mountain on their drill."),
            K(4, "We can\u2019t leave yet. This moon\u2019s reactor needs both of us until the next alignment. When it\u2019s done, we\u2019ll find you."),
            C(5, "She means it. She\u2019s already decided she likes you. It\u2019s very annoying.")
        };
        /// <summary>Whoever asks again hears that again.</summary>
        public static readonly Line[] Later = { Robots[3], Robots[4] };

        /// <summary>When they come back from the ice: what they have heard, and what they say in either case.</summary>
        public static readonly Line[] Killed =
        {
            C(6, "You\u2019re back. We heard the station go quiet. I\u2019m sorry. Whatever he became, he was your friend once."),
            K(7, "Hawthorne lost his Pontifex Maximus today. He\u2019ll want a new one. And he\u2019ll want you.")
        }, Spared =
        {
            C(8, "You\u2019re back. And you let the man who tried to freeze you walk out of there alive. Kizna, hide the reactor."),
            K(9, "We heard what happened at the station. You spared him. Hawthorne won\u2019t forgive that, and neither will his Sisters.")
        }, Both =
        {
            C(10, "While you were gone, Hawthorne\u2019s drill crews came back. I dropped another mountain on them. I\u2019m running out of mountains."),
            K(11, "The alignment is close. Keep your comms open, wanderer. When this moon can spare us, you\u2019ll be the first to know.")
        };

        /// <summary>In front of the hall of her sister.</summary>
        public static readonly Line[] Princess =
        {
            N(1, "You\u2019re the wanderer. The one Khazglar finally came down off his mountain for. Word travels fast, even this far out."),
            N(2, "Hawthorne\u2019s speech reached Eris within the hour. My sister has sealed our gates and called in the great houses. She will sit behind the ice and wait, the way she always does."),
            N(3, "I won\u2019t. Take me with you. I can fight, I know every Erisian code worth knowing, and it will drive my family absolutely mad.")
        };
        /// <summary>The second time, only what she asks for.</summary>
        public static readonly Line[] Still = { Princess[2] };
        public static readonly Line Yes = N(4, "Princess. Ugh. Just Nyrexia. Let\u2019s go before someone from the Citadel sees me."), No = N(5, "Then I\u2019ll be right here. Don\u2019t take too long.");

        /// <summary>What is on her mind when somebody asks, on the way.</summary>
        public static readonly string[] Chats =
        {
            "On Eris nobody runs. It is undignified. I have run everywhere since we left.",
            "Vishara taught me the spear. Alexia taught me why one needs it.",
            "I have counted eleven spies of my sister so far. Twelve, if that rock moves again.",
            "You people keep looking for warm places. Have you tried simply being cold?",
            "The Sun is so large from here. At home it is one star among the others, and we are rather proud of that."
        };
    }
}
