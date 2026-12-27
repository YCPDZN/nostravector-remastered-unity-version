namespace Nostravector
{
    /// <summary>
    /// What happened to the world before the wanderer set out, in white words on black. It comes between the Earth from above and the ice, and only in a new game.
    /// The two who ended the war are only a master and his apprentice here, because this is Chapter I. The war itself is in the nightmare of the Humans
    /// (Resources/Nightmare/Human.json), and everybody else is in the Nostrapedia: the years have to agree with both.
    /// </summary>
    public static class Introduction
    {
        /// <summary>
        /// The year stands over the words until the next one; null keeps the one before. The recordings are Resources/Introduction/Voice_1 to 14.
        /// "from" is the second at which the voice comes to the words, where it says the year first, and "late" the one at which it comes to whatever
        /// stands after an empty line. 0 for straight away.
        /// </summary>
        public static readonly (string year, string words, float from, float late)[] Pages =
        {
            ("2080", "The Third World War began.\nThey told us it would be short.", 1.2f, 0f),
            (null, "It lasted fifteen years. Thermonuclear fire turned whole cities white in a single morning, and the ash fell on everybody who was left.", 0f, 0f),
            ("2095", "No army ended it, and no treaty. Two did, and both of them were young: a master, and his apprentice.", 1.8f, 0f),
            (null, "The master wanted the war to end. The apprentice wanted to be the one who ended it.\n\nRemember them.", 0f, 6.1f),
            (null, "The United Nations had failed. In its place rose the Human Federation of Sol: every country on Earth under one banner, so that a war like that could never happen again.", 0f, 0f),
            ("2100", "Five years later, we learned that we were not alone.", 0f, 0f),
            (null, "Eris was a dwarf planet at the cold edge of the Sun\u2019s light. Too small, we had always said, for anything to live there. It was the heart of the Erisian Empire.", 0f, 0f),
            (null, "Its Matriarch, Vishara Erisconos, came to Earth with her two sisters, and with emissaries of the Chompy Empire at her side.", 0f, 0f),
            (null, "They found a world that was still burying its dead. They could have taken it. They held out a hand instead.", 0f, 0f),
            (null, "Many took it. Others looked up at the ships over their cities, and saw the next war.", 0f, 0f),
            ("2123", "The people of Earth made their choice. Darius Ancin, of the Earth\u2019s People\u2019s Party, came to power in a landslide. His promise was simple: one table, and a seat at it for every species.", 1.9f, 0f),
            (null, "Not everybody who had fought for the Earth was ready to share it.", 0f, 0f),
            ("2125", "The peace still holds, but only just. What becomes of it will depend on somebody whose name nobody knows yet.", 2f, 0f),
            (null, "Yours.", 0f, 0f)
        };

        /// <summary>Seconds that a page without a recording stays: long enough to read it without hurrying.</summary>
        public static float Reading(string words) => 1.9f + words.Length * 0.043f;

        /// <summary>Set by Tools > Nostravector > Preview the introduction. No save is touched then.</summary>
        public const string Preview = "Nostravector.Introduction.Preview";
    }
}
