using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What Terra Imperia has melted into the ice below the research station: what it looks like, and all that is said there. It has the shape of
    /// Khazglar's chamber (Cavern.cs), one floor further than the mountain has. Words and recordings are from the browser game.
    /// </summary>
    public static class Crypt
    {
        public const int Floor = Olympus.Floors + 1;
        public const string Name = "The research station", Place = "Antarctica";

        static Color C(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);

        public static readonly Olympus.Storey Look = new Olympus.Storey
        {
            name = "The Drowned Forge", warden = "James Brown", rock = C(0x4E7088), floor = C(0x3C586C), vein = C(0xFF2B30), lamp = C(0x9AD2FF), dark = C(0x070B12), growth = C(0x9CC4DC),
            heat = 0.75f, pools = 0f, pillars = 0f, glass = 0f, gloss = 0.7f, light = 0.72f, lives = System.Array.Empty<string>()
        };

        /// <summary>Something that is said. Without a place of its own the recording is one of James Brown's, and an empty one means that there is none.</summary>
        public struct Line { public string text, at; public int voice; public string Recording => at ?? "James/Jam_" + voice; }
        static Line L(int voice, string text) => new Line { voice = voice, text = text };

        public static readonly Line
            Begins = L(4, "You shoved me off that pier and walked away while I drowned. I\u2019m going to rip you apart for every second of it."),
            Second = L(5, "I FROZE in that water! I felt my own heart STOP! And you didn\u2019t even look back!"),
            Third = L(6, "I\u2019LL DRAG YOU DOWN INTO THE DARK WITH ME!"),
            Beaten = L(7, "Go on\u2026 finish it. You\u2019ve killed me once already."),
            Spared = L(8, "Why\u2026? I\u2019d have gutted you. I\u2019d have enjoyed it. \u2026Fine. I owe you a life, wanderer. Don\u2019t make me regret paying it back.");

        /// <summary>What those who were there have to say about it. It is only written.</summary>
        public static readonly (string id, string who, string text, string at)[] OfMercy =
        {
            ("orion", "ORION MASCAR", "You let him walk out of there? After what Hawthorne put in his chest? That wasn\u2019t mercy. You\u2019ve left him to suffer, and he\u2019ll take it out on whoever\u2019s closest.", ""),
            ("khazglar", "KHAZGLAR", "I have seen beasts kept alive past their time on this mountain. It is not kindness. The boy is in agony, and you have chained him to it.", ""),
            ("nico", "NICO", "I\u2019ve buried men who were kinder to lose than to keep. You just handed that boy another ten years of screaming.", "")
        }, OfDeath =
        {
            ("orion", "ORION MASCAR", "It\u2019s done. He drowned once, and they dragged him back to burn. You gave him the rest he should have had. I\u2019m not sorry.", ""),
            ("khazglar", "KHAZGLAR", "A clean end, for one who had been through too much. You did him a kindness, wanderer, even if he could not see it.", ""),
            ("nico", "NICO", "Hardest thing in the world, putting down someone who\u2019s already broken. You did right by him.", "")
        };

        /// <summary>What is on his mind when somebody asks, on the way.</summary>
        public static readonly string[] Chats =
        {
            "It never stops burning. You get used to a lot of things. Not that.",
            "You keep looking at the scythe. It\u2019s welded to a promise I didn\u2019t make.",
            "I don\u2019t sleep. I lie down and listen to the thing in my chest, and I wait for morning.",
            "I haven\u2019t forgiven you. I just owe you. Don\u2019t mix those up.",
            "Keep me away from piers."
        };
    }
}
