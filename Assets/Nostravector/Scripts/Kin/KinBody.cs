using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>
    /// The body of a species: one skin over bones that have the names of anybody's, so whoever is made like this can do whatever a person can
    /// (PrologueActor.cs). What people do not have, more legs and arms, a tail, wings and a jaw, is moved in KinGait.cs. Drawn from a Kin.
    /// </summary>
    public class KinBody
    {
        public class Limb { public int upper, lower, end, side, pair; public Vector3 a, b, c; public float ankle, thick; }
        public class Joint { public int bone, side; public Vector3 at; }
        /// <summary>Which triangles belong to which part, so that one can point at it. -1 for the body itself.</summary>
        public struct Piece { public int from, to, bit, side; }

        public readonly Kin kin;
        public readonly Flesh flesh = new Flesh();
        public readonly List<Limb> legs = new List<Limb>(), arms = new List<Limb>();
        public readonly List<int> rump = new List<int>(), neck = new List<int>();
        public readonly Dictionary<string, List<Joint>> joints = new Dictionary<string, List<Joint>>();
        public readonly List<Piece> pieces = new List<Piece>();
        /// <summary>How far along the spine every corner of the body lies. The first ones of the skin.</summary>
        public readonly List<float> along = new List<float>();
        public float height, front, back, lowest;
        /// <summary>0 for somebody upright, 1 for somebody whose back is level.</summary>
        public float level;
        public int hips, chest;
        public Mesh mesh;

        readonly bool plain;
        readonly int n;
        readonly int[] seg;
        readonly Color skin, mark, trim, pale;

        public float Length => front - back;

        public KinBody(Kin kin, bool plain = false)
        {
            this.kin = kin;
            this.plain = plain;
            n = kin.spine.Count;
            skin = kin.skin; mark = kin.mark; trim = kin.trim;
            pale = Color.Lerp(skin, new Color(0.88f, 0.84f, 0.76f), 0.42f);
            seg = new int[n - 1];
            Bones();
            Torso();
            var legs_ = kin.Legs; var arms_ = kin.Arms;
            for (int i = 0; i < kin.bits.Count; i++)
            {
                var b = kin.bits[i];
                if (b.Part == null) continue;
                foreach (int side in b.Single ? new[] { 0 } : new[] { 1, -1 })
                {
                    int from = flesh.triangles.Count;
                    if (b.Part.kind == KinPart.Kind.Leg) Leg(b, side, legs_.IndexOf(b)); else if (b.Part.kind == KinPart.Kind.Arm) Arm(b, side, arms_.IndexOf(b)); else Put(b, side);
                    pieces.Add(new Piece { from = from, to = flesh.triangles.Count, bit = i, side = side });
                }
            }
            if (legs.Count == 0) foreach (int s in new[] { 1, -1 }) Ghost(s, false);
            if (arms.Count == 0) foreach (int s in new[] { 1, -1 }) Ghost(s, true);
            front = float.MinValue; back = lowest = float.MaxValue;
            foreach (var p in flesh.points) { height = Mathf.Max(height, p.y); lowest = Mathf.Min(lowest, p.y); front = Mathf.Max(front, p.z); back = Mathf.Min(back, p.z); }
        }

        // ------------------------------------------------------------ bones

        void Bones()
        {
            var legs_ = kin.Legs; var arms_ = kin.Arms;
            hips = Mathf.Clamp(Mathf.RoundToInt((legs_.Count > 0 ? Mathf.Clamp01(legs_[0].along) : 0.32f) * (n - 1)), 0, n - 4);
            float shoulders = arms_.Count > 0 ? Mathf.Clamp01(arms_[0].along) * (n - 1) : legs_.Count > 1 ? Mathf.Clamp01(legs_[legs_.Count - 1].along) * (n - 1) : (hips + n - 1) * 0.5f;
            chest = Mathf.Clamp(Mathf.RoundToInt(shoulders), hips + 1, n - 3);
            int last = seg[hips] = flesh.Add("Hips", -1, kin.spine[hips].At);
            for (int i = hips + 1; i <= n - 2; i++)
            {
                last = seg[i] = flesh.Add(i == n - 2 ? "Head" : i == chest ? "Chest" : "Spine" + i, last, kin.spine[i].At);
                if (i != n - 2 && i != chest) neck.Add(last);
            }
            last = seg[hips];
            for (int i = hips - 1; i >= 0; i--) rump.Add(last = seg[i] = flesh.Add("Rump" + i, last, kin.spine[i + 1].At));
            var up = kin.spine[n - 2].At - kin.spine[hips].At;
            level = 1f - Mathf.Clamp01((up.normalized.y - 0.35f) / 0.4f);
        }

        /// <summary>The bone that carries a place on the body, and the one next to it.</summary>
        (int a, int b, float much) On(float at)
        {
            float u = Mathf.Clamp01(at) * (n - 1);
            int k = Mathf.RoundToInt(u);
            if (k <= 0) return (seg[0], seg[0], 0f);
            if (k >= n - 1) return (seg[n - 2], seg[n - 2], 0f);
            return (seg[k - 1], seg[k], Mathf.Clamp01(0.5f + (u - k) / 0.8f));
        }
        int Bone(float at) { var (a, b, much) = On(at); return much > 0.5f ? b : a; }

        int Named(string name, int parent, Vector3 at, int side)
        {
            string own = name + (side > 0 ? "R" : side < 0 ? "L" : "");
            if (!joints.TryGetValue(name, out var all)) joints[name] = all = new List<Joint>();
            int bone = flesh.Add(flesh.Find(own) < 0 ? own : own + "_" + all.Count, parent, at);
            all.Add(new Joint { bone = bone, side = side, at = at });
            return bone;
        }

        // ------------------------------------------------------------ the body

        static float Noise(float x, float y)
        {
            float Corner(int i, int k) { uint h = unchecked((uint)(i * 374761393 + k * 668265263)); h = unchecked((h ^ (h >> 13)) * 1274126177u); return ((h ^ (h >> 16)) & 0xFFFF) / 65535f; }
            int a = Mathf.FloorToInt(x), b = Mathf.FloorToInt(y);
            float u = x - a, v = y - b;
            u = u * u * (3f - 2f * u); v = v * v * (3f - 2f * v);
            return Mathf.Lerp(Mathf.Lerp(Corner(a, b), Corner(a + 1, b), u), Mathf.Lerp(Corner(a, b + 1), Corner(a + 1, b + 1), u), v);
        }

        public static readonly string[] Patterns = { "Plain", "Stripes", "Spots", "Rosettes", "Lines", "Patches", "Scales", "Saddle", "Dipped", "Marble" };

        /// <summary>The colour of the skin so many metres along the body and so far round it, 0 on the back and 1 at the belly.</summary>
        Color Skin(float far, float round, Vector3 p, float whole)
        {
            float belly = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.62f, 0.86f, round)), much = 0f, wide = round * 1.1f;
            switch (kin.pattern)
            {
                case 1: much = Mathf.Sin(far * 25f + Noise(wide * 4f, far * 2f) * 4f) > 0.35f + round * 0.7f ? 1f : 0f; break;
                case 2: much = Noise(far * 13f, wide * 9f + 3f) > 0.62f ? 1f : 0f; break;
                case 3: { float ring = Noise(far * 10f, wide * 7f); much = ring > 0.54f && ring < 0.68f ? 1f : ring >= 0.68f ? 0.35f : 0f; break; }
                case 4: much = Mathf.Abs(Mathf.Repeat(round * 4.5f + 0.15f * Mathf.Sin(far * 6f), 1f) - 0.5f) < 0.17f ? 1f : 0f; break;
                case 5: much = Noise(far * 4.5f + 7f, wide * 4f) > 0.52f ? 1f : 0f; break;
                case 6: { float a = far * 15f, b = round * 9f + (Mathf.FloorToInt(a) % 2 == 0 ? 0.5f : 0f); float x = Mathf.Repeat(b, 1f) - 0.5f, y = Mathf.Repeat(a, 1f); much = x * x * 3f + y * y > 0.72f ? 0.75f : 0.12f; break; }
                case 7: much = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.26f, 0.46f, round + 0.1f * Noise(far * 7f, 1f))); break;
                case 8: much = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.62f, 0.22f, far / Mathf.Max(whole, 0.1f) + 0.08f * Noise(far * 9f, wide * 6f))); break;
                case 9: much = Mathf.Abs(Noise(far * 5f + Noise(far * 9f, wide * 9f), wide * 5f) - 0.5f) < 0.07f ? 1f : 0f; break;
            }
            var c = Color.Lerp(Color.Lerp(skin, mark, much), pale, belly * (kin.pattern == 8 ? 0.35f : 0.8f));
            float grain = 0.95f + 0.10f * Noise(p.x * 24f + p.y * 11f, p.z * 24f);
            return new Color(c.r * grain, c.g * grain, c.b * grain);
        }

        void Torso()
        {
            int rows = plain ? 14 : 14 + 7 * (n - 1), sides = plain ? 10 : 26;
            var rings = new List<Flesh.Ring>();
            var where = new List<float>();
            void Ring(float at)
            {
                var (a, b, much) = On(at);
                float over = at > 1f ? at - 1f : at < 0f ? at : 0f, f = Mathf.Abs(over) / 0.25f * Mathf.PI * 0.5f;
                var (mid, r) = kin.Middle(at);
                rings.Add(new Flesh.Ring(mid + kin.Way(at) * (Mathf.Sign(over) * Mathf.Sin(f) * r), r * Mathf.Cos(f), r * Mathf.Cos(f), a, b, much));
                where.Add(at);
            }
            foreach (float c in new[] { -0.215f, -0.15f, -0.075f }) Ring(c);
            for (int i = 0; i <= rows; i++) Ring(i / (float)rows);
            foreach (float c in new[] { 1.075f, 1.15f, 1.215f }) Ring(c);
            var far = new float[rings.Count];
            for (int i = 1; i < rings.Count; i++) far[i] = far[i - 1] + (rings[i].at - rings[i - 1].at).magnitude;
            int count = 0;
            flesh.Loft(rings, sides, (p, _) =>
            {
                int row = Mathf.Min(count++ / sides, rings.Count - 1);
                if (count > rings.Count * sides) row = count == rings.Count * sides + 1 ? 0 : rings.Count - 1;
                along.Add(where[row]);
                var off = p - rings[row].at;
                float round = off.sqrMagnitude < 1e-8f ? 0.5f : Vector3.Angle(off, Vector3.Cross(kin.Way(where[row]), Vector3.right)) / 180f;
                return Skin(far[row], round, p, far[far.Length - 1]);
            });
            pieces.Add(new Piece { from = 0, to = flesh.triangles.Count, bit = -1 });
        }

        // ------------------------------------------------------------ what sits on it

        static Vector3 M(Vector3 v, int side) => side < 0 ? new Vector3(-v.x, v.y, v.z) : v;

        KinPart.Site Place(int bone, int side, Vector3 at, Vector3 x, Vector3 y, Vector3 z, float k) => new KinPart.Site
        {
            f = flesh, bone = bone, side = side, at = at, x = x, y = y, z = z, k = k, skin = skin, mark = mark, trim = trim, pale = pale, plain = plain, joint = (name, on, p) => Named(name, on, p, side)
        };

        void Put(Bit b, int side)
        {
            var spot = kin.On(b.along, side == 0 ? b.round < 90f ? 0f : 180f : b.round);
            Vector3 z = spot.out_, y;
            if (b.Part.Face) { y = Vector3.ProjectOnPlane(Vector3.up, z); if (y.sqrMagnitude < 0.04f) y = Vector3.ProjectOnPlane(z.y > 0f ? Vector3.back : Vector3.forward, z); y.Normalize(); }
            else y = spot.ahead;
            var x = Vector3.Cross(y, z).normalized;
            if (b.Part.Face && Vector3.Dot(x, Vector3.right) < 0f && Mathf.Abs(z.x) < 0.2f) x = -x;
            if (b.turn != 0f) { var q = Quaternion.AngleAxis(b.turn, z); x = q * x; y = q * y; }
            b.Part.draw(Place(Bone(b.along), side, M(spot.at - z * (spot.r * 0.06f), side), M(x, side), M(y, side), M(z, side), spot.r * b.size));
        }

        /// <summary>Where a limb begins, on the right side: a little way inside the body.</summary>
        public static Vector3 Root(Kin kin, Bit b)
        {
            var spot = kin.On(Mathf.Clamp01(b.along), Mathf.Clamp(b.round, 28f, b.Part.kind == KinPart.Kind.Leg ? 152f : 160f));
            return Vector3.Lerp(spot.middle, spot.at, b.Part.kind == KinPart.Kind.Leg ? 0.70f : 0.82f);
        }
        /// <summary>Its hand or its foot, and the joint in between.</summary>
        public static Vector3 End(Kin kin, Bit b) { var a = Root(kin, b); return b.Part.kind == KinPart.Kind.Leg ? new Vector3(Mathf.Max(0.03f, a.x + b.reach.x), 0f, a.z + b.reach.z) : a + b.reach; }
        public static Vector3 Knee(Kin kin, Bit b) => Vector3.Lerp(Root(kin, b), End(kin, b), 0.5f) + b.knee;
        static float Thick(Kin kin, Bit b) => b.size * (0.026f + 0.15f * kin.Middle(b.along).r);

        void Bone_(string a, string b, string c, int parent, Limb l) { l.upper = flesh.Add(a, parent, l.a); l.lower = flesh.Add(b, l.upper, l.b); l.end = flesh.Add(c, l.lower, l.c); }

        void Leg(Bit b, int side, int pair)
        {
            float t = Thick(kin, b), k = t * 2.7f, ankle = Mathf.Min(k * 0.42f, Root(kin, b).y * 0.4f);
            Vector3 a = Root(kin, b), foot = End(kin, b), c = foot + new Vector3(0f, ankle, 0f), knee = Vector3.Lerp(a, c, 0.5f) + b.knee;
            knee.y = Mathf.Clamp(knee.y, ankle * 1.2f, Mathf.Max(a.y * 1.15f, ankle * 1.3f));
            var l = new Limb { side = side, pair = pair, a = M(a, side), b = M(knee, side), c = M(c, side), ankle = ankle, thick = t };
            string s = side < 0 ? "_L" : "_R", p = pair == 0 ? "" : (pair + 1).ToString();
            Bone_("Thigh" + p + s, "Shin" + p + s, "Foot" + p + s, Bone(b.along), l);
            legs.Add(l);
            float r = kin.Middle(b.along).r;
            Tube(l, Bone(b.along), Mathf.Min(r * 0.72f, t * 2.5f), t * 1.40f, t * 0.98f, t * 0.84f, t * 0.62f, pair * 0.7f);
            // A foot points ahead, whatever the leg does
            var out_ = new Vector3(side, 0f, 0f);
            b.Part.draw(Place(l.end, side, M(foot, side), Quaternion.AngleAxis(b.turn * side, Vector3.up) * out_, Vector3.up, Quaternion.AngleAxis(b.turn * side, Vector3.up) * Vector3.forward, k));
        }

        void Arm(Bit b, int side, int pair)
        {
            float t = Thick(kin, b) * 0.86f;
            Vector3 a = Root(kin, b), c = End(kin, b), elbow = Knee(kin, b);
            var l = new Limb { side = side, pair = pair, a = M(a, side), b = M(elbow, side), c = M(c, side), thick = t };
            string s = side < 0 ? "_L" : "_R", p = pair == 0 ? "" : (pair + 1).ToString();
            Bone_("Arm" + p + s, "Forearm" + p + s, "Hand" + p + s, Bone(b.along), l);
            arms.Add(l);
            float r = kin.Middle(b.along).r;
            Tube(l, Bone(b.along), Mathf.Min(r * 0.50f, t * 1.8f), t * 1.20f, t * 0.95f, t * 0.90f, t * 0.62f, 3f + pair);
            var z = (l.c - l.b).normalized;
            var y = Vector3.ProjectOnPlane(new Vector3(side, 0.15f, 0f), z).normalized;
            var x = Vector3.Cross(y, z) * side;
            if (b.turn != 0f) { var q = Quaternion.AngleAxis(b.turn * side, z); x = q * x; y = q * y; }
            b.Part.draw(Place(l.end, side, l.c, x, y, z, t * 2.6f));
        }

        void Tube(Limb l, int on, float r0, float r1, float r2, float r3, float r4, float seed)
        {
            Vector3 A(float t) => Vector3.Lerp(l.a, l.b, t); Vector3 B(float t) => Vector3.Lerp(l.b, l.c, t);
            // It grows out of the body: from deep inside, and wider along the flank than across
            float deep = r0 * 1.25f;
            var rings = new List<Flesh.Ring>
            {
                new Flesh.Ring(Vector3.Lerp(l.a, new Vector3(0f, l.a.y + (l.a.y - l.b.y) * 0.10f, l.a.z), 0.55f), r0 * 0.45f, deep * 0.7f, on), new Flesh.Ring(A(-0.02f) - new Vector3(l.side * r0 * 0.34f, 0f, 0f), r0 * 0.80f, deep * 0.95f, on, l.upper, 0.3f), new Flesh.Ring(A(0.20f) - new Vector3(l.side * r0 * 0.10f, 0f, 0f), r0 * 0.86f, deep * 0.90f, on, l.upper, 0.75f),
                new Flesh.Ring(A(0.46f), Mathf.Lerp(r0, r1, 0.62f) * 0.94f, Mathf.Lerp(deep, r1, 0.60f), l.upper), new Flesh.Ring(A(0.74f), r1 * 0.96f, r1, l.upper), new Flesh.Ring(A(0.93f), r2, r2 * 1.04f, l.upper, l.lower, 0.3f),
                new Flesh.Ring(B(0.05f), r2, r2 * 1.06f, l.upper, l.lower, 0.7f), new Flesh.Ring(B(0.22f), r3 * 1.10f, r3 * 1.22f, l.lower), new Flesh.Ring(B(0.45f), r3 * 0.98f, r3 * 1.06f, l.lower), new Flesh.Ring(B(0.80f), r4, r4, l.lower),
                new Flesh.Ring(B(1f), r4 * 1.02f, r4 * 1.02f, l.lower, l.end, 0.5f), new Flesh.Ring(B(1.05f), r4 * 0.9f, r4 * 0.9f, l.end)
            };
            var way = (l.c - l.a).normalized;
            float whole = (l.b - l.a).magnitude + (l.c - l.b).magnitude;
            flesh.Loft(rings, plain ? 6 : 10, (p, n_) =>
            {
                float far = (p - l.a).magnitude, round = 0.30f + 0.22f * Mathf.Clamp01(0.5f - n_.y * 0.5f);
                // Darker towards the ground for the dipped ones, and otherwise as the flanks are
                if (kin.pattern == 8) return Color.Lerp(skin, mark, Mathf.InverseLerp(0.3f, 0.7f, far / whole));
                if (kin.pattern == 7) return skin;
                return Skin(far + seed, round, p, 9f);
            }, Mathf.Abs(way.x) > 0.75f ? Vector3.up : Vector3.right);
        }

        /// <summary>Legs that nobody sees carry whoever has none, and whoever has no arms holds things in the mouth.</summary>
        void Ghost(int side, bool arm)
        {
            string s = side < 0 ? "_L" : "_R";
            if (arm)
            {
                var mouth = kin.Of(KinPart.Kind.Mouth).FirstOrDefault();
                var at = kin.On(mouth?.along ?? 1.25f, mouth == null || mouth.Single ? 0f : mouth.round);
                Vector3 p = at.at + at.out_ * (at.r * 0.35f) + new Vector3(side * 0.02f, 0f, 0f);
                Bone_("Arm" + s, "Forearm" + s, "Hand" + s, flesh.Find("Head"), new Limb { a = p, b = p + at.out_ * 0.02f, c = p + at.out_ * 0.04f });
            }
            else
            {
                var p = new Vector3(side * 0.1f, 0.34f, kin.spine[hips].z);
                Bone_("Thigh" + s, "Shin" + s, "Foot" + s, flesh.Find("Hips"), new Limb { a = p, b = p + new Vector3(0f, -0.15f, 0.02f), c = p + new Vector3(0f, -0.29f, 0f) });
            }
        }

        // ------------------------------------------------------------ pointing at it

        /// <summary>What a ray hits first: which part, on which side and where. Null for nothing.</summary>
        /// <param name="only">-1 for only the body, and null for everything.</param>
        public (int bit, int side, Vector3 at)? Hit(Vector3 from, Vector3 way, int? only = null, int? but = null)
        {
            float best = float.MaxValue;
            (int, int, Vector3)? found = null;
            var p = flesh.points; var t = flesh.triangles;
            foreach (var piece in pieces)
            {
                if (only.HasValue && piece.bit != only.Value || but.HasValue && piece.bit == but.Value) continue;
                for (int i = piece.from; i < piece.to; i += 3)
                {
                    Vector3 a = p[t[i]], e1 = p[t[i + 1]] - a, e2 = p[t[i + 2]] - a, h = Vector3.Cross(way, e2);
                    float det = Vector3.Dot(e1, h);
                    if (det > -1e-9f && det < 1e-9f) continue;
                    float inv = 1f / det;
                    var s = from - a;
                    float u = inv * Vector3.Dot(s, h);
                    if (u < 0f || u > 1f) continue;
                    var q = Vector3.Cross(s, e1);
                    float v = inv * Vector3.Dot(way, q);
                    if (v < 0f || u + v > 1f) continue;
                    float d = inv * Vector3.Dot(e2, q);
                    if (d > 0.001f && d < best) { best = d; found = (piece.bit, piece.side, from + way * d); }
                }
            }
            return found;
        }

        // ------------------------------------------------------------ somebody made like that

        static readonly Dictionary<string, KinBody> made = new Dictionary<string, KinBody>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Forget() => made.Clear();

        /// <summary>As they are among people: tall enough to be talked to, and no bigger than a door.</summary>
        public static float Fit(KinBody b)
        {
            float f = 1f;
            if (b.height > 2.5f) f = 2.5f / b.height;
            if (b.Length * f > 2.9f) f = 2.9f / b.Length;
            return b.height * f < 0.85f ? Mathf.Min(0.85f / b.height, 2.9f / Mathf.Max(b.Length, 0.1f)) : f;
        }

        public static KinBody For(string code)
        {
            if (made.TryGetValue(code, out var known) && known.mesh != null) return known;
            var kin = Kin.From(code) ?? Kin.Fresh();
            bool plain = PhoneGraphics.Sparing;
            var body = new KinBody(kin, plain);
            // Whoever has no legs lies on the ground
            if (kin.Legs.Count == 0 && body.lowest > 0.01f) { foreach (var k in kin.spine) k.y -= body.lowest; body = new KinBody(kin, plain); }
            float fit = Fit(body);
            if (Mathf.Abs(fit - 1f) > 0.01f) body = new KinBody(kin.Scaled(fit), plain);
            body.mesh = body.flesh.Make(kin.Called);
            if (made.Count > 160) { foreach (var old in made.Values) if (old.mesh != null) UnityEngine.Object.Destroy(old.mesh); made.Clear(); }
            return made[code] = body;
        }

        /// <summary>The bones and the skin on them, as they stand in the creator.</summary>
        public (Transform[] bones, SkinnedMeshRenderer skin) Stand(Transform root)
        {
            var bones = new Transform[flesh.bones.Count];
            for (int i = 0; i < bones.Length; i++)
            {
                var b = flesh.bones[i];
                bones[i] = new GameObject(b.name) { layer = root.gameObject.layer }.transform;
                bones[i].SetParent(b.parent < 0 ? root : bones[b.parent], false);
                bones[i].localPosition = b.parent < 0 ? b.at : b.at - flesh.bones[b.parent].at;
            }
            var skin_ = root.gameObject.AddComponent<SkinnedMeshRenderer>();
            skin_.sharedMesh = mesh;
            skin_.bones = bones;
            skin_.sharedMaterial = Resources.Load<Material>("Planet/Gear");
            var box = mesh.bounds;
            box.Expand(box.size.magnitude * 0.6f + 0.5f);
            skin_.localBounds = box;
            skin_.quality = SkinQuality.Bone2;
            skin_.shadowCastingMode = ShadowCastingMode.On;
            skin_.lightProbeUsage = LightProbeUsage.Off;
            skin_.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return (bones, skin_);
        }

        public static PrologueActor Cast(string name, WandererLook look, Transform parent)
        {
            var kind = For(look.made);
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            var body = new GameObject("Body").transform;
            body.SetParent(root, false);
            var (bones, skin) = kind.Stand(body);
            var who = body.gameObject.AddComponent<WandererBody>();
            who.Made(skin, kind.height);
            var actor = root.gameObject.AddComponent<PrologueActor>();
            actor.Take(who, kind, bones);
            return actor;
        }
    }
}
