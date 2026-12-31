using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Xonexi Station, in a small galaxy beside our own, and what the Catharsis have built at the edge of it: the deck on which the wanderer wakes up, the corridor
    /// that leads away from it, the round chamber at its end, and ten floors behind the membrane there. For the game all of it are floors like those of Cavern.cs.
    /// What Javek, Tyrotaronus and the voice in the corridor say, and their recordings, are the browser game's; Taravesh and Tajiri Juko are new. What happens there
    /// is in SpaceXonexi.cs, and the last fight in SpaceDuo.cs.
    /// </summary>
    public static class Outpost
    {
        public const string Name = "Xonexi Station", Place = "The Xonexi Galaxy", Den = "The Catharsis outpost";
        /// <summary>The deck of the station, and then the floors, of which the tenth is the heart of it.</summary>
        public const int Dock = Gaol.Floor + 10, Floors = 10, First = Dock + 1, Heart = Dock + Floors;
        public static int Depth(int floor) => floor - Dock;
        /// <summary>What becomes of the outpost: 0 while that is open, 1 if it is destroyed, 2 if the player keeps it. Set before the deck is put up.</summary>
        public static int Fate_;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Fate_ = 0;

        // ------------------------------------------------------------ the floors

        /// <summary>The user has said what level the two at the end are. Everything before them is a little below that.</summary>
        public const int Level = 27;
        public static int LevelOf(int floor) => Mathf.Clamp(17 + Depth(floor), 18, 26);
        public static float Tough(int floor) => 1.8f + 0.12f * Depth(floor);
        public static float Fierce(int floor) => 1.45f + 0.06f * Depth(floor);

        static Color C(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
        static Olympus.Storey S(string name, string warden, int rock, int floor, int vein, int lamp, int growth, float heat, float pools, float pillars, float glass, float gloss, float light, params string[] lives) => new Olympus.Storey
        {
            name = name, warden = warden, rock = C(rock), floor = C(floor), vein = C(vein), lamp = C(lamp), dark = C(0x0B0306), growth = C(growth), heat = heat, pools = pools, pillars = pillars, glass = glass, gloss = gloss, light = light, lives = lives
        };
        /// <summary>From what is left of the station down to where there is nothing but them.</summary>
        static readonly Olympus.Storey[] All =
        {
            S("The Membrane", "Keeper of the Membrane", 0x4A4048, 0x3E383E, 0xFF4A3A, 0xFFB090, 0x7A2230, 0.10f, 0.0f, 0.5f, 0.4f, 0.35f, 1.05f, "thrall.runner"),
            S("The Swallowed Halls", "Keeper of the Halls", 0x46383E, 0x3C3236, 0xFF3E34, 0xFFA07E, 0x8A2030, 0.20f, 0.2f, 0.6f, 0.6f, 0.35f, 1.0f, "thrall.runner", "thrall.stalker"),
            S("The Nursery", "The First Grown", 0x54303A, 0x482A32, 0xFF5A40, 0xFFB48A, 0xB03040, 0.30f, 0.4f, 0.3f, 1.0f, 0.55f, 1.05f, "thrall.runner", "thrall.wing"),
            S("The Red Marrow", "Keeper of the Marrow", 0x5E2A30, 0x4E262A, 0xFF4630, 0xFF9A72, 0x9A2434, 0.45f, 0.5f, 0.7f, 0.4f, 0.45f, 1.0f, "thrall.stalker", "thrall.runner"),
            S("The Listening Rooms", "The One That Hears", 0x3E2C44, 0x382A3E, 0xB04CFF, 0xD0A0FF, 0x6A3090, 0.30f, 0.2f, 0.9f, 0.8f, 0.8f, 1.05f, "thrall.stalker", "thrall.wing"),
            S("The Long Throat", "Keeper of the Throat", 0x5A262C, 0x4A2428, 0xFF3A2A, 0xFFA480, 0x8A1E2C, 0.55f, 0.3f, 0.5f, 0.5f, 0.5f, 0.95f, "thrall.brute", "thrall.runner"),
            S("The Choir", "Voice of the Choir", 0x442A48, 0x3A2840, 0xC050FF, 0xE0A8FF, 0x7A34A0, 0.35f, 0.2f, 1.0f, 1.0f, 0.9f, 1.05f, "thrall.stalker", "thrall.wing", "thrall.crawler"),
            S("The Furnace of Shells", "Keeper of the Shells", 0x4E2A26, 0x44282A, 0xFF6A2A, 0xFFB070, 0x9A3020, 0.95f, 0.9f, 0.5f, 0.2f, 0.3f, 1.05f, "thrall.crawler", "thrall.brute"),
            S("The Last Door", "Warden of the Outpost", 0x3A1E26, 0x341E24, 0xFF2A36, 0xFF9088, 0x8A1428, 0.60f, 0.5f, 0.9f, 0.7f, 0.7f, 1.0f, "thrall.brute", "thrall.stalker", "thrall.wing", "thrall.crawler"),
            S("The Heart of the Outpost", "Taravesh and the Exalted One", 0x3E1C24, 0x38202A, 0xFF2A3A, 0xFF9A84, 0x7A1424, 0.75f, 0f, 0f, 0f, 0.5f, 1.1f, "thrall.runner")
        };
        static readonly Olympus.Storey Deck_ = S("The Main Hangar", "", 0x23262E, 0x1C1E25, 0xFF3424, 0xFFB07A, 0x5A1018, 0f, 0f, 0f, 0f, 0.5f, 0.8f, "thrall.runner");
        public static Olympus.Storey Of(int floor) => floor <= Dock ? Deck_ : All[Mathf.Clamp(Depth(floor), 1, All.Length) - 1];
        /// <summary>How many of the Catharsis themselves, in their shells, walk their rounds on a floor.</summary>
        public static int Shells(int floor) => Depth(floor) switch { 3 => 1, 5 => 2, 6 => 1, 7 => 2, 8 => 2, 9 => 3, _ => 0 };

        // ------------------------------------------------------------ the deck: a round hangar, a corridor to the north, and the chamber at its end

        public const float Wide = 42f, High = 26f, Half = 5f, Tall = 7.2f, From = 82f, To = 146f, Round = 15.5f, Dome = 13f;
        public static readonly Vector3 Middle = new Vector3(0f, 0f, 42f), Nest = new Vector3(0f, 0f, 160f), Membrane = new Vector3(0f, 0f, 174.2f);
        /// <summary>Where they wake up, where he stands, and where her ship is.</summary>
        public static readonly Vector3 Pallet = new Vector3(8.4f, 0f, 33f), His = new Vector3(10.1f, 0f, 34.6f), Berth = new Vector3(-18f, 0f, 45f), Ramp = new Vector3(-6.4f, 0f, 34f);
        public const float BerthTurn = 24f;
        static readonly (float x, float z, float wide)[] Boxes =
        {
            (22f, 26f, 1.5f), (24.6f, 28.4f, 1.2f), (27f, 52f, 1.7f), (13f, 64f, 1.4f), (15.4f, 66.4f, 1.1f), (-9f, 69f, 1.6f), (30.5f, 40f, 1.3f), (6.6f, 13f, 1.5f), (-24f, 18f, 1.6f), (-27.4f, 20.4f, 1.2f), (9.2f, 11.4f, 1.0f)
        };
        const int Columns = 8;
        static Vector3 Column(int i) { float a = (i + 0.5f) / Columns * Mathf.PI * 2f; return Middle + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 34f; }
        static readonly (float x, float z, float wide, float high)[] Growth =
        {
            (-9.5f, 152f, 1.0f, 5f), (9.8f, 154f, 1.1f, 6.4f), (-11.6f, 161f, 1.2f, 8f), (11.4f, 163f, 1.0f, 5.6f), (-9.4f, 168.6f, 1.1f, 7f), (9.0f, 169.4f, 1.2f, 7.6f), (-5.4f, 171.8f, 0.8f, 4.6f), (5.6f, 172f, 0.8f, 5f)
        };

        /// <summary>The nearest place where somebody that wide has room.</summary>
        public static Vector3 Inside(Vector3 p, float wide)
        {
            foreach (var (x, z, w) in Boxes) Off(ref p, x, z, w + wide);
            for (int i = 0; i < Columns; i++) { var c = Column(i); Off(ref p, c.x, c.z, 1.7f + wide); }
            foreach (var (x, z, w, _) in Growth) Off(ref p, x, z, w + wide);
            // Under a ship one can walk. Its legs, and what she lies on, are in the way
            foreach (var leg in new[] { new Vector3(0f, 0f, 9f), new Vector3(-3.6f, 0f, -5f), new Vector3(3.6f, 0f, -5f) }) { var at = Berth + Quaternion.Euler(0f, BerthTurn, 0f) * leg; Off(ref p, at.x, at.z, 0.6f + wide); }
            // Into whichever of the three is nearest
            var a = Within(p, Middle, Wide - 2.6f - wide);
            var b = new Vector3(Mathf.Clamp(p.x, wide + 0.45f - Half, Half - 0.45f - wide), 0f, Mathf.Clamp(p.z, From - 4f, To + 3f));
            var c2 = Within(p, Nest, Round - 0.6f - wide);
            var best = a;
            foreach (var q in new[] { b, c2 }) if ((q - p).sqrMagnitude < (best - p).sqrMagnitude) best = q;
            return new Vector3(best.x, 0f, best.z);
        }
        static void Off(ref Vector3 p, float x, float z, float close)
        {
            float dx = p.x - x, dz = p.z - z, d2 = dx * dx + dz * dz;
            if (d2 >= close * close) return;
            float d = Mathf.Sqrt(Mathf.Max(d2, 1e-6f));
            p.x = x + dx / d * close; p.z = z + dz / d * close;
        }
        static Vector3 Within(Vector3 p, Vector3 middle, float r)
        {
            var off = new Vector2(p.x - middle.x, p.z - middle.z);
            if (off.magnitude > r) off = off.normalized * r;
            return new Vector3(middle.x + off.x, 0f, middle.z + off.y);
        }
        public static float Roof(float x, float z) => z > From - 1f && z < To && Mathf.Abs(x) < Half + 1f ? Tall : z >= To ? Dome : High;
        /// <summary>Whether something is there that a camera cannot be in.</summary>
        public static bool Full(Vector3 p)
        {
            if (p.y < 0.15f || p.y > Roof(p.x, p.z) - 0.4f) return true;
            foreach (var (x, z, w) in Boxes) if (p.y < w * 1.7f && Mathf.Abs(p.x - x) < w && Mathf.Abs(p.z - z) < w) return true;
            for (int i = 0; i < Columns; i++) { var c = Column(i); if (Mathf.Abs(p.x - c.x) < 1.5f && Mathf.Abs(p.z - c.z) < 1.5f) return true; }
            bool hall = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(Middle.x, Middle.z)) < Wide - 2.2f, way = Mathf.Abs(p.x) < Half - 0.2f && p.z > From - 5f && p.z < To + 4f, nest = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(Nest.x, Nest.z)) < Round - 0.8f;
            return !hall && !way && !nest;
        }
        public static bool Sees(Vector3 a, Vector3 b)
        {
            for (int i = 1; i < 24; i++) { var p = Vector3.Lerp(a, b, i / 24f); p.y = 1.5f; if (Full(p)) return false; }
            return true;
        }
        /// <summary>From one of the three into another one goes through the middle of its door.</summary>
        public static Vector3 Toward(Vector3 from, Vector3 to)
        {
            int Part(Vector3 p) => p.z < From - 1f ? 0 : p.z < To ? 1 : 2;
            int a = Part(from), b = Part(to);
            if (a == b || Sees(from, to)) return to;
            return b > a ? a == 0 ? new Vector3(0f, 0f, From + 2f) : new Vector3(0f, 0f, To + 2f) : a == 2 ? new Vector3(0f, 0f, To - 2f) : new Vector3(0f, 0f, From - 3f);
        }

        public static void Lights(List<Cavern.Glow> glows)
        {
            Color red = new Color(1f, 0.22f, 0.15f), amber = new Color(1f, 0.70f, 0.46f), flesh = Fate_ == 1 ? new Color(0.30f, 0.36f, 0.48f) : new Color(1f, 0.20f, 0.16f);
            for (int i = 0; i < 8; i++) { float a = i / 8f * Mathf.PI * 2f; glows.Add(new Cavern.Glow { at = Middle + new Vector3(Mathf.Sin(a) * 25f, 9f, Mathf.Cos(a) * 25f), colour = i % 2 == 0 ? amber : red, bright = i % 2 == 0 ? 8.5f : 5.5f, reach = 38f }); }
            glows.Add(new Cavern.Glow { at = Middle + new Vector3(0f, 16f, 0f), colour = red, bright = 8f, reach = 52f });
            glows.Add(new Cavern.Glow { at = Pallet + new Vector3(-0.6f, 3.4f, 1.4f), colour = amber, bright = 4.6f, reach = 14f });
            glows.Add(new Cavern.Glow { at = Ramp + new Vector3(0f, 3.4f, 0f), colour = new Color(0.74f, 0.86f, 1f), bright = 5.5f, reach = 20f });
            for (int i = 0; i < 7; i++) glows.Add(new Cavern.Glow { at = new Vector3(0f, Tall - 1.2f, From + 5f + i * 9.4f), colour = i % 2 == 0 ? amber : red, bright = i % 2 == 0 ? 4.4f : 3.4f, reach = 15f });
            glows.Add(new Cavern.Glow { at = Nest + new Vector3(0f, 6.4f, 0f), colour = flesh, bright = Fate_ == 1 ? 3.4f : 8.5f, reach = 30f });
            glows.Add(new Cavern.Glow { at = Membrane + new Vector3(0f, 3.4f, -2.2f), colour = flesh, bright = Fate_ == 1 ? 0.6f : 3.6f, reach = 15f });
        }

        public static void Draw(Pen pen)
        {
            Color steel = C(0x3A3E48), black = C(0x1A1C22), plate = C(0x2C2F38), stripe = C(0x8A6420), flesh = C(0x5A1420), bone = C(0x7A4A48);
            Color red = new Color(1f, 0.18f, 0.12f), amber = new Color(1f, 0.62f, 0.30f), alive = Fate_ == 1 ? new Color(0.10f, 0.11f, 0.13f) : new Color(1f, 0.22f, 0.16f);
            // The deck, plate by plate
            for (int x = -11; x < 11; x++)
                for (int z = -11; z < 11; z++)
                {
                    var at = Middle + new Vector3(x * 4f + 2f, -0.10f, z * 4f + 2f);
                    if (new Vector2(at.x - Middle.x, at.z - Middle.z).magnitude > Wide + 1.6f) continue;
                    pen.Paint(Pen.Shade(plate, pen.Next(0.80f, 1.10f))).Box(at, new Vector3(3.94f, 0.2f, 3.94f), 0.99f);
                }
            pen.Paint(C(0x08090B)).Box(Middle + new Vector3(0f, -0.32f, 0f), new Vector3(Wide * 2f + 4f, 0.2f, Wide * 2f + 4f));
            // The pad on which their ship stands, with stripes round it
            pen.Paint(stripe).Ring(Berth + new Vector3(0f, 0.02f, 0f), 15.2f, 15.9f, 0.02f, 48).Shine(Pen.Shade(amber, 0.6f)).Ring(Berth + new Vector3(0f, 0.025f, 0f), 16.2f, 16.3f, 0.02f, 48);
            // The hull all round, in panels with ribs between them, and one long window onto the stars to the east
            const int Panels = 40;
            for (int i = 0; i < Panels; i++)
            {
                float a = (i + 0.5f) / Panels * Mathf.PI * 2f;
                Vector3 out_ = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)), side = new Vector3(out_.z, 0f, -out_.x), at = Middle + out_ * Wide;
                float wide = 2f * Wide * Mathf.Tan(Mathf.PI / Panels);
                bool door = Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 0f)) < 7f, window = Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 90f)) < 41f;
                var had = pen.Frame;
                pen.Within(at, side, Vector3.up, -out_);
                if (door) pen.Paint(plate).Box(0f, (High + Tall) * 0.5f, 0f, wide + 0.1f, High - Tall, 0.9f);
                else if (window)
                {
                    pen.Paint(Pen.Shade(plate, pen.Next(0.85f, 1.05f))).Box(0f, 1.7f, 0f, wide + 0.1f, 3.4f, 0.9f).Box(0f, 17.5f, 0f, wide + 0.1f, 17f, 0.9f).Paint(C(0x020308)).Box(0f, 6.2f, -0.5f, wide + 0.2f, 5.8f, 0.1f);
                    for (int k = 0; k < 16; k++) { float s = pen.Next(0.025f, 0.075f); pen.Shine(Pen.Shade(pen.Next() < 0.2f ? new Color(1f, 0.82f, 0.66f) : new Color(0.80f, 0.86f, 1f), pen.Next(0.35f, 1f))).Box(new Vector3(pen.Next(-wide, wide) * 0.5f, pen.Next(3.7f, 8.8f), -0.42f), new Vector3(s, s, 0.02f)); }
                    pen.Paint(black).Box(0f, 6.2f, 0.15f, 0.16f, 5.6f, 0.3f).Box(0f, 3.45f, 0.3f, wide + 0.1f, 0.25f, 0.6f).Box(0f, 8.95f, 0.3f, wide + 0.1f, 0.25f, 0.6f);
                }
                else for (int k = 0; k < 4; k++) pen.Paint(Pen.Shade(plate, pen.Next(0.80f, 1.08f))).Box(0f, High * (k + 0.5f) / 4f, 0f, wide + 0.1f, High / 4f - 0.08f, 0.9f);
                pen.Frame = had;
                // A rib, with lights up the front of it
                float b = i / (float)Panels * Mathf.PI * 2f;
                if (Mathf.Abs(Mathf.DeltaAngle(b * Mathf.Rad2Deg, 0f)) < 5f) continue;
                out_ = new Vector3(Mathf.Sin(b), 0f, Mathf.Cos(b)); side = new Vector3(out_.z, 0f, -out_.x);
                pen.Within(Middle + out_ * (Wide - 0.7f), side, Vector3.up, -out_);
                if (i % 2 == 0) { pen.Paint(black).Box(0f, High * 0.5f, 0f, 0.9f, High, 1.2f, 0.9f); for (int k = 0; k < 3; k++) if (!(Mathf.Abs(Mathf.DeltaAngle(b * Mathf.Rad2Deg, 90f)) < 41f && k == 1)) pen.Shine(Pen.Shade(k == 0 ? red : amber, 0.8f)).Box(0f, 2.6f + k * 5.4f, 0.62f, 0.34f, 0.12f, 0.04f); }
                pen.Frame = had;
            }
            // Overhead: a black lattice, and a great ring that hangs from it with the reactor in the middle
            pen.Paint(C(0x14161B)).Tube(Middle + new Vector3(0f, High, 0f), Middle + new Vector3(0f, High + 0.4f, 0f), Wide + 1f, Wide + 1f, 40);
            for (int i = 0; i < 8; i++) { float a = i / 8f * Mathf.PI * 2f; var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); pen.Paint(steel).Tube(Middle + way * 13f + Vector3.up * (High - 2.4f), Middle + way * (Wide - 1f) + Vector3.up * (High - 1.6f), 0.35f, 0.35f, 6); }
            pen.Paint(steel).Ring(Middle + new Vector3(0f, High - 5f, 0f), 12.2f, 14f, 1.3f, 40).Shine(Pen.Shade(red, 0.75f)).Ring(Middle + new Vector3(0f, High - 5.7f, 0f), 12.9f, 13.3f, 0.06f, 40);
            pen.Paint(black).Tube(Middle + new Vector3(0f, High - 9f, 0f), Middle + new Vector3(0f, High, 0f), 2.6f, 4.2f, 14).Shine(red).Dome(Middle + new Vector3(0f, High - 9.1f, 0f), new Vector3(1.5f, 1.1f, 1.5f), -1f, 0.2f, 14, 5);
            for (int i = 0; i < Columns; i++)
            {
                var c = Column(i);
                pen.Paint(black).Box(c + Vector3.up * High * 0.5f, new Vector3(2.4f, High, 2.4f)).Paint(steel).Box(c + Vector3.up * 0.4f, new Vector3(3.0f, 0.8f, 3.0f), 0.9f);
                foreach (float y in new[] { 4.2f, 11f, 18f }) pen.Shine(Pen.Shade(red, 0.8f)).Box(c + Vector3.up * y, new Vector3(2.46f, 0.16f, 2.46f));
            }
            foreach (var (x, z, w) in Boxes)
            {
                pen.Paint(Pen.Shade(steel, pen.Next(0.6f, 1f))).Box(new Vector3(x, w * 0.8f, z), new Vector3(w * 1.7f, w * 1.6f, w * 1.7f), 0.98f).Paint(black).Box(new Vector3(x, w * 0.8f, z), new Vector3(w * 1.76f, 0.14f, w * 1.76f)).Paint(stripe).Box(new Vector3(x, w * 1.61f, z), new Vector3(w * 1.2f, 0.03f, 0.2f));
            }
            // What he has laid them on: a pallet with a folded cloak
            pen.Paint(steel).Box(Pallet + new Vector3(0f, 0.16f, 0f), new Vector3(1.25f, 0.32f, 2.5f), 0.97f).Paint(C(0x3A3550)).Box(Pallet + new Vector3(0f, 0.37f, 0f), new Vector3(1.05f, 0.10f, 2.3f), 0.94f).Box(Pallet + new Vector3(0f, 0.47f, -0.95f), new Vector3(0.7f, 0.14f, 0.36f), 0.9f);

            // The door, and the corridor beyond it. Something grows on its walls, and more of it the further one goes
            foreach (int s in new[] { -1, 1 }) pen.Paint(stripe).Box(new Vector3(s * (Half + 0.55f), Tall * 0.5f, From), new Vector3(0.9f, Tall, 1.3f)).Shine(red).Box(new Vector3(s * (Half + 0.12f), Tall * 0.5f, From - 0.68f), new Vector3(0.08f, Tall - 0.8f, 0.05f));
            for (float z = From - 1f; z < To + 1.4f; z += 3f)
            {
                float u = Mathf.InverseLerp(From + 14f, To, z);
                for (int x = 0; x < 3; x++) pen.Paint(Pen.Shade(Color.Lerp(plate, flesh, u * 0.5f), pen.Next(0.8f, 1.08f))).Box(new Vector3((x - 1) * Half * 0.70f, -0.09f, z + 1.5f), new Vector3(Half * 0.695f, 0.2f, 2.95f), 0.99f);
                foreach (int s in new[] { -1, 1 })
                {
                    for (int k = 0; k < 2; k++) pen.Paint(Pen.Shade(Color.Lerp(plate, flesh, u * 0.45f), pen.Next(0.78f, 1.05f))).Box(new Vector3(s * (Half + 0.25f), Tall * (k + 0.5f) * 0.5f, z + 1.5f), new Vector3(0.5f, Tall * 0.5f - 0.06f, 2.95f));
                    pen.Paint(black).Box(new Vector3(s * (Half - 0.12f), Tall * 0.5f, z), new Vector3(0.6f, Tall, 0.4f), 0.92f);
                    int lumps = Mathf.RoundToInt(u * 5f);
                    for (int k = 0; k < lumps; k++) { float r = pen.Next(0.25f, 0.62f) * (0.6f + 0.6f * u); pen.Paint(Pen.Shade(flesh, pen.Next(0.7f, 1.25f))).Boulder(new Vector3(s * (Half - 0.10f), pen.Next(0f, Tall - 0.8f), z + pen.Next(0f, 3f)), new Vector3(r, r * 2.1f, r * 1.7f), 0.18f); }
                    if (u > 0.35f && pen.Next() < u * 0.7f) pen.Shine(Pen.Shade(alive, 0.7f)).Dome(new Vector3(s * (Half - 0.28f), pen.Next(0.8f, 3.4f), z + 1.4f), Vector3.one * pen.Next(0.09f, 0.20f), -1f, 1f, 8, 5);
                }
                pen.Paint(Pen.Shade(plate, 0.7f)).Box(new Vector3(0f, Tall + 0.2f, z + 1.5f), new Vector3(Half * 2f + 1f, 0.4f, 3f));
                if (((int)((z - From) / 3f)) % 3 == 0) pen.Shine(Pen.Shade((int)((z - From) / 9f) % 2 == 0 ? amber : red, 0.85f)).Box(new Vector3(0f, Tall - 0.12f, z + 0.2f), new Vector3(Half * 1.3f, 0.08f, 0.16f));
            }

            // The chamber they have made theirs
            const int Sides = 26;
            for (int i = 0; i < Sides; i++)
            {
                float a = (i + 0.5f) / Sides * Mathf.PI * 2f, wide = 2f * Round * Mathf.Tan(Mathf.PI / Sides) + 0.2f;
                var out_ = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 180f)) < 18f) { pen.Paint(flesh).Box(Nest + out_ * Round + Vector3.up * (Tall + Dome) * 0.5f, new Vector3(wide, Dome - Tall, 0.8f)); continue; }
                var had = pen.Frame;
                pen.Within(Nest + out_ * Round, new Vector3(out_.z, 0f, -out_.x), Vector3.up, -out_);
                for (int k = 0; k < 4; k++) pen.Paint(Pen.Shade(Color.Lerp(plate, flesh, 0.35f + 0.18f * k), pen.Next(0.75f, 1.1f))).Box(0f, Dome * (k + 0.5f) / 4f, 0.12f * k, wide, Dome / 4f + 0.04f, 0.9f);
                if (i % 2 == 0) pen.Paint(Pen.Shade(bone, 0.7f)).Tube(new Vector3(0f, 0f, 0.7f), new Vector3(0f, Dome * 0.62f, 0.9f), 0.42f, 0.20f, 7).Tube(new Vector3(0f, Dome * 0.62f, 0.9f), new Vector3(0f, Dome - 0.4f, 5.2f), 0.20f, 0.10f, 7);
                pen.Frame = had;
            }
            pen.Paint(Pen.Shade(flesh, 0.5f)).Tube(Nest + new Vector3(0f, -0.4f, 0f), Nest + new Vector3(0f, 0f, 0f), Round + 0.4f, Round + 0.4f, 30).Tube(Nest + new Vector3(0f, Dome, 0f), Nest + new Vector3(0f, Dome + 0.4f, 0f), Round + 0.8f, Round + 0.8f, 30);
            for (int i = 0; i < 26; i++) { float a = pen.Next() * 6.283f, r = pen.Next(2f, Round - 1.6f), w = pen.Next(0.5f, 1.5f); pen.Paint(Pen.Shade(flesh, pen.Next(0.55f, 0.95f))).Boulder(Nest + new Vector3(Mathf.Sin(a) * r, -0.05f, Mathf.Cos(a) * r), new Vector3(w * 1.6f, 0.16f, w * 1.3f), 0.2f); }
            foreach (var (x, z, w, high) in Growth)
            {
                pen.Paint(Pen.Shade(flesh, pen.Next(0.8f, 1.2f))).Crystal(new Vector3(x, -0.2f, z), new Vector3((0f - x) * 0.018f, 1f, 0.02f), w * 0.62f, high * (Fate_ == 1 ? 0.45f : 1f)).Crystal(new Vector3(x + 0.5f, -0.2f, z + 0.3f), new Vector3((0f - x) * 0.05f, 1f, 0.2f), w * 0.34f, high * 0.5f);
                if (Fate_ == 1) continue;
                pen.Shine(Pen.Shade(alive, 0.8f)).Dome(new Vector3(x * 0.80f, 0.42f, z - 0.4f), new Vector3(0.36f, 0.50f, 0.36f), -1f, 1f, 10, 6);
            }
            // The membrane where the far wall was. Torn, there is nothing behind it but rubble
            foreach (int s in new[] { -1, 1 }) pen.Paint(Pen.Shade(bone, 0.8f)).Tube(Membrane + new Vector3(s * 3.3f, -0.1f, 0f), Membrane + new Vector3(s * 2.8f, 4.6f, 0.2f), 0.5f, 0.32f, 8).Tube(Membrane + new Vector3(s * 2.8f, 4.6f, 0.2f), Membrane + new Vector3(0f, 6.6f, 0.2f), 0.32f, 0.26f, 8);
            if (Fate_ == 1) { for (int i = 0; i < 24; i++) pen.Paint(Pen.Shade(Color.Lerp(flesh, black, 0.6f), pen.Next(0.6f, 1.1f))).Boulder(Membrane + new Vector3(pen.Next(-2.9f, 2.9f), pen.Next(0f, 4.4f), pen.Next(-0.6f, 0.5f)), Vector3.one * pen.Next(0.8f, 2.0f), 0.3f); return; }
            pen.Shine(Fate_ == 2 ? new Color(0.34f, 0.19f, 0.05f) : new Color(0.42f, 0.05f, 0.07f)).Box(Membrane + new Vector3(0f, 2.7f, 0.25f), new Vector3(5.9f, 5.6f, 0.04f), 0.8f);
            for (int i = 0; i < 9; i++) { float a = i / 9f * Mathf.PI * 2f; pen.Shine(Pen.Shade(alive, 0.75f)).Tube(Membrane + new Vector3(Mathf.Sin(a) * 0.4f, 2.8f + Mathf.Cos(a) * 0.4f, 0.18f), Membrane + new Vector3(Mathf.Sin(a) * 2.7f, 2.8f + Mathf.Cos(a) * 2.6f, 0.2f), 0.07f, 0.02f, 5); }
        }

        /// <summary>What the outpost grows around: a heart as high as a house, on the place of the throne.</summary>
        public static void Beats(Pen made, Color vein)
        {
            var s = Cavern.Seat;
            Color flesh = C(0x6A1826), dark = C(0x2C0E16), bone = C(0x7E4E4A);
            made.Paint(dark).Tube(s + new Vector3(0f, -0.3f, 1.4f), s + new Vector3(0f, 0.05f, 1.4f), 5.6f, 5.0f, 12);
            for (int i = 0; i < 11; i++)
            {
                float a = i / 11f * Mathf.PI * 2f;
                Vector3 way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)), foot = s + new Vector3(0f, 0f, 1.6f) + way * made.Next(3.4f, 4.8f);
                made.Paint(Pen.Shade(i % 3 == 0 ? bone : flesh, made.Next(0.6f, 1.0f))).Tube(foot, s + new Vector3(0f, 2.2f, 1.6f) + way * 1.7f, 0.5f, 0.32f, 7).Tube(s + new Vector3(0f, 6.2f, 1.6f) + way * 1.4f, s + new Vector3(0f, 12.5f, 1.6f) + way * made.Next(2.6f, 5.4f), 0.32f, 0.18f, 7);
            }
            made.Paint(flesh).Dome(s + new Vector3(0f, 4.3f, 1.6f), new Vector3(2.5f, 3.0f, 2.2f), -1f, 1f, 20, 12);
            // Veins over the skin of it, from below up to where it hangs
            Vector3 Skin(float round, float up) { float u = up * Mathf.Deg2Rad, a = round * Mathf.Deg2Rad; return s + new Vector3(0f, 4.3f, 1.6f) + new Vector3(Mathf.Sin(a) * Mathf.Cos(u) * 2.52f, Mathf.Sin(u) * 3.03f, Mathf.Cos(a) * Mathf.Cos(u) * 2.22f); }
            for (int i = 0; i < 9; i++)
            {
                float round = i * 40f, wide = 0.11f;
                for (float up = -62f; up < 66f; up += 16f)
                {
                    float next = round + made.Next(-15f, 15f);
                    made.Shine(Pen.Shade(vein, 0.62f)).Tube(Skin(round, up), Skin(next, up + 16f), wide, wide * 0.9f, 5);
                    if (made.Next() < 0.4f) made.Tube(Skin(next, up + 16f), Skin(next + made.Next(-24f, 24f), up + 26f), wide * 0.6f, 0.01f, 4);
                    round = next; wide *= 0.9f;
                }
            }
        }

        // ------------------------------------------------------------ what is said

        static Crypt.Line L(string at, string text) => new Crypt.Line { text = text, at = "Xonexi/" + at };
        /// <summary>Javek, when they come round.</summary>
        public static readonly Crypt.Line[] Sorry =
        {
            L("Javek_1", "Easy. Easy. You are safe, wanderer. Sit up slowly. The sedative takes a minute to wear off."),
            L("Javek_2", "My name is Javek. Once I led the Grob Robotic Collective. Now I lead no one, and half the galaxy would like my head on a spike."),
            L("Javek_3", "I am sorry. Truly. Taking you in the night like a thief was not how I wanted us to meet."),
            L("Javek_4", "But Tyrotaronus would never have let you go, and you would never have followed a stranger in a hood. There was no time to be polite."),
            L("Javek_5", "This is Xonexi Station, in the Xonexi Galaxy. The only door between this galaxy and yours."),
            L("Javek_6", "The Catharsis have found it. They have built an outpost at the edge of the station, and they are digging in."),
            L("Javek_7", "If Zark holds Xonexi, he holds the door. Anything that comes through it comes through him."),
            L("Javek_8", "I cannot take that outpost alone. With you, I think we can."),
            L("Javek_9", "Deal with the Catharsis outpost, wanderer. Then I will take you home, and I will answer every question you have. You have my word.")
        };
        /// <summary>The voice in the corridor, and how many metres into it each of them comes.</summary>
        public static readonly Crypt.Line[] Walk =
        {
            L("Walk_1", "Wanderer. You have come far from your stars."), L("Walk_2", "The thief carried you here. We watched him do it."), L("Walk_3", "There is no door on this station you can close against us."),
            L("Walk_4", "Your crew are a galaxy away. Only the thief walks with you."), L("Walk_5", "Walk on, wanderer. We are already waiting."), L("Walk_6", "This door is ours. This galaxy is ours. Come and see.")
        };
        public static readonly float[] WalkAt = { 3f, 14f, 25f, 36f, 47f, 57f };
        /// <summary>Javek again, once it is decided.</summary>
        public static readonly Crypt.Line[] Home =
        {
            L("Home_1", "That\u2019s it, then. The outpost is finished, one way or another."),
            L("Home_2", "We should head back before the Catharsis notice their door has gone quiet."),
            L("Home_3", "I can\u2019t take you home the way I brought you. That route closed behind us."),
            L("Home_4", "There is a second star in this galaxy: the Xonexi\u2013Milky Way Gateway. A portal hangs in orbit there, over a dark gas giant."),
            L("Home_5", "Take your ship there and fly straight through it. It comes out in the Milky Way, over Tamez Prime. Tyrotaronus will be wondering where you went.")
        };

        /// <summary>
        /// Taravesh, at the end of it. New, for this game. The Exalted One beside him does not say a word: the user wants it so, and Taravesh talks for two. He enjoys pain, his own as much as theirs, also as the user wants it. In Chapter III
        /// he was the Warden of the Spire (SpaceHosts.cs): nineteen years at the lamp of Archamus, who never asked for his name.
        /// </summary>
        public static readonly Crypt.Line
            Priest1 = L("Taravesh_1", "Nineteen years I lit the lamp of Archamus, wanderer. I used to hold my hand in the flame, to feel something. Nothing. Not once."),
            Priest2 = L("Taravesh_2", "Lord Zark burned me the very first night. I wept for joy. At last, somebody was listening."),
            /// <summary>Only if they have spoken in Chapter III.</summary>
            PriestKnows = L("Taravesh_22", "We have met, you and I. You stood before my lamp when I still wore white. You saw it coming, and you told nobody."),
            Priest3 = L("Taravesh_3", "You will forgive the Exalted One. He does not play with his victims. I do."),
            Priest4 = L("Taravesh_4", "And the thief is with you. How kind. I will hurt him first, slowly, so that you can listen."),
            PriestSecond = L("Taravesh_5", "Yes! There it is. Do you feel how awake it makes you? Again!"),
            PriestThird = L("Taravesh_6", "More, wanderer! Do not get tired now. I am almost happy!"),
            PriestAlone = L("Taravesh_17", "On your knees already, Exalted One? I am jealous. Get up!"),
            PriestKneels = L("Taravesh_18", "Oh, that was a good one. Finish it, Exalted One. I want to watch."),
            PriestMocks = L("Taravesh_19", "Already? I was enjoying you. Come back, wanderer. Bring the pain with you."),
            PriestEnds = L("Taravesh_20", "It was only a door, wanderer. But this will hurt for weeks. Thank you."),
            PriestLeaves = L("Taravesh_21", "Come to Carax. Lord Zark will make us both suffer for tonight. I can hardly wait.");
        /// <summary>When he begins to pray for the other one, when somebody makes him stop, and in between.</summary>
        public static readonly Crypt.Line[]
            Prayers = { L("Taravesh_7", "Rise, Exalted One. You have not suffered enough!"), L("Taravesh_8", "Give me his wounds, Lord Zark. All of them. I will treasure them!"), L("Taravesh_9", "I say the prayers of Archamus backwards. They cut the tongue. That is how I know they work.") },
            Broken = { L("Taravesh_10", "Ah! You made me lose my place. Harder!"), L("Taravesh_11", "You strike a priest at prayer. Good. Archamus never had the courage.") },
            Sermons =
            {
                L("Taravesh_12", "Pain is the only honest prayer. Let me teach you."), L("Taravesh_13", "Thief! Come closer. Which of your bones are you proudest of?"),
                L("Taravesh_14", "I wore white once. It shows the blood so beautifully."), L("Taravesh_15", "Do not scream yet. We have only just begun."), L("Taravesh_16", "Did that hurt? Describe it to me. Take your time.")
            };

        // ------------------------------------------------------------ and Tyrotaronus, when they are back

        static Erisconos.Line T(int n, string text) => new Erisconos.Line { who = Tamez.Him, text = text, recording = "Tamez/Back_" + n };
        static readonly Erisconos.Line[]
            Good =
            {
                T(1, "Wanderer. You came back. When I woke and found your bed empty, I feared the worst of Javek, and for once I was wrong."), T(2, "He took you to Xonexi, then. To the Catharsis door."),
                T(3, "And you tore it down. I felt it go, even from here: a silence where there used to be a hum."), T(4, "I keep no side, you know this. But I have watched you choose, again and again, and every time you chose the harder, kinder thing."),
                T(5, "Balance is not the same as standing still. Perhaps I have been standing still for too long."), T(6, "I will walk with you, wanderer. Not in front of you, not behind you. Beside you. Let us see this through.")
            },
            Mended =
            {
                T(7, "Wanderer. You came back. When I woke and found your bed empty, I thought Javek had finally lost what was left of his mind."), T(8, "Xonexi. The Catharsis door. And you destroyed it. I felt it go, even from here."),
                T(9, "You have not always chosen well. I have heard about the ones you left behind you."), T(10, "But this time you chose rightly, and that counts for more than you think. The scales are not fixed until the very end."),
                T(11, "I keep no side. But I will keep you company for a while. Someone ought to keep an eye on you.")
            },
            Fourth =
            {
                T(12, "Wanderer. You came back. And you came back with a Catharsis outpost flying your name."), T(13, "You spared James. You spared Croxian. You spared Malia. You found Nyrexia. Every choice, made rightly. I watched every one."),
                T(14, "And then, at the very last door, you looked at the thing that has eaten half this galaxy and thought: I will have that."), T(15, "No, not you, wanderer. I mean you. The one holding the controls. Yes. You."),
                T(16, "You did everything right, and then you did this. Was it the aesthetic? It was the aesthetic, was it not."), T(17, "Forgive me. I keep no side. I will still walk with you. But know that someone saw it, and someone will remember.")
            },
            Kept =
            {
                T(18, "Wanderer. You came back. And you kept the Catharsis outpost for yourself."), T(19, "I felt it hum the whole time you were gone. It is still humming."),
                T(20, "You have done some good on this journey, and some things that were not good. This one, I think, was not."), T(21, "But I keep no side, and the scales are not fixed until the very end."), T(22, "I will walk with you for now. Try to give me a reason to stay.")
            },
            Dark =
            {
                T(23, "So. You came back. And Xonexi Station flies your name now."), T(24, "James. Croxian. Malia. Orion still loose. Nyrexia never asked. And now this: the Catharsis\u2019 own door, in your hands."),
                T(25, "I keep no side, wanderer. That is the only reason I am still speaking to you."), T(26, "Whatever waits for you at the end of all this, you have built it yourself, one choice at a time."), T(27, "I will walk with you. Someone should be there to see how it ends.")
            };
        /// <summary>What he makes of it depends on what they have done with the outpost, and on everything that they have chosen before.</summary>
        public static (Erisconos.Line[] lines, bool watched) Back(StationProgress s)
        {
            bool Well(string what) => s.chosenWell.Contains(what);
            bool Badly(string what) => s.chosenBadly.Contains(what);
            bool right = Well(Fate.James) && Well(Fate.Croxian) && Well(Fate.Malia) && Well(Fate.Nyrexia), wrong = Badly(Fate.James) && Badly(Fate.Croxian) && Badly(Fate.Malia) && !Well(Fate.Orion) && !Well(Fate.Nyrexia);
            if (s.outpost != 2) return (right ? Good : Mended, false);
            return right ? (Fourth, true) : (wrong ? Dark : Kept, false);
        }
    }
}
