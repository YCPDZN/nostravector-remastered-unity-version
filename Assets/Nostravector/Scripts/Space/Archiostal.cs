using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The garden station above Malana, and the only great station that is not a keel with wheels. Seven Wards, each a city of its own, fan out like
    /// petals from the Sanctum Ring, which has its forest and lake on the inside of it. The Spire of Archamus rises from the heart.
    /// Whoever shoots at it, or is at war with whoever holds it, sees the Wards fold shut around the Spire, and nobody docks then.
    /// Everything is said in its own terms: it opens towards +z, and Malana lies behind it.
    /// </summary>
    public static class Archiostal
    {
        public const string Under = "malana", Id = "archiostal";
        public const int Wards = 7;
        /// <summary>As in the browser game, everything is a part of this.</summary>
        public const float Size = 600f;
        const float Ring = Size * 0.5f, Thick = Size * 0.15f, Outer = Size * 0.57f, Ground = Size * 0.555f, Rim = Size * 0.53f, Pane = Size * 0.475f;
        const float Long = Size * 1.8f, Wide = Size * 0.4f, Deep = Size * 0.13f, Foot = Size * 0.54f, Bend = Size * 0.42f;
        /// <summary>How far they lean in when they are shut, in degrees, and how far the station reaches when they are open.</summary>
        const float Shut = 74f;
        public const float Reach = Foot + Long;

        /// <summary>Dock Seven hangs under the ring, between two of the Wards. This is where the mouth of another station would have its middle.</summary>
        public static readonly Vector3 Gate = new Vector3(0f, -440f, 46f - SpaceStation.Mouth);
        static readonly Vector3 DockHalf = new Vector3(78f, 54f, 74f), DockAt = new Vector3(0f, -440f, -14f);

        public static readonly string[] Names = { "Command & Cybernetics", "Bio-Dome & Botany", "Geo-Quantum", "Gravity Habitation", "Fusion & Life Support", "Nanomedical", "Logistics & Transport" };

        static readonly Color Hull = Items.Hex(0xD0D6DD), Slate = Items.Hex(0x46515F), Pale = Items.Hex(0xA9B4C0), Dark = Items.Hex(0x2A3038), Gold = Items.Hex(0xD9AE5E), Warm = Items.Hex(0xFFD79A), Teal = Items.Hex(0x7FF0FF), His = Items.Hex(0xFFE3A0);

        // ------------------------------------------------------------ open and shut

        /// <summary>0 with the Wards open, 1 with all of them shut.</summary>
        public static float Fold { get; private set; }
        static float alarm;
        /// <summary>Somebody has shot at it: the Wards stay shut for a while.</summary>
        public static bool Alarmed => alarm > 0f;
        /// <summary>True the first time, and not again until the Wards have opened.</summary>
        public static bool Alarm() { bool fresh = alarm <= 0f; alarm = 75f; return fresh; }
        /// <param name="war">Whoever flies here is at war with those who hold it.</param>
        /// <param name="far">Nobody is near enough to see it move, so it is at once as it has to be.</param>
        public static void Tick(bool war, bool far, float dt)
        {
            if (far) alarm = 0f; else alarm = Mathf.Max(0f, alarm - dt);
            float goal = war || alarm > 0f ? 1f : 0f;
            Fold = far ? goal : Mathf.MoveTowards(Fold, goal, dt / 7f);
        }
        static float Eased => Mathf.SmoothStep(0f, 1f, Fold);

        /// <summary>Folds what is drawn as the station itself is folded.</summary>
        public class Petals : MonoBehaviour
        {
            public Transform[] wards;
            public Transform[] leaves;
            float shown = -1f;
            void Update() => Settle();
            public void Settle()
            {
                if (Mathf.Approximately(shown, Fold)) return;
                shown = Fold;
                float k = Eased;
                for (int i = 0; i < wards.Length; i++) wards[i].localRotation = Stands(i, k);
                for (int i = 0; i < leaves.Length; i++) leaves[i].localPosition = Leaf(i, Mathf.Clamp01(Fold * 2.4f));
            }
        }
        /// <summary>The two leaves of the gate, from beside the mouth to the middle of it.</summary>
        static Vector3 Leaf(int i, float shut) => Gate + new Vector3((i == 0 ? -1f : 1f) * SpaceStation.MouthWide * Mathf.Lerp(0.72f, 0.25f, shut), 0f, SpaceStation.Mouth - 6f);

        static float Angle(int i) => 90f + i * 360f / Wards;
        static Vector3 Out(float degrees) { float a = degrees * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f); }
        static Quaternion Stands(int i, float k) => Quaternion.Euler(0f, 0f, Angle(i) - 90f) * Quaternion.Euler(Shut * k, 0f, 0f);

        /// <summary>A Ward is widest a third of the way out and tapers to its tip.</summary>
        static float Swell(float k) => 1f - 0.75f * k + 0.3f * Mathf.Sin(k * Mathf.PI) * (1f - k);
        /// <param name="k">How far out, 0 to 1.</param>
        /// <param name="u">Across it, and v through it: -1 to 1.</param>
        static Vector3 On(float k, float u, float v, float lift = 0f) => new Vector3(u * Wide * 0.5f * Swell(k), k * Long, v * Deep * 0.5f * (1f - 0.55f * k) + k * k * Bend + lift);

        // ------------------------------------------------------------ what it looks like

        public static void Draw(Transform root)
        {
            Heart(root);
            Garden(root);
            var petals = root.gameObject.AddComponent<Petals>();
            petals.wards = new Transform[Wards];
            for (int i = 0; i < Wards; i++)
            {
                var ward = petals.wards[i] = new GameObject("Ward " + (i + 1) + ", " + Names[i]).transform;
                ward.SetParent(root, false);
                ward.localPosition = Out(Angle(i)) * Foot;
                Ward(ward, i);
            }
            petals.leaves = Dock(root);
            petals.Settle();
            SpaceSkins.Plated(root, 96f, 0.16f, 0.5f, 0.5f);
        }

        /// <summary>Four corners in any order round, turned so that they look that way.</summary>
        static void Face(Pen pen, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 way)
        {
            if (Vector3.Dot(Vector3.Cross(c - a, d - b), way) >= 0f) pen.Quad(a, b, c, d); else pen.Quad(d, c, b, a);
        }

        static void Ward(Transform ward, int number)
        {
            var pen = new Pen().Seed(4111 + number * 37);
            const int Rows = 30, Across = 6;
            for (int r = 0; r < Rows; r++)
            {
                float k0 = r / (float)Rows, k1 = (r + 1) / (float)Rows;
                bool joint = r % 6 == 5;
                for (int c = 0; c < Across; c++)
                {
                    float u0 = -1f + 2f * c / Across, u1 = -1f + 2f * (c + 1) / Across;
                    foreach (int s in new[] { -1, 1 })
                    {
                        pen.Paint(Pen.Shade(joint ? Pale : c is 0 or Across - 1 ? Color.Lerp(Slate, Pale, 0.55f) : Slate, pen.Next(0.84f, 1.1f)));
                        Face(pen, On(k0, u0, s), On(k0, u1, s), On(k1, u1, s), On(k1, u0, s), new Vector3(0f, 0f, s));
                    }
                }
                foreach (int s in new[] { -1, 1 })
                {
                    pen.Paint(Pen.Shade(Pale, pen.Next(0.86f, 1f)));
                    Face(pen, On(k0, s, -1f), On(k0, s, 1f), On(k1, s, 1f), On(k1, s, -1f), new Vector3(s, 0f, 0f));
                    // The thin teal line along its edge
                    pen.Shine(Teal);
                    Face(pen, On(k0, s * 1.012f, -0.13f), On(k0, s * 1.012f, 0.13f), On(k1, s * 1.012f, 0.13f), On(k1, s * 1.012f, -0.13f), new Vector3(s, 0f, 0f));
                }
                // The windows of the city, fewer of them the further out one lives
                foreach (int s in new[] { -1, 1 })
                    for (int c = 0; c < 15; c++)
                        for (int q = 0; q < 3; q++)
                        {
                            float k = Mathf.Lerp(k0, k1, (q + 0.5f) / 3f), u = -0.92f + 1.84f * (c + 0.5f) / 15f;
                            if (joint || Mathf.Abs(u) < 0.2f && s > 0 || pen.Next() > 0.40f * (1f - k * 0.5f)) continue;
                            pen.Shine(pen.Next() < 0.8f ? Warm : Teal);
                            float w = 0.020f * pen.Next(0.8f, 1.9f), h = 0.0016f;
                            Face(pen, On(k - h, u - w, s, s * 0.5f), On(k - h, u + w, s, s * 0.5f), On(k + h, u + w, s, s * 0.5f), On(k + h, u - w, s, s * 0.5f), new Vector3(0f, 0f, s));
                        }
            }
            // The tip
            pen.Paint(Pale);
            Face(pen, On(1f, -1f, -1f), On(1f, 1f, -1f), On(1f, 1f, 1f), On(1f, -1f, 1f), Vector3.up);
            pen.Shine(His).Dome(On(1f, 0f, 0f) + new Vector3(0f, 8f, 0f), Vector3.one * 13f, -1f, 1f, 14, 8);
            // The ridge down the front, and the keel behind
            for (int r = 0; r < 14; r++)
            {
                float k0 = r / 14f * 0.92f, k1 = (r + 1) / 14f * 0.92f;
                Beam(pen, k0, k1, 0.15f, 0.9f, 1.62f, Pen.Shade(Hull, pen.Next(0.9f, 1.02f)));
                if (r < 11) Beam(pen, k0 * 0.85f, k1 * 0.85f, 0.46f, -1.55f, -0.95f, Pen.Shade(Dark, pen.Next(0.9f, 1.3f)));
            }
            // The skyline
            for (int j = 0; j < 46; j++)
            {
                float k = 0.06f + 0.72f * pen.Next(), u = (pen.Next() < 0.5f ? -1f : 1f) * pen.Next(0.24f, 0.84f), high = (j % 7 == 0 ? 74f : 34f) * pen.Next(0.35f, 1.1f) * (1f - 0.5f * k), w = pen.Next(8f, 21f), d = pen.Next(8f, 24f);
                var at = On(k, u, 1f);
                pen.Paint(Pen.Shade(pen.Next() < 0.4f ? Pale : Slate, pen.Next(0.85f, 1.2f)));
                Tower(pen, at, w, d, high);
                pen.Shine(pen.Next() < 0.75f ? Warm : Teal);
                for (int f = 0; f < high / 7f; f++) if (pen.Next() < 0.75f) pen.Box(at.x, at.y, at.z + 4f + f * 7f, w * pen.Next(0.5f, 1.02f) + 0.3f, d + 0.6f, 1.3f);
            }
            // The yoke that holds it to the ring
            pen.Paint(Hull).Box(0f, 8f, 0f, Wide * 0.94f, 58f, Deep * 1.45f, 0.96f).Paint(Gold).Box(0f, 39f, 0f, Wide * 0.96f, 5f, Deep * 1.5f);
            // Its number, for whoever comes in to land
            pen.Shine(His);
            var was = pen.Frame;
            pen.On(On(0.13f, 0f, 1f) + new Vector3(0f, 0f, 26f), new Vector3(-1f, 0f, 0f), Vector3.up, new Vector3(0f, 0f, -1f));
            pen.Write((number + 1).ToString(), Vector3.zero, 40f);
            pen.Frame = was;
            Shown.Under(ward, pen, "Ward");
        }

        /// <summary>A length of beam that follows the bend of a Ward.</summary>
        static void Beam(Pen pen, float k0, float k1, float wide, float v0, float v1, Color c)
        {
            pen.Paint(c);
            Face(pen, On(k0, -wide, v1), On(k0, wide, v1), On(k1, wide, v1), On(k1, -wide, v1), Vector3.forward);
            Face(pen, On(k0, -wide, v0), On(k0, wide, v0), On(k1, wide, v0), On(k1, -wide, v0), Vector3.back);
            foreach (int s in new[] { -1, 1 }) Face(pen, On(k0, s * wide, v0), On(k0, s * wide, v1), On(k1, s * wide, v1), On(k1, s * wide, v0), new Vector3(s, 0f, 0f));
            Face(pen, On(k0, -wide, v0), On(k0, wide, v0), On(k0, wide, v1), On(k0, -wide, v1), Vector3.down);
            Face(pen, On(k1, -wide, v0), On(k1, wide, v0), On(k1, wide, v1), On(k1, -wide, v1), Vector3.up);
        }
        static void Tower(Pen pen, Vector3 at, float w, float d, float high) => pen.Box(at.x, at.y, at.z + high * 0.5f - 3f, w, d, high + 6f);

        /// <summary>The Spire, its crown and the light at the end of it, and what carries them.</summary>
        static void Heart(Transform root)
        {
            var pen = new Pen().Seed(77);
            pen.Paint(Hull).Tube(new Vector3(0f, 0f, -30f), new Vector3(0f, 0f, 30f), Size * 0.10f, Size * 0.14f, 28);
            pen.Paint(Gold).Tube(new Vector3(0f, 0f, 27f), new Vector3(0f, 0f, 34f), Size * 0.143f, Size * 0.143f, 28);
            pen.Paint(Hull).Tube(new Vector3(0f, 0f, 30f), new Vector3(0f, 0f, 660f), Size * 0.05f, Size * 0.012f, 16);
            for (int i = 0; i < 7; i++)
            {
                // Ribs on its foot, and windows up the side of it
                var o = Out(i * 360f / 7f);
                pen.Paint(Pale).Tube(o * 74f + new Vector3(0f, 0f, 30f), o * 20f + new Vector3(0f, 0f, 250f), 6f, 2f, 6);
                pen.Shine(i % 2 == 0 ? Warm : Teal);
                for (int k = 0; k < 26; k++) if (pen.Next() < 0.7f) { float z = 60f + k * 21f, r = Mathf.Lerp(30f, 7.2f, (z - 30f) / 630f); pen.Box(Out(i * 360f / 7f + 25f) * (r + 0.1f) + new Vector3(0f, 0f, z), new Vector3(2.4f, 2.4f, 5.4f)); }
            }
            for (int k = 0; k < 3; k++) { float z = Size * (0.2f + 0.22f * k), r = Size * (0.050f - 0.010f * k); pen.Paint(Gold).Tube(new Vector3(0f, 0f, z - 5f), new Vector3(0f, 0f, z + 5f), r + 3f, r + 3f, 24); }
            // The crown, with seven sides for the seven Wards
            for (int i = 0; i < Wards; i++)
            {
                Vector3 a = Out(Angle(i)), b = Out(Angle(i + 1)), m = (a + b).normalized;
                float low = Size * 0.84f, high = Size * 0.97f;
                pen.Paint(Gold);
                foreach (int s in new[] { -1, 1 }) Face(pen, a * 14f + Vector3.forward * low, b * 14f + Vector3.forward * low, b * 46f + Vector3.forward * high, a * 46f + Vector3.forward * high, m * s);
                pen.Crystal(a * 45f + Vector3.forward * (high - 4f), new Vector3(a.x * 0.35f, a.y * 0.35f, 1f), 4.5f, 46f);
            }
            pen.Shine(His).Dome(new Vector3(0f, 0f, 676f), Vector3.one * 24f, -1f, 1f, 20, 12);
            pen.Paint(Dark).Tube(new Vector3(0f, 0f, -30f), new Vector3(0f, 0f, -240f), Size * 0.10f, 4f, 18);
            pen.Shine(Teal).Dome(new Vector3(0f, 0f, -246f), Vector3.one * 13f, -1f, 1f, 14, 8);
            for (int i = 0; i < 5; i++) { float z = -60f - i * 34f, r = Mathf.Lerp(60f, 4f, (-z - 30f) / 210f); pen.Shine(i % 2 == 0 ? Teal : Warm).Tube(new Vector3(0f, 0f, z), new Vector3(0f, 0f, z - 2f), r + 1f, r + 1f, 18); }
            // Spokes, between the Wards
            for (int i = 0; i < Wards; i++)
            {
                var o = Out(Angle(i) + 180f / Wards);
                pen.Paint(Dark).Tube(o * 56f, o * Pane, 11f, 11f, 10, false);
                foreach (int s in new[] { -1, 1 }) pen.Paint(Pale).Tube(o * 60f + Vector3.forward * (s * 18f), o * (Pane + 4f) + Vector3.forward * (s * 30f), 3f, 3f, 6, false);
                pen.Shine(Warm);
                for (int k = 0; k < 9; k++) pen.Box(o * (80f + k * 22f) + Vector3.forward * 11f, Vector3.one * 2.6f);
            }
            Shown.Under(root, pen, "Heart");
        }

        /// <summary>The Sanctum Ring: a band of hull, and on the inside of it a forest and a lake that winds all the way round, under glass.</summary>
        static void Garden(Transform root)
        {
            var pen = new Pen().Seed(1700);
            const int Pieces = 154, Across = 12;
            float half = Thick * 0.5f;
            for (int i = 0; i < Pieces; i++)
            {
                float a = i * 360f / Pieces, b = (i + 1) * 360f / Pieces;
                Vector3 p = Out(a), q = Out(b), m = Out((a + b) * 0.5f);
                bool joint = i % 11 == 0;
                pen.Paint(Pen.Shade(joint ? Pale : Hull, pen.Next(0.88f, 1.02f)));
                Face(pen, p * Outer + Vector3.forward * half, p * Outer - Vector3.forward * half, q * Outer - Vector3.forward * half, q * Outer + Vector3.forward * half, m);
                foreach (int s in new[] { -1, 1 })
                {
                    var z = Vector3.forward * (s * half);
                    pen.Paint(Pen.Shade(joint ? Pale : Hull, pen.Next(0.84f, 1f)));
                    Face(pen, p * Outer + z, q * Outer + z, q * (Rim - 2f) + z, p * (Rim - 2f) + z, Vector3.forward * s);
                    Face(pen, p * (Rim - 2f) + z, q * (Rim - 2f) + z, q * (Rim - 2f) + z * 0.86f, p * (Rim - 2f) + z * 0.86f, -m);
                    Face(pen, p * (Rim - 2f) + z * 0.86f, q * (Rim - 2f) + z * 0.86f, q * Ground + z * 0.86f, p * Ground + z * 0.86f, Vector3.back * s);
                    pen.Paint(Gold).Tube(p * Rim + z, q * Rim + z, 9f, 9f, 9, false);
                    if (i % 2 == 0) { pen.Shine(i % 6 == 0 ? Teal : Warm); pen.Box(m * (Rim + 13f) + z * 1.01f, Vector3.one * 3.4f); }
                }
                if (i % 4 == 0) pen.Shine(i % 24 == 0 ? Teal : His).Dome(m * (Outer + 1f), Vector3.one * 5.5f, -1f, 1f, 8, 5);
                // The ground: grass, wood and water
                float x = (i + 0.5f) / Pieces, lake = Lake(x);
                for (int c = 0; c < Across; c++)
                {
                    float z0 = (-1f + 2f * c / Across) * half * 0.86f, z1 = (-1f + 2f * (c + 1f) / Across) * half * 0.86f, mid = (z0 + z1) * 0.5f;
                    bool wet = Mathf.Abs(mid / half - lake) < 0.17f;
                    if (wet) pen.Paint(Pen.Shade(Items.Hex(0x2E93A8), pen.Next(0.9f, 1.15f))); else pen.Paint(Pen.Shade(Items.Hex(0x3F7A35), pen.Next(0.62f, 1.15f)));
                    Face(pen, p * Ground + Vector3.forward * z0, p * Ground + Vector3.forward * z1, q * Ground + Vector3.forward * z1, q * Ground + Vector3.forward * z0, -m);
                    if (wet) continue;
                    for (int t = 0; t < 2; t++)
                    {
                        if (pen.Next() < 0.28f) continue;
                        float at = Mathf.Lerp(a, b, pen.Next()), high = pen.Next(6f, 15f), z = Mathf.Lerp(z0, z1, pen.Next());
                        pen.Paint(Pen.Shade(Items.Hex(0x2B5F33), pen.Next(0.65f, 1.35f))).Tube(Out(at) * Ground + Vector3.forward * z, Out(at) * (Ground - high) + Vector3.forward * z, high * 0.32f, 0.3f, 5, false);
                    }
                    if (pen.Next() < 0.09f) pen.Shine(Warm).Box(m * (Ground - 4f) + Vector3.forward * mid, Vector3.one * 1.8f);
                }
                // The ribs of the glass
                if (i % 7 == 0)
                    for (int c = 0; c < 8; c++)
                    {
                        Vector3 Rib(int n) { float t = n / 8f * Mathf.PI; return p * (Rim - Mathf.Sin(t) * (Rim - Pane)) + Vector3.forward * (-Mathf.Cos(t) * half); }
                        pen.Paint(Pale).Tube(Rib(c), Rib(c + 1), 2.1f, 2.1f, 6, false);
                    }
                if (i % 1 == 0) pen.Paint(Pale).Tube(p * Pane, q * Pane, 1.4f, 1.4f, 5, false);
            }
            Shown.Under(root, pen, "Sanctum Ring");
        }
        static float Lake(float x) => 0.44f * Mathf.Sin(x * Mathf.PI * 14f) * Mathf.Sin(x * Mathf.PI * 3f + 1f);

        /// <summary>Dock Seven, under the ring. Gives back the two leaves that shut it.</summary>
        static Transform[] Dock(Transform root)
        {
            var pen = new Pen().Seed(7007);
            float front = Gate.z + SpaceStation.Mouth, mw = SpaceStation.MouthWide, mh = SpaceStation.MouthHigh, y = Gate.y;
            // The neck
            pen.Paint(Hull).Box(0f, (y + DockHalf.y - Outer) * 0.5f, -16f, 74f, -Outer - y - DockHalf.y + 14f, 78f);
            foreach (int s in new[] { -1, 1 }) pen.Paint(Pale).Tube(new Vector3(s * 70f, y + 40f, -16f), new Vector3(s * 92f, -Outer + 26f, -16f), 7f, 7f, 8, false).Shine(Warm).Box(s * 37.4f, (y + DockHalf.y - Outer) * 0.5f, -4f, 0.6f, 20f, 40f);
            // The house of it, and the collar
            pen.Paint(Slate).Box(0f, y, front - 78f, mw + 60f, mh + 60f, 90f);
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(Hull).Box(s * (mw * 0.5f + 16f), y, front - 22f, 32f, mh + 64f, 44f).Box(0f, y + s * (mh * 0.5f + 16f), front - 22f, mw + 64f, 32f, 44f);
                pen.Paint(Gold).Box(s * (mw * 0.5f + 2f), y, front + 0.8f, 4f, mh + 8f, 3f).Box(0f, y + s * (mh * 0.5f + 2f), front + 0.8f, mw + 8f, 4f, 3f);
                pen.Shine(Teal).Box(s * (mw * 0.5f + 5.4f), y, front + 0.6f, 1.6f, mh + 12f, 1.6f).Box(0f, y + s * (mh * 0.5f + 5.4f), front + 0.6f, mw + 12f, 1.6f, 1.6f);
                pen.Paint(Dark).Box(s * (mw * 0.5f - 4f), y - mh * 0.5f - 5f, front + 60f, 3f, 3f, 130f);
                pen.Shine(His);
                for (int i = 0; i < 6; i++) pen.Box(s * (mw * 0.5f - 4f), y - mh * 0.5f - 2.6f, front + 10f + i * 22f, 2f, 1.6f, 5f);
            }
            pen.Paint(Items.Hex(0x14171E)).Box(0f, y, front - 33f, mw, mh, 2f);
            pen.Shine(Pen.Shade(His, 0.6f)).Box(0f, y, front - 31f, mw * 0.92f, mh * 0.82f, 1f);
            pen.Shine(His);
            var was = pen.Frame;
            pen.On(new Vector3(0f, y + mh * 0.5f + 17f, front + 0.4f), new Vector3(-1f, 0f, 0f), Vector3.up, new Vector3(0f, 0f, -1f));
            pen.Write("DOCK SEVEN", Vector3.zero, 13f);
            pen.Frame = was;
            Shown.Under(root, pen, "Dock Seven");
            var leaves = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                leaves[i] = new GameObject("Leaf").transform;
                leaves[i].SetParent(root, false);
                var leaf = new Pen().Seed(90 + i);
                leaf.Paint(Pale).Box(0f, 0f, 0f, mw * 0.5f, mh, 6f).Paint(Gold).Box((i == 0 ? 1f : -1f) * (mw * 0.25f - 1.2f), 0f, 0.6f, 2.4f, mh, 6f);
                for (int k = 0; k < 4; k++) leaf.Paint(Slate).Box(0f, -mh * 0.5f + (k + 0.5f) * mh * 0.25f, 0.4f, mw * 0.5f - 6f, mh * 0.25f - 2f, 6f);
                Shown.Under(leaves[i], leaf, "Leaf");
            }
            return leaves;
        }

        // ------------------------------------------------------------ as solid as it looks

        /// <summary>Moves a point out of the station by the shortest way, and says whether it had to.</summary>
        /// <param name="q">In the station's own terms.</param>
        /// <param name="more">How much room there has to be around that point.</param>
        public static bool Pushes(ref Vector3 q, float more)
        {
            if (q.sqrMagnitude > (Reach + 80f + more) * (Reach + 80f + more)) return false;
            bool hit = false;
            float R = new Vector2(q.x, q.y).magnitude;
            // The ring
            float dr = R - Size * 0.525f, wr = Size * 0.05f + more, wz = Thick * 0.5f + 10f + more;
            if (Mathf.Abs(dr) < wr && Mathf.Abs(q.z) < wz)
            {
                float x = wr - Mathf.Abs(dr), z = wz - Mathf.Abs(q.z);
                if (z < x) q.z += Mathf.Sign(q.z) * z; else { float to = (R + Mathf.Sign(dr) * x) / Mathf.Max(R, 0.01f); q.x *= to; q.y *= to; }
                hit = true;
            }
            // The heart, the Spire and the crown
            if (q.z > -262f - more && q.z < 702f + more)
            {
                float r = Mathf.Abs(q.z) < 34f ? Size * 0.14f : q.z < 0f ? Mathf.Lerp(60f, 6f, (-q.z - 30f) / 220f) : q.z > 496f && q.z < 620f ? 50f : q.z > 640f ? 24f : Mathf.Lerp(34f, 9f, q.z / 640f);
                R = new Vector2(q.x, q.y).magnitude;
                if (R < r + more) { if (R < 0.5f) { q.x = r + more; q.y = 0f; } else { q.x *= (r + more) / R; q.y *= (r + more) / R; } hit = true; }
            }
            // Dock Seven, whose mouth only the harbour master opens
            var d = q - DockAt;
            Vector3 roomy = DockHalf + Vector3.one * more, inside = roomy - new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z));
            if (inside.x > 0f && inside.y > 0f && inside.z > 0f)
            {
                if (inside.z < inside.x && inside.z < inside.y) q.z += Mathf.Sign(d.z) * inside.z; else if (inside.x < inside.y) q.x += Mathf.Sign(d.x) * inside.x; else q.y += Mathf.Sign(d.y) * inside.y;
                hit = true;
            }
            // The Wards, however they stand
            float fold = Eased;
            for (int i = 0; i < Wards; i++)
            {
                var foot = Out(Angle(i)) * Foot;
                var turn = Stands(i, fold);
                var p = Quaternion.Inverse(turn) * (q - foot);
                float k = p.y / Long;
                if (k < -0.02f || k > 1.02f) continue;
                k = Mathf.Clamp01(k);
                float wide = Wide * 0.5f * Swell(k) + more, deep = Deep * 0.75f * (1f - 0.55f * k) + more, off = p.z - k * k * Bend;
                if (Mathf.Abs(p.x) > wide || Mathf.Abs(off) > deep) continue;
                float x = wide - Mathf.Abs(p.x), z = deep - Mathf.Abs(off);
                if (z < x) p.z += (off < 0f ? -1f : 1f) * z; else p.x += (p.x < 0f ? -1f : 1f) * x;
                q = foot + turn * p;
                hit = true;
            }
            return hit;
        }

        // ------------------------------------------------------------ the way in

        /// <summary>From wherever a ship is to the gate of Dock Seven, past the Spire and between the Wards.</summary>
        public static List<Vector3> Way(Vector3 from)
        {
            var gate = Gate + new Vector3(0f, -4f, SpaceStation.Mouth + 210f);
            var way = new List<Vector3> { from };
            if (from.z < 330f && new Vector2(from.x, from.y).magnitude > 200f || from.z < 0f)
            {
                // From behind, through the nearest gap between two of them
                float step = 360f / Wards, a = Mathf.Atan2(from.y, from.x) * Mathf.Rad2Deg, gap = 270f + Mathf.Round((a - 270f) / step) * step;
                var o = Out(gap);
                float far = Mathf.Clamp(new Vector2(from.x, from.y).magnitude, 820f, 1250f);
                if (from.z < -60f) way.Add(o * far + Vector3.back * 60f);
                way.Add(o * far * 0.94f + Vector3.forward * 420f);
            }
            var last = way[way.Count - 1];
            // Never across the Spire
            float side = Mathf.Abs(last.x) < 160f ? (last.x < 0f ? -160f : 160f) : last.x * 0.5f;
            way.Add(new Vector3(side, Mathf.Lerp(gate.y, last.y, 0.25f), Mathf.Max(gate.z + 330f, last.z * 0.5f)));
            way.Add(gate);
            return way;
        }

        /// <summary>A smooth line through some points. u runs from 0 to 1, evenly along the way.</summary>
        public static Vector3 Along(List<Vector3> way, float u)
        {
            float long_ = 0f;
            for (int i = 1; i < way.Count; i++) long_ += (way[i] - way[i - 1]).magnitude;
            float left = Mathf.Clamp01(u) * long_;
            for (int i = 1; i < way.Count; i++)
            {
                float piece = (way[i] - way[i - 1]).magnitude;
                if (left > piece && i < way.Count - 1) { left -= piece; continue; }
                float t = Mathf.Clamp01(left / Mathf.Max(piece, 0.001f));
                Vector3 b = way[i - 1], c = way[i], a = i > 1 ? way[i - 2] : b + (b - c), d = i < way.Count - 1 ? way[i + 1] : c + (c - b);
                return 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
            }
            return way[way.Count - 1];
        }
    }
}
