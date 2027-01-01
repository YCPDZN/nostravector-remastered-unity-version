using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The hall at the top of the needle of Ulmira I, where Draven prays: what it looks like, who waits in it, and everything that is said there. Kiv, Zhar and Ulma hold the gates
    /// below with their father and Hak Chompjak. The plot is the user's. What happens is in SpaceUlmira.cs.
    /// </summary>
    public static class Pinnacle
    {
        public const int Floor = Gaol.Floor + 1;
        public const string Name = "The Needle", Place = "Ulmira I", World = "g28-1", System_ = "g28";
        /// <summary>Where it goes on from here: Carax, at the black hole.</summary>
        public const string Next = "sgra", Prize = System_ + "/" + World;
        /// <summary>The user has said 36; a little above those of Xonexi, and below Carax.</summary>
        public const int Level = 36, Lower = 33;

        static Color C(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
        public static readonly Olympus.Storey Look = new Olympus.Storey
        {
            name = Name, warden = "Draven", rock = C(0x342A30), floor = C(0x40363C), vein = C(0xE02A1C), lamp = C(0xFF7A58), dark = C(0x090405), growth = C(0x4A0E14), gloss = 0.55f, light = 1.45f, lives = System.Array.Empty<string>()
        };

        static Crypt.Line L(string at, string text) => new Crypt.Line { text = text, at = "Ulmira/" + at };

        /// <summary>What is left of Croxian Mascar.</summary>
        public static readonly Crypt.Line[] Croxian =
        {
            L("Croxian_1", "I know your face. It was over mine, at Janira. It was the last thing I ever saw."),
            L("Croxian_2", "They gave me a second scythe. One of them is for you. The other one is for whoever you love.")
        };
        public static readonly Crypt.Line
            CroxianSecond = L("Croxian_3", "I was a good soldier! I followed every order I was ever given! And you put me down like a DOG!"),
            CroxianThird = L("Croxian_4", "Again! Cut me again! There is nobody left in here who can feel it!"),
            CroxianFalls = L("Croxian_5", "\u2026It is quiet. It was never quiet in there."),
            /// <summary>And with Nico standing over him.</summary>
            CroxianSees = L("Croxian_6", "\u2026Nico? You came all this way. I thought of that summer. Every day, until they took the days."),
            NicoTells = L("Nico_1", "You have a son, Croxian. We have a son. He\u2019s two years old, and his name is Orion."),
            CroxianGoes = L("Croxian_7", "\u2026Orion. After my father\u2019s stars. Tell him\u2026 tell him that his father was\u2026"),
            CroxianAlone = L("Croxian_8", "Do not tell my father that you saw me. Not like this.");

        public static readonly Crypt.Line[] Draven =
        {
            L("Draven_1", "He sent you. Three hundred and thirty-five years I have waited for the liar who wears my prince\u2019s face, and he stands at my gate and sends me a wanderer."),
            L("Draven_2", "My prince never sent anybody. He came himself, and the ground knew it. Kneel. Or I will take your legs, and kneel you myself.")
        };
        public static readonly Crypt.Line
            DravenSecond = L("Draven_3", "He cut down his father! He cut down a world! And what are you? You are the dirt on his boots!"),
            DravenThird = L("Draven_4", "My prince! Look at me! I am still here! I am the only one who is STILL HERE!"),
            DravenFalls = L("Draven_5", "\u2026He told me that if he ever came to me weeping, I should not believe it."),
            DravenEnds = L("Draven_6", "I saw him weep, wanderer. In 1826, on the road from Carax. And I believed it. That is what I could never forgive him for.");

        /// <summary>Malia de Toro and Nico, over Croxian for the last time.</summary>
        public static readonly (bool malia, Crypt.Line line)[] Quarrel =
        {
            (true, L("Malia_1", "He asked for you. He had one breath left in him, and he used it on YOU.")),
            (false, L("Nico_2", "Malia. Not here. There\u2019s a war outside that door.")),
            (true, L("Malia_2", "I gave that man my whole life. I buried him, Nico. And now he has died a second time, and he was smiling. At YOU.")),
            (false, L("Nico_3", "I was afraid of you. I still am. Put it down. Please.")),
            (true, L("Malia_3", "No. Nobody is coming between us this time. One of us walks out of here, Nico. Draw."))
        },
        /// <summary>The last of it, whichever of them it is.</summary>
        NicoWins =
        {
            (true, L("Malia_4", "\u2026He used to say your name in his sleep. I told myself it was a place.")),
            (false, L("Nico_4", "I\u2019m sorry. I\u2019m so sorry, Malia. Stay with me. Stay\u2026"))
        },
        MaliaWins =
        {
            (false, L("Nico_5", "\u2026My boy. Somebody tell my boy I was on my way home.")),
            (true, L("Malia_5", "\u2026Nico? Get up. Get up, I didn\u2019t\u2026 Oh, God. What have I done?"))
        };

        /// <summary>Six tall slits with the red of the sky behind them, the sword of the Usurper in its block of stone, and banners that nobody has carried for three hundred years.</summary>
        public static void Draw(Pen pen)
        {
            Color metal = C(0x1A1518), bone = C(0x3A3032), red = new Color(1f, 0.16f, 0.08f), cloth = C(0x3E0A0E);
            var s = Cavern.Seat;
            for (int i = 0; i < 3; i++) pen.Paint(Pen.Shade(bone, 1f - 0.08f * i)).Tube(s + new Vector3(0f, -0.1f + 0.22f * i, 1.4f), s + new Vector3(0f, 0.12f + 0.22f * i, 1.4f), 5.4f - 1.1f * i, 5.3f - 1.1f * i, 9);
            pen.Paint(metal).Box(s + new Vector3(0f, 1.35f, 1.4f), new Vector3(1.9f, 1.4f, 1.3f), 0.8f);
            // The sword, twice as tall as whoever carried it
            pen.Paint(C(0x0E0B10)).Box(s + new Vector3(0f, 3.9f, 1.4f), new Vector3(0.34f, 3.9f, 0.08f)).Box(s + new Vector3(0f, 5.95f, 1.4f), new Vector3(1.4f, 0.20f, 0.22f)).Box(s + new Vector3(0f, 6.45f, 1.4f), new Vector3(0.14f, 0.8f, 0.14f));
            pen.Shine(Pen.Shade(red, 1.2f)).Box(s + new Vector3(0f, 3.9f, 1.35f), new Vector3(0.07f, 3.5f, 0.06f)).Dome(s + new Vector3(0f, 6.95f, 1.4f), Vector3.one * 0.16f, -1f, 1f, 10, 5);
            for (int i = -2; i <= 2; i++)
            {
                if (i == 0) continue;
                var at = Cavern.Centre + Quaternion.Euler(0f, i * 17f, 0f) * new Vector3(0f, 0f, 26.6f);
                pen.At(at, i * 17f).Shine(Pen.Shade(red, 0.9f)).Box(0f, 5.2f, 0f, 0.34f, 7.4f, 0.1f).Paint(metal).Box(-0.42f, 5.2f, -0.05f, 0.36f, 8.2f, 0.5f).Box(0.42f, 5.2f, -0.05f, 0.36f, 8.2f, 0.5f);
            }
            for (int i = 0; i < 8; i++)
            {
                float a = 50f + i * 37.2f;
                pen.At(Cavern.Centre + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, 25.8f), a).Paint(Pen.Shade(cloth, 0.8f + 0.06f * i)).Box(0f, 5.4f, 0f, 1.9f, 5.6f, 0.05f).Shine(Pen.Shade(red, 0.6f)).Crystal(new Vector3(0f, 5.0f, -0.04f), Vector3.up, 0.20f, 1.5f).Crystal(new Vector3(-0.42f, 5.3f, -0.04f), new Vector3(-0.3f, 1f, 0f), 0.11f, 0.9f).Crystal(new Vector3(0.42f, 5.3f, -0.04f), new Vector3(0.3f, 1f, 0f), 0.11f, 0.9f).Paint(metal).Box(0f, 8.3f, 0f, 2.3f, 0.16f, 0.16f);
            }
            pen.At(Vector3.zero);
        }
    }
}
