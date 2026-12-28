using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The House of Commons in New London, where the wanderer and Orion Mascar stand trial. It is no nightmare, but it is told in the same
    /// way. The Speaker's chair is at -z with the President before it, the doors are at +z, and the accused stand at the Bar between them.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string House = "commons";

        /// <summary>The doors behind the Bar.</summary>
        public static readonly Vector3 Doors = new Vector3(0f, 0f, 17.55f);

        static readonly Mood Session = new Mood
        {
            sky = new Color(0.300f, 0.300f, 0.330f), middle = new Color(0.290f, 0.245f, 0.200f), ground = new Color(0.140f, 0.120f, 0.095f),
            key = new Color(1f, 0.92f, 0.80f), rim = new Color(1f, 0.80f, 0.52f), other = new Color(0.46f, 0.80f, 1f), power = 1.35f, rims = 34f
        };

        static Mood MoodOfTrial(string set) => set == House ? Session : null;

        static bool DrawTrial(Pen pen, string set)
        {
            if (set != House) return false;
            DrawHouse(pen, 5, 0f, true);
            return true;
        }

        /// <summary>The same room, as it was for the trial or as it is later: with fewer rows of benches on either side, a wider floor, and no Table on it.</summary>
        public static void DrawHouse(Pen pen, int rows, float wider, bool table)
        {
            Color oak = Items.Hex(0x4C3A2B), dark = Items.Hex(0x2A2019), leather = Items.Hex(0x24513C), carpet = Items.Hex(0x33453B), brass = Items.Hex(0xA98548), light = new Color(0.36f, 0.86f, 1f), glass = new Color(0.44f, 0.66f, 0.84f);
            const float Long = 18f, High = 12.5f;
            float Half = 11f + wider - (5 - rows) * 1.16f;
            int tiles = Mathf.CeilToInt((Half - 1f) * 0.5f);
            for (int x = -tiles; x <= tiles; x++) for (int z = -9; z < 9; z++) Worn(pen, carpet, 0.05f).Box(x * 2f, -0.1f, z * 2f + 1f, 1.99f, 0.2f, 1.99f);
            // Two red lines on the floor, two swords and a bit apart
            foreach (int s in new[] { -1, 1 }) pen.Paint(Items.Hex(0x8A2A24)).Box(s * 2.25f, 0.006f, -1f, 0.09f, 0.012f, 27f);
            pen.Paint(Items.Hex(0xD8D2C0)).Box(0f, 0.008f, 9.4f, 6.4f, 0.016f, 0.16f);
            foreach (int s in new[] { -1, 1 })
            {
                Worn(pen, oak, 0.05f).Box(s * (Half + 0.3f), High * 0.5f, 0f, 0.6f, High, Long * 2f);
                for (int i = -6; i <= 6; i++)
                {
                    float z = i * 2.75f;
                    Worn(pen, dark, 0.1f).Box(s * (Half - 0.12f), High * 0.5f, z, 0.26f, High, 0.30f);
                    // A pointed arch over every bay
                    if (i == 6) continue;
                    float m = z + 1.375f;
                    for (int k = 0; k < 8; k++)
                    {
                        float a = k / 8f, b = (k + 1) / 8f;
                        Vector3 On(float u) => new Vector3(s * (Half - 0.16f), 8.6f + 2.3f * Mathf.Sin(Mathf.Min(u, 1f - u) * Mathf.PI), m + (u - 0.5f) * 2.4f);
                        pen.Paint(dark).Tube(On(a), On(b), 0.075f, 0.075f, 5, false);
                    }
                    pen.Shine(Pen.Shade(glass, (i & 1) == 0 ? 0.62f : 0.50f)).Box(s * (Half - 0.02f), 8.7f, m, 0.06f, 3.0f, 1.5f);
                    pen.Paint(dark).Box(s * (Half - 0.10f), 8.7f, m, 0.10f, 3.0f, 0.09f).Box(s * (Half - 0.10f), 8.5f, m, 0.10f, 0.09f, 1.5f);
                }
                // Tiers of green benches, five of them for the trial
                for (int i = 0; i < rows; i++)
                {
                    float x = s * (3.45f + wider + i * 1.16f), y = i * 0.46f;
                    Worn(pen, dark, 0.06f).Box(x, (y + 0.02f) * 0.5f, -1f, 1.16f, y + 0.02f, 27f);
                    for (int k = 0; k < 9; k++)
                    {
                        float z = -13f + k * 3f;
                        Worn(pen, leather, 0.10f).Box(x + s * 0.16f, y + 0.44f, z, 0.62f, 0.16f, 2.92f, 0.96f).Box(x + s * 0.47f, y + 0.80f, z, 0.15f, 0.72f, 2.92f);
                        pen.Paint(oak).Box(x + s * 0.16f, y + 0.20f, z, 0.56f, 0.34f, 2.92f).Box(x + s * 0.47f, y + 1.18f, z, 0.20f, 0.07f, 2.94f);
                        if (i % 2 == 0) pen.Paint(dark).Box(x + s * 0.24f, y + 0.70f, z + 1.48f, 0.66f, 0.36f, 0.09f);
                    }
                    pen.Shine(Pen.Shade(light, 0.55f)).Box(x - s * 0.565f, y + 0.035f, -1f, 0.02f, 0.03f, 27f);
                }
                // The galleries, on their columns
                Worn(pen, oak, 0.04f).Box(s * (Half - 1.1f), 5.5f, -1f, 2.3f, 0.5f, 31f);
                pen.Paint(dark).Box(s * (Half - 2.28f), 6.25f, -1f, 0.14f, 1.0f, 31f);
                pen.Paint(brass).Box(s * (Half - 2.28f), 6.80f, -1f, 0.18f, 0.07f, 31f);
                for (int i = -5; i <= 5; i++) { pen.Paint(oak).Tube(new Vector3(s * (Half - 2f), 2.2f, i * 2.75f), new Vector3(s * (Half - 2f), 5.3f, i * 2.75f), 0.13f, 0.11f, 8); pen.Paint(brass).Box(s * (Half - 2.38f), 6.25f, i * 2.75f, 0.05f, 0.42f, 0.42f); }
            }
            Worn(pen, oak, 0.04f).Box(0f, High * 0.5f, -Long - 0.3f, Half * 2f, High, 0.6f);
            // Panelling, as high as a man can reach and then once more
            for (int x = -9; x <= 9; x++) for (int y = 0; y < 5; y++)
            {
                if (y > 2 && (x & 1) != 0) continue;
                float wide = y > 2 ? 3.2f : 1.5f, tall = y > 2 ? 2.7f : 1.75f, up = y > 2 ? 6.2f + (y - 3) * 3.0f + 1.4f : 1.1f + y * 1.95f;
                float at = x * 1.7f;
                if (Mathf.Abs(at) > Half - 0.6f) continue;
                Worn(pen, dark, 0.08f).Box(at, up, -Long + 0.03f, wide, tall, 0.06f);
                Worn(pen, Pen.Shade(oak, 1.12f), 0.06f).Box(at, up, -Long + 0.07f, wide - 0.22f, tall - 0.22f, 0.06f, 0.94f);
                if (Mathf.Abs(at) < 2.4f && up < 5.4f) continue;
                Worn(pen, dark, 0.08f).Box(at, up, Long - 0.03f, wide, tall, 0.06f);
                Worn(pen, Pen.Shade(oak, 1.12f), 0.06f).Box(at, up, Long - 0.07f, wide - 0.22f, tall - 0.22f, 0.06f, 0.94f);
            }
            // The wall with the doors in it
            foreach (int s in new[] { -1, 1 }) Worn(pen, oak, 0.04f).Box(s * (1.9f + (Half - 1.9f) * 0.5f), High * 0.5f, Long + 0.3f, Half - 1.9f, High, 0.6f);
            pen.Paint(oak).Box(0f, (4.7f + High) * 0.5f, Long + 0.3f, 3.8f, High - 4.7f, 0.6f);
            foreach (int s in new[] { -1, 1 }) pen.Paint(brass).Box(s * 2.0f, 2.35f, Long - 0.06f, 0.16f, 4.7f, 0.16f);
            pen.Paint(brass).Box(0f, 4.78f, Long - 0.06f, 4.2f, 0.16f, 0.16f);
            // What is behind them: a lobby full of light
            pen.Shine(new Color(1f, 0.90f, 0.72f)).Box(0f, 3f, Long + 5.5f, 9f, 7f, 0.1f);
            pen.Paint(Items.Hex(0x9A8E78)).Box(0f, -0.1f, Long + 3f, 9f, 0.2f, 6f);
            // The roof, and what hangs from it
            pen.Paint(Items.Hex(0x22170F)).Box(0f, High + 0.2f, 0f, Half * 2f, 0.4f, Long * 2f);
            for (int i = -6; i <= 6; i++) Worn(pen, dark, 0.1f).Box(0f, High - 0.2f, i * 2.75f, Half * 2f, 0.4f, 0.32f);
            foreach (float z in new[] { -10f, -2f, 6f })
            {
                pen.Paint(brass).Tube(new Vector3(0f, 8.4f, z), new Vector3(0f, High, z), 0.035f, 0.035f, 5, false).Ring(new Vector3(0f, 8.4f, z), 1.05f, 1.20f, 0.10f, 26);
                for (int k = 0; k < 10; k++) { float a = k / 10f * Mathf.PI * 2f; pen.Shine(new Color(1f, 0.84f, 0.56f)).Tube(new Vector3(Mathf.Cos(a) * 1.12f, 8.46f, z + Mathf.Sin(a) * 1.12f), new Vector3(Mathf.Cos(a) * 1.12f, 8.68f, z + Mathf.Sin(a) * 1.12f), 0.05f, 0.02f, 6, false); }
            }
            if (table) DrawTable(pen);
            // The Speaker's chair under its canopy, on its steps
            pen.Paint(dark).Box(0f, 0.15f, -13.9f, 5.0f, 0.3f, 4.6f).Box(0f, 0.45f, -14.4f, 4.0f, 0.3f, 3.4f);
            Worn(pen, oak, 0.05f).Box(0f, 2.6f, -16.0f, 1.9f, 4.0f, 0.5f);
            foreach (int s in new[] { -1, 1 }) { pen.Paint(oak).Box(s * 1.0f, 2.4f, -15.4f, 0.24f, 3.6f, 1.5f); pen.Paint(brass).Tube(new Vector3(s * 1.0f, 4.9f, -14.9f), new Vector3(s * 1.0f, 5.7f, -14.9f), 0.10f, 0.01f, 6, false); }
            pen.Paint(dark).Box(0f, 4.55f, -15.4f, 2.7f, 0.5f, 1.9f, 0.9f);
            pen.Paint(leather).Box(0f, 1.10f, -15.3f, 1.5f, 0.24f, 1.0f).Box(0f, 2.3f, -15.70f, 1.4f, 2.0f, 0.12f);
            pen.Paint(brass).Tube(new Vector3(0f, 4.8f, -15.4f), new Vector3(0f, 6.1f, -15.4f), 0.20f, 0.01f, 8, false);
            // Two banners of the Federation, blue and gold
            foreach (int s in new[] { -1, 1 })
            {
                Worn(pen, Items.Hex(0x1E3560), 0.05f).Box(s * 4.2f, 6.6f, -17.90f, 1.9f, 6.4f, 0.05f);
                pen.Paint(brass).Box(s * 4.2f, 9.85f, -17.86f, 2.2f, 0.10f, 0.12f).Box(s * 4.2f, 3.45f, -17.86f, 1.9f, 0.12f, 0.06f);
                pen.Paint(brass).Ring(new Vector3(s * 4.2f, 7.2f, -17.84f), 0.01f, 0.02f, 0.01f, 6);
                for (int k = 0; k < 24; k++) { float a = k / 24f * Mathf.PI * 2f, b = (k + 1) / 24f * Mathf.PI * 2f; pen.Tube(new Vector3(s * 4.2f + Mathf.Cos(a) * 0.62f, 7.2f + Mathf.Sin(a) * 0.62f, -17.84f), new Vector3(s * 4.2f + Mathf.Cos(b) * 0.62f, 7.2f + Mathf.Sin(b) * 0.62f, -17.84f), 0.035f, 0.035f, 4, false); }
            }
        }

        /// <summary>The Table of the House, the two despatch boxes and the mace.</summary>
        static void DrawTable(Pen pen)
        {
            Color oak = Items.Hex(0x4C3A2B), leather = Items.Hex(0x24513C), brass = Items.Hex(0xA98548);
            Worn(pen, oak, 0.04f).Box(0f, 0.46f, -1f, 2.1f, 0.92f, 6f, 0.97f);
            pen.Paint(leather).Box(0f, 0.945f, -1f, 2.2f, 0.05f, 6.1f);
            foreach (int s in new[] { -1, 1 }) { pen.Paint(Items.Hex(0x3A2A1C)).Box(s * 0.76f, 1.08f, -0.6f, 0.32f, 0.22f, 0.44f); pen.Paint(brass).Box(s * 0.76f, 1.20f, -0.6f, 0.33f, 0.02f, 0.45f).Box(s * 0.76f, 0.985f, -0.6f, 0.33f, 0.02f, 0.45f).Box(s * 0.76f, 1.09f, -0.375f, 0.07f, 0.09f, 0.012f); }
            pen.Paint(brass).Tube(new Vector3(-0.75f, 1.05f, 1.55f), new Vector3(0.62f, 1.05f, 1.55f), 0.035f, 0.045f, 8).Dome(new Vector3(0.74f, 1.05f, 1.55f), new Vector3(0.14f, 0.14f, 0.14f), -1f, 1f, 10, 5);
            for (int i = 0; i < 7; i++) pen.Paint(Items.Hex(0xD9D2BE)).Box(pen.Next(-0.6f, 0.6f), 0.978f + i * 0.002f, pen.Next(-3.4f, 0.4f), 0.21f, 0.006f, 0.30f);
        }

        /// <summary>What moves in there: the doors, and the emblem over the chair that is made of light.</summary>
        static void Convene(Transform root, string set)
        {
            if (set == House) Portal.Begin(root);
        }
    }

    /// <summary>The doors of the House. Somebody throws them open.</summary>
    public class Portal : MonoBehaviour
    {
        readonly Transform[] leaves = new Transform[2];
        Transform ring;
        float open, to;

        public static Portal Begin(Transform root)
        {
            var p = new GameObject("The doors").AddComponent<Portal>();
            p.transform.SetParent(root, false);
            Transform Part(string name, System.Action<Pen> draw)
            {
                var o = new GameObject(name).transform;
                o.SetParent(p.transform, false);
                var pen = new Pen().Seed(name.Length * 71);
                draw(pen);
                Shown.Under(o, pen, name, false);
                return o;
            }
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                p.leaves[i] = Part("Leaf", pen =>
                {
                    // From the hinge towards the middle
                    pen.Paint(Items.Hex(0x32261C)).Box(-s * 0.94f, 2.35f, 0f, 1.86f, 4.68f, 0.14f);
                    foreach (float y in new[] { 1.15f, 3.45f }) pen.Paint(Items.Hex(0x4C3A2B)).Box(-s * 0.94f, y, -0.09f, 1.35f, 1.75f, 0.06f, 0.92f);
                    pen.Paint(Items.Hex(0xA98548)).Tube(new Vector3(-s * 1.70f, 2.05f, -0.16f), new Vector3(-s * 1.70f, 2.65f, -0.16f), 0.035f, 0.035f, 8);
                });
                p.leaves[i].localPosition = NightmareSets.Doors + new Vector3(s * 1.88f, 0f, 0.35f);
            }
            p.ring = Part("The emblem", pen =>
            {
                var light = new Color(0.42f, 0.88f, 1f);
                pen.Shine(light);
                for (int k = 0; k < 40; k++) { float a = k / 40f * Mathf.PI * 2f, b = (k + 1) / 40f * Mathf.PI * 2f; pen.Tube(new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 1.05f, new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f) * 1.05f, 0.035f, 0.035f, 5, false); }
                pen.Crystal(new Vector3(0f, -0.55f, 0f), Vector3.up, 0.30f, 1.1f);
            });
            p.ring.localPosition = new Vector3(0f, 8.1f, -16.9f);
            return p;
        }

        public void Open() => to = 1f;
        /// <summary>At once, while nobody can see it.</summary>
        public void Shut() { open = to = 0f; Hang(); }

        void OnEnable() { open = to = 0f; Hang(); }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            open = Mathf.MoveTowards(open, to, dt * 4.2f);
            Hang();
            if (ring != null) ring.localRotation = Quaternion.Euler(0f, Time.time * 26f, 0f);
        }

        void Hang()
        {
            for (int i = 0; i < 2; i++) if (leaves[i] != null) leaves[i].localRotation = Quaternion.Euler(0f, (i == 0 ? 1f : -1f) * 104f * (1f - (1f - open) * (1f - open)), 0f);
        }
    }
}
