using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The place of the Hamadalian nightmare, three times: a shore of Mars before it was red, the same shore when the pumps of the Grob
    /// Robotic Collective have stood in the water for a while, and the bed of that sea. Jacobus stands at the middle of it, the sea is
    /// at -z, and Olympus Mons is behind the sea.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string Shore = "shore", Ebbing = "ebbing", Seabed = "seabed";

        static readonly Color Spray = new Color(1f, 0.86f, 0.62f), Dust = Items.Hex(0x9A4A28);

        /// <summary>The last of the water, in front of whoever kneels in the middle.</summary>
        public static readonly Vector3 PoolAt = new Vector3(0f, 0.035f, 1.75f);
        /// <summary>Two toy boats. They belong to somebody who is not here.</summary>
        public static readonly Vector3[] Boats = { new Vector3(-2.3f, 0f, -7.2f), new Vector3(-3.3f, 0f, -8.0f) };

        static readonly Mood
            Blue_ = new Mood
            {
                sky = new Color(0.300f, 0.380f, 0.470f), middle = new Color(0.330f, 0.310f, 0.300f), ground = new Color(0.170f, 0.185f, 0.180f),
                key = new Color(1f, 0.94f, 0.84f), rim = new Color(1f, 0.74f, 0.42f), other = new Color(0.36f, 0.78f, 1f), power = 1.70f, rims = 58f
            },
            Waning = new Mood
            {
                sky = new Color(0.300f, 0.290f, 0.310f), middle = new Color(0.330f, 0.250f, 0.190f), ground = new Color(0.180f, 0.135f, 0.105f),
                key = new Color(1f, 0.90f, 0.78f), rim = new Color(1f, 0.62f, 0.30f), other = new Color(0.34f, 1f, 0.56f), power = 1.65f, rims = 56f
            },
            Red_ = new Mood
            {
                sky = new Color(0.320f, 0.210f, 0.180f), middle = new Color(0.350f, 0.205f, 0.145f), ground = new Color(0.190f, 0.095f, 0.065f),
                key = new Color(1f, 0.86f, 0.74f), rim = new Color(1f, 0.56f, 0.34f), other = new Color(0.50f, 0.72f, 1f), power = 1.60f, rims = 34f
            };

        /// <summary>Null for a place that is not one of these.</summary>
        static Mood MoodOfShore(string set) => set switch { Shore => Blue_, Ebbing => Waning, Seabed => Red_, _ => null };

        /// <summary>How the shore goes down into the sea: flat where he stands, and then slowly down.</summary>
        public static float Beach_(float x, float z)
        {
            float down = Mathf.Clamp01((-z - 4.5f) / 40f), far = Mathf.Clamp01((new Vector2(x, z).magnitude - 12f) / 26f);
            float rise = Mathf.Clamp01((z - 6f) / 40f) * 3.2f;
            return -3.45f * down + rise + far * (0.30f * Mathf.Sin(x * 0.21f + 0.8f) * Mathf.Cos(z * 0.17f) + 0.16f * Mathf.Sin(x * 0.47f + z * 0.31f)) - 0.02f;
        }

        static float Bed(float x, float z)
        {
            float far = Mathf.Clamp01((new Vector2(x, z).magnitude - 6f) / 24f);
            return far * (0.75f * Mathf.Sin(x * 0.11f + 0.5f) * Mathf.Cos(z * 0.13f) + 0.24f * Mathf.Sin(x * 0.33f + z * 0.27f)) - 0.02f;
        }

        static bool DrawShore(Pen pen, string set)
        {
            if (set != Shore && set != Ebbing && set != Seabed) return false;
            bool blue = set == Shore, red = set == Seabed;
            System.Func<float, float, float> high = red ? Bed : Beach_;
            Color sand = Items.Hex(blue ? 0x8A8262 : red ? 0x8C4E36 : 0x84604A), stone = Items.Hex(blue ? 0x5E5C54 : red ? 0x6A2E1C : 0x5C463A);
            Ground(pen, sand, high, 2.4f, 44, 0.045f);
            Mountain(pen, Items.Hex(blue ? 0x7E8A98 : red ? 0xA0583A : 0x94806E));
            for (int i = 0; i < 150; i++)
            {
                float x = pen.Next(-46f, 46f), z = pen.Next(-44f, 22f), r = pen.Next(0.10f, 0.95f);
                if (Mathf.Abs(x) < 3.4f && z > -5f && z < 9f) continue;
                if (z > 0f) r *= 0.6f;
                Worn(pen, stone, 0.18f).Boulder(new Vector3(x, high(x, z) + r * 0.15f, z), new Vector3(r * 2.2f, r * 1.3f, r * 1.8f), 0.24f);
            }
            // Something grew here
            if (!red)
                for (int i = 0; i < 90; i++)
                {
                    float x = pen.Next(2.6f, 24f) * (pen.Next() < 0.5f ? -1f : 1f), z = pen.Next(-4.2f, 15f);
                    var foot = new Vector3(x, high(x, z) - 0.04f, z);
                    for (int k = 0; k < 6; k++)
                        Worn(pen, Items.Hex(blue ? 0x5C7A3E : 0x7E6A42), 0.22f).Tube(foot + new Vector3(pen.Next(-0.10f, 0.10f), 0f, pen.Next(-0.10f, 0.10f)), foot + new Vector3(pen.Next(-0.30f, 0.30f), pen.Next(0.35f, 0.85f) * (blue ? 1f : 0.7f), pen.Next(-0.30f, 0.30f)), 0.022f, 0.003f, 4, false);
                }
            // What Javek sent
            if (!blue) foreach (var (x, z, size, turn) in new[] { (-19f, -44f, 1f, 14f), (13f, -58f, 1.15f, -8f), (-46f, -66f, 1.2f, 30f), (40f, -74f, 1.3f, -24f), (-5f, -80f, 1.3f, 4f) })
                Pump(pen, new Vector3(x, red ? high(x, z) : -3.9f, z), turn, size, red);
            if (red)
            {
                // Mud that has dried breaks into plates
                pen.Paint(Pen.Shade(sand, 0.46f));
                for (int i = 0; i < 150; i++)
                {
                    float a = pen.Next(0f, Mathf.PI * 2f), r = 1.0f + 9f * Mathf.Sqrt(pen.Next()), way = pen.Next(0f, Mathf.PI);
                    Vector3 at = PoolAt + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), along = new Vector3(Mathf.Sin(way), 0f, Mathf.Cos(way));
                    for (int k = 0; k < 3; k++)
                    {
                        float length = pen.Next(0.25f, 0.55f);
                        Vector3 to = at + along * length, side = Vector3.Cross(Vector3.up, along) * 0.016f;
                        Vector3 On(Vector3 p) => new Vector3(p.x, high(p.x, p.z) + 0.022f, p.z);
                        pen.Quad(On(at - side), On(to - side * 0.6f), On(to + side * 0.6f), On(at + side));
                        at = to;
                        way += pen.Next(-1.1f, 1.1f);
                        along = new Vector3(Mathf.Sin(way), 0f, Mathf.Cos(way));
                    }
                }
                // A little of it is still damp
                pen.Paint(Pen.Shade(sand, 0.62f)).Tube(new Vector3(PoolAt.x, -0.05f, PoolAt.z), new Vector3(PoolAt.x, 0.018f, PoolAt.z), 1.25f, 1.10f, 26);
            }
            return true;
        }

        /// <summary>Olympus Mons, which is wide before it is high.</summary>
        static void Mountain(Pen pen, Color of)
        {
            var foot = new Vector3(-38f, -7f, -168f);
            float[] radius = { 84f, 62f, 44f, 30f, 19f, 13f }, up = { 0f, 7f, 16f, 26f, 35f, 38f };
            for (int i = 0; i + 1 < radius.Length; i++)
                Worn(pen, Pen.Shade(of, 0.80f + 0.05f * i), 0.02f).Tube(foot + Vector3.up * up[i], foot + Vector3.up * up[i + 1], radius[i], radius[i + 1], 40, i + 2 == radius.Length);
        }

        /// <summary>A pump of the Collective on four legs in the sea, and the pipe through which the water leaves.</summary>
        static void Pump(Pen pen, Vector3 at, float turn, float size, bool dead)
        {
            pen.At(at, turn);
            float s = size, deck = 15f * s;
            Color iron = dead ? Items.Hex(0x4A3028) : Slag, light = dead ? Pen.Shade(Signal, 0.05f) : Signal;
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    Worn(pen, iron, 0.14f).Tube(new Vector3(x * 5.4f * s, -1f, z * 5.4f * s), new Vector3(x * 2.7f * s, deck, z * 2.7f * s), 0.62f * s, 0.42f * s, 8);
                    pen.Tube(new Vector3(x * 4.3f * s, 6f * s, z * 4.3f * s), new Vector3(-x * 3.4f * s, 10.6f * s, z * 3.4f * s), 0.18f * s, 0.18f * s, 6);
                }
            Worn(pen, iron, 0.1f).Box(0f, deck, 0f, 8.6f * s, 1.5f * s, 8.6f * s, 0.9f).Box(0f, deck + 3.2f * s, 0f, 5.4f * s, 5f * s, 5.4f * s, 0.78f);
            // It drinks through the middle one
            Worn(pen, Iron, 0.1f).Tube(new Vector3(0f, -1f, 0f), new Vector3(0f, deck, 0f), 1.25f * s, 1.25f * s, 14);
            for (int k = 1; k < 5; k++) pen.Paint(dead ? iron : Brass).Ring(new Vector3(0f, k * 3.1f * s, 0f), 1.1f * s, 1.55f * s, 0.4f * s, 16);
            Worn(pen, iron, 0.1f).Tube(new Vector3(1.6f * s, deck + 4f * s, -1.4f * s), new Vector3(1.6f * s, deck + 12f * s, -1.4f * s), 0.7f * s, 0.55f * s, 10);
            pen.Shine(light).Box(0f, deck + 3.6f * s, 2.62f * s, 3.0f * s, 0.6f * s, 0.12f * s);
            for (int k = -2; k <= 2; k++) pen.Box(new Vector3(k * 1.7f * s, deck, 4.18f * s), new Vector3(0.6f, 0.34f, 0.12f) * s);
            pen.Shine(dead ? light : Alarm).Box(1.6f * s, deck + 12.3f * s, -1.4f * s, 0.5f * s, 0.5f * s, 0.5f * s);
            pen.At(Vector3.zero);
        }

        /// <summary>A boat as long as a hand, with a sail in the colour of whoever made it.</summary>
        public static void DrawBoat(Pen pen, Color sail)
        {
            Color wood = Items.Hex(0x7A5230);
            for (int s = -1; s <= 1; s += 2)
            {
                pen.Paint(Pen.Shade(wood, s < 0 ? 0.85f : 1f));
                Vector3 bow = new Vector3(0f, 0.12f, 0.36f), stern = new Vector3(s * 0.09f, 0.10f, -0.28f), wide = new Vector3(s * 0.13f, 0.09f, 0f), keel = new Vector3(0f, -0.05f, -0.22f), keel2 = new Vector3(0f, -0.05f, 0.20f);
                pen.Quad(keel, stern, wide, keel2).Quad(keel2, wide, stern, keel).Triangle(keel2, wide, bow).Triangle(bow, wide, keel2);
            }
            pen.Paint(Pen.Shade(wood, 0.7f)).Quad(new Vector3(-0.09f, 0.075f, -0.28f), new Vector3(-0.125f, 0.075f, 0f), new Vector3(0.125f, 0.075f, 0f), new Vector3(0.09f, 0.075f, -0.28f)).Triangle(new Vector3(-0.125f, 0.075f, 0f), new Vector3(0f, 0.10f, 0.34f), new Vector3(0.125f, 0.075f, 0f));
            pen.Paint(wood).Tube(new Vector3(0f, 0.05f, 0.04f), new Vector3(0f, 0.66f, 0.04f), 0.012f, 0.008f, 5);
            Vector3 a = new Vector3(0f, 0.16f, 0.02f), b = new Vector3(0f, 0.63f, 0.03f), c = new Vector3(0.05f, 0.16f, -0.30f);
            pen.Paint(sail).Triangle(a, b, c).Triangle(c, b, a);
        }

        /// <summary>The sky, the sun, the dust, and the water.</summary>
        static void Lap(Transform root, string set)
        {
            if (set != Shore && set != Ebbing && set != Seabed) return;
            bool few = PhoneGraphics.Sparing;
            void Drifts(Color colour, string name, int most, Vector3 middle, Vector3 size, float falling = 0f) => Motes.Begin(root, colour, most, name).Drift(few ? most / 3 : most, new Bounds(middle, size), falling);
            if (set == Shore)
            {
                Sky(root, (0f, 0x24404E), (0.5f, 0xE9C9A0), (0.525f, 0xBFC3B8), (0.58f, 0x7FA6BC), (0.70f, 0x44759E), (0.85f, 0x234A78), (1f, 0x122A50));
                Glow(root, new Color(1f, 0.74f, 0.42f), 22f, 0.22f);
                Drifts(Spray, "Spray", 90, new Vector3(0f, 2f, -10f), new Vector3(40f, 4f, 12f));
            }
            if (set == Ebbing)
            {
                Sky(root, (0f, 0x4A3A30), (0.5f, 0xDDA874), (0.53f, 0xB58E76), (0.60f, 0x86756F), (0.72f, 0x5A5662), (0.86f, 0x363A4C), (1f, 0x1C2032));
                Glow(root, new Color(1f, 0.58f, 0.26f), 24f, 0.30f);
                Drifts(Signal, "Signals", 50, new Vector3(0f, 7f, -34f), new Vector3(60f, 10f, 14f));
                Drifts(Dust, "Dust", 120, new Vector3(0f, 2.5f, 0f), new Vector3(34f, 5f, 26f));
            }
            if (set == Seabed)
            {
                Sky(root, (0f, 0x5A2A1A), (0.5f, 0xD08A5C), (0.54f, 0xB0694A), (0.63f, 0x844A3C), (0.78f, 0x4E2E30), (1f, 0x24161E));
                Glow(root, new Color(1f, 0.46f, 0.20f), 28f, 0.34f);
                Drifts(Dust, "Dust", 700, new Vector3(0f, 4f, 0f), new Vector3(40f, 9f, 34f), 0.25f);
            }
            Tide.Begin(root, set);
        }
    }

    /// <summary>The sea of Mars, what floats on it, and what can be heard of it. It goes down a step whenever it is told to, and never comes back up.</summary>
    public class Tide : MonoBehaviour
    {
        /// <summary>How high it stands in each place, one step after the other. In the last one it is how wide the pool still is.</summary>
        static float[] Steps(string set) => set == NightmareSets.Shore ? new[] { -0.30f } : set == NightmareSets.Ebbing ? new[] { -0.42f, -1.75f, -2.95f } : new[] { 1f, 0f };

        readonly List<Transform> boats = new List<Transform>();
        Transform water;
        AudioSource sound;
        string set;
        float[] steps;
        int step;
        float level, from, since, takes = -1f, time;

        public static Tide Begin(Transform root, string set)
        {
            var t = new GameObject("The sea").AddComponent<Tide>();
            t.transform.SetParent(root, false);
            t.set = set;
            t.steps = Steps(set);
            t.Draw();
            t.sound = t.gameObject.AddComponent<AudioSource>();
            t.sound.playOnAwake = false;
            t.sound.loop = true;
            t.sound.volume = 0f;
            t.sound.clip = Sounds.Waves();
            t.Rest();
            return t;
        }

        static Transform Part(Transform under, string name, System.Action<Pen> draw)
        {
            var o = new GameObject(name).transform;
            o.SetParent(under, false);
            var pen = new Pen().Seed(name.Length * 91);
            draw(pen);
            Shown.Under(o, pen, name, false);
            return o;
        }

        void Draw()
        {
            if (set == NightmareSets.Seabed)
                water = Part(transform, "The last of it", pen =>
                {
                    const int Round = 26;
                    Vector3 P(int i, float r) { float a = i % Round / (float)Round * Mathf.PI * 2f; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * r * (0.92f + 0.10f * Mathf.Sin(a * 3f + 1f)); }
                    for (int i = 0; i < Round; i++)
                    {
                        pen.Paint(Pen.Shade(Items.Hex(0x3E7488), pen.Next(0.9f, 1.1f))).Triangle(Vector3.zero, P(i, 0.62f), P(i + 1, 0.62f));
                        pen.Paint(Pen.Shade(Items.Hex(0x5C8C98), pen.Next(0.9f, 1.1f))).Quad(P(i, 0.62f), P(i, 0.86f), P(i + 1, 0.86f), P(i + 1, 0.62f));
                    }
                });
            else
                water = Part(transform, "Sea", pen =>
                {
                    bool blue = set == NightmareSets.Shore;
                    Color near = Items.Hex(blue ? 0x3F8C9C : 0x55786F), deep = Items.Hex(blue ? 0x1F5478 : 0x3A5560);
                    const float Step = 4.5f;
                    // It moves as one, so all of its unevenness is drawn into it
                    float High(float x, float z) => 0.11f * Mathf.Sin(x * 0.83f + z * 0.41f) + 0.09f * Mathf.Sin(z * 1.27f - x * 0.36f);
                    for (int i = -30; i < 30; i++)
                        for (int k = 0; k < 40; k++)
                        {
                            float x = i * Step, z = 5f - (k + 1) * Step;
                            Vector3 P(float u, float v) => new Vector3(u, High(u, v), v);
                            pen.Paint(Pen.Shade(Color.Lerp(near, deep, Mathf.Clamp01(k / 11f)), pen.Next(0.88f, 1.12f)));
                            pen.Triangle(P(x, z), P(x, z + Step), P(x + Step, z + Step));
                            pen.Paint(Pen.Shade(Color.Lerp(near, deep, Mathf.Clamp01(k / 11f)), pen.Next(0.88f, 1.12f)));
                            pen.Triangle(P(x, z), P(x + Step, z + Step), P(x + Step, z));
                        }
                    // The road that a low sun makes
                    pen.Shine(blue ? new Color(1f, 0.80f, 0.52f) : new Color(0.86f, 0.56f, 0.32f));
                    for (int i = 0; i < 150; i++)
                    {
                        float far = pen.Next(), z = -14f - 130f * far, x = 0.30f * -z + pen.Next(-1f, 1f) * (2.2f + 9f * far), wide = pen.Next(0.35f, 1.3f) * (0.6f + 1.6f * far);
                        pen.Quad(new Vector3(x - wide, 0.24f, z - 0.05f - 0.10f * far), new Vector3(x - wide * 0.8f, 0.24f, z + 0.05f + 0.10f * far), new Vector3(x + wide * 0.8f, 0.24f, z + 0.05f + 0.10f * far), new Vector3(x + wide, 0.24f, z - 0.05f - 0.10f * far));
                    }
                });
            // One is red and the other is blue, like the two who made them
            foreach (var colour in new[] { Items.Hex(0xA8232A), Items.Hex(0x2C62B0) }) boats.Add(Part(transform, "Boat", pen => NightmareSets.DrawBoat(pen, colour)));
        }

        /// <summary>It goes down to the next step, and takes so many seconds for it.</summary>
        public void Ebb(float seconds)
        {
            if (step + 1 >= steps.Length) return;
            step++;
            from = level;
            since = 0f;
            takes = Mathf.Max(0.1f, seconds);
        }

        /// <summary>The way it was when this place was first seen.</summary>
        public void Rest()
        {
            step = 0;
            takes = -1f;
            level = steps[0];
            Settle();
        }

        void OnEnable()
        {
            if (steps == null) return;
            Rest();
            if (sound != null && set != NightmareSets.Seabed) sound.Play();
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            time += dt;
            if (takes > 0f)
            {
                since += dt;
                level = Mathf.Lerp(from, steps[step], Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(since / takes)));
                if (since >= takes) takes = -1f;
            }
            Settle();
            if (sound == null || set == NightmareSets.Seabed) return;
            // The further out it is, the less of it there is to hear.
            if (!sound.isPlaying) sound.Play();
            sound.volume = 0.42f * Mathf.InverseLerp(-3.1f, -0.3f, level) * GameSettings.Master * GameSettings.Effects;
        }

        void Settle()
        {
            if (set == NightmareSets.Seabed)
            {
                water.localPosition = NightmareSets.PoolAt;
                water.localScale = new Vector3(Mathf.Max(level, 0.001f), 1f, Mathf.Max(level, 0.001f));
                water.gameObject.SetActive(level > 0.01f);
                // They lie where the water left them.
                boats[0].localPosition = new Vector3(-1.75f, 0.09f, 0.55f); boats[0].localRotation = Quaternion.Euler(8f, 34f, 38f);
                boats[1].localPosition = new Vector3(-2.35f, 0.07f, 0.95f); boats[1].localRotation = Quaternion.Euler(-6f, -58f, -44f);
                return;
            }
            float swell = 0.05f * Mathf.Sin(time * 1.1f);
            water.localPosition = new Vector3(0.9f * Mathf.Sin(time * 0.31f), level + swell, 0.7f * Mathf.Sin(time * 0.43f + 1f));
            for (int i = 0; i < boats.Count; i++)
            {
                var at = NightmareSets.Boats[i];
                float ground = NightmareSets.Beach_(at.x, at.z) + 0.08f, up = level + swell + 0.07f;
                bool afloat = up > ground;
                float lies = Mathf.Clamp01((ground - up) * 6f);
                boats[i].localPosition = new Vector3(at.x, Mathf.Max(ground, up), at.z);
                boats[i].localRotation = Quaternion.Euler(afloat ? 5f * Mathf.Sin(time * 1.3f + i) : 4f, 28f + i * 34f + (afloat ? 9f * Mathf.Sin(time * 0.4f + i * 2f) : 0f), (i == 0 ? 34f : -38f) * lies + (afloat ? 7f * Mathf.Sin(time * 1.7f + i * 1.4f) : 0f));
            }
        }
    }
}
