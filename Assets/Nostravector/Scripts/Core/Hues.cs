using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Everybody in the story has a colour, and it is the same in every chapter: in the cutscenes, in what they say while somebody plays, in a
    /// conversation and in the menus. The officers of Terra Imperia have hers instead, for as long as they serve her: when they leave, they get
    /// their own. The name decides. A new character gets a line here; somebody without one gets a colour out of their name,
    /// which is always the same as well.
    /// </summary>
    public static class Hues
    {
        /// <summary>For a voice that nobody can put a name to yet: it must not give away whose it is.</summary>
        public static readonly Color Hidden = Hex(0xC3CAD8);

        /// <summary>Terra Imperia, and everybody who serves her.</summary>
        public static readonly Color Imperial = Hex(0x60D6FF);

        static bool Serves(string key)
        {
            // The game that is played, or a copy of it while a scene is watched again
            var story = CompanionFile.Kept?.station;
            bool Left(string who) => story != null && story.Left(who);
            return key switch
            {
                // The spy in the cantina of Ad-Nostra is Tigris, long before anybody hears that name
                "TERRA IMPERIA" or "ARMOURED OFFICER" or "SPY" => true,
                // He never leaves: he is Terra Imperia, until the Catharsis brings him back
                "THOMAS HAWTHORNE" => !(Era.HawthorneBack(CompanionFile.Kept) && Era.Skipped(CompanionFile.Kept)),
                "CROXIAN MASCAR" => !Left(Fate.Croxian),
                "MALIA DE TORO" => !Left(Fate.Malia),
                "TIGRIS" => !Left(Fate.Tigris),
                "SILAS BRENNAN" => !Left("silas"),
                "PONTIFEX MAXIMUS" => !Left("pontifex"),
                "SISTER OF HAWTHORNE" => !Left("sister"),
                // Only between his resurrection and the day he is spared
                "JAMES BROWN" => story != null && story.jamesRisen && !Left(Fate.James),
                // Only when they killed his son, and until they let him live
                "ORION MASCAR" => story != null && story.orionGone && story.chosenBadly.Contains(Fate.Croxian) && !story.chosenBadly.Contains(Fate.Orion),
                _ => false
            };
        }

        static readonly Dictionary<string, Color> Own = new Dictionary<string, Color>
        {
            // The Nostra
            ["ORION MASCAR"] = Hex(0xFF9A3C), ["NICO"] = Hex(0x5FE3D0), ["MC IRIE"] = Hex(0xFFE14D), ["JAMES BROWN"] = Hex(0x7FA6FF), ["DANIEL BROWN"] = Hex(0xA9C4F2),
            ["KHAZGLAR"] = Hex(0xD9A066), ["CHARON"] = Hex(0x8FE0A0), ["KIZNA"] = Hex(0xD6F06A), ["NYREXIA ERISCONOS"] = Hex(0xD9B8FF), ["THE NOSTRA"] = Hex(0xC4D2EC),
            // Terra Imperia
            ["THOMAS HAWTHORNE"] = Hex(0xFF4A3D), ["YOUNG THOMAS HAWTHORNE"] = Hex(0xFF4A3D), ["CROXIAN MASCAR"] = Hex(0xC58BFF), ["MALIA DE TORO"] = Hex(0xFF7AB0), ["TIGRIS"] = Hex(0xE58AF0), ["PONTIFEX MAXIMUS"] = Hex(0xE8708A),
            ["SISTER OF HAWTHORNE"] = Hex(0xFFB8D8), ["SILAS BRENNAN"] = Hex(0xB9D0E0), ["NOX IMPERIA"] = Hex(0xB06CFF), ["NOX IMPERIA SOLDIER"] = Hex(0xB06CFF),
            // Those who rule
            ["HAK CHOMPJAK V"] = Hex(0x7BE05A), ["DARIUS ANCIN"] = Hex(0xE0C46A), ["VISHARA ERISCONOS"] = Hex(0xEAF1FF), ["ALEXIA ERISCONOS"] = Hex(0xB8A2FF), ["TALINA ALVAREZ"] = Hex(0xFFA8A0),
            // Those before them
            ["SEVIRRUS"] = Hex(0xD05CFF), ["OBSIDNIA"] = Hex(0xFF6BE1), ["ARCHAMUS"] = Hex(0xFFE9A8), ["TAREDESIBA I"] = Hex(0xFFC766), ["TIMPUR I"] = Hex(0xE6B84A), ["HORPMALA"] = Hex(0xFF7F66),
            ["JAVEK"] = Hex(0x9F8CFF), ["JACOBUS"] = Hex(0x93B4C2), ["JAXIMUS"] = Hex(0xA9D0FF), ["ROXIMUS"] = Hex(0xC9D27A), ["PRIMERCER"] = Hex(0x57E0A4),
            ["TYROMAIRON"] = Hex(0x3FE0C0), ["TYRONIHLUS"] = Hex(0x9FF0D8), ["TYROTARONUS"] = Hex(0x7FA8C9),
            ["SHAKHAK CHOMPJAK"] = Hex(0xC9E05A), ["JAKAL CHOMPJAK XVI"] = Hex(0x4FCB8A), ["DAMIX CHOMPJAK"] = Hex(0xA8D88A),
            ["MARAGROXIS VI"] = Hex(0x6FE08A), ["MARAGROXIS VII"] = Hex(0xB6F59A), ["MARAXOS II"] = Hex(0xF0A070), ["MOROXOS III"] = Hex(0xE09AB4),
            ["GOR’ER’GAREN’DUR"] = Hex(0xE0B48A), ["TRIGOR’GAREN’DUR"] = Hex(0xC9A0FF), ["MARSHAL YI LIANG"] = Hex(0xF07A5A),
            // Project BC
            ["JOSIAH RICHARDS"] = Hex(0x8CB8E8), ["JOSIAH WILLIAMS II"] = Hex(0x9ED86B), ["PETER CHAMBERS"] = Hex(0xE8C07A), ["GARETH WILLIAMS"] = Hex(0xA0E0C8), ["KEVIN MURDERHORN"] = Hex(0xF09090),
            // Whoever leads the Catharsis, and whoever is not to be known yet
            ["LORD ZARK"] = Hex(0xE24A3C), ["ORUN-THAR"] = Hex(0xFF6A78),
            [""] = Hidden, ["???"] = Hidden, ["WOMAN ON THE PHONE"] = Hidden, ["WOMAN BEHIND THE DOOR"] = Hidden, ["A VOICE IN THE DARK"] = Hidden, ["NARRATOR"] = Hidden, ["EXOSUIT"] = Hidden
        };

        /// <summary>The same person by another name.</summary>
        static readonly Dictionary<string, string> Also = new Dictionary<string, string>
        {
            ["LORD SEVIRRUS"] = "SEVIRRUS", ["SEVIRRUS / HAK CHOMPJAK"] = "SEVIRRUS", ["HAK CHOMPJAK"] = "HAK CHOMPJAK V", ["HAK"] = "HAK CHOMPJAK V", ["ORION"] = "ORION MASCAR", ["JAMES"] = "JAMES BROWN",
            ["HAWTHORNE"] = "THOMAS HAWTHORNE", ["CROXIAN"] = "CROXIAN MASCAR", ["MALIA"] = "MALIA DE TORO", ["NYREXIA"] = "NYREXIA ERISCONOS", ["VISHARA"] = "VISHARA ERISCONOS", ["ALEXIA"] = "ALEXIA ERISCONOS",
            ["PRESIDENT ANCIN"] = "DARIUS ANCIN", ["ANCIN"] = "DARIUS ANCIN"
        };

        static readonly (string id, string rank)[] Ranks = { ("pontifex", "PONTIFEX MAXIMUS"), ("sister", "SISTER OF HAWTHORNE"), (Hatchery.Id, "ORUN-THAR") };

        static string Key(string name)
        {
            string key = (name ?? "").Trim(' ', '\u2014', '\u2013', '-').Replace('\'', '\u2019').ToUpperInvariant();
            // Whoever was anointed has a name of their own, and the colour of what they are
            if (key.Length > 0 && CompanionFile.Kept?.station is StationProgress story)
                foreach (var (id, rank) in Ranks) if (string.Equals(story.Called(id), key, System.StringComparison.OrdinalIgnoreCase)) return rank;
            return Also.TryGetValue(key, out string whole) ? whole : key;
        }

        /// <param name="ours">One of the companions, who are with nobody else.</param>
        public static Color Of(string name, bool ours = false)
        {
            string key = Key(name);
            if (!ours && Serves(key)) return Imperial;
            if (Own.TryGetValue(key, out var own)) return own;
            uint seed = 2166136261;
            foreach (char c in key) seed = unchecked((seed ^ c) * 16777619);
            return Color.HSVToRGB((seed >> 8) % 360 / 360f, 0.34f + (seed & 7) * 0.02f, 0.94f);
        }

        /// <summary>For places where most people are nobody of the story and have another colour already. A first name alone could be anybody's.</summary>
        public static Color Of(string name, Color others) => (name ?? "").IndexOf(' ') > 0 && (Own.ContainsKey(Key(name)) || Serves(Key(name))) ? Of(name) : others;

        static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
    }
}
