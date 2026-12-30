using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The plates of a set of armour. Every species already wears a suit; a set recolours it and adds a helmet, shoulders, a
    /// breastplate, knees and boots in its own material. The same plates go on a mannequin.
    /// </summary>
    public static class Armoury
    {
        /// <summary>Where a body has its joints, in its own frame, and how far it bulges in front of them. Side -1 is the left.</summary>
        public struct Fit
        {
            public Vector3 skull, arm, forearm, hand, knee, foot;
            public float head, chest, kneecap, shin, toe, size;
            public bool beaked;
        }

        static Fit Of(Species species, bool suit, float height) => species switch
        {
            Species.Erisian => new Fit { head = 0.137f, chest = 0.224f, kneecap = 0.190f, shin = 0.100f, toe = 0.221f, skull = new Vector3(0f, 0.155f, 0.050f) },
            Species.Chompy => new Fit { head = 0.142f, chest = 0.209f, kneecap = 0.146f, shin = 0.065f, toe = 0.189f, skull = new Vector3(0f, 0.180f, 0.012f) },
            Species.Grek => new Fit { head = 0.150f, chest = 0.242f, kneecap = 0.157f, shin = 0.070f, toe = 0.261f, skull = new Vector3(0f, 0.180f, 0.022f) },
            Species.Taredesiban => new Fit { head = 0.134f, chest = 0.262f, kneecap = 0.242f, shin = 0.107f, toe = 0.248f, skull = new Vector3(0f, 0.160f, 0.036f) },
            Species.Oilkoumene => new Fit { head = 0.175f, chest = 0.236f, kneecap = 0.165f, shin = 0.135f, toe = 0.290f, skull = new Vector3(0f, 0.200f, 0.080f), beaked = true },
            Species.Hamadalian => new Fit { head = 0.128f, chest = 0.205f, kneecap = 0.112f, shin = 0.062f, toe = 0.180f, skull = new Vector3(0f, 0.190f, 0.078f) },
            Species.Minotaurus => new Fit { head = 0.165f, chest = 0.700f, kneecap = 0.800f, shin = 0.640f, toe = 0.810f, skull = new Vector3(-0.028f, 0.185f, 0.170f), beaked = true },
            Species.Grob => new Fit { head = 0.136f, chest = 0.232f, kneecap = 0.140f, shin = 0.075f, toe = 0.162f, skull = new Vector3(0f, 0.205f, 0.098f) },
            Species.Conqrix => new Fit { head = 0.196f, chest = 0.405f, kneecap = 0.357f, shin = 0.280f, toe = 0.315f, skull = new Vector3(0f, 0.240f, 0.075f) },
            _ when suit => new Fit { head = 0.165f, chest = 0.301f, kneecap = 0.186f, shin = 0.124f, toe = 0.233f, skull = new Vector3(0f, 0.150f, 0.018f) },
            _ => new Fit { head = 0.132f, chest = 0.233f, kneecap = 0.158f, shin = 0.094f, toe = 0.203f, skull = new Vector3(0f, 0.170f, 0.012f) }
        };

        static readonly Fit Wooden = new Fit
        {
            head = 0.122f, chest = 0.185f, kneecap = 0.075f, shin = 0.062f, toe = 0.17f, size = 0.92f, skull = new Vector3(0f, 1.69f, 0.01f),
            arm = Figure.Shoulder(1f), forearm = Figure.Elbow(1f), hand = Figure.Wrist(1f), knee = Figure.Knee(1f), foot = Figure.Ankle(1f)
        };

        // ------------------------------------------------------------ the plates

        /// <summary>A pen for each bone; a mannequin gives the same one every time. In these drawings the body looks towards +z.</summary>
        public delegate Pen PenFor(string bone);

        static void Draw(int slot, Matter m, Fit f, PenFor pen)
        {
            Color body = m.body, edge = m.edge, light = Pen.Shade(m.body, 1.22f);
            bool shines = m.glow.maxColorComponent > 0f;
            float s = f.size;
            switch (slot)
            {
                case 0:
                {
                    var p = pen("Head");
                    Vector3 c = f.skull, r = new Vector3(f.head, f.head * 1.12f, f.head * 1.12f);
                    if (!f.beaked)
                    {
                        p.Paint(body).Dome(c, r * 1.05f, 0.18f, 0.995f, 20, 6);
                        p.Paint(edge).Dome(c, r * 1.10f, 0.12f, 0.36f, 20, 1);
                        foreach (float side in Sides)
                            p.Paint(body).Block(c + new Vector3(side * r.x * 1.02f, -r.y * 0.72f, r.z * 0.10f), c + new Vector3(side * r.x * 0.86f, -r.y * 0.62f, r.z * 0.58f), c + new Vector3(side * r.x * 0.96f, -r.y * 0.62f, r.z * 0.62f), c + new Vector3(side * r.x * 1.14f, -r.y * 0.72f, r.z * 0.08f),
                                c + new Vector3(side * r.x * 1.00f, r.y * 0.26f, -r.z * 0.22f), c + new Vector3(side * r.x * 0.92f, r.y * 0.26f, r.z * 0.48f), c + new Vector3(side * r.x * 1.03f, r.y * 0.26f, r.z * 0.52f), c + new Vector3(side * r.x * 1.13f, r.y * 0.26f, -r.z * 0.24f));
                    }
                    // The crest: a fin from the brow to the back of the head.
                    for (int i = 0; i < 7; i++)
                    {
                        float a = Mathf.Lerp(62f, -58f, i / 6f) * Mathf.Deg2Rad, b = Mathf.Lerp(62f, -58f, (i + 1) / 6f) * Mathf.Deg2Rad, rise = 1.10f + 0.22f * Mathf.Sin(i / 6f * Mathf.PI), rise2 = 1.10f + 0.22f * Mathf.Sin(Mathf.Min(1f, (i + 1) / 6f) * Mathf.PI);
                        if (i == 6) break;
                        Vector3 V(float angle, float far, float x) => c + new Vector3(x, Mathf.Cos(angle) * r.y * far, Mathf.Sin(angle) * r.z * far);
                        const float w = 0.013f;
                        p.Paint(light).Block(V(b, 1.0f, -w), V(a, 1.0f, -w), V(a, 1.0f, w), V(b, 1.0f, w), V(b, rise2, -w * 0.6f), V(a, rise, -w * 0.6f), V(a, rise, w * 0.6f), V(b, rise2, w * 0.6f));
                    }
                    if (shines) p.Shine(m.glow); else p.Paint(light);
                    p.Crystal(c + new Vector3(0f, r.y * 0.30f, r.z * 1.02f), new Vector3(0f, 0.8f, 0.55f), 0.018f * s, 0.075f * s);
                    break;
                }
                case 1:
                {
                    var p = pen("Chest");
                    float z = f.chest, y = f.arm.y, w = Mathf.Abs(f.arm.x);
                    // Two breastplates that meet in a keel, and a gorget above them.
                    foreach (float side in Sides)
                    {
                        Vector3 a = new Vector3(0f, y - 0.27f * s, z - 0.045f * s), b = new Vector3(side * w * 0.62f, y - 0.22f * s, z - 0.085f * s), c = new Vector3(side * w * 0.70f, y - 0.03f * s, z - 0.095f * s), d = new Vector3(0f, y - 0.02f * s, z - 0.050f * s);
                        Vector3 e = a + new Vector3(0f, 0f, 0.058f * s), g = b + new Vector3(0f, 0f, 0.030f * s), h = c + new Vector3(0f, 0f, 0.030f * s), k = d + new Vector3(0f, 0f, 0.050f * s);
                        p.Paint(side < 0f ? body : Pen.Shade(body, 0.94f));
                        if (side > 0f) p.Block(a, d, c, b, e, k, h, g); else p.Block(b, c, d, a, g, h, k, e);
                    }
                    p.Paint(edge).Box(0f, y - 0.005f * s, z - 0.025f * s, w * 0.9f, 0.028f * s, 0.05f * s);
                    if (shines) p.Shine(m.glow); else p.Paint(light);
                    p.Crystal(new Vector3(0f, y - 0.17f * s, z + 0.004f * s), Vector3.up, 0.024f * s, 0.10f * s);
                    foreach (float side in Sides)
                    {
                        var arm = pen(side < 0f ? "Arm_L" : "Arm_R");
                        var o = new Vector3(side * (w + 0.045f * s), y + 0.035f * s, f.arm.z);
                        arm.Paint(edge).Dome(o - new Vector3(0f, 0.045f * s, 0f), new Vector3(0.125f, 0.13f, 0.142f) * s, 0f, 0.97f, 14, 4);
                        arm.Paint(body).Dome(o, new Vector3(0.122f, 0.125f, 0.138f) * s, 0f, 0.99f, 14, 4);
                        arm.Paint(light).Dome(o, new Vector3(0.129f, 0.132f, 0.145f) * s, 0f, 0.16f, 14, 1);
                        if (shines) for (int i = 0; i < 3; i++) arm.Shine(m.glow).Crystal(o + new Vector3(side * (0.05f + 0.03f * i), 0.10f - 0.032f * i, 0f) * s, new Vector3(side * (0.5f + 0.4f * i), 1f - 0.2f * i, 0f), 0.016f * s, 0.075f * s);
                        var fore = pen(side < 0f ? "Forearm_L" : "Forearm_R");
                        Vector3 from = Side(f.forearm, side), to = Side(f.hand, side), along = to - from;
                        fore.Paint(body).Tube(from + along * 0.30f, from + along * 0.80f, 0.074f * s, 0.060f * s, 12, false);
                        fore.Paint(edge).Tube(from + along * 0.28f, from + along * 0.34f, 0.080f * s, 0.080f * s, 12).Tube(from + along * 0.76f, from + along * 0.82f, 0.066f * s, 0.066f * s, 12);
                    }
                    break;
                }
                case 2:
                    foreach (float side in Sides)
                    {
                        Vector3 k = Side(f.knee, side);
                        var shin = pen(side < 0f ? "Shin_L" : "Shin_R");
                        shin.Paint(edge).Dome(new Vector3(k.x, k.y, f.kneecap - 0.045f * s), new Vector3(0.078f, 0.092f, 0.066f) * s, -0.98f, 0.98f, 14, 6);
                        shin.Paint(body).Dome(new Vector3(k.x, k.y, f.kneecap - 0.034f * s), new Vector3(0.062f, 0.074f, 0.066f) * s, -0.98f, 0.98f, 14, 6);
                        if (shines) shin.Shine(m.glow).Box(k.x, k.y, f.kneecap + 0.033f * s, 0.012f * s, 0.07f * s, 0.008f * s);
                        // The guard over the thigh hangs from the hip and follows the thigh.
                        var thigh = pen(side < 0f ? "Thigh_L" : "Thigh_R");
                        float top = k.y + 0.30f * s, low = k.y + 0.12f * s, front = Mathf.Lerp(f.kneecap, f.chest, 0.15f) - 0.004f;
                        Plate(thigh, new Vector3(k.x - side * 0.025f, 0f, front), low, top, 0.075f * s, 0.092f * s, s, body, edge);
                    }
                    break;
                default:
                    foreach (float side in Sides)
                    {
                        Vector3 k = Side(f.knee, side), b = Side(f.foot, side);
                        var shin = pen(side < 0f ? "Shin_L" : "Shin_R");
                        float front = f.shin;
                        Plate(shin, new Vector3((k.x + b.x) * 0.5f, 0f, front), b.y + 0.06f * s, k.y - 0.10f * s, 0.060f * s, 0.078f * s, s, body, edge);
                        if (shines) shin.Shine(m.glow).Box((k.x + b.x) * 0.5f, (k.y + b.y) * 0.5f - 0.02f * s, front + 0.026f * s, 0.010f * s, 0.16f * s, 0.008f * s);
                        if (f.beaked) continue;              // no boot fits claws
                        var foot = pen(side < 0f ? "Foot_L" : "Foot_R");
                        foot.Paint(body).Dome(new Vector3(b.x + side * 0.012f, 0.028f * s, f.toe - 0.085f * s), new Vector3(0.062f, 0.072f, 0.098f) * s, 0f, 0.99f, 14, 4);
                        foot.Paint(edge).Dome(new Vector3(b.x + side * 0.012f, 0.012f * s, f.toe - 0.085f * s), new Vector3(0.068f, 0.080f, 0.104f) * s, 0f, 0.36f, 14, 1);
                    }
                    break;
            }
        }

        /// <summary>A shield bent around the front of a limb.</summary>
        static void Plate(Pen pen, Vector3 at, float low, float high, float below, float above, float s, Color body, Color edge)
        {
            void Leaf(float grow, float lift, Color c)
            {
                pen.Paint(c);
                for (int i = 0; i < 3; i++)
                {
                    float a = (i - 1.5f) / 1.5f, b = (i - 0.5f) / 1.5f, deep = 0.034f * s;
                    Vector3 P(float t, float y, float wide, float out_) => new Vector3(at.x + t * (wide + grow), y, at.z + lift - t * t * deep + out_);
                    float y0 = low - grow, y1 = high + grow, thick = 0.014f * s;
                    pen.Block(P(a, y0, below, -thick), P(a, y0, below, thick), P(b, y0, below, thick), P(b, y0, below, -thick), P(a, y1, above, -thick), P(a, y1, above, thick), P(b, y1, above, thick), P(b, y1, above, -thick));
                }
            }
            Leaf(0.012f * s, 0f, edge);
            Leaf(0f, 0.010f * s, body);
        }

        static readonly float[] Sides = { -1f, 1f };
        static Vector3 Side(Vector3 p, float side) => new Vector3(Mathf.Abs(p.x) * side, p.y, p.z);

        // ------------------------------------------------------------ on a mannequin

        public static void OnFigure(Pen pen, Placed p)
        {
            for (int slot = 0; slot < p.worn.Count; slot++)
            {
                var (goes, matter) = Items.ArmourOf(p.worn[slot]);
                if (matter == null) continue;
                // Figures face the way the piece faces, which is -z.
                pen.At(new Vector3(p.x, p.y, p.z), p.turn + 180f);
                // Wood has no suit to recolour, so the plates need something under them.
                if (goes == 1) pen.Paint(Pen.Shade(matter.edge, 1.1f)).Dome(new Vector3(0f, 1.26f, 0f), new Vector3(0.212f, 0.262f, 0.148f), -0.8f, 0.97f, 18, 7);
                if (goes == 2) foreach (float side in Sides) pen.Paint(Pen.Shade(matter.edge, 1.1f)).Tube(Figure.Hip(side) + new Vector3(0f, 0.05f, 0f), Figure.Knee(side), 0.098f, 0.074f, 12);
                Draw(goes, matter, Wooden, _ => pen);
            }
        }

        // ------------------------------------------------------------ on somebody

        /// <summary>Dresses a body in what is worn and takes off what no longer is.</summary>
        public static void Dress(PrologueActor who, WandererLook look, SpeciesCatalog catalog, Belongings has) => Dress(who, look, catalog, has.worn);

        public static void Dress(PrologueActor who, WandererLook look, SpeciesCatalog catalog, List<string> worn)
        {
            // Nothing is cut for them
            if (look.Made) return;
            foreach (var old in who.GetComponentsInChildren<ArmourPiece>(true)) Object.Destroy(old.gameObject);
            who.Body.Apply(look, catalog[look.species]);
            if (!who.Rigged) who.Body.LetLimbsPart();
            var chest = worn.Count > 1 ? Items.ArmourOf(worn[1]).matter : null;
            if (chest != null) who.Body.Dye(chest.body, chest.edge);

            who.AtRest();
            var root = who.transform;
            Vector3 Joint(string name) { var b = who.Bone(name); return b != null ? Quaternion.Inverse(root.rotation) * (b.position - root.position) : Vector3.zero; }
            var fit = Of(look.species, !who.Body.TakesHead, who.Body.Height);
            fit.size = who.Body.Height / 1.85f;
            fit.skull += Joint("Head");
            fit.arm = Joint("Arm_R"); fit.forearm = Joint("Forearm_R"); fit.hand = Joint("Hand_R"); fit.knee = Joint("Shin_R"); fit.foot = Joint("Foot_R");
            var pens = new Dictionary<string, Pen>();
            for (int slot = 0; slot < worn.Count; slot++)
            {
                var (goes, matter) = Items.ArmourOf(worn[slot]);
                if (matter == null) continue;
                Draw(goes, matter, fit, bone => pens.TryGetValue(bone, out var known) ? known : pens[bone] = new Pen());
            }
            foreach (var pair in pens)
            {
                var bone = who.Bone(pair.Key);
                if (bone == null) continue;
                var piece = new GameObject("Armour", typeof(ArmourPiece)) { layer = who.gameObject.layer }.transform;
                piece.SetPositionAndRotation(root.position, root.rotation);
                Shown.Under(piece, pair.Value, "Armour");
                piece.SetParent(bone, true);
            }
        }
    }

    /// <summary>Marks what Armoury has hung on a body.</summary>
    public class ArmourPiece : MonoBehaviour { }
}
