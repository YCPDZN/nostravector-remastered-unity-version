using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>One person in the list.</summary>
    public class PersonItem : MenuItem
    {
        readonly Label note = new Label { pickingMode = PickingMode.Ignore };
        public Person Person { get; }

        public PersonItem(Person person, string name, string about)
        {
            Person = person;
            label = name;
            note.text = about;
            foreach (string style in new[] { "menu-item", "menu-item--small", "file-item", "person" }) AddToClassList(style);
            note.AddToClassList("person__note");
            Add(note);
        }
    }

    /// <summary>
    /// Everybody in this save. The list holds the wanderers who can be played and the residents who no longer can; each opens
    /// a page, and sending somebody into the world, or changing who a resident is, happens on a third panel.
    /// </summary>
    public class WanderersView
    {
        public readonly List<VisualElement> ListLines = new List<VisualElement>(), PageLines = new List<VisualElement>();
        public List<VisualElement> MindLines => mind.Lines;
        /// <summary>Whoever is being looked at.</summary>
        public Person Current { get; private set; }
        public TextField Words => mind.Words;
        /// <summary>The menu does these.</summary>
        public Action<Person> Opened, Played, Edited, Sending, Sent, Minded;
        public Action Created, Imports, Back;

        readonly WandererStage stage;
        readonly Action changed;
        readonly Action<VisualElement> watch;
        readonly VisualElement pageRoot;
        readonly ScrollView list = new ScrollView(ScrollViewMode.Vertical) { focusable = false };
        readonly MindForm mind;
        readonly MenuItem listBack;
        ExpeditionSave save;

        public WanderersView(VisualElement listRoot, VisualElement pageRoot, VisualElement mindRoot, WandererStage stage, Action changed, Action<VisualElement> watch)
        {
            this.pageRoot = Mobile.Rows(pageRoot);
            this.stage = stage;
            this.changed = changed;
            this.watch = watch;

            Text(listRoot, "WANDERERS", "view__title");
            list.AddToClassList("people");
            list.verticalScrollerVisibility = list.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            listRoot.Add(list);
            listBack = Item(listRoot, "BACK", "", () => Back());

            mind = new MindForm(mindRoot, () => { if (Current is Resident r) { Keep(r); Minded(r); } else Sent(Current); }, () => Back(), watch);
        }

        /// <summary>One line for the main menu.</summary>
        public static string Summary(ExpeditionSave save)
        {
            int away = save.residents.Count;
            string text = save.Wanderers == 1 ? "Change how you look, make another wanderer, or import a character." : $"{save.Wanderers} wanderers to play as.";
            return away == 0 ? text : $"{text} {away} {(away == 1 ? "resident lives" : "residents live")} in this world.";
        }

        // ------------------------------------------------------------ the list

        public void Begin(ExpeditionSave from, Person show = null)
        {
            save = from;
            list.Clear();
            ListLines.Clear();
            var add = Item(list, "NEW WANDERER", save.Wanderers >= Residents.MostWanderers ? "This save is full." : "Somebody else to play, in the same world. They start their own story.", () => { if (save.Wanderers < Residents.MostWanderers) Created(); });
            ListLines.Add(add);
            int guests = save.party.Count;
            ListLines.Add(Item(list, "IMPORT A CHARACTER", guests == 0 ? "Bring Thomas Hawthorne, Javek or Lord Sevirrus over from their own games. The Project BC characters are coming in a later update."
                : $"{string.Join(", ", save.party.Select(c => CompanionFile.Get(c.id)?.name))} {(guests == 1 ? "is" : "are")} in your party. The Project BC characters are coming in a later update.", () => Imports()));
            foreach (var w in new[] { save.Playing }.Concat(save.others))
                Row(w, $"Level {(w.growth ?? new Growth()).Level}  \u00b7  {(w.id == save.id ? "Playing now" : w.chapter > 0 ? $"Chapter {w.chapter}" : "Not started")}");
            if (save.residents.Count > 0)
            {
                Text(list, $"Living in this world  \u00b7  {save.residents.Count} / {Residents.Most}", "group");
                var now = DateTime.UtcNow;
                var lives = new ResidentLives(save.residents, save.works, save.guild);
                foreach (var r in save.residents) Row(r, $"Level {Residents.Level(r, now)}  \u00b7  {lives.Words(r, now)}").AddToClassList("person--resident");
            }
            ListLines.Add(listBack);
            Preview(show != null && Everyone().FirstOrDefault(p => p.id == show.id) is Person known ? known : save.Playing);
        }

        /// <summary>The line of whoever is being looked at.</summary>
        public VisualElement CurrentLine => ListLines.FirstOrDefault(l => l is PersonItem p && p.Person.id == Current?.id) ?? ListLines[0];

        IEnumerable<Person> Everyone() => new Person[] { save.Playing }.Concat(save.others).Concat(save.residents);

        PersonItem Row(Person person, string about)
        {
            var item = new PersonItem(person, person.look.callsign, about) { detail = person is Resident r ? new Personality(r).Summary : "" };
            item.Chosen += () => { Preview(person); Opened(person); };
            list.Add(item);
            ListLines.Add(item);
            watch(item);
            return item;
        }

        public void Reveal(VisualElement line) { if (list.Contains(line)) list.ScrollTo(line); }

        /// <summary>Stands them on the ridge.</summary>
        public void Preview(Person person)
        {
            Current = person;
            stage.Show(person.look, Morals.Dusk((person as Wanderer)?.standing?.at ?? 0f));
            changed();
        }

        // ------------------------------------------------------------ their page

        public void OpenPage()
        {
            pageRoot.Clear();
            PageLines.Clear();
            var entry = stage.Catalog[Current.look.species];
            Text(pageRoot, Current.look.callsign, "file__name");
            var facts = new List<(string, string)>();
            if (Current is Resident r)
            {
                var now = DateTime.UtcNow;
                Text(pageRoot, $"{r.alignment} {r.look.People}. Lives in this world and can never be played again.", "file__title");
                facts.Add(("Level", Residents.Level(r, now).ToString()));
                var lives = new ResidentLives(save.residents, save.works, save.guild);
                facts.Add(("Right now", lives.Words(r, now)));
                var friends = lives.Friends(r, now);
                facts.Add(("Friends", friends.Count > 0 ? string.Join(", ", friends.Select(f => Speech.Name(f.look.callsign))) : "Nobody yet"));
                facts.Add(("In the world", Ago(Residents.Away(r, now))));
                facts.Add(("From", r.look.Made ? "A world that is not on any map" : Residents.Homeworld(r.look.species)));
                facts.Add(("Personality", new Personality(r).Summary));
                Facts(facts);
                Page("PERSONALITY", "How they talk, what they love and whose side they are on.", () => Sending(r));
                Page("NAME AND LOOKS", "Their level and personality stay theirs.", () => Edited(r));
            }
            else
            {
                var w = (Wanderer)Current;
                bool playing = w.id == save.id;
                Text(pageRoot, playing ? "The wanderer you are playing." : "Waiting on the roster.", "file__title");
                facts.Add(("Species", w.look.species.ToString()));
                facts.Add((entry.homeLabel, entry.home));
                var (level, into, need) = Levels.Of((w.growth ?? new Growth()).experience);
                facts.Add(("Level", need > 0 ? $"{level}, {into} of {need} XP to the next" : $"{level}, the highest there is"));
                facts.Add(("Story", w.chapter > 0 ? $"Chapter {w.chapter}, {w.location}" : "Not started"));
                Facts(facts);
                if (!playing) Page("PLAY AS THEM", "Continue picks up their story. The one you are playing now waits here.", () => Played(w));
                Page(playing ? "LOOKS AND DIFFICULTY" : "NAME AND LOOKS", "Their species stays.", () => Edited(w));
                var send = Page("SEND INTO THE WORLD", save.CanSend ? "They live on by themselves, for good. You can meet them, but never play them again."
                    : save.others.Count == 0 ? "Somebody has to stay playable. Make another wanderer first." : "This world is full.", () => { if (save.CanSend) Sending(w); });
                send.EnableInClassList("is-unavailable", !save.CanSend);
            }
            Page("BACK", "", () => Back());
        }

        void Facts(List<(string label, string value)> facts)
        {
            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.AddToClassList("person__facts");
            foreach (var (label, value) in facts)
            {
                var row = new VisualElement { pickingMode = PickingMode.Ignore };
                row.AddToClassList("fact");
                Text(row, label, "fact__label");
                Text(row, value, "fact__value");
                box.Add(row);
            }
            pageRoot.Add(box);
        }

        MenuItem Page(string label, string detail, Action chosen)
        {
            var item = Item(pageRoot, label, detail, chosen);
            PageLines.Add(item);
            return item;
        }

        static string Ago(TimeSpan time) =>
            time.TotalDays >= 2 ? $"{(int)time.TotalDays} days" : time.TotalHours >= 2 ? $"{(int)time.TotalHours} hours" : time.TotalMinutes >= 2 ? $"{(int)time.TotalMinutes} minutes" : "Just arrived";

        // ------------------------------------------------------------ who they are

        public void OpenMind()
        {
            var resident = Current as Resident;
            mind.Open(resident != null ? "PERSONALITY" : "SEND INTO THE WORLD", Current.id, Current.look, resident?.alignment ?? (Current as Wanderer)?.standing?.Side ?? Alignment.Neutral, resident?.personality,
                resident != null ? "SAVE" : $"SEND {Current.look.callsign}", resident != null ? "They change from now on." : "For good. They can never be played again.");
        }

        public (Alignment alignment, string words) Mind => mind.Mind;

        void Keep(Resident r) => (r.alignment, r.personality) = Mind;

        // ------------------------------------------------------------ pieces

        MenuItem Item(VisualElement parent, string label, string detail, Action chosen)
        {
            var item = new MenuItem { label = label, detail = detail };
            item.AddToClassList("menu-item");
            item.AddToClassList("menu-item--small");
            item.Chosen += chosen;
            parent.Add(item);
            watch(item);
            return item;
        }

        static Label Text(VisualElement parent, string text, string style)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(style);
            parent.Add(label);
            return label;
        }
    }
}
