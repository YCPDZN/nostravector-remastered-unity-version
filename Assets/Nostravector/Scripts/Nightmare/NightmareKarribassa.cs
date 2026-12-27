using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Karribassa ten minutes from now, as Hawthorne shows it to the wanderer on the bridge: the real city (Karribassa.cs) with every roof on
    /// fire and his ships over it. People stand on the avenue around z 26, the Hall of Oaths burns behind them at -z. The words and the voice
    /// are from the browser game.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string Burning = "karribassa";

        static readonly Mood Aflame = new Mood
        {
            sky = new Color(0.250f, 0.110f, 0.095f), middle = new Color(0.290f, 0.115f, 0.070f), ground = new Color(0.190f, 0.062f, 0.034f),
            key = new Color(1f, 0.80f, 0.66f), rim = new Color(1f, 0.36f, 0.12f), other = new Color(1f, 0.18f, 0.10f), power = 1.25f, rims = 60f, side = 42f, high = 30f
        };

        static Mood MoodOfKarribassa(string set) => set == Burning ? Aflame : null;

        static bool DrawBurning(Pen pen, string set)
        {
            if (set != Burning) return false;
            Ground(pen, Items.Hex(0x3A2A36), (x, z) => -0.06f - 0.0001f * (x * x + z * z) * Mathf.Clamp01((new Vector2(x, z).magnitude - 90f) / 60f), 7f, 26, 0.12f);
            // What has come down on the avenue, away from where anybody stands and from in front of the cameras
            for (int i = 0; i < 90; i++)
            {
                float x = pen.Next(-34f, 34f), z = pen.Next(-6f, 74f), r = pen.Next(0.2f, 1.1f);
                if (Mathf.Abs(x) < 7.4f) continue;
                Worn(pen, i % 3 == 0 ? Items.Hex(0x5B4F66) : Items.Hex(0x2A2028), 0.2f).Boulder(new Vector3(x, r * 0.2f, z), new Vector3(r * 2f, r * 1.2f, r * 1.7f), 0.26f);
            }
            foreach (var (x, z, size) in Pyre) Fire(pen, new Vector3(x, 0f, z), size);
            // On the roofs, and out of the dome of the Hall
            foreach (var (x, y, z, size) in new[] { (0f, 21f, -34f, 5.5f), (6f, 15f, -27f, 3.6f), (-7f, 14f, -29f, 4f), (-24f, 15f, 18f, 4.5f), (26f, 18f, 24f, 5f), (-30f, 22f, 46f, 5f), (29f, 13f, 52f, 4f), (-22f, 11f, -8f, 4f), (25f, 14f, -4f, 4.4f), (-44f, 26f, 10f, 6f), (46f, 24f, 34f, 6f), (-52f, 20f, -30f, 6f), (50f, 22f, -40f, 6f) })
                Fire(pen, new Vector3(x, y, z), size);
            Fort.Ship(pen, new Vector3(-34f, 58f, -70f), 24f, 2.4f);
            Fort.Ship(pen, new Vector3(44f, 74f, -96f), -30f, 3f);
            Fort.Ship(pen, new Vector3(4f, 96f, -20f), 6f, 2.2f);
            pen.At(Vector3.zero);
            return true;
        }

        static readonly (float x, float z, float size)[] Pyre = { (-10.5f, 15f, 1.6f), (11f, 19f, 1.9f), (-11.5f, 31f, 1.5f), (12f, 36f, 1.7f), (-12f, 47f, 2f), (11.5f, 55f, 1.6f), (-9f, 3f, 1.7f), (9.5f, 1f, 1.8f) };

        static void Burn(Transform root, string set)
        {
            if (set != Burning) return;
            bool few = PhoneGraphics.Sparing;
            Karribassa.Build(root, 1e7f);
            Sky(root, (0f, 0x1C0806), (0.5f, 0xB0441C), (0.53f, 0x8C3018), (0.60f, 0x541C16), (0.74f, 0x240E12), (1f, 0x0C0608));
            Glow(root, new Color(1f, 0.38f, 0.10f), 54f, 0.85f);
            Motes.Begin(root, new Color(1f, 0.50f, 0.16f), few ? 120 : 420, "Embers").Drift(few ? 120 : 420, new Bounds(new Vector3(0f, 7f, 24f), new Vector3(46f, 15f, 60f)));
            Motes.Begin(root, new Color(0.30f, 0.24f, 0.24f), few ? 80 : 260, "Ash").Drift(few ? 80 : 260, new Bounds(new Vector3(0f, 8f, 26f), new Vector3(40f, 16f, 50f)), 0.7f);
            foreach (var (x, z, size) in Pyre) if (!few || z > 10f && z < 40f) Flicker.Begin(root, new Vector3(x, 1.4f * size, z), new Color(1f, 0.46f, 0.14f), 15f, 26f * size);
        }
    }
}
