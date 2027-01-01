using System;
using System.Collections.Generic;
using System.Linq;

namespace Nostravector
{
    /// <summary>
    /// Files on residents, in Chapter V: who leads what is left of Terra Imperia and of the Catharsis, and, for as long as it stands, the court of the Terran Empire. They come first in the
    /// section about Terra Imperia, which is called after the empire then.
    /// </summary>
    public static class Courts
    {
        static bool About(Nostrapedia.Section section) => section.title == "Terra Imperia";

        public static string Name(Nostrapedia.Section section, ExpeditionSave save) => About(section) && Era.Chapter(save) >= 5 && save.space?.state?.empires?.Exists(e => e.kind == "terran") == true ? "The Terran Empire" : null;

        public static Nostrapedia.Entry[] Files(Nostrapedia.Section section, ExpeditionSave save, Nostrapedia.Entry[] entries)
        {
            if (!About(section) || Era.Chapter(save) < 5 || save.residents == null || !(save.space?.state?.empires is { Count: > 0 } empires)) return entries;
            var d = new Diplomacy(save);
            var all = new List<Nostrapedia.Entry>();
            foreach (var e in empires.Where(e => e.kind.Length > 0).OrderBy(e => e.kind == "terran" ? 0 : e.kind == "imperia" ? 1 : 2))
            {
                var folk = d.Folk(e);
                int most = e.kind == "terran" ? 6 : e.kind == "imperia" && empires.Exists(o => o.kind == "terran") ? 1 : e.kind == "imperia" ? 6 : 1;
                for (int i = 0; i < folk.Count && i < most; i++) all.Add(Written(d, save, e, folk[i], i));
            }
            return all.Count == 0 ? entries : all.Concat(entries).ToArray();
        }

        static Nostrapedia.Entry Written(Diplomacy d, ExpeditionSave save, Empire e, Resident r, int place)
        {
            string name = Speech.Name(r.look.callsign);
            bool she = r.look.gender == Gender.Female, over = e.kind == "terran";
            string He = she ? "She" : "He", his = she ? "her" : "his", him = she ? "her" : "him";
            var f = Faction.Get(e.id);
            var head = d.Ruler(e);
            string chief = head != null ? Speech.Name(head.look.callsign) : e.leader;
            string title = place == 0 ? over ? (she ? "Empress" : "Emperor") + " of the Terran Empire" : e.kind == "imperia" ? "Grand Imperarch of the Terra Imperia Remnants" : "Herald of the Catharsis Remnants"
                : (place <= 2 ? "Deputy of " : "Pontifex of ") + (over ? "the Terran Empire" : "the Terra Imperia Remnants");
            var facts = new List<Nostrapedia.Fact>();
            void Fact(string label, string value) { if (!string.IsNullOrEmpty(value)) facts.Add(new Nostrapedia.Fact { label = label, value = value }); }
            Fact("Species", r.look.People);
            Fact("Level", Residents.Level(r, DateTime.UtcNow).ToString());
            Fact("Realm", f != null ? d.NameOf(f) : e.name);
            if (place == 0 && f != null) { Fact("Capital", over ? "New London, Earth" : d.Seat(f)); Fact("Worlds", d.Holds(f).Count.ToString()); }
            if (place == 0 && f != null && d.Under(f) is Tie { terms: Terms.Vassal } tie && Faction.Get(tie.under) is Faction o) Fact("Answers to", $"{d.NameOf(o)}, as its puppet");
            if (over && place == 0) Fact("Renamed", save.space.state.rim && save.space.state.dranvamus ? "The Milky Way, now the Plazith Rim, and Andromeda, now the Dranvamus Galaxy" : save.space.state.rim ? "The Milky Way, now the Plazith Rim" : save.space.state.dranvamus ? "Andromeda, now the Dranvamus Galaxy" : "");
            var text = new List<string>();
            if (place > 0) text.Add($"{name} {(over ? $"went along to New London when {chief} took the House of Commons, and was given {(place <= 2 ? "a desk beside the throne" : "a mace and a burning heart")} for it." : $"stayed when everything else fell apart, and {chief} leans on {him} more than either of them says.")}");
            else if (over)
            {
                text.Add($"{name} lived among everybody else, as one more resident of this galaxy, and believed in Terra Imperia when there was nothing left of it. Then {(she ? "she" : "he")} led its Remnants to war on the Human Federation of Sol, and won.");
                text.Add($"Thomas Hawthorne wanted the chair in the House of Commons all his life. {He} walked in by the front door, {(save.station.usurper ? "sent the council of the Federation home" : "sent Darius Ancin into exile")}, and found the title of Grand Imperarch too small. {He} gave it to somebody who stayed behind, and had a new one made.");
                if (save.space.state.rim) text.Add($"After Carax had fallen {(she ? "she" : "he")} signed a decree of a single line. The galaxy is called the Plazith Rim in it, and it will be for as long as {his} flag flies over Carax.");
                if (save.space.state.dranvamus) text.Add($"Alt-Zerry, the frozen world beside the black hole of Andromeda, was enough for a second one: on {his} maps that galaxy is the Dranvamus Galaxy.");
            }
            else if (e.kind == "imperia")
            {
                text.Add("Once Thomas Hawthorne was dead for good there were no orders any more. Most of those who had followed him took off the uniform, and the rest went as far from Sol as the map reaches.");
                text.Add($"{name} leads them. They have nothing against you. {(d.Under(f) != null ? $"When the others went to New London {(she ? "she" : "he")} would not go, and now {his} people are a puppet of the empire that they made." : "What they want, apart from being left alone, is a question that they argue about every evening.")}");
            }
            else
            {
                text.Add("The voice stopped when the throne in Carax fell. Some of those who had listened to it woke up in the middle of a war and could not say how they had got there. Others still get up at night and wait for it.");
                text.Add($"{name} gathers them. {He} says that somebody has to remember what the Catharsis was, or it comes back. Nobody has asked {him} yet what happens if it does.");
            }
            if (!string.IsNullOrWhiteSpace(r.personality)) text.Add($"In their file, in somebody\u2019s handwriting: \u201c{r.personality.Trim()}\u201d");
            return new Nostrapedia.Entry
            {
                id = "court-" + r.id, name = name, title = title, chapter = 5, look = r.look, facts = facts.ToArray(), text = text.ToArray(),
                stance = over ? "Earth first, and then everything else." : e.kind == "imperia" ? "Lost the war, and has not decided yet what that means." : "Quiet, and listening."
            };
        }
    }
}
