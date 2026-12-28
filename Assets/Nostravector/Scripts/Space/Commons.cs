using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The House of Commons in New London, once Darius Ancin has it to himself: what it looks like, how large it is, and all that is said in there.
    /// It is the room of the trial (NightmareTrial.cs) without the Table and the front benches, and for the game a floor like those of Cavern.cs.
    /// He sits in the Speaker's chair at +z, and the doors are at -z. The fight is in SpaceCommons.cs.
    /// </summary>
    public static class Commons
    {
        public const int Floor = Siege.Floor + 20;
        public const string Name = "The House of Commons", Place = "New London, Earth";

        /// <summary>He is that strong, whoever comes; and so are his soldiers, as many times as those on the first floor of the mountain.</summary>
        public const int Level = 35;
        public const float Tough = 1.95f, Fierce = 1.45f;

        /// <summary>Rows of benches that are left on either side, and how far they have been moved out.</summary>
        public const int Rows = 3;
        public const float Wider = 4.6f;
        /// <summary>The floor: half its width, and from the doors to the steps of the chair. Behind the doors is a lobby, as wide as they are.</summary>
        public const float Half = 7.4f, Near = 41f, Far = 69.4f, Lobby = 36.6f, Way = 1.55f, High = 12.2f;
        /// <summary>In the chair, before its steps, and where the light of the lobby begins.</summary>
        public static readonly Vector3 Chair = new Vector3(0f, 0.62f, 73.15f), Steps = new Vector3(0f, 0f, 68.4f), Doors = new Vector3(0f, 0f, 41.6f);

        static Color C(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
        public static readonly Olympus.Storey Look = new Olympus.Storey
        {
            name = Name, warden = "Darius Ancin", rock = C(0x4C3A2B), floor = C(0x33453B), vein = C(0x5CDCFF), lamp = C(0xFFD9A0), dark = C(0x17110C), growth = C(0x24513C),
            gloss = 0.05f, light = 0.9f, lives = System.Array.Empty<string>()
        };
        /// <summary>What light is left where no lamp reaches, and the light that falls through the windows, with where it comes from.</summary>
        public static readonly Vector3 Rest = new Vector3(0.62f, 0.55f, 0.47f), From = new Vector3(48f, 28f, 0f);
        public static readonly Color Light = new Color(1f, 0.92f, 0.80f);

        /// <summary>The nearest place in there where somebody that wide has room. The lobby is a part of it as long as the doors stand open.</summary>
        public static Vector3 Inside(Vector3 p, float wide, bool open)
        {
            if (open && p.z < Near + wide && Mathf.Abs(p.x) < (p.z < Near - 0.35f ? Way + 0.6f : Way - wide + 0.3f)) return new Vector3(Mathf.Clamp(p.x, wide - Way, Way - wide), 0f, Mathf.Max(p.z, Lobby + wide));
            return new Vector3(Mathf.Clamp(p.x, wide - Half, Half - wide), 0f, Mathf.Clamp(p.z, Near + wide, Far - wide));
        }

        // ------------------------------------------------------------ what is said

        /// <summary>Text until there is a recording: Resources/Commons/Ancin_1 and so on.</summary>
        static Crypt.Line A(int n, string text) => new Crypt.Line { text = text, at = "Commons/Ancin_" + n };

        public static readonly Crypt.Line[] Comes =
        {
            A(1, "There it is. The corpse that would not stay in the ground. Shut the door. You are letting the smell in."),
            A(2, "Listen to that. Six hundred and fifty seats, and not a whimper. I emptied every one of them myself. Some of them wept. Some of them begged. I do miss the begging."),
            A(3, "Dictator. That is what they call me out there, when they think I cannot hear it. And do you know what? They are right. I am a dictator. And I enjoyed it. Every last minute of it."),
            A(4, "I left you to die in that pod. I gave your eulogy from this chair, with real tears down my face, and then I went home and laughed until I was sick. I enjoyed that most of all.")
        };
        /// <summary>
        /// What he shouts while he fights: the first two first, and the others in any order. Those two, the Catharsis, Hak and Silas are the user's.
        /// </summary>
        public static readonly Crypt.Line[] Gloats =
        {
            A(14, "Carax will be mine! Not the Catharsis! Not the Grek! MINE!"),
            A(20, "I plan to make a Terran Empire! An empire of Earth! From Earth to Malana, to Aridaxx, to Karribassa, to Archiostal!"),
            A(15, "You came back from the dead, and you brought the Catharsis with you, just to kill me! I am FLATTERED!"),
            A(16, "Did Hak send you to overthrow me? Did Silas? HA! Neither of them could overthrow a chair!"),
            A(17, "The children out there sing my name before they are allowed to eat! And I picked the tune!"),
            A(18, "Go on, bleed on my carpet! I will make your friends lick it clean!"),
            A(19, "I buried you once, and they thanked me for it! I will bury you again, and sell them the tickets!")
        };
        /// <summary>What Orion Mascar has to say to him after those two, for whoever spared his son and still has him along. The words are the user's.</summary>
        public static readonly Crypt.Line Orion = new Crypt.Line { text = "I used to drag strangers out of burning wrecks. I used to believe everyone deserved another chance. I should have left them there. Perhaps then I would have learned what you are sooner.", at = "Commons/Orion_1" };
        /// <summary>
        /// Lord Zark, who does not show himself: a voice out of the dark, and "????" is all that stands above it. The user's plot: the man they have
        /// beaten was nothing more than a fake, and the true Darius Ancin is held captive in Ulmira I, where they have to go for the weapon.
        /// </summary>
        public const string Nobody = "????";
        static Crypt.Line Z(int n, string text) => new Crypt.Line { text = text, at = "Commons/Zark_" + n };
        public static readonly Crypt.Line
            Enough = Z(1, "Enough."),
            Lent = Z(2, "I gave you a face, a chair and a flag. You were to keep them warm for me. And now you want Carax for yourself."),
            Made = Z(3, "You are nothing. I made you out of the dark, on a quiet afternoon, and I put his face on you."),
            Put = Z(4, "You remember what I put there.");
        public static readonly Crypt.Line[] Tells =
        {
            Z(5, "That was never Darius Ancin, wanderer. You have been fighting a mask."),
            Z(6, "The real one is alive. He sits in a cell in Ulmira I, and he has been calling your name for two years."),
            Z(7, "You will come to Ulmira in any case, for the weapon. Now you have two reasons to hurry."),
            Z(8, "I will leave a door open for you.")
        };
        /// <summary>To the two who opened the way in for them, if they have come along, and what they say to that.</summary>
        public static readonly Crypt.Line
            ToTigris = A(5, "Tigris. So you are the rat that has been tearing pages out of my file. I will have that tongue in a jar by morning."),
            Tigris = new Crypt.Line { text = "I didn\u2019t take them. I read them out loud.", at = "Commons/Tigris_1" },
            ToSilas = A(6, "Silas Brennan. Hawthorne\u2019s old lapdog. You licked every boot he owned, and you swore an oath, to a flag like the one behind me."),
            Silas = new Crypt.Line { text = "I did. Then I saw who was holding it.", at = "Commons/Silas_1" },
            Asks = A(7, "I am going to break you in here, slowly, where nobody can hear it. And then I will have you stuffed, and sit you in one of those seats, so that somebody applauds when I speak."),
            Waits = A(8, "Run along, then. Kiss whoever it is you love. I will have them all dragged in here by the hair before the week is out."),
            Again = A(9, "You again? I have only just scraped you off my boot."),
            // The words that he opened the trial with
            Begins = new Crypt.Line { text = "Order. Order! This House is in session.", at = "Nightmare/Trial_1" },
            Calls = A(10, "Did you think that a dictator fights fair? Guards! Drag this filth out of my House!"),
            Second = A(11, "There is no law! There is no vote! There is ME! I am your dictator, and you will crawl! Guards! Again!"),
            Third = A(12, "Kill them! Kill them all! I do not care how many of you I have to bury for it! GUARDS!"),
            // To the voice that has no name yet, once he is on his knee
            Begs = A(21, "My lord! No, please! I did all of it for you! I am Darius Ancin! I am the President! I\u2026"),
            Denies = A(22, "That is a lie! I remember it! I remember the rubble! I remember my mother! I\u2026"),
            Beaten = A(13, "\u2026You want me to say that I am sorry? I enjoyed it. All of it. They kissed the boot, every last one of them, and they will be on their knees for the next one before my blood is dry.");
    }
}
