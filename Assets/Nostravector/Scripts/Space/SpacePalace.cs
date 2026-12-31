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
    }

    /// <summary>
    /// Chapter IV, after Lord Zark's nightmare: back to Hak Chompjak V, who waits before the gate of his palace in Alphinos, on Aridaxx. From the time skip
    /// on he stands there and not in Karribassa, and whoever comes by earlier hears him say so.
    /// </summary>
    public partial class SpaceDirector
    {
        bool ToPalace => Awake4 && save.station.zarkDream && !save.station.hakPalace;
        bool summoned_;

        /// <summary>What there is to do from the nightmare on.</summary>
        string Palace_
        {
            get
            {
                if (save.station.hakPalace) return save.station.uplifted >= Uplifts.Goal ? Rim_ : save.station.UpliftsLeft;
                if (heavens.system.id != Alphinos.System_) return "Jump to Steca Prime: meet Hak Chompjak in Alphinos, on Aridaxx";
                if (on == null || on.world.id != Alphinos.World) return "Land in Alphinos, on Aridaxx";
                return Strolls_in != null ? "Meet Hak Chompjak at the gate of the palace, down the Boulevard" : "Fly to Alphinos: Hak Chompjak is waiting at the palace";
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
            ui.Notice("MAIN QUEST", "MEET HAK CHOMPJAK IN ALPHINOS", 6f, "On Aridaxx, in Steca Prime. He has dreamt of Lord Zark as well");
            Sound(ping, 0.4f, 0.8f);
        }

        IEnumerator Awaited_()
        {
            yield return Quiet_(8f);
            if (!ToPalace || Strolls_in?.id != Alphinos.City || Near_("hak", "hak", 40f)) yield break;
            ui.Notice("ALPHINOS", "THE EMPEROR IS WAITING", 5.5f, "At the gate of the palace, down the Boulevard of Emperors");
            Sound(ping, 0.4f, 0.8f);
        }

        // ------------------------------------------------------------ before the gate

        /// <summary>He and his guard. One in a frame.</summary>
        bool Holds_court()
        {
            if (!Awake4 || metroRoot == null || metro?.id != Alphinos.City || (metroRoot.TransformPoint(new Vector3(0f, 0f, Alphinos.Waits)) - feet).sqrMagnitude > 170f * 170f) return false;
            if (Puts("hak", metroRoot, new Vector3(0f, 0f, Alphinos.Waits), 0f, true, Of_(Species.Chompy, "HakChompjak"))) return true;
            for (int i = 0; i < Alphinos.Guards.Length; i++)
            {
                var (at, turn) = Alphinos.Guards[i];
                if (Who_("guard" + i) == null) return Puts("guard" + i, metroRoot, new Vector3(at.x, 0f, at.y), turn, false, Populace.Somebody("The Chompy Empire", "steca.alphinos." + i, i * 4, words, catalog).look, "weapon.spear.iron");
            }
            return false;
        }

        bool Palace_offers(ref string offer, ref Action does)
        {
            if (airborne || metro?.id != Alphinos.City || !Near_("hak", "hak", 3.6f)) return false;
            offer = "Talk to Hak Chompjak V";
            does = () => StartCoroutine(Council_());
            return true;
        }

        IEnumerator Council_()
        {
            var s = save.station;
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
