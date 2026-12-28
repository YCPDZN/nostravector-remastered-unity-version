using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What Ferry/Affairs.cs looks like from space: MC Irie also gets through to whoever has left the Earth before he could ring them there, and until
    /// they have been to his table and to Daniel Brown, both are marked on the Earth, with a place to land near each of them.
    /// </summary>
    public partial class SpaceDirector
    {
        bool ToIrie => Awake4 && save.station.IrieWaits;
        bool ToDaniel => Awake4 && save.station.DanielWaits;
        bool ToAdNostra => ToIrie || ToDaniel;
        string Affair_ => ToDaniel ? "Daniel Brown" : "MC Irie";

        /// <summary>What there is to do once Josiah Williams II has come along.</summary>
        string ToPlan
        {
            get
            {
                if (save.station.IrieRings) return "Somebody is trying to reach you";
                if (save.station.Plans) return cave != null && cave.house ? Sitting : save.station.ancinFake ? Ulmira_ : Three_;
                string what = ToDaniel ? "Settle things with Daniel Brown" : save.station.danielDone ? "Go back to MC Irie" : "Meet MC Irie";
                if (InSol("earth") == null) return $"Jump to Sol: {(ToDaniel ? "Daniel Brown" : "MC Irie")} is on Earth, in South Africa";
                return ToDaniel ? $"{what}  \u00b7  land on Earth, by the farmhouse east of Ad-Nostra" : $"{what} in The Salt Lantern  \u00b7  land on Earth, by Ad-Nostra";
            }
        }

        /// <summary>The road into Ad-Nostra, or the grass in front of the farmhouse.</summary>
        Vector3 BeforeThem
        {
            get
            {
                if (!ToDaniel) return BeforeHisHouse;
                var (latitude, longitude) = Sights.Get("farm").Place(-46f, 0f);
                return HomeWorld.Way(latitude, longitude);
            }
        }

        IEnumerator Irie_rings(float after)
        {
            yield return Quiet_(after);
            // Not over the voice without a name
            while (save.station.nameless <= NamelessSays.Length && real) yield return null;
            yield return Quiet_(1f);
            if (!Awake4 || !save.station.IrieRings || leaving) yield break;
            if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
            if (party?.Mate(CompanionFile.Irie) != null) party.Leaves(CompanionFile.Irie);
            Sound(Sounds.Ring(), 0.7f);
            ui.Notice("YOUR PHONE IS RINGING", "MC IRIE", 4.4f, "From The Salt Lantern in Ad-Nostra");
            for (float t = 0f; t < 2.8f; t += Time.deltaTime) yield return null;
            for (int i = 0; i < Escape.IrieCalls.Length; i++)
            {
                if (leaving) yield break;
                bool all = i == Escape.IrieCalls.Length - 1 && save.station.CroxianSpared;
                string text = all ? Escape.WithMascars : Escape.IrieCalls[i];
                party?.Hush();
                var clip = Resources.Load<AudioClip>("Irie/Call_" + (i + 1) + (all ? "B" : ""));
                float length = clip != null ? clip.length : text.Length * 0.062f + 1.2f;
                if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
                ui.Speak("MC IRIE", text);
                for (float t = 0f; t < length + 0.45f; t += Time.deltaTime) yield return null;
            }
            save.station.irieCalled = true;
            foreach (string id in new[] { "nico", "croxian", "orion" })
                if (save.station.Ahead(id)) { party?.Steps(id); hands_.RemoveAll(h => h.id == id && !Seen_(h)); }
            Snapshot();
            ui.Notice(save.station.CroxianSpared ? "NICO, CROXIAN AND ORION" : "NICO", "GONE AHEAD TO THE FARMHOUSE", 5.5f, "They will wait for you with Daniel Brown");
            yield return Quiet_(6.5f);
            ui.Notice("MAIN QUEST", "MEET MC IRIE IN THE SALT LANTERN", 6f, "In Ad-Nostra, South Africa, on Earth");
            Sound(ping, 0.4f, 0.8f);
        }
    }
}
