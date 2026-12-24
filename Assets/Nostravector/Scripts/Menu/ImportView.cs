using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// Characters from the other NOSTRAVECTOR games, who can be brought into this save. Choosing one takes them into the party or lets
    /// them go again; the one who is looked at stands on the ridge.
    /// </summary>
    public class ImportView
    {
        public const string Later = "The Project BC characters are coming in a later update.";

        class Guest : MenuItem
        {
            public readonly CompanionFile file;
            readonly Label note = new Label { pickingMode = PickingMode.Ignore };
            public string Note { set => note.text = value; }

            public Guest(CompanionFile file, string name)
            {
                this.file = file;
                label = name;
                foreach (string style in new[] { "menu-item", "menu-item--small", "file-item", "person" }) AddToClassList(style);
                note.AddToClassList("person__note");
                Add(note);
            }
        }

        public readonly List<VisualElement> Lines = new List<VisualElement>();
        /// <summary>Somebody joined or left the party.</summary>
        public Action Changed;
        /// <summary>What the lines say about themselves has changed.</summary>
        public Action Refreshed;

        readonly WandererStage stage;
        readonly Action shown;
        readonly List<Guest> guests = new List<Guest>();
        readonly Label about, nature;
        ExpeditionSave save;
        CompanionFile current;
        /// <summary>Whoever was tapped last. On a phone the first tap only looks at somebody, and the second takes them along or lets them go.</summary>
        CompanionFile tapped;

        public ImportView(VisualElement root, WandererStage stage, Action shown, Action<VisualElement> watch, Action back)
        {
            this.stage = stage;
            this.shown = shown;
            Text(root, "IMPORT A CHARACTER", "view__title");
            var rows = Mobile.Rows(root);
            foreach (var game in CompanionFile.All.Where(c => c.imported && c.here && c.Look(stage.Catalog) != null).GroupBy(c => c.game))
            {
                Text(rows, "From " + game.Key, "group");
                foreach (var file in game)
                {
                    var item = new Guest(file, file.name.ToUpperInvariant());
                    item.Chosen += () => { if (Mobile.On && tapped != file) { tapped = file; return; } Toggle(file); };
                    guests.Add(item);
                    rows.Add(item);
                    Lines.Add(item);
                    watch(item);
                }
            }
            Text(rows, "From Project BC", "group");
            var later = new Guest(null, "PROJECT BC") { Note = "Later update", detail = Later };
            later.AddToClassList("is-unavailable");
            rows.Add(later);
            Lines.Add(later);
            watch(later);

            about = Text(rows, "", "mind__note");
            about.style.marginTop = 22f;
            nature = Text(rows, "", "mind__note");
            nature.style.marginTop = 14f;

            var away = new MenuItem { label = "BACK" };
            foreach (string style in new[] { "menu-item", "menu-item--small", "files__back" }) away.AddToClassList(style);
            away.Chosen += back;
            root.Add(away);
            Lines.Add(away);
            watch(away);
        }

        Comrade Here => save.party.Find(c => c.id == current.id);

        public void Begin(ExpeditionSave from)
        {
            save = from;
            save.standing ??= new Standing();
            Stand(tapped = guests[0].file);
        }

        /// <summary>The line of somebody else was selected.</summary>
        public void Look(VisualElement line) { if (line is Guest g && g.file != null && g.file != current) Stand(g.file); }

        /// <summary>They stand on the ridge, and the text is about them.</summary>
        void Stand(CompanionFile file)
        {
            current = file;
            Refresh();
            stage.ShowGuest(current.Look(stage.Catalog), Morals.Dusk(save.standing.Known(current.id)?.at ?? 0f));
            shown();
        }

        void Toggle(CompanionFile file)
        {
            if (file != current) Stand(file);
            if (Here is Comrade here) save.party.Remove(here);
            else save.party.Add(new Comrade { id = file.id });
            Changed();
            Refresh();
        }

        void Refresh()
        {
            foreach (var g in guests)
            {
                bool here = save.party.Exists(c => c.id == g.file.id);
                g.Note = here ? "In your party" : "Not imported";
                g.detail = here ? $"{(Mobile.On ? "Tap" : "Choose")} {g.file.Him} again to let {g.file.Him} go." : $"{(Mobile.On ? $"Tap {g.file.Him} again" : $"Choose {g.file.Him}")} to bring {g.file.Him} into your party. {g.file.He} walks, works and fights beside you in the open world.";
            }
            about.text = $"{current.title}. Born {current.born}, {current.home}.\n\n{current.about}";
            // Without a bond he has seen nothing of what this wanderer does.
            float at = save.standing.Known(current.id)?.at ?? 0f;
            nature.text = $"Alignment: {char.ToUpperInvariant(Morals.Rank(at)[0])}{Morals.Rank(at).Substring(1).ToLowerInvariant()} ({Morals.Number(at)}). {current.He} starts out neutral, like you. What you do beside {current.Him} turns {current.Him} into a hero or a villain, and changes what {current.He.ToLowerInvariant()} says in a fight.";
            Refreshed?.Invoke();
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
