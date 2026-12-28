using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The old bunker of Terra Imperia in the Caloris Basin on Mercury, in which Hak Chompjak killed Thomas Hawthorne. The film of it
    /// (Nightmare/NightmareMercury.cs) and the place one can walk into (SpacePlan.cs) are drawn by the same hand. Its door is at +z, and nothing
    /// here touches the scene, so the ground can be asked from any thread.
    /// </summary>
    public static class Caloris
    {
        public const string World = "mercury", Name = "The old bunker";
        /// <summary>In the middle of the front of it.</summary>
        public static readonly Vector3 Way = Turned(30.5, 170.0);
        /// <summary>Of Mercury, and how high the level ground lies.</summary>
        const float Radius = 2700f, Ground = 6f, Flat = 66f, Slope = 58f;
        /// <summary>Metres before the door where a ship is set down.</summary>
        public const float Pad = 44f;

        static Vector3 Turned(double latitude, double longitude)
        {
            var d = Terra.Direction(latitude, longitude);
            return new Vector3((float)d.x, (float)d.y, (float)d.z).normalized;
        }

        /// <summary>So many metres before its door, which looks north.</summary>
        public static Vector3 At(float ahead)
        {
            var n = Vector3.ProjectOnPlane(Vector3.up, Way).normalized;
            return (Way + n * (ahead / Radius)).normalized;
        }
        public static float Level => Ground;

        public static float Raise(Vector3 p, float metres)
        {
            float d = (p - Way).sqrMagnitude, edge = (Flat + Slope) / Radius;
            if (d > edge * edge) return metres;
            float u = Mathf.Clamp01((Mathf.Sqrt(d) * Radius - Flat) / Slope);
            return Mathf.Lerp(Ground, metres, u * u * (3f - 2f * u));
        }
        /// <summary>He had run until there was nobody left: no town in sight of it either.</summary>
        public static bool Covers(Vector3 p) => (p - Way).magnitude * Radius < 640f;

        // ------------------------------------------------------------ outside

        /// <summary>A slab half in the ground, with one door and red light behind the crack of it.</summary>
        /// <param name="f">Where its front is, and how far it reaches back from there.</param>
        public static void Front(Pen pen, float f, float deep)
        {
            Color black = Items.Hex(0x15161B), plate = Items.Hex(0x2A2B33), red = new Color(1f, 0.16f, 0.10f);
            pen.Paint(black).Box(new Vector3(0f, 2.3f, f - deep * 0.5f), new Vector3(17f, 5.2f, deep), 0.80f).Paint(plate).Box(new Vector3(0f, 1.95f, f + 0.15f), new Vector3(5.6f, 4.1f, 1.0f), 0.94f).Box(new Vector3(0f, 5.0f, f - deep * 0.5f), new Vector3(10f, 0.7f, deep - 3f), 0.9f);
            pen.Paint(Items.Hex(0x060203)).Box(new Vector3(0f, 1.6f, f + 0.66f), new Vector3(2.5f, 3.2f, 0.06f)).Shine(Pen.Shade(red, 0.30f)).Box(new Vector3(0f, 1.6f, f + 0.70f), new Vector3(2.2f, 3.0f, 0.03f));
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(black).Box(new Vector3(s * 1.5f, 1.8f, f + 0.8f), new Vector3(0.5f, 3.6f, 0.5f), 0.95f).Shine(red).Box(new Vector3(s * 1.5f, 3.75f, f + 0.8f), new Vector3(0.34f, 0.20f, 0.34f));
                pen.Paint(plate).Box(new Vector3(s * 6.3f, 1.0f, f + 1.6f), new Vector3(2.6f, 1.9f, 1.2f), 0.86f);
            }
            pen.Shine(red).Box(new Vector3(0f, 3.62f, f + 0.72f), new Vector3(2.4f, 0.08f, 0.06f));
            pen.Paint(Items.Hex(0x4A4C57)).Tube(new Vector3(4.2f, 5f, f - 6f), new Vector3(4.2f, 10.5f, f - 6f), 0.12f, 0.05f, 6).Shine(red).Box(new Vector3(4.2f, 10.6f, f - 6f), Vector3.one * 0.2f);
        }

        // ------------------------------------------------------------ inside

        /// <summary>Half its width, its height, the wall at the far end and the one with the door in it; half as wide as that door, and how high it is.</summary>
        public const float W = 6.1f, H = 4.9f, Far = -8.6f, Inside = 2.15f, Gap = 1.25f, Lintel = 3.1f;

        /// <summary>Twelve metres wide and five high. The door is at +z, and there is nothing at the other end but the wall.</summary>
        /// <param name="sign">Terra Imperia's, where it hangs.</param>
        public static void Room(Pen pen, Action<Pen> sign)
        {
            Color wall = Items.Hex(0x33343B), plate = Items.Hex(0x24252B), floor = Items.Hex(0x2B2A2E), steel = Items.Hex(0x50525C), black = Items.Hex(0x101116), red = new Color(1f, 0.14f, 0.08f);
            const float D = Inside;
            for (int x = -3; x < 3; x++) for (int z = 0; z < 6; z++) pen.Paint(Pen.Shade(floor, pen.Next(0.80f, 1.12f))).Box(new Vector3(x * 2.05f + 1.02f, -0.1f, Far + 0.95f + z * 1.85f), new Vector3(2.0f, 0.2f, 1.8f), 0.985f);
            pen.Paint(Pen.Shade(wall, 0.6f)).Box(new Vector3(0f, H + 0.15f, (Far + D) * 0.5f), new Vector3(W * 2f + 0.6f, 0.3f, D - Far + 0.6f));
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(wall).Box(new Vector3(s * (W + 0.15f), H * 0.5f, (Far + D) * 0.5f), new Vector3(0.3f, H, D - Far + 0.6f));
                for (float z = Far + 1.2f; z < D - 0.6f; z += 2.4f) pen.Paint(plate).Box(new Vector3(s * (W - 0.16f), H * 0.5f, z), new Vector3(0.34f, H, 0.5f), 0.96f);
                // Racks, a dead screen, and the pipes
                pen.Paint(black).Box(new Vector3(s * (W - 0.75f), 1.1f, -5.2f), new Vector3(1.0f, 2.2f, 2.6f), 0.97f).Shine(Pen.Shade(red, 0.35f)).Box(new Vector3(s * (W - 1.27f), 1.6f, -5.2f), new Vector3(0.03f, 0.06f, 2.0f)).Box(new Vector3(s * (W - 1.27f), 0.9f, -5.2f), new Vector3(0.03f, 0.04f, 1.4f));
                pen.Paint(steel).Tube(new Vector3(s * (W - 0.4f), H - 0.5f, Far), new Vector3(s * (W - 0.4f), H - 0.5f, D), 0.11f, 0.11f, 8).Tube(new Vector3(s * (W - 0.72f), H - 0.34f, Far), new Vector3(s * (W - 0.72f), H - 0.34f, D), 0.07f, 0.07f, 8);
            }
            pen.Paint(wall).Box(new Vector3(0f, H * 0.5f, Far - 0.15f), new Vector3(W * 2f, H, 0.3f));
            // His sign, where he can see it
            var had = pen.Frame;
            pen.Within(new Vector3(0f, H - 0.35f, Far + 0.06f), Vector3.right * 0.62f, Vector3.up * 0.55f, Vector3.forward * 0.6f);
            sign(pen);
            pen.Frame = had;
            // The wall round the door
            foreach (int s in new[] { -1, 1 }) pen.Paint(wall).Box(new Vector3(s * (W + Gap) * 0.5f, H * 0.5f, D + 0.16f), new Vector3(W - Gap, H, 0.32f)).Paint(steel).Box(new Vector3(s * (Gap + 0.12f), Lintel * 0.5f, D + 0.02f), new Vector3(0.24f, Lintel, 0.24f));
            pen.Paint(wall).Box(new Vector3(0f, (H + Lintel) * 0.5f, D + 0.16f), new Vector3(Gap * 2f, H - Lintel, 0.32f)).Paint(steel).Box(new Vector3(0f, Lintel + 0.10f, D + 0.02f), new Vector3(Gap * 2f + 0.5f, 0.24f, 0.24f));
            for (float z = Far + 2f; z < D - 0.5f; z += 2.6f) pen.Paint(plate).Box(new Vector3(0f, H - 0.12f, z), new Vector3(W * 2f, 0.24f, 0.4f));
        }

        /// <summary>The two leaves of the door, shut.</summary>
        public static void Door(Pen pen)
        {
            Color plate = Items.Hex(0x3A3C45), dark = Items.Hex(0x1C1D23), sign = new Color(1f, 0.16f, 0.10f);
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(plate).Box(new Vector3(s * Gap * 0.5f, Lintel * 0.5f, Inside + 0.12f), new Vector3(Gap - 0.03f, Lintel, 0.16f));
                for (int i = 0; i < 3; i++) pen.Paint(dark).Box(new Vector3(s * Gap * 0.5f, 0.55f + i * 1.0f, Inside + 0.03f), new Vector3(Gap - 0.26f, 0.7f, 0.05f), 0.95f);
            }
            pen.Shine(sign).Box(new Vector3(0f, Lintel * 0.55f, Inside + 0.02f), new Vector3(0.05f, 0.34f, 0.04f));
        }

        // ------------------------------------------------------------ two years later

        /// <summary>What nobody can walk through in there: the racks, and the table Nox Imperia has put up.</summary>
        static readonly (float x0, float z0, float x1, float z1)[] Things = { (-5.95f, -6.55f, -4.8f, -3.85f), (4.8f, -6.55f, 5.95f, -3.85f), (2.35f, -3.0f, 4.15f, -1.5f) };

        /// <summary>The room behind the front, in the numbers of the place: its door wall is just behind the door.</summary>
        public const float Back = -2.9f;
        /// <summary>Where Silas Brennan stands, and where one is after the door has shut.</summary>
        public static readonly Vector3 HisPlace = new Vector3(0f, 0f, Back - 5.4f), Entrance = new Vector3(0f, 0f, Back + 0.9f), Outside = new Vector3(0f, 0f, 3.4f);

        /// <summary>Inside the walls, and round what stands there. In the numbers of the place.</summary>
        public static Vector3 Confined(Vector3 p, float wide)
        {
            float z = p.z - Back;
            foreach (var t in Things)
            {
                float x0 = t.x0 - wide, x1 = t.x1 + wide, z0 = t.z0 - wide, z1 = t.z1 + wide;
                if (p.x <= x0 || p.x >= x1 || z <= z0 || z >= z1) continue;
                float l = p.x - x0, r = x1 - p.x, n = z - z0, f = z1 - z, least = Mathf.Min(Mathf.Min(l, r), Mathf.Min(n, f));
                // Never into the wall behind it
                if (least == l && x0 > -W + wide) p.x = x0; else if (least == r && x1 < W - wide) p.x = x1; else if (n < f) z = z0; else z = z1;
            }
            p.x = Mathf.Clamp(p.x, -W + 0.34f + wide, W - 0.34f - wide);
            p.z = Mathf.Clamp(z, Far + 0.1f + wide, Inside - 0.1f - wide) + Back;
            return p;
        }
        /// <summary>For the camera.</summary>
        public static Vector3 Seen(Vector3 p) => new Vector3(Mathf.Clamp(p.x, -W + 0.6f, W - 0.6f), Mathf.Clamp(p.y, 0.4f, H - 0.5f), Mathf.Clamp(p.z, Far + Back + 0.35f, Inside + Back - 0.3f));
        /// <summary>Round the outside of it.</summary>
        public static bool Around(ref Vector3 p, float wide)
        {
            // The door is further back than the two blocks beside it
            float X = 8.6f, Z0 = -14f, Z1 = Mathf.Abs(p.x) > 4.8f ? 2.3f : 1.15f;
            if (p.y > 6f || p.y < -9f || p.x <= -X - wide || p.x >= X + wide || p.z <= Z0 - wide || p.z >= Z1 + wide) return false;
            float l = p.x + X + wide, r = X + wide - p.x, n = p.z - Z0 + wide, f = Z1 + wide - p.z, least = Mathf.Min(Mathf.Min(l, r), Mathf.Min(n, f));
            if (least == f) p.z = Z1 + wide; else if (least == l) p.x = -X - wide; else if (least == r) p.x = X + wide; else p.z = Z0 - wide;
            return true;
        }
        /// <summary>Whether somebody there is behind its walls.</summary>
        public static bool Holds(Vector3 p) => Mathf.Abs(p.x) < W && p.z < Inside + Back && p.z > Far + Back;

        /// <summary>Two lamps on legs that Nox Imperia has put up beside the way to the door.</summary>
        public static void Floods(Pen pen)
        {
            foreach (int s in new[] { -1, 1 })
            {
                var top = new Vector3(s * 6.6f, 3.4f, 6.4f);
                for (int i = 0; i < 3; i++) { float a = i * 2.094f; pen.Paint(Items.Hex(0x4A4C57)).Tube(new Vector3(top.x + Mathf.Sin(a) * 0.9f, 0f, top.z + Mathf.Cos(a) * 0.9f), top, 0.05f, 0.04f, 6); }
                pen.Paint(Items.Hex(0x15161B)).Box(top + new Vector3(0f, 0.2f, 0.06f), new Vector3(1.1f, 0.5f, 0.24f)).Shine(new Color(0.80f, 0.90f, 1f)).Box(top + new Vector3(0f, 0.2f, -0.08f), new Vector3(1.0f, 0.4f, 0.05f));
            }
        }

        /// <summary>What Nox Imperia has brought: a table with a map of New London, a lamp in their blue, and paint over the old sign.</summary>
        public static void Table(Pen pen)
        {
            Color black = Items.Hex(0x15161B), steel = Items.Hex(0x50525C), blue = new Color(0.25f, 0.62f, 1f);
            pen.Paint(steel).Box(new Vector3(3.25f, 0.86f, -2.25f), new Vector3(1.7f, 0.07f, 1.3f));
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) pen.Paint(black).Box(new Vector3(3.25f + x * 0.76f, 0.42f, -2.25f + z * 0.56f), new Vector3(0.07f, 0.84f, 0.07f));
            pen.Shine(Pen.Shade(blue, 0.28f)).Box(new Vector3(3.2f, 0.90f, -2.25f), new Vector3(1.2f, 0.012f, 0.9f));
            pen.Shine(blue);
            // The river, and the streets round the House of Commons
            for (int i = 0; i < 9; i++) pen.Box(new Vector3(2.68f + i * 0.13f, 0.915f, -2.25f + 0.16f * Mathf.Sin(i * 0.8f)), new Vector3(0.14f, 0.012f, 0.035f));
            for (int i = 0; i < 4; i++) pen.Box(new Vector3(2.8f + i * 0.26f, 0.913f, -2.25f), new Vector3(0.012f, 0.010f, 0.8f));
            pen.Shine(new Color(1f, 0.30f, 0.20f)).Box(new Vector3(3.18f, 0.96f, -2.06f), new Vector3(0.07f, 0.10f, 0.07f));
            pen.Paint(black).Tube(new Vector3(3.85f, 0.90f, -1.8f), new Vector3(3.85f, 1.02f, -1.8f), 0.10f, 0.08f, 10).Shine(blue).Tube(new Vector3(3.85f, 1.02f, -1.8f), new Vector3(3.85f, 1.24f, -1.8f), 0.065f, 0.065f, 10).Paint(black).Tube(new Vector3(3.85f, 1.24f, -1.8f), new Vector3(3.85f, 1.29f, -1.8f), 0.09f, 0.05f, 10);
            // Two crates, and one stroke of a broad brush across the sign
            pen.Paint(black).Box(new Vector3(-4.9f, 0.35f, 0.7f), new Vector3(1.1f, 0.7f, 0.8f), 0.96f).Paint(steel).Box(new Vector3(-4.7f, 0.93f, 0.7f), new Vector3(0.6f, 0.46f, 0.6f), 0.96f);
            var had = pen.Frame;
            pen.Within(new Vector3(0f, H - 2.0f, Far + 0.42f), new Vector3(0.82f, 0.57f, 0f), new Vector3(-0.57f, 0.82f, 0f), Vector3.forward);
            pen.Paint(Items.Hex(0x2C5C96)).Box(Vector3.zero, new Vector3(2.9f, 0.34f, 0.02f)).Box(new Vector3(0.3f, -0.42f, 0f), new Vector3(2.1f, 0.22f, 0.02f));
            pen.Frame = had;
        }
    }
}
