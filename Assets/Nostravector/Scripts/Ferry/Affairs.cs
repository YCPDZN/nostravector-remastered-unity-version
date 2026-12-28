using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV, after Josiah Williams II. MC Irie rings the wanderer, as Nico once rang Orion Mascar: he has a plan to bring down Darius Ancin, and
    /// will only talk about it at a table in The Salt Lantern. Nico goes ahead to the farmhouse, and Croxian Mascar and his father with her if he was
    /// spared; they are not with the wanderer until it is over. Daniel Brown comes first, Irie says. In the farmhouse Nico tells Daniel whose
    /// son the boy is, and then they go back to Irie. What Irie says was written and recorded for this game; everything in the
    /// farmhouse, words and recordings, is from the browser game.
    /// </summary>
    public partial class Escape
    {
        const string Reaper_ = "CROXIAN MASCAR";

        // ------------------------------------------------------------ what Irie says: Resources/Irie/Call_1.mp3 and so on

        /// <summary>The last line is for whoever goes ahead: Nico alone, or the Mascars with her.</summary>
        public static readonly string[] IrieCalls =
        {
            "Wanderer? A MC Irie dis. Nuh hang up pon mi.",
            "Two years dem tell mi seh yuh dead. Mi play a whole night a music fi yuh, and now yuh a walk \u2019bout like nothing nuh happen.",
            "Listen good. Mi know a who do yuh dat. Darius Ancin. And mi know how fi reach him.",
            "Not pon di phone. Him have ears everywhere. Link mi inna di Salt Lantern, inna Ad-Nostra. Mi hold a table.",
            "And tell Nico fi go on ahead to di farmhouse. Daniel a wait pon har long time."
        };
        public const string WithMascars = "And tell Nico fi go on ahead to di farmhouse, and di two Mascar dem wid har. Daniel a wait pon dem long time.";

        public static readonly string[] IriePlans =
        {
            "Wha gwan, wanderer. Siddung. Keep yuh voice low. Fi once inna mi life, mi a keep mine low too.",
            "Two years President Ancin sell di people one story. Di hero dead, di Nostra lost, and nobody fi blame. And everybody clap.",
            "But when yuh hold a microphone, people tell yuh tings. A soldier. A cook. A pilot who cyaan sleep since di night him fly dat black ship.",
            "So mi put it together, piece by piece. And mi devise a plan. A real one. Fi defeat Darius Ancin.",
            "Nuh ask mi yet. A plan like dat need a clear head and a clean house, and yuh house nuh clean.",
            "Daniel Brown. Yuh and Orion bounce him off dis same floor. Two years now him a raise dat likkle boy alone.",
            "Now Nico gone home fi face him, and she nuh fi do dat alone.",
            "Tek care a Daniel affairs first. Den come back to mi. Same table. And mi tell yuh everyting."
        };
        public const string MascarsToo = "Now Nico gone home fi face him, and Croxian gone wid har. Someting haffi seh inna dat house, and it cyaan wait till di war done.";

        public static readonly string[] IrieAgain =
        {
            "Yuh reach back. Good. Siddung.",
            "Mi see it pon yuh face. Dat house heavy. But yuh go in, and yuh stay till it done.",
            "Now yuh head clear. Time fi talk \u2019bout Darius Ancin.",
            "Nobody can touch him from outside. Him have soldier pon every roof a New London, and him know every face weh ever stand next to yuh. So we go in quiet. Mi need three thing.",
            "One. Tigris. She deh a Archiostal, down inna di Underward, pon di second floor. If anybody know when him deh by himself, a she.",
            "Two. Silas Brennan. Look fi him a Mercury, inna di old Terra Imperia bunker inna di Caloris Basin. Yuh know di place. A deh so Hak kill Thomas Hawthorne.",
            "Three. Find mi five people weh Ancin never see inna him life. New face, new name. Mek dem yuhself, and send dem inna di world.",
            "Tek dem inna any order yuh like. When all three done, mi ready. And den we go pay Darius Ancin a visit."
        };
        /// <summary>If Tigris was killed on the Cygnus Terra Imperius.</summary>
        public const string WithoutTigris = "One. Tigris dead, mi know. But di people weh used to listen fi har, dem still a listen. One a dem deh a Archiostal, down inna di Underward, pon di second floor. Ask fi Echo.";
        /// <summary>Where that is among those lines.</summary>
        const int OfTigris = 4;

        // ------------------------------------------------------------ what is said in the farmhouse

        public class Word_ { public string who, to, file, text; }

        /// <summary>
        /// How a visit goes: "reveal" with Croxian Mascar there, "alone" with neither him nor Nico, "nico" with her, "after" once Daniel knows, and
        /// "stays" for Chapter IV when Croxian is dead, and she keeps to herself whose son the boy is.
        /// </summary>
        /// <param name="late">Two years on: the boy sleeps in the next room, and not in the cradle.</param>
        /// <param name="dad">Orion Mascar is there.</param>
        /// <param name="son">Croxian Mascar is there.</param>
        public static List<Word_> AtDaniels(string kind, bool late, bool dad, bool son)
        {
            var all = new List<Word_>();
            void D(string file, string text, string to = Mother) => all.Add(new Word_ { who = Daniel, to = to, file = file, text = text });
            void N(string file, string text, string to = Daniel) => all.Add(new Word_ { who = Mother, to = to, file = file, text = text });
            void C(string file, string text, string to = Mother) => all.Add(new Word_ { who = Reaper_, to = to, file = file, text = text });
            void O(string file, string text, string to = Daniel) => all.Add(new Word_ { who = Mascar, to = to, file = file, text = text });
            string far = late ? "two years" : "a long while";

            if (kind == "reveal" || kind == "stays")
            {
                D("1", "Well. Look who finally remembered where she lives.");
                if (dad)
                {
                    D("2", "And you brought him. Of course you brought him. Get out of my house, Mascar.", Mascar);
                    O("3", "I\u2019m not here to fight you, Daniel. I said everything I had to say in the Salt Lantern. I\u2019m sorry for the table.");
                    D("4", "You\u2019re sorry for the table.", Mascar);
                    O("5", "Not for the rest of it.");
                }
                N("6", "Hello, Daniel.");
                if (late) D("7B", "Don\u2019t. Don\u2019t you \u201chello, Daniel\u201d me. You walked out of here with a stranger and a madman with a rifle, and you left a newborn in that cradle. He\u2019s two now. He\u2019s asleep in the next room, and he doesn\u2019t know your face.");
                else D("7", "Don\u2019t. Don\u2019t you \u201chello, Daniel\u201d me. You walked out of here with a stranger and a madman with a rifle, and you left a newborn in that cradle.");
                D("8", "Do you know what they call you in town? I do. I hear it every time I buy formula. The deadbeat. The mother who ran off to play soldier among the stars.");
                if (dad)
                {
                    O("9", "Careful, Daniel.");
                    D("10", "Or what? You\u2019ll put me on the floor again? Go on. He\u2019s asleep, you might wake him. That\u2019d be about your speed.", Mascar);
                }
                N("11", "You were in a cantina with Hawthorne\u2019s spy while I was giving birth on that floor. Don\u2019t you dare talk to me about running off.");
                if (dad) D("12B", "And I paid for it. Your friend there put me through a table, and half of Ad-Nostra watched. But I came home, Nico. I\u2019m the one who stayed.");
                else D("12", "And I paid for it. Orion Mascar put me through a table, and half of Ad-Nostra watched. But I came home, Nico. I\u2019m the one who stayed.");
                if (kind == "stays")
                {
                    N("60", "Not today, Daniel.");
                    D("61", "It\u2019s never today with you. He\u2019s asleep. Look at him if you want. Then go back to your war.");
                    return all;
                }
                D("13", "And who\u2019s this? Another one of your strays? He\u2019s got Terra Imperia written all over him.", Reaper_);
                C("14", "Croxian Mascar. I was Terra Imperia. I\u2019m not anymore.", Daniel);
                if (dad)
                {
                    D("15B", "Mascar. Of course it is. The whole family, then. Father beats me bloody, son turns up to finish the job?", Reaper_);
                    O("16", "My son spent years doing what Hawthorne told him. He walked away from it. That\u2019s more than most men manage. Leave him be.");
                }
                else D("15", "Mascar. Of course it is. The whole family, then. Did your father send you to finish the job on my face?", Reaper_);
                N("17", "Daniel, stop. There\u2019s something you need to hear. Both of you.");
                N("18", "How do you think I knew Croxian\u2019s name in the House of Commons? I\u2019d met him before. The summer Terra Imperia\u2019s garrison camped outside Ad-Nostra.");
                if (dad)
                {
                    O("19", "\u2026Nico. You knew him? You stood up in that House and said his name, and you never told me you knew him?", Mother);
                    N("20", "I couldn\u2019t, Orion. Not then. Not with Hawthorne in the room.", Mascar);
                }
                C("21", "Nico. Don\u2019t.");
                if (dad) N("22B", "They all have to hear it, Croxian. Your father too.", Reaper_);
                else N("22", "He has to hear it, Croxian. So do you.", Reaper_);
                if (late) N("23B", "The boy in the next room isn\u2019t yours, Daniel. He\u2019s Croxian\u2019s."); else N("23", "The boy in that cradle isn\u2019t yours, Daniel. He\u2019s Croxian\u2019s.");
                D("24", "\u2026What?");
                if (dad) O("25", "\u2026Say that again.", Mother);
                C("26", "You told me it was nothing. You said you were married, that it was one summer, and it was over.");
                N("27", "It was over. And then it wasn\u2019t, nine months later. You were with Hawthorne by then. What was I supposed to do, write to Terra Imperia? Congratulations, General, you\u2019re a father?", Reaper_);
                if (late) D("28B", "Two years. Two years I\u2019ve walked that floor with him. I taught him to stand up in this room. And you\u2019re telling me he\u2019s\u2026 his?");
                else D("28", "Every night since you left, I\u2019ve walked that floor with him. Every night. And you\u2019re telling me he\u2019s\u2026 his?");
                C("29", "You named him Orion.");
                N("30", "For the stars. My grandmother\u2019s promise, from the porch out there. I swear to you, I didn\u2019t know whose name it was.", Reaper_);
                C("31", "It\u2019s my father\u2019s name.");
                if (dad)
                {
                    O("32", "He\u2019s got a good name. I said that, didn\u2019t I? That first night. I stood in this room with the door hanging off its hinges, and I told her he was braver than the rest of us.", Mother);
                    O("33", "I didn\u2019t know I was looking at my own grandson.", Mother);
                    O("34", "Croxian. Son. Look at him.", Reaper_);
                    C("35", "I\u2019m looking, Dad. I don\u2019t know what I\u2019m supposed to feel.", Mascar);
                    O("36", "Neither did I, the day you were born. Your mother put you in my arms and I was more scared than I ever was in the war. You work it out as you go. Mostly you get it wrong.", Reaper_);
                    O("37", "I got it wrong with you. Hawthorne got to you because I wasn\u2019t there. Don\u2019t you dare make my mistakes, you hear me?", Reaper_);
                    C("38", "I hear you.", Mascar);
                }
                D("39", "No. Listen to me. All of you.");
                D("40", "I don\u2019t care whose blood he\u2019s got. I changed him, I fed him, I sat up with him through every fever. His name is Orion Brown, and he is my son.", Reaper_);
                if (dad)
                {
                    O("41", "\u2026He is, Daniel. Anyone can be a father for a night. You\u2019ve done it every night since. I was wrong about you, at least about that.");
                    D("42", "That\u2019s the closest thing to an apology I\u2019ll ever get from you, isn\u2019t it?", Mascar);
                    O("43", "Take it. It\u2019s a good one.");
                }
                C("44", "He is. You\u2019ve been his father all this time, when I didn\u2019t even know he was alive. I won\u2019t take that from you.", Daniel);
                C("45", "But I\u2019d like to know him. If you\u2019ll let me. When this war\u2019s done, if any of us are still standing.", Daniel);
                if (dad)
                {
                    D("46B", "\u2026Then come back in one piece. All three of you. Grandfather included, God help me. That boy has watched enough people walk out of that door.", Reaper_);
                    O("47", "We\u2019ll be back, Daniel. I\u2019ll bring a better table.");
                }
                else D("46", "\u2026Then come back in one piece. Both of you. That boy has watched enough people walk out of that door.", Reaper_);
                N("48", "We\u2019ll come back, Daniel. I promise.");
                return all;
            }
            if (kind == "after")
            {
                if (son)
                {
                    if (late) D("49B", "He\u2019s asleep. Keep your voice down.", Reaper_); else D("49", "He\u2019s asleep. Don\u2019t wake him.", Reaper_);
                    D("50", "He pointed at the door when you left last time, you know. Kept pointing at it for a week. I think that means come back.", Reaper_);
                    C("51", "I will. I said I would.", Daniel);
                }
                else
                {
                    if (late) D("52B", "He\u2019s asleep in the next room. He\u2019s asked about his mother. I didn\u2019t know what to tell him.", null); else D("52", "He\u2019s asleep. Keep your voice down.", null);
                    D("53", "Tell Nico\u2026 tell her the door\u2019s not locked. That\u2019s all.", null);
                }
                if (dad)
                {
                    O("54", "How is he, Daniel? Eating? Sleeping?");
                    D("55", "Like a horse, and never when I want him to. He\u2019s got your temper, Mascar. I\u2019m told that\u2019s your fault now.", Mascar);
                    O("56", "I\u2019ll take the blame for that one gladly.");
                }
                return all;
            }
            if (kind == "nico")
            {
                D("57", "Look who it is. The deadbeat.");
                if (dad) { O("58", "Daniel."); D("59", "Mascar. Come to finish what you started in the Salt Lantern? I\u2019ve got a boy asleep in there, so make it quiet.", Mascar); }
                N("60", "Not today, Daniel.");
                D("61", "It\u2019s never today with you. He\u2019s asleep. Look at him if you want. Then go back to your war.");
                if (dad) { O("62", "She came back, Daniel. That counts for something."); D("63", "Not to me. Ask him in ten years if it counted for something to him.", Mascar); }
                return all;
            }
            if (dad)
            {
                D("67", "You. And you, Mascar. The pair of you, in my house.", Mascar);
                D(late ? "68B" : "68", $"If you came for Nico, she isn\u2019t here. She hasn\u2019t been here in {far}.", Mascar);
                O("69", "We didn\u2019t come for a fight, Daniel. How\u2019s the boy?");
                D("70", "Asleep. Fed. Alive, no thanks to anyone who ever walked through that door with a gun. Mind it on your way out. The lions still come round at night.", Mascar);
                return all;
            }
            D("64", "You. You were with Orion Mascar that night in The Salt Lantern.", null);
            D(late ? "65B" : "65", $"I\u2019ve no quarrel with you. If you came for Nico, she isn\u2019t here. She hasn\u2019t been here in {far}.", null);
            D("66", "The boy\u2019s asleep. Mind the door on your way out. The lions still come round at night.", null);
            return all;
        }

        // ------------------------------------------------------------ where they are

        /// <summary>His chair at the table in the west of the room, with his back to the wall, and theirs across from it. In the numbers of the town.</summary>
        static readonly Vector2 HisChair = Seat(1), TheirChair = Seat(0);
        static Vector2 Seat(int k) { float a = k * 2.1f + 0.4f; var t = AdNostra.Tables[1]; return new Vector2(t.x + Mathf.Cos(a) * 0.95f, t.y + Mathf.Sin(a) * 0.95f); }

        /// <summary>Daniel stands before the door the boy sleeps behind. The others are spread out, so each of them can be seen past the rest.</summary>
        static readonly Vector2 DanielAt = new Vector2(5.35f, 1.15f), NicoAt = new Vector2(4.05f, 0.15f), CroxianAt = new Vector2(3.55f, 1.80f), OrionAt = new Vector2(3.40f, -1.25f), GuestAt = new Vector2(2.75f, 0.25f), FatherAt = new Vector2(3.0f, 2.72f);
        Vector3 Indoor(Vector2 p) => Farm(p.x, Farmhouse.Floor, p.y);

        /// <summary>From the call until they are back he is at his table, and not outside by the door.</summary>
        public bool IrieInside => Told.irieCalled && !Told.irieBack;
        bool gone_, plotting;
        float ringIn;

        // ------------------------------------------------------------ what to do next

        string AffairGoal
        {
            get
            {
                if (playing != null || harbour == null || farm == null) return null;
                bool far = Off(harbour) > Abroad;
                if (Told.DanielWaits) return far ? "Settle things with Daniel Brown  \u00b7  the farmhouse east of Ad-Nostra, South Africa" : Off(farm) < 60.0 ? "Go in to Daniel Brown" : "Settle things with Daniel Brown in the farmhouse east of town";
                if (Told.ToAncin && london != null && Off(london) <= Abroad) return "Enter the House of Commons through the door that was left open";
                if (Told.Plans && !Told.IrieWaits) return Told.PlanLeft($"{Informant} is in the Underward of Archiostal, above Malana", "Silas Brennan is in the old bunker in the Caloris Basin, on Mercury", Mobile.On ? "Make new residents, in the menu" : "Make new residents with J");
                if (!Told.IrieWaits) return null;
                string where = far ? "The Salt Lantern, in Ad-Nostra, South Africa" : "The Salt Lantern";
                return Told.danielDone ? $"Go back to MC Irie  \u00b7  {where}" : $"Meet MC Irie  \u00b7  {where}";
            }
        }

        /// <summary>Tigris, or whoever has her ears now that she is dead.</summary>
        string Informant => Told.chosenBadly.Contains(Fate.Tigris) ? "Echo" : "Tigris";

        (Vector3 at, string name)? AffairMark
        {
            get
            {
                if (playing == null && Told.ToAncin && london != null && Off(london) <= Abroad) return (Westminster(Cities.Parliament.x, Cities.Parliament.y), "HOUSE OF COMMONS");
                if (playing != null || harbour == null || farm == null || Off(harbour) > Abroad) return null;
                if (Told.DanielWaits) return (Farm(Farmhouse.West, 0f, 0f), Daniel);
                if (Told.IrieWaits) return (Town(HisChair.x, HisChair.y), Irie);
                return null;
            }
        }

        string AffairOffer
        {
            get
            {
                if (playing != null || Avenging) return null;
                if (AtHouse) return "Go in to Darius Ancin";
                if (AtTable) return Told.IrieWaits ? "Sit down with MC Irie" : "Speak to MC Irie";
                if (!DanielHome || Extra(Daniel) == null || !Standing(farm)) return null;
                var q = farm.Local(player.at);
                if (Told.DanielWaits) return q.x > -1.8f && q.x < Farmhouse.Between && Mathf.Abs(q.z) < 2.4f && q.y < 1.6f ? "Go in to Daniel Brown" : null;
                return q.x > Farmhouse.West - 0.4f && q.x < Farmhouse.Between && Mathf.Abs(q.z) < Farmhouse.Side && Near(Indoor(DanielAt), 3f) ? "Speak to Daniel Brown" : null;
            }
        }

        /// <summary>Before the door of Parliament, once all of the plan is done.</summary>
        bool AtHouse => Told.ToAncin && london != null && Standing(london) && Near(Steps(0f, 0.8f), 4.2f) && !camp.Driving && !player.airborne;

        /// <summary>In by the door that Tigris's people have left open. What is behind it is in Space/SpaceCommons.cs, and it brings them back here.</summary>
        IEnumerator IntoTheHouse()
        {
            party.Absent = Quiet = Mine = true;
            if (camp.Building) camp.ToggleBuilding();
            Sheathe();
            Film(true);
            Fresh(player.actor);
            Vector3 mine = On(Steps(0.4f, 1.8f));
            sound(thud, 0.5f);
            for (float t = 0f; t < 1.7f; t += Time.deltaTime)
            {
                Pose(mine, Outwards + 180f);
                Shot = (Steps(2.6f, 9.4f, 1.9f), Steps(0f, 0f, 2.6f), 42f);
                Mind();
                Dark(Part(t, 0.6f, 1.6f));
                yield return null;
            }
            Dark(1f);
            // The save says that they stand before the door
            Release();
            player.Put(On(Steps(0.9f, 2.6f)), Outwards);
            Changed?.Invoke();
            SpaceDirector.InHouse = true;
#if UNITY_EDITOR
            if (!real) SpaceDirector.Visiting = save;
#endif
            yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(SpaceDirector.Here);
        }

        void AffairUse() => playing = StartCoroutine(AtHouse ? IntoTheHouse() : AtTable ? AtHisTable() : Inside_());
        bool AtTable => IrieInside && gathered && plotting && Standing(harbour) && Near(Town(TheirChair.x, TheirChair.y), 2.6f);

        // ------------------------------------------------------------ every frame

        /// <summary>From Chapter III on he lives there with the boy.</summary>
        bool DanielHome => Told.fled && farm != null;

        void AffairTick(float dt, bool free)
        {
            // The phone, a little after Josiah Williams II has come along
            if (Told.IrieRings && playing == null)
            {
                if (free && !Mine && !Quiet && !Avenging && !camp.Driving && !player.airborne && !player.swimming) ringIn += dt; else ringIn = Mathf.Min(ringIn, 10f);
                if (ringIn > 14f)
                {
                    ringIn = 0f;
                    // Whoever is beside them cannot ring them
                    if (party.Mate(CompanionFile.Irie) != null) { party.Leaves(CompanionFile.Irie); Joined?.Invoke(); ui.Notice("MC IRIE", "IS NEEDED IN THE SALT LANTERN", 5f); }
                    else playing = StartCoroutine(Rung());
                }
            }
            Backroom(dt);
            Browns(dt);
        }

        // ------------------------------------------------------------ the call

        IEnumerator Rung()
        {
            bell ??= Sounds.Ring();
            ui.Notice("YOUR PHONE IS RINGING", "INCOMING CALL", 3.5f);
            sound(bell, 0.75f);
            yield return new WaitForSeconds(2.2f);
            if (camp.Driving || player.airborne || player.swimming || Avenging) { ringIn = 4f; playing = null; yield break; }
            sound(bell, 0.75f);
            party.Absent = Quiet = Mine = true;
            if (camp.Building) camp.ToggleBuilding();
            Sheathe();
            Film(true);
            var w = player.actor;
            Fresh(w);
            Vector3 mine = On(player.at);
            float yaw = player.heading;
            for (int i = 0; i < IrieCalls.Length && !skipped; i++)
            {
                int n = i;
                bool all = n == IrieCalls.Length - 1 && Told.CroxianSpared;
                yield return Line(Irie, all ? WithMascars : IrieCalls[n], "/Irie/Call_" + (n + 1) + (all ? "B" : ""), t =>
                {
                    w.onCall = true;
                    Pose(mine, yaw + (n == 2 ? 30f * Smooth(t / 1.2f) : n > 2 ? 30f : 0f));
                    if (n == 0) Close(w, 3.4f - 0.05f * t, 0.9f, 0.12f, 40f);
                    else if (n == 1) Close(w, 1.7f, 0.55f, 0.02f, 32f);
                    else if (n == 2) Close(w, 1.35f - 0.02f * t, 0.25f, 0f, 30f);
                    else if (n == 3) Close(w, 2.6f, -0.9f, 0.10f, 38f);
                    else Close(w, 1.6f, -0.35f, 0.02f, 32f);
                    Mind();
                });
            }
            w.onCall = false;
            Told.irieCalled = true;
            Ends(mine, yaw);
            GoAhead();
            Tell?.Invoke("MC IRIE WAITS IN AD-NOSTRA", "MEET HIM IN THE SALT LANTERN");
            Changed?.Invoke();
        }

        /// <summary>Those who have something to settle in that house leave for it now.</summary>
        void GoAhead()
        {
            foreach (string id in new[] { "nico", "croxian", "orion" }) if (Told.Ahead(id)) party.Steps(id);
            Joined?.Invoke();
            ui.Notice(Told.CroxianSpared ? "NICO, CROXIAN AND ORION" : "NICO", "GONE AHEAD TO THE FARMHOUSE", 5.5f);
        }

        // ------------------------------------------------------------ at his table

        /// <summary>He sits in the west of the room, and a few of the regulars mind their own business.</summary>
        void Backroom(float dt)
        {
            if (!Told.timeSkip || harbour == null) return;
            bool here = IrieInside && Standing(harbour) && Off(harbour) < 400.0;
            var q = here ? AdNostra.Local(harbour, player.at) : Vector3.zero;
            float far = here ? new Vector2(q.x - AdNostra.Ring.x, q.z - AdNostra.Ring.y).magnitude : 999f;
            if (far > 110f) { if (gathered && playing == null) { Scatter(); plotting = false; } return; }
            if (!gathered && gathering == null && far < 80f) { plotting = true; gathering = StartCoroutine(Few()); }
            if (!gathered || playing != null) return;
            bool near = far < 45f;
            Company(near, dt, 0f);
            var i = Extra(Irie);
            if (i == null) return;
            if (i.gameObject.activeSelf != near) i.gameObject.SetActive(near);
            if (near) Sits(i, Irie, HisChair, Near(Town(HisChair.x, HisChair.y), 5f) ? player.at : Town(AdNostra.RoomDoor, AdNostra.RoomFront));
        }

        IEnumerator Few()
        {
            if (EnterKnown(Irie, "Irie") == null) Enter(Irie, Regular_(0), Mason.Hex(Regulars[0].armour), Mason.Hex(Regulars[0].trim));
            yield return null;
            // Nobody at the tables next to his
            foreach (int i in new[] { 1, 3, 5 }) { Enter(Regulars[i].name, Regular_(i), Mason.Hex(Regulars[i].armour), Mason.Hex(Regulars[i].trim)); yield return null; }
            Lamps();
            gathered = true;
            gathering = null;
        }

        /// <summary>One frame of somebody on a chair at that table.</summary>
        void Sits(PrologueActor who, string name, Vector2 chair, Vector3 sees, float lean = 0f)
        {
            var at = Town(chair.x, chair.y);
            var table = Town(AdNostra.Tables[1].x, AdNostra.Tables[1].y);
            who.seated = 1f;
            who.pace = 0f;
            // Their knees are under it, and only their head follows whoever they look at
            who.ground = at + (table - at).normalized * 0.05f - new Vector3(0f, 0.09f, 0f);
            who.yaw = Look(at, table);
            Nod(who, speaking && speaker == name);
            who.headYaw += Mathf.Clamp(Mathf.DeltaAngle(who.yaw, Look(at, sees)), -55f, 55f);
            who.hunch += 5f + lean;
            who.Pose(Time.deltaTime);
        }

        IEnumerator AtHisTable()
        {
            // Too early, and he only says it once more
            bool again = Told.danielDone, early = Told.DanielWaits;
            party.Absent = Quiet = Mine = true;
            if (camp.Building) camp.ToggleBuilding();
            Sheathe();
            Film(true);
            PrologueActor w = player.actor, i = Extra(Irie);
            i.gameObject.SetActive(true);
            Fresh(w);
            Vector3 chair = Town(TheirChair.x, TheirChair.y), table = Town(AdNostra.Tables[1].x, AdNostra.Tables[1].y, 0.95f);
            void Both(float lean)
            {
                Company(true, Time.deltaTime, 0f);
                Sits(i, Irie, HisChair, chair, lean);
                player.at = chair; player.heading = Look(chair, table);
                Sits(w, "", TheirChair, i.ground, lean * 0.6f);
                // One hand on the table, and the other one does the talking
                float beat = speaking && speaker == Irie ? Mathf.Sin(Time.time * 2.6f) : 0f;
                i.leftArm = (new Vector3(-46f, 0f, -8f), new Vector3(-52f, 10f, 0f), 1f);
                i.rightArm = (new Vector3(-52f - 9f * beat, 0f, 14f), new Vector3(-66f + 14f * beat, -8f, 0f), 1f);
                w.leftArm = (new Vector3(-46f, 0f, -8f), new Vector3(-52f, 10f, 0f), 1f);
                w.rightArm = (new Vector3(-46f, 0f, 8f), new Vector3(-52f, -10f, 0f), 1f);
            }
            void Seen(int shot, float t)
            {
                switch (shot)
                {
                    case 0: Film(Town(-91.6f, 10.6f, 1.95f) + (table - Town(-91.6f, 10.6f, 1.95f)) * 0.02f * t, table + new Vector3(0f, 0.2f, 0f), 38f); break;     // from the door
                    case 1: Over(i, w, 1f, 32f, 0.85f); Mind(); break;
                    case 2: Over(i, w, -1f, 28f, 0.7f); Mind(); break;
                    case 3: Close(i, 1.25f - 0.015f * t, 0.30f, 0.02f, 30f); Mind(); break;
                    case 4: Over(w, i, 1f, 32f, 0.85f); Mind(); break;
                    default: Film(Town(-93.3f, 16.4f, 1.75f), table + new Vector3(0f, 0.25f, 0f), 40f); break;                                                    // from the bar
                }
            }
            yield return Darken(1f, 0.35f);
            for (float t = 0f; t < 0.3f; t += Time.deltaTime) { Both(0f); Seen(0, 0f); yield return null; }
            var open = StartCoroutine(Darken(0f, 0.7f));
            var lines = again ? IrieAgain : early ? IriePlans[^1..] : IriePlans;
            int[] shots = early ? new[] { 1 } : again ? new[] { 0, 3, 1, 5, 3, 4, 2, 1 } : new[] { 0, 1, 5, 3, 4, 1, 2, 3 };
            for (int k = 0; k < lines.Length && !skipped; k++)
            {
                int n = k;
                bool both = !again && !early && n == 6 && Told.CroxianSpared, gone = again && n == OfTigris && Told.chosenBadly.Contains(Fate.Tigris);
                yield return Line(Irie, both ? MascarsToo : gone ? WithoutTigris : lines[n], (again ? "/Irie/Back_" : "/Irie/Plan_") + (early ? IriePlans.Length : n + 1) + (both || gone ? "B" : ""), t => { Both(n == 3 ? 6f : 0f); Seen(shots[n], t); });
            }
            StopCoroutine(open);
            yield return Darken(1f, 0.4f);
            if (again) Told.irieBack = true; else Told.irieMet = true;
            w.seated = 0f;
            Fresh(w);
            // Up from the table, on the side of the door
            var stands = Town(-93.4f, 12.7f);
            Ends(stands, Look(stands, Town(AdNostra.RoomDoor, AdNostra.RoomFront)));
            if (again) { Scatter(); plotting = false; }
            if (again) Tell?.Invoke("MC IRIE\u2019S PLAN AGAINST DARIUS ANCIN", "THREE THINGS TO DO, IN ANY ORDER");
            else if (!early) Tell?.Invoke("THE FARMHOUSE EAST OF AD-NOSTRA", "SETTLE THINGS WITH DANIEL BROWN");
            Changed?.Invoke();
            Dark(1f);
            yield return Darken(0f, 0.7f);
        }

        // ------------------------------------------------------------ the farmhouse

        static readonly (string who, string id)[] Family = { (Mother, "nico"), (Reaper_, "croxian"), (Mascar, "orion") };

        /// <summary>He is at home whenever somebody comes by, and those who went ahead wait in front of the house.</summary>
        void Browns(float dt)
        {
            if (farm == null) return;
            bool here = DanielHome && Standing(farm) && Off(farm) < There;
            if (!here)
            {
                if (gone_ && playing == null) { gone_ = false; Leaves(Daniel); foreach (var (who, _) in Family) Leaves(who); }
                return;
            }
            if (playing != null) return;
            gone_ = true;
            Dress(Daniel);
            Stands(Daniel, Indoor(DanielAt), Look(Indoor(DanielAt), Farm(Farmhouse.West, 0f, 0f)));
            foreach (var (who, id) in Family)
            {
                bool waits = Told.DanielWaits && Told.Ahead(id);
                if (!waits) { if (Extra(who) != null) Leaves(who); continue; }
                Dress(who);
                var at = On(who == Mother ? Farm(-1.3f, 0.3f, 1.9f) : who == Reaper_ ? Farm(-2.6f, 0.3f, 3.0f) : Farm(-2.0f, 0.3f, -2.1f));
                Stands(who, at, (player.at - at).magnitude < 14f ? Look(at, player.at) : Look(at, Farm(Farmhouse.West, 0f, 0f)));
            }
        }

        PrologueActor Dress(string who)
        {
            if (Extra(who) is PrologueActor known && known != null) return known;
            if (who == Daniel) Enter(Daniel, Farmer(), Mason.Hex(0x6A7A4B), Mason.Hex(0x4A3A2A));
            else if (CompanionFile.Get(Array.Find(Family, f => f.who == who).id)?.Look(catalog) is WandererLook look) Enter(who, look);
            var body = Extra(who);
            if (body != null) body.gameObject.SetActive(true);
            return body;
        }

        void Stands(string who, Vector3 at, float yaw)
        {
            if (!(Extra(who) is PrologueActor a)) return;
            if ((a.ground - at).sqrMagnitude > 0.01f) a.yaw = yaw;
            a.pace = 0f;
            a.ground = at;
            a.yaw = Mathf.MoveTowardsAngle(a.yaw, yaw, 110f * Time.deltaTime);
            Nod(a, speaking && speaker == who);
            a.Pose(Time.deltaTime);
        }

        /// <summary>
        /// Whose shoulder a line is seen over, and from which side: whatever has the most room and nobody in the way. Chosen when a line begins.
        /// </summary>
        (int kind, float side, float near) Vantage(PrologueActor speaker, PrologueActor listener, List<PrologueActor> all)
        {
            (int, float, float) best = (1, 0.35f, 1.3f);
            float most = -99f;
            foreach (int kind in new[] { 0, 1 })
                foreach (float near in kind == 0 ? new[] { 1.1f, 0.85f } : new[] { 1.5f, 1.2f })
                    foreach (float side in kind == 0 ? new[] { 1f, -1f } : new[] { 0.35f, -0.35f, 0.8f, -0.8f })
                    {
                        if (kind == 0 && listener == null) continue;
                        Seen_(speaker, listener, (kind, side, near));
                        if (!(Shot is (Vector3 eye, Vector3 focus, float _))) continue;
                        var q = farm.Local(eye);
                        float worth = kind == 0 ? 0.55f : 0f;
                        if (q.x < Farmhouse.West + 0.3f || q.x > Farmhouse.Between - 0.3f || Mathf.Abs(q.z) > Farmhouse.Side - 0.35f) worth -= 4f;
                        worth -= 2f * (town.Clear(focus, eye) - eye).magnitude;
                        Vector2 a = Flat(eye), b = Flat(focus);
                        foreach (var other in all)
                        {
                            if (other == speaker) continue;
                            var p = Flat(other.ground);
                            float along = Mathf.Clamp01(Vector2.Dot(p - a, b - a) / Mathf.Max((b - a).sqrMagnitude, 0.01f)), off = (a + (b - a) * along - p).magnitude;
                            // The one who listens may fill the edge of it
                            float room = other == listener ? 0.34f : 0.62f;
                            if (off < room) worth -= 3f * (room - off) / room + 0.4f;
                        }
                        if (worth > most) { most = worth; best = (kind, side, near); }
                    }
            Shot = null;
            return best;
        }

        void Seen_(PrologueActor speaker, PrologueActor listener, (int kind, float side, float near) from)
        {
            if (from.kind == 0 && listener != null) Over(speaker, listener, from.side, 34f, from.near); else Close(speaker, from.near, from.side, 0.03f, 34f);
        }

        /// <summary>Everybody in the front room, and what they have to say to each other.</summary>
        IEnumerator Inside_()
        {
            bool story = Told.DanielWaits, late = Told.timeSkip, knows = Told.danielDone && Told.CroxianSpared;
            bool With(string id) => story ? Told.Ahead(id) : party.Mate(id) != null;
            bool dad = With("orion"), son = With("croxian"), her = With("nico");
            string kind = story ? son ? "reveal" : "stays" : knows ? "after" : her ? "nico" : "alone";
            var words = AtDaniels(kind, late, dad, son);

            party.Absent = Quiet = Mine = true;
            if (camp.Building) camp.ToggleBuilding();
            Sheathe();
            Film(true);
            var w = player.actor;
            yield return Darken(1f, 0.6f);
            Fresh(w);

            // Who is in the room, where, and which way they face
            var spots = new Dictionary<string, Vector2> { [Daniel] = DanielAt };
            if (her && kind != "after") spots[Mother] = NicoAt;
            if (son && kind is "reveal" or "after") spots[Reaper_] = CroxianAt;
            if (dad) spots[Mascar] = OrionAt;
            foreach (var (who, _) in Family) if (!spots.ContainsKey(who) && Extra(who) != null) Leaves(who);
            var all = new List<PrologueActor> { w };
            foreach (var s in spots) { var a = Dress(s.Key); if (a == null) continue; Fresh(a); a.ground = Indoor(s.Value); a.yaw = Look(a.ground, Indoor(s.Key == Daniel ? NicoAt : DanielAt)); all.Add(a); }
            Vector3 mine = Indoor(GuestAt);
            float facing = Look(mine, Indoor(DanielAt));
            float backs = 0f;       // Daniel, from the moment he hears it
            bool looks = false;     // Croxian, at the door the boy sleeps behind
            var door = Farm(Farmhouse.Between, Farmhouse.Floor + 1.2f, (Farmhouse.DoorFrom + Farmhouse.DoorTo) * 0.5f);

            void All(Word_ said, float t)
            {
                float dt = Time.deltaTime;
                foreach (var s in spots)
                {
                    if (!(Extra(s.Key) is PrologueActor a)) continue;
                    bool speaks = said != null && said.who == s.Key;
                    var listens = said == null ? Indoor(s.Key == Daniel ? NicoAt : DanielAt) : speaks ? said.to != null && spots.ContainsKey(said.to) ? Indoor(spots[said.to]) : mine : Indoor(spots.TryGetValue(said.who, out var p) ? p : DanielAt);
                    if (s.Key == Reaper_ && looks) listens = door;
                    a.pace = 0f;
                    a.ground = Indoor(s.Value);
                    if (s.Key == Daniel) a.ground = Vector3.Lerp(a.ground, Farm(5.85f, Farmhouse.Floor, 1.35f), Smooth(backs));
                    float to = Look(a.ground, listens), gap = Mathf.DeltaAngle(a.yaw, to);
                    // The head first, and the shoulders only as far as they have to
                    if (Mathf.Abs(gap) > (speaks ? 4f : 32f)) a.yaw = Mathf.MoveTowardsAngle(a.yaw, to, dt * (speaks ? 170f : 90f));
                    Nod(a, speaks && speaking);
                    a.headYaw += Mathf.Clamp(Mathf.DeltaAngle(a.yaw, to), -55f, 55f);
                    Bears(a, s.Key, said, t);
                    a.Pose(dt);
                }
                facing = Mathf.MoveTowardsAngle(facing, said != null && spots.TryGetValue(said.who, out var at_) ? Look(mine, Indoor(at_)) : facing, 60f * dt);
                Pose(mine, facing);
            }
            void Room_(float t) => Film(Farm(2.45f, 2.15f, -3.2f + 0.03f * t), Farm(4.7f, 1.2f, 0.9f), 58f);
            void Boy(float t) => Film(Farm(11.95f + 0.02f * t, 1.62f, -1.75f), Farm(13.25f, 0.68f, -2.75f), 34f);

            for (float t = 0f; t < 0.4f; t += Time.deltaTime) { All(null, 0f); Room_(0f); yield return null; }
            var open = StartCoroutine(Darken(0f, 1.1f));
            if (story && !skipped) { ui.Notice("THE FARMHOUSE", "DANIEL BROWN", 3.2f); yield return For(1.6f, t => { All(null, t); Room_(t); }); }
            for (int i = 0; i < words.Count && !skipped; i++)
            {
                var said = words[i];
                PrologueActor speaks = Extra(said.who), hears = said.to != null && Extra(said.to) is PrologueActor to_ ? to_ : w;
                if (speaks == null) continue;
                if (said.file == "24") sound(thud, 0.35f);
                if (said.file == "29") looks = true;
                // While nobody looks at them the father goes over to his son
                if (said.file == "34") { spots[Mascar] = FatherAt; }
                if (said.file == "39") looks = false;
                (int, float, float) from = default;
                bool chosen = false;
                yield return Line(said.who, said.text, "/Daniel/House_" + said.file, t =>
                {
                    if (said.file is "24" or "25" or "26" or "27" or "28" or "28B") backs = Mathf.MoveTowards(backs, 1f, Time.deltaTime * 0.7f); else if (said.file == "39") backs = Mathf.MoveTowards(backs, 0f, Time.deltaTime * 0.9f);
                    All(said, t);
                    // The boy himself, while his grandfather says to look at him, and at the last words about him
                    if (late && (said.file == "34" || said.file == "40" && t > 4.6f && t < 8.2f)) { Boy(t); return; }
                    if (said.file is "1" or "39" or "67" or "57" && t < 1.7f) { Room_(t); return; }
                    if (!chosen && (chosen = true)) from = Vantage(speaks, hears, all);
                    Seen_(speaks, hears, from);
                    Mind();
                });
            }
            StopCoroutine(open);
            yield return Darken(1f, 0.9f);

            // Out again, on the porch, and whoever went ahead is with them from here on
            if (story) Told.danielDone = true;
            foreach (var (who, _) in Family) if (Extra(who) != null) Leaves(who);
            Shot = null;
            Vector3 porch = On(Farm(-1.2f, 0.3f, 0.2f));
            Release();
            player.Put(porch, farm.turn - 90f);
            Face?.Invoke(farm.turn - 90f);
            if (story)
            {
                if (her) party.Join("nico", On(Farm(-0.6f, 0.3f, 1.7f)), farm.turn - 90f);
                if (son) party.Join("croxian", On(Farm(-1.0f, 0.3f, 2.9f)), farm.turn - 90f);
                if (dad) party.Join("orion", On(Farm(-0.8f, 0.3f, -1.5f)), farm.turn - 90f);
                Joined?.Invoke();
            }
            Ends(porch, farm.turn - 90f);
            Dark(1f);
            if (story)
            {
                ui.Notice(son ? "ORION BROWN" : "DANIEL BROWN", son ? "IS CROXIAN MASCAR\u2019S SON" : "IS THE ONE WHO STAYED", 5.5f, son ? "Daniel Brown raises him as his own" : "");
                Tell?.Invoke("THE SALT LANTERN", "GO BACK TO MC IRIE");
                Changed?.Invoke();
            }
            yield return Darken(0f, 0.9f);
        }

        /// <summary>What somebody does with their hands and shoulders at a line.</summary>
        void Bears(PrologueActor a, string who, Word_ said, float t)
        {
            float dt = Time.deltaTime;
            bool speaks = said != null && said.who == who;
            string n = said?.file ?? "";
            float raise = 0f, side = 6f, bend = 0f, much = 0f, right = -1f;
            if (who == Daniel)
            {
                if (speaks && n == "2") { right = 84f; }                                                          // out, he says
                else if (speaks && n is "7B" or "7" or "10" or "12B" or "12" or "28" or "28B" or "40") { raise = 34f + 7f * Mathf.Sin(t * 2.3f); side = 20f; bend = 52f; much = 1f; }
                else if (n is "24" or "25" or "26" or "27") { a.hunch += 7f; a.headPitch += 8f; }
            }
            else if (who == Mother)
            {
                if (speaks && n is "11" or "27" or "18") { raise = 30f + 6f * Mathf.Sin(t * 2.1f); side = 16f; bend = 58f; much = 1f; }
                if (n is "24" or "28" or "28B") { a.headPitch += 10f; a.hunch += 3f; }
            }
            else if (who == Reaper_)
            {
                if (n is "23" or "23B" or "24" or "29" or "31" or "36") { a.headPitch += 11f; a.hunch += 4f; }
            }
            else if (who == Mascar)
            {
                if (n is "34" or "35" or "36" or "37" or "38") right = 66f;                                         // a hand on his son's shoulder
                else if (n is "32" or "33") a.headPitch += 7f;
            }
            a.leftArm = (new Vector3(-raise, 0f, -side), new Vector3(-bend, 0f, 0f), Mathf.MoveTowards(a.leftArm.much, much, dt * 2.6f));
            a.rightArm = right > 0f ? (new Vector3(-right, 0f, 8f), new Vector3(-12f, 0f, 0f), Mathf.MoveTowards(a.rightArm.much, 1f, dt * 2.6f))
                : (new Vector3(-raise * 0.9f, 0f, side), new Vector3(-bend, 0f, 0f), Mathf.MoveTowards(a.rightArm.much, much, dt * 2.6f));
        }
    }
}
