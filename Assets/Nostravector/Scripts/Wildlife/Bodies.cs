using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>The measures of an animal on four legs, in metres. Half widths and half heights where a body part is thick.</summary>
    public class Beast
    {
        public float len = 1.2f, wide = 0.2f, deep = 0.24f, leg = 0.6f, shank = 0.03f, thigh = 1f;
        public float neck = 0.4f, neckUp = 45f, neckWide = 0.55f, head = 0.32f, headWide = 0.09f, headDown = 25f, snout = 0.55f;
        public float tail = 0.4f, tailWide = 0.02f, tailDown = 70f, ears = 0.12f, earWide = 0.4f, earOut = 0.5f;
        /// <summary>How much higher the shoulders are than the hips, how far the belly is drawn in, and what rises from the back.</summary>
        public float slope, waist = 0.12f, hump, humpAt = 0.72f, humpLong = 0.2f;
        public int humps = 1;
        /// <summary>deer, cow, ram, antelope, giraffe, goat or empty.</summary>
        public string horns = "";
        public float horn = 0.3f;
        /// <summary>plain, spots, rosettes, stripes, zebra, patches, blotches, panda, legs.</summary>
        public string coat = "plain";
        public Color fur, dark, belly, points = new Color(0.10f, 0.08f, 0.07f);
        public Color? mane;
        /// <summary>1 for a lion\u2019s, less for the short one of a horse.</summary>
        public float maneSize = 0.3f;
        public bool paws, bushy, tuft, trunk, sprawls, wool;
    }

    /// <summary>Draws the bodies of the animals. The nose points to +z, the feet stand at y 0.</summary>
    public static class Bodies
    {
        static readonly Color Eye = new Color(0.03f, 0.02f, 0.02f), Horn = new Color(0.42f, 0.36f, 0.27f), Hoof = new Color(0.13f, 0.11f, 0.10f);

        /// <summary>Soft spots between 0 and 1, the same on every machine.</summary>
        static float Noise(float x, float y)
        {
            float Corner(int i, int k) { uint h = (uint)(i * 374761393 + k * 668265263); h = (h ^ (h >> 13)) * 1274126177u; return ((h ^ (h >> 16)) & 0xFFFF) / 65535f; }
            int a = Mathf.FloorToInt(x), b = Mathf.FloorToInt(y);
            float u = x - a, v = y - b;
            u = u * u * (3f - 2f * u); v = v * v * (3f - 2f * v);
            return Mathf.Lerp(Mathf.Lerp(Corner(a, b), Corner(a + 1, b), u), Mathf.Lerp(Corner(a, b + 1), Corner(a + 1, b + 1), u), v);
        }
        static Color Mix(Color a, Color b, float t) => Color.Lerp(a, b, t);

        static Flesh.Coat Coat(Beast b, float middle)
        {
            // Small animals have small spots.
            float fine = Mathf.Max(1.2f / b.len, 0.7f);
            return (p, n) =>
            {
                float grain = 0.93f + 0.14f * Noise(p.x * 9f + p.y * 5f, p.z * 9f);
                float under = Mathf.InverseLerp(-0.25f, -0.75f, n.y) * (p.y > b.leg * 0.8f ? 1f : 0.35f);
                var c = b.fur;
                switch (b.coat)
                {
                    case "spots":
                        if (Noise(p.z * 12f * fine + p.x * 3f, p.y * 12f * fine) > 0.60f) c = b.dark;
                        break;
                    case "rosettes":
                    {
                        float ring = Noise(p.z * 11f * fine + p.x * 2f, p.y * 11f * fine + p.x * 2f);
                        if (ring > 0.56f && ring < 0.70f) c = b.dark; else if (ring >= 0.70f) c = Mix(b.fur, b.dark, 0.3f);
                        break;
                    }
                    case "stripes":
                        if (Mathf.Sin(p.z * 26f * fine + Noise(p.y * 6f * fine, p.z * 2f * fine) * 5f) > 0.62f && n.y > -0.7f) c = b.dark;
                        break;
                    case "zebra":
                        // Across the body, around the legs.
                        if (Mathf.Sin((p.y < b.leg * 0.95f ? p.y * 44f : p.z * 30f + p.y * 6f) + Noise(p.y * 4f, p.z * 4f) * 3f) > 0f && under < 0.6f) c = b.dark;
                        break;
                    case "patches":
                    {
                        float net = Mathf.Abs(Noise(p.z * 5.5f, p.y * 5.5f + p.x) - 0.5f);
                        c = net > 0.055f && p.y > b.leg * 0.45f ? b.dark : b.fur;
                        break;
                    }
                    case "blotches":
                        if (Noise(p.z * 2.3f + 5.2f, p.y * 2.6f + p.x * 1.2f) > 0.54f && p.y > b.leg * 0.7f) c = b.dark;
                        break;
                    case "panda":
                        if (p.y < b.leg * 1.05f || p.z > b.len * 0.18f && p.z < b.len * 0.40f) c = b.dark;
                        break;
                    case "legs":
                        c = Mix(b.dark, b.fur, Mathf.InverseLerp(b.leg * 0.35f, b.leg * 0.85f, p.y));
                        break;
                }
                c = Mix(c, b.belly, under * 0.85f);
                // The back is a little darker than the flanks.
                float shade = grain * Mathf.Lerp(1f, 0.88f, Mathf.InverseLerp(0.4f, 1f, n.y));
                return new Color(c.r * shade, c.g * shade, c.b * shade);
            };
        }

        // ------------------------------------------------------------ on four legs

        public static Flesh Quad(Beast b, bool plain = false)
        {
            var f = new Flesh();
            int sides = plain ? 9 : 14, rows = plain ? 11 : b.coat == "plain" || b.coat == "legs" ? 16 : 30;
            float middle = b.leg + b.deep * 0.85f;
            int body = f.Add("Body", -1, new Vector3(0f, middle, 0f));
            var coat = Coat(b, middle);
            float Lift(float z) => middle + b.slope * (z / b.len);

            // From the rump to the chest, on along the neck and over the head to the nose.
            var rings = new List<Flesh.Ring>();
            float Bulge(float u)
            {
                float most = 0f;
                for (int i = 0; i < b.humps; i++) { float at = b.humps == 1 ? b.humpAt : 0.34f + 0.36f * i, d = (u - at) / b.humpLong; most = Mathf.Max(most, Mathf.Exp(-d * d * 2.2f)); }
                return most * b.hump;
            }
            for (int i = 0; i <= rows; i++)
            {
                float u = i / (float)rows, z = (u - 0.5f) * b.len, end = Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow(Mathf.InverseLerp(0.22f, 0f, u), 2.4f) * 0.86f));
                float tuck = 1f - b.waist * Mathf.Exp(-Mathf.Pow((u - 0.33f) / 0.2f, 2f)), chest = 1f + 0.07f * Mathf.Exp(-Mathf.Pow((u - 0.72f) / 0.2f, 2f)), front = Mathf.Lerp(1f, 0.80f, Mathf.InverseLerp(0.82f, 1f, u));
                float up = Bulge(u), high = b.deep * end * tuck * chest * front + up * 0.5f;
                rings.Add(new Flesh.Ring(new Vector3(0f, Lift(z) + up * 0.5f + b.deep * (1f - tuck) * 0.7f + b.deep * (1f - end) * 0.35f, z), b.wide * end * Mathf.Lerp(1f, tuck, 0.5f) * front * (up > 0f ? Mathf.Lerp(1f, 0.86f, up / Mathf.Max(b.hump, 0.01f)) : 1f), high, body));
            }
            float a = b.neckUp * Mathf.Deg2Rad;
            Vector3 root = new Vector3(0f, Lift(b.len * 0.5f) + b.deep * 0.18f, b.len * 0.5f), way = new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)), top = root + way * b.neck;
            int neck = f.Add("Neck", body, root - new Vector3(0f, 0f, b.wide * 0.3f)), head = f.Add("Head", neck, top);
            int bends = plain ? 3 : b.coat == "plain" ? 4 : 8;
            for (int i = 1; i <= bends; i++)
            {
                float t = i / (bends + 1f), thick = Mathf.Lerp(b.neckWide * 1.25f, b.neckWide * 0.72f, t);
                var at = root + Vector3.Lerp(Vector3.forward * (b.neck * t * 0.9f), way * (b.neck * t), Mathf.Clamp01(t * 1.5f));
                rings.Add(new Flesh.Ring(at, Mathf.Lerp(b.wide * 0.72f, b.headWide * 0.8f, t) * Mathf.Lerp(1f, thick / b.neckWide, 0.5f), Mathf.Lerp(b.deep * 0.80f * b.neckWide * 1.5f, b.headWide * 1.1f, Mathf.Sqrt(t)), body, neck, Mathf.Clamp01(t * 1.6f)));
            }
            Head(f, b, rings, top, head, neck);
            f.Loft(rings, sides, (p, n) => FaceOf(b, coat, p, n, top));

            // Legs
            foreach (bool front in new[] { true, false })
                foreach (int s in new[] { -1, 1 })
                {
                    float z = front ? b.len * 0.36f : -b.len * 0.37f, x = s * b.wide * (b.sprawls ? 1.05f : 0.60f), hip = Lift(z) - b.deep * 0.05f, knee = hip * 0.50f;
                    float bend = b.leg * (b.trunk ? 0.02f : front ? -0.03f : 0.09f), hock = b.leg * (b.trunk ? 0f : front ? 0.02f : -0.09f), k = b.shank, big = front ? 0.85f : 1.12f;
                    string name = (front ? "Fore" : "Hind") + (s < 0 ? "L" : "R");
                    int upper = f.Add(name, body, new Vector3(x, hip, z)), lower = f.Add(name + "2", upper, new Vector3(x, knee, z + bend));
                    float foot = b.sprawls ? s * b.wide * 0.35f : 0f, sole = b.paws ? k * 1.35f : k * 1.2f;
                    var leg = new List<Flesh.Ring>
                    {
                        new Flesh.Ring(new Vector3(x * 0.92f, hip + b.deep * 0.28f, z), b.wide * 0.30f * b.thigh, b.deep * 0.50f * big * b.thigh, body, upper, 0.6f),
                        new Flesh.Ring(new Vector3(x, Mathf.Lerp(hip, knee, 0.35f), z + bend * 0.3f), Mathf.Max(b.wide * 0.30f * b.thigh, k * 1.5f), Mathf.Max(b.deep * 0.46f * big * b.thigh, k * 1.8f), upper),
                        new Flesh.Ring(new Vector3(x + foot * 0.4f, Mathf.Lerp(hip, knee, 0.75f), z + bend * 0.8f), Mathf.Lerp(k * 1.5f, b.wide * 0.2f, 0.3f), Mathf.Lerp(k * 1.9f, b.deep * 0.28f, 0.3f), upper),
                        new Flesh.Ring(new Vector3(x + foot * 0.6f, knee, z + bend), k * 1.35f, k * 1.55f, upper, lower, 0.5f),
                        new Flesh.Ring(new Vector3(x + foot * 0.8f, knee * 0.55f, z + hock), k * 1.02f, k * 1.12f, lower),
                        new Flesh.Ring(new Vector3(x + foot, knee * 0.20f, z + hock * 0.6f), k * 0.92f, k * 0.98f, lower),
                        new Flesh.Ring(new Vector3(x + foot, Mathf.Min(sole * 1.1f, knee * 0.14f), z + hock * 0.35f + (b.paws ? k * 0.7f : k * 0.15f)), sole, sole * (b.paws ? 1.5f : 1.1f), lower),
                        new Flesh.Ring(new Vector3(x + foot, 0.004f, z + hock * 0.35f + (b.paws ? k * 1.0f : k * 0.25f)), sole * 1.03f, sole * (b.paws ? 1.6f : 1.18f), lower)
                    };
                    bool hoofs = !b.paws;
                    f.Loft(leg, plain ? 6 : 9, (p, n) => hoofs && p.y < k * 1.7f ? Hoof : coat(p, n));
                }

            // Tail
            var from = new Vector3(0f, Lift(-b.len * 0.5f) + b.deep * 0.42f, -b.len * 0.485f);
            float d = b.tailDown * Mathf.Deg2Rad;
            var hang = new Vector3(0f, -Mathf.Sin(d), -Mathf.Cos(d));
            int tail = f.Add("Tail", body, from), tip = f.Add("Tail2", tail, from + hang * (b.tail * 0.5f));
            var parts = new List<Flesh.Ring>();
            for (int i = 0; i <= 5; i++)
            {
                float t = i / 5f, r = b.bushy ? b.tailWide * (0.55f + 1.5f * Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.8f))) : b.tailWide * Mathf.Lerp(1f, b.sprawls ? 0.12f : 0.6f, t);
                parts.Add(new Flesh.Ring(from + hang * (b.tail * t) + new Vector3(0f, 0f, b.sprawls ? b.deep * 0.6f * (1f - t) : 0f), r, r * (b.sprawls ? 0.8f : 1f), tail, tip, Mathf.Clamp01((t - 0.3f) * 2.5f)));
            }
            f.Loft(parts, 7, (p, n) => b.bushy && (p - from).magnitude > b.tail * 0.75f ? Mix(coat(p, n), b.points, 0.7f) : coat(p, n));
            if (b.tuft) f.Egg(from + hang * b.tail, new Vector3(b.tailWide * 2.4f, b.tailWide * 4f, b.tailWide * 2.4f), tip, (_, _) => b.mane ?? b.points, 7, 5);
            return f;
        }

        /// <summary>The nose, and where a face is lighter or darker than the rest.</summary>
        static Color FaceOf(Beast b, Flesh.Coat coat, Vector3 p, Vector3 n, Vector3 top)
        {
            float along = Along(b, p - top) / b.head;
            if (b.coat == "panda" && along > -0.2f) { var white = b.fur; return along > 1.02f ? b.points : along > 0.42f && along < 0.62f && n.y > 0.05f && Mathf.Abs(n.x) > 0.45f ? b.dark : white; }
            if (p.z < top.z - b.headWide || along < 0f) return coat(p, n);
            if (along > 1.02f) return b.points;
            if (along > 0.74f) return Mix(coat(p, n), b.coat == "zebra" ? b.dark : b.belly, 0.75f);
            return coat(p, n);
        }

        static Vector3 Nose(Beast b) { float h = b.headDown * Mathf.Deg2Rad; return new Vector3(0f, -Mathf.Sin(h), Mathf.Cos(h)); }
        static float Along(Beast b, Vector3 p) => Vector3.Dot(p, Nose(b));

        static void Head(Flesh f, Beast b, List<Flesh.Ring> rings, Vector3 top, int head, int neck)
        {
            var way = Nose(b);
            var up = new Vector3(0f, way.z, -way.y);
            float w = b.headWide, m = b.snout;
            Vector3 At(float t, float y = 0f) => top + way * (b.head * t) + up * (w * y);
            rings.Add(new Flesh.Ring(At(0.02f, 0.05f), w * 0.92f, w * 1.10f, neck, head, 0.7f));
            rings.Add(new Flesh.Ring(At(0.18f, 0.08f), w, w * 1.12f, head));
            rings.Add(new Flesh.Ring(At(0.36f, 0.03f), w * 0.97f, w * 1.02f, head));
            rings.Add(new Flesh.Ring(At(0.52f, -0.08f), w * Mathf.Lerp(m, 0.95f, 0.35f), w * Mathf.Lerp(m, 0.95f, 0.35f), head));
            rings.Add(new Flesh.Ring(At(0.70f, -0.15f), w * m, w * m * 0.95f, head));
            rings.Add(new Flesh.Ring(At(0.90f, -0.18f), w * m * 0.95f, w * m * 0.86f, head));
            rings.Add(new Flesh.Ring(At(1.00f, -0.18f), w * m * 0.70f, w * m * 0.60f, head));
            rings.Add(new Flesh.Ring(At(1.03f, -0.10f), w * m * 0.34f, w * m * 0.30f, head));

            foreach (int s in new[] { -1, 1 })
            {
                f.Egg(At(0.44f, 0.42f) + Vector3.right * (s * w * 0.80f), Vector3.one * Mathf.Max(w * 0.15f, 0.008f), head, (_, n) => n.y > 0.75f ? new Color(0.75f, 0.75f, 0.78f) : Eye, 6, 4);
                Vector3 foot = At(0.06f, 0.75f) + Vector3.right * (s * w * 0.62f), tip = foot + (up * (1f - b.earOut) + Vector3.right * (s * b.earOut) - way * 0.15f).normalized * b.ears;
                f.Leaf(head, foot, tip, b.ears * b.earWide, b.ears * 0.07f + 0.003f, way * 0.5f + Vector3.right * (s * 0.5f * (1f - b.earOut)) + up * (-0.3f * b.earOut), b.coat == "panda" ? b.dark : b.fur, b.coat == "panda" ? b.dark : Mix(b.belly, new Color(0.7f, 0.5f, 0.45f), 0.3f), b.trunk ? 0.15f : 0.5f);
                Horns(f, b, head, At(0.12f, 0.95f) + Vector3.right * (s * w * 0.42f), up, way, s);
            }
            if (b.trunk)
            {
                Vector3 nose = At(0.92f, -0.1f), low = new Vector3(0f, b.leg * 0.18f, nose.z + b.head * 0.18f);
                int trunk = f.Add("Trunk", head, nose), end = f.Add("Trunk2", trunk, Vector3.Lerp(nose, low, 0.5f));
                var parts = new List<Flesh.Ring>();
                for (int i = 0; i <= 8; i++) { float t = i / 8f, r = Mathf.Lerp(w * m * 0.92f, w * 0.20f, Mathf.Sqrt(t)); parts.Add(new Flesh.Ring(Vector3.Lerp(nose, low, t) + Vector3.forward * (Mathf.Sin(t * Mathf.PI) * b.head * 0.22f), r, r, trunk, end, Mathf.Clamp01(t * 2f - 0.6f))); }
                f.Loft(parts, 9, (p, _) => Mix(b.fur, b.dark, 0.25f + 0.25f * Mathf.Sin(p.y * 46f)));
                foreach (int s in new[] { -1, 1 })
                {
                    var foot = At(0.70f, -0.55f) + Vector3.right * (s * w * 0.52f);
                    f.Tube(head, new Color(0.90f, 0.86f, 0.74f), w * 0.17f, w * 0.04f, 7, foot, foot + new Vector3(s * w * 0.15f, -b.head * 0.42f, b.head * 0.34f), foot + new Vector3(s * w * 0.12f, -b.head * 0.44f, b.head * 0.86f));
                }
            }
            if (b.mane.HasValue)
            {
                var m1 = b.mane.Value;
                var root = f.bones[neck].at;
                if (b.maneSize >= 0.9f)
                    f.Loft(new[]
                    {
                        new Flesh.Ring(root + new Vector3(0f, 0f, -b.wide * 0.6f), b.wide * 0.75f, b.deep * 0.92f, 0), new Flesh.Ring(root + new Vector3(0f, b.deep * 0.02f, -b.wide * 0.1f), b.wide * 1.18f, b.deep * 1.32f, 0, neck, 0.5f),
                        new Flesh.Ring(Vector3.Lerp(root, top, 0.55f), b.wide * 1.22f, b.deep * 1.28f, neck), new Flesh.Ring(Vector3.Lerp(root, top, 0.98f), b.wide * 1.02f, b.deep * 1.06f, neck, head, 0.6f), new Flesh.Ring(top + way * (b.head * 0.20f), w * 1.12f, w * 1.25f, head)
                    }, 14, (p, n) => { float t = 0.72f + 0.5f * Noise(p.x * 26f + p.z * 12f, p.y * 26f); return new Color(m1.r * t, m1.g * t, m1.b * t); });
                else
                {
                    // A ridge of hair from between the ears down to the shoulders, along the back of the neck.
                    var ridge = new List<Flesh.Ring>();
                    var back = Backs(rings, neck);
                    for (int i = 0; i <= 5; i++)
                    {
                        float t = i / 5f, h = b.neck * b.maneSize * (0.35f + 0.65f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 0.8f + 0.2f)));
                        var at = back[Mathf.Min((int)(t * (back.Count - 1)), back.Count - 2)];
                        at = Vector3.Lerp(at, back[Mathf.Min((int)(t * (back.Count - 1)) + 1, back.Count - 1)], t * (back.Count - 1) - Mathf.Min((int)(t * (back.Count - 1)), back.Count - 2));
                        ridge.Add(new Flesh.Ring(at, w * 0.22f, h, t < 0.25f ? head : neck, t < 0.25f ? neck : 0, t < 0.25f ? 0.4f : Mathf.Clamp01(t * 1.4f - 0.6f)));
                    }
                    f.Loft(ridge, 7, (p, _) => { float t = 0.8f + 0.4f * Noise(p.z * 30f, p.y * 30f); return new Color(m1.r * t, m1.g * t, m1.b * t); });
                }
            }
        }

        /// <summary>Points along the back of the neck, from the head down to the shoulders.</summary>
        static List<Vector3> Backs(List<Flesh.Ring> rings, int neck)
        {
            var points = new List<Vector3>();
            int last = rings.FindLastIndex(r => r.b == neck && r.a == 0) + 2, first = rings.FindIndex(r => r.b == neck) - 2;
            for (int i = Mathf.Min(last, rings.Count - 2); i >= first; i--)
            {
                var along = (rings[i + 1].at - rings[i - 1].at).normalized;
                points.Add(rings[i].at + Vector3.Cross(along, Vector3.right) * (rings[i].high * 0.92f));
            }
            return points;
        }

        static void Horns(Flesh f, Beast b, int head, Vector3 foot, Vector3 up, Vector3 way, int s)
        {
            var side = Vector3.right * s;
            float h = b.horn;
            Vector3 P(float x, float y, float z) => foot + side * (x * h) + up * (y * h) + way * (z * h);
            switch (b.horns)
            {
                case "antelope": f.Tube(head, Hoof, h * 0.07f, h * 0.015f, 6, P(0f, 0f, 0f), P(0.10f, 0.4f, -0.16f), P(0.22f, 0.75f, -0.22f), P(0.16f, 1f, -0.12f)); break;
                case "cow": f.Tube(head, Horn, h * 0.15f, h * 0.03f, 7, P(0f, -0.1f, 0f), P(0.5f, -0.06f, 0f), P(0.88f, 0.12f, 0.05f), P(0.95f, 0.5f, 0.12f)); break;
                case "goat": f.Tube(head, Horn, h * 0.11f, h * 0.025f, 6, P(0f, 0f, 0f), P(0.08f, 0.55f, -0.15f), P(0.16f, 0.88f, -0.5f), P(0.22f, 0.85f, -0.92f)); break;
                case "ram": f.Tube(head, Horn, h * 0.24f, h * 0.05f, 8, P(0f, 0f, 0f), P(0.35f, 0.25f, -0.35f), P(0.62f, -0.1f, -0.65f), P(0.75f, -0.55f, -0.35f), P(0.78f, -0.62f, 0.05f), P(0.9f, -0.35f, 0.25f)); break;
                case "giraffe": f.Tube(head, b.dark, h * 0.16f, h * 0.20f, 6, P(0f, 0f, 0f), P(0.05f, 0.5f, -0.1f), P(0.05f, 1f, -0.18f)); break;
                case "deer":
                {
                    var bone = new Color(0.50f, 0.40f, 0.28f);
                    f.Tube(head, bone, h * 0.055f, h * 0.02f, 6, P(0f, 0f, 0f), P(0.28f, 0.32f, -0.28f), P(0.48f, 0.68f, -0.24f), P(0.40f, 1f, -0.05f));
                    f.Tube(head, bone, h * 0.04f, h * 0.012f, 5, P(0.05f, 0.05f, -0.03f), P(0.12f, 0.18f, 0.18f), P(0.14f, 0.36f, 0.30f));
                    f.Tube(head, bone, h * 0.04f, h * 0.012f, 5, P(0.30f, 0.36f, -0.28f), P(0.44f, 0.48f, -0.08f), P(0.46f, 0.66f, 0.04f));
                    f.Tube(head, bone, h * 0.035f, h * 0.012f, 5, P(0.47f, 0.66f, -0.24f), P(0.66f, 0.80f, -0.30f), P(0.74f, 0.98f, -0.26f));
                    break;
                }
                case "moose":
                {
                    var bone = new Color(0.50f, 0.42f, 0.30f);
                    f.Tube(head, bone, h * 0.06f, h * 0.06f, 6, P(0f, 0f, 0f), P(0.35f, 0.08f, -0.05f), P(0.55f, 0.2f, -0.08f));
                    f.Leaf(head, P(0.45f, 0.12f, -0.06f), P(1.15f, 0.72f, -0.30f), h * 0.34f, h * 0.03f, way, bone, null, 0.1f);
                    for (int i = 0; i < 4; i++) f.Tube(head, bone, h * 0.035f, h * 0.01f, 5, P(0.72f + 0.12f * i, 0.32f + 0.12f * i, 0.12f - 0.16f * i), P(0.92f + 0.14f * i, 0.52f + 0.16f * i, 0.26f - 0.24f * i));
                    break;
                }
            }
        }

        // ------------------------------------------------------------ hopping, on two legs, and on the belly

        public static Flesh Kangaroo(Color fur, Color belly, bool plain = false)
        {
            var f = new Flesh();
            var b = new Beast { fur = fur, belly = belly, dark = fur, headWide = 0.075f, head = 0.24f, headDown = 18f, snout = 0.5f, ears = 0.19f, earWide = 0.26f, earOut = 0.25f, leg = 0.2f, neck = 0.2f };
            Flesh.Coat coat = (p, n) => { float t = 0.92f + 0.16f * Noise(p.x * 9f, p.z * 9f + p.y * 6f); var c = Mix(fur, belly, Mathf.InverseLerp(0.2f, 0.8f, n.z - n.y * 0.6f) * (p.z > -0.1f ? 0.8f : 0f)); return new Color(c.r * t, c.g * t, c.b * t); };
            int body = f.Add("Body", -1, new Vector3(0f, 0.62f, -0.05f)), neck = f.Add("Neck", body, new Vector3(0f, 1.10f, 0.20f)), top = f.Add("Head", neck, new Vector3(0f, 1.32f, 0.27f));
            var rings = new List<Flesh.Ring>
            {
                new Flesh.Ring(new Vector3(0f, 0.40f, -0.30f), 0.10f, 0.10f, body), new Flesh.Ring(new Vector3(0f, 0.47f, -0.22f), 0.19f, 0.21f, body), new Flesh.Ring(new Vector3(0f, 0.60f, -0.10f), 0.22f, 0.25f, body), new Flesh.Ring(new Vector3(0f, 0.76f, 0f), 0.19f, 0.21f, body),
                new Flesh.Ring(new Vector3(0f, 0.92f, 0.09f), 0.16f, 0.17f, body), new Flesh.Ring(new Vector3(0f, 1.05f, 0.17f), 0.13f, 0.14f, body, neck, 0.3f), new Flesh.Ring(new Vector3(0f, 1.18f, 0.23f), 0.085f, 0.095f, body, neck, 0.9f), new Flesh.Ring(new Vector3(0f, 1.27f, 0.26f), 0.075f, 0.085f, neck)
            };
            Head(f, b, rings, f.bones[top].at, top, neck);
            f.Loft(rings, plain ? 9 : 13, (p, n) => FaceOf(b, coat, p, n, f.bones[top].at));
            foreach (int s in new[] { -1, 1 })
            {
                string side = s < 0 ? "L" : "R";
                int thigh = f.Add("Hind" + side, body, new Vector3(s * 0.15f, 0.55f, -0.12f)), shin = f.Add("Hind" + side + "2", thigh, new Vector3(s * 0.17f, 0.36f, 0.14f));
                f.Loft(new[]
                {
                    new Flesh.Ring(new Vector3(s * 0.13f, 0.68f, -0.16f), 0.07f, 0.14f, body, thigh, 0.7f), new Flesh.Ring(new Vector3(s * 0.16f, 0.52f, -0.04f), 0.09f, 0.17f, thigh), new Flesh.Ring(new Vector3(s * 0.17f, 0.38f, 0.12f), 0.055f, 0.08f, thigh, shin, 0.4f),
                    new Flesh.Ring(new Vector3(s * 0.17f, 0.22f, -0.02f), 0.035f, 0.045f, shin), new Flesh.Ring(new Vector3(s * 0.17f, 0.07f, -0.12f), 0.032f, 0.036f, shin), new Flesh.Ring(new Vector3(s * 0.17f, 0.03f, 0.02f), 0.04f, 0.03f, shin), new Flesh.Ring(new Vector3(s * 0.17f, 0.02f, 0.24f), 0.03f, 0.02f, shin)
                }, 8, (p, n) => p.y < 0.05f ? Mix(fur, Hoof, 0.6f) : coat(p, n));
                int arm = f.Add("Fore" + side, body, new Vector3(s * 0.13f, 1.00f, 0.18f)), hand = f.Add("Fore" + side + "2", arm, new Vector3(s * 0.15f, 0.84f, 0.24f));
                f.Loft(new[] { new Flesh.Ring(new Vector3(s * 0.11f, 1.03f, 0.17f), 0.05f, 0.06f, body, arm, 0.7f), new Flesh.Ring(new Vector3(s * 0.15f, 0.85f, 0.23f), 0.03f, 0.035f, arm, hand, 0.5f), new Flesh.Ring(new Vector3(s * 0.13f, 0.74f, 0.33f), 0.022f, 0.026f, hand), new Flesh.Ring(new Vector3(s * 0.12f, 0.70f, 0.38f), 0.026f, 0.018f, hand) }, 7, (p, n) => p.y < 0.75f ? Hoof : coat(p, n));
            }
            int tail = f.Add("Tail", body, new Vector3(0f, 0.42f, -0.30f)), tip = f.Add("Tail2", tail, new Vector3(0f, 0.16f, -0.72f));
            f.Loft(new[] { new Flesh.Ring(new Vector3(0f, 0.47f, -0.24f), 0.11f, 0.11f, body, tail, 0.6f), new Flesh.Ring(new Vector3(0f, 0.30f, -0.46f), 0.08f, 0.08f, tail), new Flesh.Ring(new Vector3(0f, 0.14f, -0.74f), 0.055f, 0.055f, tail, tip, 0.5f), new Flesh.Ring(new Vector3(0f, 0.06f, -1.05f), 0.04f, 0.04f, tip), new Flesh.Ring(new Vector3(0f, 0.04f, -1.30f), 0.018f, 0.018f, tip) }, 8, coat);
            return f;
        }

        /// <summary>Seals, sea lions and walruses, lying on their bellies.</summary>
        public static Flesh Seal(float len, float girth, Color fur, Color belly, bool tusks, bool plain = false)
        {
            var f = new Flesh();
            Flesh.Coat coat = (p, n) => { float t = (0.90f + 0.2f * Noise(p.x * 7f, p.z * 7f + p.y * 4f)) * (Noise(p.z * 15f, p.x * 15f + p.y * 9f) > 0.68f ? 0.72f : 1f); var c = Mix(fur, belly, Mathf.InverseLerp(0f, -0.7f, n.y)); return new Color(c.r * t, c.g * t, c.b * t); };
            int body = f.Add("Body", -1, new Vector3(0f, girth * 0.8f, len * 0.1f)), neck = f.Add("Neck", body, new Vector3(0f, girth * 0.9f, len * 0.26f)), head = f.Add("Head", neck, new Vector3(0f, girth * 1.25f, len * 0.42f)), tail = f.Add("Tail", body, new Vector3(0f, girth * 0.5f, -len * 0.2f)), tip = f.Add("Tail2", tail, new Vector3(0f, girth * 0.25f, -len * 0.42f));
            f.Loft(new[]
            {
                new Flesh.Ring(new Vector3(0f, girth * 0.22f, -len * 0.50f), girth * 0.18f, girth * 0.12f, tip), new Flesh.Ring(new Vector3(0f, girth * 0.32f, -len * 0.40f), girth * 0.36f, girth * 0.30f, tail, tip, 0.6f), new Flesh.Ring(new Vector3(0f, girth * 0.56f, -len * 0.24f), girth * 0.70f, girth * 0.56f, body, tail, 0.6f),
                new Flesh.Ring(new Vector3(0f, girth * 0.80f, -len * 0.05f), girth * 0.98f, girth * 0.80f, body), new Flesh.Ring(new Vector3(0f, girth * 0.88f, len * 0.12f), girth, girth * 0.88f, body), new Flesh.Ring(new Vector3(0f, girth * 0.95f, len * 0.26f), girth * 0.80f, girth * 0.74f, body, neck, 0.6f),
                new Flesh.Ring(new Vector3(0f, girth * 1.12f, len * 0.36f), girth * 0.52f, girth * 0.52f, neck, head, 0.4f), new Flesh.Ring(new Vector3(0f, girth * 1.24f, len * 0.43f), girth * 0.42f, girth * 0.42f, head), new Flesh.Ring(new Vector3(0f, girth * 1.18f, len * 0.485f), girth * 0.32f, girth * 0.28f, head), new Flesh.Ring(new Vector3(0f, girth * 1.13f, len * 0.52f), girth * 0.18f, girth * 0.16f, head)
            }, plain ? 9 : 13, (p, n) => p.z > len * 0.522f ? Eye : coat(p, n));
            foreach (int s in new[] { -1, 1 })
            {
                f.Egg(new Vector3(s * girth * 0.27f, girth * 1.36f, len * 0.465f), Vector3.one * girth * 0.075f, head, (_, _) => Eye, 6, 4);
                int fin = f.Add(s < 0 ? "ForeL" : "ForeR", body, new Vector3(s * girth * 0.8f, girth * 0.45f, len * 0.14f));
                f.Leaf(fin, new Vector3(s * girth * 0.78f, girth * 0.45f, len * 0.15f), new Vector3(s * girth * 1.55f, girth * 0.04f, -len * 0.02f), girth * 0.26f, girth * 0.05f, Vector3.forward, new Color(fur.r * 0.7f, fur.g * 0.7f, fur.b * 0.7f));
                f.Leaf(tip, new Vector3(s * girth * 0.08f, girth * 0.22f, -len * 0.47f), new Vector3(s * girth * 0.42f, girth * 0.14f, -len * 0.62f), girth * 0.18f, girth * 0.04f, Vector3.right, new Color(fur.r * 0.7f, fur.g * 0.7f, fur.b * 0.7f));
                if (tusks) f.Tube(head, new Color(0.92f, 0.88f, 0.76f), girth * 0.06f, girth * 0.02f, 6, new Vector3(s * girth * 0.14f, girth * 1.08f, len * 0.50f), new Vector3(s * girth * 0.16f, girth * 0.75f, len * 0.515f), new Vector3(s * girth * 0.13f, girth * 0.45f, len * 0.50f));
            }
            return f;
        }

        public static Flesh Penguin(bool plain = false)
        {
            var f = new Flesh();
            Color black = new Color(0.07f, 0.08f, 0.11f), white = new Color(0.94f, 0.94f, 0.92f), gold = new Color(0.96f, 0.72f, 0.22f), orange = new Color(0.90f, 0.46f, 0.16f);
            int body = f.Add("Body", -1, new Vector3(0f, 0.10f, 0f)), head = f.Add("Head", body, new Vector3(0f, 0.92f, 0f));
            f.Loft(new[]
            {
                new Flesh.Ring(new Vector3(0f, 0.07f, -0.03f), 0.14f, 0.13f, body), new Flesh.Ring(new Vector3(0f, 0.18f, 0f), 0.215f, 0.20f, body), new Flesh.Ring(new Vector3(0f, 0.38f, 0.02f), 0.235f, 0.215f, body), new Flesh.Ring(new Vector3(0f, 0.60f, 0.01f), 0.20f, 0.18f, body), new Flesh.Ring(new Vector3(0f, 0.78f, 0f), 0.13f, 0.12f, body),
                new Flesh.Ring(new Vector3(0f, 0.88f, 0f), 0.092f, 0.09f, body, head, 0.6f), new Flesh.Ring(new Vector3(0f, 0.98f, 0.01f), 0.092f, 0.10f, head), new Flesh.Ring(new Vector3(0f, 1.06f, 0.01f), 0.06f, 0.07f, head), new Flesh.Ring(new Vector3(0f, 1.09f, 0.01f), 0.025f, 0.03f, head)
            }, plain ? 10 : 16, (p, n) => p.y > 0.80f ? p.y < 0.98f && Mathf.Abs(n.x) > 0.62f && n.z > -0.4f ? gold : p.y < 0.86f && n.z > 0.4f ? Mix(white, gold, 0.6f) : black : n.z > 0.18f ? white : black);
            f.Tube(head, black, 0.024f, 0.007f, 6, new Vector3(0f, 1.00f, 0.08f), new Vector3(0f, 0.995f, 0.15f), new Vector3(0f, 0.965f, 0.21f));
            foreach (int s in new[] { -1, 1 })
            {
                f.Egg(new Vector3(s * 0.065f, 1.02f, 0.06f), Vector3.one * 0.011f, head, (_, _) => new Color(0.35f, 0.25f, 0.2f), 5, 4);
                f.Tube(head, orange, 0.008f, 0.004f, 4, new Vector3(s * 0.016f, 0.985f, 0.10f), new Vector3(s * 0.010f, 0.975f, 0.17f));
                int wing = f.Add(s < 0 ? "WingL" : "WingR", body, new Vector3(s * 0.18f, 0.70f, 0f)), foot = f.Add(s < 0 ? "HindL" : "HindR", body, new Vector3(s * 0.09f, 0.10f, 0f));
                f.Leaf(wing, new Vector3(s * 0.18f, 0.71f, 0f), new Vector3(s * 0.285f, 0.30f, -0.03f), 0.065f, 0.014f, Vector3.forward, black, white, 0.35f);
                f.Loft(new[] { new Flesh.Ring(new Vector3(s * 0.09f, 0.035f, -0.03f), 0.04f, 0.03f, foot), new Flesh.Ring(new Vector3(s * 0.09f, 0.022f, 0.08f), 0.055f, 0.018f, foot), new Flesh.Ring(new Vector3(s * 0.10f, 0.012f, 0.15f), 0.05f, 0.009f, foot) }, 6, (_, _) => black);
            }
            f.Leaf(body, new Vector3(0f, 0.12f, -0.12f), new Vector3(0f, 0.01f, -0.24f), 0.06f, 0.012f, Vector3.right, black);
            return f;
        }

        // ------------------------------------------------------------ with feathers

        public class Bird
        {
            /// <summary>Length of the body, half its thickness, one wing from the shoulder to the tip, and how deep the wing is.</summary>
            public float len = 0.4f, girth = 0.08f, wing = 0.6f, chord = 0.16f, leg = 0.1f, neck = 0.05f, head = 0.045f, beak = 0.05f, tail = 0.15f, tailWide = 0.05f;
            public Color back, belly, wings, tips, crown, bill = new Color(0.85f, 0.6f, 0.2f), feet = new Color(0.6f, 0.4f, 0.2f);
            public bool hooked, upright;
            /// <summary>Walks on long legs, with its neck up.</summary>
            public bool tall;
        }

        public static Flesh Feathered(Bird b, bool plain = false)
        {
            var f = new Flesh();
            float y = b.leg + b.girth * 0.8f, l = b.len;
            int body = f.Add("Body", -1, new Vector3(0f, y, 0f));
            Vector3 chest = new Vector3(0f, y + b.girth * 0.35f, l * 0.36f), top = chest + (b.tall ? new Vector3(0f, b.neck, b.neck * 0.18f) : new Vector3(0f, b.neck * 0.6f, b.neck + b.head * 0.6f));
            int neck = f.Add("Neck", body, chest), head = f.Add("Head", neck, top);
            Flesh.Coat coat = (p, n) => { float t = 0.92f + 0.16f * Noise(p.x * 40f, p.z * 40f + p.y * 20f); var c = Mix(b.back, b.belly, Mathf.InverseLerp(0.15f, -0.35f, n.y)); if ((p - top).magnitude < b.head * 2.1f || b.tall && p.y > chest.y + b.neck * 0.35f) c = b.crown; return new Color(c.r * t, c.g * t, c.b * t); };
            var rings = new List<Flesh.Ring>
            {
                new Flesh.Ring(new Vector3(0f, y + b.girth * 0.1f, -l * 0.50f), b.girth * 0.30f, b.girth * 0.22f, body), new Flesh.Ring(new Vector3(0f, y, -l * 0.30f), b.girth * 0.72f, b.girth * 0.62f, body), new Flesh.Ring(new Vector3(0f, y, 0f), b.girth, b.girth, body), new Flesh.Ring(new Vector3(0f, y + b.girth * 0.12f, l * 0.22f), b.girth * 0.92f, b.girth * 0.95f, body),
                new Flesh.Ring(chest, b.girth * 0.60f, b.girth * 0.66f, body, neck, 0.4f)
            };
            if (b.tall) for (int i = 1; i <= 4; i++) { float t = i / 5f; rings.Add(new Flesh.Ring(Vector3.Lerp(chest, top, t) + new Vector3(0f, 0f, Mathf.Sin(t * Mathf.PI) * b.neck * 0.10f), Mathf.Lerp(b.girth * 0.4f, b.head * 0.62f, Mathf.Sqrt(t)), Mathf.Lerp(b.girth * 0.45f, b.head * 0.62f, Mathf.Sqrt(t)), body, neck, Mathf.Clamp01(t * 2f))); }
            rings.Add(new Flesh.Ring(top - new Vector3(0f, b.tall ? b.head * 0.3f : 0f, b.head * 0.7f), b.head * 0.80f, b.head * 0.85f, neck, head, 0.6f));
            rings.Add(new Flesh.Ring(top + new Vector3(0f, b.head * 0.1f, b.head * 0.1f), b.head, b.head, head));
            rings.Add(new Flesh.Ring(top + new Vector3(0f, 0f, b.head * 0.9f), b.head * 0.45f, b.head * 0.45f, head));
            f.Loft(rings, plain ? 8 : 11, coat);
            Vector3 lips = top + new Vector3(0f, -b.head * 0.05f, b.head * 0.85f);
            f.Tube(head, b.bill, b.head * 0.36f, b.head * 0.06f, 6, lips, lips + new Vector3(0f, 0f, b.beak * 0.65f), lips + new Vector3(0f, b.hooked ? -b.beak * 0.42f : -b.beak * 0.08f, b.beak));
            foreach (int s in new[] { -1, 1 })
            {
                f.Egg(top + new Vector3(s * b.head * 0.80f, b.head * 0.25f, b.head * 0.35f), Vector3.one * Mathf.Max(b.head * 0.17f, 0.005f), head, (_, _) => Eye, 5, 4);
                string side = s < 0 ? "L" : "R";
                Vector3 root = new Vector3(s * b.girth * 0.75f, y + b.girth * 0.45f, l * 0.10f), mid = root + new Vector3(s * b.wing * 0.45f, 0f, b.chord * 0.10f), end = root + new Vector3(s * b.wing, 0f, -b.chord * 0.35f);
                int inner = f.Add("Wing" + side, body, root), outer = f.Add("Wing" + side + "2", inner, mid);
                float t = b.girth * 0.09f + 0.004f;
                f.Loft(new[]
                {
                    new Flesh.Ring(root - new Vector3(s * b.girth * 0.3f, 0f, b.chord * 0.10f), b.chord * 0.50f, t * 1.6f, inner), new Flesh.Ring(root + new Vector3(s * b.wing * 0.22f, 0f, -b.chord * 0.06f), b.chord * 0.52f, t * 1.3f, inner), new Flesh.Ring(mid + new Vector3(0f, 0f, -b.chord * 0.12f), b.chord * 0.50f, t, inner, outer, 0.5f),
                    new Flesh.Ring(Vector3.Lerp(mid, end, 0.55f) + new Vector3(0f, 0f, -b.chord * 0.08f), b.chord * 0.40f, t * 0.8f, outer), new Flesh.Ring(end + new Vector3(0f, 0f, -b.chord * 0.10f), b.chord * 0.20f, t * 0.6f, outer)
                }, 8, (p, n) => { float out_ = Mathf.Abs(p.x - root.x) / b.wing; var c = out_ > 0.66f ? b.tips : n.y < -0.2f ? Mix(b.wings, b.belly, 0.6f) : b.wings; return c; }, Vector3.forward);
                int leg = f.Add("Hind" + side, body, new Vector3(s * b.girth * 0.42f, b.leg * 1.05f, -l * 0.02f)), shin = f.Add("Hind" + side + "2", leg, new Vector3(s * b.girth * 0.42f, b.leg * 0.52f, -l * 0.04f));
                float r = b.tall ? b.girth * 0.10f : Mathf.Max(b.girth * 0.09f, 0.004f), x = s * b.girth * 0.42f;
                f.Loft(new[] { new Flesh.Ring(new Vector3(x, b.leg * 1.15f, 0f), r * (b.tall ? 2.8f : 2f), r * (b.tall ? 3.4f : 2.4f), body, leg, 0.8f), new Flesh.Ring(new Vector3(x, b.leg * 0.80f, -l * 0.01f), r * 1.4f, r * 1.4f, leg), new Flesh.Ring(new Vector3(x, b.leg * 0.52f, -l * 0.04f), r * 1.2f, r * 1.2f, leg, shin, 0.5f), new Flesh.Ring(new Vector3(x, b.leg * 0.06f, 0f), r, r, shin) }, 6, (p, _) => p.y > b.leg * 0.9f ? b.belly : b.feet);
                f.Leaf(shin, new Vector3(x, b.leg * 0.05f, -l * 0.03f), new Vector3(x, b.leg * 0.02f, l * 0.14f + r * 3f), r * 2.6f, r * 0.7f, Vector3.right, b.feet);
            }
            int tail = f.Add("Tail", body, new Vector3(0f, y + b.girth * 0.15f, -l * 0.44f));
            f.Leaf(tail, new Vector3(0f, y + b.girth * 0.15f, -l * 0.40f), new Vector3(0f, y + b.girth * (b.tall ? -0.6f : 0.05f), -l * 0.45f - b.tail), b.tailWide, b.girth * 0.08f + 0.003f, Vector3.right, b.tips, null, 0.05f);
            return f;
        }

        // ------------------------------------------------------------ in the sea

        /// <summary>Dolphins, orcas, sharks and whales. The middle of the body lies at y 0.</summary>
        public static Flesh Swimmer(float len, float girth, Color back, Color belly, float fin, bool shark, bool patches, bool blunt, bool plain = false)
        {
            var f = new Flesh();
            Flesh.Coat coat = (p, n) =>
            {
                float t = 0.94f + 0.12f * Noise(p.x * 3f, p.z * 3f);
                var c = Mix(back, belly, Mathf.InverseLerp(-0.05f, -0.45f, n.y));
                if (patches && p.z > len * 0.28f && p.z < len * 0.38f && n.y > 0.15f && n.y < 0.75f) c = belly;
                return new Color(c.r * t, c.g * t, c.b * t);
            };
            int body = f.Add("Body", -1, Vector3.zero), head = f.Add("Head", body, new Vector3(0f, 0f, len * 0.24f)), tail = f.Add("Tail", body, new Vector3(0f, 0f, -len * 0.14f)), tip = f.Add("Tail2", tail, new Vector3(0f, 0f, -len * 0.34f));
            f.Loft(new[]
            {
                new Flesh.Ring(new Vector3(0f, 0f, -len * 0.47f), girth * (shark ? 0.08f : 0.16f), girth * 0.09f, tip), new Flesh.Ring(new Vector3(0f, 0f, -len * 0.36f), girth * 0.24f, girth * 0.26f, tail, tip, 0.6f), new Flesh.Ring(new Vector3(0f, 0f, -len * 0.20f), girth * 0.62f, girth * 0.62f, body, tail, 0.6f),
                new Flesh.Ring(new Vector3(0f, 0f, 0f), girth * 0.96f, girth * 0.96f, body), new Flesh.Ring(new Vector3(0f, 0f, len * 0.16f), girth, girth, body), new Flesh.Ring(new Vector3(0f, 0f, len * 0.30f), girth * 0.84f, girth * 0.84f, body, head, 0.7f), new Flesh.Ring(new Vector3(0f, 0f, len * 0.40f), girth * (blunt ? 0.74f : 0.58f), girth * (blunt ? 0.80f : 0.56f), head),
                new Flesh.Ring(new Vector3(0f, -girth * 0.12f, len * 0.455f), girth * (blunt ? 0.58f : 0.26f), girth * (blunt ? 0.60f : 0.22f), head), new Flesh.Ring(new Vector3(0f, -girth * 0.16f, len * 0.50f), girth * (blunt ? 0.30f : 0.13f), girth * (blunt ? 0.30f : 0.10f), head)
            }, plain ? 9 : 14, coat);
            var dark = new Color(back.r * 0.85f, back.g * 0.85f, back.b * 0.85f);
            if (fin > 0f) f.Leaf(body, new Vector3(0f, girth * 0.80f, len * 0.04f), new Vector3(0f, girth * 0.85f + fin, -len * 0.07f), fin * 0.42f, girth * 0.07f, Vector3.forward, dark, null, 0.95f);
            if (shark) { f.Leaf(tip, new Vector3(0f, 0f, -len * 0.45f), new Vector3(0f, len * 0.13f, -len * 0.56f), len * 0.035f, girth * 0.05f, Vector3.forward, dark, null, 0.9f); f.Leaf(tip, new Vector3(0f, 0f, -len * 0.45f), new Vector3(0f, -len * 0.07f, -len * 0.52f), len * 0.03f, girth * 0.05f, Vector3.forward, dark, null, 0.9f); }
            foreach (int s in new[] { -1, 1 })
            {
                if (!shark) f.Leaf(tip, new Vector3(0f, 0f, -len * 0.455f), new Vector3(s * len * 0.12f, 0f, -len * 0.52f), len * 0.04f, girth * 0.06f, Vector3.forward, dark, null, 0.8f);
                int flipper = f.Add(s < 0 ? "ForeL" : "ForeR", body, new Vector3(s * girth * 0.8f, -girth * 0.4f, len * 0.20f));
                f.Leaf(flipper, new Vector3(s * girth * 0.72f, -girth * 0.40f, len * 0.20f), new Vector3(s * girth * 1.75f, -girth * 0.85f, len * 0.08f), len * 0.045f, girth * 0.06f, Vector3.forward, dark, null, 0.7f);
                f.Egg(new Vector3(s * girth * (blunt ? 0.70f : 0.50f), 0f, len * 0.405f), Vector3.one * girth * 0.06f, head, (_, _) => Eye, 5, 4);
            }
            return f;
        }
    }
}
