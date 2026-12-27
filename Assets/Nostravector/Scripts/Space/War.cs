using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The War of Restoration, once Janira Prime is free: everything that is said in it outside of a film. Charon, Kizna, Alexia Erisconos and
    /// Thomas Hawthorne speak the browser game's words. Nox Imperia is from the first version of the game, where Hawthorne's own generals
    /// break away from him and stand with the player, the Federation, the Erisians and the Chompy; here Silas Brennan leads them, and his
    /// words are new. Lines without a recording are found by the name that is given for them. How it all goes is in SpaceWar.cs.
    /// </summary>
    public static class War
    {
        static Erisconos.Line L(string who, string recording, string text) => new Erisconos.Line { who = who, text = text, recording = "War/" + recording };
        static Crypt.Line S(string recording, string text) => new Crypt.Line { text = text, at = "War/" + recording };

        // ------------------------------------------------------------ Venus

        /// <summary>He takes off nothing, and least of all the helmet. Nobody has ever heard him say this much.</summary>
        public static readonly Crypt.Line[] Silas =
        {
            S("Silas_1", "That\u2019s close enough. You\u2019ve seen this helmet before. Antarctica, in the storm, talking to James Brown. I was sent there to find you."),
            S("Silas_2", "Nine years I stood at Hawthorne\u2019s right hand. I carried out every order. Janira Prime was the one I could not carry out twice."),
            S("Silas_3", "So I took the fleet over Venus, and every soldier who had stopped sleeping. We painted over his banners. He made it dark, so we took the night for a name. Nox Imperia.")
        };
        public static readonly (string say, Crypt.Line back)[] Doubts =
        {
            ("\u201cWhy should I trust you?\u201d", S("Silas_4", "You shouldn\u2019t. Watch my hands, not my mouth. That\u2019s what I did with him, and I started nine years too late.")),
            ("\u201cYou used James. You sent him after me.\u201d", S("Silas_5", "I told him to keep you warm, and close. I knew what for, and I slept well that night. I\u2019ll answer for it. But Hawthorne answers first.")),
            ("\u201cWhat do you want?\u201d", S("Silas_6", "Venus, and to be left alone on it. And I want to be there when Mercury falls. You have an army of friends. I have forty ships and nothing to lose."))
        };
        public static readonly Crypt.Line
            Found = S("Silas_7", "Contacts at the gate. His loyal ones. He has finally heard what we call ourselves. Well, wanderer. Now you can watch my hands."),
            Held = S("Silas_8", "They used to salute me. Venus holds, and you didn\u2019t have to stay for it. I\u2019ll remember that."),
            Pact = S("Silas_9", "Then it\u2019s settled. Nox Imperia stands with you, with the Federation, with the Erisians and with Hak\u2019s people, until Sol is free. My ships are yours. So am I.");
        /// <summary>For whoever comes back to him.</summary>
        public static readonly Crypt.Line[] Later =
        {
            S("Silas_10", "We fly without a flag code. You\u2019ll know us by the blue. The red ones are his."),
            S("Silas_11", "Some of mine still wake up at his hours. Old habits. We\u2019re working on it.")
        },
        After =
        {
            S("Silas_12", "It\u2019s quiet. I keep waiting for an order, and then I remember that I\u2019m the one who gives them.")
        };
        public const string Agrees = "\u201cThen fight beside us.\u201d", Wary = "\u201cBeside us. Not behind us, where I can\u2019t see you.\u201d";

        // ------------------------------------------------------------ Charon

        public static readonly Erisconos.Line[] Robots =
        {
            L("kizna", "Charon_1", "The alignment is done. The reactor can run without us now. And we heard Hak\u2019s call on every channel in Sol."),
            L("charon", "Charon_2", "A War of Restoration. Very grand. I\u2019ve packed. By which I mean I\u2019ve picked up a very large rock. It\u2019s coming with us."),
            L("kizna", "Charon_3", "Hawthorne is dug in on Mercury, and Alexia holds Eris with his soldiers. You can\u2019t break two sieges on your own."),
            L("charon", "Charon_4", "Which is where we come in. I lift things. Kizna keeps people alive. Between us we are very nearly an army."),
            L("kizna", "Charon_5", "We\u2019re with you, wanderer. Point us at Mercury and Eris.")
        };
        public static readonly Erisconos.Line
            Aboard = L("charon", "Charon_6", "Excellent. Kizna, bring the rock."),
            Later_ = L("kizna", "Charon_7", "We\u2019ll be right here. Don\u2019t take too long. Charon gets restless.");

        // ------------------------------------------------------------ Eris

        public static readonly Crypt.Line[] Alexia =
        {
            S("Alexia_1", "So the Wanderer finally comes to Eris. Tell me, did Vishara send you to reclaim her throne, or merely to remind me how dearly everyone loves her?"),
            S("Alexia_2", "For a billion years, this court spoke her name as though it were another word for destiny. I was expected to stand beside her, smile, and call that a life."),
            S("Alexia_3", "Hawthorne offered me something my own family never would: authority without asking my sister for permission. I knew exactly what his offer would cost."),
            S("Alexia_4", "Do not mistake our alliance for devotion. Thomas needed my worlds, and I needed his fleets. Neither of us came to the table looking for a friend."),
            S("Alexia_5", "You liberated Janira Prime, and now you imagine every occupied world is waiting to fall at your feet. Eris is not another victory you can collect on your way to Mercury."),
            S("Alexia_6", "Vishara calls me a traitor because it is easier than admitting I made a choice she could not control. She would rather lose a sister than share a throne."),
            S("Alexia_7", "And Nyrexia? Another name for you to hold over me. Whatever road she chose, she was never going to live her life beneath this court\u2019s expectations. Why was I supposed to?"),
            S("Alexia_8", "Hawthorne is cornered. His generals know it. His soldiers know it. But if you think that makes me harmless, come closer and discover what I can still take from you."),
            S("Alexia_9", "No more speeches about rightful rulers. No more promises that everything will be forgiven if I kneel. If you want to reach Mercury, you will have to get past me first!")
        };
        public static readonly Crypt.Line
            AlexiaBegins = S("Alexia_11", "Come, then. Let us see what my sister\u2019s champion is worth."),
            AlexiaSecond = S("Alexia_12", "I will not kneel. Not to her, and not to you!"),
            AlexiaThird = S("Alexia_13", "This is MY throne!"),
            AlexiaBeaten = S("Alexia_10", "Enough. Take the throne back to Vishara. Put me in a cell if it makes your victory feel cleaner. But when you face Hawthorne, remember this: desperate rulers do not surrender their power quietly."),
            AlexiaWaits = S("Alexia_14", "Run back to my sister, then. Tell her I am waiting."),
            Vishara = S("Vishara_1", "Alexia! Put down the sword, sister. This ends now."),
            AlexiaAnswers = S("Alexia_15", "You came yourself? Then I will take the throne from your hands, not hers!");

        // ------------------------------------------------------------ Mercury

        public static readonly Crypt.Line
            Comes = S("Hawthorne_1", "So the wanderer comes to Mercury. Hak\u2019s little crusade. Darius and Vishara playing at rebellion. You are all very brave."),
            Orion = S("Hawthorne_2", "Orion Mascar sends his regards. He wanted to be here himself. I told him he would get his turn."),
            Ashes = S("Hawthorne_3", "I built Terra Imperia out of the ashes of a world war. I will not watch it fall to a stranger in a borrowed ship."),
            Finish = S("Hawthorne_4", "Come, then. Let us finish what we started on the Cygnus."),
            Traitor = S("Hawthorne_10", "And you brought me Silas. My right hand. I will have that helmet mounted over my chair, with whatever is left in it."),
            SilasSays = S("Silas_13", "You taught me to finish a job, sir. This is me finishing it."),
            HawthorneBegins = S("Hawthorne_5", "No bridge this time. No ship. Just you and me, and the sun."),
            HawthorneSecond = S("Hawthorne_6", "I survived the Third World War. I will survive you. PRAETORIAN!"),
            HawthorneThird = S("Hawthorne_7", "TERRA IMPERIA IS ETERNAL!"),
            HawthorneBeaten = S("Hawthorne_8", "Not here\u2026 not like this\u2026 There are older powers than mine, wanderer. You will meet them."),
            HawthorneWaits = S("Hawthorne_9", "Take your time. Sol is not going anywhere. It is mine.");

        /// <summary>Hak Chompjak, over every channel, when it is won.</summary>
        public const string Won = "The empires stand again, and Terra Imperia is broken. Rest while you can, wanderer.";

        /// <summary>What there is no recording of. Whoever records them puts them into Resources/War by these names.</summary>
        public static readonly string[] Unheard = { "Silas_1", "Silas_2", "Silas_3", "Silas_4", "Silas_5", "Silas_6", "Silas_7", "Silas_8", "Silas_9", "Silas_10", "Silas_11", "Silas_12", "Silas_13", "Alexia_11", "Alexia_12", "Alexia_13", "Alexia_14", "Alexia_15",
            "Vishara_1", "Hawthorne_1", "Hawthorne_2", "Hawthorne_3", "Hawthorne_4", "Hawthorne_5", "Hawthorne_6", "Hawthorne_7", "Hawthorne_8", "Hawthorne_9", "Hawthorne_10" };
    }
}
