using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// Makes a resident without leaving the game: how they look, then who they are, and they are in the world. It is a page of the pause
    /// menu, with the same two forms as in the main menu, and a picture of them instead of the ridge.
    /// </summary>
    public class ResidentMaker : ILookStage
    {
        readonly VisualElement looks = new VisualElement { pickingMode = PickingMode.Ignore }, person = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly VisualElement figure = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly Label detail = new Label { pickingMode = PickingMode.Ignore };
        readonly CreatorView creator;
        readonly MindForm mind;
        readonly Action<VisualElement> focus;
        readonly Action left;
        Portrait portrait;
        WandererLook look;
        /// <summary>Theirs from the start, because it decides their temperament.</summary>
        string id = "";
        bool minding;

        public SpeciesCatalog Catalog { get; }
        public bool Open { get; private set; }
        public List<VisualElement> Lines => minding ? mind.Lines : creator.Lines;

        /// <param name="focus">Selects a line.</param>
        /// <param name="sent">They go into the world.</param>
        /// <param name="left">Back, from the first of the two forms.</param>
        public ResidentMaker(VisualElement cover, SpeciesCatalog catalog, Action<VisualElement> focus, Action<Resident> sent, Action left)
        {
            Catalog = catalog;
            this.focus = focus;
            this.left = left;
            foreach (string style in new[] { "view", "view--creator", "maker" }) looks.AddToClassList(style);
            Box(looks, "creatorForm", "creator__form");
            var lore = Box(looks, "", "creator__lore");
            Note(lore, "speciesHome", "creator__home");
            Note(lore, "speciesLore", "creator__text");
            foreach (string style in new[] { "view", "view--person", "maker__mind" }) person.AddToClassList(style);
            figure.AddToClassList("maker__figure");
            detail.AddToClassList("detail");
            detail.AddToClassList("detail--low");
            foreach (var part in new[] { figure, looks, person, detail }) { cover.Add(part); Visible(part, false); }
            creator = new CreatorView(looks, this, null, Mind, Back);
            foreach (var line in creator.Everything()) Watch(line);
            mind = new MindForm(person, () => { var (alignment, words) = mind.Mind; Close(); sent(Residents.Made(id, look, alignment, words, DateTime.UtcNow)); }, Back, Watch);
        }

        public void Begin()
        {
            if (Open) return;
            Open = true;
            if (portrait == null) portrait = Portrait.Begin(620, 760);
            figure.style.backgroundImage = Background.FromRenderTexture(portrait.Picture);
            Visible(figure, true);
            Visible(detail, true);
            id = Person.NewId();
            mind.Open("", id, new WandererLook(), Alignment.Neutral, "", "", "");
            creator.Begin(new WandererLook(), Difficulties.Current, false, false);
            creator.Call("NEW RESIDENT", "NEXT", "Who they are, and then into the world with them.", "Any people you like.");
            Turn(false);
        }

        public void Back()
        {
            if (!Open) return;
            AudioDirector.Instance?.Play(Cue.Back);
            if (minding) { Turn(false); return; }
            Close();
            left();
        }

        public void Close()
        {
            Open = minding = false;
            foreach (var part in new[] { figure, looks, person, detail }) Visible(part, false);
            if (portrait == null) return;
            figure.style.backgroundImage = StyleKeyword.None;
            UnityEngine.Object.Destroy(portrait.gameObject);
            portrait = null;
        }

        void Mind()
        {
            if (!Open) return;
            AudioDirector.Instance?.Play(Cue.Confirm);
            look = creator.Finish();
            var (alignment, words) = mind.Mind;
            mind.Open("WHO ARE THEY?", id, look, alignment, words, "SEND " + look.callsign, "They live in this world from now on, and beam over to you first.");
            Turn(true);
        }

        void Turn(bool toMind)
        {
            minding = toMind;
            Visible(looks, !minding);
            Visible(person, minding);
            portrait.Near = false;
            // On a phone a text field waits to be tapped.
            focus(Mobile.On ? Lines.Find(l => l is not TextField) : Lines[0]);
        }

        /// <summary>A letter that also walks belongs into the name or the words.</summary>
        public bool Typing(VisualElement at)
        {
            var keys = UnityEngine.InputSystem.Keyboard.current;
            return Line(at) is TextField && keys != null && (keys.wKey.isPressed || keys.aKey.isPressed || keys.sKey.isPressed || keys.dKey.isPressed);
        }

        public VisualElement Line(VisualElement at) => Lines.Find(l => l == at || at != null && l.Contains(at));

        void Watch(VisualElement line) => line.RegisterCallback<FocusInEvent>(_ =>
        {
            detail.text = line switch { MenuItem item => item.detail, SettingRow row => row.Detail, _ => "" };
            if (portrait != null) portrait.Near = !minding && creator.WantsPortrait(line);
        });

        void ILookStage.Show(WandererLook wanted, float dusk) => portrait?.Dress(wanted, Catalog, dusk);

        static VisualElement Box(VisualElement parent, string name, string style)
        {
            var box = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            box.AddToClassList(style);
            parent.Add(box);
            return box;
        }

        static void Note(VisualElement parent, string name, string style)
        {
            var label = new Label { name = name, pickingMode = PickingMode.Ignore };
            label.AddToClassList(style);
            parent.Add(label);
        }

        static void Visible(VisualElement e, bool on) => e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
