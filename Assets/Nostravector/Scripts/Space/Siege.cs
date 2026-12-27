using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The siege of Janira Prime, once the Cygnus is taken: what Hak Chompjak has to say in Karribassa, his rage and his prayer, why Orion Mascar
    /// goes back to the ship, what young Thomas Hawthorne asks, Terra Imperia's base a kilometre from the city, and everything that is said in it.
    /// The base is a floor like the bridge of the Cygnus (Cavern.cs), but under the open sky (CampView.cs). The words and the recordings are the
    /// browser game's; the lines with an empty recording have none yet. How it all goes is in SpaceSiege.cs.
    /// </summary>
    public static class Siege
    {
        public const int Floor = Cygnus.Bridge + 1;
        public const string Name = "Terra Imperia\u2019s base";

        // ------------------------------------------------------------ where it is

        /// <summary>South of the Hall of Oaths, behind the last houses of the city.</summary>
        public const float Off = -866f, Aside = -500f, Ring = 30f;
        /// <summary>Its gate is turned to the city, so many degrees east of north.</summary>
        public const float Turn = 30f;
        public static readonly Vector3 Way = Karribassa.At(Off, Aside);
        const float Radius = 7200f, Flat = 58f, Slope = 70f;
        /// <summary>A place around it, in metres before its gate and to the side.</summary>
        public static Vector3 At(float ahead, float aside = 0f)
        {
            float a = Turn * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
            return Karribassa.At(Off + ahead * c - aside * s, Aside + ahead * s + aside * c);
        }
        public static readonly Vector3 Gate = At(Ring + 7f);

        /// <summary>The ground of Janira Prime, level where the base stands.</summary>
        public static float Raise(Vector3 p, float metres)
        {
            float d = (p - Way).sqrMagnitude;
            const float Edge = (Flat + Slope) / Radius;
            if (d > Edge * Edge) return metres;
            float u = Mathf.Clamp01((Mathf.Sqrt(d) * Radius - Flat) / Slope);
            return Mathf.Lerp(Karribassa.Level, metres, u * u * (3f - 2f * u));
        }
        public static bool Covers(Vector3 p) => (p - Way).magnitude * Radius < Flat + Slope + 20f;

        static Color C(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
        public static readonly Olympus.Storey Look = new Olympus.Storey
        {
            name = "The Base of the Blockade", warden = "The generals", rock = C(0x34323E), floor = C(0x6A5672), vein = C(0xFF2A24), lamp = C(0xFFB07A), dark = C(0x0A080C), growth = C(0x5C2F86), gloss = 0.35f, light = 0.9f, lives = new string[0]
        };
        /// <summary>The level of those who hold it, what they can take and how hard they hit: on from the fifth deck of the Cygnus.</summary>
        public const int Level = 21;
        public const float Tough = 1.85f, Fierce = 1.42f;

        // ------------------------------------------------------------ on the bridge, once Sol has fallen

        static Erisconos.Line H(string recording, string text) => new Erisconos.Line { who = "hak", text = text, recording = "Siege/" + recording };
        static Erisconos.Line O(int n, string text) => new Erisconos.Line { who = "orion", text = text, recording = "Siege/Leave_" + n };
        static Erisconos.Line T(int n, string text) => new Erisconos.Line { who = "orion-thomas", text = text, recording = "Siege/Young_" + n };

        public static readonly Erisconos.Line[] Back =
        {
            H("Back_1", "You live. Good. Then you have not heard. While you were cutting your way up his ship, Hawthorne\u2019s fleets finished what they started."),
            H("Back_2", "Sol has fallen. Every world, every moon, every station flies his crimson now."),
            H("Back_3", "Only Eris keeps its own colours, and only because Alexia knelt before he had to ask her."),
            H("Back_4", "Darius Ancin was driven out of Mars. The Federation is gone from Sol. A president with no planet, running for the dark."),
            H("Back_5", "The Cygnus was never the prize. He let you have his ship so he could have everything else.")
        };
        public static readonly (string say, Erisconos.Line[] back)[] Replies =
        {
            ("\u201cHe talked about your father. And about making you blind again.\u201d", new[]
            {
                H("Back_6", "\u2026He did what?"),
                H("Back_7", "Then he has been reading my history, and he wanted me to know it. Good. A man who studies his enemy that closely is a man who is afraid of him.")
            }),
            ("\u201cHe says you\u2019re next. He\u2019s coming for your crown.\u201d", new[] { H("Back_8", "Everyone who has ever wanted this crown has said so. Most of them said it to my face. None of them are wearing it.") }),
            ("\u201cSo what do we do now?\u201d", new[] { H("Back_9", "We do what he cannot. We hold.") })
        };
        public static readonly Erisconos.Line
            Allied = H("Back_10", "Aridaxx stands with you. Take Sol back world by world, and every one he loses, he will feel. My fleets will follow you in."),
            Offered = H("Back_11", "My offer of alliance still stands. Until you take it, take Sol back world by world. Every one he loses, he will feel."),

            // They have seen it, and he brings them round
            Look_ = H("Wake_1", "Wanderer! Look at me. You are back. What did you see?");
        public const string Saw = "\u201cKarribassa, burning. Hawthorne was here, using Sevirrus\u2019s words.\u201d";
        public static readonly Erisconos.Line[] Woken =
        {
            H("Wake_2", "My words. He keeps wearing them like a stolen coat."),
            H("Wake_3", "If what you saw is coming, it is coming soon. Then we make sure it does not happen the way you saw it.")
        };

        /// <summary>At Hawthorne, in front of everybody. Darius Ancin and Vishara come out of the Hall after the second, and his glasses come off after the fourth.</summary>
        public static readonly Erisconos.Line[] Rage =
        {
            H("Rant_1", "Thomas Hawthorne! I know you can hear me. Men like you always keep an ear at the door."),
            H("Rant_2", "You put my words in your mouth, and you wore my sins like a crown you found in the gutter."),
            H("Rant_3", "Everyone kneels? I said that once, on Carax, and I have spent three hundred years on my knees for it."),
            H("Rant_4", "You do not get to borrow Sevirrus. He was mine. His blood is on my hands, not on yours."),
            H("Rant_5", "You butchered my people in your filthy little dream, and you smiled while you did it."),
            H("Rant_6", "You are not a monster, Hawthorne. You are a cheap fucking imitation of one."),
            H("Rant_7", "So come to Karribassa. Bring every ship your stolen Federation can build."),
            H("Rant_8", "Every street you burn, I will rebuild, and every soldier you send, I will send home in pieces."),
            H("Rant_9", "And if you lay one finger on the Grek, Archiostal will not need to defend itself. I will be standing at its gates."),
            H("Rant_10", "I buried Sevirrus once. I will bury you beside him, and I will look you in the eye, and I will not look away."),
            H("Rant_11", "I will find you, Hawthorne. I will pursue you to Earth.")
        };
        public const int Joined = 2, Bare = 4;

        /// <summary>On his knees.</summary>
        public static readonly Erisconos.Line[] Prayer =
        {
            H("Rant_12", "Archamus. Prime Good. You answered Taredesiba when the dark came for Timpur."),
            H("Rant_13", "I have no right to ask. I was Sevirrus. But these people were never him."),
            H("Rant_14", "Stand with Karribassa. And if you will not stand with me, stand with them.")
        };

        // ------------------------------------------------------------ those who are with them

        public static readonly Erisconos.Line[] Steps =
        {
            O(1, "Wanderer. Before this starts, I need a word. Just us."),
            O(2, "I found you half dead in the heat. I sat by that bed for two weeks. I held you on that pier while you screamed at nothing."),
            O(3, "And just now, in that vision, you went somewhere none of us could follow. Hak was shaking you, and you weren\u2019t there. I couldn\u2019t breathe."),
            O(4, "There\u2019s a name for what that does to me. PTSD. I\u2019ve spent a long time pretending it didn\u2019t have one."),
            O(5, "I can\u2019t stand by and watch it happen again. Not in a real fight. Not with you bleeding in front of me. Not yet."),
            O(6, "So I\u2019m going back to the Nostra. I\u2019ll keep her warm and the comms open. Come back to me in one piece, friend.")
        };
        public static readonly (string say, Erisconos.Line back)[] Partings =
        {
            ("Go. I\u2019ll come back to you.", O(7, "I know you will. That\u2019s the only reason I can leave.")),
            ("You don\u2019t have to explain. Go.", O(8, "Thank you. For not making me say it twice."))
        };
        /// <summary>On board, for as long as the blockade lasts.</summary>
        public const string Waits = "Not this one. Finish it, then come and get me. I\u2019ll be right here, with the comms open.";
        public static string ChatRecording(string text) => text == Waits ? "Siege/Leave_9" : Olympus.ChatRecording(text);

        /// <summary>Young Thomas Hawthorne, who saw them go down on the bridge.</summary>
        public static readonly Erisconos.Line[] Asks =
        {
            T(1, "Wanderer. Hold up. On the bridge you went down like you\u2019d been shot. Hak had you by the shoulders, shouting your name, and your eyes were open, but you weren\u2019t there."),
            T(2, "Are you alright?")
        };
        public static readonly (string say, Erisconos.Line back)[] Answers =
        {
            ("\u201cI\u2019m fine. It was nothing.\u201d", T(3, "It didn\u2019t look like nothing. But I won\u2019t push. The Commander never pushed me either, after Dover. He just stood close.")),
            ("\u201cA nightmare. I was awake for it.\u201d", T(4, "I know that kind. After Dover I had them for a year. When you want to tell me what you saw, I\u2019ll listen. Not even Hak has to know.")),
            ("\u201cNo. I\u2019m not.\u201d", T(5, "Thank you. For the truth. In Kaliningrad I froze, and Orion put his hand next to mine and said: you don\u2019t have to be alright, Thomas. You only have to be next to me."))
        };
        public static readonly Erisconos.Line Close = T(6, "So stay next to me. Whatever was in there with you, wanderer, it\u2019ll have to get through me first.");

        // ------------------------------------------------------------ in the base

        static Crypt.Line S(string recording, string text) => new Crypt.Line { text = text, at = recording == "" ? "" : "Siege/" + recording };

        public static readonly Crypt.Line
            CroxianHello = S("Bar_1", "Hello again, wanderer. You brought friends this time."),
            MaliaHello = S("Bar_2", "The Emperor himself. Hawthorne will want your head on a plate, Hak."),
            HakHello = S("Bar_4", "Then he can come and take it. MASCAR!"),
            CroxianBeaten = S("Spare_1", "Go on, then. Hawthorne would."),
            MaliaBeaten = S("Spare_2", "Well? Make it quick or make it kind. Just make it."),
            CroxianLast = S("Spare_11", "Tell my father\u2026 tell him he was right. About all of it."),
            MaliaLast = S("Spare_12", "Tell Croxian I\u2014 no. He knows."),
            MaliaAfter = S("Spare_13", "Wait for me, Croxian. I\u2019m coming.");

        /// <summary>What they say once both of them know what becomes of them: together, or whoever is left.</summary>
        public static readonly (string who, Crypt.Line line)[] Both =
        {
            ("croxian", S("Spare_3", "You\u2019d let us both walk away? After everything we\u2019ve done?")),
            ("malia", S("Spare_4", "Don\u2019t question it, Croxian. Hawthorne would have shot us himself for losing.")),
            ("croxian", S("Spare_5", "Then I\u2019m done dying for that man. If you\u2019ll have us, wanderer, we\u2019re with you.")),
            ("malia", S("Spare_6", "Where he goes, I go. Today, that\u2019s with you."))
        },
        CroxianAlone =
        {
            ("croxian", S("Spare_7", "You killed her. And you\u2019d let me live.")),
            ("croxian", S("Spare_8", "I should hate you for that. Maybe I will. But Hawthorne sent us both here to die, and he\u2019s the one I want. I\u2019m with you."))
        },
        MaliaAlone =
        {
            ("malia", S("Spare_9", "You killed him. And now you want me.")),
            ("malia", S("Spare_10", "Fine. I\u2019ll fight beside you. Not for you. For him, against the man who sent him here."))
        },
        Goodbyes =
        {
            ("hak", S("Bye_1", "Karribassa stands. Now he knows we are coming.")),
            ("darius", S("Bye_2", "That\u2019s our part done. Go take Sol back, wanderer. We\u2019ll hold the line here.")),
            ("vishara", S("Bye_3", "Eris owes you a debt. We will not forget it."))
        };

        /// <summary>Those who fight beside them until it is over.</summary>
        public static readonly string[] Leaders = { "hak", "darius", "vishara" };

        /// <summary>What is on their minds, once they are part of the crew.</summary>
        public static readonly string[] CroxianChats =
        {
            "I keep waiting for somebody to call me Commander again. I hope nobody does.",
            "My father polishes that rifle when he can\u2019t sleep. I heard it all through my childhood.",
            "All those years I followed that man. It took you one afternoon to make me stop."
        }, MaliaChats =
        {
            "I still count the exits. Every room. You should too.",
            "Croxian snores. I am telling you because somebody else should have to know.",
            "I wrote Hawthorne a letter of resignation. I stuck it to a soldier and sent him home."
        };
    }
}
