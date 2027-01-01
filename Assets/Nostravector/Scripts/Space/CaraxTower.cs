using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The siege of Carax: the avenue from the spaceport to the black tower in the heart of the city, and the five floors of the tower. Who waits on each of them, what it looks like, and
    /// everything that is said there. The order is that of the browser game, and Taravesh, Tajiri Juko and those who come along were placed by the user. What happens is in SpaceCarax.cs.
    /// </summary>
    public static class CaraxTower
    {
        /// <summary>The avenue, and the floors of the tower after it.</summary>
        public const int Avenue = Outpost.Heart + 20, Floors = 5, Top = Avenue + Floors;
        public const string Name = "The Carax Bastion", World = "carax", System_ = Pinnacle.Next;
        /// <summary>Which of them a floor is: 0 for the avenue, 1 to 5 in the tower, and -1 for anything else.</summary>
        public static int Of(int floor) => floor >= Avenue && floor <= Top ? floor - Avenue : -1;

        /// <summary>Of those who have a name. As in the browser game, with the two of Xonexi below them.</summary>
        public const int PriestLevel = 42, HeirLevel = 45, HawthorneLevel = 55, OrionLevel = 57, ZarkLevel = 60, Guards = 38;
        public const float Tough = 2.7f, Fierce = 1.6f;

        static Color C(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
        static Olympus.Storey L_(string name, string warden, int rock, int floor, int vein, int lamp, float light) => new Olympus.Storey
        {
            name = name, warden = warden, rock = C(rock), floor = C(floor), vein = C(vein), lamp = C(lamp), dark = C(0x080304), growth = C(0x4A0E14), gloss = 0.55f, light = light, lives = System.Array.Empty<string>()
        };
        static readonly Olympus.Storey[] Looks =
        {
            L_("The Avenue of Carax", "", 0x2E2A2C, 0x454045, 0xFF3A1C, 0xFF9460, 1.3f),
            L_("The Hall of the Sworn", "Those who swore themselves to him", 0x332A2C, 0x433A3E, 0xE8301E, 0xFF7E56, 1.45f),
            L_("The Chapel of Pain", "Taravesh", 0x2E2834, 0x3E3848, 0xA040F0, 0xC890FF, 1.45f),
            L_("The Pit of the Exalted", "Tajiri Juko", 0x36302A, 0x4A4038, 0xFF6A1E, 0xFFB070, 1.5f),
            L_("The Hall of the Dead", "Thomas Hawthorne", 0x282C2C, 0x363C3C, 0xFF2A1C, 0xB8D8C8, 1.4f),
            L_("The Throne of Carax", "Lord Zark", 0x2C2224, 0x3E3034, 0xFF1E12, 0xFF6A48, 1.5f)
        };
        public static Olympus.Storey Look(int floor) => Looks[Mathf.Clamp(Of(floor), 0, Floors)];

        static Crypt.Line L(string at, string text) => new Crypt.Line { text = text, at = "Carax/" + at };

        // ------------------------------------------------------------ those who came along

        public static readonly Crypt.Line
            HakArrives = L("Hak_1", "Carax. I burned this world once, with my own hands. Tonight I walk up its street with my family."),
            ArixalArrives = L("Arixal_1", "This is the road we took in 1826, cousin. You came back down it blind. Tonight everybody comes back down it on their own feet."),
            KivStays = L("Kiv_1", "Go, all of you! The road is ours now. Nothing that comes up it will reach your backs."),
            ZharStays = L("Zhar_1", "If you are not back by morning, I am telling everybody that I did this alone."),
            UlmaStays = L("Ulma_1", "Father. This time, you come home."),
            HakKnows = L("Hak_2", "Wait. I know these faces, wanderer. They live on your worlds. They eat at your tables. Hit them hard, but leave them breathing."),
            HakSees = L("Hak_3", "You blinded me on this floor, Zark. In 1826. Look at me now. I can see you."),
            ArixalTurns = L("Arixal_2", "Three hundred years I was one step behind you. Turn around.");

        // ------------------------------------------------------------ Taravesh, and the one who was only called Exalted

        public static readonly Crypt.Line[] Priest =
        {
            L("Taravesh_1", "You left marks on me at Xonexi. I look at them every night before I pray. Come here, wanderer. I want the rest."),
            L("Taravesh_2", "The one upstairs had a name once, you know. Ask him what it was. It hurts him so beautifully.")
        };
        public static readonly Crypt.Line PriestFalls = L("Taravesh_3", "\u2026Yes. That one. I have waited my whole life for that one. Thank you.");

        // And if Malia de Toro killed Nico on Ulmira I: she is gone when they land, and stands beside him, in black and red. In the user's words
        public static readonly Crypt.Line
            HakMisses = L("Hak_4", "Wait. Where is Malia? She was on the ship when we came down."),
            PriestGuest = L("Taravesh_4", "I have a guest tonight, wanderer. She walked in by herself, and she knelt before anybody asked her to. You know her."),
            PriestAlone = L("Taravesh_5", "On your knees already, my lovely? I envy you. Get up, or I will keep all of it for myself!"),
            MaliaAlone = L("Malia_5", "Get up, priest! Get UP! If it stops now, I will hear her again!"),
            MaliaSecond = L("Malia_3", "You watched! You stood there and you watched, and you let me do it!"),
            MaliaThird = L("Malia_4", "Come on, then! Do to me what I did to her!"),
            MaliaFalls = L("Malia_6", "\u2026Nico? No. No, no. Get this off me. Please. Get it off me."),
            HakCarries = L("Hak_5", "She is alive. Kiv will carry her down to the ships. Nobody of yours dies in this house tonight, wanderer.");
        public static readonly Crypt.Line[] Malia =
        {
            L("Malia_1", "I heard her all the way here. In the engines. In my own breath. Then I knelt to him, and it was quiet. Do you know what I would do to keep it quiet?"),
            L("Malia_2", "So do not say her name to me. And do not say mine.")
        };

        public static readonly Crypt.Line[] Heir =
        {
            L("Tajiri_1", "You never asked who I was, on that station. Nobody does. They say the Exalted One, and they look at the floor."),
            L("Tajiri_2", "Tajiri Juko. I was one step away from being a god, and two men threw me into that black hole for it. I fell for a hundred years."),
            L("Tajiri_3", "Lord Zark reached in and caught me. Nobody else was even looking. So no, wanderer. You do not get past this floor.")
        };
        public static readonly Crypt.Line
            HeirSecond = L("Tajiri_4", "MURDER BREAKOUT! That was its name! Do you have ANY idea what you are standing in front of?!"),
            HeirThird = L("Tajiri_5", "I was almost a GOD! And they LAUGHED at me!"),
            HeirFalls = L("Tajiri_6", "\u2026It is getting dark again. I know this dark. Please. Do not let me fall.");

        // ------------------------------------------------------------ those whose words are the browser game's

        public static readonly Crypt.Line
            HawthorneBegins = L("Hawthorne_1", "I told you on the Nostra how this would end, wanderer. Now I get to show you."),
            HawthorneSecond = L("Hawthorne_2", "The Catharsis gave me back everything Terra Imperia took from me."),
            HawthorneThird = L("Hawthorne_3", "FOR LORD ZARK!"),
            HawthorneFalls = L("Hawthorne_4", "My lord\u2026 forgive me\u2026"),
            OrionBegins = L("Orion_1", "You shot me out of the sky. They put me back together. Wrong."),
            OrionSecond = L("Orion_2", "I was better than this once. So were you."),
            OrionThird = L("Orion_3", "NOTHING LEFT TO LOSE!"),
            OrionFalls = L("Orion_4", "Finally\u2026 it\u2019s quiet\u2026"),
            ZarkBegins = L("Zark_1", "So. The little wanderer climbed all the way up. Kneel, and I will make it quick."),
            ZarkSecond = L("Zark_2", "You think you are winning? I am enjoying this."),
            ZarkThird = L("Zark_3", "I BLINDED ONE GOD. I WILL BLIND ANOTHER."),
            ZarkFalls = L("Zark_4", "This\u2026 changes\u2026 nothing\u2026");

        /// <summary>Everything that has no recording yet, in the order in which it is heard.</summary>
        public static IEnumerable<(string who, Crypt.Line line)> New()
        {
            yield return ("HAK CHOMPJAK V", HakArrives); yield return ("ARIXAL CHOMPJAK", ArixalArrives);
            yield return ("KIV CHOMPJAK", KivStays); yield return ("ZHAR CHOMPJAK", ZharStays); yield return ("ULMA CHOMPJAK", UlmaStays);
            yield return ("HAK CHOMPJAK V", HakKnows);
            foreach (var l in Priest) yield return ("TARAVESH", l);
            yield return ("TARAVESH", PriestFalls);
            foreach (var l in Heir) yield return ("TAJIRI JUKO", l);
            yield return ("TAJIRI JUKO", HeirSecond); yield return ("TAJIRI JUKO", HeirThird); yield return ("TAJIRI JUKO", HeirFalls);
            yield return ("HAK CHOMPJAK V", HakMisses); yield return ("TARAVESH", PriestGuest);
            foreach (var l in Malia) yield return ("MALIA DE TORO", l);
            yield return ("MALIA DE TORO", MaliaSecond); yield return ("MALIA DE TORO", MaliaThird); yield return ("MALIA DE TORO", MaliaAlone); yield return ("TARAVESH", PriestAlone);
            yield return ("MALIA DE TORO", MaliaFalls); yield return ("HAK CHOMPJAK V", HakCarries);
            yield return ("HAK CHOMPJAK V", HakSees); yield return ("ARIXAL CHOMPJAK", ArixalTurns);
        }

        // ------------------------------------------------------------ what it looks like

        static readonly Color Metal = C(0x1A1518), Plate = C(0x2A2226), Bone = C(0x3A3032), Red = new Color(1f, 0.16f, 0.08f);

        /// <summary>Where the door of the tower is, and how the sky stands over the city.</summary>
        public static readonly Vector3 Door = Cavern.Seat + new Vector3(0f, 0f, 3.6f), Rest = new Vector3(0.66f, 0.46f, 0.42f), From = new Vector3(38f, 152f, 0f);
        public static readonly Color Light = new Color(1f, 0.66f, 0.50f);

        /// <summary>A street of slabs with red light between them, what is left of the houses of the Grek on both sides, a round place, and over all of it the tower.</summary>
        static void DrawAvenue(Pen pen)
        {
            Color slab = C(0x4A4446), wall = C(0x3A3638), old = C(0x5A6450), gold = C(0x8A7440);
            var mid = Cavern.Centre;
            // The ground under everything, and then what one walks on
            pen.Paint(C(0x241F21)).Box(new Vector3(0f, -0.35f, 40f), new Vector3(190f, 0.5f, 200f));
            for (int x = -5; x < 5; x++)
                for (int z = -2; z < 24; z++) pen.Paint(Pen.Shade(slab, pen.Next(0.80f, 1.14f))).Box(new Vector3(x * 1.55f + 0.775f, -0.06f, z * 1.55f + 0.775f), new Vector3(1.48f, 0.12f, 1.48f));
            for (int ring = 0; ring < 9; ring++)
            {
                float r = 1.6f + ring * 2.8f; int many = 8 + ring * 7;
                for (int i = 0; i < many; i++)
                {
                    float a = (i + 0.5f * (ring % 2)) * 360f / many;
                    pen.At(mid + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, -0.06f, r), a).Paint(Pen.Shade(slab, pen.Next(0.78f, 1.12f))).Box(0f, 0f, 0f, Mathf.Min(2.75f, 2f * Mathf.PI * r / many - 0.08f), 0.12f, 2.7f);
                }
            }
            pen.At(Vector3.zero);
            pen.Shine(Pen.Shade(Red, 0.55f)).Ring(mid + new Vector3(0f, 0.012f, 0f), 20.4f, 20.6f, 0.02f, 72).Ring(mid + new Vector3(0f, 0.012f, 0f), 11.8f, 11.9f, 0.02f, 60);
            foreach (int s in new[] { -1, 1 })
            {
                pen.Shine(Pen.Shade(Red, 0.6f)).Box(new Vector3(s * 6.9f, 0.012f, 17f), new Vector3(0.07f, 0.02f, 33f));
                // Walls of houses, broken open, with fire behind some of the windows
                for (int i = 0; i < 7; i++)
                {
                    float z = -4f + i * 6.1f, high = pen.Next(6f, 15f), deep = pen.Next(5f, 9f), x = s * (8.4f + deep * 0.5f);
                    pen.Paint(Pen.Shade(i % 3 == 1 ? old : wall, pen.Next(0.8f, 1.1f))).Box(new Vector3(x, high * 0.5f - 0.3f, z), new Vector3(deep, high, 5.7f), pen.Next(0.9f, 1f));
                    pen.Paint(Pen.Shade(Metal, 1.2f)).Box(new Vector3(s * 8.3f, high - 0.5f, z), new Vector3(0.5f, 0.5f, 5.9f));
                    for (int k = 0; k < 6; k++) if (pen.Next() < 0.55f) pen.Shine(Pen.Shade(k % 3 == 0 ? new Color(1f, 0.46f, 0.16f) : Red, pen.Next(0.3f, 0.9f))).Box(new Vector3(s * 8.36f, 1.8f + (k / 2) * 2.3f, z - 1.4f + (k % 2) * 2.8f), new Vector3(0.10f, 1.2f, 0.7f));
                    // And what has grown over them
                    pen.Paint(Pen.Shade(Metal, 0.9f)).Crystal(new Vector3(s * pen.Next(7.9f, 8.6f), 0f, z + 2.9f), new Vector3(-s * pen.Next(0.1f, 0.4f), 1f, pen.Next(-0.2f, 0.2f)), pen.Next(0.25f, 0.5f), pen.Next(2.4f, 6f));
                    if (i % 2 == 0) pen.Paint(Pen.Shade(wall, 0.7f)).Boulder(new Vector3(s * 7.6f, 0.1f, z + pen.Next(-2f, 2f)), new Vector3(1.5f, 0.9f, 1.3f) * pen.Next(0.5f, 1f), 0.25f);
                }
                // A statue of Archamus without its head
                var foot = mid + new Vector3(s * 24.6f, 0f, -7f);
                pen.Paint(Pen.Shade(old, 0.9f)).Box(foot + new Vector3(0f, 1f, 0f), new Vector3(3f, 2f, 3f), 0.92f).Paint(old).Tube(foot + new Vector3(0f, 2f, 0f), foot + new Vector3(0f, 7.2f, 0f), 1.1f, 0.7f, 9).Box(foot + new Vector3(0f, 6.5f, 0f), new Vector3(3f, 0.8f, 0.9f), 0.8f).Paint(gold).Ring(foot + new Vector3(0f, 7.3f, 0f), 0.4f, 0.75f, 0.3f, 12);
            }
            // The houses round the place, and the city behind them
            for (int i = 0; i < 46; i++)
            {
                bool near = i < 16;
                float a = near ? 32f + i * 19.7f : pen.Next(0f, 360f), r = near ? 30f : pen.Next(46f, 88f);
                if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < (near ? 24f : 12f) || Mathf.Abs(Mathf.DeltaAngle(a, 0f)) < 34f) continue;
                float w = pen.Next(6f, 11f), t = near ? pen.Next(8f, 18f) : pen.Next(14f, 46f);
                pen.At(mid + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, r), a).Paint(Pen.Shade(i % 4 == 0 ? old : wall, pen.Next(0.6f, 1f))).Box(0f, t * 0.5f - 0.4f, 0f, w, t, pen.Next(5f, 9f), pen.Next(0.8f, 1f));
                for (int k = 0; k < 5; k++) pen.Shine(Pen.Shade(k % 2 == 0 ? Red : new Color(1f, 0.5f, 0.2f), pen.Next(0.25f, 0.8f))).Box(pen.Next(-0.4f, 0.4f) * w, pen.Next(0.1f, 0.9f) * t, -4.6f, 0.7f, pen.Next(0.8f, 2f), 0.2f);
                if (pen.Next() < 0.4f) pen.Paint(Metal).Crystal(new Vector3(pen.Next(-2f, 2f), t - 1f, 0f), new Vector3(pen.Next(-0.3f, 0.3f), 1f, 0f), 0.7f, pen.Next(4f, 11f));
            }
            pen.At(Vector3.zero);
            // The tower: five floors, a ledge at each, spikes at its corners and a spire on top that burns
            const float W = 40f, H = 15f;
            float back = Door.z + 0.6f + W * 0.5f;
            for (int f = 0; f < 5; f++)
            {
                float w = W - f * 3.4f, y = f * H;
                pen.Paint(Pen.Shade(Metal, 1.15f - 0.05f * f)).Box(new Vector3(0f, y + H * 0.5f, back), new Vector3(w, H, w), 0.94f);
                pen.Paint(Plate).Box(new Vector3(0f, y + H, back), new Vector3(w + 1.6f, 1.0f, w + 1.6f));
                for (int i = -3; i <= 3; i++)
                {
                    if (f == 0 && Mathf.Abs(i) < 1) continue;
                    pen.Shine(Pen.Shade(Red, 1.1f - 0.12f * Mathf.Abs(i))).Box(new Vector3(i * w * 0.13f, y + H * 0.5f, back - w * 0.5f + 0.15f), new Vector3(0.55f, H * 0.56f, 0.5f));
                }
                foreach (int s in new[] { -1, 1 })
                {
                    pen.Shine(Pen.Shade(Red, 0.7f)).Box(new Vector3(s * (w * 0.5f - 0.1f), y + H * 0.5f, back - w * 0.2f), new Vector3(0.4f, H * 0.5f, 0.6f));
                    pen.Paint(Metal).Crystal(new Vector3(s * (w * 0.5f + 0.4f), y + H, back - w * 0.5f), new Vector3(s * 0.35f, 1f, -0.35f), 0.9f, 7.5f);
                }
            }
            pen.Paint(Metal).Crystal(new Vector3(0f, 5f * H, back), Vector3.up, 5f, 44f);
            pen.Shine(Red).Dome(new Vector3(0f, 5f * H + 44f, back), new Vector3(1.6f, 2.6f, 1.6f), -1f, 1f, 12, 8);
            // Its door, with steps before it
            for (int i = 0; i < 3; i++) pen.Paint(Pen.Shade(Bone, 1.2f - 0.1f * i)).Box(Door + new Vector3(0f, -0.02f + 0.10f * i, -2.4f + 0.7f * i), new Vector3(9f - i, 0.18f, 2.4f));
            pen.Paint(new Color(0.02f, 0.012f, 0.012f)).Box(Door + new Vector3(0f, 2.8f, 0.5f), new Vector3(4.6f, 5.8f, 0.5f));
            foreach (int s in new[] { -1, 1 }) pen.Paint(Bone).Tube(Door + new Vector3(s * 2.9f, 0f, 0f), Door + new Vector3(s * 2.5f, 7.2f, 0.2f), 0.8f, 0.4f, 7).Shine(Red).Box(Door + new Vector3(s * 2.25f, 2.9f, 0.20f), new Vector3(0.10f, 5.4f, 0.10f));
            pen.Paint(Bone).Crystal(Door + new Vector3(0f, 5.8f, 0.2f), Vector3.up, 1.3f, 4.6f);
        }

        /// <summary>What closes the door of the tower, or the light that comes out of it once it is open.</summary>
        public static void Gate(Pen pen, bool free)
        {
            if (free) { for (int i = 0; i < 7; i++) { float u = i / 6f; pen.Shine(Pen.Shade(new Color(1f, 0.44f, 0.20f), 0.10f + 0.34f * u)).Box(Door + new Vector3(0f, 0.9f + i * 0.78f, 0.22f), new Vector3(4.3f, 0.76f, 0.02f)); } return; }
            for (int i = 0; i < 8; i++) pen.Shine(Red).Box(Door + new Vector3(-1.96f + i * 0.56f, 2.9f, 0.16f), new Vector3(0.07f, 5.5f, 0.07f));
            pen.Shine(Red).Box(Door + new Vector3(0f, 2.9f, 0.14f), new Vector3(4.3f, 0.08f, 0.08f));
        }

        /// <param name="n">1 to 5.</param>
        public static void Draw(Pen pen, int n)
        {
            if (n == 0) { DrawAvenue(pen); return; }
            var l = Looks[n];
            var s = Cavern.Seat;
            bool stairs = n < 5;
            // Slits with the red of the sky behind them, all the way round
            for (int i = 0; i < 11; i++)
            {
                float a = -75f + i * 15f;
                if (stairs && i is 2 or 3) continue;
                var at = Cavern.Centre + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, 26.7f);
                pen.At(at, a).Shine(Pen.Shade(l.vein, 0.95f)).Box(0f, 5.4f, 0f, 0.32f, 7.8f, 0.1f).Paint(Metal).Box(-0.44f, 5.4f, -0.05f, 0.40f, 8.8f, 0.6f).Box(0.44f, 5.4f, -0.05f, 0.40f, 8.8f, 0.6f);
            }
            pen.At(Vector3.zero);
            switch (n)
            {
                case 1:
                    // The marks of those who knelt here, and their banners
                    for (int i = 0; i < 9; i++) { float a = 48f + i * 33f; if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 22f) continue; pen.At(Cavern.Centre + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, 25.6f), a).Paint(Pen.Shade(C(0x3E0A0E), 0.9f)).Box(0f, 5.6f, 0f, 2.1f, 6.4f, 0.05f).Shine(Pen.Shade(Red, 0.7f)).Crystal(new Vector3(0f, 4.6f, -0.05f), Vector3.up, 0.34f, 2.2f); }
                    pen.At(Vector3.zero);
                    for (int i = 0; i < 3; i++) pen.Paint(Pen.Shade(Bone, 1f - 0.08f * i)).Tube(s + new Vector3(0f, -0.1f + 0.2f * i, 1.4f), s + new Vector3(0f, 0.1f + 0.2f * i, 1.4f), 4.6f - i, 4.5f - i, 9);
                    pen.Paint(Metal).Crystal(s + new Vector3(0f, 0.5f, 1.4f), Vector3.up, 1.1f, 6.5f).Shine(Red).Ring(s + new Vector3(0f, 2.6f, 1.4f), 1.2f, 1.35f, 0.12f, 24);
                    break;
                case 2:
                    // His altar, and the chains over it
                    pen.Paint(Bone).Box(s + new Vector3(0f, 0.25f, 1.2f), new Vector3(7f, 0.5f, 3.6f), 0.96f).Paint(Metal).Box(s + new Vector3(0f, 1.0f, 1.4f), new Vector3(3.2f, 1.0f, 1.3f), 0.9f).Shine(Pen.Shade(l.vein, 0.8f)).Box(s + new Vector3(0f, 1.52f, 1.4f), new Vector3(2.6f, 0.03f, 0.8f));
                    foreach (int q in new[] { -1, 1 })
                    {
                        pen.Paint(Metal).Tube(s + new Vector3(q * 2.6f, 0f, 1.6f), s + new Vector3(q * 2.2f, 7.4f, 1.9f), 0.30f, 0.16f, 7);
                        for (int i = 0; i < 9; i++) pen.Paint(Pen.Shade(Bone, 0.8f)).Ring(s + new Vector3(q * (2.2f - i * 0.18f), 7.2f - i * 0.52f, 1.5f), 0.12f, 0.20f, 0.08f, 8);
                    }
                    for (int i = 0; i < 26; i++) { float a = pen.Next(0f, 360f), r = pen.Next(24.5f, 26f); if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 20f) continue; var at = Cavern.Centre + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, -0.3f, r); pen.Paint(C(0xC8B89A)).Tube(at, at + new Vector3(0f, pen.Next(0.5f, 1.2f), 0f), 0.10f, 0.09f, 7).Shine(new Color(0.86f, 0.62f, 1f)).Dome(at + new Vector3(0f, 1.3f, 0f), new Vector3(0.06f, 0.14f, 0.06f), -1f, 1f, 6, 4); }
                    break;
                case 3:
                    // A pit with spears all round, and what he was nearly once: a sun, broken in two
                    for (int i = 0; i < 40; i++) { float a = i * 9f; if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 20f) continue; var at = Cavern.Centre + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, -0.4f, 25f); pen.Paint(i % 2 == 0 ? Metal : Bone).Crystal(at, Quaternion.Euler(0f, a, 0f) * new Vector3(pen.Next(-0.2f, 0.2f), 1f, -0.45f), 0.20f, pen.Next(2.2f, 4.4f)); }
                    foreach (int q in new[] { -1, 1 }) for (int i = 0; i < 7; i++) { float a = (i * 24f - 72f) * Mathf.Deg2Rad; pen.Shine(Pen.Shade(l.vein, 0.9f)).Box(s + new Vector3(q * (1.1f + 3.4f * Mathf.Cos(a)), 6.4f + 3.4f * Mathf.Sin(a), 2.6f), new Vector3(0.5f, 1.4f, 0.16f)); }
                    pen.Paint(Metal).Tube(s + new Vector3(0f, -0.2f, 1.4f), s + new Vector3(0f, 0.3f, 1.4f), 4.6f, 4.3f, 9);
                    break;
                case 4:
                    // Coffins of black glass, standing, with a light in each. Two of them are open
                    for (int i = 0; i < 14; i++)
                    {
                        float a = -112f + i * 17.2f;
                        bool open = i is 6 or 7;
                        pen.At(Cavern.Centre + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, 24.9f), a).Paint(Metal).Box(0f, 1.9f, 0.3f, 1.7f, 3.9f, 0.9f, 0.9f).Shine(open ? Pen.Shade(Red, 0.9f) : new Color(0.20f, 0.42f, 0.36f)).Box(0f, 1.9f, -0.17f, 1.1f, 3.1f, 0.05f);
                        if (!open) pen.Paint(new Color(0.03f, 0.05f, 0.05f)).Box(0f, 1.6f, -0.21f, 0.5f, 2.2f, 0.03f).Dome(new Vector3(0f, 2.9f, -0.21f), new Vector3(0.20f, 0.26f, 0.04f), -1f, 1f, 8, 5);
                    }
                    pen.At(Vector3.zero);
                    pen.Paint(Bone).Tube(s + new Vector3(0f, -0.2f, 1.4f), s + new Vector3(0f, 0.3f, 1.4f), 4.6f, 4.3f, 9).Paint(Metal).Box(s + new Vector3(0f, 1.0f, 1.4f), new Vector3(2.4f, 1.3f, 3.2f), 0.9f);
                    break;
                default:
                    // The throne: too large for anybody, and grown rather than built
                    for (int i = 0; i < 4; i++) pen.Paint(Pen.Shade(Bone, 1.05f - 0.1f * i)).Box(s + new Vector3(0f, 0.12f + 0.24f * i, 1.2f + 0.5f * i), new Vector3(10f - 1.5f * i, 0.24f, 6f - 0.8f * i));
                    pen.Paint(Metal).Box(s + new Vector3(0f, 1.7f, 3.0f), new Vector3(3.2f, 1.4f, 2.4f), 0.94f).Box(s + new Vector3(0f, 5.0f, 4.3f), new Vector3(3.6f, 7.4f, 0.8f), 0.6f);
                    foreach (int q in new[] { -1, 1 })
                    {
                        pen.Paint(Metal).Box(s + new Vector3(q * 1.8f, 2.8f, 2.9f), new Vector3(0.6f, 0.9f, 2.5f), 0.9f);
                        for (int i = 0; i < 6; i++) pen.Paint(i % 2 == 0 ? Metal : Plate).Crystal(s + new Vector3(q * (1.5f + i * 0.75f), 0.6f, 4.4f), new Vector3(q * (0.15f + 0.13f * i), 1f, 0.08f), 0.55f, 12.5f - i * 1.7f);
                    }
                    for (int i = 0; i < 6; i++) pen.Shine(Pen.Shade(Red, 1.1f - 0.1f * i)).Box(s + new Vector3(0f, 3.0f + i * 0.95f, 3.86f), new Vector3(1.5f - i * 0.2f, 0.07f, 0.06f));
                    pen.Shine(Red).Ring(Cavern.Centre + new Vector3(0f, 0.02f, 0f), 14.9f, 15.1f, 0.02f, 64);
                    break;
            }
        }

        /// <summary>The night over Carax, with the hole in it.</summary>
        public static void Sky(Transform root)
        {
            NightmareSets.Sky(root, (0f, 0x160606), (0.5f, 0x8A2416), (0.53f, 0x6A1A14), (0.62f, 0x3E0E10), (0.78f, 0x1E080C), (1f, 0x0C0406));
            NightmareSets.Hole(root, new Vector3(-62f, 74f, 138f), 15f, -20f);
        }
    }
}
