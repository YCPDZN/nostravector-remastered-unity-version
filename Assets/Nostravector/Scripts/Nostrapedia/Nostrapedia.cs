using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Every file on every character, and the chapter that opens it. Written in Data/Nostrapedia.json.</summary>
    public class Nostrapedia : ScriptableObject
    {
        [Serializable]
        public struct Fact
        {
            public string label, value;
        }

        [Serializable]
        public class Entry
        {
            public string id, name, title;
            [Tooltip("The file stays redacted until the save reaches this chapter.")] public int chapter = 1;
            public WandererBody body;
            [Tooltip("before: only until the two years of Chapter IV are over. after: only from then on. Empty for always.")] public string when;
            [Tooltip("orion: only if Orion Mascar was killed after his son. croxian-taken: only if his son was killed at Janira Prime. orion-loyal, orion-vengeful and orion-reigns: he is their friend; his son is dead and he serves Hawthorne; he is the Grand Imperarch himself. hawthorne-reigns: until then. gareth and gareth-turned: Gareth Williams, before and after he has become a villain. left-james: only once James Brown has left Terra Imperia, and stays-james: only until then; the same for tigris, malia, croxian and silas. ancin-turned: Darius Ancin while he is with the Catharsis, and ancin-loyal at any other time.HawthorneBack is set. Empty for always.")] public string needs;
            [Tooltip("The file also stays redacted until this one has been met: StationProgress.met. Empty for always.")] public string until;
            public string stance;
            public Fact[] facts = Array.Empty<Fact>();
            public string[] text = Array.Empty<string>();
        }

        [Serializable]
        public class Section
        {
            public string title;
            [Tooltip("What it is called once the two years of Chapter IV are over. Empty if nothing changes.")] public string later;
            [Tooltip("Hides the section's own name too, until one of its files opens.")] public bool secret;
            public Entry[] entries = Array.Empty<Entry>();
        }

        [Tooltip("Opens every file whatever the chapter, in the Editor and in builds. Untick it to redact them again.")] public bool declassifyAll;
        public Section[] sections = Array.Empty<Section>();

        /// <summary>The files a section holds at this point of the story: Terra Imperia is the Catharsis later on, and some of its people are not who they were.</summary>
        public Entry[] Of(Section section, ExpeditionSave save)
        {
            bool later = Era.Skipped(save), orion = Era.OrionTaken(save), turned = CompanionFile.Get("pbc-gareth")?.Turned ?? false;
            bool Fits(string needs) => needs switch
            {
                null or "" => true,
                "orion" => orion,
                "croxian-taken" => Era.CroxianTaken(save),
                "orion-loyal" => !Era.OrionVengeful(save),
                "orion-vengeful" => Era.OrionVengeful(save) && !Era.OrionReigns(save),
                "orion-reigns" => Era.OrionReigns(save),
                "hawthorne-reigns" => !Era.OrionReigns(save),
                "ancin-loyal" => !Era.AncinTurned(save),
                "ancin-turned" => Era.AncinTurned(save),
                "gareth" => !turned,
                "gareth-turned" => turned,
                _ when needs.StartsWith("left-") => Era.Left(save, needs.Substring(5)),
                _ when needs.StartsWith("stays-") => !Era.Left(save, needs.Substring(6)),
                _ => true
            };
            return Array.FindAll(section.entries, e => (string.IsNullOrEmpty(e.when) || e.when == "after" == later) && Fits(e.needs));
        }

        public static string Name(Section section, ExpeditionSave save) => !string.IsNullOrEmpty(section.later) && Era.Skipped(save) ? section.later : section.title;

        public bool IsOpen(Entry entry, ExpeditionSave save) => declassifyAll
            || Era.Chapter(save) >= entry.chapter && (string.IsNullOrEmpty(entry.until) || (save?.station?.met.Contains(entry.until) ?? false));

        public bool IsNamed(Section section, ExpeditionSave save) => !section.secret || Array.Exists(Of(section, save), e => IsOpen(e, save));
    }
}
