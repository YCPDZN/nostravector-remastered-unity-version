using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A picture of the country around the player from straight above, for the map. It is painted a few rows at a time from the same
    /// function the ground itself comes from, so opening the map never makes the game stumble.
    /// </summary>
    public class NearMap
    {
        const int Side = 144;
        /// <summary>Metres from the middle to the edge.</summary>
        public const float Reach = 620f;

        readonly Planet planet;
        readonly Color32[] pixels = new Color32[Side * Side];
        readonly float[] above = new float[Side];
        Vector3 middle;
        float north;
        int row = Side;

        public Texture2D Picture { get; } = new Texture2D(Side, Side, TextureFormat.RGBA32, false) { name = "Nearby", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };

        readonly SightShow sights;

        public NearMap(Planet planet, SightShow sights)
        {
            this.planet = planet; this.sights = sights;
            planet.Moved += move => { middle = move(middle); north = planet.NorthIn(middle); };
        }

        /// <summary>Starts again around a place, unless the old picture still does.</summary>
        public void Around(Vector3 player)
        {
            if (row <= Side && drawn && Mathf.Abs(player.x - middle.x) + Mathf.Abs(player.z - middle.z) < 70f) return;
            if (!drawn) for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(12, 16, 26, 255);
            drawn = true;
            middle = player;
            north = planet.NorthIn(player);
            row = 0;
        }

        bool drawn;

        /// <summary>A few rows more.</summary>
        public void Tick(int rows)
        {
            if (row >= Side || !drawn) return;
            for (int n = 0; n < rows && row < Side; n++, row++)
                for (int x = 0; x < Side; x++)
                {
                    var p = At((x + 0.5f) / Side, (row + 0.5f) / Side);
                    var soil = planet.Terra.At(planet.DirectionAt(p), 6f);
                    float slope = row == 0 ? 0f : soil.height - above[x];
                    above[x] = soil.height;
                    // Texture rows count from the bottom; this starts in the north.
                    pixels[(Side - 1 - row) * Side + x] = sights.Chart(p) ?? Colour(soil, slope);
                }
            Picture.SetPixels32(pixels);
            Picture.Apply(false);
        }

        static Color Colour(Soil s, float slope)
        {
            if (s.height < 0f) return Color.Lerp(new Color(0.12f, 0.30f, 0.42f), new Color(0.04f, 0.11f, 0.22f), Mathf.InverseLerp(0f, -30f, s.height));
            var land = Color.Lerp(new Color(0.42f, 0.39f, 0.31f), new Color(0.20f, 0.33f, 0.16f), s.green);
            land = Color.Lerp(land, new Color(0.68f, 0.55f, 0.37f), Mathf.Max(s.dry * 0.7f, s.sand));
            land = Color.Lerp(land, new Color(0.66f, 0.73f, 0.82f), s.snow);
            // Lit from the north-west, with a line every ten metres of height.
            float light = Mathf.Clamp(1f + slope * -0.055f, 0.55f, 1.35f), line = Mathf.Abs(Mathf.Repeat(s.height / 10f, 1f) - 0.5f) > 0.455f ? 0.86f : 1f;
            var c = land * (light * line * 0.86f);
            c.a = 1f;
            return c;
        }

        /// <summary>0 to 1 from the west and from the north, to a place in the scene.</summary>
        Vector3 At(float u, float v)
        {
            float e = (u * 2f - 1f) * Reach, n = (1f - v * 2f) * Reach, a = north * Mathf.Deg2Rad;
            return new Vector3(middle.x + e * Mathf.Cos(a) + n * Mathf.Sin(a), middle.y, middle.z - e * Mathf.Sin(a) + n * Mathf.Cos(a));
        }

        /// <summary>The other way round. Null when it lies beyond the edge.</summary>
        public Vector2? Spot(double latitude, double longitude)
        {
            var d = Terra.Direction(latitude, longitude);
            if (Planet.Between(d, planet.DirectionAt(middle)) > Reach * 1.5) return null;
            var p = planet.SceneOf(d * Terra.Radius) - middle;
            float a = north * Mathf.Deg2Rad, e = p.x * Mathf.Cos(a) - p.z * Mathf.Sin(a), n = p.x * Mathf.Sin(a) + p.z * Mathf.Cos(a);
            return Mathf.Abs(e) > Reach || Mathf.Abs(n) > Reach ? (Vector2?)null : new Vector2(0.5f + e / Reach * 0.5f, 0.5f - n / Reach * 0.5f);
        }
    }
}
