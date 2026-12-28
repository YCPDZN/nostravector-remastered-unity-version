using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The places of Archiostal that one can visit, each with a number on its level, as aboard a ship: level 1 is the Sanctum Ring under its glass
    /// (Sanctum.cs), level 2 the Underward below it, where the station keeps what it does not show its guests. Where they are, what one walks
    /// round, and what they look like. What one can do there is in SpacePrecincts.cs.
    /// </summary>
    public static class Precincts
    {
        public class Spot
        {
            public int level, number;
            public string name, about, use, does;
            /// <summary>Where one stands to use it.</summary>
            public Vector3 at;
            public Color tint;
        }

        /// <summary>One of the nine who share the Underward, each in a colour of its own.</summary>
        public class Gang
        {
            public string name, about, wants;
            public Species species;
            public Color colour;
            public string[] says;
            public Vector3 at;
            public float turn;
        }

        const float Y = SpaceStation.Terrace;
        /// <summary>The middle of the Underward. It is far enough away from the gardens for neither to be seen from the other.</summary>
        public static readonly Vector3 Below = new Vector3(620f, 0f, -200f);
        static Color C(int rgb) => Items.Hex(rgb);
        static Vector3 U(float x, float z) => Below + new Vector3(x, Y, z);
        static readonly Color Gold = C(0xD9AE5E), Pale = C(0xE6E3DA), Stone = C(0xC9C4B6), Dark = C(0x1B212A), Slate = C(0x59636F), Steel = C(0x3A424D), Wood = C(0x7A5636), Warm = C(0xFFD79A), Teal = C(0x7FF0FF), His = C(0xFFE3A0), Rose = C(0xFF5FA8), Violet = C(0xA86BFF);

        public static readonly Spot[] All =
        {
            new Spot { level = 1, number = 1, name = "Spaceport", use = "port", does = "Change your ship", at = SpaceStation.Desks[3] + new Vector3(0f, 0f, 2.6f), tint = C(0x7FC4FF), about = "Dock Seven. Any ship that is yours can be brought to your pad here." },
            new Spot { level = 1, number = 2, name = "Ward Transit", use = "transit", does = "Take the Ward transit", at = Sanctum.Platform + new Vector3(1.6f, 0f, 0f), tint = Teal, about = "The train round the ring. It stops wherever there is a number." },
            new Spot { level = 1, number = 3, name = "The Orchid Cup", use = "cafe", does = "Order something", at = new Vector3(31.4f, Y, -78f), tint = C(0xFFB8DC), about = "Coffee from Earth, tea from Malana, and things to take along." },
            new Spot { level = 1, number = 4, name = "Nanomedical Hospital", use = "hospital", does = "See a doctor", at = new Vector3(38.8f, Y, -118f), tint = C(0x8CFFE0), about = "The sixth Ward looks after everybody who comes in, whoever they are." },
            new Spot { level = 1, number = 5, name = "Your apartment", use = "home", does = "Your apartment", at = new Vector3(-26f, Y, -111f), tint = Warm, about = "Free of charge, for as long as you like. Have guests, and have a party." },
            new Spot { level = 1, number = 6, name = "The Quiet Glade", use = "", does = "", at = Sanctum.Glade, tint = C(0xCFE6FF), about = "A clearing among the trees, where a soft light is sometimes seen." },
            new Spot { level = 1, number = 7, name = "Caf\u00e9 Malana", use = "cafe", does = "Order something", at = new Vector3(29.4f, Y, -222f), tint = C(0xB8F0A0), about = "In sight of the temple. The Grek say nobody has ever been in a hurry here." },
            new Spot { level = 1, number = 8, name = "The Temple of Archamus", use = "temple", does = "Stand before the light", at = new Vector3(0f, Y, -291f), tint = His, about = "The house of the Prime Good, under a spire of its own." },
            new Spot { level = 1, number = 9, name = "The Lift Down", use = "down", does = "Go down to the Underward", at = new Vector3(-25.4f, Y, -75f), tint = Rose, about = "It is not on the signs. Everybody knows where it goes." },

            new Spot { level = 1, number = 10, name = "The Raceathon", use = "race", does = "Talk to the race marshal", at = Raceathon.Marshal + new Vector3(-1.6f, 0f, 0f), tint = C(0xFFD88A), about = "Hoverboards, three laps round the Sanctum Ring Circuit. Anyone may race anyone." },

            new Spot { level = 2, number = 1, name = "The Lift Up", use = "up", does = "Go up to the gardens", at = U(0f, 48f), tint = His, about = "Back into the daylight." },
            new Spot { level = 2, number = 2, name = "The Nine", use = "", does = "", at = U(0f, 9f), tint = C(0xFF7A2A), about = "Nine doors in nine colours. Each of them belongs to somebody." },
            new Spot { level = 2, number = 3, name = "Perihelion", use = "club", does = "Order at the bar", at = U(-37f, -41f), tint = Violet, about = "The nightclub. It has not closed since the station was built." },
            new Spot { level = 2, number = 4, name = "Bulkhead 4", use = "bulkhead", does = "Look at Bulkhead 4", at = U(0f, -78f), tint = C(0xFFD24A), about = "The door that has never been opened." },
            new Spot { level = 2, number = 5, name = "The Velvet Orbit", use = "velvet", does = "Take a table", at = U(20f, -44f), tint = Rose, about = "A cabaret with feathers, sequins and a very good band. For adults, and strictly decent." }
        };
        public static IEnumerable<Spot> On(int level) { foreach (var s in All) if (s.level == level) yield return s; }
        public static Spot Find(string use) => System.Array.Find(All, s => s.use == use);

        /// <summary>What each of them pays more for than anybody else is something that is needed down here.</summary>
        public static readonly Gang[] Nine = Doors(new[]
        {
            new Gang { name = "The Waterloo Firm", species = Species.Human, colour = C(0xFF3344), wants = "iron", about = "They came up from the tunnels of New London when the sky burned, and never quite believed it was safe again.", says = new[] { "We ran the shelters when nobody else would. We still collect.", "Terra Imperia, the Federation, it\u2019s all uniforms. We don\u2019t wear one.", "You\u2019ve got an honest face. That\u2019s a shame, down here." } },
            new Gang { name = "The Gristle Court", species = Species.Chompy, colour = C(0x7CFF2E), wants = "coal", about = "Chompies whom no emperor would have. They hold court all the same, and it is loud.", says = new[] { "Sit! Eat! Then we talk about what you owe.", "Hak Chompjak would not let me past his gate. Now his cousins knock at mine.", "We do not bite guests. It is the only rule we have." } },
            new Gang { name = "The Unsworn", species = Species.Grek, colour = C(0xFFB020), wants = "gold", about = "Their names were struck from the rolls of the Order. They pray at night, when nobody counts them.", says = new[] { "Up there they sing to him. Down here we ask him questions.", "I kept a lamp in the Spire for nine years. Ask me what I saw. No, do not.", "The Order knows where we are. It needs somebody to blame." } },
            new Gang { name = "House Umbral", species = Species.Erisian, colour = C(0xA55CFF), wants = "sapphire", about = "A house of Eris that was left out of the family tree. It has kept the silver.", says = new[] { "On Eris they forgot our name. We have made it easy to remember.", "Everything in this room was somebody\u2019s inheritance.", "Be polite, darling. The walls belong to me as well." } },
            new Gang { name = "The Lamp Eaters", species = Species.Oilkoumene, colour = C(0x2ED9FF), wants = "crystal", about = "Oilkoumene who sell light by the hour: power, charge, and the dark when somebody needs it.", says = new[] { "If your lights flicker, you are behind with us.", "We could switch off this whole street. We are very fond of being asked not to.", "Every lamp down here is ours. Every shadow is extra." } },
            new Gang { name = "The Red Labyrinth", species = Species.Minotaurus, colour = C(0xFF7420), wants = "bedrock", about = "Minotaurs who know every shaft of the station, also those that are on no plan.", says = new[] { "You found the way in. That was the easy part.", "There are eleven ways out of this street. I will sell you nine.", "Nobody gets lost here by accident." } },
            new Gang { name = "The Sandglass", species = Species.Hamadalian, colour = C(0xFF8FD0), wants = "lapis", about = "They deal in time: loans, delays, and appointments that somebody else forgets to keep.", says = new[] { "You are early. That will cost you nothing. This once.", "I lend hours. You would be surprised who has run out.", "Everything comes back, traveller. I merely say when." } },
            new Gang { name = "The Ninth Banner", species = Species.Conqrix, colour = C(0xF2F4FF), wants = "obsidian", about = "Conqrix soldiers whose war ended without telling them. They guard whoever can pay.", says = new[] { "Our empire fell. Our discipline did not.", "State your business, and then state it shorter.", "We have never lost a caravan. We have found several." } },
            new Gang { name = "The Mire Exchange", species = Species.Grob, colour = C(0x2F6BFF), wants = "scrap", about = "Grob who buy what others throw away, and remember who threw it.", says = new[] { "Rubbish? There is no rubbish. There are only shy goods.", "We had your old boots. Good boots. Sold them to a duke.", "Smells honest in here, does it not? That is the mould." } }
        });
        static Gang[] Doors(Gang[] all)
        {
            // Five doors on the left of the street and four on the right
            for (int i = 0; i < all.Length; i++) { bool left = i % 2 == 0; float z = 30f - i / 2 * 14f; all[i].at = U(left ? -13.6f : 13.6f, z); all[i].turn = left ? 90f : -90f; }
            return all;
        }

        /// <summary>For the plan: metres from the middle of the level.</summary>
        public static Vector2 Flat(int level, Vector3 p) => level == 2 ? new Vector2(p.x - Below.x, p.z - Below.z) : new Vector2(p.x, p.z);
        public static int Level(Vector3 p) => p.x > Below.x - 200f ? 2 : 1;

        static Decks chart;
        /// <summary>Both levels as if they were the decks of a ship, so that the same map shows them.</summary>
        public static Decks Chart()
        {
            if (chart != null) return chart;
            var decks = new List<Decks.Deck>();
            for (int l = 1; l <= 2; l++)
            {
                var d = new Decks.Deck { number = l, name = l == 1 ? "The Sanctum Ring" : "The Underward" };
                void Room(string name, float x0, float z0, float x1, float z1) => d.rooms.Add(new Decks.Room { name = name, box = new Decks.Box(x0, z0, x1, z1), high = 6f });
                if (l == 1)
                {
                    Room("Dock Seven", -SpaceStation.Half, SpaceStation.End, SpaceStation.Half, SpaceStation.Front);
                    Room("The gardens", -Sanctum.Wide, Sanctum.End, Sanctum.Wide, SpaceStation.End);
                }
                else foreach (var b in Halls) Room("", b.x0, b.z0, b.x1, b.z1);
                foreach (var s in On(l)) d.places.Add(new Decks.Place { number = s.number, deck = l, name = s.name, about = s.about, at = Flat(l, s.at), kind = Quarter.Hall });
                d.bounds = l == 1 ? new Decks.Box(-Sanctum.Wide, Sanctum.End, Sanctum.Wide, SpaceStation.Front) : new Decks.Box(-46f, -86f, 46f, 52f);
                decks.Add(d);
            }
            return chart = Decks.Laid("Archiostal", decks);
        }

        // ------------------------------------------------------------ what one walks round

        /// <summary>The rooms of the Underward, as one walks in them: they reach a little into each other where one leads to the next.</summary>
        static readonly Decks.Box[] Halls = Rooms();
        static Decks.Box[] Rooms()
        {
            var all = new List<Decks.Box> { new Decks.Box(-6f, 38.6f, 6f, 52f), new Decks.Box(-8f, -46f, 8f, 41f), new Decks.Box(-9f, -61.4f, 9f, -43f), new Decks.Box(-14f, -84f, 14f, -58.6f), new Decks.Box(-14f, -56.5f, -6.6f, -47.5f), new Decks.Box(-44f, -72f, -11f, -36f), new Decks.Box(6.6f, -56.5f, 14f, -47.5f), new Decks.Box(11f, -70f, 42f, -36f) };
            for (int i = 0; i < 9; i++) { bool left = i % 2 == 0; float z = 30f - i / 2 * 14f; all.Add(left ? new Decks.Box(-19f, z - 5f, -6.6f, z + 5f) : new Decks.Box(6.6f, z - 5f, 19f, z + 5f)); }
            return all.ToArray();
        }
        static readonly List<Decks.Box> above = new List<Decks.Box>(), below = new List<Decks.Box>();
        static bool laid, laying;
        static void Lay()
        {
            if (laid) return;
            laid = laying = true;
            var pen = new Pen();
            Gardens(pen); Underward(pen);
            laying = false;
        }
        /// <summary>Something that stands there, in the terms of whatever is being drawn.</summary>
        static void Solid(Pen pen, float x, float z, float wide, float deep)
        {
            if (!laying) return;
            var f = pen.Frame;
            Vector3 a = f.origin + f.right * (x - wide * 0.5f) + f.forward * (z - deep * 0.5f), b = f.origin + f.right * (x + wide * 0.5f) + f.forward * (z + deep * 0.5f);
            (Level(a) == 2 ? below : above).Add(new Decks.Box(a.x, a.z, b.x, b.z));
        }
        static void Out(List<Decks.Box> all, ref Vector3 p, float wide)
        {
            foreach (var one in all)
            {
                var b = one.Grown(wide);
                if (p.x <= b.x0 || p.x >= b.x1 || p.z <= b.z0 || p.z >= b.z1) continue;
                float l = p.x - b.x0, r = b.x1 - p.x, n = p.z - b.z0, f = b.z1 - p.z, least = Mathf.Min(Mathf.Min(l, r), Mathf.Min(n, f));
                if (least == l) p.x = b.x0; else if (least == r) p.x = b.x1; else if (least == n) p.z = b.z0; else p.z = b.z1;
            }
        }
        public static void Around(ref Vector3 p, float wide) { Lay(); Out(above, ref p, wide); }
        /// <summary>Whether a tree may stand there.</summary>
        public static bool Free(float x, float z, float room)
        {
            Lay();
            foreach (var b in above) if (b.Grown(room).Has(new Vector2(x, z))) return false;
            foreach (var s in All) if (s.level == 1 && (s.at.x - x) * (s.at.x - x) + (s.at.z - z) * (s.at.z - z) < (room + 5f) * (room + 5f)) return false;
            // Nor between the walk and the front of a house
            foreach (var s in All) if (s.level == 1 && s.use is "cafe" or "hospital" or "home" or "down" && Mathf.Abs(z - s.at.z) < (s.use == "down" ? 4f : s.use == "cafe" ? 9f : 15f) && x > Mathf.Min(0f, s.at.x) - 2f && x < Mathf.Max(0f, s.at.x) + 2f) return false;
            return true;
        }
        static Vector2 Nearest(Vector2 q, float wide)
        {
            float least = float.PositiveInfinity; var best = q;
            foreach (var h in Halls)
            {
                var b = h.Grown(-wide);
                var to = b.Nearest(q);
                float d = (to - q).sqrMagnitude;
                if (d < least) { least = d; best = to; }
            }
            return best;
        }
        /// <summary>In the Underward: inside its walls, and round what stands there.</summary>
        public static Vector3 Under(Vector3 p, float wide)
        {
            Lay();
            Out(below, ref p, wide);
            var q = Nearest(Flat(2, p), wide);
            return new Vector3(q.x + Below.x, Y, q.y + Below.z);
        }
        public static Vector3 Seen(Vector3 p)
        {
            var q = Nearest(Flat(2, p), 0.35f);
            bool club = q.y < -36f;
            return new Vector3(q.x + Below.x, Mathf.Clamp(p.y, Y + 0.35f, Y + (club ? 7.6f : 5.2f)), q.y + Below.z);
        }

        // ------------------------------------------------------------ what it looks like

        public static void Draw(Transform garden, Transform under)
        {
            Lay();
            var pen = new Pen().Seed(303);
            Gardens(pen);
            Shown.Under(garden, pen, "Pavilions");
            Lamp(garden, new Vector3(30f, Y + 3.6f, -78f), C(0xFFD8B0), 17f, 60f); Lamp(garden, new Vector3(42f, Y + 4.4f, -118f), C(0xD8FFF4), 24f, 110f); Lamp(garden, new Vector3(-32f, Y + 4f, -111f), Warm, 22f, 90f); Lamp(garden, new Vector3(28f, Y + 3.6f, -222f), C(0xE8FFC8), 17f, 60f);
            Lamp(garden, new Vector3(-27.4f, Y + 3f, -75f), Rose, 11f, 40f);
            var disco = new GameObject("Party").transform;
            disco.SetParent(garden, false);
            disco.localPosition = Party + new Vector3(0f, 3.7f, 0f);
            Ball(disco, 0.45f);
            disco.gameObject.AddComponent<Lights>().Begin(3, 11f, 60f, true);

            pen = new Pen().Seed(404);
            Underward(pen);
            Shown.Under(under, pen, "Underward", false);
            foreach (var g in Nine) Lamp(under, g.at + new Vector3(0f, 3.4f, 0f), g.colour, 15f, 230f);
            Lamp(under, U(0f, 46f) + new Vector3(0f, 4f, 0f), C(0xFFC9A0), 20f, 250f); Lamp(under, U(0f, 10f) + new Vector3(0f, 4.6f, 0f), C(0x7888C0), 30f, 170f); Lamp(under, U(0f, -22f) + new Vector3(0f, 4.6f, 0f), C(0xB070C0), 30f, 170f);
            Lamp(under, U(0f, -72f) + new Vector3(0f, 6f, 0f), C(0xFFD24A), 30f, 600f); Lamp(under, U(30f, -62f) + new Vector3(0f, 5.4f, 0f), C(0xFFB0C8), 25f, 340f); Lamp(under, U(20f, -44f) + new Vector3(0f, 4f, 0f), C(0xFF6A90), 20f, 200f); Lamp(under, U(-37f, -40f) + new Vector3(0f, 3.4f, 0f), C(0xB48CFF), 15f, 170f);
            var ball = new GameObject("Mirror ball").transform;
            ball.SetParent(under, false);
            ball.localPosition = Floor2 + new Vector3(0f, 6.6f, 0f);
            Ball(ball, 0.9f);
            ball.gameObject.AddComponent<Lights>().Begin(5, 19f, 420f, false);
        }
        /// <summary>The dance floors: in the apartment and in the Perihelion.</summary>
        public static readonly Vector3 Party = new Vector3(-38f, Y, -118f), Floor2 = U(-28f, -57f), Stage = U(30f, -63f);

        static void Lamp(Transform root, Vector3 at, Color c, float far, float strong)
        {
            var l = new GameObject("Lamp").AddComponent<Light>();
            l.transform.SetParent(root, false);
            l.transform.localPosition = at;
            l.type = LightType.Point; l.range = far; l.intensity = strong; l.color = c; l.shadows = LightShadows.None;
        }
        static void Ball(Transform root, float r)
        {
            var pen = new Pen().Seed(8);
            pen.Paint(C(0xAEB8C8)).Dome(Vector3.zero, Vector3.one * r, -1f, 1f, 16, 10).Paint(Dark).Tube(new Vector3(0f, r, 0f), new Vector3(0f, r + 1.2f, 0f), 0.03f, 0.03f, 5);
            for (int i = 0; i < 46; i++) { float y = pen.Next(-0.9f, 0.9f), a = pen.Next() * 6.283f, w = Mathf.Sqrt(1f - y * y); pen.Shine(i % 3 == 0 ? Rose : i % 3 == 1 ? Teal : His).Box(new Vector3(Mathf.Cos(a) * w, y, Mathf.Sin(a) * w) * r, Vector3.one * r * 0.13f); }
            Shown.Under(root, pen, "Ball", false);
        }

        /// <summary>A mirror ball and the coloured beams that go round with it. In the apartment only while there is a party.</summary>
        public class Lights : MonoBehaviour
        {
            public static bool Partying;
            readonly List<Light> all = new List<Light>();
            float strong; bool party;
            public void Begin(int many, float far, float strong, bool party)
            {
                this.strong = strong; this.party = party;
                for (int i = 0; i < many; i++)
                {
                    var l = new GameObject("Beam").AddComponent<Light>();
                    l.transform.SetParent(transform, false);
                    l.transform.localRotation = Quaternion.Euler(56f, i * 360f / many, 0f);
                    l.type = LightType.Spot; l.spotAngle = 46f; l.range = far; l.intensity = strong * 3f; l.shadows = LightShadows.None;
                    l.color = Color.HSVToRGB(i / (float)many, 0.72f, 1f);
                    all.Add(l);
                }
            }
            void Update()
            {
                bool on = !party || Partying;
                transform.Rotate(0f, (on ? 38f : 6f) * Time.deltaTime, 0f, Space.Self);
                // 124 beats a minute, as the music
                float beat = Mathf.Repeat(Time.time * 124f / 60f, 1f);
                for (int i = 0; i < all.Count; i++) { all[i].enabled = on; if (on) { all[i].intensity = strong * (1.4f + 2.2f * (1f - beat) * (i % 2 == (int)(Time.time * 124f / 60f) % 2 ? 1f : 0.35f)); all[i].color = Color.HSVToRGB(Mathf.Repeat(i / (float)all.Count + Time.time * 0.05f, 1f), 0.75f, 1f); } }
            }
        }

        static void Sign(Pen pen, string text, Vector3 at, float letter, Color c)
        {
            var had = pen.Frame;
            // Read from in front, which is +z here
            pen.Within(at, 180f);
            pen.Shine(c).Write(text, Vector3.zero, letter);
            pen.Frame = had;
        }

        /// <summary>A house with its front open, at +z. Floor, three walls with lit windows, a roof that reaches out, and its number over the front.</summary>
        static void House(Pen pen, Vector3 at, float turn, float wide, float deep, float high, Color wall, Color tint, int number, string title)
        {
            pen.At(at, turn);
            float w = wide * 0.5f, d = deep * 0.5f;
            pen.Paint(Pen.Shade(Stone, 1.02f)).Box(0f, 0.02f, 0.6f, wide, 0.12f, deep + 1.2f);
            pen.Paint(wall).Box(0f, high * 0.5f, -d + 0.2f, wide, high, 0.4f);
            foreach (int s in new[] { -1, 1 }) pen.Paint(Pen.Shade(wall, 0.94f)).Box(s * (w - 0.2f), high * 0.5f, 0f, 0.4f, high, deep).Paint(Gold).Box(s * (w - 0.2f), high * 0.5f, d, 0.55f, high, 0.55f);
            pen.Paint(Pen.Shade(Pale, 0.95f)).Box(0f, high + 0.2f, 0.8f, wide + 1.2f, 0.4f, deep + 2.6f).Shine(tint).Box(0f, high + 0.2f, d + 2.13f, wide + 1.25f, 0.14f, 0.05f);
            pen.Paint(Dark).Box(0f, high + 1.25f, d + 1.5f, Mathf.Min(wide - 1f, title.Length * 0.62f + 3.6f), 1.5f, 0.3f);
            Sign(pen, number + "  " + title, new Vector3(0f, high + 1.25f, d + 1.68f), 0.72f, tint);
            for (int i = 0; i < 4; i++) pen.Shine(Warm).Box(-w + wide * (i + 0.5f) / 4f, high - 0.12f, 0f, 0.9f, 0.05f, 0.24f);
            Solid(pen, 0f, -d + 0.2f, wide, 0.4f); Solid(pen, -w + 0.2f, 0f, 0.4f, deep); Solid(pen, w - 0.2f, 0f, 0.4f, deep);
        }
        static void Table(Pen pen, float x, float z, Color top)
        {
            pen.Paint(Steel).Tube(new Vector3(x, 0.08f, z), new Vector3(x, 0.98f, z), 0.07f, 0.07f, 8).Paint(top).Tube(new Vector3(x, 0.98f, z), new Vector3(x, 1.05f, z), 0.62f, 0.62f, 18);
            for (int i = 0; i < 3; i++) { float a = i * 2.094f + x; var p = new Vector3(x + Mathf.Cos(a) * 1.15f, 0f, z + Mathf.Sin(a) * 1.15f); pen.Paint(Steel).Tube(p + new Vector3(0f, 0.08f, 0f), p + new Vector3(0f, 0.6f, 0f), 0.05f, 0.05f, 6).Paint(Pen.Shade(top, 0.8f)).Tube(p + new Vector3(0f, 0.6f, 0f), p + new Vector3(0f, 0.7f, 0f), 0.28f, 0.28f, 12); }
            if (((int)(x * 7f + z) & 1) == 0) pen.Paint(Pale).Tube(new Vector3(x + 0.2f, 1.05f, z), new Vector3(x + 0.2f, 1.16f, z), 0.05f, 0.07f, 8);
            Solid(pen, x, z, 1.1f, 1.1f);
        }
        static void Counter(Pen pen, float x, float z, float wide, Color front, Color tint)
        {
            pen.Paint(front).Box(x, 0.58f, z, wide, 1.04f, 0.8f).Paint(Pale).Box(x, 1.14f, z, wide + 0.2f, 0.08f, 1f).Shine(tint).Box(x, 0.2f, z + 0.42f, wide - 0.2f, 0.06f, 0.03f);
            Solid(pen, x, z, wide, 0.9f);
        }
        static void Bottles(Pen pen, float x, float z, float wide, Color shelf)
        {
            for (int r = 0; r < 3; r++)
            {
                pen.Paint(shelf).Box(x, 1.4f + r * 0.62f, z, wide, 0.06f, 0.34f);
                for (float q = -wide * 0.5f + 0.2f; q < wide * 0.5f - 0.1f; q += 0.27f) { float h = pen.Next(0.2f, 0.42f); pen.Paint(Color.HSVToRGB(pen.Next(), pen.Next(0.2f, 0.8f), pen.Next(0.4f, 0.95f))).Tube(new Vector3(x + q, 1.43f + r * 0.62f, z), new Vector3(x + q, 1.43f + r * 0.62f + h, z), 0.07f, 0.04f, 7); }
            }
        }

        static void Gardens(Pen pen)
        {
            var had = pen.Frame;
            Cafe(pen, new Vector3(32f, Y, -78f), 3, "THE ORCHID CUP", C(0xF1DCE6), C(0xFFB8DC));
            Cafe(pen, new Vector3(30f, Y, -222f), 7, "CAF\u00c9 MALANA", C(0xDDE6CC), C(0xB8F0A0));

            Raceathon.House(pen, Solid);
            pen.Frame = had;

            // The hospital: beds along both walls, and the ring that looks into people
            House(pen, new Vector3(44f, Y, -118f), 270f, 26f, 20f, 6f, C(0xE4EFF0), C(0x8CFFE0), 4, "HOSPITAL");
            pen.Shine(C(0x8CFFE0)).Box(9.5f, 8.2f, 11.7f, 0.5f, 1.7f, 0.1f).Box(9.5f, 8.2f, 11.7f, 1.7f, 0.5f, 0.1f);
            Counter(pen, 0f, 3.2f, 5.6f, C(0xB8CDD0), C(0x8CFFE0));
            foreach (int s in new[] { -1, 1 })
                for (int i = 0; i < 3; i++)
                {
                    float x = s * 10.4f, z = 5.6f - i * 5.2f;
                    pen.Paint(Steel).Box(x, 0.36f, z, 2.3f, 0.3f, 1.2f).Paint(Pale).Box(x, 0.66f, z, 2.3f, 0.3f, 1.2f, 0.97f).Paint(C(0x9FD8CE)).Box(x - s * 0.35f, 0.84f, z, 1.5f, 0.08f, 1.24f).Paint(Color.white).Box(x + s * 0.85f, 0.88f, z, 0.5f, 0.16f, 0.9f);
                    pen.Paint(Dark).Box(x + s * 1.9f, 2f, z, 0.16f, 0.9f, 1.4f).Shine(i == 1 ? C(0xFFB060) : C(0x8CFFE0)).Box(x + s * 1.8f, 2f, z, 0.03f, 0.06f, 1.2f).Box(x + s * 1.8f, 2.2f, z - 0.2f, 0.03f, 0.3f, 0.05f);
                    Solid(pen, x, z, 2.5f, 1.4f);
                }
            pen.Paint(Slate).Box(0f, 0.5f, -5.4f, 1f, 0.84f, 3f);
            for (int i = 0; i < 24; i++) { float a = i / 24f * 6.2832f, b = (i + 1) / 24f * 6.2832f; Vector3 P(float t) => new Vector3(Mathf.Cos(t) * 1.7f, 1.6f + Mathf.Sin(t) * 1.7f, -5.4f); pen.Paint(Pale).Tube(P(a), P(b), 0.24f, 0.24f, 7, false).Shine(C(0x8CFFE0)).Tube(P(a) * 1f + new Vector3(0f, 0f, 0.24f), P(b) + new Vector3(0f, 0f, 0.24f), 0.05f, 0.05f, 4, false); }
            Solid(pen, 0f, -5.4f, 4.2f, 3.2f);

            // The apartment: somewhere to sit, to cook, to sleep, and a floor to dance on
            House(pen, new Vector3(-34f, Y, -111f), 90f, 28f, 20f, 5.4f, C(0xD9CDBB), Warm, 5, "YOUR APARTMENT");
            pen.Paint(C(0x8A5E3C)).Box(0f, 0.1f, 0f, 27f, 0.04f, 19.4f).Paint(C(0x5E2F3C)).Box(-6.6f, 0.13f, 2.6f, 8.6f, 0.03f, 6.6f);
            foreach (var (x, z, w, d) in new[] { (-6.6f, -0.2f, 5.4f, 1.3f), (-10.4f, 2.8f, 1.3f, 4.2f) }) { pen.Paint(C(0x3E5C78)).Box(x, 0.42f, z, w, 0.5f, d).Paint(C(0x4C6E8E)).Box(x - (w < d ? 0.45f : 0f), 0.9f, z - (w < d ? 0f : 0.45f), w < d ? 0.4f : w, 0.6f, w < d ? d : 0.4f); Solid(pen, x, z, w, d); }
            pen.Paint(Wood).Box(-6.6f, 0.42f, 3f, 2.4f, 0.12f, 1.3f).Box(-6.6f, 0.24f, 3f, 1.8f, 0.3f, 0.9f).Shine(Warm).Dome(new Vector3(-6.2f, 0.6f, 3f), Vector3.one * 0.1f, -1f, 1f, 8, 5); Solid(pen, -6.6f, 3f, 2.4f, 1.3f);
            Counter(pen, 9.4f, -7.4f, 7f, C(0x465A50), Warm); Bottles(pen, 9.4f, -9.4f, 6.4f, Wood);
            pen.Paint(Wood).Box(-10.6f, 0.4f, -7f, 3.4f, 0.5f, 4.4f).Paint(Pale).Box(-10.6f, 0.78f, -7f, 3.2f, 0.3f, 4.2f).Paint(C(0x7A3B52)).Box(-10.2f, 0.95f, -7f, 2.4f, 0.1f, 4.3f); Solid(pen, -10.6f, -7f, 3.4f, 4.4f);
            pen.Paint(C(0x2E8FA6)).Box(-3f, 3f, -9.75f, 5.4f, 2.4f, 0.1f).Paint(Gold).Box(-3f, 4.3f, -9.72f, 5.8f, 0.14f, 0.16f).Box(-3f, 1.7f, -9.72f, 5.8f, 0.14f, 0.16f);
            for (int i = 0; i < 6; i++) for (int k = 0; k < 6; k++) { var c = Color.HSVToRGB(Mathf.Repeat(i * 0.13f + k * 0.21f, 1f), 0.55f, 0.55f); pen.Shine(c).Box(7f - 3.4f + i * 1.36f, 0.13f, 4f - 3.4f + k * 1.36f, 1.28f, 0.04f, 1.28f); }
            pen.Paint(Dark).Box(12.3f, 0.6f, 4f, 0.9f, 1.1f, 2.8f).Shine(Rose).Box(11.83f, 0.7f, 4f, 0.03f, 0.1f, 2.5f); Solid(pen, 12.3f, 4f, 0.9f, 2.8f);
            foreach (float z in new[] { 1.4f, 6.6f }) pen.Paint(Dark).Box(12.5f, 1.1f, z, 0.8f, 2f, 1f).Paint(Slate).Tube(new Vector3(12.1f, 1.5f, z), new Vector3(12.07f, 1.5f, z), 0.32f, 0.32f, 14);

            // The lift, in the shade
            House(pen, new Vector3(-28.6f, Y, -75f), 90f, 7f, 5.4f, 4.4f, C(0x3A3238), Rose, 9, "DOWN");
            Doors(pen, -2.2f);

            // Before the temple's steps, and where the train stops
            pen.At(new Vector3(-4.6f, Y, -289f), 0f); Post(pen, 8, "TEMPLE", His);
            pen.At(new Vector3(Sanctum.Platform.x - 5.6f, Y, Sanctum.Platform.z - 6f), 270f); Post(pen, 2, "TRANSIT", Teal);
            pen.At(new Vector3(Sanctum.Glade.x + 6f, Y, Sanctum.Glade.z + 3f), 60f); Post(pen, 6, "GLADE", C(0xCFE6FF));
            pen.At(new Vector3(38f, Y, -44.6f), 0f); Post(pen, 1, "SPACEPORT", C(0x7FC4FF));
            // One board where the walk begins, with every number on it
            pen.At(new Vector3(9.4f, Y, -63.6f), 0f);
            pen.Paint(Steel).Box(0f, 1.9f, 0f, 5f, 3.4f, 0.24f).Paint(Gold).Box(0f, 3.66f, 0f, 5.2f, 0.12f, 0.34f); Solid(pen, 0f, 0f, 5f, 0.4f);
            Sign(pen, "THE SANCTUM RING", new Vector3(0f, 3.25f, 0.15f), 0.3f, His);
            int row = 0;
            foreach (var s in On(1)) if (s.use != "down") Sign(pen, $"{s.number}  {s.name}", new Vector3(0f, 2.8f - row++ * 0.29f, 0.15f), 0.18f, s.tint);
            pen.Frame = had;
        }

        static void Post(Pen pen, int number, string text, Color tint)
        {
            pen.Paint(Steel).Tube(Vector3.zero, new Vector3(0f, 2.6f, 0f), 0.09f, 0.07f, 8).Paint(Dark).Box(0f, 2.9f, 0f, text.Length * 0.27f + 1.1f, 0.7f, 0.14f);
            Sign(pen, number + "  " + text, new Vector3(0f, 2.9f, 0.09f), 0.32f, tint);
            Solid(pen, 0f, 0f, 0.3f, 0.3f);
        }
        static void Doors(Pen pen, float z)
        {
            pen.Paint(Slate).Box(-0.78f, 1.6f, z, 1.5f, 3f, 0.2f).Box(0.78f, 1.6f, z, 1.5f, 3f, 0.2f).Shine(Rose).Box(0f, 1.6f, z + 0.11f, 0.05f, 3f, 0.03f).Box(0f, 3.3f, z + 0.1f, 3.2f, 0.1f, 0.05f);
        }

        static void Cafe(Pen pen, Vector3 at, int number, string title, Color wall, Color tint)
        {
            House(pen, at, 270f, 16f, 12f, 4.6f, wall, tint, number, title);
            Counter(pen, 0f, -2.6f, 9f, Wood, tint); Bottles(pen, 0f, -5.6f, 8.4f, Wood);
            pen.Paint(C(0x8E9AA6)).Box(3f, 1.5f, -2.6f, 1f, 0.7f, 0.6f).Shine(tint).Box(3f, 1.6f, -2.28f, 0.7f, 0.08f, 0.02f);
            foreach (var (x, z) in new[] { (-5.6f, 2.2f), (5.6f, 2.2f), (-5.6f, 9.2f), (0f, 9.6f), (5.6f, 9.2f) }) Table(pen, x, z, Pen.Shade(tint, 0.85f));
            foreach (float x in new[] { -5.6f, 5.6f }) { pen.Paint(Pale).Tube(new Vector3(x, 1f, 9.2f), new Vector3(x, 2.9f, 9.2f), 0.04f, 0.04f, 6).Paint(tint).Tube(new Vector3(x, 2.6f, 9.2f), new Vector3(x, 3.1f, 9.2f), 1.7f, 0.05f, 10, false).Tube(new Vector3(x, 2.62f, 9.2f), new Vector3(x, 2.6f, 9.2f), 0.05f, 1.7f, 10, false); }
        }

        // ------------------------------------------------------------ below

        static void Underward(Pen pen)
        {
            var had = pen.Frame;
            pen.At(Below + new Vector3(0f, Y, 0f));
            Color floor = C(0x20232B), wall = C(0x2B2E38), roof = C(0x15171D);
            // The floor under all of it, wet in places, and a roof of pipes
            for (float x = -46f; x < 46f; x += 4f) for (float z = -86f; z < 54f; z += 4f)
            {
                var q = new Vector2(x + 2f, z + 2f);
                if ((Nearest(q, 0f) - q).magnitude > 3f) continue;
                pen.Paint(Pen.Shade(floor, pen.Next(0.8f, 1.25f))).Box(x + 2f, -0.1f, z + 2f, 3.96f, 0.2f, 3.96f);
            }
            void Slab(float x0, float z0, float x1, float z1, float high) => pen.Paint(roof).Box((x0 + x1) * 0.5f, high + 0.2f, (z0 + z1) * 0.5f, x1 - x0, 0.4f, z1 - z0);
            void Wall(float x0, float z0, float x1, float z1, float high, Color c) { pen.Paint(c).Box((x0 + x1) * 0.5f, high * 0.5f, (z0 + z1) * 0.5f, Mathf.Max(0.4f, x1 - x0), high, Mathf.Max(0.4f, z1 - z0)); }
            // Lobby and street
            Slab(-20f, -46f, 20f, 53f, 5.8f);
            Wall(-6.2f, 40.8f, -6.2f, 52f, 5.8f, wall); Wall(6.2f, 40.8f, 6.2f, 52f, 5.8f, wall); Wall(-6f, 52.2f, 6f, 52.2f, 5.8f, wall); Wall(-8f, 41f, -6f, 41f, 5.8f, wall); Wall(6f, 41f, 8f, 41f, 5.8f, wall);
            var f = pen.Frame;
            pen.Within(new Vector3(0f, 0f, 51.8f), 180f); Doors(pen, 0f); Sign(pen, "1  UP", new Vector3(0f, 3.9f, 0.1f), 0.5f, His);
            pen.Frame = f;
            for (float z = 38f; z > -44f; z -= 9f)
            {
                pen.Paint(Steel).Box(0f, 5.5f, z, 15.6f, 0.5f, 0.6f);
                foreach (float x in new[] { -6.4f, -5.8f, 5.6f, 6.3f }) pen.Paint(Pen.Shade(C(0x6A5648), pen.Next(0.6f, 1.2f))).Tube(new Vector3(x, 5.2f, z), new Vector3(x, 5.2f, z - 9f), 0.16f, 0.16f, 7, false);
                pen.Shine(C(0x5A6CB0)).Box(0f, 5.2f, z - 4.5f, 0.24f, 0.06f, 3.4f);
                // Grates that steam, and the line down the middle
                pen.Paint(C(0x0C0E12)).Box(pen.Next(-5f, 5f), 0.01f, z - 3f, 1.6f, 0.03f, 1f);
            }
            // The nine
            for (int i = 0; i < Nine.Length; i++)
            {
                var g = Nine[i];
                bool left = i % 2 == 0;
                float s = left ? -1f : 1f, z = 30f - i / 2 * 14f;
                Color tone = Color.Lerp(wall, g.colour, 0.16f);
                Wall(Mathf.Min(s * 8f, s * 19.2f), z - 5.2f, Mathf.Max(s * 8f, s * 19.2f), z - 5.2f, 5.8f, tone); Wall(Mathf.Min(s * 8f, s * 19.2f), z + 5.2f, Mathf.Max(s * 8f, s * 19.2f), z + 5.2f, 5.8f, tone); Wall(s * 19.2f, z - 5.2f, s * 19.2f, z + 5.2f, 5.8f, tone);
                f = pen.Frame;
                // From here +z is out into the street
                pen.Within(new Vector3(s * 8f, 0f, z), left ? 90f : -90f);
                pen.Shine(g.colour).Box(0f, 4.5f, 0.16f, 10f, 0.1f, 0.08f).Box(-5f, 2.2f, 0.16f, 0.1f, 4.5f, 0.08f).Box(5f, 2.2f, 0.16f, 0.1f, 4.5f, 0.08f);
                pen.Paint(C(0x0E1016)).Box(0f, 5.1f, 0.05f, 9.8f, 0.95f, 0.3f);
                Sign(pen, g.name, new Vector3(0f, 5.1f, 0.24f), Mathf.Min(0.6f, 9f / g.name.Length * 1.05f), g.colour);
                // A throne for whoever runs it, a table, crates, and their colour on a cloth
                pen.Paint(Pen.Shade(g.colour, 0.42f)).Box(0f, 2.9f, -10.9f, 3f, 3.4f, 0.06f).Shine(g.colour).Box(0f, 3.4f, -10.84f, 0.9f, 0.9f, 0.04f).Paint(Dark).Box(0f, 3.4f, -10.80f, 0.5f, 0.5f, 0.05f);
                pen.Paint(Pen.Shade(tone, 1.4f)).Box(0f, 0.45f, -9f, 1.6f, 0.8f, 1.2f).Box(0f, 1.5f, -9.6f, 1.6f, 1.9f, 0.3f).Shine(g.colour).Box(0f, 2.5f, -9.6f, 1.7f, 0.08f, 0.34f); Solid(pen, 0f, -9.3f, 1.7f, 1.7f);
                pen.Paint(Steel).Box(-3f, 0.5f, -9.6f, 1.7f, 0.9f, 1.4f).Box(-3.2f, 1.3f, -9.7f, 1.1f, 0.7f, 1.1f).Paint(Pen.Shade(g.colour, 0.6f)).Box(3.4f, 0.55f, -9.4f, 1.2f, 1f, 1.8f); Solid(pen, -3f, -9.6f, 1.8f, 1.5f); Solid(pen, 3.4f, -9.4f, 1.3f, 1.9f);
                Table(pen, 3f, -4.4f, Pen.Shade(g.colour, 0.5f));
                pen.Frame = f;
            }
            foreach (float s in new[] { -1f, 1f }) { for (int i = 0; i < 6; i++) { float z = 37f - i * 14f; if (s > 0f && i == 5) continue; Wall(s * 8.1f - 0.1f, z - 1.9f, s * 8.1f + 0.1f, z + 1.9f, 5.8f, wall); } Wall(s * 8.1f - 0.1f, -36f, s * 8.1f + 0.1f, -31f, 5.8f, wall); }
            Wall(8f, -36f, 8.2f, -16.8f, 5.8f, wall);

            // The crossing at the end of the street
            Slab(-14f, -62f, 14f, -44f, 8.4f);
            Wall(-9.2f, -47.4f, -9.2f, -36f, 8.4f, wall); Wall(9.2f, -47.4f, 9.2f, -36f, 8.4f, wall); Wall(-9.2f, -61.4f, -9.2f, -56.6f, 8.4f, wall); Wall(9.2f, -61.4f, 9.2f, -56.6f, 8.4f, wall);
            f = pen.Frame;
            pen.Within(new Vector3(-9f, 0f, -52f), 90f); Sign(pen, "3  PERIHELION", new Vector3(0f, 5.9f, 0.4f), 0.72f, Violet); pen.Shine(Violet).Box(0f, 4.9f, 0.3f, 9f, 0.12f, 0.1f).Box(-4.4f, 2.4f, 0.3f, 0.12f, 4.9f, 0.1f).Box(4.4f, 2.4f, 0.3f, 0.12f, 4.9f, 0.1f); pen.Paint(wall).Box(0f, 6.8f, 0f, 9.4f, 3.6f, 0.4f);
            pen.Frame = f;
            pen.Within(new Vector3(9f, 0f, -52f), -90f); Sign(pen, "5  THE VELVET ORBIT", new Vector3(0f, 5.9f, 0.4f), 0.56f, Rose); pen.Shine(Rose).Box(0f, 4.9f, 0.3f, 9f, 0.12f, 0.1f).Box(-4.4f, 2.4f, 0.3f, 0.12f, 4.9f, 0.1f).Box(4.4f, 2.4f, 0.3f, 0.12f, 4.9f, 0.1f); pen.Paint(wall).Box(0f, 6.8f, 0f, 9.4f, 3.6f, 0.4f);
            pen.Frame = f;

            Perihelion(pen, wall, roof);
            Velvet(pen, wall, roof);
            Four(pen, wall, roof);
            pen.Frame = had;
        }

        static void Shell(Pen pen, float x0, float z0, float x1, float z1, float high, Color wall, Color roof, int open)
        {
            float mx = (x0 + x1) * 0.5f, mz = (z0 + z1) * 0.5f;
            pen.Paint(roof).Box(mx, high + 0.2f, mz, x1 - x0, 0.4f, z1 - z0);
            pen.Paint(wall).Box(mx, high * 0.5f, z0 - 0.2f, x1 - x0, high, 0.4f).Box(mx, high * 0.5f, z1 + 0.2f, x1 - x0, high, 0.4f);
            foreach (int s in new[] { -1, 1 })
            {
                float x = s < 0 ? x0 - 0.2f : x1 + 0.2f;
                if (s != open) { pen.Paint(wall).Box(x, high * 0.5f, mz, 0.4f, high, z1 - z0); continue; }
                // With a way in, between -56.5 and -47.5
                pen.Paint(wall).Box(x, high * 0.5f, (z0 - 56.6f) * 0.5f, 0.4f, high, -56.6f - z0).Box(x, high * 0.5f, (z1 - 47.4f) * 0.5f, 0.4f, high, z1 + 47.4f);
            }
        }

        static void Perihelion(Pen pen, Color wall, Color roof)
        {
            Shell(pen, -44f, -72f, -12f, -36f, 8f, C(0x1D1830), roof, 1);
            // The floor lights up, square by square
            for (int i = 0; i < 9; i++) for (int k = 0; k < 9; k++) { var c = Color.HSVToRGB(Mathf.Repeat(0.62f + 0.05f * (i + k) + 0.11f * ((i * k) % 3), 1f), 0.75f, 0.34f); pen.Shine(c).Box(-28f + (i - 4) * 1.6f, 0.05f, -57f + (k - 4) * 1.6f, 1.5f, 0.06f, 1.5f); }
            // A sun that is eclipsed behind whoever plays
            for (int i = 0; i < 40; i++) { float a = i / 40f * 6.2832f, b = (i + 1) / 40f * 6.2832f; Vector3 P(float t, float r) => new Vector3(-28f + Mathf.Cos(t) * r, 4.4f + Mathf.Sin(t) * r, -71.7f); pen.Shine(i % 2 == 0 ? Violet : Rose).Tube(P(a, 2.9f), P(b, 2.9f), 0.12f, 0.12f, 5, false); if (i % 2 == 0) pen.Shine(His).Tube(P(a, 3.2f), P(a, 3.8f + (i % 4) * 0.2f), 0.06f, 0.02f, 4, false); }
            pen.Paint(C(0x0B0912)).Tube(new Vector3(-28f, 4.4f, -71.9f), new Vector3(-28f, 4.4f, -71.6f), 2.7f, 2.7f, 36);
            pen.Paint(C(0x2A2340)).Box(-28f, 0.5f, -69f, 11f, 1f, 4f).Paint(Dark).Box(-28f, 1.6f, -68f, 4.6f, 1.2f, 1f).Shine(Teal).Box(-28f, 1.6f, -67.48f, 4.2f, 0.14f, 0.03f).Box(-28f, 0.9f, -66.98f, 10.8f, 0.08f, 0.03f); Solid(pen, -28f, -69f, 11f, 4.2f);
            foreach (float x in new[] { -35.4f, -20.6f }) { pen.Paint(Dark).Box(x, 2f, -69.4f, 2.4f, 4f, 2f); foreach (float y in new[] { 1f, 2.5f }) pen.Paint(Slate).Tube(new Vector3(x, y, -68.42f), new Vector3(x, y, -68.36f), 0.7f, 0.7f, 18).Shine(Violet).Tube(new Vector3(x, y, -68.35f), new Vector3(x, y, -68.33f), 0.22f, 0.22f, 12); Solid(pen, x, -69.4f, 2.4f, 2f); }
            var had = pen.Frame;
            pen.Within(new Vector3(-37f, 0f, -38.6f), 180f);
            Counter(pen, 0f, 0f, 11f, C(0x3A2C5C), Violet); Bottles(pen, 0f, -2.2f, 10f, C(0x4A3A70));
            pen.Frame = had;
            foreach (var (x, z) in new[] { (-41f, -47f), (-41f, -53f), (-41f, -59f), (-16f, -41f), (-22f, -41f), (-15.6f, -64f) }) Table(pen, x, z, C(0x6A4AB0));
            for (int i = 0; i < 8; i++) pen.Shine(i % 2 == 0 ? Violet : Rose).Box(-43.9f, 2f + (i % 4) * 1.4f, -38f - i * 4f, 0.06f, 0.1f, 3f);
        }

        static void Velvet(Pen pen, Color wall, Color roof)
        {
            Shell(pen, 12f, -70f, 42f, -36f, 7.4f, C(0x4A1626), roof, -1);
            pen.Paint(C(0x5A1A2C)).Box(27f, 0.03f, -53f, 29.6f, 0.06f, 33.6f);
            // A stage with a curtain, footlights, and the planets that gave the house its name
            pen.Paint(C(0x6A4424)).Box(30f, 0.45f, -65f, 16f, 0.9f, 8f).Paint(Gold).Box(30f, 0.86f, -61f, 16.2f, 0.12f, 0.16f); Solid(pen, 30f, -65f, 16f, 8.2f);
            for (int i = 0; i < 26; i++) { float x = 22f + i * 0.64f; pen.Paint(Pen.Shade(C(0xA01838), 0.75f + 0.35f * (i % 2))).Tube(new Vector3(x, 0.9f, -69.5f), new Vector3(x, 7f, -69.5f), 0.36f, 0.36f, 8, false); }
            for (int i = 0; i < 11; i++) pen.Shine(Warm).Dome(new Vector3(22.8f + i * 1.44f, 0.98f, -61.2f), Vector3.one * 0.14f, 0f, 1f, 8, 3);
            for (int i = 0; i < 24; i++) { float t = i / 23f; pen.Paint(C(0x8A1430)).Box(22f + t * 16f, 6.9f - 0.5f * Mathf.Abs(Mathf.Sin(t * 12.56f)), -61.4f, 0.72f, 1.2f, 0.12f); }
            foreach (var (x, y, r, c) in new[] { (25f, 5.2f, 0.42f, 0xFFB060), (30f, 5.9f, 0.62f, 0xFF5FA8), (35f, 5.1f, 0.36f, 0x7FF0FF) }) { pen.Shine(Pen.Shade(C(c), 0.7f)).Dome(new Vector3(x, y, -67f), Vector3.one * r, -1f, 1f, 14, 8); for (int i = 0; i < 20; i++) { float a = i / 20f * 6.2832f, b = (i + 1) / 20f * 6.2832f; pen.Paint(Gold).Tube(new Vector3(x + Mathf.Cos(a) * r * 1.8f, y + Mathf.Sin(a) * r * 0.5f, -67f + Mathf.Sin(a) * r), new Vector3(x + Mathf.Cos(b) * r * 1.8f, y + Mathf.Sin(b) * r * 0.5f, -67f + Mathf.Sin(b) * r), 0.03f, 0.03f, 4, false); } }
            foreach (float x in new[] { 26f, 34f }) pen.Paint(Gold).Tube(new Vector3(x, 0.9f, -64f), new Vector3(x, 7.3f, -64f), 0.06f, 0.06f, 8);
            foreach (var (x, z) in new[] { (22f, -56f), (28f, -55f), (34f, -56f), (39f, -52f), (25f, -49.5f), (32f, -49f) }) { Table(pen, x, z, C(0xD8C8B0)); pen.Shine(Warm).Dome(new Vector3(x - 0.15f, 1.13f, z + 0.1f), new Vector3(0.07f, 0.1f, 0.07f), -1f, 1f, 8, 4); }
            var had = pen.Frame;
            pen.Within(new Vector3(20f, 0f, -39.2f), 180f);
            Counter(pen, 0f, 0f, 9f, C(0x6A2436), Rose); Bottles(pen, 0f, -2f, 8.4f, C(0x7A3A2A));
            pen.Frame = had;
            for (int i = 0; i < 7; i++) pen.Shine(C(0xFF8FB0)).Box(41.9f, 3f, -39f - i * 4.6f, 0.06f, 1.4f, 0.3f);
        }

        /// <summary>The door at the end of everything, with nine colours round it and a four on it as tall as a house.</summary>
        static void Four(Pen pen, Color wall, Color roof)
        {
            pen.Paint(roof).Box(0f, 14.2f, -72f, 28.4f, 0.4f, 25f);
            foreach (int s in new[] { -1, 1 }) pen.Paint(Pen.Shade(wall, 0.8f)).Box(s * 14.2f, 7f, -71.8f, 0.4f, 14f, 25f).Box(s * 11.6f, 7f, -59.6f, 5f, 14f, 0.4f);
            pen.Paint(wall).Box(0f, 11.2f, -59.6f, 19f, 5.8f, 0.4f).Paint(Pen.Shade(wall, 0.7f)).Box(0f, 7f, -84.6f, 28.4f, 14f, 0.8f);
            Vector3 P(float a, float r, float z) => new Vector3(Mathf.Cos(a) * r, 6.4f + Mathf.Sin(a) * r, z);
            pen.Paint(C(0x565E6A)).Tube(new Vector3(0f, 6.4f, -84.2f), new Vector3(0f, 6.4f, -83.2f), 6.1f, 5.7f, 48).Paint(C(0x39404B)).Tube(new Vector3(0f, 6.4f, -83.2f), new Vector3(0f, 6.4f, -82.9f), 4.9f, 4.7f, 48);
            for (int i = 0; i < 18; i++) { float a = i / 18f * 6.2832f; pen.Paint(C(0x8A929E)).Tube(P(a, 5.35f, -83.3f), P(a, 5.35f, -82.85f), 0.24f, 0.2f, 8); }
            // One lamp for each of the nine. All of them have to say yes, and they never have
            for (int i = 0; i < 9; i++) { float a = i / 9f * 6.2832f + 1.5708f; pen.Paint(Dark).Tube(P(a, 6.7f, -84.2f), P(a, 6.7f, -83.7f), 0.5f, 0.46f, 12).Shine(Nine[i].colour).Dome(P(a, 6.7f, -83.65f), new Vector3(0.3f, 0.3f, 0.16f), -1f, 1f, 10, 6); }
            for (int i = 0; i < 5; i++) { float a = i / 5f * 6.2832f + 0.3f; pen.Paint(C(0x8A929E)).Tube(P(a, 0.6f, -82.6f), P(a, 3.1f, -82.6f), 0.16f, 0.12f, 8); }
            pen.Paint(C(0x9AA2AE)).Tube(new Vector3(0f, 6.4f, -82.9f), new Vector3(0f, 6.4f, -82.4f), 0.8f, 0.7f, 18);
            Sign(pen, "4", new Vector3(0f, 6.4f, -82.3f), 4.4f, C(0xFFD24A));
            Sign(pen, "BULKHEAD 4", new Vector3(0f, 12.9f, -84.1f), 0.9f, C(0xFFD24A));
            // Yellow and black before it, and what people have left there
            for (int i = 0; i < 14; i++) pen.Paint(i % 2 == 0 ? C(0xD8A820) : C(0x14141A)).Box(-9.1f + i * 1.4f, 0.02f, -80.4f, 1.4f, 0.05f, 0.9f);
            for (int i = 0; i < 26; i++) { float x = pen.Next(-7f, 7f), z = pen.Next(-82.2f, -81.2f), h = pen.Next(0.12f, 0.4f); pen.Paint(C(0xEDE4D0)).Tube(new Vector3(x, 0f, z), new Vector3(x, h, z), 0.05f, 0.045f, 6).Shine(Warm).Dome(new Vector3(x, h + 0.06f, z), new Vector3(0.03f, 0.07f, 0.03f), -1f, 1f, 6, 4); }
            Solid(pen, 0f, -83f, 16f, 3.4f);
        }
    }
}
