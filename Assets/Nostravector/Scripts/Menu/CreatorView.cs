using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>A colour chip in the shape of the emblem's frame.</summary>
    public class Swatch : VisualElement
    {
        Color colour;
        bool chosen;
        public Color Colour { set { colour = value; MarkDirtyRepaint(); } }
        public bool Chosen { set { chosen = value; MarkDirtyRepaint(); } }

        public Swatch()
        {
            AddToClassList("swatch");
            generateVisualContent += Draw;
        }

        void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            float w = contentRect.width, h = contentRect.height;
            Shape(p, w, h, 5f);
            p.fillColor = colour;
            p.Fill();
            Shape(p, w, h, 5f);
            p.lineWidth = 1f;
            p.strokeColor = new Color(1f, 1f, 1f, 0.22f);
            p.Stroke();
            if (!chosen) return;
            Shape(p, w, h, 1f);
            p.lineWidth = 2f;
            p.strokeColor = Palette.Frost;
            p.Stroke();
        }

        static void Shape(Painter2D p, float w, float h, float inset)
        {
            float slant = (h - inset * 2f) * 0.227f;
            p.BeginPath();
            p.MoveTo(new Vector2(inset + slant, inset));
            p.LineTo(new Vector2(w - inset, inset));
            p.LineTo(new Vector2(w - inset - slant, h - inset));
            p.LineTo(new Vector2(inset, h - inset));
            p.ClosePath();
        }
    }

    public class SwatchRow : SettingRow
    {
        readonly Func<Color[]> palette;
        readonly Func<int> get;
        readonly Action<int> set;
        readonly List<Swatch> chips = new List<Swatch>();

        public SwatchRow(string label, string detail, Func<Color[]> palette, Func<int> get, Action<int> set) : base(label, detail)
        {
            this.palette = palette;
            this.get = get;
            this.set = set;
            Control.AddToClassList("swatches");
        }

        public string Label { set => this.Q<Label>(className: "row__label").text = value; }

        public override void Step(int direction)
        {
            int count = palette().Length;
            Choose(((get() + direction) % count + count) % count);
        }

        void Choose(int index)
        {
            if (index == get()) return;
            set(index);
            AudioDirector.Instance?.Play(Cue.Adjust);
        }

        public override void Refresh()
        {
            var colours = palette();
            while (chips.Count < colours.Length)
            {
                int index = chips.Count;
                var chip = new Swatch();
                chip.RegisterCallback<ClickEvent>(_ => Choose(index));
                chips.Add(chip);
                Control.Add(chip);
            }
            for (int i = 0; i < chips.Count; i++)
            {
                bool used = i < colours.Length;
                chips[i].style.display = used ? DisplayStyle.Flex : DisplayStyle.None;
                if (!used) continue;
                chips[i].Colour = colours[i];
                chips[i].Chosen = i == get();
            }
        }
    }

    /// <summary>All options side by side, for choices worth seeing at once.</summary>
    public class ChipRow : SettingRow
    {
        readonly Func<string[]> source;
        string[] names;
        readonly Func<int> get;
        readonly Action<int> set;
        readonly List<Label> chips = new List<Label>();

        public ChipRow(string label, string detail, string[] names, Func<int> get, Action<int> set) : base(label, detail)
        {
            this.names = names;
            this.get = get;
            this.set = set;
            AddToClassList("row--chips");
            if (label.Length == 0) AddToClassList("row--wide");
            Control.AddToClassList("chips");
            Fill();
        }

        /// <summary>For options that depend on another row. They are read again on every refresh.</summary>
        public ChipRow(string label, string detail, Func<string[]> source, Func<int> get, Action<int> set) : this(label, detail, Array.Empty<string>(), get, set)
        {
            this.source = source;
        }

        void Fill()
        {
            for (int i = chips.Count; i < names.Length; i++)
            {
                int index = i;
                var chip = new Label(names[i]);
                chip.AddToClassList("chip");
                chip.RegisterCallback<ClickEvent>(_ => Choose(index));
                chips.Add(chip);
                Control.Add(chip);
            }
        }

        /// <summary>Renames an option, or strikes its name out.</summary>
        public void Set(int index, string name, bool redacted)
        {
            var chip = chips[index];
            chip.Clear();
            chip.text = redacted ? "" : name;
            chip.EnableInClassList("chip--redacted", redacted);
            chip.style.width = StyleKeyword.Null;
            if (!redacted) return;
            var bars = new RedactedText(name, 19f);
            chip.Add(bars);
            chip.style.width = bars.style.width;
        }

        public override void Step(int direction)
        {
            if (names.Length > 0) Choose(((get() + direction) % names.Length + names.Length) % names.Length);
        }

        void Choose(int index)
        {
            if (index == get() || !enabledSelf) return;
            set(index);
            AudioDirector.Instance?.Play(Cue.Adjust);
        }

        public override void Refresh()
        {
            if (source != null)
            {
                names = source();
                Fill();
                for (int i = 0; i < chips.Count; i++)
                {
                    chips[i].style.display = i < names.Length ? DisplayStyle.Flex : DisplayStyle.None;
                    if (i < names.Length) chips[i].text = names[i];
                }
            }
            for (int i = 0; i < chips.Count; i++) chips[i].EnableInClassList("chip--on", i == get());
        }
    }

    /// <summary>Character creation. Edits a draft and shows it live on the ridge; the menu decides what to do with the result.</summary>
    public class CreatorView
    {
        public readonly List<VisualElement> Lines = new List<VisualElement>();
        public WandererLook Draft { get; private set; } = new WandererLook();
        public Difficulty Difficulty { get; private set; } = Difficulty.Normal;
        public TextField Callsign { get; }

        static readonly string[] Genders = { "Male", "Female", "Non-binary" };
        static readonly string[] Pronouns = { "He / him", "She / her", "They / them" };
        static readonly string[] Builds = { "First", "Second" };
        static readonly string[] BeardChoices = { "Off", "On" };

        readonly ILookStage stage;
        readonly Action changed;
        readonly Label title, home, lore;
        readonly List<SettingRow> rows = new List<SettingRow>();
        readonly SettingRow speciesRow, buildRow, difficultyRow, faceRow, skinRow, styleRow, beardRow, outfitRow, visorRow;
        readonly SwatchRow hairRow, armourRow;
        readonly MenuItem confirm;
        readonly List<VisualElement> actions = new List<VisualElement>();
        readonly HashSet<VisualElement> portraitRows = new HashSet<VisualElement>();

        public CreatorView(VisualElement root, ILookStage stage, Action changed, Action confirmed, Action back)
        {
            this.stage = stage;
            this.changed = changed;
            var panel = root.Q("creatorForm");
            home = root.Q<Label>("speciesHome");
            lore = root.Q<Label>("speciesLore");

            title = Text(panel, "CREATE YOUR WANDERER", "view__title");
            var form = Mobile.Rows(panel);
            speciesRow = Add(form, new ChipRow("", "Your species is chosen once, when a new game begins.", Enum.GetNames(typeof(Species)), () => (int)Draft.species, SetSpecies));

            speciesRow.AddToClassList("row--tight");

            Callsign = new TextField { maxLength = 24, label = "Callsign" };
            Callsign.AddToClassList("row");
            Callsign.AddToClassList("callsign");
            Callsign.RegisterValueChangedCallback(e => Draft.callsign = e.newValue);
            // Under a finger that would bring up the keyboard while scrolling past.
            if (!Mobile.On) Callsign.RegisterCallback<PointerEnterEvent>(_ => { if (Callsign.focusController?.focusedElement is not TextField) Callsign.Focus(); });
            form.Add(Callsign);

            Add(form, new ChipRow("Gender", "", Genders, () => (int)Draft.gender, v => Rebuild(() => Draft.gender = (Gender)v)));
            buildRow = Add(form, new ChipRow("Build", "This species has two models. Pick either.", Builds, () => Draft.build, v => Rebuild(() => Draft.build = v)));
            difficultyRow = Add(form, new ChipRow("Difficulty", "", Difficulties.Names, () => (int)Difficulty, v => { Difficulty = (Difficulty)v; Changed(); }));
            difficultyRow.AddToClassList("row--roomy");

            Text(form, "Appearance", "group");
            faceRow = Add(form, new ChipRow("Face", "", () => Names(Wardrobe.faces, f => f.name), () => Draft.face, v => { Draft.face = v; Changed(); }));
            skinRow = Add(form, new SwatchRow("Skin tone", "", () => Entry.skin, () => Draft.skin, v => { Draft.skin = v; Changed(); }));
            styleRow = Add(form, new ChipRow("Hair style", "", () => Names(Wardrobe.hair, h => h.name), () => Draft.hairStyle, v => { Draft.hairStyle = v; Changed(); }));
            hairRow = (SwatchRow)Add(form, new SwatchRow("Hair colour", "", () => Entry.hair, () => Draft.hair, v => { Draft.hair = v; Changed(); }));
            beardRow = Add(form, new ChipRow("Beard", "", BeardChoices, () => Draft.beard ? 1 : 0, v => { Draft.beard = v == 1; Changed(); }));

            Text(form, "Armour", "group");
            outfitRow = Add(form, new ChipRow("Armour", "", () => Names(Wardrobe.outfits, o => o.name), () => Draft.outfit, v => { Draft.outfit = v; Changed(); }));
            armourRow = (SwatchRow)Add(form, new SwatchRow("Armour colour", "", () => Entry.armour, () => Draft.armour, v => { Draft.armour = v; Changed(); }));
            Add(form, new SwatchRow("Trim colour", "", () => Entry.trim, () => Draft.trim, v => { Draft.trim = v; Changed(); }));
            visorRow = Add(form, new SwatchRow("Visor", "", () => Entry.visor, () => Draft.visor, v => { Draft.visor = v; Changed(); }));
            foreach (var row in new[] { faceRow, styleRow, outfitRow }) row.AddToClassList("row--tight");
            foreach (var row in new VisualElement[] { faceRow, skinRow, styleRow, hairRow, beardRow, visorRow }) portraitRows.Add(row);

            var bar = new VisualElement { pickingMode = PickingMode.Ignore };
            bar.AddToClassList("creator__actions");
            panel.Add(bar);
            // There is no room for it beside the wanderer on a phone.
            if (Mobile.On) form.Add(root.Q(className: "creator__lore"));
            confirm = Act(bar, "CONFIRM", "", confirmed);
            Act(bar, "RANDOMISE", "Rolls everything but species, callsign and difficulty.", Randomise);
            Act(bar, "BACK", "", back);
        }

        SpeciesEntry Entry => stage.Catalog[Draft.species];
        Wardrobe Wardrobe => Entry.WardrobeFor(Draft);

        static string[] Names<T>(T[] list, Func<T, string> name) => Array.ConvertAll(list, item => name(item));

        /// <summary>True when the camera should come in close for this line.</summary>
        public bool WantsPortrait(VisualElement line) => portraitRows.Contains(line);

        /// <summary>Residents and wanderers who are not being played have no difficulty of their own: it belongs to the save.</summary>
        public void Begin(WandererLook look, Difficulty difficulty, bool editing, bool withDifficulty = true, bool withSpecies = false)
        {
            Difficulty = difficulty;
            Draft = look.Clone();
            title.text = editing ? "EDIT YOUR WANDERER" : "CREATE YOUR WANDERER";
            confirm.label = editing ? "SAVE" : "CONFIRM";
            confirm.detail = editing ? "Keeps these changes." : "Takes this wanderer to the ridge.";
            Visible(speciesRow, !editing || withSpecies);
            Visible(difficultyRow, withDifficulty);
            Callsign.SetValueWithoutNotify(Draft.callsign == "WANDERER" ? "" : Draft.callsign);
            Changed();
        }

        /// <summary>Other words for the same form, where it is not a wanderer who is made. After Begin.</summary>
        public void Call(string heading, string label, string detail, string aboutSpecies)
        {
            title.text = heading;
            confirm.label = label;
            confirm.detail = detail;
            speciesRow.Detail = aboutSpecies;
        }

        public WandererLook Finish()
        {
            var look = Draft.Clone();
            look.callsign = string.IsNullOrWhiteSpace(look.callsign) ? "WANDERER" : look.callsign.Trim().ToUpperInvariant();
            return look;
        }

        void SetSpecies(int index)
        {
            Draft = new WandererLook
            {
                callsign = Draft.callsign, gender = Draft.gender, build = Draft.build,
                species = (Species)index
            };
            Changed();
        }

        /// <summary>The two builds have separate wardrobes, so crossing over starts again from the first of everything.</summary>
        void Rebuild(Action change)
        {
            var before = Wardrobe;
            change();
            if (Wardrobe != before) Draft.outfit = Draft.face = Draft.hairStyle = 0;
            Changed();
        }

        void Randomise()
        {
            Draft.gender = (Gender)UnityEngine.Random.Range(0, 3);
            Draft.build = UnityEngine.Random.Range(0, 2);
            Draft.beard = UnityEngine.Random.value > 0.4f;
            Draft.skin = Roll(Entry.skin);
            Draft.hair = Roll(Entry.hair);
            Draft.armour = Roll(Entry.armour);
            Draft.trim = Roll(Entry.trim);
            Draft.visor = Roll(Entry.visor);
            Draft.outfit = Roll(Wardrobe.outfits);
            Draft.face = Roll(Wardrobe.faces);
            Draft.hairStyle = Roll(Wardrobe.hair);
            AudioDirector.Instance?.Play(Cue.Confirm);
            Changed();
        }

        static int Roll<T>(T[] options) => options.Length == 0 ? 0 : UnityEngine.Random.Range(0, options.Length);

        void Changed()
        {
            var entry = Entry;
            bool canGrow = entry.CanGrowBeard(Draft);
            bool dresses = !Wardrobe.IsEmpty, bareHeaded = entry.BodyFor(Draft).TakesHead;
            bool helmeted = entry.visor.Length > 0 && !bareHeaded;
            bool hasHair = !dresses || (bareHeaded && (Wardrobe.Pick(Wardrobe.hair, Draft.hairStyle).fits.Length > 0 || (canGrow && Draft.beard)));
            bool grekMaleBody = Draft.species == Species.Grek && entry.BodyFor(Draft).HasBeard;

            Visible(buildRow, entry.HasTwoBuilds && Draft.gender == Gender.NonBinary);
            Visible(beardRow, canGrow);
            Visible(outfitRow, dresses);
            Visible(faceRow, bareHeaded);
            Visible(styleRow, bareHeaded);
            Visible(skinRow, !helmeted && entry.skin.Length > 0);
            Visible(hairRow, hasHair && entry.hair.Length > 0 && (!grekMaleBody || (canGrow && Draft.beard)));
            Visible(visorRow, helmeted);
            hairRow.Label = grekMaleBody ? "Beard colour" : entry.hairLabel;
            armourRow.Label = helmeted ? "Suit colour" : "Armour colour";
            armourRow.Detail = dresses ? "The first is the armour's own colour." : "";
            skinRow.Detail = dresses ? "The first is the face's own tone." : "";
            hairRow.Detail = !dresses ? "" : canGrow && Draft.beard ? "The first is the style's own colour. The beard matches." : "The first is the style's own colour.";
            rows.Find(r => r is ChipRow && r.Q<Label>(className: "row__label").text == "Gender").Detail = Pronouns[(int)Draft.gender];
            difficultyRow.Detail = $"{Difficulties.For(Difficulty).detail} Change it whenever you like, under Wanderers.";

            home.text = $"{entry.homeLabel}: {entry.home}";
            lore.text = string.Join("\n\n", entry.lore);

            foreach (var row in rows) row.Refresh();
            Lines.Clear();
            if (Shown(speciesRow)) Lines.Add(speciesRow);
            Lines.Add(Callsign);
            foreach (var row in rows) if (row != speciesRow && Shown(row)) Lines.Add(row);
            Lines.AddRange(actions);

            stage.Show(Draft);
            changed?.Invoke();
        }

        static bool Shown(VisualElement element) => element.style.display != DisplayStyle.None;
        static void Visible(VisualElement element, bool on) => element.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;

        SettingRow Add(VisualElement form, SettingRow row)
        {
            form.Add(row);
            rows.Add(row);
            return row;
        }

        static Label Text(VisualElement form, string text, string style)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(style);
            form.Add(label);
            return label;
        }

        MenuItem Act(VisualElement bar, string label, string detail, Action chosen)
        {
            var item = new MenuItem { label = label, detail = detail };
            item.AddToClassList("menu-item");
            item.AddToClassList("menu-item--small");
            item.Chosen += chosen;
            bar.Add(item);
            actions.Add(item);
            return item;
        }

        public IEnumerable<VisualElement> Everything()
        {
            foreach (var row in rows) yield return row;
            yield return Callsign;
            foreach (var action in actions) yield return action;
        }
    }
}
