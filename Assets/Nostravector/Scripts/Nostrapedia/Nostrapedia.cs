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
            /// <summary>The one of those whom the player has anointed that this copy of it is about. See Reborn.Files.</summary>
            [NonSerialized] public string mate;
            /// <summary>What a resident looks like who has a file, for those without a body of their own (Courts.cs).</summary>
            [NonSerialized] public WandererLook look;
            public Entry Copy() => (Entry)MemberwiseClone();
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
                // What the Catharsis made of him has a file of its own, and nobody is in two of them at once
                "orion-loyal" => !Era.OrionVengeful(save) && !orion,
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
            return Courts.Files(section, save, Reborn.Files(Array.FindAll(section.entries, e => (string.IsNullOrEmpty(e.when) || e.when == "after" == later || later && Killed(e.id, save)) && Fits(e.needs)), save));
        }

        /// <summary>One of Terra Imperia whom the wanderer killed. They have no file any more once the two years are over, until Chapter IV is beaten and the dead are counted.</summary>
        static bool Killed(string entry, ExpeditionSave save) => entry is "james" or "tigris" or "malia" && Ended(save) && save.station.chosenBadly.Contains(entry);
        static bool Ended(ExpeditionSave save) => !string.IsNullOrEmpty(save?.station?.ending);

        /// <summary>
        /// Where somebody died, or null while they live. In the user's words: once Chapter IV is beaten, whoever died is marked as deceased, whatever the road. On the bad one that is nearly everybody.
        /// </summary>
        public static string Deceased(Entry entry, ExpeditionSave save)
        {
            if (!Ended(save)) return null;
            const string Carax = "In the Bastion of Carax", Throne = "In the throne room of Carax", Needle = "On Ulmira I", Hand = "By your hand";
            var s = save.station;
            bool bad = s.ending == "bad";
            string id = Mate(entry) ?? entry.id;
            if (Killed(entry.id, save)) return Hand;
            switch (entry.id)
            {
                case "zark": return s.usurper || bad ? Throne : null;
                case "taravesh": case "tajiri": case "hawthorne-catharsis": case "orion-catharsis": return Carax;
                case "draven": case "croxian-catharsis": return Needle;
                case "thomas-young": id = "orion-thomas"; break;
                // He was only ever a copy of the man
                case "darius-catharsis": return null;
            }
            if (s.slain.Contains(id)) return Throne;
            if (s.fallen.Contains(id)) return Carax;
            if (s.duelDead == id) return Needle;
            if (s.maliaTurned && id == "malia") return Carax;
            // Orion Mascar leaves nobody alive up there
            if (!bad || id == "orion") return null;
            bool leader = id is "hak" or "darius" or "vishara" or "am-grek" or "timpur" or "archamus" or "arixal";
            return leader || s.company.Contains(id) || save.party.Exists(c => c.id == id) ? Carax : null;
        }

        /// <summary>Whom of those who can come along a file is about, or null. Somebody who is still on the other side has a file of their own, which never moves.</summary>
        public static string Mate(string entry) => entry switch
        {
            "orion" or "nico" or "irie" or "nyrexia" or "khazglar" or "charon" or "kizna" or "josiah2" or "javek" or "tyrotaronus" or "sevirrus" or "hak" or "darius" or "vishara" => entry,
            "james-left" => "james-ti", "tigris-left" => "tigris", "malia-left" => "malia", "croxian-left" => "croxian", "silas-left" => "silas", "pontifex-left" => "pontifex", "sister-left" => "sister", "spawn-left" => Hatchery.Id, "thomas-young" => "orion-thomas",
            "richards" => "pbc-josiah", "chambers" => "pbc-peter", "gareth" or "gareth-suit" => "pbc-gareth", "murderhorn" => "pbc-kevin",
            _ => null
        };
        public static string Mate(Entry entry) => entry.mate ?? Mate(entry.id);

        /// <summary>What they have become beside this wanderer, or null for somebody who has never seen them do anything. Only the save that is given counts.</summary>
        public static (CompanionFile file, float at)? Moved(Entry entry, ExpeditionSave save)
        {
            string id = Mate(entry);
            if (id == null || save?.standing?.bonds == null || !save.standing.bonds.Exists(b => b.id == id) || !(CompanionFile.Get(id) is CompanionFile file)) return null;
            return (file, save.standing.Known(id).at);
        }

        /// <summary>A fact as it is in this save. Their alignment follows the chart: law and chaos stay their own, good and evil come from what they have been through.</summary>
        public static string Value(Entry entry, Fact fact, ExpeditionSave save)
        {
            if (fact.label != "Alignment" || !(Moved(entry, save) is (CompanionFile, float) who)) return fact.value;
            string now = Morals.Named(who.Item1, who.Item2);
            return now == who.Item1.nature ? fact.value : now;
        }

        /// <summary>Who a file is about. Whoever was anointed has a name of their own in every game.</summary>
        public static string Who(Entry entry, ExpeditionSave save) => entry.look != null ? entry.name : Mate(entry) is string id && CompanionFile.Anointed(id) && save?.station?.Called(id) is string own && own.Length > 0 ? own : entry.name;
        /// <summary>A line of it, with that name.</summary>
        public static string Told(Entry entry, string text, ExpeditionSave save) => !string.IsNullOrEmpty(text) && Reborn.Kind(Mate(entry)) == Hatchery.Id ? text.Replace(entry.name, Who(entry, save)) : text;

        public static string Name(Section section, ExpeditionSave save) => Courts.Name(section, save) is string own ? own : !string.IsNullOrEmpty(section.later) && Era.Skipped(save) ? section.later : section.title;

        public bool IsOpen(Entry entry, ExpeditionSave save) => declassifyAll
            || Era.Chapter(save) >= entry.chapter && (string.IsNullOrEmpty(entry.until) || (save?.station?.met.Contains(entry.until) ?? false));

        public bool IsNamed(Section section, ExpeditionSave save) => !section.secret || Array.Exists(Of(section, save), e => IsOpen(e, save));
    }
}
