using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// Every video of NostraTube, drawn with a few strokes: people are a helmet, a body and four lines. All of it is measured on a
    /// picture of 320 by 180, with the ground at 142. A new scene needs a line in Of, a line in Draw and a method.
    /// </summary>
    public class FilmScenes
    {
        public const float Wide = 320f, High = 180f;
        const float Ground = 142f, Turn = Mathf.PI * 2f;

        static readonly Color Ink = Items.Hex(0x10141E), Glass = Items.Hex(0x1C2A44), White = Items.Hex(0xF4F7FC), Snow = Items.Hex(0xE4EDF8), Steel = Items.Hex(0xAEB8C6), Wood = Items.Hex(0x8A5F3A), Fire = Items.Hex(0xFFA23D), Red = Items.Hex(0xE8574A), Beak = Items.Hex(0xF2A93B);

        readonly Painter2D p;
        readonly float scale;
        readonly Color suit, second;
        readonly string land;

        public FilmScenes(Painter2D painter, float scale, Color suit, Color second, string land)
        {
            p = painter; this.scale = scale; this.suit = suit; this.land = land;
            // Two people in one colour cannot be told apart.
            this.second = Mathf.Abs(suit.r - second.r) + Mathf.Abs(suit.g - second.g) + Mathf.Abs(suit.b - second.b) > 0.25f ? second : Items.Hex(0xEDEFF4);
            p.lineCap = LineCap.Round;
            p.lineJoin = LineJoin.Round;
        }

        /// <summary>The moment for the thumbnail, how long a round takes, and when in it something is heard.</summary>
        public static (float best, float loop, float cue, string sound) Of(string scene) => scene switch
        {
            "slip" => (1.95f, 4f, 2.25f, "thud"),
            "penguin" => (2.7f, 5f, 2.2f, "swing"),
            "jetpack" => (1.5f, 4.5f, 3.1f, "smash"),
            "dance" => (0.3f, 1.2f, 0.6f, null),
            "spar" => (0.52f, 2f, 0.5f, "clash"),
            "cook" => (3.4f, 4.5f, 3.1f, "smash"),
            "dig" => (1.28f, 1.3f, 0.78f, "thud"),
            "teleport" => (1.2f, 4f, 2f, "warp"),
            "snowball" => (1.72f, 4f, 1.7f, "splash"),
            "herd" => (0.9f, 3f, 1.5f, null),
            "unbox" => (2.45f, 4.5f, 2.3f, "thud"),
            "song" => (0.7f, 2.4f, 1f, null),
            "sleep" => (2.2f, 5f, 1f, null),
            _ => (0.35f, 3f, 1f, null)
        };

        public void Draw(string scene, float time)
        {
            float t = Mathf.Repeat(time, Of(scene).loop);
            Backdrop(scene == "dance" || scene == "song", time);
            switch (scene)
            {
                case "slip": Slip(t); break;
                case "penguin": Thief(t); break;
                case "jetpack": Flight(t); break;
                case "dance": Dancers(t); break;
                case "spar": Duel(t); break;
                case "cook": Kitchen(t); break;
                case "dig": Rock(t); break;
                case "teleport": Sandwich(t); break;
                case "snowball": Ambush(t); break;
                case "herd": Chase(t); break;
                case "unbox": Crate(t); break;
                case "song": Singer(t, time); break;
                case "sleep": Nap(t); break;
                default: Speaker(time); break;
            }
        }

        // ------------------------------------------------------------ shapes

        Vector2 S(float x, float y) => new Vector2(x, y) * scale;
        static float Ease(float from, float to, float t) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, t));

        void Box(float x, float y, float wide, float high, Color c)
        {
            p.fillColor = c;
            p.BeginPath();
            p.MoveTo(S(x, y)); p.LineTo(S(x + wide, y)); p.LineTo(S(x + wide, y + high)); p.LineTo(S(x, y + high));
            p.ClosePath();
            p.Fill();
        }

        void Shape(Color c, params Vector2[] points)
        {
            p.fillColor = c;
            p.BeginPath();
            p.MoveTo(points[0] * scale);
            for (int i = 1; i < points.Length; i++) p.LineTo(points[i] * scale);
            p.ClosePath();
            p.Fill();
        }

        void Dot(float x, float y, float radius, Color c)
        {
            if (radius <= 0.05f) return;
            p.fillColor = c;
            p.BeginPath();
            p.Arc(S(x, y), radius * scale, 0f, 360f);
            p.Fill();
        }

        void Line(Vector2 a, Vector2 b, float thick, Color c)
        {
            p.strokeColor = c;
            p.lineWidth = thick * scale;
            p.BeginPath();
            p.MoveTo(a * scale); p.LineTo(b * scale);
            p.Stroke();
        }

        void Bend(Vector2 a, Vector2 b, Vector2 c, float thick, Color colour)
        {
            p.strokeColor = colour;
            p.lineWidth = thick * scale;
            p.BeginPath();
            p.MoveTo(a * scale); p.LineTo(b * scale); p.LineTo(c * scale);
            p.Stroke();
        }

        static Vector2 Round(Vector2 v, float degrees)
        {
            float a = degrees * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }

        static Color Shade(Color c, float by) => new Color(c.r * by, c.g * by, c.b * by, 1f);
        static Color Clear(Color c, float a) => new Color(c.r, c.g, c.b, a);

        // ------------------------------------------------------------ people and penguins

        struct Pose
        {
            /// <summary>Degrees the whole of them is tipped over, to the right.</summary>
            public float roll;
            /// <summary>Degrees from hanging straight down, forwards. The second number of each pair bends the elbow or knee.</summary>
            public float armA, elbowA, armB, elbowB, legA, kneeA, legB, kneeB;
            /// <summary>1 looks to the right, -1 to the left.</summary>
            public float way;
            public bool scared;
        }

        /// <summary>Somebody in a suit, with their feet at this spot when they stand. Returns where their hands are.</summary>
        (Vector2 a, Vector2 b, Vector2 head) Man(float x, float y, float size, Color c, Pose q)
        {
            if (q.way == 0f) q.way = 1f;
            var hip = new Vector2(x, y - 22f * size);
            Vector2 At(float u, float v) => hip + Round(new Vector2(u * q.way, v) * size, q.roll);
            Vector2 Limb(Vector2 from, float angle, float length) => from + Round(new Vector2(Mathf.Sin(angle * Mathf.Deg2Rad) * q.way, Mathf.Cos(angle * Mathf.Deg2Rad)) * length * size, q.roll);
            Color back = Shade(c, 0.62f), dark = Shade(c, 0.42f);
            Vector2 neck = At(0f, -21f), head = At(1f, -31f);

            Vector2 kneeB = Limb(At(-1f, 0f), q.legB, 11.5f), footB = Limb(kneeB, q.legB - q.kneeB, 10.5f);
            Bend(At(-1f, 0f), kneeB, footB, 6.5f * size, back);
            Vector2 elbowB = Limb(neck, q.armB, 10f), handB = Limb(elbowB, q.armB + q.elbowB, 9.5f);
            Bend(neck, elbowB, handB, 5f * size, back);
            // A pack on the back, the body, and the near arm and leg.
            Line(At(-7f, -17f), At(-7f, -8f), 7f * size, dark);
            Line(At(0f, -17f), At(0f, -3f), 13f * size, c);
            Vector2 kneeA = Limb(At(1f, 0f), q.legA, 11.5f), footA = Limb(kneeA, q.legA - q.kneeA, 10.5f);
            Bend(At(1f, 0f), kneeA, footA, 6.5f * size, Shade(c, 0.85f));
            Line(footA, footA + Round(new Vector2(3.5f * q.way, 0f) * size, q.roll), 5f * size, dark);
            Line(footB, footB + Round(new Vector2(3.5f * q.way, 0f) * size, q.roll), 5f * size, dark);
            Dot(head.x, head.y, 9.6f * size, c);
            var face = At(3.4f, -31f);
            Dot(face.x, face.y, 6.6f * size, Glass);
            if (q.scared) { var e1 = At(2.6f, -32f); var e2 = At(7f, -32f); Dot(e1.x, e1.y, 2f * size, White); Dot(e2.x, e2.y, 2f * size, White); Dot(e1.x, e1.y, 0.8f * size, Ink); Dot(e2.x, e2.y, 0.8f * size, Ink); }
            else { var shine = At(5.4f, -33.4f); Dot(shine.x, shine.y, 1.7f * size, Items.Hex(0x9CC6FF)); }
            Vector2 elbowA = Limb(neck, q.armA, 10f), handA = Limb(elbowA, q.armA + q.elbowA, 9.5f);
            Bend(neck, elbowA, handA, 5f * size, Shade(c, 1.12f));
            return (handA, handB, head);
        }

        static Pose Walking(float t, float way = 1f)
        {
            float s = Mathf.Sin(t * Turn);
            return new Pose { way = way, legA = 26f * s, kneeA = Mathf.Max(0f, -s) * 34f + 6f, legB = -26f * s, kneeB = Mathf.Max(0f, s) * 34f + 6f, armA = -28f * s, elbowA = 24f, armB = 28f * s, elbowB = 24f };
        }

        void Penguin(float x, float y, float size, float way, float wing, float tilt = 0f)
        {
            Vector2 At(float u, float v) => new Vector2(x, y) + Round(new Vector2(u * way, v) * size, tilt);
            Line(At(-4f, -1f), At(-1f, -1f), 3f * size, Beak);
            Line(At(3f, -1f), At(6f, -1f), 3f * size, Beak);
            Line(At(0f, -20f), At(0f, -10f), 17f * size, Ink);
            Line(At(3f, -17f), At(3f, -9f), 11f * size, White);
            Vector2 head = At(1f, -29f), cheek = At(4.5f, -27.5f), eye = At(3.4f, -30.5f);
            Dot(head.x, head.y, 7.4f * size, Ink);
            Dot(cheek.x, cheek.y, 3.7f * size, White);
            Shape(Beak, At(7f, -30f), At(13.5f, -27.5f), At(7f, -25.5f));
            Dot(eye.x, eye.y, 1.5f * size, White);
            Line(At(-5f, -20f), At(-5f - Mathf.Sin(wing * Mathf.Deg2Rad) * 11f, -20f + Mathf.Cos(wing * Mathf.Deg2Rad) * 11f), 4.4f * size, Shade(Ink, 1.7f));
        }

        void Pickaxe(Vector2 at, float angle, float size = 1f)
        {
            Vector2 way = Round(new Vector2(0f, -1f), angle), side = Round(new Vector2(1f, 0f), angle), top = at + way * 24f * size;
            Line(at - way * 5f * size, top, 3f * size, Wood);
            Bend(top - side * 11f * size - way * -4f * size, top, top + side * 11f * size - way * -4f * size, 3.6f * size, Steel);
        }

        void Puff(float x, float y, float grown, Color c, int many = 7)
        {
            if (grown <= 0f || grown >= 1f) return;
            for (int i = 0; i < many; i++)
            {
                float a = i * Turn / many + 0.4f, far = 8f + 32f * grown;
                Dot(x + Mathf.Cos(a) * far, y + Mathf.Sin(a) * far * 0.7f, 9f * (1f - grown), Clear(c, 0.9f * (1f - grown * 0.5f)));
            }
        }

        void Star(float x, float y, float radius, Color c)
        {
            var points = new Vector2[16];
            for (int i = 0; i < 16; i++) points[i] = new Vector2(x, y) + Round(new Vector2(0f, -radius * (i % 2 == 0 ? 1f : 0.52f)), i * 22.5f);
            Shape(c, points);
        }

        // ------------------------------------------------------------ where it was filmed

        void Backdrop(bool night, float time)
        {
            Color sky, low, floor, far;
            (sky, low, far, floor) = land switch
            {
                "desert" => (Items.Hex(0x5AA7D8), Items.Hex(0xF4D9A6), Items.Hex(0xD79B5C), Items.Hex(0xE9BE7C)),
                "city" => (Items.Hex(0x33406E), Items.Hex(0xE39B7B), Items.Hex(0x27304E), Items.Hex(0x656E82)),
                "green" => (Items.Hex(0x57A5DE), Items.Hex(0xD3EDF0), Items.Hex(0x4B8B63), Items.Hex(0x79B65C)),
                _ => (Items.Hex(0x274E86), Items.Hex(0xA8CDEB), Items.Hex(0x86A9CC), Snow)
            };
            if (night) { sky = Items.Hex(0x0D1330); low = Items.Hex(0x35346B); far = Shade(far, 0.45f); floor = Shade(floor, 0.62f); }
            const int Bands = 12;
            for (int i = 0; i < Bands; i++) Box(0f, i * Ground / Bands, Wide, Ground / Bands + 0.7f, Color.Lerp(sky, low, i / (Bands - 1f)));
            if (!night) Dot(262f, 34f, 13f, Clear(White, 0.92f));
            else for (int i = 0; i < 18; i++) Dot(Mathf.Repeat(i * 61.8f, Wide), 6f + Mathf.Repeat(i * 23.7f, 62f), 0.7f + 0.5f * Mathf.Sin(time * 3f + i), White);
            switch (land)
            {
                case "city":
                    for (int i = 0; i < 9; i++)
                    {
                        float x = i * 37f - 6f, high = 34f + Mathf.Repeat(i * 47f, 52f);
                        Box(x, Ground - high, 31f, high, Shade(far, 0.9f + 0.25f * (i % 3)));
                        for (int k = 0; k < 6; k++) if ((i * 5 + k * 3) % 4 != 0 && k * 11f < high - 16f) Box(x + 6f + 11f * (k % 2), Ground - high + 8f + k * 11f, 6f, 5f, Items.Hex(0xFFD98A));
                    }
                    break;
                case "desert":
                    Shape(far, new Vector2(18f, Ground), new Vector2(74f, 84f), new Vector2(130f, Ground));
                    Shape(Shade(far, 0.82f), new Vector2(74f, 84f), new Vector2(130f, Ground), new Vector2(88f, Ground));
                    Shape(Shade(far, 1.08f), new Vector2(170f, Ground), new Vector2(250f, 116f), new Vector2(330f, Ground));
                    break;
                case "green":
                    Dot(70f, 190f, 86f, far); Dot(230f, 204f, 98f, Shade(far, 1.12f));
                    for (int i = 0; i < 4; i++) { float x = 26f + i * 88f; Box(x - 2f, Ground - 22f, 4f, 22f, Wood); Dot(x, Ground - 28f, 12f, Shade(far, 0.8f)); }
                    break;
                default:
                    Shape(far, new Vector2(-20f, Ground), new Vector2(60f, 74f), new Vector2(140f, Ground));
                    Shape(White, new Vector2(39f, 91f), new Vector2(60f, 74f), new Vector2(81f, 91.5f), new Vector2(68f, 88f), new Vector2(58f, 95f), new Vector2(50f, 89f));
                    Shape(Shade(far, 0.9f), new Vector2(110f, Ground), new Vector2(205f, 92f), new Vector2(300f, Ground));
                    break;
            }
            Box(0f, Ground - 0.5f, Wide, High - Ground + 0.5f, floor);
            Box(0f, Ground - 0.5f, Wide, 3f, Color.Lerp(floor, White, 0.4f));
        }

        // ------------------------------------------------------------ the scenes

        /// <summary>A confident walk, a foot that goes its own way, and a landing.</summary>
        void Slip(float t)
        {
            Shape(Clear(Items.Hex(0x9BD3F2), 0.95f), new Vector2(122f, 152f), new Vector2(150f, 146f), new Vector2(232f, 146f), new Vector2(252f, 154f), new Vector2(210f, 163f), new Vector2(140f, 161f));
            float x = Mathf.Lerp(20f, 160f, Mathf.Min(t / 1.5f, 1f)), flight = Mathf.InverseLerp(1.5f, 2.25f, t), y = 150f;
            if (t < 1.5f) { Man(x, y, 1.15f, suit, Walking(t * 1.6f)); return; }
            x += 34f * Mathf.Min(flight, 1f) + 14f * Ease(2.25f, 3f, t);
            float up = Mathf.Sin(Mathf.Clamp01(flight) * Mathf.PI) * 30f, down = flight >= 1f ? 16f : 0f, flail = Mathf.Sin(t * 30f) * 25f;
            var q = new Pose { roll = -88f * Mathf.Min(flight * 1.25f, 1f), scared = true, armA = 120f + flail, armB = -110f - flail, elbowA = 12f, elbowB = -12f, legA = 48f, kneeA = 10f, legB = 14f, kneeB = 24f };
            if (flight >= 1f) { q.armA = 95f; q.armB = -95f; q.legA = 6f + 10f * Mathf.Max(0f, Mathf.Sin(t * 9f)) * (3.4f - t); q.legB = -4f; }
            Man(x, y - up + down, 1.15f, suit, q);
            Puff(x, 152f, Mathf.InverseLerp(2.25f, 2.9f, t), White);
            if (t > 2.4f) for (int i = 0; i < 3; i++) { float a = t * 5f + i * Turn / 3f; Star(x - 40f + Mathf.Cos(a) * 17f, 112f + Mathf.Sin(a) * 5f, 4.4f, Items.Hex(0xFFE071)); }
        }

        /// <summary>He looks at it. He looks at us. It is gone.</summary>
        void Thief(float t)
        {
            // The owner digs in the snow with his back turned.
            Man(258f, 146f, 1.05f, suit, new Pose { way = 1f, roll = 24f, armA = 48f + 14f * Mathf.Sin(t * 8f), elbowA = 30f, armB = 30f + 14f * Mathf.Sin(t * 8f), elbowB = 30f, legA = -10f, legB = 16f, kneeB = 10f });
            bool has = t > 2.2f;
            float x = t < 1.4f ? Mathf.Lerp(-20f, 150f, t / 1.4f) : t < 2.6f ? 150f : Mathf.Lerp(150f, -60f, (t - 2.6f) / 1.7f);
            float way = t < 2.6f ? 1f : -1f, waddle = t < 1.4f || t > 2.6f ? Mathf.Sin(t * (t > 2.6f ? 26f : 15f)) * 9f : 0f;
            if (!has) Pickaxe(new Vector2(184f, 140f), 24f, 1.35f);
            Penguin(x, 154f, 1.75f, way, has ? 75f : 14f + Mathf.Abs(waddle) * 2f, waddle);
            if (has) Pickaxe(new Vector2(x + way * 16f, 120f), way * 34f + waddle, 1.35f);
            if (t > 2.6f) for (int i = 0; i < 3; i++) Puff(x + 30f + i * 14f, 152f, Mathf.Repeat(t * 2f + i * 0.33f, 1f) * 0.8f, White, 3);
            if (t > 1.5f && t < 2.15f) { Line(new Vector2(x + 2f, 78f), new Vector2(x + 2f, 66f), 4f, Red); Dot(x + 2f, 86f, 2.4f, Red); }
        }

        /// <summary>Up, round, and into the ground.</summary>
        void Flight(float t)
        {
            Box(40f, 146f, 46f, 5f, Shade(Steel, 0.7f));
            float x, y, roll;
            if (t < 0.6f) { x = 63f; y = 144f; roll = 0f; }
            else if (t < 1.2f) { float u = (t - 0.6f) / 0.6f; x = 63f + 40f * u * u; y = 144f - 74f * u * u; roll = 34f * u; }
            else if (t < 2.4f) { float a = (t - 1.2f) / 1.2f * Turn; x = 103f + 60f * (t - 1.2f) + 30f * Mathf.Sin(a); y = 70f - 24f * (1f - Mathf.Cos(a)) * 0.5f + 12f * Mathf.Sin(a); roll = 34f + 360f * (t - 1.2f) / 1.2f; }
            else if (t < 3.1f) { float u = (t - 2.4f) / 0.7f; x = 175f + 65f * u; y = 70f + 74f * u * u; roll = 34f + 130f * u; }
            else { x = 240f; y = 124f; roll = 180f; }
            bool crashed = t >= 3.1f, burning = t > 0.35f && !crashed;
            if (burning)
            {
                var back = new Vector2(x, y - 22f) + Round(new Vector2(-8f, 14f), roll);
                float f = 16f + 6f * Mathf.Sin(t * 60f);
                Line(back, back + Round(new Vector2(-1f, f), roll), 9f, Fire);
                Line(back, back + Round(new Vector2(-1f, f * 0.55f), roll), 5f, Items.Hex(0xFFF0B8));
                for (int i = 1; i < 6; i++) Dot(x - i * 9f * (t > 1.2f ? 1f : 0.3f), y - 14f + i * (t < 1.2f ? 11f : 2f), 3f + i, Clear(White, 0.5f - i * 0.08f));
            }
            float kick = crashed ? Mathf.Sin(t * 14f) * 22f * Mathf.Max(0f, 4.1f - t) : 0f, arms = burning && t > 0.6f ? 120f : 20f;
            Man(x, y, 1f, suit, new Pose { roll = roll, scared = t > 1.1f, armA = arms, armB = -arms, elbowA = 10f, legA = 12f + kick, kneeA = 14f, legB = -10f - kick, kneeB = 14f });
            if (crashed) { Dot(240f, 164f, 31f, land == "ice" ? Snow : Shade(Wood, 1.15f)); Puff(240f, 138f, Mathf.InverseLerp(3.1f, 3.9f, t), White, 9); }
        }

        void Dancers(float t)
        {
            float beat = Mathf.Sin(t / 1.2f * Turn), hop = Mathf.Abs(Mathf.Sin(t / 1.2f * Turn)) * 6f;
            for (int i = 0; i < 3; i++) Shape(Clear(i == 0 ? suit : i == 1 ? Items.Hex(0xFF7BD0) : second, 0.20f), new Vector2(60f + i * 100f, 0f), new Vector2(18f + i * 100f + beat * 30f, Ground + 14f), new Vector2(102f + i * 100f + beat * 30f, Ground + 14f));
            for (int i = 0; i < 3; i++)
            {
                // The one on the left is a little late.
                float b = i == 0 ? Mathf.Sin((t / 1.2f - 0.13f) * Turn) : beat, h = i == 1 ? hop * 1.6f : hop;
                Man(70f + i * 90f, 156f - h, i == 1 ? 1.65f : 1.2f, i == 1 ? suit : i == 0 ? second : Shade(second, 0.8f), new Pose
                {
                    way = b > 0f ? 1f : -1f, roll = b * 9f, armA = 120f + 40f * b, elbowA = 40f, armB = -60f + 60f * b, elbowB = -50f, legA = 16f + 12f * b, kneeA = 18f, legB = -18f + 12f * b, kneeB = -10f
                });
            }
            Box(150f, 160f, 20f, 13f, Shade(Steel, 0.45f)); Dot(160f, 166f, 4f + Mathf.Abs(beat) * 1.4f, Fire);
        }

        void Sword(Vector2 hand, float angle, Color c)
        {
            Vector2 way = Round(new Vector2(0f, -1f), angle), side = Round(new Vector2(1f, 0f), angle);
            Line(hand - way * 4f, hand + way * 5f, 3.4f, Wood);
            Line(hand + way * 5f - side * 5f, hand + way * 5f + side * 5f, 2.6f, Fire);
            Line(hand + way * 7f, hand + way * 40f, 3.2f, c);
        }

        void Duel(float t)
        {
            // Two strokes: the left one swings, then the right one.
            float left = Ease(0.2f, 0.5f, t) - Ease(0.7f, 1f, t), right = Ease(1.2f, 1.5f, t) - Ease(1.7f, 2f, t), bounce = Mathf.Sin(t * Turn) * 2f;
            var a = Man(116f + left * 16f - right * 8f, 154f + bounce * 0.3f, 1.5f, suit, new Pose { way = 1f, roll = left * 14f - right * 8f, armA = Mathf.Lerp(150f, 74f, left), elbowA = 10f, armB = -40f, elbowB = -20f, legA = 24f, kneeA = 26f, legB = -24f, kneeB = 6f });
            var b = Man(206f - right * 16f + left * 8f, 154f - bounce * 0.3f, 1.5f, second, new Pose { way = -1f, roll = -right * 14f + left * 8f, armA = Mathf.Lerp(150f, 74f, right), elbowA = 10f, armB = -40f, elbowB = -20f, legA = 24f, kneeA = 26f, legB = -24f, kneeB = 6f });
            Sword(a.a, Mathf.Lerp(14f, 62f, left) - right * 10f, White);
            Sword(b.a, -Mathf.Lerp(14f, 62f, right) + left * 10f, White);
            float flash = Mathf.Max(1f - Mathf.Abs(t - 0.52f) * 6f, 1f - Mathf.Abs(t - 1.52f) * 6f);
            if (flash > 0f) { Star(161f, 80f, 17f * flash, Items.Hex(0xFFE071)); Star(161f, 80f, 9f * flash, White); }
        }

        void Kitchen(float t)
        {
            float boom = Mathf.InverseLerp(3.1f, 3.9f, t);
            bool after = t > 3.1f;
            float shake = after ? 0f : Ease(1f, 3f, t) * Mathf.Sin(t * 50f) * 2.6f;
            // Fire, pot, and what wants to get out of it.
            for (int i = 0; i < 4; i++) Shape(i % 2 == 0 ? Fire : Red, new Vector2(156f + i * 13f, 160f), new Vector2(163f + i * 13f + Mathf.Sin(t * 13f + i) * 3f, 141f - 5f * Mathf.Abs(Mathf.Sin(t * 9f + i * 2f))), new Vector2(170f + i * 13f, 160f));
            Shape(Shade(Steel, 0.5f), new Vector2(150f + shake, 108f), new Vector2(218f + shake, 108f), new Vector2(210f + shake, 146f), new Vector2(158f + shake, 146f));
            Box(145f + shake, 105f, 78f, 6f, Shade(Steel, 0.75f));
            if (!after) for (int i = 0; i < 5; i++) { float u = Mathf.Repeat(t * 1.3f + i * 0.21f, 1f); Dot(160f + i * 12f + shake, 104f - u * 34f * Ease(0.2f, 2.5f, t), 5f * (1f - u) + 1f, Items.Hex(i % 2 == 0 ? 0x9BE36B : 0x74C94B)); }
            Man(104f - (after ? 18f * Ease(3.1f, 3.4f, t) : 0f), 156f, 1.45f, suit, after
                ? new Pose { roll = -16f, scared = true, armA = 135f, armB = -130f, legA = 20f, legB = -16f }
                : new Pose { armA = 74f + Mathf.Sin(t * 6f) * 10f, elbowA = 22f, armB = 20f, elbowB = 40f, legA = 6f, legB = -8f });
            if (after)
            {
                Star(184f, 82f, 62f * Ease(3.1f, 3.35f, t) * (1f - boom * 0.55f), Fire);
                Star(184f, 82f, 38f * Ease(3.1f, 3.35f, t) * (1f - boom * 0.55f), Items.Hex(0xFFF0B8));
                Puff(184f, 88f, boom * 0.95f, Items.Hex(0x9BE36B), 9);
            }
            // A chef needs a hat.
            float hx = 105f - (after ? 34f * Ease(3.1f, 3.4f, t) : 0f), hy = after ? 88f - 34f * Mathf.Sin(Mathf.Clamp01(boom) * Mathf.PI) : 76f;
            Box(hx - 9f, hy - 8f, 19f, 9f, White); Dot(hx - 6f, hy - 11f, 7f, White); Dot(hx + 7f, hy - 11f, 7f, White); Dot(hx, hy - 14f, 7.5f, White);
        }

        void Rock(float t)
        {
            float swing = Ease(0.45f, 0.78f, t), hit = Mathf.Max(0f, 1f - Mathf.Abs(t - 0.82f) * 7f);
            Shape(Items.Hex(0x7C828B), new Vector2(180f, 158f), new Vector2(186f, 122f), new Vector2(212f, 104f), new Vector2(244f, 112f), new Vector2(258f, 158f));
            Shape(Items.Hex(0x999FA9), new Vector2(186f, 122f), new Vector2(212f, 104f), new Vector2(226f, 126f), new Vector2(200f, 138f));
            Shape(Items.Hex(0x3FD6E8), new Vector2(228f, 126f), new Vector2(236f, 114f), new Vector2(244f, 128f), new Vector2(236f, 140f));
            var m = Man(140f, 156f, 1.5f, suit, new Pose { roll = Mathf.Lerp(-12f, 20f, swing), armA = Mathf.Lerp(168f, 72f, swing), elbowA = 8f, armB = Mathf.Lerp(150f, 64f, swing), elbowB = 8f, legA = 22f, kneeA = 20f, legB = -20f });
            Pickaxe(m.a, Mathf.Lerp(-34f, 82f, swing), 1.35f);
            if (hit > 0f) Star(196f, 116f, 18f * hit, Items.Hex(0xFFE071));
            for (int i = 0; i < 5; i++) { float u = Mathf.InverseLerp(0.8f, 1.3f, t); if (u > 0f) Dot(194f - (14f + i * 12f) * u, 118f - (46f - i * 5f) * u + 70f * u * u, 3.4f, Items.Hex(0x999FA9)); }
        }

        void Pad(float x, float glow)
        {
            Box(x - 32f, 152f, 64f, 7f, Shade(Steel, 0.5f));
            Box(x - 26f, 149f, 52f, 4f, Items.Hex(0x4FDCFF));
            if (glow > 0f) Shape(Clear(Items.Hex(0x4FDCFF), 0.55f * glow), new Vector2(x - 26f, 150f), new Vector2(x - 20f, 50f), new Vector2(x + 20f, 50f), new Vector2(x + 26f, 150f));
        }

        void Sandwich(float t)
        {
            float flash = Mathf.Max(0f, 1f - Mathf.Abs(t - 2f) * 2.4f);
            Pad(84f, flash); Pad(236f, flash);
            Man(160f, 154f, 1.05f, suit, new Pose { way = t < 2f ? -1f : 1f, armA = t > 1.4f && t < 2.2f ? 100f : 40f, elbowA = 30f, armB = 20f, elbowB = 60f, scared = t > 2.3f });
            bool there = t >= 2f;
            float x = there ? 236f : 84f, y = 132f + Mathf.Sin(t * 4f) * 3f, fold = Mathf.Min(1f, Mathf.Abs(t - 2f) * 5f);
            if (there)
            {
                // It has come out with legs, and with opinions.
                float s = Mathf.Sin(t * 12f) * 5f;
                Line(new Vector2(x - 9f, y + 6f), new Vector2(x - 9f + s, 148f), 3.4f, Wood); Line(new Vector2(x + 9f, y + 6f), new Vector2(x + 9f - s, 148f), 3.4f, Wood);
                Line(new Vector2(x + 20f, y - 4f), new Vector2(x + 31f, y - 16f + s), 3f, Wood); Line(new Vector2(x - 20f, y - 4f), new Vector2(x - 31f, y + 4f), 3f, Wood);
            }
            Color bread = Items.Hex(0xE2B06A);
            Box(x - 21f * fold, y - 14f, 42f * fold, 7f, bread); Box(x - 23f * fold, y - 7f, 46f * fold, 4f, Items.Hex(0x7CC653)); Box(x - 20f * fold, y - 3f, 40f * fold, 4f, Red); Box(x - 21f * fold, y + 1f, 42f * fold, 7f, bread);
            if (there) { Dot(x - 7f, y - 13f, 4.2f, White); Dot(x + 7f, y - 13f, 4.2f, White); Dot(x - 6f, y - 13f, 1.9f, Ink); Dot(x + 8f, y - 13f, 1.9f, Ink); }
        }

        void Ambush(float t)
        {
            Shape(Snow, new Vector2(14f, 160f), new Vector2(26f, 126f), new Vector2(62f, 118f), new Vector2(92f, 136f), new Vector2(100f, 160f));
            Shape(Items.Hex(0xC3D5E8), new Vector2(62f, 118f), new Vector2(92f, 136f), new Vector2(100f, 160f), new Vector2(74f, 160f));
            float rise = Ease(0.2f, 0.7f, t), cast = Ease(1f, 1.2f, t);
            var m = Man(72f, 168f - 14f * rise, 1.25f, suit, new Pose { roll = cast * 14f, armA = Mathf.Lerp(-150f, 70f, cast), elbowA = 6f, armB = 40f, elbowB = 60f, legA = 10f, legB = -14f });
            float fly = Mathf.InverseLerp(1.2f, 1.7f, t), hit = Ease(1.7f, 1.85f, t);
            Man(238f + 10f * hit, 156f, 1.25f, second, hit > 0f
                ? new Pose { way = 1f, roll = 14f * (1f - Ease(2.4f, 3f, t)), armA = -110f, armB = 110f, legA = -8f, legB = 14f, scared = true }
                : new Pose { way = 1f, armA = 20f + 10f * Mathf.Sin(t * 5f), elbowA = 50f, armB = -8f, legA = 5f, legB = -6f });
            if (t < 1.2f && t > 0.2f) Dot(m.a.x, m.a.y, 7f, White);
            else if (t < 1.7f && t > 0.2f) Dot(Mathf.Lerp(100f, 226f, fly), Mathf.Lerp(96f, 98f, fly) - Mathf.Sin(fly * Mathf.PI) * 22f, 7f, White);
            if (hit > 0f && t < 3.2f) { Dot(236f + 10f * hit, 101f, 7f, White); Dot(231f + 10f * hit, 106f, 5f, White); }
            Puff(230f, 100f, Mathf.InverseLerp(1.7f, 2.4f, t), White, 8);
        }

        void Beast(float x, float y, float size, float t, Color c)
        {
            float s = Mathf.Sin(t * Turn) * 9f, up = Mathf.Abs(Mathf.Cos(t * Turn)) * 5f;
            y -= up * size;
            foreach (float leg in new[] { -17f, -9f, 11f, 18f }) Line(new Vector2(x + leg * size, y - 18f * size), new Vector2(x + (leg + (leg < 0f ? s : -s)) * size, y + up * size * 0.4f), 5f * size, Shade(c, 0.65f));
            Line(new Vector2(x - 14f * size, y - 26f * size), new Vector2(x + 13f * size, y - 27f * size), 22f * size, c);
            Line(new Vector2(x + 18f * size, y - 32f * size), new Vector2(x + 27f * size, y - 42f * size), 9f * size, c);
            Line(new Vector2(x + 27f * size, y - 42f * size), new Vector2(x + 35f * size, y - 38f * size), 9f * size, Shade(c, 1.15f));
            Line(new Vector2(x + 25f * size, y - 46f * size), new Vector2(x + 21f * size, y - 57f * size), 3f * size, White);
            Line(new Vector2(x + 30f * size, y - 46f * size), new Vector2(x + 34f * size, y - 57f * size), 3f * size, White);
            Dot(x + 30f * size, y - 43f * size, 1.8f * size, Ink);
        }

        void Chase(float t)
        {
            // They run on the spot and the ground goes by.
            for (int i = 0; i < 6; i++) { float x = Mathf.Repeat(i * 62f - t * 372f / 3f * 2f, 372f) - 26f; Dot(x, 158f + i % 3 * 6f, 4f + i % 2 * 2f, Shade(land == "ice" ? Items.Hex(0xBFD2E6) : Items.Hex(0x9C8A5A), 1f)); }
            float lean = Mathf.Sin(t * Turn / 3f) * 10f;
            Color hide = land == "ice" ? Items.Hex(0x8E9BB0) : Items.Hex(0xA9774A);
            Beast(46f + lean, 146f, 0.9f, t * 2f + 0.3f, Shade(hide, 0.85f));
            Beast(122f + lean, 150f, 1.15f, t * 2f, hide);
            var q = Walking(t * 2.67f);
            q.legA *= 1.7f; q.legB *= 1.7f; q.kneeA *= 1.6f; q.kneeB *= 1.6f; q.roll = 12f; q.scared = true;
            q.armA = 140f + 20f * Mathf.Sin(t * 20f); q.armB = 160f - 20f * Mathf.Sin(t * 20f);
            Man(240f - lean, 154f - Mathf.Abs(Mathf.Sin(t * 2.67f * Turn)) * 6f, 1.3f, suit, q);
            for (int i = 0; i < 3; i++) Puff(20f + i * 22f, 156f, Mathf.Repeat(t * 1.67f + i * 0.33f, 1f), Clear(White, 0.7f), 4);
        }

        void Crate(float t)
        {
            float open = Ease(1.7f, 2f, t), shoot = Ease(2.2f, 2.35f, t), back = Ease(3f, 3.8f, t), hit = shoot * (1f - back), rattle = t < 1.7f ? Mathf.Sin(t * 40f) * 1.6f * Ease(0.6f, 1.5f, t) : 0f;
            Man(96f - 26f * hit, 156f, 1.45f, suit, shoot > 0.5f && back < 0.6f
                ? new Pose { roll = -26f, scared = true, armA = 100f, armB = -120f, legA = 34f, legB = -6f }
                : new Pose { roll = 8f, armA = 66f - 30f * open, elbowA = 18f, armB = 50f, elbowB = 28f, legA = 8f, legB = -10f });
            float x = 176f + rattle;
            Vector2 from = new Vector2(x + 28f, 116f), to = Vector2.Lerp(from, new Vector2(100f, 92f), hit);
            if (hit > 0.02f)
            {
                var before = from;
                for (int i = 1; i <= 8; i++) { var next = Vector2.Lerp(from, to, i / 8f) + new Vector2(0f, i % 2 == 0 ? -5f : 5f); Line(before, next, 2.6f, Steel); before = next; }
                Dot(to.x, to.y, 15f, Red); Dot(to.x + 6f, to.y - 10f, 7f, Shade(Red, 0.85f)); Box(to.x + 9f, to.y - 7f, 8f, 15f, White);
                if (shoot >= 1f && t < 2.7f) Star(to.x - 15f, to.y, 20f * (2.7f - t) / 0.35f, Items.Hex(0xFFE071));
            }
            Box(x, 116f, 60f, 42f, Wood);
            Box(x, 116f, 60f, 5f, Shade(Wood, 1.3f)); Box(x, 153f, 60f, 5f, Shade(Wood, 1.3f)); Box(x, 116f, 5f, 42f, Shade(Wood, 1.3f)); Box(x + 55f, 116f, 5f, 42f, Shade(Wood, 1.3f));
            Line(new Vector2(x + 8f, 150f), new Vector2(x + 52f, 124f), 5f, Shade(Wood, 1.15f));
            Vector2 hinge = new Vector2(x + 60f, 114f), lid = hinge + Round(new Vector2(-62f, 0f), 112f * open);
            Line(hinge, lid, 6f, Shade(Wood, 1.35f));
            if (t < 1.7f) { Line(new Vector2(x + 30f, 100f), new Vector2(x + 30f, 88f), 4.4f, Red); Dot(x + 30f, 107f, 2.6f, Red); }
        }

        void Note(float x, float y, float size, Color c)
        {
            Dot(x, y, 4f * size, c); Line(new Vector2(x + 3.2f * size, y), new Vector2(x + 3.2f * size, y - 15f * size), 2f * size, c); Line(new Vector2(x + 3.2f * size, y - 15f * size), new Vector2(x + 9f * size, y - 11f * size), 2.4f * size, c);
        }

        void Singer(float t, float time)
        {
            Shape(Clear(White, 0.14f), new Vector2(160f, -10f), new Vector2(92f, 162f), new Vector2(228f, 162f));
            Dot(160f, 184f, 34f, Clear(White, 0.12f));
            float strum = Mathf.Sin(time * 11f), sway = Mathf.Sin(t / 2.4f * Turn) * 6f;
            var m = Man(160f, 158f, 1.75f, suit, new Pose { roll = sway, armA = 26f + strum * 9f, elbowA = 62f, armB = 62f, elbowB = 40f, legA = 10f, legB = -12f });
            // The guitar lies across the body.
            Vector2 body = new Vector2(158f, 124f) + new Vector2(sway * 0.3f, 0f), neck = body + new Vector2(46f, -26f);
            Line(body, neck, 5f, Shade(Wood, 0.6f)); Dot(body.x - 4f, body.y + 3f, 14f, Items.Hex(0xC8843C)); Dot(body.x + 9f, body.y - 5f, 10f, Items.Hex(0xC8843C)); Dot(body.x + 1f, body.y, 5f, Ink);
            Line(m.a, m.a, 8f, Shade(suit, 1.12f));
            Line(new Vector2(207f, 162f), new Vector2(207f, 92f), 2.6f, Steel); Line(new Vector2(207f, 92f), new Vector2(190f, 84f), 2.6f, Steel); Dot(188f, 84f, 5f, Ink);
            for (int i = 0; i < 4; i++) { float u = Mathf.Repeat(time * 0.36f + i * 0.25f, 1f); Note((i % 2 == 0 ? 84f : 232f) + Mathf.Sin(u * 7f + i) * 12f, 122f - u * 100f, 1.1f, Clear(i % 2 == 0 ? Items.Hex(0xFFD36B) : Items.Hex(0x8FD6FF), 1f - u)); }
            for (int i = 0; i < 6; i++) { float h = Mathf.Abs(Mathf.Sin(time * 4f + i)) * 4f; Dot(26f + i * 54f, 178f - h, 13f, Ink); }
        }

        void Nap(float t)
        {
            float breath = Mathf.Sin(t / 5f * Turn);
            Box(74f, 140f, 170f, 14f, Wood); Box(74f, 118f, 7f, 40f, Shade(Wood, 0.8f)); Box(238f, 128f, 7f, 30f, Shade(Wood, 0.8f));
            Line(new Vector2(92f, 133f), new Vector2(118f, 133f), 12f, White);
            Dot(108f, 124f, 14f, suit); Dot(111f, 121f, 9f, Glass);
            Line(new Vector2(106f, 121f), new Vector2(110f, 122f), 1.6f, Steel); Line(new Vector2(113f, 122f), new Vector2(117f, 121f), 1.6f, Steel);
            Shape(second, new Vector2(124f, 142f), new Vector2(128f, 122f - breath * 3f), new Vector2(168f, 112f - breath * 5f), new Vector2(214f, 122f), new Vector2(238f, 142f));
            Line(new Vector2(128f, 125f - breath * 3f), new Vector2(166f, 115f - breath * 5f), 5f, White);
            for (int i = 0; i < 3; i++)
            {
                float u = Mathf.Repeat(t / 5f * 2f + i / 3f, 1f), x = 124f + u * 34f + Mathf.Sin(u * 9f) * 4f, y = 100f - u * 62f, s = 5f + 7f * u;
                var c = Clear(White, 1f - u);
                Line(new Vector2(x, y), new Vector2(x + s, y), 2.4f, c); Line(new Vector2(x + s, y), new Vector2(x, y + s), 2.4f, c); Line(new Vector2(x, y + s), new Vector2(x + s, y + s), 2.4f, c);
            }
            // Somebody has to work the camera.
            Penguin(278f, 158f, 1.7f, -1f, 60f + 20f * Mathf.Max(0f, Mathf.Sin(t * 3f)), Mathf.Sin(t * 2f) * 2f);
            Box(240f, 104f, 17f, 12f, Ink); Dot(239f, 110f, 4.6f, Steel); Dot(253f, 101f, 1.8f, Mathf.Repeat(t, 1f) < 0.5f ? Red : Ink);
        }

        /// <summary>One person who has something to say, close to the camera.</summary>
        void Speaker(float time)
        {
            float nod = Mathf.Sin(time * 5.2f) * 2.4f, talk = Mathf.Abs(Mathf.Sin(time * 11f)) * Mathf.Abs(Mathf.Sin(time * 2.3f + 0.6f)), point = Mathf.Max(0f, Mathf.Sin(time * 1.9f + 0.7f));
            float x = 160f + Mathf.Sin(time * 1.1f) * 5f, y = 78f + nod;
            Line(new Vector2(x - 36f, 178f), new Vector2(x - 32f, 146f), 26f, Shade(suit, 0.7f));
            Line(new Vector2(x + 36f, 178f), new Vector2(x + 32f, 146f), 26f, Shade(suit, 0.7f));
            Line(new Vector2(x, 180f), new Vector2(x, 138f), 72f, suit);
            Box(x - 13f, 140f, 26f, 5f, Shade(suit, 1.25f)); Dot(x + 20f, 152f, 4f, Items.Hex(0x4FDCFF));
            Dot(x, y + 32f, 24f, Shade(suit, 0.6f));
            Dot(x, y, 42f, suit); Dot(x - 41f, y + 2f, 9f, Shade(suit, 0.7f)); Dot(x + 41f, y + 2f, 9f, Shade(suit, 0.7f));
            Dot(x, y + 2f, 34f, Glass);
            // Eyes that blink, brows that mean it, and a mouth that will not stop.
            bool blink = Mathf.Repeat(time, 2.9f) > 2.78f;
            for (int side = -1; side <= 1; side += 2)
            {
                if (blink) Line(new Vector2(x + side * 13f - 5f, y - 4f), new Vector2(x + side * 13f + 5f, y - 4f), 2.6f, White);
                else { Dot(x + side * 13f, y - 4f, 7.4f, White); Dot(x + side * 13f + Mathf.Sin(time * 1.3f) * 2f, y - 3f, 3.4f, Ink); }
                Line(new Vector2(x + side * 7f, y - 15f - point * 3f), new Vector2(x + side * 20f, y - 17f + point * 2f), 3f, White);
            }
            if (talk > 0.12f) { Dot(x - 4f, y + 17f, 3f + 5f * talk, White); Dot(x + 4f, y + 17f, 3f + 5f * talk, White); Dot(x, y + 19f, 2f + 3f * talk, Red); }
            else Line(new Vector2(x - 8f, y + 17f), new Vector2(x + 8f, y + 17f), 3f, White);
            float hx = x + 78f, hy = Mathf.Lerp(190f, 112f, point);
            Line(new Vector2(x + 52f, 184f), new Vector2(hx, hy + 14f), 17f, Shade(suit, 0.85f)); Dot(hx, hy + 4f, 11f, Shade(suit, 1.15f)); Line(new Vector2(hx, hy), new Vector2(hx + 1f, hy - 16f), 7f, Shade(suit, 1.15f));
        }
    }
}
