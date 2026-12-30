using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>A realm that the player has called into being, for a species of their own. It is their puppet from its first day.</summary>
    [Serializable]
    public class Born
    {
        /// <summary>The species, by its id; what the realm and its people are called, who rules it, and its world as "system/world".</summary>
        public string id = "", name = "", people = "", leader = "", at = "";
        public Color32 colour;
    }

    /// <summary>
    /// What becomes of the species from the Species Creator. Anybody of them can live in this world as a resident, from the beginning. Once Hak Chompjak has
    /// asked for five of them in Chapter IV they can be uplifted, each in one of the three ways he names: as crew, as a governor, or as an empire.
    /// </summary>
    public static class Uplifts
    {
        public const int Goal = 5;
        public const string Of = "kin:";

        public static bool Open(ExpeditionSave save) => save != null && (save.station?.hakPalace == true || save.chapter >= 5);
        public static int Count(ExpeditionSave save) => save?.species?.Count(k => k.path != Uplift.None) ?? 0;
        /// <summary>Hak Chompjak still waits for some of them.</summary>
        public static bool Asked(ExpeditionSave save) => save != null && save.chapter == 4 && save.station?.hakPalace == true && Count(save) < Goal;
        public static Kin Find(ExpeditionSave save, string id) => save?.species?.Find(k => k.id == id);

        /// <summary>What they are now, in a line.</summary>
        public static string Now(ExpeditionSave save, Kin kin) => kin.path switch
        {
            Uplift.Crew => $"{kin.person} is one of your crew",
            Uplift.Governor => $"{kin.person} governs a world for you",
            Uplift.Empire => $"{save.space?.state?.founded?.Find(b => b.id == kin.id)?.name ?? "Their empire"} is your puppet, under {kin.person}",
            _ => save.residents.Exists(r => r.look.made.StartsWith("k1|" + kin.name + "|", StringComparison.Ordinal)) ? "Some of them live in this world" : "Only you know them"
        };

        static void Becomes(ExpeditionSave save, Kin kin, Uplift path, string person) { kin.path = path; kin.person = person; save.station.uplifted = Count(save); }

        /// <summary>What is said when it has happened.</summary>
        public static (string small, string big, string below) Tells(ExpeditionSave save, Kin kin)
        {
            string how = Open(save) && save.chapter == 4 ? $"{Mathf.Min(Count(save), Goal)} of {Goal} species uplifted" : $"The {kin.Called} have been uplifted";
            return kin.path switch
            {
                Uplift.Crew => (kin.person.ToUpperInvariant(), "JOINS YOUR CREW", how),
                Uplift.Governor => (kin.person.ToUpperInvariant(), "GOVERNS A WORLD FOR YOU", how),
                _ => (save.space?.state?.founded?.Find(b => b.id == kin.id)?.name.ToUpperInvariant() ?? kin.Called, "AN EMPIRE RISES", $"Under {kin.person}, your puppet.  {how}")
            };
        }

        // ------------------------------------------------------------ crew

        /// <summary>One of them comes along, like every other companion. The scene has to put them there (Party.Join).</summary>
        public static string Crew(ExpeditionSave save, Kin kin, string person)
        {
            if (kin.path != Uplift.None) return null;
            Becomes(save, kin, Uplift.Crew, person);
            string id = Of + kin.id;
            if (!save.station.company.Contains(id)) save.station.company.Add(id);
            return id;
        }

        static readonly string[] Orders =
        {
            "You showed us stone, and what is in it. I will bring you some.", "I want to see what is over there. I always do.", "Back to the base. I will keep it warm.",
            "I will walk a little. We only just learned how big it all is.", "Where you go, I go.", "We used to dig holes. Now we build houses. Watch."
        };
        static readonly string[] Fights =
        {
            "Is this a fight? I have been told about these.", "It fell over. Did I do that?", "Ow. Nobody told me about this part.", "Get up, please. You are the one who knows how things work.", "We won! What do we do with that?"
        };

        /// <summary>One of the crew, as a companion like all the others. Null when there is nobody like that.</summary>
        public static CompanionFile File(ExpeditionSave save, string id)
        {
            if (id == null || !id.StartsWith(Of, StringComparison.Ordinal) || !(Find(save, id.Substring(Of.Length)) is Kin kin) || kin.path != Uplift.Crew) return null;
            if (files.TryGetValue(id, out var known) && known.name == kin.person) return known;
            bool armed = kin.Of(KinPart.Kind.Horn).Any();
            return files[id] = new CompanionFile
            {
                id = id, name = kin.person, here = true, title = $"First of the {kin.Called} to travel", home = "A world that you dreamt up", nature = "True Neutral", level = armed ? 24 : 20, arms = "weapon.spear.iron",
                about = $"One of the {kin.Called}, a species that you made and uplifted. {kin.Reads}", orders = Orders, hero = Fights, look = kin.Somebody(kin.person.ToUpperInvariant())
            };
        }
        static readonly Dictionary<string, CompanionFile> files = new Dictionary<string, CompanionFile>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Forget() => files.Clear();

        // ------------------------------------------------------------ a governor

        /// <summary>The worlds that are the player's, those without a governor first.</summary>
        public static List<(Dominion world, string name)> Worlds(ExpeditionSave save) => (save.space?.state?.worlds ?? new List<Dominion>())
            .Select(d => (d, at: Diplomacy.At(d.at))).Where(p => p.at.world != null).OrderBy(p => p.d.governor.Length).Select(p => (p.d, $"{p.at.world.name}, {p.at.system.name}")).ToList();

        /// <summary>One of them settles there, and is a resident of this world from now on.</summary>
        public static Resident Governor(ExpeditionSave save, Kin kin, string person, Dominion world)
        {
            if (kin.path != Uplift.None || world == null) return null;
            Becomes(save, kin, Uplift.Governor, person);
            var r = Residents.Made(Person.NewId(), kin.Somebody(person.ToUpperInvariant()), Alignment.Hero, $"Governs a world for the wanderer who made the {kin.Called}", DateTime.UtcNow);
            save.residents.Add(r);
            new Diplomacy(save).Appoint(world, "res:" + r.id);
            return r;
        }

        // ------------------------------------------------------------ an empire

        /// <summary>Worlds that belong to nobody, the nearest first.</summary>
        public static List<(string at, string name, string about)> Homes(ExpeditionSave save, int most = 12)
        {
            var d = new Diplomacy(save);
            var here = Galaxy.Get(save.space?.system ?? "") ?? Galaxy.Sol;
            return Galaxy.Systems.OrderBy(s => (s.x - here.x) * (s.x - here.x) + (s.y - here.y) * (s.y - here.y)).SelectMany(s => s.worlds.Where(w => d.Free(s, w)).Select(w => (Diplomacy.Key(s, w), $"{w.name}, {s.name}", w.type ?? ""))).Take(most).ToList();
        }

        public static Born Empire(ExpeditionSave save, Kin kin, string leader, string name, string at)
        {
            var (s, w) = Diplomacy.At(at);
            var d = new Diplomacy(save);
            if (kin.path != Uplift.None || !d.Free(s, w)) return null;
            Becomes(save, kin, Uplift.Empire, leader);
            Color.RGBToHSV(kin.skin, out float h, out float sat, out _);
            var born = new Born { id = kin.id, name = name, people = kin.Called, leader = leader, at = at, colour = Color.HSVToRGB(h, Mathf.Max(sat, 0.45f), 0.92f) };
            d.Raise(born);
            return born;
        }
    }
}
