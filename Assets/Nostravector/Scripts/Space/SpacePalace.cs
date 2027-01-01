using System;
using System.Collections;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What Hak Chompjak V says in Alphinos in Chapter IV. The words and the recordings are those of the browser game.</summary>
    public static class Alphinos
    {
        public const string City = "alphinos", System_ = "steca", World = "aridaxx";
        /// <summary>Where he waits: before the gate of the palace, in metres north of the middle of the city, and his guards.</summary>
        public const float Waits = 76.6f;
        public static readonly (Vector2 at, float turn)[] Guards = { (new Vector2(-4.4f, 73.6f), 0f), (new Vector2(4.4f, 73.6f), 0f), (new Vector2(-3.6f, 86f), 90f), (new Vector2(3.6f, 86f), -90f) };

        static Erisconos.Line H(string recording, string text) => new Erisconos.Line { who = "hak", text = text, recording = "Hak/" + recording };
        /// <summary>The first time that they see each other again.</summary>
        public static readonly Erisconos.Line[] Years =
        {
            H("Years_1", "Two years, wanderer. They told me you were dead. I have learned not to believe that sort of thing about the people who matter."),
            H("Years_2", "The Catharsis took every Grek world while you slept. Alphinos still stands, and I mean to keep it that way.")
        };
        /// <summary>After Lord Zark's nightmare: what he asks of them.</summary>
        public static readonly Erisconos.Line[] Peoples =
        {
            H("Peoples_1", "So. He came to you as well. Zark sits on his throne on Carax and laughs at every one of us. He is right to. We cannot beat him as we are."),
            H("Peoples_2", "His brood is a million claws with one mind behind them. Ours must be many minds, many peoples, standing together."),
            H("Peoples_3", "The Chompy Empire was not built by Emperors alone. It was built by every people who chose to stand beside us."),
            H("Peoples_4", "You have a gift, wanderer. I have seen the creatures you dream up and breathe life into. Make five of them. Five new peoples."),
            H("Peoples_5", "Then uplift them. Give them minds, tools, the stars. Some will fight at your side. Some will govern your worlds while you are away."),
            H("Peoples_6", "And some will build empires of their own, under any name you give them, and fly your banner. A puppet empire is still an empire, and Zark will have to count it."),
            H("Peoples_7", "Five species, wanderer. Uplift them, and then we talk about Carax.")
        };
        public static readonly Erisconos.Line[] Again = { Peoples[1], Peoples[6] };

        /// <summary>Back from Xonexi, with the leaders beside him, while Orion Mascar is out there and wants their life: the last chance to do something about him.</summary>
        public static readonly Erisconos.Line[] NotYet =
        {
            H("Ready_1", "Wanderer. And Tyrotaronus with you? Then the old stories are true, and the end is close."),
            H("Ready_2", "We are all here: Archamus, Am-Grek, Darius, Vishara, Timpur. The fleets will sail for Carax on your word."),
            H("Ready_3", "But I don\u2019t think it\u2019s time to go into Carax. Not yet. Orion Mascar is still out there, burning worlds as he goes."),
            H("Ready_4", "Leave him loose behind us and whatever we win on Carax, he will take from us after. Every world he has burned says the same."),
            H("Ready_5", "Hunt him down first and finish it. Or go now, if you must, but go knowing what you leave behind you.")
        };
        /// <summary>And when there is nothing in the way.</summary>
        public static readonly Erisconos.Line[] Ready =
        {
            H("Ready_6", "Wanderer. And Tyrotaronus too. I never thought I would see the Vector of Neutrality walk beside anyone."),
            H("Ready_7", "Archamus, Am-Grek, Darius, Vishara, Timpur, and the Chompy Empire behind them. Everyone still standing is standing here."),
            H("Ready_8", "Two years we have waited for this. Two years with the Catharsis on our doorstep."),
            H("Ready_9", "Lord Zark sits on his throne on Carax, and he thinks no one is coming for him.")
        };
        /// <summary>The user has written these for this version: the path of no return begins at Ulmira I, and Carax comes right after it.</summary>
        public static readonly Erisconos.Line[] Ulmira =
        {
            H("Ulmira_1", "I\u2019m ready. But the road to Carax runs through Ulmira. We break that first."),
            H("Ulmira_2", "Once you leave for Ulmira, there is no turning back. When it falls, we go straight for Zark.")
        };
        public static readonly Erisconos.Line[] Settled = Ready.Skip(2).Concat(Ulmira).ToArray(), All = Ready.Concat(Ulmira).ToArray(), Asks = { NotYet[4] };

        /// <summary>The other leaders, on both sides of him and a step behind. What they say is the browser game's; it has no recordings.</summary>
        public static readonly (string id, string name, string caps, Species species, string person, Vector2 at, float turn, string says)[] Leaders =
        {
            ("archamus", "Archamus", "ARCHAMUS", Species.Grek, "Archamus", new Vector2(-2.5f, 74.5f), 8f, "When you go to Carax, I go with you. I have waited longer for this than you can imagine."),
            ("darius", "Darius Ancin", "DARIUS ANCIN", Species.Human, "DariusAncin", new Vector2(2.2f, 75.5f), -8f, "Earth\u2019s fleet is fuelled and waiting, wanderer. Say the word."),
            ("amgrek", "Am-Grek", "AM-GREK", Species.Grek, "AmGrek", new Vector2(-4.6f, 76.3f), 16f, "Carax was ours before it was theirs. The Grek will take it back, and Zark will watch us do it."),
            ("vishara", "Vishara Erisconos", "VISHARA ERISCONOS", Species.Erisian, "Vishara", new Vector2(4.0f, 76.3f), -16f, "Eris stands with you. My sister would have wanted to be here for this."),
            ("timpur", "Timpur IV", "TIMPUR IV", Species.Taredesiban, "TimpurIV", new Vector2(5.9f, 77.5f), -24f, "The Republic of Timpur has never gone to war for anyone else\u2019s cause. For this one, we will make an exception.")
        };
        /// <summary>And Vishara, if her sister travels with them.</summary>
        public const string WithSister = "Eris stands with you, and so does my sister. Bring her back to me.";
    }

    /// <summary>
    /// Chapter IV, after Lord Zark's nightmare: back to Hak Chompjak V, who waits before the gate of his palace in Alphinos, on Aridaxx. From the time skip
    /// on he stands there and not in Karribassa, and whoever comes by earlier hears him say so. After Xonexi he is there once more, with all the other leaders:
    /// Ulmira I comes next, and there is no way back from it. If Orion Mascar is alive and after them, he asks them to see to him first.
    /// </summary>
    public partial class SpaceDirector
    {
        bool ToPalace => ToPeoples || ToLeaders;
        bool ToPeoples => Awake4 && save.station.zarkDream && !save.station.hakPalace;
        bool ToLeaders => Awake4 && save.station.LeadersWait;
        bool summoned_;

        /// <summary>What there is to do from the nightmare on.</summary>
        string Palace_
        {
            get
            {
                if (Tower) return Carax_goal;
                if (ToUlmira) return Ulmira_goal;
                if (ToCarax) return heavens.system.id == Pinnacle.Next ? "Open the map and choose Sagittarius A*: Lord Zark is waiting on Carax" : Mobile.On ? "Warp to Carax  \u00b7  open the map" : "Warp to Carax  \u00b7  M opens the map";
                if (!ToPalace) return save.station.uplifted >= Uplifts.Goal ? Rim_ : save.station.UpliftsLeft;
                if (heavens.system.id != Alphinos.System_) return $"Jump to Steca Prime: {(ToLeaders ? "go back to" : "meet")} Hak Chompjak in Alphinos, on Aridaxx";
                if (on == null || on.world.id != Alphinos.World) return "Land in Alphinos, on Aridaxx";
                return Strolls_in != null ? (ToLeaders ? "Hak Chompjak and the leaders are at the gate of the palace, down the Boulevard" : "Meet Hak Chompjak at the gate of the palace, down the Boulevard") : "Fly to Alphinos: Hak Chompjak is waiting at the palace";
            }
        }

        /// <summary>It is told once each time that the scene begins, and not over the nightmare or what Orion Mascar has to show.</summary>
        IEnumerator Summons_(float after)
        {
            if (summoned_ || !ToPalace) yield break;
            summoned_ = true;
            yield return Quiet_(after);
            bool Busy() => Dreamt || dreaming_ || scripted || ToLesson || learning_ || lesson != null || attends;
            bool waited = false;
            while (ToPalace && Busy()) { waited = true; yield return null; }
            if (waited) yield return Quiet_(9f);
            // In front of him already
            if (!ToPalace || leaving || Who_("hak") != null) yield break;
            if (ToLeaders) ui.Notice("MAIN QUEST", "GO BACK TO HAK CHOMPJAK", 6f, "In Alphinos, on Aridaxx. The leaders of the galaxy are with him");
            else ui.Notice("MAIN QUEST", "MEET HAK CHOMPJAK IN ALPHINOS", 6f, "On Aridaxx, in Steca Prime. He has dreamt of Lord Zark as well");
            Sound(ping, 0.4f, 0.8f);
        }

        IEnumerator Awaited_()
        {
            yield return Quiet_(8f);
            if (!ToPalace || Strolls_in?.id != Alphinos.City || Near_("hak", "hak", 40f)) yield break;
            ui.Notice("ALPHINOS", ToLeaders ? "THEY ARE ALL WAITING" : "THE EMPEROR IS WAITING", 5.5f, "At the gate of the palace, down the Boulevard of Emperors");
            Sound(ping, 0.4f, 0.8f);
        }

        // ------------------------------------------------------------ before the gate

        /// <summary>He, whoever stands with him, and his guard. One in a frame.</summary>
        bool Holds_court()
        {
            if (!Awake4 || metroRoot == null || metro?.id != Alphinos.City || (metroRoot.TransformPoint(new Vector3(0f, 0f, Alphinos.Waits)) - feet).sqrMagnitude > 170f * 170f) return false;
            if (Puts("hak", metroRoot, new Vector3(0f, 0f, Alphinos.Waits), 0f, true, Of_(Species.Chompy, "HakChompjak"))) return true;
            if (save.station.taroBack)
                foreach (var l in Alphinos.Leaders) if (Puts(l.id, metroRoot, new Vector3(l.at.x, 0f, l.at.y), l.turn, true, Of_(l.species, l.person))) return true;
            for (int i = 0; i < Alphinos.Guards.Length; i++)
            {
                var (at, turn) = Alphinos.Guards[i];
                // They make room
                if (save.station.taroBack && at.y < Alphinos.Waits) at = new Vector2(at.x * 2.1f, at.y + 5f);
                if (Who_("guard" + i) == null) return Puts("guard" + i, metroRoot, new Vector3(at.x, 0f, at.y), turn, false, Populace.Somebody("The Chompy Empire", "steca.alphinos." + i, i * 4, words, catalog).look, "weapon.spear.iron");
            }
            return false;
        }

        bool Palace_offers(ref string offer, ref Action does)
        {
            if (airborne || metro?.id != Alphinos.City) return false;
            float Off_(string id) => Who_(id) is Figure f ? Flat(f.actor.ground - feet).magnitude : 999f;
            foreach (var l in Alphinos.Leaders)
                if (Off_(l.id) < Mathf.Min(2.8f, Off_("hak")) && !Array.Exists(Alphinos.Leaders, o => Off_(o.id) < Off_(l.id)))
                {
                    offer = "Talk to " + l.name;
                    does = () => StartCoroutine(Stands_by(l.id));
                    return true;
                }
            if (!Near_("hak", "hak", 3.6f)) return false;
            offer = "Talk to Hak Chompjak V";
            does = () => StartCoroutine(Council_());
            return true;
        }

        IEnumerator Council_()
        {
            var s = save.station;
            if (s.taroBack) { yield return Leaders_(); yield break; }
            bool quest = ToPalace, first = !save.growth.told.Contains("hak.years");
            var lines = quest ? first ? Alphinos.Years.Concat(Alphinos.Peoples).ToArray() : Alphinos.Peoples : s.hakPalace ? Alphinos.Again : Alphinos.Years;
            Attends(true);
            speaks = Who_("hak");
            Faces(speaks);
            foreach (var line in lines) yield return Utters(line, line.recording switch
            {
                "Hak/Years_1" => 9, "Hak/Peoples_1" => 0, "Hak/Peoples_2" => 5, "Hak/Peoples_3" => 8, "Hak/Peoples_4" => 3, "Hak/Peoples_5" => 2, "Hak/Peoples_6" => 6, _ => 1
            });
            Attends(false);
            if (first) save.growth.told.Add("hak.years");
            if (!quest) { Snapshot(); yield break; }
            s.hakPalace = true;
            Told_("hakPalace", 300f);
            Sound(ping, 0.5f, 0.7f);
            ui.Notice("MAIN QUEST COMPLETE", "YOU MET HAK CHOMPJAK IN ALPHINOS", 6.5f, "He wants five new peoples at your side, and then he will talk about Carax");
            Snapshot();
            StartCoroutine(Tasks_(8f));
        }

        /// <summary>One of the others, in a sentence.</summary>
        IEnumerator Stands_by(string who)
        {
            var l = Array.Find(Alphinos.Leaders, o => o.id == who);
            Attends(true);
            speaks = Who_(who);
            Faces(speaks);
            yield return Utters(new Erisconos.Line { who = who, text = who == "vishara" && save.station.nyrexia ? Alphinos.WithSister : l.says, recording = "" }, 1);
            Attends(false);
        }

        /// <summary>After Xonexi: is it time? Whoever has Orion Mascar after them is asked that as well.</summary>
        IEnumerator Leaders_()
        {
            var s = save.station;
            bool orion = !s.hakWar && s.OrionEmbittered, warned = s.hakWarned;
            Attends(true);
            speaks = Who_("hak");
            Faces(speaks);
            foreach (var line in s.hakWar ? Alphinos.Ulmira : orion ? warned ? Alphinos.Asks : Alphinos.NotYet : warned ? Alphinos.Settled : Alphinos.All) yield return Utters(line, Angle_(line));
            if (s.hakWar || !attends) { Attends(false); yield break; }
            if (orion)
            {
                folk.Hush();
                folk.Skip(false);
                answer = null;
                angleOf = 1; saidFor = 0f;
                askedAt = Time.unscaledTime;
                folk.Ask("Hak Chompjak V", Royal, "Orion Mascar is still alive  \u00b7  this is the last chance to stop him", Alphinos.NotYet[4].text,
                    ("We hunt Orion Mascar down first.", () => answer = true), ("No. We go to Ulmira now, and leave him behind us.", () => answer = false));
                while (answer == null && attends) yield return null;
                folk.StopTalking();
                if (answer == null) { Attends(false); yield break; }
                // The press that chose is over
                yield return null;
                if (answer == true)
                {
                    Attends(false);
                    s.hakWarned = true;
                    Sound(ping, 0.5f, 0.7f);
                    ui.Notice("MAIN QUEST", "STOP ORION MASCAR", 6f, "Then come back to Hak Chompjak in Alphinos");
                    Snapshot();
                    yield break;
                }
                skipped_ = false;
                folk.Skip(true);
                foreach (var line in Alphinos.Ulmira) yield return Utters(line, Angle_(line));
            }
            Attends(false);
            s.hakWar = true;
            Told_("hakWar", 600f);
            Sound(ping, 0.5f, 0.7f);
            ui.Notice("MAIN QUEST COMPLETE", "THE GALAXY STANDS WITH YOU", 6.5f, "Set a course for Ulmira Hollow when you are ready. There is no way back from it");
            Snapshot();
        }

        static int Angle_(Erisconos.Line line) => line.recording switch
        {
            "Hak/Ready_1" or "Hak/Ready_6" => 0, "Hak/Ready_2" or "Hak/Ready_7" => 10, "Hak/Ready_3" or "Hak/Ready_9" => 5, "Hak/Ready_4" => 6, "Hak/Ready_8" => 8, "Hak/Ulmira_2" => 5, _ => 1
        };

        // ------------------------------------------------------------ on the glass

        /// <summary>On foot.</summary>
        void PalaceMark(Vector3 from)
        {
            if (!ToPalace || on == null || on.world.id != Alphinos.World) return;
            if (Who_("hak") is Figure h)
            {
                float to = (h.actor.ground - from).magnitude;
                if (to > 6f) ui.Mark(view, h.Face + new Vector3(0f, 0.8f, 0f), "HAK CHOMPJAK", Metres(to), Gold);
                return;
            }
            var m = Metropolis.On(Alphinos.World);
            var at = metroRoot != null && metro == m ? metroRoot.TransformPoint(new Vector3(0f, 5f, Alphinos.Waits)) : transform.rotation * (Vector3)(float3)(MiddleOf(m, on) - here);
            ui.Mark(view, at, "HAK CHOMPJAK  \u00b7  THE PALACE", Metres((at - from).magnitude), Gold);
        }

        /// <summary>In flight.</summary>
        void PalaceMark(Action<double3, float, string, Color> mark)
        {
            if (!ToPalace || heavens.system.id != Alphinos.System_) return;
            var (m, b, _) = GreatCity();
            if (m != null && m.id == Alphinos.City) Leads(mark, b, m.way, MiddleOf(m, b), "Alphinos  \u00b7  Hak Chompjak", Gold);
        }
    }
}
