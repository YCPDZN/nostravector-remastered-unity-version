using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What a species of the player's own can become once Hak Chompjak has asked for five of them.</summary>
    public enum Uplift { None, Crew, Governor, Empire }

    /// <summary>One bead of a spine: how high, how far ahead, and how thick the body is there. In metres.</summary>
    [Serializable]
    public class Knot
    {
        public float y, z, r;
        public Knot() { }
        public Knot(float y, float z, float r) { this.y = y; this.z = z; this.r = r; }
        public Vector3 At => new Vector3(0f, y, z);
    }

    /// <summary>Something that sits on the body: an eye, a leg, a horn. What sits on one side sits on the other as well.</summary>
    [Serializable]
    public class Bit
    {
        public string part = "";
        /// <summary>0 at the last bead of the spine and 1 at the first, and a quarter further over the round ends. Degrees from the back round to the belly.</summary>
        public float along, round;
        public float size = 1f, turn;
        /// <summary>Limbs: where the hand or the foot is, seen from the shoulder or the hip, on the right side; a foot is always on the ground. And how far the knee is out of the straight line.</summary>
        public Vector3 reach, knee;
        public Bit Clone() => (Bit)MemberwiseClone();
        public KinPart Part => KinPart.Get(part);
        /// <summary>There is one of it, in the middle.</summary>
        public bool Single => Part != null && !Part.Limb && (round < 9f || round > 171f || along > 1.235f || along < -0.235f);
    }

    /// <summary>
    /// A species the player has made in the Species Creator (KinCreator.cs): a spine with parts on it and three colours. It is written into the look of
    /// everybody who belongs to it as a short code, so nobody changes when the species is changed or deleted later.
    /// </summary>
    [Serializable]
    public class Kin
    {
        public const int FewestKnots = 4, MostKnots = 12, MostBits = 40;
        public string id = "", name = "";
        public List<Knot> spine = new List<Knot>();
        public List<Bit> bits = new List<Bit>();
        public Color32 skin = new Color32(66, 132, 120, 255), mark = new Color32(28, 62, 70, 255), trim = new Color32(226, 150, 70, 255);
        public int pattern = 1;
        /// <summary>What they have become, and who of them it is: the companion, the governor, or whoever rules their empire. From then on nobody changes them any more.</summary>
        public Uplift path;
        public string person = "";

        public string Called => string.IsNullOrWhiteSpace(name) ? "Unnamed" : name;

        /// <summary>A small round body to begin with: nothing is on it yet.</summary>
        public static Kin Fresh() => new Kin
        {
            id = Person.NewId(),
            spine = new List<Knot> { new Knot(0.72f, -0.52f, 0.10f), new Knot(0.76f, -0.26f, 0.20f), new Knot(0.80f, 0.02f, 0.25f), new Knot(0.88f, 0.28f, 0.22f), new Knot(0.98f, 0.52f, 0.19f) }
        };

        public Kin Clone()
        {
            var k = (Kin)MemberwiseClone();
            k.spine = spine.ConvertAll(s => new Knot(s.y, s.z, s.r));
            k.bits = bits.ConvertAll(b => b.Clone());
            return k;
        }

        /// <summary>The same in another size.</summary>
        public Kin Scaled(float by)
        {
            var k = Clone();
            foreach (var s in k.spine) { s.y *= by; s.z *= by; s.r *= by; }
            foreach (var b in k.bits) { b.reach *= by; b.knee *= by; }
            return k;
        }

        // ------------------------------------------------------------ as a code

        /// <summary>The body and the colours in one line, in millimetres and degrees.</summary>
        public string Code
        {
            get
            {
                var s = new StringBuilder("k1|");
                s.Append((name ?? "").Replace('|', ' ').Replace(';', ' ')).Append('|');
                s.Append(Hex(skin)).Append(',').Append(Hex(mark)).Append(',').Append(Hex(trim)).Append(',').Append(pattern).Append('|');
                int M(float v) => Mathf.RoundToInt(v * 1000f);
                s.Append(string.Join(";", spine.Select(k => $"{M(k.y)},{M(k.z)},{M(k.r)}"))).Append('|');
                s.Append(string.Join(";", bits.Select(b => $"{b.part},{M(b.along)},{Mathf.RoundToInt(b.round)},{M(b.size)},{Mathf.RoundToInt(b.turn)}"
                    + (b.Part?.Limb == true ? $",{M(b.reach.x)},{M(b.reach.y)},{M(b.reach.z)},{M(b.knee.x)},{M(b.knee.y)},{M(b.knee.z)}" : ""))));
                return s.ToString();
            }
        }

        /// <summary>Null for anything that is not one.</summary>
        public static Kin From(string code)
        {
            if (string.IsNullOrEmpty(code) || !code.StartsWith("k1|", StringComparison.Ordinal)) return null;
            var parts = code.Split('|');
            if (parts.Length < 5) return null;
            try
            {
                float F(string v) => int.Parse(v, CultureInfo.InvariantCulture) / 1000f;
                var paint = parts[2].Split(',');
                var k = new Kin { name = parts[1], skin = Unhex(paint[0]), mark = Unhex(paint[1]), trim = Unhex(paint[2]), pattern = int.Parse(paint[3], CultureInfo.InvariantCulture) };
                foreach (string one in parts[3].Split(';')) { var v = one.Split(','); k.spine.Add(new Knot(F(v[0]), F(v[1]), F(v[2]))); }
                foreach (string one in parts[4].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var v = one.Split(',');
                    if (KinPart.Get(v[0]) == null) continue;
                    var b = new Bit { part = v[0], along = F(v[1]), round = F(v[2]) * 1000f, size = F(v[3]), turn = F(v[4]) * 1000f };
                    if (v.Length > 10) { b.reach = new Vector3(F(v[5]), F(v[6]), F(v[7])); b.knee = new Vector3(F(v[8]), F(v[9]), F(v[10])); }
                    k.bits.Add(b);
                }
                return k.spine.Count >= FewestKnots ? k : null;
            }
            catch (Exception e) when (e is FormatException || e is IndexOutOfRangeException || e is OverflowException) { return null; }
        }

        static string Hex(Color32 c) => $"{c.r:x2}{c.g:x2}{c.b:x2}";
        static Color32 Unhex(string s) { int v = int.Parse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture); return new Color32((byte)(v >> 16), (byte)(v >> 8), (byte)v, 255); }

        /// <summary>Somebody of them. No two have quite the same shade or size, but the first is as they were painted.</summary>
        /// <param name="which">0 for the colours as they are.</param>
        public WandererLook Somebody(string callsign, int which = 0) => new WandererLook { callsign = callsign, species = Species.Human, beard = false, made = Shade(which).Code };

        public Kin Shade(int which)
        {
            var k = Clone();
            if (which <= 0) return k;
            var luck = new System.Random(which * 7919 + 13);
            float turn = (float)(luck.NextDouble() - 0.5) * 0.16f, light = 0.82f + (float)luck.NextDouble() * 0.36f, big = 0.92f + (float)luck.NextDouble() * 0.16f;
            Color32 Other(Color32 c) { Color.RGBToHSV(c, out float h, out float s, out float v); return Color.HSVToRGB(Mathf.Repeat(h + turn, 1f), s, Mathf.Clamp01(v * light)); }
            k.skin = Other(skin); k.mark = Other(mark);
            return k.Scaled(big);
        }

        // ------------------------------------------------------------ its skin

        public struct Spot { public Vector3 at, out_, ahead, middle; public float r; }

        static float Spline(float a, float b, float c, float d, float t) => b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));

        /// <summary>The middle of the body at a place along the spine, and how thick it is there.</summary>
        public (Vector3 at, float r) Middle(float along)
        {
            int n = spine.Count;
            float u = Mathf.Clamp01(along) * (n - 1);
            int i = Mathf.Min((int)u, n - 2);
            float t = u - i;
            Knot a = spine[Mathf.Max(i - 1, 0)], b = spine[i], c = spine[i + 1], d = spine[Mathf.Min(i + 2, n - 1)];
            return (new Vector3(0f, Spline(a.y, b.y, c.y, d.y, t), Spline(a.z, b.z, c.z, d.z, t)), Mathf.Max(0.02f, Spline(a.r, b.r, c.r, d.r, t)));
        }

        public Vector3 Way(float along)
        {
            float a = Mathf.Clamp(along, 0.01f, 0.99f), e = 0.02f;
            var way = Middle(a + e).at - Middle(a - e).at;
            return way.sqrMagnitude > 1e-8f ? way.normalized : Vector3.forward;
        }

        /// <summary>A place on the skin of the right side.</summary>
        public Spot On(float along, float round)
        {
            var (middle, r) = Middle(along);
            var way = Way(along);
            var up = Vector3.Cross(way, Vector3.right);
            float a = round * Mathf.Deg2Rad;
            var side = up * Mathf.Cos(a) + Vector3.right * Mathf.Sin(a);
            float over = along > 1f ? along - 1f : along < 0f ? along : 0f;
            if (over == 0f) return new Spot { at = middle + side * r, out_ = side, ahead = way, middle = middle, r = r };
            // Over the round ends
            float s = Mathf.Sign(over), f = Mathf.Clamp01(Mathf.Abs(over) / 0.25f) * Mathf.PI * 0.5f;
            var out_ = side * Mathf.Cos(f) + way * (s * Mathf.Sin(f));
            return new Spot { at = middle + out_ * r, out_ = out_, ahead = way * Mathf.Cos(f) - side * (s * Mathf.Sin(f)), middle = middle, r = r };
        }

        /// <summary>The place on the skin that is nearest to a point, on the right side.</summary>
        public (float along, float round) Nearest(Vector3 p)
        {
            p.x = Mathf.Abs(p.x);
            float best = float.MaxValue, at = 0.5f;
            for (int i = 0; i <= 60; i++)
            {
                float t = i / 60f;
                var (m, r) = Middle(t);
                float d = (p - m).sqrMagnitude - r * r * 0.5f;
                if (d < best) { best = d; at = t; }
            }
            var (middle, _) = Middle(at);
            var way = Way(at);
            var off = p - middle;
            float beyond = Vector3.Dot(off, way);
            var flat = off - way * beyond;
            float round = Mathf.Atan2(flat.x, Vector3.Dot(flat, Vector3.Cross(way, Vector3.right))) * Mathf.Rad2Deg;
            if (at >= 1f && beyond > 0f || at <= 0f && beyond < 0f) at += Mathf.Sign(beyond) * Mathf.Atan2(Mathf.Abs(beyond), flat.magnitude) / (Mathf.PI * 0.5f) * 0.25f;
            return (at, Mathf.Clamp(round, 0f, 180f));
        }

        // ------------------------------------------------------------ what it is like

        public IEnumerable<Bit> Of(KinPart.Kind kind) => bits.Where(b => b.Part?.kind == kind);
        /// <summary>From the rump on. Two on every one of them.</summary>
        public List<Bit> Legs => Of(KinPart.Kind.Leg).OrderBy(b => b.along).ToList();
        /// <summary>From the head back.</summary>
        public List<Bit> Arms => Of(KinPart.Kind.Arm).OrderByDescending(b => b.along).ToList();

        /// <summary>What there still has to be before anybody can live like that. Null when nothing is missing.</summary>
        public string Missing => !Of(KinPart.Kind.Mouth).Any() ? "It needs a mouth: it has to eat, and to talk to you." : !Of(KinPart.Kind.Eye).Any() ? "It needs at least one eye." : null;

        /// <summary>A line about how it gets by.</summary>
        public string Reads
        {
            get
            {
                int legs = Legs.Count * 2, arms = Arms.Count * 2;
                bool flies = Of(KinPart.Kind.Wing).Any();
                string moves = legs == 0 ? flies ? "Glides along on its belly, and flies" : "Glides along on its belly" : $"Walks on {Number(legs)} legs{(flies ? ", and flies" : "")}";
                string eats = Of(KinPart.Kind.Mouth).FirstOrDefault()?.Part.eats;
                string holds = arms == 0 ? "Carries things in its mouth" : $"Has {Number(arms)} hands";
                bool armed = Of(KinPart.Kind.Horn).Any();
                return $"{moves}.  {holds}.{(eats != null ? $"  Eats {eats}." : "")}{(armed ? "  Nobody to pick a fight with." : "")}";
            }
        }
        static string Number(int n) => n switch { 2 => "two", 4 => "four", 6 => "six", 8 => "eight", 10 => "ten", _ => n.ToString() };
    }
}
