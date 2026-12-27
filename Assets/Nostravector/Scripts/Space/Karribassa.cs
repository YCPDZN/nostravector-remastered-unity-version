using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Karribassa, the capital of Janira Prime, where Hak Chompjak waits for the wanderer in Chapter III: the spaceport, an avenue, a canal in a
    /// ring with a bridge over it, and inside it the Hall of Oaths, a dome on a circle of white columns. North is +z, and the ship stands in the
    /// north. Everything up to the city itself can be asked from any thread. Words and recordings are from the browser game.
    /// </summary>
    public static class Karribassa
    {
        public const string Name = "Karribassa", World = "janira";
        public const double Latitude = -37, Longitude = -141;
        const float Radius = 7200f, Flat = 150f, Slope = 80f;
        public const float Level = 9f;
        public static readonly Vector3 Way = Turned(Latitude, Longitude);
        /// <summary>Metres north of the middle: the ship, the middle of the bridge, and the hall. The canal is that far around the hall.</summary>
        public const float Pad = 88f, Bridge = 4f, Hall = -34f, Canal = 38f, Wide = 9f;
        const float Crossing = 3.6f;

        static Vector3 Turned(double latitude, double longitude)
        {
            var d = Terra.Direction(latitude, longitude);
            return new Vector3((float)d.x, (float)d.y, (float)d.z).normalized;
        }

        public static Vector3 At(float north, float east = 0f)
        {
            Vector3 up = Way, n = Vector3.ProjectOnPlane(Vector3.up, up).normalized, e = Vector3.Cross(up, n);
            return (up + n * (north / Radius) + e * (east / Radius)).normalized;
        }

        /// <summary>The ground of Janira Prime, with a level place for the city in it.</summary>
        public static float Raise(Vector3 p, float metres)
        {
            float d = (p - Way).sqrMagnitude;
            const float Edge = (Flat + Slope) / Radius;
            if (d > Edge * Edge) return metres;
            float u = Mathf.Clamp01((Mathf.Sqrt(d) * Radius - Flat) / Slope);
            return Mathf.Lerp(Level, metres, u * u * (3f - 2f * u));
        }

        public static bool Covers(Vector3 p) => (p - Way).magnitude * Radius < Flat + Slope + 60f;

        // ------------------------------------------------------------ what he says

        static Erisconos.Line H(int n, string text) => new Erisconos.Line { who = "hak", text = text, recording = $"Hak/Hak_{n}" };

        /// <summary>Over the comms, wherever they are.</summary>
        public static readonly Erisconos.Line[] Call =
        {
            H(1, "Wanderer. Hak Chompjak. My spies in Hawthorne\u2019s court have stopped sending reports. That only happens when something is about to move."),
            H(2, "His fleets have gathered over Venus. Not a raid: an invasion. He means to take Earth itself and crown it his capital."),
            H(3, "I will not say more on an open channel. Come to Karribassa, on Janira Prime. Janira Proxima is a short jump from Sol. I will be waiting at the spaceport.")
        };

        /// <summary>On the bridge.</summary>
        public static readonly Erisconos.Line[] Meeting =
        {
            H(4, "You came. Good. Few answer when an Emperor calls. Fewer answer quickly."),
            H(5, "You have seen it by now. Earth flies Hawthorne\u2019s crimson, and Darius Ancin has run to Mars with what is left of his Federation."),
            H(6, "And Alexia sends Erisian ships to carve up Sol for her master. My own puppet, turned against me. I will remember that."),
            H(7, "Hawthorne thinks Sol is a prize. It is a trap he has built for himself. Every world he takes is a world he has to hold."),
            H(9, "I offered you an alliance once. The offer stands. Until you take it, take back what he steals, world by world. I will be watching."),
            H(10, "Go. And wanderer: when you face the Imperarch, do not let him talk. That is how he wins.")
        };
        public static readonly Erisconos.Line[] Again = { Meeting[3], Meeting[5] };

        // ------------------------------------------------------------ the city

        static readonly Color Stone = Items.Hex(0x9C90A6), Marble = Items.Hex(0xBDB5C4), Slate = Items.Hex(0x4A3F63), Violet = Items.Hex(0x6B4A96), Moss = Items.Hex(0x3F5F4A), Gold = Items.Hex(0xC29544), Leaf = Items.Hex(0x5C2F86), Paving = Items.Hex(0x6F6680), Dark = Items.Hex(0x2B2538);
        static readonly Color Lamp = new Color(1f, 0.80f, 0.48f), Water = new Color(0.10f, 0.30f, 0.44f), Teal = new Color(0.20f, 0.92f, 0.78f);

        class House { public float x, z, wide, tall, turn; public int kind; }
        static readonly List<House> houses = Plots();

        /// <summary>What nobody can walk through: where, and how wide.</summary>
        public static readonly (Vector2 at, float wide)[] Solids = Round();
        /// <summary>His guards on the bridge first, and then whoever is about in the city.</summary>
        public static readonly (Vector2 at, float turn)[] People =
        {
            (new Vector2(-2.5f, 7.6f), 0f), (new Vector2(2.5f, 7.6f), 0f), (new Vector2(-4.6f, 34f), 70f), (new Vector2(-3.3f, 34.7f), -110f), (new Vector2(5.2f, 47f), -40f), (new Vector2(9.4f, 26f), 150f),
            (new Vector2(-10.6f, 21f), 20f), (new Vector2(-6.0f, 58f), 90f), (new Vector2(12f, 14.5f), 200f), (new Vector2(-15f, 13.5f), 190f)
        };

        static List<House> Plots()
        {
            var all = new List<House>();
            var luck = new Pen().Seed(4242);
            for (int i = 0; i < 1500 && all.Count < 88; i++)
            {
                float a = luck.Next(0f, 6.2832f), r = luck.Next(20f, 146f), x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r, wide = luck.Next(8f, 15f);
                // The avenue, the square at its foot, the canal and the place for ships stay free
                if (Mathf.Abs(x) < 11f + wide * 0.5f && z > -4f || new Vector2(x, z - Hall).magnitude < Canal + Wide + 7f + wide * 0.6f || new Vector2(x, z - Pad).magnitude < 36f + wide * 0.6f) continue;
                if (all.Exists(h => new Vector2(h.x - x, h.z - z).magnitude < (h.wide + wide) * 0.5f + 5f)) continue;
                float far = new Vector2(x, z).magnitude / 146f;
                all.Add(new House { x = x, z = z, wide = wide, tall = luck.Next(9f, 22f) + (luck.Next() < 0.28f ? luck.Next(16f, 40f) : 0f) * (1.2f - far * 0.5f), turn = Mathf.Round(luck.Next(0f, 4f)) * 90f + luck.Next(-7f, 7f), kind = (int)luck.Next(0f, 3.99f) });
            }
            return all;
        }

        static (Vector2, float)[] Round()
        {
            var all = new List<(Vector2, float)> { (new Vector2(0f, Hall), 13.5f) };
            foreach (var h in houses) all.Add((new Vector2(h.x, h.z), h.wide * 0.58f));
            // The kerb of the canal on both sides, but for the bridge
            for (int i = 0; i < 60; i++)
            {
                float a = i * 6f * Mathf.Deg2Rad, x = Mathf.Sin(a) * Canal, z = Hall + Mathf.Cos(a) * Canal;
                if (Mathf.Abs(x) < Crossing + Wide * 0.5f + 0.2f && z > Hall) continue;
                all.Add((new Vector2(x, z), Wide * 0.5f + 0.4f));
            }
            foreach (float s in new[] { -1f, 1f }) for (int i = -3; i <= 3; i++) all.Add((new Vector2(s * 6.8f, 3.4f + i * 1.45f), 1.8f));
            // Its rails
            foreach (float s in new[] { -1f, 1f }) for (int i = 0; i < 9; i++) all.Add((new Vector2(s * (Crossing + 0.9f), Bridge - 6f + i * 1.5f), 0.9f));
            foreach (float s in new[] { -1f, 1f }) for (int i = 0; i < 5; i++) all.Add((new Vector2(s * 8.2f, 22f + i * 9f), 0.8f));
            return all.ToArray();
        }

        public static Transform Build(Transform parent, float radius)
        {
            var root = new GameObject(Name).transform;
            root.SetParent(parent, false);
            var pen = new Pen().Seed(163);
            void Stand(float x, float z, float turn = 0f) => pen.At(new Vector3(x, -(x * x + z * z) / (2f * radius), z), turn);

            // Where the ship stands, and the avenue from there to the bridge
            for (int i = 0; i < 24; i++)
            {
                float a = i / 24f * Mathf.PI * 2f;
                Stand(Mathf.Sin(a) * 21f, Pad + Mathf.Cos(a) * 21f, a * Mathf.Rad2Deg);
                pen.Paint(Marble).Box(0f, 0.12f, 0f, 5.0f, 0.24f, 0.7f).Paint(Gold).Box(0f, 0.25f, 0f, 1.2f, 0.03f, 0.72f);
                if (i % 3 == 0 && Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 180f)) > 20f) pen.Paint(Slate).Tube(new Vector3(0f, 0f, 0f), new Vector3(0f, 1.5f, 0f), 0.24f, 0.16f, 8).Shine(i % 2 == 0 ? Lamp : Teal).Dome(new Vector3(0f, 1.55f, 0f), Vector3.one * 0.25f, -0.4f, 1f, 10, 4);
            }
            for (int i = 0; i < 28; i++)
            {
                float z = Pad - 21.5f - i * 2f;
                if (z < Bridge + 7f) break;
                Stand(0f, z);
                foreach (float x in new[] { -4.2f, -1.4f, 1.4f, 4.2f }) pen.Paint(Pen.Shade(Mathf.Abs(x) > 2f ? Paving : Stone, pen.Next(0.88f, 1.08f))).Box(x, 0.0f, 0f, 2.72f, 0.09f, 1.94f);
                foreach (float s in new[] { -1f, 1f }) pen.Paint(Gold).Box(s * 5.7f, 0.02f, 0f, 0.14f, 0.10f, 1.98f);
            }
            // The square in front of the bridge
            for (int r = 1; r < 6; r++) for (int i = 0; i < 6 + r * 6; i++)
            {
                float a = (i + (r & 1) * 0.5f) / (6 + r * 6) * Mathf.PI * 2f, far = r * 2.5f, x = Mathf.Sin(a) * far, z = 21f + Mathf.Cos(a) * far * 0.8f;
                if (Mathf.Abs(x) < 6f || new Vector2(x, z - Hall).magnitude < Canal + Wide * 0.5f + 1.4f) continue;
                Stand(x, z, a * Mathf.Rad2Deg);
                pen.Paint(Pen.Shade(Paving, pen.Next(0.85f, 1.1f))).Box(0f, 0f, 0f, 2.2f, 0.07f, 2.1f, 0.96f);
            }

            // Lamps and trees along the way
            for (int i = 0; i < 5; i++)
                foreach (float s in new[] { -1f, 1f })
                {
                    Stand(s * 8.2f, 22f + i * 9f);
                    if (i % 2 == 0) Tree(pen, pen.Next(4.6f, 6.4f));
                    else pen.Paint(Marble).Box(0f, 0.25f, 0f, 0.8f, 0.5f, 0.8f, 0.8f).Paint(Slate).Tube(new Vector3(0f, 0.4f, 0f), new Vector3(0f, 4.2f, 0f), 0.10f, 0.07f, 8).Paint(Gold).Ring(new Vector3(0f, 4.3f, 0f), 0.30f, 0.40f, 0.08f, 16).Shine(Lamp).Dome(new Vector3(0f, 4.55f, 0f), Vector3.one * 0.32f, -1f, 1f, 12, 6);
                }

            // The canal: water between two kerbs, all the way round the hall
            const int Round_ = 120;
            Vector3 On(float a, float r, float y) { float x = Mathf.Sin(a) * r, z = Hall + Mathf.Cos(a) * r; return new Vector3(x, y - (x * x + z * z) / (2f * radius), z); }
            pen.At(Vector3.zero);
            for (int i = 0; i < Round_; i++)
            {
                float a = i / (float)Round_ * Mathf.PI * 2f, b = (i + 1f) / Round_ * Mathf.PI * 2f, in_ = Canal - Wide * 0.5f, out_ = Canal + Wide * 0.5f;
                pen.Paint(Pen.Shade(Water, pen.Next(0.85f, 1.2f))).Quad(On(a, in_, 0.10f), On(a, out_, 0.10f), On(b, out_, 0.10f), On(b, in_, 0.10f));
                if (i % 5 == 0) pen.Shine(Pen.Shade(Teal, 0.45f)).Quad(On(a, Canal - 0.6f, 0.13f), On(a, Canal + 0.6f, 0.13f), On(a + 0.018f, Canal + 0.3f, 0.13f), On(a + 0.018f, Canal - 0.3f, 0.13f));
                foreach (var (r, w) in new[] { (in_, -0.45f), (out_, 0.45f) })
                {
                    // Not across the bridge
                    if (Mathf.Abs(Mathf.Sin((a + b) * 0.5f)) * r < Crossing + 0.5f && Mathf.Cos(a) > 0f) continue;
                    Vector3 p = On(a, r, -0.4f), q = On(b, r, -0.4f), s = On(a, r + w, -0.4f), t = On(b, r + w, -0.4f), up = new Vector3(0f, 0.92f, 0f);
                    pen.Paint(Pen.Shade(i % 2 == 0 ? Marble : Stone, pen.Next(0.94f, 1.03f)));
                    if (w < 0f) pen.Block(s, p, q, t, s + up, p + up, q + up, t + up); else pen.Block(p, s, t, q, p + up, s + up, t + up, q + up);
                }
            }
            // The bridge, with rails of white stone and a light on every post
            for (int i = 0; i < 14; i++) { Stand(0f, Bridge - 6.5f + i); pen.Paint(Pen.Shade(i % 2 == 0 ? Marble : Stone, pen.Next(0.95f, 1.03f))).Box(0f, 0.02f, 0f, Crossing * 2f + 1.4f, 0.34f, 0.97f); }
            foreach (float s in new[] { -1f, 1f })
                for (int i = 0; i < 8; i++)
                {
                    float z = Bridge - 6.3f + i * 1.8f;
                    Stand(s * (Crossing + 0.3f), z);
                    pen.Paint(Marble).Box(0f, 0.62f, 0f, 0.34f, 1.05f, 0.34f, 0.85f);
                    if (i < 7) pen.Paint(Marble).Box(0f, 1.02f, 0.9f, 0.24f, 0.13f, 1.8f).Paint(Stone).Box(0f, 0.55f, 0.9f, 0.10f, 0.72f, 1.3f);
                    if (i % 2 == 1) pen.Paint(Gold).Tube(new Vector3(0f, 1.12f, 0f), new Vector3(0f, 1.32f, 0f), 0.13f, 0.09f, 8).Shine(Lamp).Dome(new Vector3(0f, 1.42f, 0f), Vector3.one * 0.17f, -1f, 1f, 10, 5);
                }

            // The Hall of Oaths
            Stand(0f, Hall);
            for (int i = 0; i < 4; i++) pen.Paint(Pen.Shade(i % 2 == 0 ? Marble : Stone, 1f)).Tube(new Vector3(0f, i * 0.30f - 0.2f, 0f), new Vector3(0f, i * 0.30f + 0.12f, 0f), 13.4f - i * 0.7f, 13.4f - i * 0.7f, 48);
            const float Foot = 1.02f, Tall = 11.5f;
            for (int i = 0; i < 20; i++)
            {
                float a = i / 20f * Mathf.PI * 2f;
                var p = new Vector3(Mathf.Sin(a) * 10.2f, Foot, Mathf.Cos(a) * 10.2f);
                pen.Paint(Stone).Tube(p, p + new Vector3(0f, 0.5f, 0f), 0.85f, 0.75f, 12).Paint(Marble).Tube(p + new Vector3(0f, 0.5f, 0f), p + new Vector3(0f, Tall - 0.7f, 0f), 0.62f, 0.52f, 14).Paint(Gold).Tube(p + new Vector3(0f, Tall - 0.7f, 0f), p + new Vector3(0f, Tall, 0f), 0.60f, 0.86f, 12);
            }
            pen.Paint(Marble).Ring(new Vector3(0f, Foot + Tall + 0.7f, 0f), 8.6f, 11.6f, 1.4f, 48).Paint(Gold).Ring(new Vector3(0f, Foot + Tall + 1.5f, 0f), 8.6f, 11.9f, 0.22f, 48);
            pen.Paint(Violet).Dome(new Vector3(0f, Foot + Tall + 1.5f, 0f), new Vector3(10.8f, 9.4f, 10.8f), 0f, 1f, 36, 10);
            for (int i = 0; i < 12; i++)
            {
                // Ribs of gold up to the lantern
                float a = i / 12f * Mathf.PI * 2f;
                Vector3 At_(float h) => new Vector3(Mathf.Sin(a) * 10.95f * Mathf.Sqrt(1f - h * h), Foot + Tall + 1.5f + 9.55f * h, Mathf.Cos(a) * 10.95f * Mathf.Sqrt(1f - h * h));
                for (int k = 0; k < 6; k++) pen.Paint(Gold).Tube(At_(Mathf.Sin(k / 6f * 1.45f)), At_(Mathf.Sin((k + 1) / 6f * 1.45f)), 0.13f, 0.13f, 5, false);
            }
            var top = new Vector3(0f, Foot + Tall + 10.7f, 0f);
            pen.Paint(Marble).Tube(top, top + new Vector3(0f, 0.6f, 0f), 1.7f, 1.5f, 16).Shine(Lamp).Tube(top + new Vector3(0f, 0.6f, 0f), top + new Vector3(0f, 2.1f, 0f), 1.0f, 1.0f, 12).Paint(Gold).Dome(top + new Vector3(0f, 2.1f, 0f), new Vector3(1.6f, 1.5f, 1.6f), 0f, 1f, 16, 5).Tube(top + new Vector3(0f, 3.5f, 0f), top + new Vector3(0f, 7f, 0f), 0.16f, 0.02f, 6);
            // Inside, the fire on which they swear
            pen.Paint(Slate).Tube(new Vector3(0f, Foot, 0f), new Vector3(0f, Foot + 1.1f, 0f), 1.9f, 1.5f, 12).Paint(Gold).Ring(new Vector3(0f, Foot + 1.15f, 0f), 1.2f, 1.7f, 0.16f, 20).Shine(Teal).Crystal(new Vector3(0f, Foot + 1.0f, 0f), Vector3.up, 0.6f, 3.4f);
            for (int i = 0; i < 6; i++) { float a = i * 1.047f; pen.Shine(Pen.Shade(Teal, 0.7f)).Crystal(new Vector3(Mathf.Sin(a) * 0.8f, Foot + 1.0f, Mathf.Cos(a) * 0.8f), new Vector3(Mathf.Sin(a) * 0.4f, 1f, Mathf.Cos(a) * 0.4f), 0.24f, 1.5f); }
            // Gardens between the hall and the water
            for (int i = 0; i < 26; i++)
            {
                float a = (i + 0.5f) / 26f * Mathf.PI * 2f, r = pen.Next(19f, 28f), x = Mathf.Sin(a) * r, z = Hall + Mathf.Cos(a) * r;
                if (Mathf.Abs(x) < 5.5f && z > Hall) continue;
                Stand(x, z);
                if (i % 2 == 0) Tree(pen, pen.Next(3.6f, 6f)); else for (int k = 0; k < 3; k++) pen.Paint(Pen.Shade(k == 1 ? Moss : Leaf, pen.Next(0.8f, 1.2f))).Boulder(new Vector3(pen.Next(-1f, 1f), 0.35f, pen.Next(-1f, 1f)), Vector3.one * pen.Next(0.8f, 1.6f), 0.25f);
            }
            for (int i = 0; i < 9; i++) { Stand(0f, Bridge - 7.5f - i * 1.9f); pen.Paint(Pen.Shade(i % 2 == 0 ? Stone : Marble, pen.Next(0.94f, 1.04f))).Box(0f, 0.01f, 0f, 5.4f, 0.10f, 1.84f); }

            foreach (var h in houses) { Stand(h.x, h.z, h.turn); Raise_(pen, h); }
            // And trees wherever there is room between them
            for (int i = 0; i < 170; i++)
            {
                float a = pen.Next(0f, 6.2832f), r = pen.Next(24f, 150f), x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r;
                if (Mathf.Abs(x) < 12f && z > -4f || new Vector2(x, z - Hall).magnitude < Canal + Wide || new Vector2(x, z - Pad).magnitude < 27f || houses.Exists(h => new Vector2(h.x - x, h.z - z).magnitude < h.wide * 0.8f + 1.5f)) continue;
                Stand(x, z);
                Tree(pen, pen.Next(3f, 8f));
            }
            pen.At(Vector3.zero);
            Shown.Under(root, pen, Name);
            return root;
        }

        /// <summary>A trunk that leans a little, and crowns of violet leaves.</summary>
        static void Tree(Pen pen, float tall)
        {
            var lean = new Vector3(pen.Next(-0.12f, 0.12f), 1f, pen.Next(-0.12f, 0.12f)) * (tall * 0.6f);
            pen.Paint(Items.Hex(0x4B3A44)).Tube(new Vector3(0f, -0.2f, 0f), lean, tall * 0.045f, tall * 0.028f, 6);
            for (int i = 0; i < 4; i++)
            {
                float a = i * 1.9f + tall;
                pen.Paint(Pen.Shade(Leaf, pen.Next(0.75f, 1.35f))).Boulder(lean + new Vector3(Mathf.Sin(a) * tall * 0.16f * (i > 0 ? 1f : 0f), tall * 0.10f * i, Mathf.Cos(a) * tall * 0.16f * (i > 0 ? 1f : 0f)), new Vector3(0.52f, 0.36f, 0.52f) * (tall * (1f - i * 0.13f)), 0.22f);
            }
        }

        /// <summary>One building: a drum, a stepped tower, a hall with a barrel roof, or a tall house. All of them have the same stone, and a roof of violet or moss.</summary>
        static void Raise_(Pen pen, House h)
        {
            float w = h.wide, t = h.tall;
            Color wall = Pen.Shade(Stone, pen.Next(0.80f, 1.04f)), roof = Pen.Shade(pen.Next() < 0.7f ? Violet : Moss, pen.Next(0.85f, 1.15f));
            void Windows(float y0, float y1, float half, bool round)
            {
                for (float y = y0; y < y1; y += 3.1f)
                    for (int s = 0; s < 4; s++)
                        for (int i = -1; i <= 1; i++)
                        {
                            if (pen.Next() < 0.30f) continue;
                            float a = (s * 90f + (round ? i * 26f : 0f)) * Mathf.Deg2Rad;
                            Vector3 f = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)), r = new Vector3(f.z, 0f, -f.x), m = f * (half + 0.02f) + (round ? Vector3.zero : r * (i * half * 0.58f)) + new Vector3(0f, y, 0f);
                            pen.Shine(Pen.Shade(pen.Next() < 0.8f ? Lamp : Teal, 0.62f)).Quad(m - r * 0.42f - Vector3.up * 0.8f, m + r * 0.42f - Vector3.up * 0.8f, m + r * 0.42f + Vector3.up * 0.8f, m - r * 0.42f + Vector3.up * 0.8f).Quad(m - r * 0.42f + Vector3.up * 0.8f, m + r * 0.42f + Vector3.up * 0.8f, m + r * 0.42f - Vector3.up * 0.8f, m - r * 0.42f - Vector3.up * 0.8f);
                        }
            }
            pen.Paint(Slate).Box(0f, -0.4f, 0f, w + 0.8f, 1.8f, w + 0.8f, 0.98f);
            if (h.kind == 0)
            {
                pen.Paint(wall).Tube(new Vector3(0f, 0.4f, 0f), new Vector3(0f, t, 0f), w * 0.5f, w * 0.46f, 18).Paint(Gold).Ring(new Vector3(0f, t, 0f), w * 0.40f, w * 0.52f, 0.35f, 24);
                pen.Paint(roof).Dome(new Vector3(0f, t + 0.1f, 0f), new Vector3(w * 0.47f, w * 0.42f, w * 0.47f), 0f, 1f, 18, 6).Paint(Gold).Tube(new Vector3(0f, t + w * 0.42f, 0f), new Vector3(0f, t + w * 0.42f + 2.2f, 0f), 0.14f, 0.02f, 6);
                Windows(3f, t - 1.5f, w * 0.485f, true);
            }
            else if (h.kind == 1)
            {
                float at = 0.4f, half = w * 0.5f;
                for (int i = 0; i < 3; i++)
                {
                    float up = t * (i == 0 ? 0.48f : i == 1 ? 0.32f : 0.20f);
                    pen.Paint(Pen.Shade(wall, 1f - i * 0.05f)).Box(0f, at + up * 0.5f, 0f, half * 2f, up, half * 2f, 0.97f).Paint(i == 2 ? Gold : roof).Box(0f, at + up + 0.18f, 0f, half * 2f + 0.5f, 0.36f, half * 2f + 0.5f, 0.98f);
                    Windows(at + 2.6f, at + up - 0.9f, half, false);
                    at += up; half *= 0.72f;
                }
                pen.Shine(Teal).Crystal(new Vector3(0f, at + 0.2f, 0f), Vector3.up, 0.5f, 3f);
            }
            else if (h.kind == 2)
            {
                float up = Mathf.Min(t, 13f);
                pen.Paint(wall).Box(0f, up * 0.5f, 0f, w, up, w, 0.99f);
                for (int i = 0; i < 9; i++)
                {
                    float a = i / 9f * Mathf.PI, b = (i + 1) / 9f * Mathf.PI, r = w * 0.52f;
                    Vector3 p = new Vector3(Mathf.Cos(a) * r, up + Mathf.Sin(a) * r * 0.62f, 0f), q = new Vector3(Mathf.Cos(b) * r, up + Mathf.Sin(b) * r * 0.62f, 0f), d = new Vector3(0f, 0f, w * 0.52f);
                    pen.Paint(Pen.Shade(roof, i % 2 == 0 ? 1f : 1.1f)).Quad(p - d, q - d, q + d, p + d).Paint(wall).Triangle(new Vector3(0f, up, 0f) + d, p + d, q + d).Triangle(new Vector3(0f, up, 0f) - d, q - d, p - d);
                }
                Windows(3f, up - 1f, w * 0.5f, false);
            }
            else
            {
                pen.Paint(wall).Box(0f, t * 0.5f, 0f, w * 0.82f, t, w * 0.82f, 0.88f).Paint(roof).Box(0f, t + 1.4f, 0f, w * 0.80f, 2.8f, w * 0.80f, 0.30f);
                foreach (float s in new[] { -1f, 1f }) pen.Paint(Marble).Box(s * w * 0.39f, t * 0.5f, 0f, 0.5f, t, 0.9f, 0.9f);
                Windows(3f, t - 2f, w * 0.41f, false);
            }
        }
    }
}
