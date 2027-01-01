#if UNITY_EDITOR || REHEARSAL
using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A home with everything that can be built, to look at and to walk through: Tools > Nostravector > Preview a cozy home in the editor, and
    /// "sim3.dll cozy", which puts it up piece by piece by the rules of Builder. A built game knows nothing of it.
    /// </summary>
    public static class ShowHome
    {
        /// <summary>One piece after the other, in an order that holds: what it is, its material or colour, where, which way, and which stage. Metres from the middle of the site.</summary>
        static Action<Placed> up;

        /// <param name="whole">With the sloping roof, the furniture and the garden. Otherwise only a plain house under a flat roof.</param>
        public static void Build(Action<Placed> up, bool whole = true)
        {
            ShowHome.up = up;
            if (whole) Everything(); else House(false);
            ShowHome.up = null;
        }

        static void Put(string kind, string matter, float x, float level, float z, float turn = 0f) => up(new Placed { kind = kind, matter = matter, x = x, y = level * Pieces.Storey, z = z, turn = turn });

        /// <summary>Anything that stands or hangs somewhere between the grid: how high it is in metres, and the colour it comes in.</summary>
        static void Thing(string kind, float x, float y, float z, float turn = 0f, string tint = null, int stage = 0)
        {
            var tints = Pieces.Get(kind).tints;
            up(new Placed { kind = kind, matter = tint ?? (tints != null ? tints[0].id : ""), x = x, y = y, z = z, turn = turn, stage = stage, since = DateTime.UtcNow.AddHours(-2).Ticks });
        }

        static void Cell(string kind, string m, int i, int k, int level, float turn = 0f) => Put(kind, m, i * 3f, level, k * 3f, turn);
        /// <summary>A side of a cell: 0 in front (-z), 1 right, 2 behind, 3 left.</summary>
        static void Side(string kind, string m, int i, int k, int side, int level) => Put(kind, m, i * 3f + (side == 1 ? 1.5f : side == 3 ? -1.5f : 0f), level, k * 3f + (side == 2 ? 1.5f : side == 0 ? -1.5f : 0f), side % 2 == 1 ? 90f : 0f);
        static void Post(string m, int i, int k, int level) => Put("pillar", m, i * 3f - 1.5f, level, k * 3f - 1.5f);

        static void House(bool pitched)
        {
            // A stone base: four cells by three, and a porch in front
            for (int k = -1; k <= 2; k++) for (int i = 0; i <= 3; i++) Cell("floor", "wood", i, k, 0);
            for (int k = 1; k <= 2; k++) for (int i = 4; i <= 5; i++) Cell("floor", "stone", i, k, 0);
            string[] front = { "window", "door", "window", "window" }, back = { "window", "wall", "wall", "window" };
            for (int i = 0; i < 4; i++) { Side(front[i], "stone", i, 0, 0, 0); Side(back[i], "stone", i, 2, 2, 0); }
            for (int k = 0; k < 3; k++) { Side(k == 1 ? "window" : "wall", "stone", 0, k, 3, 0); Side(k == 2 ? "door" : k == 1 ? "wall" : "window", "stone", 3, k, 1, 0); }
            // Posts hide the seams where walls meet, and carry the porch
            foreach (int i in new[] { 0, 1, 2, 4 }) Post("wood", i, -1, 0);
            foreach (int i in new[] { 0, 4 }) { Post("wood", i, 0, 0); Post("wood", i, 3, 0); }
            foreach (int i in new[] { 0, 2, 3 }) Side("railing", "wood", i, -1, 0, 0);
            Side("railing", "wood", 0, -1, 3, 0); Side("railing", "wood", 3, -1, 1, 0);
            Cell("stairs", "wood", 3, 1, 0);
            // The storey above steps back: a balcony in front, a terrace on the left
            for (int k = 0; k <= 2; k++) for (int i = 0; i <= 3; i++) if (!(i == 3 && k == 1)) Cell("roof", "wood", i, k, 1);
            for (int i = 0; i <= 3; i++) Cell("roof", "wood", i, -1, 1);
            string[] up = { "", "window", "door", "window" };
            for (int i = 1; i < 4; i++) { Side(up[i], "wood", i, 0, 0, 1); Side("window", "wood", i, 2, 2, 1); }
            for (int k = 0; k < 3; k++) { Side(k == 1 ? "door" : "window", "wood", 1, k, 3, 1); if (k != 1) Side("window", "wood", 3, k, 1, 1); }
            foreach (int i in new[] { 1, 4 }) { Post("wood", i, 0, 1); Post("wood", i, 3, 1); }
            for (int i = 0; i <= 3; i++) Side("railing", "wood", i, -1, 0, 1);
            Side("railing", "wood", 3, -1, 1, 1);
            for (int k = -1; k <= 2; k++) Side("railing", "wood", 0, k, 3, 1);
            Side("railing", "wood", 0, 2, 2, 1);
            if (!pitched)
            {
                for (int k = 0; k <= 2; k++) for (int i = 1; i <= 3; i++) Cell("roof", "bedrock", i, k, 2);
                for (int i = 1; i <= 3; i++) Cell("roof", "bedrock", i, -1, 2);
                foreach (int i in new[] { 1, 4 }) Post("wood", i, -1, 1);
                // A terrace beside the house, under a roof on posts
                foreach (int i in new[] { 5, 6 }) { Post("wood", i, 1, 0); Post("wood", i, 3, 0); }
                for (int k = 1; k <= 2; k++) for (int i = 4; i <= 5; i++) Cell("roof", "bedrock", i, k, 1);
                Side("railing", "wood", 5, 1, 1, 0); Side("railing", "wood", 5, 2, 1, 0); Side("railing", "wood", 4, 2, 2, 0); Side("railing", "wood", 5, 2, 2, 0);
            }
        }


        static void Everything()
        {
            House(true);
            string[] cloth = Array.ConvertAll(Pieces.Get("sofa").tints, t => t.id);
            // Three rows of cells under one roof, and a chimney over the fireplace
            for (int k = 0; k <= 2; k++) for (int i = 1; i <= 3; i++) Cell("gable", "wood", i, k, 2);
            Thing("chimney", 4.5f, 6, 7f);
            // A house of glass beside the kitchen
            for (int k = 1; k <= 2; k++) { Side("pane", "metal", 5, k, 1, 0); for (int i = 4; i <= 5; i++) Cell("glassroof", "metal", i, k, 1); }
            for (int i = 4; i <= 5; i++) { Side("pane", "metal", i, 2, 2, 0); Side(i == 4 ? "doorway" : "pane", "metal", i, 1, 0, 0); }
            foreach (float x in new[] { 11.7f, 13.9f }) Thing("vegetables", x, 0, 6f, 90, x < 12 ? "tomato" : "lettuce");
            Thing("plant", 15.9f, 0, 2.1f); Thing("plant", 15.9f, 0, 3.2f, 40, cloth[6]); Thing("hanging", 13.5f, 2.8f, 4.5f);
            // Under the windows, and up on the railings
            foreach (float x in new[] { 0f, 6f, 9f }) Thing("flowerbox", x, 0.68f, -1.745f);
            foreach (float x in new[] { 0f, 3f, 6f, 9f }) Thing("flowerbox", x, 3.6f, -4.695f, 0, Pieces.Get("flowerbox").tints[(int)(x / 3) % 3].id);
            for (int i = 0; i < 4; i++) Side("strings", "", i, -1, 0, 0);
            // The porch
            Thing("bench", 8.2f, 0, -1.95f); Thing("plant", 0.1f, 0, -2.2f, 20); Thing("plant", 5.1f, 0, -4.05f); Thing("plant", 1f, 0, -4.05f, 70);
            // The garden
            Thing("moongate", 3f, 0, -20.5f, 0, null, 2);
            foreach (float s in new[] { -1f, 1f }) { for (int i = 0; i < 4; i++) Thing("fence", 3f + s * (5.1f + i * 3f), 0, -20.5f); for (int i = 0; i < 5; i++) Thing("fence", 3f + s * 15.6f, 0, -19f + i * 3f, 90); }
            for (float z = -19.5f; z < -5f; z += 1.5f) if (Mathf.Abs(z + 12.5f) > 2.9f) Thing("path", 3f, 0, z);
            for (int i = 0; i < 12; i++) { float r = i * 30f * Mathf.Deg2Rad; Thing("path", 3f + Mathf.Sin(r) * 3.4f, 0, -12.5f + Mathf.Cos(r) * 3.4f, i * 30f + 90f); }
            Thing("spheres", 3f, 0, -12.5f, 0, null, 3);
            foreach (var (x, z) in new[] { (1.3f, -18.4f), (4.7f, -18.4f), (-1.9f, -12.5f), (7.9f, -12.5f), (1.3f, -6.4f), (4.7f, -6.4f) }) Thing("streetlamp", x, 0, z);
            foreach (float s in new[] { -1f, 1f }) { Thing("flowerbed", 3f + s * 3.3f, 0, -17.2f, 90, s < 0 ? null : Pieces.Get("flowerbed").tints[2].id); Thing("flowerbed", 3f + s * 3f, 0, -7.4f, 90, Pieces.Get("flowerbed").tints[1].id); Thing("hedge", 3f + s * 6f, 0, -5.4f); }
            // A fire to sit round
            Thing("campfire", -6.6f, 0, -12.6f);
            int c = 0; foreach (float a in new[] { 0.5f, 1.75f, 3.0f, 4.3f }) Thing("gardenchair", -6.6f + Mathf.Cos(a) * 2.25f, 0, -12.6f + Mathf.Sin(a) * 2.25f, 90 - a * Mathf.Rad2Deg, cloth[c++]);
            Thing("festoon", -8.6f, 0, -16f); Thing("festoon", -4.6f, 0, -16f);
            for (int i = 0; i < 3; i++) Thing("vegetables", 11.2f + i * 2.3f, 0, -6.6f, 0, Pieces.Get("vegetables").tints[i].id);
            Thing("pond", 12.6f, 0, -14.4f); Thing("bridge", 12.6f, 0, -14.4f);
            // Indoors
            Thing("hearth", 4.5f, 0, 6.98f); Thing("rug", 4.5f, 0, 4.3f, 0, cloth[1]); Thing("sofa", 4.5f, 0, 2.5f, 180, cloth[0]);
            Thing("armchair", 2.3f, 0, 4.7f, 270, cloth[1]); Thing("armchair", 6.7f, 0, 4.7f, 90, cloth[1]); Thing("coffeetable", 4.5f, 0, 4.2f);
            Thing("bookshelf", 2.35f, 0, 7.2f); Thing("bookshelf", 6.65f, 0, 7.2f);
            Thing("picture", -1.37f, 1.75f, 6f, 270, "valley"); Thing("picture", -1.37f, 1.75f, 0f, 270, "coast");
            Thing("plant", 0.1f, 0, 6.8f, 30); Thing("plant", 8.1f, 0, 6.9f, 30);
            Thing("diningtable", 0.9f, 0, 2.1f, 90); foreach (var (x, z, t) in new[] { (0.1f, 1.6f, 270f), (0.1f, 2.6f, 270f), (1.7f, 1.6f, 90f), (1.7f, 2.6f, 90f) }) Thing("chair", x, 0, z, t, cloth[2]);
            Thing("kitchen", 7.4f, 0, -1.05f, 180);
            Thing("hanging", 1f, 2.8f, 2f, 0, cloth[1]); Thing("hanging", 4.5f, 2.8f, 4.25f); Thing("hanging", 7.5f, 2.8f, -0.25f, 0, cloth[1]);
            Thing("hanging", 6f, 5.8f, 3f); Thing("hanging", 3.5f, 5.8f, 0.5f); Thing("hanging", 8.5f, 5.8f, 0.5f); Thing("bed", 4f, 3, 5.4f); Thing("armchair", 9.4f, 3, 5.5f, 90, cloth[3]);
        }
    }
}
#endif
