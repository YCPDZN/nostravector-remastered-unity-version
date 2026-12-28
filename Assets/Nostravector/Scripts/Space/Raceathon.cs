using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The Archiostal Raceathon: the Sanctum Ring Circuit, 1.8 kilometres of banked track over the gardens, and how a hoverboard rides on it.
    /// The circuit, the rules and what the riders say are from the browser game. Who races and what one sees is in SpaceRaces.cs. Everything
    /// but Board and what draws can be asked from any thread.
    /// </summary>
    public static class Raceathon
    {
        public const int Laps = 3;
        /// <summary>Metres from the middle of the track to its edge, and metres a second.</summary>
        public const float Half = 10f, Top = 52f, Pushes = 19f, Brakes = 34f;
        /// <summary>Where the circuit lies, far enough from the gardens for neither to be seen from the other.</summary>
        public static readonly Vector3 Where = new Vector3(-2600f, 60f, -400f);

        static readonly Vector3[] Corners =
        {
            new Vector3(0, 6, 0), new Vector3(240, 6, 0), new Vector3(350, 10, 50), new Vector3(372, 16, 170), new Vector3(300, 24, 280), new Vector3(170, 30, 286), new Vector3(110, 26, 200), new Vector3(40, 18, 190),
            new Vector3(-70, 14, 300), new Vector3(-210, 20, 270), new Vector3(-280, 24, 140), new Vector3(-220, 14, 30), new Vector3(-140, 8, -50), new Vector3(-60, 6, -30)
        };
        /// <summary>Where along the lap, and how far across: whoever rides over one is thrown forward.</summary>
        public static readonly (float along, float across)[] Pads = { (420f, 4f), (700f, -5f), (1010f, 3f), (1330f, -4f), (1560f, 5f) };

        // ------------------------------------------------------------ the circuit

        const int N = 1600;
        public static float Length { get; private set; }
        static readonly Vector3[] at = new Vector3[N], along = new Vector3[N], right = new Vector3[N], up = new Vector3[N];
        /// <summary>How much it bends: positive to the left.</summary>
        static readonly float[] bend = new float[N];
        static readonly object laying = new object();

        public static void Lay() { lock (laying) if (Length <= 0f) Lays(); }
        static void Lays()
        {
            // A smooth line through the corners, then sampled evenly
            int c = Corners.Length;
            var line = new List<Vector3>();
            for (int i = 0; i < c; i++)
            {
                Vector3 a = Corners[(i + c - 1) % c], b = Corners[i], d = Corners[(i + 1) % c], e = Corners[(i + 2) % c];
                float t0 = 0f, t1 = t0 + Mathf.Sqrt((b - a).magnitude), t2 = t1 + Mathf.Sqrt((d - b).magnitude), t3 = t2 + Mathf.Sqrt((e - d).magnitude);
                for (int k = 0; k < 200; k++)
                {
                    float t = Mathf.Lerp(t1, t2, k / 200f);
                    Vector3 L(Vector3 p, Vector3 q, float s0, float s1) => p * ((s1 - t) / (s1 - s0)) + q * ((t - s0) / (s1 - s0));
                    Vector3 a1 = L(a, b, t0, t1), a2 = L(b, d, t1, t2), a3 = L(d, e, t2, t3), b1 = L(a1, a2, t0, t2), b2 = L(a2, a3, t1, t3);
                    line.Add(L(b1, b2, t1, t2));
                }
            }
            var far = new float[line.Count + 1];
            for (int i = 0; i < line.Count; i++) far[i + 1] = far[i] + (line[(i + 1) % line.Count] - line[i]).magnitude;
            float whole = far[line.Count], step = whole / N;
            for (int i = 0, k = 0; i < N; i++)
            {
                while (far[k + 1] < i * step) k++;
                at[i] = Vector3.Lerp(line[k], line[(k + 1) % line.Count], (i * step - far[k]) / Mathf.Max(1e-5f, far[k + 1] - far[k]));
            }
            var turn = new float[N]; var raw = new float[N];
            for (int i = 0; i < N; i++) { along[i] = (at[(i + 1) % N] - at[(i + N - 1) % N]).normalized; turn[i] = Mathf.Atan2(along[i].x, along[i].z); }
            for (int i = 0; i < N; i++) { float d = turn[(i + 1) % N] - turn[(i + N - 1) % N]; raw[i] = -Mathf.Atan2(Mathf.Sin(d), Mathf.Cos(d)) / (2f * step); }
            for (int i = 0; i < N; i++) { float k = 0f; for (int j = -8; j <= 8; j++) k += raw[(i + j + N) % N]; bend[i] = k / 17f; }
            for (int i = 0; i < N; i++)
            {
                float b = 0f; for (int j = -14; j <= 14; j++) b += bend[(i + j + N) % N];
                b = Mathf.Clamp(b / 29f * 22f, -0.36f, 0.36f);
                Vector3 r = Vector3.Cross(Vector3.up, along[i]).normalized, u = Vector3.Cross(along[i], r).normalized;
                right[i] = (r * Mathf.Cos(b) + u * Mathf.Sin(b)).normalized; up[i] = Vector3.Cross(along[i], right[i]).normalized;
            }
            Length = whole;
        }
        static int I(float s) => (int)(Mathf.Repeat(s, Length) / Length * N) % N;
        public static float Bend(float s) => bend[I(s)];
        public static Vector3 Along(float s) => along[I(s)];
        public static Vector3 Right(float s) => right[I(s)];
        public static Vector3 Up(float s) => up[I(s)];
        /// <summary>So far along, so far across, and so high above it. In the scene.</summary>
        public static Vector3 At(float s, float across, float high)
        {
            float f = Mathf.Repeat(s, Length) / Length * N; int i = (int)f % N;
            return Where + Vector3.Lerp(at[i], at[(i + 1) % N], f - (int)f) + right[i] * across + up[i] * high;
        }

        // ------------------------------------------------------------ whoever rides

        public class Rider
        {
            public string id, name, line;
            public Color colour;
            public float skill = 0.8f;
            public bool you, leads;
            /// <summary>Start, passes, passed, wins, loses.</summary>
            public string[][] says;
            public float s, d, v, psi, steer, lean, boost, thrown, lane, sways, rub = 1f, scraped, lapAt, bestLap, took, tilted;
            public int lap, place;
            public bool over, boosting, retired;
            public bool? ahead;
            public float Far => lap * Length + s;
            public string Say(int which, float luck) => says == null || says.Length <= which ? null : says[which][Mathf.Min(says[which].Length - 1, (int)(luck * says[which].Length))];
        }
        public struct Wish { public float thrust, steer, top; public bool brakes, boosts; }

        public static void Line(List<Rider> all)
        {
            for (int i = 0; i < all.Count; i++)
            {
                var r = all[i];
                r.s = Length - 12f - i / 2 * 9f; r.d = i % 2 == 1 ? 4.6f : -4.6f; r.v = r.psi = r.steer = r.lean = r.thrown = r.scraped = r.lapAt = r.bestLap = r.took = r.tilted = 0f;
                r.lap = -1 + 1; r.boost = 0.35f; r.over = r.retired = r.boosting = false; r.ahead = null; r.place = i + 1; r.rub = 1f;
                r.lane = (Mathf.Repeat(i * 0.618f, 1f) - 0.5f) * 3f; r.sways = i * 1.7f;
            }
        }

        /// <summary>What somebody who is not the player would do now: to the inside of the next bend, slower in time, and faster where it is straight.</summary>
        public static Wish Thinks(Rider r, float dt, float luck)
        {
            float look = 12f + r.v * 0.42f, k = 0f;
            for (int j = 0; j < 7; j++) k += Bend(r.s + look * 0.5f + j * 6f);
            k /= 7f;
            r.sways += dt * 0.4f;
            float lane = r.lane + Mathf.Sin(r.sways) * (1f - r.skill) * 6f, line = Mathf.Clamp(-k * 420f + lane, -(Half - 2.2f), Half - 2.2f), to = Mathf.Clamp(Mathf.Atan2(line - r.d, look), -0.55f, 0.55f);
            float need = (to - r.psi) / 0.28f - Bend(r.s) * r.v * Mathf.Cos(r.psi), grip = (0.8f + 0.2f * r.skill) * 0.95f, top = Top * (0.84f + 0.16f * r.skill) * r.rub, fine = top;
            bool straight = true;
            for (float x = 6f; x <= 140f; x += 6f)
            {
                float b = Mathf.Abs(Bend(r.s + x));
                if (b > 0.004f) straight = false;
                float c = grip * 1.05f / Mathf.Max(b, 1e-4f);
                fine = Mathf.Min(fine, Mathf.Sqrt(c * c + 2f * Brakes * 0.75f * x));
            }
            return new Wish { thrust = r.v < fine ? 1f : 0f, brakes = r.v > fine + 2.5f, steer = Mathf.Clamp(need / Swing(r.v), -1f, 1f), boosts = straight && r.boost > 0.3f && r.skill > 0.76f && luck < 0.9f, top = top };
        }
        static float Swing(float v) => 1.6f * (1f - 0.38f * Mathf.Min(1f, v / Top));

        /// <summary>One step on. True when they have come over the line; and what happened to them: 1 a wall, 2 one of the pads.</summary>
        public static bool Step(Rider r, Wish w, float dt, out int met)
        {
            met = 0;
            float top = w.top > 0f ? w.top : Top;
            bool pad = r.thrown > 0f, boosting = pad;
            if (w.boosts && !pad && r.boost > 0.02f) { r.boost = Mathf.Max(0f, r.boost - dt * 0.5f); boosting = true; } else r.boost = Mathf.Min(1f, r.boost + dt * 0.055f);
            if (pad) r.thrown -= dt;
            float most = boosting ? top * 1.36f : top, a = Mathf.Clamp01(w.thrust) * Pushes * Mathf.Max(0f, 1f - r.v / most) * (boosting ? 2.4f : 1f);
            if (r.v > most) a -= (r.v - most) * 1.1f;
            if (w.brakes) a -= Brakes;
            if (w.thrust <= 0f && !w.brakes) a -= 2.5f;
            r.v = Mathf.Clamp(r.v + a * dt, 0f, 95f); r.boosting = boosting; r.lean = w.steer;
            r.psi += w.steer * Swing(r.v) * dt;
            float ds = r.v * Mathf.Cos(r.psi) * dt;
            // The track turns under them
            r.psi = Mathf.Clamp(r.psi + Bend(r.s) * ds, -1.3f, 1.3f);
            r.s += ds; r.d += r.v * Mathf.Sin(r.psi) * dt; r.scraped = Mathf.Max(0f, r.scraped - dt);
            const float Edge = Half - 0.7f;
            if (Mathf.Abs(r.d) > Edge)
            {
                float into = Mathf.Sign(r.d) * Mathf.Sin(r.psi);
                r.d = Mathf.Sign(r.d) * Edge;
                if (into > 0f) { r.v *= 1f - Mathf.Min(0.5f, into * 1.2f); r.psi *= 0.2f; if (into > 0.1f && r.scraped <= 0f) met = 1; r.scraped = 0.3f; }
            }
            foreach (var (s0, d0) in Pads)
            {
                float off = r.s - s0; off -= Mathf.Round(off / Length) * Length;
                if (Mathf.Abs(off) < 4.5f && Mathf.Abs(r.d - d0) < 2.8f && r.thrown <= 0f) { r.thrown = 1.3f; r.boost = Mathf.Min(1f, r.boost + 0.35f); met = 2; }
            }
            if (r.s < Length) return false;
            r.s -= Length; r.lap++;
            return true;
        }

        /// <summary>Two boards do not go through one another.</summary>
        public static void Apart(List<Rider> all)
        {
            for (int i = 0; i < all.Count; i++)
                for (int j = i + 1; j < all.Count; j++)
                {
                    Rider a = all[i], b = all[j];
                    float along_ = a.s - b.s; along_ -= Mathf.Round(along_ / Length) * Length;
                    float across = a.d - b.d;
                    if (Mathf.Abs(along_) > 2.3f || Mathf.Abs(across) > 1.3f) continue;
                    float push = (1.3f - Mathf.Abs(across)) * 0.5f * (across < 0f ? -1f : 1f);
                    a.d = Mathf.Clamp(a.d + push, -Half + 0.7f, Half - 0.7f); b.d = Mathf.Clamp(b.d - push, -Half + 0.7f, Half - 0.7f);
                }
        }
        /// <summary>Who is where. The first comes first.</summary>
        public static List<Rider> Places(List<Rider> all)
        {
            var o = new List<Rider>(all);
            o.Sort((a, b) => a.retired != b.retired ? a.retired ? 1 : -1 : a.over && b.over ? a.took.CompareTo(b.took) : a.over != b.over ? a.over ? -1 : 1 : b.Far.CompareTo(a.Far));
            for (int i = 0; i < o.Count; i++) o[i].place = i + 1;
            return o;
        }
        public static string Clock(float t) => t <= 0f ? "\u2014" : $"{(int)(t / 60f)}:{t % 60f:00.00}";
        public static string Nth(int n) => n + (n == 1 ? "st" : n == 2 ? "nd" : n == 3 ? "rd" : "th");

        // ------------------------------------------------------------ what it looks like

        static readonly Color Gold = Items.Hex(0xD9AE5E), Stone = Items.Hex(0xD6CDB4), Dark = Items.Hex(0x262B34), Deck = Items.Hex(0x4A525E), Pale = Items.Hex(0xE6E3DA), Teal = Items.Hex(0x7FF0FF), His = Items.Hex(0xFFE3A0), Grass = Items.Hex(0x5C8A4A);
        static readonly Color[] Flags = { Items.Hex(0xFFB060), Items.Hex(0x9FD0FF), Items.Hex(0xF2B4E0), Items.Hex(0x7FE0A0), Items.Hex(0x58D8C0), Items.Hex(0xFFD88A) };

        static void Face(Pen pen, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 way) { if (Vector3.Dot(Vector3.Cross(c - a, d - b), way) >= 0f) pen.Quad(a, b, c, d); else pen.Quad(d, c, b, a); }
        static Vector3 On(int i, float across, float high) { i = (i % N + N) % N; return at[i] + right[i] * across + up[i] * high; }

        /// <summary>The whole circuit, on paper, round its own middle.</summary>
        public static Pen Draw()
        {
            Lay();
            var pen = new Pen().Seed(1810);
            pen.At(Vector3.zero);
            const int S = 5;
            for (int i = 0; i < N; i += S)
            {
                int j = i + S;
                bool dark = i / S % 8 < 4;
                pen.Paint(Pen.Shade(Deck, dark ? 0.9f : 1.05f));
                Face(pen, On(i, -Half, 0f), On(j, -Half, 0f), On(j, Half, 0f), On(i, Half, 0f), Vector3.up);
                pen.Paint(Dark);
                Face(pen, On(i, -Half - 0.8f, -1.2f), On(j, -Half - 0.8f, -1.2f), On(j, Half + 0.8f, -1.2f), On(i, Half + 0.8f, -1.2f), Vector3.down);
                foreach (float s in new[] { -1f, 1f })
                {
                    float e = s * Half, o = s * (Half + 0.8f);
                    pen.Paint(Gold);
                    Face(pen, On(i, o, -1.2f), On(j, o, -1.2f), On(j, o, 0.7f), On(i, o, 0.7f), right[i] * s);
                    Face(pen, On(i, e, 0f), On(j, e, 0f), On(j, e, 0.7f), On(i, e, 0.7f), right[i] * -s);
                    pen.Shine(s < 0f ? His : Teal);
                    Face(pen, On(i, e, 0.7f), On(j, e, 0.7f), On(j, o, 0.7f), On(i, o, 0.7f), Vector3.up);
                }
                // Down the middle, a broken line
                if (i / S % 4 == 0) { pen.Shine(new Color(0.75f, 0.72f, 0.62f)); Face(pen, On(i, -0.12f, 0.03f), On(j, -0.12f, 0.03f), On(j, 0.12f, 0.03f), On(i, 0.12f, 0.03f), Vector3.up); }
                if (i % 40 == 0 && at[i].y > 8f) pen.Paint(Stone).Tube(new Vector3(at[i].x, -1f, at[i].z), at[i] - Vector3.up * 1.2f, 2.2f, 1.3f, 8, false);
            }
            // The pads: three arrows each
            foreach (var (s, d) in Pads)
                for (int k = 0; k < 3; k++)
                {
                    int i = I(s - 3f + k * 2.6f), j = i + 2;
                    pen.Shine(Teal);
                    foreach (float side in new[] { -1f, 1f }) Face(pen, On(i, d + side * 2.6f, 0.05f), On(i + 1, d + side * 2.6f, 0.05f), On(j + 1, d, 0.05f), On(j, d, 0.05f), Vector3.up);
                }
            // The line, and the arch over it with its lamps
            for (int x = 0; x < 20; x++) for (int z = 0; z < 2; z++) { pen.Paint((x + z) % 2 == 0 ? Pale : Dark); Face(pen, On(z, x - 10f, 0.04f), On(z + 1, x - 10f, 0.04f), On(z + 1, x - 9f, 0.04f), On(z, x - 9f, 0.04f), Vector3.up); }
            Arch(pen, 0, 11f, true);
            for (int i = 1; i < 9; i++) Arch(pen, i * N / 9, 9f, false);
            // Gardens below it, with a lake, and trees in all their colours
            const float Low = -1.5f;
            pen.At(new Vector3(40f, 0f, 125f));
            for (int i = 0; i < 48; i++)
            {
                float a = i / 48f * 6.2832f, b = (i + 1) / 48f * 6.2832f;
                Vector3 P(float t, float r) => new Vector3(Mathf.Sin(t) * r * 1.25f, Low, Mathf.Cos(t) * r);
                for (int q = 0; q < 5; q++) { pen.Paint(Pen.Shade(Grass, 0.82f + 0.07f * ((i + q * 3) % 5))); Face(pen, P(a, q * 72f), P(b, q * 72f), P(b, q * 72f + 72f), P(a, q * 72f + 72f), Vector3.up); }
                pen.Paint(Stone); Face(pen, P(a, 360f), P(b, 360f), P(b, 368f) + Vector3.up * 3f, P(a, 368f) + Vector3.up * 3f, Vector3.up); pen.Paint(Gold); Face(pen, P(a, 368f) + Vector3.up * 3f, P(b, 368f) + Vector3.up * 3f, P(b, 368f) + Vector3.up * -26f, P(a, 368f) + Vector3.up * -26f, P(a, 1f) - Vector3.up * Low);
            }
            pen.Paint(Items.Hex(0x4AA0B8)).Tube(new Vector3(-30f, Low, -20f), new Vector3(-30f, Low + 0.2f, -20f), 62f, 62f, 40).Paint(Stone).Ring(new Vector3(-30f, Low + 0.2f, -20f), 62f, 64f, 0.6f, 48);
            pen.At(Vector3.zero);
            var crown = new[] { Items.Hex(0x8AB86A), Items.Hex(0xE8A8C8), Items.Hex(0xD8C878), Items.Hex(0x6AA890), Items.Hex(0xB8A0D8) };
            for (int i = 0, had = 0; i < 700 && had < 240; i++)
            {
                float a = pen.Next() * 6.2832f, r = Mathf.Sqrt(pen.Next()) * 345f;
                var p = new Vector3(40f + Mathf.Sin(a) * r * 1.25f, Low, 125f + Mathf.Cos(a) * r);
                bool under = (new Vector2(p.x - 10f, p.z - 105f)).magnitude < 68f;
                for (int k = 0; k < N && !under; k += 12) under = new Vector2(at[k].x - p.x, at[k].z - p.z).sqrMagnitude < 23f * 23f;
                // The stand is there
                if (under || p.z < 4f && p.z > -60f && p.x > -60f && p.x < 130f) continue;
                had++;
                float h = pen.Next(7f, 15f), w = h * pen.Next(0.26f, 0.38f);
                pen.Paint(Items.Hex(0x6A5440)).Tube(p, p + Vector3.up * h * 0.6f, 0.5f, 0.3f, 6, false).Paint(Pen.Shade(crown[(int)(pen.Next() * 5f) % 5], pen.Next(0.85f, 1.1f)));
                if (i % 3 == 0) pen.Tube(p + Vector3.up * h * 0.35f, p + Vector3.up * h, w, 0f, 7); else pen.Boulder(p + Vector3.up * h * 0.75f, new Vector3(w * 2f, w * 1.7f, w * 2f), 0.12f);
            }
            Stand(pen);
            return pen;
        }

        static void Arch(Pen pen, int i, float high, bool first)
        {
            i %= N;
            pen.On(at[i], right[i], Vector3.Cross(new Vector3(along[i].x, 0f, along[i].z).normalized, right[i]).normalized, new Vector3(along[i].x, 0f, along[i].z).normalized);
            foreach (float s in new[] { -1f, 1f }) pen.Paint(first ? Stone : Gold).Box(s * (Half + 1.8f), high * 0.5f - 1f, 0f, 1.4f, high + 2f, 1.4f, 0.86f).Shine(first ? His : Teal).Box(s * (Half + 1.8f), high + 0.4f, 0f, 1f, 0.8f, 1f);
            pen.Paint(first ? Stone : Gold).Box(0f, high, 0f, Half * 2f + 5f, first ? 2.2f : 0.7f, 1.2f);
            if (!first) return;
            pen.Paint(Gold).Box(0f, high + 1.3f, 0f, Half * 2f + 5.6f, 0.3f, 1.5f).Shine(His);
            var had = pen.Frame;
            pen.Write("THE ARCHIOSTAL RACEATHON", new Vector3(0f, high, -0.72f), 1.05f);
            pen.Within(new Vector3(0f, high, 0.72f), 180f).Write("SANCTUM RING CIRCUIT", Vector3.zero, 1.05f);
            pen.Frame = had;
        }

        /// <summary>The grandstand beside the straight, and everybody in it.</summary>
        static void Stand(Pen pen)
        {
            var folk = new[] { Items.Hex(0x7A5AA8), Items.Hex(0x5A8A4A), Items.Hex(0xC88AB8), Items.Hex(0x4A6AA8), Items.Hex(0xB06A3A), Items.Hex(0xC8C0B0) };
            for (int side = 0; side < 2; side++)
            {
                pen.At(new Vector3(35f, 0f, side == 0 ? -18f : 18f), side == 0 ? 180f : 0f);
                if (side == 1) { pen.At(new Vector3(120f, 0f, 18f)); }
                float wide = side == 0 ? 130f : 60f;
                for (int t = 0; t < 7; t++)
                {
                    float y = 3f + t * 1.5f, z = t * 2.2f;
                    pen.Paint(Pen.Shade(Stone, 0.86f + 0.04f * t)).Box(0f, y * 0.5f - 0.75f, z, wide, y + 1.5f, 2.2f);
                    for (float x = -wide * 0.5f + 1f; x < wide * 0.5f - 1f; x += 1.5f)
                    {
                        if (pen.Next() < 0.24f) continue;
                        float h = pen.Next(0.9f, 1.25f);
                        pen.Paint(Pen.Shade(folk[(int)(pen.Next() * 6f) % 6], pen.Next(0.8f, 1.15f))).Box(x, y + h * 0.5f, z + 0.2f, 0.62f, h, 0.5f, 0.8f).Paint(Pen.Shade(folk[(int)(pen.Next() * 6f) % 6], 1.2f)).Box(x, y + h + 0.2f, z + 0.2f, 0.36f, 0.4f, 0.36f);
                    }
                }
                for (float x = -wide * 0.5f; x <= wide * 0.5f; x += 13f) { pen.Paint(Dark).Tube(new Vector3(x, 0f, 16f), new Vector3(x, 22f, 16f), 0.2f, 0.16f, 6).Paint(Flags[(int)Mathf.Repeat(x / 13f + 20f, 6f)]).Box(x + 1.3f, 19.4f, 16f, 2.4f, 4.6f, 0.08f); }
            }
            pen.At(Vector3.zero);
        }

        /// <summary>A hoverboard: a pointed deck, a rail of gold, and the ring under it that holds it up. Forward is +z, and one stands at 0.12.</summary>
        public static Transform Board(Transform parent, Color colour)
        {
            var pen = new Pen();
            var deck = Color.Lerp(colour, Color.black, 0.35f);
            void Slab(float y0, float y1, float grow)
            {
                var out_ = new[] { new Vector2(0f, 1.25f), new Vector2(0.26f, 0.85f), new Vector2(0.4f, 0.2f), new Vector2(0.38f, -0.5f), new Vector2(0.3f, -1.05f), new Vector2(-0.3f, -1.05f), new Vector2(-0.38f, -0.5f), new Vector2(-0.4f, 0.2f), new Vector2(-0.26f, 0.85f) };
                for (int i = 0; i < out_.Length; i++)
                {
                    Vector2 a = out_[i] * grow, b = out_[(i + 1) % out_.Length] * grow;
                    Vector3 A(float y) => new Vector3(a.x, y, a.y);
                    Vector3 B(float y) => new Vector3(b.x, y, b.y);
                    var mid = new Vector3(a.x + b.x, 0f, a.y + b.y);
                    Face(pen, A(y0), B(y0), B(y1), A(y1), mid);
                    Face(pen, new Vector3(0f, y1, 0f), A(y1), (A(y1) + B(y1)) * 0.5f, B(y1), Vector3.up);
                    Face(pen, new Vector3(0f, y0, 0f), A(y0), (A(y0) + B(y0)) * 0.5f, B(y0), Vector3.down);
                }
            }
            pen.Paint(Gold); Slab(0.03f, 0.075f, 1.06f); pen.Paint(deck); Slab(0.07f, 0.12f, 1f);
            pen.Shine(colour).Box(0f, 0f, 0f, 0.14f, 0.05f, 1.7f).Ring(new Vector3(0f, -0.12f, 0f), 0.34f, 0.44f, 0.05f, 22);
            foreach (float s in new[] { -1f, 1f }) pen.Paint(Dark).Tube(new Vector3(s * 0.2f, 0.02f, -0.8f), new Vector3(s * 0.2f, 0.02f, -1.16f), 0.08f, 0.12f, 8).Shine(colour).Tube(new Vector3(s * 0.2f, 0.02f, -1.17f), new Vector3(s * 0.2f, 0.02f, -1.2f), 0.09f, 0.09f, 8);
            var root = new GameObject("Hoverboard").transform;
            root.SetParent(parent, false);
            Shown.Under(root, pen, "Hoverboard");
            return root;
        }

        // ------------------------------------------------------------ its gate in the gardens

        /// <summary>Across the lawn from the glade: a gate of gold, a small stand, two boards on show, and a loop of light over it all. Its front looks to the walk.</summary>
        public static void House(Pen pen, Action<Pen, float, float, float, float> solid)
        {
            pen.At(Sanctum.Track, -90f);
            pen.Paint(Stone).Tube(new Vector3(0f, -0.4f, 0f), new Vector3(0f, 0.08f, 0f), 17f, 16.6f, 44).Shine(His).Ring(new Vector3(0f, 0.09f, 0f), 14.8f, 15.2f, 0.04f, 52);
            foreach (float s in new[] { -1f, 1f })
            {
                pen.Paint(Stone).Box(s * 8.4f, 6f, 9f, 1.8f, 12f, 1.8f, 0.9f).Paint(Gold).Box(s * 8.4f, 12.3f, 9f, 2.2f, 0.7f, 2.2f).Box(s * 8.4f, 0.4f, 9f, 2.3f, 0.5f, 2.3f).Tube(new Vector3(s * 8.4f, 12.6f, 9f), new Vector3(s * 8.4f, 15f, 9f), 1.1f, 0f, 4).Shine(His).Dome(new Vector3(s * 8.4f, 15.3f, 9f), Vector3.one * 0.4f, -1f, 1f, 10, 6);
                solid(pen, s * 8.4f, 9f, 2.4f, 2.4f);
                pen.Paint(Gold).Box(s * 5f, 0.6f, 3.4f, 1.6f, 1f, 1.6f, 0.85f);
                solid(pen, s * 5f, 3.4f, 1.7f, 1.7f);
            }
            pen.Paint(Stone).Box(0f, 11.4f, 9f, 19f, 1.8f, 1.4f).Paint(Gold).Box(0f, 12.4f, 9f, 19.4f, 0.3f, 1.6f).Box(0f, 10.4f, 9f, 19.4f, 0.3f, 1.6f);
            var had = pen.Frame;
            pen.Within(new Vector3(0f, 11.4f, 9.76f), 180f).Shine(His).Write("THE ARCHIOSTAL RACEATHON", Vector3.zero, 0.92f).Shine(Items.Hex(0x9FE07F)).Write("ALL COMERS", new Vector3(0f, -1.9f, 0f), 0.66f);
            pen.Frame = had;
            for (int t = 0; t < 5; t++)
                for (int i = 0; i < 15; i++)
                {
                    float a = -1.15f + 2.3f * (i + 0.5f) / 15f, r = 10.2f + t * 1.25f, w = 2f * r * Mathf.Sin(1.15f / 15f) + 0.1f, h = 0.7f + t * 0.7f;
                    pen.Within(new Vector3(Mathf.Sin(a) * r, 0f, -Mathf.Cos(a) * r), -a * Mathf.Rad2Deg).Paint(Pen.Shade(Stone, 0.9f)).Box(0f, h * 0.5f, 0f, w, h, 1.3f).Paint(Flags[(i + t) % 6]).Box(0f, h + 0.06f, 0f, w * 0.92f, 0.12f, 0.5f);
                    if (t == 4 && i % 2 == 0) pen.Paint(Dark).Box(0f, 4.5f, -1.1f, 0.2f, 9f, 0.2f).Paint(Flags[i / 2 % 6]).Box(0f, 7.2f, -1.1f, 1.6f, 3.2f, 0.08f);
                    pen.Frame = had;
                }
            solid(pen, 0f, -13f, 27f, 7f);
            foreach (float s in new[] { -1f, 1f }) solid(pen, s * 12.6f, -7.4f, 6f, 6f);
            // The loop: a ribbon that crosses itself over their heads
            Vector3 L(float t) => new Vector3(Mathf.Sin(t) * 14f, 17f + Mathf.Sin(t * 2f) * 3.6f, -3f - Mathf.Cos(t) * 10f);
            for (int i = 0; i < 72; i++)
            {
                float a = i / 72f * 6.2832f, b = (i + 1) / 72f * 6.2832f;
                Vector3 p = L(a), q = L(b), o = new Vector3(p.x, 0f, p.z + 3f).normalized * 1.1f, u = new Vector3(q.x, 0f, q.z + 3f).normalized * 1.1f;
                pen.Paint(Deck); Face(pen, p - o, q - u, q + u, p + o, Vector3.up); Face(pen, p - o, q - u, q + u, p + o, Vector3.down);
                pen.Shine(i % 2 == 0 ? His : Teal).Tube(p + o, q + u, 0.09f, 0.09f, 4, false).Tube(p - o, q - u, 0.09f, 0.09f, 4, false);
            }
            pen.At(Vector3.zero);
        }
        /// <summary>Where the marshal stands, and which way they look.</summary>
        public static readonly Vector3 Marshal = Sanctum.Track + new Vector3(-11.4f, 0f, 3.2f);
    }
}
