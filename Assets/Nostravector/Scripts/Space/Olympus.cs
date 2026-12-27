using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Olympus Mons, where Khazglar lives: where it stands on Mars and what shape it gives the ground, what the eight floors inside it are
    /// called, what lives on them, and what he says. Nothing here touches the scene, so it can be asked from any thread.
    /// </summary>
    public static class Olympus
    {
        public const double Latitude = 18.65, Longitude = -133.8;
        public const string Name = "Olympus Mons";
        public const int Floors = 8;

        /// <summary>From the middle of the world to the middle of the crater, and to the shelf in the northern slope where his hut stands.</summary>
        public static readonly Vector3 Way = Turned(Latitude, Longitude);
        const float Radius = 3900f, Wide = 640f, High = 128f, Cliff = 24f, Bowl = 72f, Deep = 26f, Out = 190f, Flat = 46f, Slope = 26f;
        public static readonly Vector3 Shelf = Turned(Latitude + Out / Radius * Mathf.Rad2Deg, Longitude);
        /// <summary>Metres north of the middle of the shelf: the ship, the hut and the door into the mountain.</summary>
        public const float Pad = 25f, Hut = -11f, Door = -45f;
        const float Foot = 6f;

        static Vector3 Turned(double latitude, double longitude)
        {
            var d = Terra.Direction(latitude, longitude);
            return new Vector3((float)d.x, (float)d.y, (float)d.z).normalized;
        }

        /// <summary>So many metres north and east of the middle of the shelf.</summary>
        public static Vector3 At(float north, float east = 0f)
        {
            Vector3 up = Shelf, n = Vector3.ProjectOnPlane(Vector3.up, up).normalized, e = Vector3.Cross(up, n);
            return (up + n * (north / Radius) + e * (east / Radius)).normalized;
        }

        static float Step(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }

        /// <summary>Metres above the plains, so many metres from the middle of the crater.</summary>
        static float Shield(float r)
        {
            if (r < Bowl) return Foot + High - Deep * (1f - Step(Bowl * 0.45f, Bowl, r));
            float u = Mathf.Clamp01((r - Bowl) / (Wide - Bowl));
            return Foot + Mathf.Lerp(High, Cliff, Mathf.Pow(u, 0.86f));
        }

        public static readonly float Level = Shield(Out) - 1.5f;

        /// <summary>The ground of Mars, with the mountain on it.</summary>
        /// <param name="metres">What the ground would be without it.</param>
        public static float Raise(Vector3 p, float metres)
        {
            float d = (p - Way).sqrMagnitude;
            const float Edge = (Wide + 34f) / Radius;
            if (d > Edge * Edge) return metres;
            float r = Mathf.Sqrt(d) * Radius;
            float h = Mathf.Lerp(Shield(r) + metres * 0.10f, metres, Step(Wide, Wide + 32f, r));
            float q = (p - Shelf).magnitude * Radius;
            return q > Flat + Slope ? h : Mathf.Lerp(Level, h, Step(Flat, Flat + Slope, q));
        }

        /// <summary>On the mountain, or at its foot.</summary>
        public static bool Covers(Vector3 p) => (p - Way).magnitude * Radius < Wide + 110f;

        // ------------------------------------------------------------ the floors

        /// <summary>What a floor looks like: the rock, what glows in its cracks and pools, its lamps, the dark at the end of a corridor, and how wet the rock shines.</summary>
        public class Storey
        {
            public string name, warden;
            public Color rock, floor, vein, lamp, dark, growth;
            /// <summary>How much of it glows, how many pools and pillars there are, and how much glass or crystal grows there.</summary>
            public float heat, pools, pillars, glass, gloss, light;
            public string[] lives;
        }

        static Color C(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);

        public static readonly Storey[] All =
        {
            new Storey { name = "The Lava Tubes", warden = "Warden of the Tubes", rock = C(0x84543F), floor = C(0x765040), vein = C(0xFF8236), lamp = C(0xFFA052), dark = C(0x160A08), growth = C(0x8A3A22), heat = 0.45f, pools = 0.35f, pillars = 0.3f, glass = 0.1f, gloss = 0.1f, light = 1f, lives = new[] { "rusthound" } },
            new Storey { name = "The Ash Galleries", warden = "Warden of the Ash", rock = C(0x6E6660), floor = C(0x7C746C), vein = C(0xFF7A34), lamp = C(0xFFB87A), dark = C(0x14110F), growth = C(0x54483E), heat = 0.25f, pools = 0.2f, pillars = 0.6f, glass = 0f, gloss = 0.05f, light = 0.9f, lives = new[] { "rusthound", "duststalker" } },
            new Storey { name = "The Obsidian Halls", warden = "Warden of the Black Glass", rock = C(0x383440), floor = C(0x3E3A48), vein = C(0xB45CFF), lamp = C(0xC79CFF), dark = C(0x0A0812), growth = C(0x241C34), heat = 0.35f, pools = 0.15f, pillars = 1f, glass = 0.6f, gloss = 1f, light = 1.15f, lives = new[] { "duststalker", "rusthound", "ashwing" } },
            new Storey { name = "The Ember Vaults", warden = "Warden of the Embers", rock = C(0x74463A), floor = C(0x66443A), vein = C(0xFF6C28), lamp = C(0xFFA05A), dark = C(0x1C0805), growth = C(0xB8401A), heat = 0.95f, pools = 0.6f, pillars = 0.5f, glass = 0.1f, gloss = 0.15f, light = 1f, lives = new[] { "rusthound", "basaltbrute", "ashwing" } },
            new Storey { name = "The Glass Gardens", warden = "Warden of the Gardens", rock = C(0x4A5A56), floor = C(0x4E625A), vein = C(0x2EE6A8), lamp = C(0x9CFFDC), dark = C(0x06120F), growth = C(0x3AD8A4), heat = 0.3f, pools = 0.25f, pillars = 0.4f, glass = 1f, gloss = 0.7f, light = 1.05f, lives = new[] { "duststalker", "ashwing", "cindercrawler" } },
            new Storey { name = "The Magma Gallery", warden = "Warden of the Magma", rock = C(0x54342A), floor = C(0x4A3028), vein = C(0xFFA21E), lamp = C(0xFFC060), dark = C(0x201006), growth = C(0x6A2A12), heat = 1f, pools = 1f, pillars = 0.5f, glass = 0f, gloss = 0.25f, light = 1.1f, lives = new[] { "cindercrawler", "basaltbrute", "rusthound" } },
            new Storey { name = "The Hermit\u2019s Stair", warden = "Warden of the Stair", rock = C(0x8A6248), floor = C(0x94705A), vein = C(0xFFC25A), lamp = C(0xFFD08A), dark = C(0x140C08), growth = C(0x5E7A3A), heat = 0.15f, pools = 0.1f, pillars = 0.9f, glass = 0.2f, gloss = 0.1f, light = 1.15f, lives = new[] { "duststalker", "basaltbrute", "cindercrawler", "ashwing" } },
            new Storey { name = "The Caldera Throne", warden = "Khazglar", rock = C(0x4E3630), floor = C(0x54403A), vein = C(0xFF7A1E), lamp = C(0xFFB45A), dark = C(0x140806), growth = C(0x2A2028), heat = 0.7f, pools = 0f, pillars = 0f, glass = 0f, gloss = 0.35f, light = 1.1f, lives = new[] { "rusthound" } }
        };
        /// <param name="floor">From 1 to 8.</param>
        public static Storey Of(int floor) => All[Mathf.Clamp(floor, 1, Floors) - 1];

        /// <summary>The level of whatever lives there, how much it can take, and how hard it hits.</summary>
        public static int LevelOf(int floor) => Mathf.RoundToInt(5f + 1.5f * (floor - 1));
        // The hounds at the throne only have to be a nuisance: he is there as well
        public static float Tough(int floor) => floor >= Floors ? 0.9f : 0.85f + 0.17f * (floor - 1);
        public static float Fierce(int floor) => floor >= Floors ? 0.75f : 0.9f + 0.09f * (floor - 1);

        // ------------------------------------------------------------ what he says

        /// <summary>What the mountain does while he says a line.</summary>
        public enum Does { Lands, Thuds, Flashes, Quakes, Hushes, Raises, Slams }

        public struct Line { public string text; public int voice; public Does does; public string about; }
        static Line L(string text, int voice, Does does, string about = "") => new Line { text = text, voice = voice, does = does, about = about };

        /// <summary>His third line depends on who has come up.</summary>
        static Line To(Species who) => who switch
        {
            Species.Chompy => L("A Chompy, so far from Aridaxx. Does your Emperor know where his subjects wander?", 4, Does.Thuds),
            Species.Erisian => L("An Erisian. Your people keep their silence so well. Let us see if you keep your nerve.", 5, Does.Thuds),
            Species.Grek => L("A Grek, far from the gardens of Archiostal. Did Archamus send you, or did you simply get lost?", 6, Does.Thuds),
            Species.Taredesiban => L("A Taredesiban, all the way from the edge of the galaxy. Does your senate know you are here, or only Aridaxx?", 24, Does.Thuds),
            Species.Oilkoumene => L("And you. I do not know what you are. Scales like a dragon, a glow in your chest like a furnace. In all my years on this mountain, nothing like you has ever climbed it.", 25, Does.Thuds),
            Species.Hamadalian => L("A Hamadalian. Flandra sends me soldiers and Flacario sends me bills. You have brought neither. That is a start.", 26, Does.Thuds),
            Species.Minotaurus => L("A Minotaur, walking out of my maze as if it were home. The others get lost on the second floor.", 27, Does.Thuds),
            Species.Grob => L("A Grob. Your Collective had this world once, and the rock has not forgiven it. I have not decided yet.", 28, Does.Thuds),
            Species.Conqrix => L("A Conqrix. I thought the old empires had stopped sending people up mountains.", 29, Does.Thuds),
            _ => L("A human. Earth\u2019s newest children, already loose among the stars and still afraid of the dark.", 3, Does.Thuds)
        };

        public static Line[] Speech(Species who) => new[]
        {
            L("There you are. I was beginning to think the stairs had eaten you.", 1, Does.Lands),
            L("I have sat on this mountain for longer than your cities have had names. I felt you land on Mars. I heard every step of your climb. You are louder than you think.", 2, Does.Thuds),
            To(who),
            L("Orion Mascar. You carry your past like a stone in your pocket. I can hear it rattle.", 7, Does.Thuds, "orion"),
            L("And Nico. They call you lucky. Luck does not climb mountains.", 8, Does.Thuds, "nico"),
            L("You came about the voice in your heads. The one from the heart of the galaxy. I have heard it too, for longer than you have been alive.", 9, Does.Flashes),
            L("It does not want heroes. It wants whoever is still standing at the end.", 10, Does.Quakes),
            L("So let us find out if that is you.", 11, Does.Hushes),
            L("This hammer was cooled in the fire of the mountain. Every blow it strikes, the mountain strikes with it.", 12, Does.Raises),
            L("Three against one. Fair. For you.", 13, Does.Thuds, "all"),
            L("Do not hold back. I will know if you do, and I will not forgive it.", 14, Does.Flashes),
            L("COME. AND. FACE ME.", 15, Does.Slams)
        };

        public static readonly Line Again = L("Up again? Good. The mountain is not finished with you.", 16, Does.Slams),
            Hounds = L("Hounds of Olympus! Wake, and hunt!", 17, Does.Quakes),
            Angry = L("Feel that? The mountain is angry. Look to the sky.", 18, Does.Quakes);

        public static readonly Line[] Beaten =
        {
            L("\u2026Hold. Hold. That is enough.", 19, Does.Hushes),
            L("Not one of you broke. Not even when the mountain fell on your heads.", 20, Does.Hushes, "all"),
            L("I have waited a long time for someone worth the climb.", 21, Does.Hushes),
            L("Whatever calls from the core will test you harder than I did. You will need more than luck, and more than courage.", 22, Does.Flashes, "nico"),
            L("So I will come down from my mountain. Lead on. I will follow.", 23, Does.Hushes)
        };

        public static string Recording(int voice) => $"Khazglar/Khaz_{voice}";

        /// <summary>On foot on Mars, when Thomas Hawthorne has come down there.</summary>
        public static readonly Line Landed = L("I felt that ship land. Whatever he wants on my world, he will not have it.", 30, Does.Hushes);

        /// <summary>What he talks about on the road. The recordings are Khaz_31 and on, in this order.</summary>
        public static readonly string[] Chats =
        {
            "It is loud down here. How do you people hear yourselves think?",
            "I left the garden to the wind. It has looked after worse.",
            "Your ship has a cough in the second engine. I would have told you sooner, but you were enjoying yourself.",
            "Mars had seas once. You can still read them in the rock, if you know the letters.",
            "The voice from the heart of the galaxy is quieter when there is company. I had not expected that."
        };
        public static string ChatRecording(string text) => System.Array.IndexOf(Chats, text) is int i and >= 0 ? Recording(31 + i) : "";
    }
}
