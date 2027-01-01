using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The good ending as a villain lives it, as in the browser game: whoever wants the throne of Carax kills the leaders of the galaxy in the dark, and the last one standing is the one of
    /// their own people, who has to be beaten twice. Who that is, and everything they say in both fights. Written by Tools/Films/crown.py; the films are EndingDark and EndingRises.
    /// </summary>
    public static class Crown
    {
        public class Leader
        {
            public string key, id, person, name, her, arms, reply, became, title, two, three, primes, cracks;
            public Species species, own;
            public float size;
            public Color light, glow;
            public Crypt.Line last, begins, second, third, stage2, stage3, enrage, ult, exposed, down, falls;
            public Crypt.Line[] taunts, taunts2;
        }

        /// <summary>The one of their own people. Whoever has none among them faces Hak Chompjak.</summary>
        public static Leader Of(Species species) => System.Array.Find(All, l => l.own == species) ?? All[0];
        public static Leader Get(string key) => System.Array.Find(All, l => l.key == key) ?? All[0];

        static Crypt.Line L(string at, string text) => new Crypt.Line { at = at, text = text };
        static Color C(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

        public static readonly Leader[] All =
        {
            new Leader
            {
                key = "hak", id = "hak", person = "HakChompjak", species = Species.Chompy, own = Species.Chompy, name = "Hak Chompjak V", her = "his", arms = "weapon.sword.ruby", size = 1.25f,
                light = C(0xFF2010), glow = C(0xFFC85A),
                last = L("Crown/Dark_17", "Come on, then. I\u2019m the last one standing on this floor, and I won\u2019t go down on my knees like he did."),
                reply = "\u201cYou of ALL PEOPLE should keep your mouth shut, SEVIRRUS.\u201d",
                begins = L("Crown/Hak_4", "Sevirrus. Yes. I was him. I killed my own father, and I spent fifty years learning what that costs. You learned nothing in one night."),
                second = L("Crown/Hak_1", "Is that all? Zark hit harder, and Zark is dead."), third = L("Crown/Hak_2", "For Aridaxx! For every one of them!"),
                taunts = new[] { L("Crown/Hak_5", "I spent twenty-six years in a cell for what I did. You won\u2019t live long enough to see one."), L("Crown/Hak_6", "Every one of them would have died for you. You didn\u2019t even let them."), L("Crown/Hak_7", "Archamus saw something in you. I\u2019ll cut out whatever it was and bury it with him."), L("Crown/Hak_8", "You fight like Zark taught you. He taught me too. It took me fifty years to unlearn it."), L("Crown/Hak_9", "My father begged me, at the end. I still hear him. If you live, you\u2019ll hear all of them. Every night."), L("Crown/Hak_10", "Vishara sang their names all the way here. Now someone will have to sing hers."), L("Crown/Hak_11", "Stay down! Stay down, you sick animal!"), L("Crown/Hak_12", "Aridaxx will know what you did tonight. Every world will know.") },
                became = "Hak Chompjak, Prince of Zark", title = "PRINCE OF ZARK", two = "ZARK\u2019S DARK", three = "LIGHT AND DARK", primes = "TWIN PRIMES", cracks = "THE CROWN CRACKS",
                stage2 = L("Crown/Prince_9", "Do you feel it? Zark\u2019s dark, every drop of it, crawling under my skin. He never trusted me with this much. He was right to be afraid."), stage3 = L("Crown/Prince_10", "Now the light. Archamus wanted it to heal. I\u2019m going to use it to peel you, slowly, layer by layer, until there is nothing left to burn."), enrage = L("Crown/Prince_11", "If I fall, I drag the dark down with me. And you, wanderer, you go first. EVERYONE. KNEELS."), ult = L("Crown/Prince_12", "Twin Primes. Light and dark. Choose which one strips the flesh from your bones."), exposed = L("Crown/Prince_13", "No\u2026 the crown\u2026 it\u2019s cracking\u2026 not yet. NOT YET. I AM NOT FINISHED WITH YOU."), down = L("Crown/Prince_14", "Down already? Damix lasted longer. He begged the whole time. I let him. I want to hear you beg."), falls = L("Crown/Prince_15", "Light\u2026 and dark\u2026 and neither was enough. Go on, then. Sit on your throne of corpses. They\u2019ll whisper to you every night, the way mine still whisper to me."),
                taunts2 = new[] { L("Crown/Prince_16", "How I\u2019m treating you now is how I mercilessly killed that son of a bitch, Hawthorne. I ran him through and watched the light leave his eyes. Yours are next."), L("Crown/Prince_17", "Archamus\u2019s light in one hand. Zark\u2019s dark in the other. And you, wanderer, squirming between my fingers."), L("Crown/Prince_18", "Everyone kneels. Some of them just need help. Let me help you. Let me break your legs."), L("Crown/Prince_19", "I knelt for three hundred years. Do you know how much hate a man stores up, kneeling that long? You\u2019re about to find out."), L("Crown/Prince_20", "Look at them all, lying so still. You did that. It was sloppy. Let me show you how it\u2019s done."), L("Crown/Prince_21", "Vishara. Darius. Archamus. I carry their ghosts now, and every one of them is screaming for your throat."), L("Crown/Prince_22", "Stay awake. Don\u2019t you dare pass out. I want you to feel every second of this."), L("Crown/Prince_23", "Zark is laughing inside my head. Can you hear him? He\u2019s laughing at you. Soon I\u2019ll be laughing too."), L("Crown/Prince_24", "You made me bleed? I butchered my own cousin in front of my father, and I smiled while I did it. Smile for me, wanderer."), L("Crown/Prince_25", "The glasses were never for my eyes. They were so no one would see the thing behind them. Look closely now. It\u2019s been waiting for you."), L("Crown/Prince_26", "You wanted the galaxy? Here it comes. All of it. Every world, every corpse, every scream, crushing down on top of you.") }
            },
            new Leader
            {
                key = "dar", id = "darius", person = "DariusAncin", species = Species.Human, own = Species.Human, name = "Darius Ancin", her = "his", arms = "weapon.sword.service", size = 1.18f,
                light = C(0x4AA8FF), glow = C(0xE8F2FF),
                last = L("Crown/Ancin_6", "I made you, wanderer. I left you in the ice, and the ice gave me back THIS. So I\u2019ll be the one to finish it."),
                reply = "\u201cYou put me on the ice, ANCIN. Don\u2019t act surprised by what walked off it.\u201d",
                begins = L("Crown/Ancin_7", "Surprised? No. I knew exactly what I was making. I just thought I\u2019d be the one holding the leash."),
                second = L("Crown/Ancin_8", "Federation! To me! \u2026There\u2019s no one left to come, is there."), third = L("Crown/Ancin_9", "FOR EARTH! FOR EVERY ONE OF THEM!"),
                taunts = new[] { L("Crown/Ancin_10", "The Exploration Division had one name on its list. Yours. I signed it myself."), L("Crown/Ancin_11", "I sent you to the bottom of the world because I thought nothing down there could break you. I never once asked what you would break."), L("Crown/Ancin_12", "Hawthorne wanted you. Terra Imperia wanted you. So I hid you in the one place nobody ever looks."), L("Crown/Ancin_13", "I put my name to yours in front of the whole Federation. I\u2019m taking it back."), L("Crown/Ancin_14", "You were meant to be humanity\u2019s answer. You\u2019re just another war we\u2019ll spend thirty years rebuilding from."), L("Crown/Ancin_15", "Vishara trusted you because I did. I killed her the day I signed your orders."), L("Crown/Ancin_16", "Stay down! That is an ORDER!"), L("Crown/Ancin_17", "Earth will hear about tonight. I\u2019ll crawl there and tell them myself if I have to.") },
                became = "Darius Ancin, the Architect", title = "THE ARCHITECT", two = "THE PLAN", three = "THE CROWN JEWEL", primes = "CHECKMATE", cracks = "HIS GUARD DROPS",
                stage2 = L("Crown/Ancin_28", "Look at all those empty thrones. I drew the plans for this room thirty years ago. You just did the building."), stage3 = L("Crown/Ancin_29", "Do you know what a crown jewel is, wanderer? The one stone you never let anyone else touch. Carax is mine. You are the dust on it."), enrage = L("Crown/Ancin_32", "I have buried better weapons than you. I\u2019ll bury you under this Bastion and plant the Federation flag on top."), ult = L("Crown/Ancin_30", "Checkmate. You never even saw the board."), exposed = L("Crown/Ancin_31", "No. No, this is not how it ends. I WROTE how it ends!"), down = L("Crown/Ancin_33", "There. On your knees, where I always kept you. You just never noticed."), falls = L("Crown/Ancin_34", "Carax\u2026 was supposed to be\u2026 mine\u2026 I planned\u2026 everything\u2026"),
                taunts2 = new[] { L("Crown/Ancin_35", "I don\u2019t regret the ice. I don\u2019t regret the trial. I don\u2019t regret one of them. Regret is for people who lose."), L("Crown/Ancin_36", "You thought you were choosing. Every door you ever walked through, I left open."), L("Crown/Ancin_37", "Hawthorne thought he was using you. Zark thought he was using you. They were both working for me, and so were you."), L("Crown/Ancin_38", "The trial was theatre. I needed you to hate me just enough that you\u2019d never look any closer."), L("Crown/Ancin_39", "Thirty years after the war, Earth had nothing. Now it has the heart of the galaxy. You\u2019re welcome."), L("Crown/Ancin_40", "Vishara trusted me with her life. Hak trusted me with his worlds. Trust is just a door someone forgot to lock."), L("Crown/Ancin_41", "Keep swinging. Every blow you land goes in the report about the monster I put down."), L("Crown/Ancin_42", "They\u2019ll build a statue of me on Carax. You\u2019ll be the footnote underneath it.") }
            },
            new Leader
            {
                key = "arch", id = "archamus", person = "Archamus", species = Species.Grek, own = Species.Oilkoumene, name = "Archamus", her = "his", arms = "weapon.sword.gold", size = 1.16f,
                light = C(0xFF2010), glow = C(0xFFC85A),
                last = L("Crown/Archamus_3", "I will not ask you to kneel. I have asked enough of you. Come, child of Cyrannus. Let the light finish what it should have finished on the ice."),
                reply = "\u201cYour light, ARCHAMUS? Look around you. It\u2019s already gone out.\u201d",
                begins = L("Crown/Archamus_4", "I have heard prayers from every world in this galaxy. Not one of them ever asked me to stop someone like you. They never imagined they would need to."),
                second = L("Crown/Archamus_5", "You fight like his sons. You even wear their faces."), third = L("Crown/Archamus_6", "I AM THE PRIME GOOD. I DO NOT GO OUT."),
                taunts = new[] { L("Crown/Archamus_7", "Zark called you his heir. Do not let him be right about one more thing."), L("Crown/Archamus_8", "Vishara sang for you. Am-Grek prayed for you. Hak trusted you. I see all of them on your blade.") },
                became = "Archamus, unmasked, god of balance", title = "GOD OF BALANCE", two = "HIS BROTHER\u2019S DARK", three = "BALANCE", primes = "THE SCALES", cracks = "THE SCALES TIP",
                stage2 = L("Crown/Archamus_14", "My brother\u2019s dark. I had forgotten how warm it is."), stage3 = L("Crown/Archamus_15", "Light in one hand, dark in the other. The scales are level. Now let us see what you weigh."), enrage = L("Crown/Archamus_17", "There is no good. There is no evil. There is only what is left standing, and it will not be you."), ult = L("Crown/Archamus_16", "The scales. Stand on either side, and they will tip against you."), exposed = default, down = default, falls = L("Crown/Archamus_18", "The light\u2026 does not\u2026 go out\u2026 It only\u2026 changes hands\u2026"),
                taunts2 = new[] { L("Crown/Archamus_19", "I wore the hood so the Grek would never see this face. Look well. You are the last who ever will."), L("Crown/Archamus_20", "Zark is laughing in my chest. For the first time since the dawn, I am laughing with him."), L("Crown/Archamus_21", "Kneel, or do not. The balance does not care.") }
            },
            new Leader
            {
                key = "tim", id = "timpur", person = "TimpurIV", species = Species.Taredesiban, own = Species.Taredesiban, name = "Timpur IV", her = "his", arms = "weapon.spear.lunar", size = 1.17f,
                light = C(0x59E7E1), glow = C(0xFFC85A),
                last = L("Crown/Timpur_3", "The Republic will vote on many things after tonight. Your name will not be one of them. Come, then. Let us see which of us the edge of the galaxy remembers."),
                reply = "\u201cYou answer to a senate, TIMPUR. Who do you think they\u2019ll answer to tomorrow?\u201d",
                begins = L("Crown/Timpur_4", "To no one. There will be no senate tomorrow if you leave this room. So you will not leave it."),
                second = L("Crown/Timpur_5", "Taredesiba I was thrown on his back too. Then the light came."), third = L("Crown/Timpur_6", "FOR THE REPUBLIC! FOR TAREDESIBA!"),
                taunts = new[] { L("Crown/Timpur_7", "I told you never to let anyone pull your strings. I never thought you would cut everyone else\u2019s."), L("Crown/Timpur_8", "Twelve billion years of kings, and not one of them ever had to fight one of their own.") },
                became = "Timpur IV, Light of the Edge", title = "LIGHT OF THE EDGE", two = "THE LIGHT ANSWERS", three = "THE EDGE OF THE DARK", primes = "TAREDESIBA\u2019S LIGHT", cracks = "THE CROWN CRACKS",
                stage2 = L("Crown/Timpur_14", "It burns. Oh, it burns! Good. The Confederation taught us the light is paid for in blood, and I have bled so beautifully tonight."), stage3 = L("Crown/Timpur_15", "Cut me again. Every wound is a verse of the purge, and I have so many verses left to sing."), enrage = L("Crown/Timpur_17", "MORE! Bleed me and I will bleed you! For the Confederation! For the purge! For every heretic still breathing!"), ult = L("Crown/Timpur_16", "Taredesiba\u2019s light! Kneel in it and burn, heretic! The purge has come back to Timpur!"), exposed = default, down = default, falls = L("Crown/Timpur_18", "Yes\u2026 yes\u2026 this is the purge\u2026 I was the last heretic all along\u2026 bless the blade\u2026 he answered\u2026"),
                taunts2 = new[] { L("Crown/Timpur_19", "The senate calls the Confederation our shame. The senate is soft. Tonight, Timpur is the Confederation again."), L("Crown/Timpur_20", "Hurt me. Go on. Every drop of mine is a prayer, and every drop of yours is a cleansing."), L("Crown/Timpur_21", "The Confederation burned whole worlds clean in Archamus\u2019s name. I only need one throne room.") }
            },
            new Leader
            {
                key = "vis", id = "vishara", person = "Vishara", species = Species.Erisian, own = Species.Erisian, name = "Vishara Erisconos", her = "her", arms = "weapon.spear.eris", size = 1.18f,
                light = C(0xA8DCFF), glow = C(0xFFC85A),
                last = L("Crown/Vishara_3", "Come, then. I have one more name to add to the song, and I would rather sing it over you than over them."),
                reply = "\u201cSave your song, MATRIARCH. There\u2019s no one left to hear it.\u201d",
                begins = L("Crown/Vishara_4", "Then I will sing it to the cold. The cold has always listened. It is listening to you now."),
                second = L("Crown/Vishara_5", "A billion years I have kept Eris. I will not lose it to you."), third = L("Crown/Vishara_6", "ERIS ENDURES! ERIS REMEMBERS!"),
                taunts = new[] { L("Crown/Vishara_7", "Alexia stole my throne and I forgave her. Beside you she looks like a saint."), L("Crown/Vishara_8", "Darius held my hand on the stairs. He was afraid. He came anyway.") },
                became = "Vishara Erisconos, the Last Song", title = "THE LAST SONG", two = "THE COLD REMEMBERS", three = "LIGHT AND COLD", primes = "THE LAST SONG", cracks = "HER SONG BREAKS",
                stage2 = L("Crown/Vishara_14", "Do you hear it? The cold, singing. It was always on my side."), stage3 = L("Crown/Vishara_15", "Light and cold, together. Eris dreamed of this for a billion years."), enrage = L("Crown/Vishara_17", "ERIS ENDURES! ERIS REMEMBERS! ERIS DOES NOT FORGIVE!"), ult = L("Crown/Vishara_16", "The last song. Every verse a winter. Live through it, if you can."), exposed = default, down = default, falls = L("Crown/Vishara_18", "Darius\u2026 I can see the lights again\u2026 Darius\u2026"),
                taunts2 = new[] { L("Crown/Vishara_19", "Every snowflake on Eris knows your name now. They will bury you in it."), L("Crown/Vishara_20", "Archamus sang with me on the stairs. He is singing now. Can you hear him?"), L("Crown/Vishara_21", "The cold remembers everyone who crossed it. It will remember you lying still.") }
            },
            new Leader
            {
                key = "amg", id = "am-grek", person = "AmGrek", species = Species.Grek, own = Species.Grek, name = "Am-Grek", her = "his", arms = "weapon.spear.gold", size = 1.22f,
                light = C(0xFF2010), glow = C(0xFFC85A),
                last = L("Crown/AmGrek_3", "No more guidance. No more prophecy. A Grek and a blade, as it was before Archamus ever found us. Come."),
                reply = "\u201cGo on, AM-GREK. Pray. See who answers this time.\u201d",
                begins = L("Crown/AmGrek_4", "No one. So I will answer for him."),
                second = L("Crown/AmGrek_5", "Grek! The faithful stand with me! \u2026The faithful are dead. Then I stand alone."), third = L("Crown/AmGrek_6", "BY ARCHAMUS\u2019S WILL! BY GREKITAN\u2019S BLOOD!"),
                taunts = new[] { L("Crown/AmGrek_7", "Archiostal raised you. Archiostal will bury you."), L("Crown/AmGrek_8", "Every Grek tends the garden. You are the rot in it.") },
                became = "Am-Grek, Vessel of the Primes", title = "VESSEL OF THE PRIMES", two = "ZARK\u2019S DARK", three = "LIGHT AND DARK", primes = "TWIN PRIMES", cracks = "THE CROWN CRACKS",
                stage2 = L("Crown/AmGrek_14", "Zark\u2019s dark in my veins. Grekitan, forgive me. No. Do not forgive me. Watch."), stage3 = L("Crown/AmGrek_15", "Now the light. Archamus wanted it to guide. I will use it to judge."), enrage = L("Crown/AmGrek_17", "NO GARDEN! NO GUIDANCE! ONLY THE PRIMES!"), ult = L("Crown/AmGrek_16", "Twin Primes. Prophecy and ruin. Choose."), exposed = default, down = default, falls = L("Crown/AmGrek_18", "Forgive me\u2026 Prime Good\u2026 I could not\u2026 keep the garden\u2026"),
                taunts2 = new[] { L("Crown/AmGrek_19", "Grekitan held the gardens against the dark. I am the dark now, and the gardens are ash."), L("Crown/AmGrek_20", "Seek guidance? I AM the guidance now."), L("Crown/AmGrek_21", "Twelve billion years of Grek prayers, all answered at once. In me.") }
            }
        };
    }
}
