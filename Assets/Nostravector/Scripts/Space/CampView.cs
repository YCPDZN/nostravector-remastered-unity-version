using UnityEngine;

namespace Nostravector
{
    /// <summary>Terra Imperia's base from inside: bare ground under the evening sky of Janira Prime, the walls and everything else of Fort.cs, his ships overhead, and Karribassa behind them.</summary>
    public partial class CavernView
    {
        /// <summary>Trodden flat where they fight, and swelling further out.</summary>
        void Field(Rock rock)
        {
            var l = cave.look;
            rock.rough = 1f;
            (Color, float) Ground(Vector3 p)
            {
                float r = new Vector2(p.x - Cavern.Centre.x, p.z - Cavern.Centre.z).magnitude, worn = Mathf.PerlinNoise(p.x * 0.13f + 7f, p.z * 0.13f + 3f), small = Mathf.PerlinNoise(p.x * 0.7f, p.z * 0.7f + 11f);
                var c = Color.Lerp(l.floor, new Color(0.38f, 0.33f, 0.38f), r < 27f || p.z < Cavern.HallLong && Mathf.Abs(p.x) < 6f ? 0.55f + 0.35f * worn : 0.25f * worn);
                return (Pen.Shade(c, 0.92f + 0.16f * small), 0f);
            }
            var rings = new[] { 0f, 2f, 4f, 6f, 8f, 10f, 12f, 14f, 16f, 18f, 20f, 22f, 24f, 26f, 28f, 31f, 35f, 40f, 46f, 54f, 64f, 76f, 92f, 112f, 140f, 170f };
            const int Round = 72;
            Vector3 On(float r, int i)
            {
                float a = i * Mathf.PI * 2f / Round, x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r, far = Mathf.Clamp01((r - 36f) / 60f);
                // The road from the city comes in at -z
                if (z < 0f) far *= Mathf.Clamp01((Mathf.Abs(x) - 9f) / 24f);
                return Cavern.Centre + new Vector3(x, far * (2.6f * Mathf.PerlinNoise(x * 0.03f + 5f, z * 0.03f + 9f) - 0.4f), z);
            }
            for (int k = 1; k < rings.Length; k++)
                for (int i = 0; i < Round; i++) rock.Quad(On(rings[k - 1], i), On(rings[k], i), On(rings[k], i + 1), On(rings[k - 1], i + 1), Vector3.up, Ground, 1);
        }

        void Pitch(Pen made)
        {
            Color iron = new Color(0.17f, 0.16f, 0.18f);
            made.At(Cavern.Centre);
            Fort.Draw(made, false);
            Fort.Ship(made, new Vector3(-46f, 44f, 52f), 28f, 1.5f);
            Fort.Ship(made, new Vector3(58f, 62f, 20f), -36f, 1.8f);
            Fort.Ship(made, new Vector3(6f, 86f, 96f), 8f, 1.4f);
            made.At(Vector3.zero);
            Fort.Barricades(made, 1.5f, Cavern.HallLong - 1f);
            // Fires in drums, where the braziers of the mountain are
            foreach (var g in cave.glows)
            {
                if (!g.fire) continue;
                var at = new Vector3(g.at.x, 0f, g.at.z);
                float tall = g.at.y - 0.75f;
                made.Paint(iron).Tube(at, at + new Vector3(0f, 0.12f, 0f), 0.62f, 0.56f, 10).Tube(at + new Vector3(0f, 0.12f, 0f), at + new Vector3(0f, tall - 0.5f, 0f), 0.13f, 0.10f, 7).Dome(at + new Vector3(0f, tall, 0f), new Vector3(0.62f, 0.55f, 0.62f), -1f, 0f, 12, 4).Shine(cave.look.lamp).Tube(at + new Vector3(0f, tall - 0.12f, 0f), at + new Vector3(0f, tall - 0.04f, 0f), 0.52f, 0.46f, 12);
            }
            // Karribassa behind them, with its lamps lit
            var luck = new Pen().Seed(31);
            for (int i = 0; i < 26; i++)
            {
                float x = luck.Next(-70f, 70f), z = luck.Next(-98f, -76f), w = luck.Next(5f, 10f), t = luck.Next(6f, 24f) * (1f - 0.004f * Mathf.Abs(x));
                made.Paint(Pen.Shade(new Color(0.30f, 0.26f, 0.38f), luck.Next(0.8f, 1.1f))).Box(new Vector3(x, t * 0.5f - 1f, z), new Vector3(w, t, w), 0.94f).Paint(new Color(0.26f, 0.16f, 0.42f)).Dome(new Vector3(x, t - 1f, z), new Vector3(w * 0.46f, w * 0.4f, w * 0.46f), 0f, 1f, 12, 4);
                for (int k = 0; k < 4; k++) made.Shine(Pen.Shade(new Color(1f, 0.80f, 0.48f), 0.7f)).Box(new Vector3(x + luck.Next(-0.35f, 0.35f) * w, luck.Next(2f, t - 2f), z + w * 0.49f), new Vector3(0.5f, 0.9f, 0.06f));
            }
            NightmareSets.Sky(root, (0f, 0x2A1C2A), (0.5f, 0xC8646A), (0.53f, 0xA8568A), (0.62f, 0x6E4A92), (0.78f, 0x3C3070), (1f, 0x1C1842));
            NightmareSets.Glow(root, new Color(1f, 0.30f, 0.20f), 26f, 0.34f);
        }
    }
}
