using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Somebody in Ad-Nostra whom everybody there knows: the wardens at the gate, the shopkeeper, the clerk at the harbour office. They stand
    /// at the same spot, or walk the same stretch, every day. Who they are and what they say is from the browser game. Once Nico's husband is
    /// missing each of them has something to say about him, and three of them have seen him (<see cref="Escape.Witnesses"/>).
    /// </summary>
    public class Local
    {
        public const string Clerk = "HARBOUR CLERK";

        public string name;
        /// <summary>For the name tag.</summary>
        public string role;
        public Species species = Species.Human;
        public bool she;
        /// <summary>Where they are, in the browser's numbers, and how far they stray from it.</summary>
        public Vector2 at;
        public float roam = 1.2f;
        /// <summary>One of the Federation's, in blue and gold.</summary>
        public bool guard;
        /// <summary>One of Terra Imperia's, in black and cyan.</summary>
        public bool imperial;
        public int skin, hair, armour, trim, outfit = -1, face = -1, style = -1;
        public string[] lines;
        /// <summary>The figure of the Nostrapedia they are, for those who have a body of their own.</summary>
        public string person;
        /// <summary>About Daniel Brown. It can depend on what the wanderer is.</summary>
        public Func<Species, string> husband;

        /// <summary>They have to be there however many people are about, because the story needs them.</summary>
        public bool Needed => name == Clerk || Array.IndexOf(Escape.Witnesses, name) >= 0;

        static Func<Species, string> Always(string line) => _ => line;

        public static readonly Color Blue = Mason.Hex(0x27426E), Gold = Mason.Hex(0xC9A24A);

        public const string Irie = "MC IRIE";

        public static readonly Local[] AdNostra =
        {
            // Outside The Salt Lantern once the fight is over, until he comes along (FrontierLife.cs).
            new Local
            {
                name = Irie, role = "the hype man of The Salt Lantern", person = "Irie", at = new Vector2(-93.4f, 5.4f), roam = 1.6f,
                lines = new[] { "Wha gwan! Devon Clarke mi name, but everybody call mi Big D. When di mic inna mi hand, a MC Irie dat.", "Yuh and di old man mash up mi dance floor. Best night The Salt Lantern ever have!" },
                husband = Always("Daniel Brown? Try inside.")
            },
            new Local
            {
                name = "GATE WARDEN", role = "a warden of the gate", at = Nostravector.AdNostra.GateSouth, guard = true,
                lines = new[] { "Welcome to Ad-Nostra. Keep your weapons holstered and your temper cool, and we\u2019ll get along fine.", "You\u2019re the one Orion\u2019s been looking after. His cousin from the coast, he says. Funny. You don\u2019t look like anybody\u2019s cousin." },
                husband = Always("Daniel Brown? Nico\u2019s man, the farmer from out east? He came through this gate yesterday morning with his cart. I didn\u2019t see him go back out.")
            },
            new Local
            {
                name = "HFOS SENTRY", role = "a Federation sentry", at = Nostravector.AdNostra.GateNorth, guard = true,
                lines = new[] { "Federation checkpoint. Nobody asks for papers in Ad-Nostra, but we notice trouble." },
                husband = Always("If a man goes missing on this coast, the harbour office hears about it before we do. Start there.")
            },
            new Local
            {
                name = "HFOS PATROL", role = "a Federation patrol", at = new Vector2(-62f, 0f), roam = 9f, guard = true,
                lines = new[] { "The Federation keeps the peace on this coast. Thirty years since the war, and somebody still has to." },
                husband = Always("A missing farmer? Report it at the harbour office. They keep the logs. We keep the peace.")
            },
            new Local
            {
                name = "TERRA IMPERIA SERGEANT", role = "a sergeant of Terra Imperia", she = true, at = new Vector2(-84f, 6f), roam = 5f, imperial = true,
                lines = new[] { "Terra Imperia. The general\u2019s own. The ones in blue direct the traffic, and we finish things.", "Keep walking. You\u2019re not on my list. Yet." },
                husband = Always("A farmer? I don\u2019t look for farmers. Ask the ones in blue, they\u2019ve got time for it.")
            },
            new Local
            {
                name = "SHOPKEEPER", role = "a shopkeeper", at = Nostravector.AdNostra.Store, skin = 4, hair = 1, armour = 7, trim = 6, outfit = 7, face = 0, style = 4,
                lines = new[] { "General supplies. Rope, lamp oil, seed, ration packs. If it isn\u2019t here, it\u2019s on the next boat. Probably." },
                husband = Always("Daniel Brown? He was in yesterday. Seed, lamp oil and a tin of formula. Said his wife was due any day now. He paid, and that\u2019s the last I saw of him.")
            },
            new Local
            {
                name = "CANTINA OWNER", role = "the owner of The Salt Lantern", at = Nostravector.AdNostra.Cantina, skin = 2, hair = 2, armour = 5, trim = 1, outfit = 7, face = 6, style = 3,
                lines = new[] { "The Salt Lantern opens at sundown. Strong coffee by day, stronger things by night. No fighting inside." },
                husband = Always("I pour the drinks, friend. I don\u2019t keep track of who drinks them.")
            },
            new Local
            {
                name = Clerk, role = "the harbour clerk", at = Nostravector.AdNostra.Office, skin = 5, hair = 1, armour = 1, trim = 2, outfit = 7, face = 0, style = 0,
                lines = new[] { "Harbour office. Every boat in and out of Ad-Nostra is written in this book. If it isn\u2019t in the book, it didn\u2019t happen." },
                husband = Always("Yesterday was busy. Three boats in, two out. If your farmer went aboard one of them, he\u2019ll be in the book. I\u2019ll have to look.")
            },
            new Local
            {
                name = "STALL KEEPER", role = "a stall keeper", at = Nostravector.AdNostra.Stall, roam = 0.5f, skin = 3, hair = 1, armour = 4, trim = 6, outfit = 6, face = 7, style = 2,
                lines = new[] { "Mangoes, cassava, dried fish! Fresh from the farms east of town!" },
                husband = Always("The farmers from the east road always stop at my stall. Not him, not yesterday. He looked like a man in a hurry.")
            },
            new Local
            {
                name = "OLD MAN", role = "an old man", at = new Vector2(-116f, 6f), roam = 5f, skin = 4, hair = 7, armour = 7, trim = 1, outfit = 4, face = 5, style = 5,
                lines = new[] { "When I was a boy this town had another name. The people who rebuilt it after the war called it Ad-Nostra, and nobody\u2019s called it anything else since." },
                husband = Always("Daniel Brown? Nico\u2019s husband? Good lad. Always says hello. I saw him pushing that cart of his down the main street toward the harbour yesterday.")
            },
            new Local
            {
                name = "WATER SELLER", role = "a water seller", at = new Vector2(-84f, 1f), roam = 6f, skin = 2, hair = 3, armour = 4, trim = 1, outfit = 7, face = 7, style = 1,
                lines = new[] { "Clean water! Filtered this morning! Cheaper than the stuff they sell at the harbour, and twice as clean!" },
                husband = Always("Sorry, friend. I don\u2019t watch faces, only cups.")
            },
            new Local
            {
                name = "PORTER", role = "a porter", at = new Vector2(-150f, 0f), roam = 9f, skin = 5, hair = 1, armour = 6, trim = 8, outfit = 6, face = 0, style = 6,
                lines = new[] { "Out of the way, out of the way! These crates won\u2019t carry themselves. Well, they would, if somebody ever fixed the cargo drone." },
                husband = Always("Haven\u2019t seen him. Ask at the harbour office. They write down everybody who loads a boat.")
            },
            new Local
            {
                name = "DOCKWORKER", role = "a dockworker", at = new Vector2(-190f, 11f), roam = 7f, skin = 3, hair = 1, armour = 3, trim = 8, outfit = 7, face = 2, style = 4,
                lines = new[] { "Mind the quay. The supply boats from up the coast don\u2019t wait for anyone, and neither does the foreman." },
                husband = Always("A farmer after supplies? Then he\u2019d have come down here when the boats unloaded yesterday. Half the town did.")
            },
            new Local
            {
                name = "FISHERWOMAN", role = "a fisherwoman", at = new Vector2(-193f, -12f), roam = 4f, she = true, skin = 1, hair = 3, armour = 6, trim = 1, outfit = 1, face = 2, style = 4,
                lines = new[] { "Thirty years since the war and the fish still haven\u2019t forgiven us. You have to go out past the reef now to catch anything worth selling." },
                husband = Always("I\u2019ve been out on the water since before dawn. Ask on the main street. Somebody always sees something.")
            },
            new Local
            {
                name = "ERISIAN BODYGUARD", role = "a bodyguard", species = Species.Erisian, at = new Vector2(-109f, -4f), roam = 3f,
                lines = new[] { "I guard a human noble who is, at this moment, haggling over the price of a carpet. It has been three hours. Erisian patience is long. It is not endless." },
                husband = Always("I watch faces for a living. Yesterday there were many. None of them were looking for trouble, and trouble is what I watch for.")
            },
            new Local
            {
                name = "GREK PILGRIM", role = "a pilgrim", species = Species.Grek, at = new Vector2(-138f, -1f), roam = 7f,
                lines = new[] { "Archamus teaches that every harbour is a doorway. I have come a long way from Archiostal to see which doors your world keeps open." },
                husband = who => who == Species.Human ? "Forgive me. I am new here, and to me, all of you humans look as though you are in a hurry."
                    : who == Species.Grek ? "Forgive me, kin of Archiostal. I am new here, and to me, every human in this town looks as though they are in a hurry."
                    : "Forgive me. I am new here, and to me, everyone in this town looks as though they are in a hurry."
            },
            new Local
            {
                name = "CHOMPY SPICE SELLER", role = "a spice seller", species = Species.Chompy, at = new Vector2(-126f, -5f), roam = 3f,
                lines = new[] { "Three hundred years I have lived. I remember when the Empire was whole. Now I sell spices in a human market. Emperor Hak Chompjak the Fifth would laugh at me." },
                husband = Always("Humans come and go from this market like the tide. Try the harbour. Everything in this town ends up at the harbour sooner or later.")
            }
        };

        /// <summary>The body everybody here has in this world. The same person every day.</summary>
        public Stranger Person(SpeciesCatalog catalog)
        {
            var look = new WandererLook
            {
                callsign = name, species = species, gender = she ? Gender.Female : Gender.Male, skin = skin, hair = hair, armour = armour, trim = trim,
                outfit = Mathf.Max(outfit, 0), face = Mathf.Max(face, 0), hairStyle = Mathf.Max(style, 0), beard = true
            };
            if ((guard || imperial) && catalog != null) look = catalog.Soldier(name, guard ? SpeciesCatalog.Federation : SpeciesCatalog.Imperia, name.EndsWith("PATROL", StringComparison.Ordinal), look.gender);
            if (!string.IsNullOrEmpty(person) && catalog != null && catalog.Person(person) != null) look.person = person;
            return new Stranger { id = "local." + name, look = look, alignment = Alignment.Neutral, trade = role, local = this };
        }
    }
}
