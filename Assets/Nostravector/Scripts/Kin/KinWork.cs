using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A species on the workbench: everything that can be done to it, and undone. Knows nothing of mice and screens (KinCreator.cs). Places are in metres,
    /// with the right side of the body for both.
    /// </summary>
    public class KinWork
    {
        public Kin kin { get; private set; }
        public KinBody body { get; private set; }
        /// <summary>The part that is chosen, or -1.</summary>
        public int chosen = -1;
        /// <summary>Counted with every change, for whoever draws it.</summary>
        public int version { get; private set; }
        /// <summary>What has been done so far, for the tutorial.</summary>
        public readonly HashSet<string> did = new HashSet<string>();
        readonly List<Kin> before = new List<Kin>();

        public KinWork(Kin of) { kin = of.Clone(); Built(); }

        public Bit Bit => chosen >= 0 && chosen < kin.bits.Count ? kin.bits[chosen] : null;
        public bool Full => kin.bits.Count >= Kin.MostBits;
        public bool CanUndo => before.Count > 0;

        void Built() { body = new KinBody(kin); version++; }

        /// <summary>From here on something changes: this is where Undo leads back to.</summary>
        public void Mark() { before.Add(kin.Clone()); if (before.Count > 60) before.RemoveAt(0); }
        public void Undo()
        {
            if (before.Count == 0) return;
            string id = kin.id, name = kin.name;
            kin = before[before.Count - 1];
            kin.id = id; kin.name = name;
            before.RemoveAt(before.Count - 1);
            chosen = -1;
            Built();
        }
        /// <summary>Nothing has come of it.</summary>
        public void Unmark() { if (before.Count > 0) before.RemoveAt(before.Count - 1); }

        public void Becomes(Kin other)
        {
            Mark();
            string id = kin.id, name = kin.name;
            kin = other.Clone();
            kin.id = id; kin.name = name;
            chosen = -1;
            Built();
        }

        // ------------------------------------------------------------ the spine

        /// <summary>Pulls one bead there. Those next to it come along a little, and an end that is pulled away grows more of them.</summary>
        /// <returns>Which bead it is now.</returns>
        public int Pull(int i, Vector3 to)
        {
            var s = kin.spine;
            int last = s.Count - 1;
            var was = s[i].At;
            to = new Vector3(0f, Mathf.Clamp(to.y, 0.06f, 2.7f), Mathf.Clamp(to.z, -1.9f, 1.9f));
            bool end = i == 0 || i == last;
            if (end)
            {
                int next = i == 0 ? 1 : last - 1, dir = i == 0 ? -1 : 1;
                var from = s[next].At;
                var off = to - from;
                float far = off.magnitude;
                if (far < 0.07f) to = from + (far > 1e-4f ? off / far : Vector3.forward * dir) * 0.07f;
                if (far > 0.50f && s.Count < Kin.MostKnots)
                {
                    // Another bead between them. What sat in between stays where it was
                    var mid = Vector3.Lerp(from, to, 0.5f);
                    s[i].y = to.y; s[i].z = to.z;
                    s.Insert(i == 0 ? 1 : last, new Knot(mid.y, mid.z, (s[i].r + s[i == 0 ? 1 : last - 1].r) * 0.5f));
                    int n = s.Count - 1;
                    foreach (var b in kin.bits)
                    {
                        if (b.along < 0f || b.along > 1f) continue;
                        float u = b.along * last;
                        b.along = (i == 0 ? u >= 1f ? u + 1f : u * 2f : u <= last - 1 ? u : last - 1 + (u - (last - 1)) * 2f) / n;
                    }
                    Built();
                    did.Add("longer");
                    return i == 0 ? 0 : n;
                }
                if (far < 0.10f && s.Count > Kin.FewestKnots + 1)
                {
                    s[i].y = to.y; s[i].z = to.z;
                    s.RemoveAt(next);
                    int n = s.Count - 1;
                    foreach (var b in kin.bits)
                    {
                        if (b.along < 0f || b.along > 1f) continue;
                        float u = b.along * last;
                        b.along = Mathf.Clamp01((i == 0 ? u >= 2f ? u - 1f : u * 0.5f : u <= last - 2 ? u : last - 2 + (u - (last - 2)) * 0.5f) / n);
                    }
                    Built();
                    return i == 0 ? 0 : n;
                }
                s[i].y = to.y; s[i].z = to.z;
            }
            else
            {
                var by = to - was;
                for (int k = 0; k <= last; k++)
                {
                    float much = k == i ? 1f : Mathf.Pow(0.42f, Mathf.Abs(k - i));
                    s[k].y = Mathf.Clamp(s[k].y + by.y * much, 0.06f, 2.7f);
                    s[k].z = Mathf.Clamp(s[k].z + by.z * much, -1.9f, 1.9f);
                }
            }
            Built();
            did.Add("spine");
            return i;
        }

        public void Thicken(int i, float by)
        {
            var s = kin.spine;
            for (int k = Mathf.Max(i - 1, 0); k <= Mathf.Min(i + 1, s.Count - 1); k++) s[k].r = Mathf.Clamp(s[k].r * (k == i ? by : 1f + (by - 1f) * 0.35f), 0.025f, 0.60f);
            Built();
            did.Add("thick");
        }

        /// <summary>All of it, up or down.</summary>
        public void Lift(float by) { foreach (var k in kin.spine) k.y = Mathf.Clamp(k.y + by, 0.06f, 2.7f); Built(); }

        // ------------------------------------------------------------ the parts

        /// <summary>Into the middle when it is nearly there. Limbs never sit in the middle.</summary>
        static (float along, float round) Snapped(KinPart p, float along, float round)
        {
            if (p.Limb) return (Mathf.Clamp(along, 0f, 1f), Mathf.Clamp(round, 30f, p.kind == KinPart.Kind.Leg ? 150f : 160f));
            along = Mathf.Clamp(along, -0.25f, 1.25f);
            if (along > 1.19f) return (1.25f, 0f);
            if (along < -0.19f) return (-0.25f, 0f);
            return (along, round < 11f ? 0f : round > 169f ? 180f : round);
        }

        public Bit Put(string part, float along, float round)
        {
            var p = KinPart.Get(part);
            if (p == null || Full) return null;
            (along, round) = Snapped(p, along, round);
            var b = new Bit { part = part, along = along, round = round };
            if (p.Limb)
            {
                // Those of its kind that are there already are what it looks like
                var like = kin.Of(p.kind).LastOrDefault();
                if (like != null) { b.size = like.size; b.reach = like.reach; b.knee = like.knee; }
                else if (p.kind == KinPart.Kind.Leg) { b.reach = new Vector3(0.05f, 0f, 0.02f); b.knee = new Vector3(0.03f, 0f, along < 0.5f ? -0.05f : 0.05f); }
                else { b.reach = new Vector3(0.24f, -0.16f, 0.22f); b.knee = new Vector3(0.05f, -0.03f, -0.05f); }
            }
            kin.bits.Add(b);
            chosen = kin.bits.Count - 1;
            Built();
            did.Add(p.kind.ToString());
            return b;
        }

        /// <summary>Where such a part usually goes, for whoever only clicks on it.</summary>
        public (float along, float round) Usual(KinPart p)
        {
            var way = kin.Way(1f);
            bool up = way.y > 0.75f;
            int have = kin.Of(p.kind).Count();
            switch (p.kind)
            {
                case KinPart.Kind.Mouth: return up ? (0.93f, 180f) : (1.25f, 0f);
                case KinPart.Kind.Eye: return up ? (1.06f, 138f - 16f * (have % 4)) : (1.04f - 0.05f * (have % 4), 46f + 12f * (have % 4));
                case KinPart.Kind.Ear: return (0.95f - 0.05f * (have % 3), 36f + 14f * (have % 3));
                case KinPart.Kind.Arm: return (new[] { 0.72f, 0.58f, 0.46f, 0.84f }[have % 4], 92f);
                case KinPart.Kind.Leg: return (new[] { 0.28f, 0.70f, 0.49f, 0.84f, 0.14f }[have % 5], 116f);
                case KinPart.Kind.Wing: return (0.60f - 0.12f * (have % 3), 42f);
                case KinPart.Kind.Horn: return (1.0f - 0.10f * (have % 6), 16f * (have % 2 + 1));
                default: return (0.62f - 0.12f * (have % 5), 0f);
            }
        }

        public void Move(int i, float along, float round)
        {
            var b = kin.bits[i];
            (b.along, b.round) = Snapped(b.Part, along, round);
            Built();
            did.Add("moved");
        }

        /// <summary>The hand or the foot goes there, on whichever side it was taken hold of.</summary>
        public void Reach(int i, Vector3 to)
        {
            var b = kin.bits[i];
            var root = KinBody.Root(kin, b);
            to.x = Mathf.Max(0.03f, Mathf.Abs(to.x));
            var by = to - root;
            if (b.Part.kind == KinPart.Kind.Leg) { by.y = 0f; b.reach = Vector3.ClampMagnitude(by, 1.2f); }
            else { by.y = Mathf.Max(by.y, 0.06f - root.y); if (by.magnitude < 0.12f) by = by.normalized * 0.12f; b.reach = Vector3.ClampMagnitude(by, 1.5f); }
            Built();
            did.Add("reach");
        }

        /// <summary>The knee or the elbow goes there.</summary>
        public void Bend(int i, Vector3 to)
        {
            var b = kin.bits[i];
            to.x = Mathf.Abs(to.x);
            b.knee = Vector3.ClampMagnitude(to - Vector3.Lerp(KinBody.Root(kin, b), KinBody.End(kin, b), 0.5f), 0.7f);
            Built();
            did.Add("reach");
        }

        public void Size(int i, float to) { kin.bits[i].size = Mathf.Clamp(to, 0.3f, 3f); Built(); did.Add("size"); }
        public void Turn(int i, float to) { kin.bits[i].turn = Mathf.Repeat(to + 180f, 360f) - 180f; Built(); }
        public void Remove(int i) { kin.bits.RemoveAt(i); chosen = -1; Built(); }
        public void Swap(int i, string part) { kin.bits[i].part = part; Built(); }

        // ------------------------------------------------------------ paint

        public void Paint(int which, Color32 colour) { if (which == 0) kin.skin = colour; else if (which == 1) kin.mark = colour; else kin.trim = colour; Built(); did.Add("paint"); }
        public void Pattern(int which) { kin.pattern = which; Built(); did.Add("paint"); }

        public static readonly Color32[] Colours = new[]
        {
            0xE8E2D4, 0xB8B0A0, 0x7C7870, 0x3E3E44, 0x17181E, 0xD8B070, 0x9A6A3C, 0x5C3A22, 0xE0A040, 0xE8D060, 0xB8C850, 0x6E8A3E, 0x3E6A3A, 0x2E8C6A, 0x428478, 0x58B8B0,
            0x5A86B8, 0x34507E, 0x1E3354, 0x6A62B8, 0x8E5AA8, 0x4A2466, 0xC86A9A, 0xE09AA8, 0xD8584A, 0xB8432F, 0x7A1E24, 0xD8703C
        }.Select(c => new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255)).ToArray();


        /// <summary>Something nobody has seen yet: one of the ideas in other colours and other measures.</summary>
        public static Kin Surprise(int seed)
        {
            var luck = new System.Random(seed);
            var k = Kin.From(KinIdeas.All[luck.Next(KinIdeas.All.Length)]);
            float R(float a, float b) => a + (b - a) * (float)luck.NextDouble();
            float tall = R(0.86f, 1.18f), long_ = R(0.84f, 1.22f), fat = R(0.82f, 1.25f);
            float least = k.spine.Min(s => s.y);
            foreach (var s in k.spine) { s.y = least > 0.3f ? s.y * tall : s.y; s.z *= long_; s.r *= fat * R(0.9f, 1.1f); }
            foreach (var b in k.bits) b.size *= R(0.8f, 1.25f);
            k.skin = Colours[luck.Next(Colours.Length)];
            do k.mark = Colours[luck.Next(Colours.Length)]; while (k.mark.Equals(k.skin));
            do k.trim = Colours[luck.Next(Colours.Length)]; while (k.trim.Equals(k.skin) || k.trim.Equals(k.mark));
            k.pattern = luck.Next(KinBody.Patterns.Length);
            // Now and then somebody has other feet, or other eyes
            foreach (var kind in new[] { KinPart.Kind.Eye, KinPart.Kind.Ear, KinPart.Kind.Leg, KinPart.Kind.Arm })
            {
                if (luck.NextDouble() > 0.45) continue;
                var same = KinPart.All.Where(p => p.kind == kind).ToArray();
                string one = same[luck.Next(same.Length)].id;
                foreach (var b in k.Of(kind).ToList()) b.part = one;
            }
            k.id = Person.NewId();
            k.name = "";
            return k;
        }
    }
}
