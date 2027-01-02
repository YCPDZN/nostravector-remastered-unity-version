using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Who somebody is: a few words about them, ideas for those, and whose side they are on. The main menu and the pause menu both have it.</summary>
    public class MindForm
    {
        public readonly List<VisualElement> Lines = new List<VisualElement>();
        public TextField Words { get; }

        static readonly string[] Alignments = { "Hero", "Neutral", "Villain" };
        static readonly string[] AlignmentNotes =
        {
            "Looks out for others, and for you.", "Keeps to their own business.", "Taunts, argues and picks fights with heroes. Never harms you."
        };

        readonly Label title, note, reading;
        readonly ChipRow alignmentRow, groupRow;
        /// <summary>Ideas that only suit a woman.</summary>
        readonly List<VisualElement> hers = new List<VisualElement>();
        WandererLook look;
        readonly List<VisualElement> groups = new List<VisualElement>();
        int group;
        readonly MenuItem confirm;
        Alignment alignment = Alignment.Neutral;
        string id = "";
        Species species;

        /// <param name="watch">Is told of every line that can be selected.</param>
        public MindForm(VisualElement panel, Action confirmed, Action back, Action<VisualElement> watch)
        {
            var root = Mobile.Rows(panel);
            title = Text(root, "", "view__title");
            note = Text(root, "", "mind__note");
            Words = new TextField { multiline = true, maxLength = 400 };
            Words.AddToClassList("mind__words");
            Words.RegisterValueChangedCallback(_ => Read());
            if (!Mobile.On) Words.RegisterCallback<PointerEnterEvent>(_ => Words.Focus());
            root.Add(Words);
            groupRow = new ChipRow("Ideas", "", Array.ConvertAll(Personality.IdeaGroups, g => g.name), () => group, v => { group = v; Turn(); });
            root.Add(groupRow);
            foreach (var (_, those) in Personality.IdeaGroups)
            {
                var ideas = new VisualElement { pickingMode = PickingMode.Ignore };
                ideas.AddToClassList("ideas");
                foreach (string idea in those)
                {
                    var chip = Text(ideas, idea, "chip");
                    chip.AddToClassList("idea");
                    chip.pickingMode = PickingMode.Position;
                    if (Array.Exists(Nature.All, k => k.she && k.idea == idea)) hers.Add(chip);
                    chip.RegisterCallback<ClickEvent>(_ =>
                    {
                        string before = Words.value.Trim().TrimEnd('.', ',');
                        Words.value = before.Length > 0 ? $"{before}, {idea}" : idea;
                        AudioDirector.Instance?.Play(Cue.Adjust);
                    });
                }
                groups.Add(ideas);
                root.Add(ideas);
            }
            Turn();
            alignmentRow = new ChipRow("Alignment", "", Alignments, () => (int)alignment, v => { alignment = (Alignment)v; Read(); });
            root.Add(alignmentRow);
            reading = Text(root, "", "mind__reading");
            confirm = Item(panel, "", confirmed);
            Lines.AddRange(new VisualElement[] { Words, groupRow, alignmentRow, confirm, Item(panel, "BACK", back) });
            foreach (var line in Lines) watch(line);
        }

        /// <param name="who">Their id: it decides their temperament.</param>
        public void Open(string heading, string who, WandererLook look, Alignment side, string words, string label, string detail)
        {
            id = who;
            species = look.species;
            this.look = look;
            foreach (var chip in hers) chip.style.display = Nature.Woman(look) ? DisplayStyle.Flex : DisplayStyle.None;
            alignment = side;
            title.text = heading;
            note.text = $"Describe {Speech.Name(look.callsign)} in your own words, or {(Mobile.On ? "tap" : "click")} some ideas. Put a catchphrase in quotes.";
            Words.SetValueWithoutNotify(words ?? "");
            confirm.label = label;
            confirm.detail = detail;
            Read();
        }

        /// <summary>Another name for the line that ends it, to ask once more.</summary>
        public void Confirm(string label, string detail) => (confirm.label, confirm.detail) = (label, detail);

        public (Alignment alignment, string words) Mind => (alignment, Words.value.Trim());

        /// <summary>Only the ideas of one kind are to be seen at a time.</summary>
        void Turn()
        {
            groupRow.Refresh();
            for (int i = 0; i < groups.Count; i++) groups[i].style.display = i == group ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void Read()
        {
            alignmentRow.Refresh();
            alignmentRow.Detail = AlignmentNotes[(int)alignment];
            reading.text = "They read as: " + new Personality(id, alignment, Words.value, string.IsNullOrWhiteSpace(Words.value) ? Nature.Born(id, alignment) : null, look).Summary + (Loyalists.Reading(species, Words.value) is string sworn ? " " + sworn : "");
        }

        static MenuItem Item(VisualElement parent, string label, Action chosen)
        {
            var item = new MenuItem { label = label };
            item.AddToClassList("menu-item");
            item.AddToClassList("menu-item--small");
            item.Chosen += chosen;
            parent.Add(item);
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
