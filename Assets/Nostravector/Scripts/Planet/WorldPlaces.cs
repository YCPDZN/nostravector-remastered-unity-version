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
