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
        public readonly List<VisualElement> ListLines = new List<VisualElement>(), PageLines = new List<VisualElement>(), MindLines = new List<VisualElement>();
        /// <summary>Whoever is being looked at.</summary>
        public Person Current { get; private set; }
        public TextField Words { get; }
        /// <summary>The menu does these.</summary>
        public Action<Person> Opened, Played, Edited, Sending, Sent, Minded;
        public Action Created, Imports, Back;

        static readonly string[] Alignments = { "Hero", "Neutral", "Villain" };
        static readonly string[] AlignmentNotes =
        {
            "Looks out for others, and for you.", "Keeps to their own business.", "Taunts, argues and picks fights with heroes. Never harms you."
        };

        readonly WandererStage stage;
        readonly Action changed;
        readonly Action<VisualElement> watch;
        readonly VisualElement pageRoot;
        readonly ScrollView list = new ScrollView(ScrollViewMode.Vertical) { focusable = false };
        readonly VisualElement ideas = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly Label mindTitle, mindNote, reading;
        readonly ChipRow alignmentRow;
        readonly MenuItem listBack, mindConfirm;
        ExpeditionSave save;
        Alignment alignment = Alignment.Neutral;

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

            var mindPanel = mindRoot;
            mindRoot = Mobile.Rows(mindPanel);
            mindTitle = Text(mindRoot, "", "view__title");
            mindNote = Text(mindRoot, "", "mind__note");
            Words = new TextField { multiline = true, maxLength = 400 };
            Words.AddToClassList("mind__words");
            Words.RegisterValueChangedCallback(_ => Read());
            if (!Mobile.On) Words.RegisterCallback<PointerEnterEvent>(_ => Words.Focus());
            mindRoot.Add(Words);
            watch(Words);
            ideas.AddToClassList("ideas");
            foreach (string idea in Personality.Ideas)
            {
                var chip = Text(ideas, idea, "chip");
                chip.AddToClassList("idea");
                chip.pickingMode = PickingMode.Position;
                chip.RegisterCallback<ClickEvent>(_ =>
                {
                    string before = Words.value.Trim().TrimEnd('.', ',');
                    Words.value = before.Length > 0 ? $"{before}, {idea}" : idea;
                    AudioDirector.Instance?.Play(Cue.Adjust);
                });
            }
            mindRoot.Add(ideas);
            alignmentRow = new ChipRow("Alignment", "", Alignments, () => (int)alignment, v => { alignment = (Alignment)v; Read(); });
            mindRoot.Add(alignmentRow);
            watch(alignmentRow);
            reading = Text(mindRoot, "", "mind__reading");
            mindConfirm = Item(mindPanel, "", "", () => { if (Current is Resident r) { Keep(r); Minded(r); } else Sent(Current); });
            MindLines.AddRange(new VisualElement[] { Words, alignmentRow, mindConfirm, Item(mindPanel, "BACK", "", () => Back()) });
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
                Text(pageRoot, $"{r.alignment} {r.look.species}. Lives in this world and can never be played again.", "file__title");
                facts.Add(("Level", Residents.Level(r, now).ToString()));
                var lives = new ResidentLives(save.residents, save.works, save.guild);
                facts.Add(("Right now", lives.Words(r, now)));
                var friends = lives.Friends(r, now);
                facts.Add(("Friends", friends.Count > 0 ? string.Join(", ", friends.Select(f => Speech.Name(f.look.callsign))) : "Nobody yet"));
                facts.Add(("In the world", Ago(Residents.Away(r, now))));
                facts.Add(("From", Residents.Homeworld(r.look.species)));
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
            string name = Speech.Name(Current.look.callsign);
            mindTitle.text = resident != null ? "PERSONALITY" : "SEND INTO THE WORLD";
            mindNote.text = $"Describe {name} in your own words, or {(Mobile.On ? "tap" : "click")} some ideas. Put a catchphrase in quotes.";
            alignment = resident?.alignment ?? (Current as Wanderer)?.standing?.Side ?? Alignment.Neutral;
            Words.SetValueWithoutNotify(resident?.personality ?? "");
            mindConfirm.label = resident != null ? "SAVE" : $"SEND {Current.look.callsign}";
            mindConfirm.detail = resident != null ? "They change from now on." : "For good. They can never be played again.";
            alignmentRow.Refresh();
            Read();
        }

        public (Alignment alignment, string words) Mind => (alignment, Words.value.Trim());

        void Keep(Resident r) => (r.alignment, r.personality) = Mind;

        void Read()
        {
            alignmentRow.Refresh();
            alignmentRow.Detail = AlignmentNotes[(int)alignment];
            reading.text = "They read as: " + new Personality(Current.id, alignment, Words.value).Summary + (Loyalists.Reading(Current.look.species, Words.value) is string sworn ? " " + sworn : "");
        }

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
