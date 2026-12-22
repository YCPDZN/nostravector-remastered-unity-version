using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The noise that clouds, snow, sea and the southern lights are made of, as one small picture that repeats. Phones look it up
    /// where a computer works it out for every pixel; see NV_PHONE in Shaders/NVCommon.hlsl.
    /// Red: four octaves. Green: one. Blue and alpha: the slope of green.
    /// </summary>
    public static class NoiseMap
    {
        const int Size = 256, Cells = 16;
        static readonly int MapId = Shader.PropertyToID("_NVNoiseMap");
        static Texture2D map;

        /// <summary>Only does something when the shaders are built for a phone, also in the Editor.</summary>
        public static void Push()
        {
#if UNITY_ANDROID || UNITY_IOS
            if (map == null) map = Draw();
            Shader.SetGlobalTexture(MapId, map);
#endif
        }

        public static Color32[] Pixels()
        {
            var many = new float[Size * Size];
            var one = new float[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size, v = (y + 0.5f) / Size, sum = 0f, weight = 0.5f;
                    int cells = Cells;
                    for (int octave = 0; octave < 4; octave++) { sum += weight * Bump(u, v, cells, octave); weight *= 0.5f; cells *= 2; }
                    many[y * Size + x] = sum;
                    one[y * Size + x] = Bump(u, v, Cells, 9);
                }

            const float PerCell = Size / (float)Cells * 0.5f;
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    int row = y * Size, i = row + x;
                    float across = one[row + (x + 1) % Size] - one[row + (x + Size - 1) % Size], along = one[(y + 1) % Size * Size + x] - one[(y + Size - 1) % Size * Size + x];
                    pixels[i] = new Color32(Byte(many[i]), Byte(one[i]), Byte(across * PerCell * 0.25f + 0.5f), Byte(along * PerCell * 0.25f + 0.5f));
                }
            return pixels;
        }

        static Texture2D Draw()
        {
            var picture = new Texture2D(Size, Size, TextureFormat.RGBA32, true, true)
            {
                name = "Noise", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave
            };
            picture.SetPixels32(Pixels());
            picture.Apply(true, true);
            return picture;
        }

        static byte Byte(float value) => (byte)(Mathf.Clamp01(value) * 255f + 0.5f);

        static float Bump(float u, float v, int cells, int seed)
        {
            float x = u * cells, y = v * cells;
            int i = (int)x, j = (int)y;
            x -= i; y -= j;
            x = x * x * (3f - 2f * x); y = y * y * (3f - 2f * y);
            int right = (i + 1) % cells, up = (j + 1) % cells;
            return Mathf.Lerp(Mathf.Lerp(Roll(i, j, seed), Roll(right, j, seed), x), Mathf.Lerp(Roll(i, up, seed), Roll(right, up, seed), x), y);
        }

        /// <summary>A number from 0 to 1 that is always the same for the same place.</summary>
        static float Roll(int x, int y, int seed)
        {
            uint h = unchecked((uint)x * 374761393u + (uint)y * 668265263u + (uint)seed * 2246822519u + 1013904223u);
            h = unchecked((h ^ (h >> 13)) * 1274126177u);
            h = unchecked((h ^ (h >> 15)) * 2246822519u);
            return ((h ^ (h >> 16)) & 0xFFFFFFu) / 16777216f;
        }
    }
}
