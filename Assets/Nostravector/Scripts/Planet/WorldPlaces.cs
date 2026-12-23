using System;

namespace Nostravector
{
    /// <summary>Names for where somebody is, close enough for a sign in the corner of the screen.</summary>
    public static class WorldPlaces
    {
        public static readonly string[] Continents = { "Antarctica", "South America", "Africa", "Australia", "Asia", "Europe", "North America" };

        public static string Continent(double la, double lo)
        {
            if (la < -60) return "Antarctica";
            if (la < 13 && lo > -93 && lo < -33 && (la < 7.5 || lo > -77.5)) return "South America";
            if (la >= 7 && (lo < -11 && lo > -170 || lo <= -168) && !(la > 62 && lo > -25)) return "North America";
            if (la < 0 && lo > 112 && (la < -10.5 || lo > 130)) return "Australia";
            double red = la > 12.5 ? 43.3 - (la - 12.5) * 0.615 : la > 11 ? 43.6 : 52;      // the Red Sea slants
            if (la < (lo < 11 ? 37.5 : 33.5) && lo > -26 && lo < red) return "Africa";
            if (la > 34 && lo > -26 && lo < 60 && !(la < 41.2 && lo > 26.5) && !(la < 43.5 && lo > 40)) return "Europe";
            return "Asia";
        }

        /// <summary>Where the map writes the names of the biggest ones.</summary>
        public static readonly (string name, double latitude, double longitude)[] Landscapes =
        {
            ("Himalayas", 30.2, 86), ("Rocky Mountains", 47, -114), ("Sahara", 22.5, 4), ("Gobi", 43.4, 106), ("Andes", -29, -68), ("Alps", 46.4, 10), ("Amazon", -4, -62),
            ("Outback", -24, 131), ("Siberia", 63, 105), ("Great Plains", 42, -99), ("Arabian Desert", 22, 48), ("Greenland", 73, -41), ("Congo Basin", 0, 22)
        };

        /// <summary>The great landscapes: mountains, deserts, forests and plains. Null for land without a famous name.</summary>
        public static string Region(double la, double lo)
        {
            // A chain of mountains is a line from bend to bend, and everything within so many degrees of it.
            bool Chain(double wide, params double[] bends)
            {
                for (int i = 0; i + 3 < bends.Length; i += 2)
                {
                    double shrink = Math.Cos(la * Math.PI / 180.0), ax = bends[i + 1] * shrink, ay = bends[i], bx = bends[i + 3] * shrink, by = bends[i + 2], px = lo * shrink;
                    double dx = bx - ax, dy = by - ay, t = Math.Max(0.0, Math.Min(1.0, ((px - ax) * dx + (la - ay) * dy) / (dx * dx + dy * dy))), ex = px - ax - dx * t, ey = la - ay - dy * t;
                    if (ex * ex + ey * ey < wide * wide) return true;
                }
                return false;
            }
            bool In(double la0, double la1, double lo0, double lo1) => la > la0 && la < la1 && lo > lo0 && lo < lo1;
            if (Chain(2.3, 35.5, 74.5, 31.5, 79, 28.2, 85, 27.9, 91, 28.6, 96)) return "The Himalayas";
            if (Chain(2.9, 36, -106, 40, -106, 44.5, -110, 48, -114, 51.5, -116.5, 56, -123, 60, -128)) return "The Rocky Mountains";
            if (Chain(2.6, 8, -73, 1, -77.5, -6, -78, -13, -73.5, -18, -69, -27, -68.5, -35, -70, -46, -72.5, -52, -73)) return "The Andes";
            if (Chain(1.3, 44.5, 7, 46, 7.5, 46.8, 10.5, 47.2, 14)) return "The Alps";
            if (In(17, 31.5, -15, 33.5) && Continent(la, lo) == "Africa") return "The Sahara";
            if (Chain(2.6, 41.5, 98, 42.6, 104, 44, 110.5)) return "The Gobi";
            if (In(16.5, 30, 38, 56)) return "The Arabian Desert";
            if (In(-9, 2.5, -73, -51)) return "The Amazon";
            if (In(-4.5, 4.5, 14, 29)) return "The Congo Basin";
            if (In(-4.5, 1.5, 33, 37.8)) return "The Serengeti";
            if (In(-27, -19, 18.5, 26)) return "The Kalahari";
            if (In(-31, -18.5, 119, 142)) return "The Outback";
            if (In(34, 50, -104, -95.5)) return "The Great Plains";
            if (In(56, 73, 62, 150)) return "Siberia";
            if (In(-55, -38, -76, -62)) return "Patagonia";
            if (la > 60 && In(60, 84, -58, -19)) return "Greenland";
            return null;
        }

        public static string Sea(double la, double lo)
        {
            if (la < -60) return "Southern Ocean";
            if (la > 70) return "Arctic Ocean";
            if (la > 30 && la < 46 && lo > -5 && lo < 36) return "Mediterranean Sea";
            if (lo > 20 && lo < (la > 0 ? 100 : 118) && la < 30) return "Indian Ocean";
            if (lo > -70 && lo <= 20 || la > 8 && lo > -98 && lo < -60 && la < 60) return "Atlantic Ocean";
            return "Pacific Ocean";
        }

        public static string Degrees(double la, double lo) =>
            $"{Math.Abs(la):0.00}\u00b0 {(la < 0 ? "S" : "N")}   {Math.Abs(lo):0.00}\u00b0 {(lo < 0 ? "W" : "E")}";
    }
}
