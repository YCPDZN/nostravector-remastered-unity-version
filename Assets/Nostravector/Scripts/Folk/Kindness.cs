namespace Nostravector
{
    /// <summary>One good and one evil way to treat somebody met on the way: what is given and taken, and what they say to it. The same on Earth and in space.</summary>
    public static class Kindness
    {
        /// <summary>What warms somebody on the ice, and how much of it makes a gift.</summary>
        public static readonly (string item, int count)[] Gifts = { ("cloth", 2), ("coal", 2), ("wood", 4) };
        public static readonly (string item, int count)[] Pockets = { ("scrap", 2), ("coal", 2), ("cloth", 1) };
        public static readonly string[] Thanks = { "Thank you, friend.", "That\u2019s kind of you. Really.", "I don\u2019t know what to say. Archamus bless you.", "\u2026You mean it? Thank you. Thank you so much." };
        public static readonly string[] Robbed = { "Take it, then. Just leave me be.", "Fine. Fine! Take it.", "I\u2019ll remember your face." };
    }
}
