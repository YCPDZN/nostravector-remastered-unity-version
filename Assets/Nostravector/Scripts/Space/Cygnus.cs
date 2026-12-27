using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The Cygnus Terra Imperius over Mercury, after the Emperor has been met: her five decks and her bridge, who holds them, and everything
    /// that is said there. The decks are floors like those of Khazglar's mountain (Cavern.cs), numbered on from the one below the research
    /// station. The Thomas Hawthorne on the bridge is a double. His lines and recordings are the browser game's; the Grand Imperarch's
    /// address, Tigris and what the others say about her are new, with recordings of their own.
    /// </summary>
    public static class Cygnus
    {
        public const int Decks = 5, First = Crypt.Floor + 1, Bridge = Crypt.Floor + Decks + 1;
        public const string Name = "Cygnus Terra Imperius", World = "mercury";
        /// <summary>1 to 5 from the hangar up, and 6 for the bridge.</summary>
        public static int Deck(int floor) => floor - Crypt.Floor;

        static Color C(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
        static Olympus.Storey Deck_(string name, int wall, int floor, int glow, int lamp, float light) => new Olympus.Storey
        {
            name = name, warden = "The officer of the deck", rock = C(wall), floor = C(floor), vein = C(glow), lamp = C(lamp), dark = C(0x07080B), growth = C(0x86101A), gloss = 0.55f, light = light, lives = System.Array.Empty<string>()
        };

        static readonly Olympus.Storey[] All =
        {
            Deck_("The Hangar", 0x5E6672, 0x3E444E, 0xFF8A3A, 0xFFD9A8, 0.95f), Deck_("The Barracks", 0x6A5E58, 0x453C3A, 0xFF5A40, 0xFFC890, 0.90f), Deck_("The Armoury", 0x545C6A, 0x363C48, 0xFF3A34, 0xE8EEFF, 0.95f),
            Deck_("The Reactor", 0x4A5A62, 0x303C44, 0x2EF0D8, 0xA8FFF0, 0.95f), Deck_("The Command Decks", 0x6C6468, 0x4A2A30, 0xFFB040, 0xFFE0B8, 1.05f), Deck_("The Bridge of the Cygnus", 0x4C525E, 0x32363F, 0xFF2A30, 0xFFC8A8, 0.92f)
        };
        public static Olympus.Storey Of(int floor) => All[Mathf.Clamp(Deck(floor), 1, All.Length) - 1];

        /// <summary>The level of her soldiers, what they can take and how hard they hit: on from where the mountain ends.</summary>
        public static int LevelOf(int floor) => 15 + Deck(floor);
        public static float Tough(int floor) => 1.15f + 0.13f * Deck(floor);
        public static float Fierce(int floor) => 1.15f + 0.05f * Deck(floor);

        /// <summary>How much an anointed one gains each time they have beaten whoever made them: levels, and a part of what they can take and do.</summary>
        public const int Gains = 8;
        public const float Grows = 0.12f;
        public static int HunterLevel(int beaten) => Mathf.Min(100, 20 + Gains * beaten);

        // ------------------------------------------------------------ the double on the bridge

        static Crypt.Line F(int voice, string text) => new Crypt.Line { voice = voice, at = "Cygnus/Fake_" + voice, text = text };
        static Crypt.Line W(string recording, string text) => new Crypt.Line { text = text, at = "Cygnus/" + recording };

        public static readonly Crypt.Line
            Decks_ = F(1, "Five decks. Five decks of my best soldiers, and you walked over every one of them. Do you have any idea what it costs to train a Praetorian?"),
            Human = F(2, "And a human, no less. Born under the same sky as me, and you\u2019d rather fetch and carry for aliens."),
            Alien = F(3, "And not even human. An alien, standing on the bridge of the finest ship humanity ever built. Someone should be fired for this."),
            Window = F(4, "Look out of that window. Earth is mine. The Federation ran to Mars with its tail between its legs, and the Sun still came up this morning. Nobody misses them."),
            JamesLives = F(5, "And James. I pulled that man out of the Southern Ocean and gave him back his heart, and you talked him out of it in an afternoon. I\u2019ll be having my Pontifex back."),
            JamesDied = F(6, "And James. I pulled that man out of the Southern Ocean and gave him back his heart, and you took it off him in a frozen hut. Don\u2019t you dare call me the monster."),
            Hak = F(7, "Hak Chompjak sent you, didn\u2019t he? An emperor who hides behind a wanderer. His spies were braver, right up until I found them."),
            Enough = F(13, "Enough. Guards, stand down. No, leave the doors. I want to do this myself."),
            Again = F(14, "You again. You fought your way up five decks a second time just to lose the same argument? Fine. Let\u2019s have it."),
            FakeBegins = F(15, "Come on, then. Show me what Hak paid for."),
            FakeSecond = F(16, "Do you know what this ship is? It is the future. And you are bleeding on its floor."),
            FakeThird = F(17, "SOL IS MINE! EVERY WORLD, EVERY MOON, EVERY LAST ONE OF YOU!"),
            FakeBeaten = F(18, "Enough\u2026 Enough! This changes nothing.");

        /// <summary>What can be said to him, and what he makes of it.</summary>
        public static readonly (string say, Crypt.Line back)[] Replies =
        {
            ("It ends here, Hawthorne.", F(9, "Everyone says that. Venus said it. Earth said it. The Federation said it twice, the second time from Mars. And here I am.")),
            ("Why? What is all of this for?", F(10, "Order. A hundred worlds and one hand on the wheel. Every war you\u2019ve fought out there happened because nobody was in charge. Well. Somebody is now.")),
            ("You\u2019re not much of a fighter, are you, Grand Imperarch?", F(11, "I don\u2019t need to be. I have a planet. You have a ship, a grudge and a very short life expectancy.")),
            ("Surrender, and you walk off this ship alive.", F(12, "Generous. Wrong, but generous. You\u2019re standing on my bridge, wanderer. Nobody here is surrendering to you."))
        };

        // ------------------------------------------------------------ the Grand Imperarch's address (STORY.md)

        public static readonly Crypt.Line Soldier = W("Reveal_1", "Please. He has my daughter. He said if I won, he\u2019d\u2026");
        /// <summary>The soldier's collar goes with the third of these.</summary>
        public static readonly Crypt.Line[] Before =
        {
            W("Reveal_2", "Give her back. Yes. I did say that."),
            W("Reveal_3", "I had his face cut open to look like mine, and he thanked me. You\u2019ve spent all this time beating a frightened father half to death. How did it feel?"),
            W("Reveal_4", "Don\u2019t get up, lad. You lost.")
        }, Address =
        {
            W("Reveal_5", "There. Now she\u2019s an orphan. That one\u2019s yours."),
            W("Reveal_6", "I\u2019m in New London, in Darius\u2019s chair, eating his breakfast. It\u2019s still warm."),
            W("Reveal_7", "While you climbed my stairs, I took Sol. It was easy. People don\u2019t fight, you know. They look around for somebody else to die first."),
            W("Reveal_8", "One hospital on Mars locked its doors. The doctor begged me to let the sick go first. So I did. They went first.")
        }, After =
        {
            W("Reveal_10", "Now, Hak. He took his own father\u2019s head for a throne. I don\u2019t hate him for the killing. I hate him for being sorry."),
            W("Reveal_11", "He was blind for three hundred years. I\u2019ll let him watch Karribassa die, street by street. Then I\u2019ll make him blind again. One eye at a time."),
            W("Reveal_12", "They call me a monster. Monsters can\u2019t help it. I sleep eight hours, I wake up, and I choose this."),
            W("Reveal_13", "Keep the ship. Keep the body. And when you tell them you beat Thomas Hawthorne, tell them you never even looked at his face.")
        };
        public static readonly Crypt.Line
            OfJames = W("Reveal_9", "And you kept James. How sweet. I built the furnace in his chest. I know exactly how to make it burn slower."),
            OfJamesDead = W("Reveal_9_Dead", "You killed James. He cried for his mother when I pulled him out of the sea. I let him go on for an hour. I wanted to see if he\u2019d stop.");

        // ------------------------------------------------------------ Tigris

        public static readonly Crypt.Line
            TigrisBegins = W("Tigris_1", "I told him you\u2019d never notice the face. My name is Tigris. I have been three steps behind you since Antarctica."),
            TigrisSecond = W("Tigris_2", "You drop your left shoulder before you swing. You did it in New London. You did it under the ice. I wrote it down."),
            TigrisThird = W("Tigris_3", "Everyone in my files ends up dead or working for me. Guess which one I picked for you."),
            TigrisBeaten = W("Tigris_4", "Huh. I had eleven ways this could end, and this wasn\u2019t one of them. Go on, then. I would."),
            TigrisSpared = W("Tigris_5", "That\u2019s a mistake. I\u2019d know, I sell them. \u2026Fine. Every ear I have in Sol hears for you now. If he asks, I died here.");

        public static readonly (string id, string who, string text, string at)[] OfMercy =
        {
            ("orion", "ORION MASCAR", "A spymistress owes you her life. Sleep with one eye open, but sleep. She\u2019s worth more to us breathing.", "Cygnus/Tigris_Orion_Spared"),
            ("khazglar", "KHAZGLAR", "She counted the exits before she thanked you. That one will live a long time.", "Cygnus/Tigris_Khazglar_Spared"),
            ("james-ti", "JAMES BROWN", "She read me my own file once, while I was still thawing. If you can stand me, you can stand her.", "Cygnus/Tigris_James_Spared")
        }, OfDeath =
        {
            ("orion", "ORION MASCAR", "She knew where every one of his bodies is buried. Now we get to dig for them ourselves.", "Cygnus/Tigris_Orion_Killed"),
            ("khazglar", "KHAZGLAR", "She did not ask for her life. I would have liked to know why.", "Cygnus/Tigris_Khazglar_Killed"),
            ("james-ti", "JAMES BROWN", "Can\u2019t say I\u2019ll miss her. She had a page on how I drowned.", "Cygnus/Tigris_James_Killed")
        };

        // ------------------------------------------------------------ the anointed

        /// <summary>Somebody who was made out of a soldier of the decks, and is after whoever did it.</summary>
        public class Anointed { public string id, name, arms; public bool woman; public string made, second, third, kneels; public Color light; }
        public static readonly Anointed
            Pontifex = new Anointed { id = "pontifex", name = "Pontifex Maximus", arms = "weapon.scythe.pontifex", light = new Color(1f, 0.16f, 0.17f), made = "I was a soldier. You made me this. Now I will make you kneel.", second = "The heart they gave me does not tire.", third = "I AM THE PONTIFEX!", kneels = "Then\u2026 I am yours. As the anointing demands." },
            Sister = new Anointed { id = "sister", name = "Sister of Hawthorne", arms = "weapon.scythe.sister", woman = true, light = new Color(0.20f, 0.86f, 1f), made = "I was a soldier. You made me a Sister of Hawthorne. Now kneel to what you made.", second = "The heart they gave me sings when you bleed.", third = "FOR THE GRAND IMPERARCH!", kneels = "Then\u2026 I am yours. As the anointing demands." };
    }
}
