using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What the pages about species need to know of the game around them.</summary>
    public class KinDesk
    {
        public Func<ExpeditionSave> save;
        /// <summary>Something has changed that has to be kept.</summary>
        public Action keep;
        /// <summary>Somebody of them wants to live here. Null where nobody can be sent into the world yet.</summary>
        public Action<WandererLook> settle;
        /// <summary>They have been uplifted. Null where that cannot be done.</summary>
        public Action<Kin> raised;
    }

    /// <summary>
    /// The species of this game, as pages of the pause menu: all of them, what one of them can become, and the Species Creator itself (KinCreator.cs). It is
    /// there in every chapter, and nobody has to use it before Chapter IV.
    /// </summary>
    public class KinView
    {
        readonly VisualElement root = new VisualElement(), picture = new VisualElement { pickingMode = PickingMode.Ignore }, column = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly Label detail = new Label { pickingMode = PickingMode.Ignore };
        readonly List<VisualElement> lines = new List<VisualElement>();
        readonly KinDesk desk;
        readonly Action left;
        readonly Action<VisualElement> focus;
        KinStage stage;
        KinCreator creator;
        Action back;
        Kin shown;

        public bool Open { get; private set; }
        /// <summary>The creator itself is open: it has the mouse, and no list to go up and down.</summary>
        public bool Making => creator != null;
        public List<VisualElement> Lines => lines;

        public KinView(VisualElement cover, KinDesk desk, Action<VisualElement> focus, Action left)
        {
            this.desk = desk;
            this.focus = focus;
            this.left = left;
            foreach (var e in new[] { root, picture }) { e.style.position = Position.Absolute; e.style.left = e.style.top = e.style.right = e.style.bottom = 0f; }
            root.pickingMode = PickingMode.Ignore;
            root.style.justifyContent = Justify.Center;
            column.AddToClassList("pause__column");
            detail.AddToClassList("detail");
            detail.AddToClassList("detail--low");
            root.Add(picture);
            root.Add(column);
            root.Add(detail);
            root.style.display = DisplayStyle.None;
            cover.Add(root);
        }

        ExpeditionSave Save => desk.save();

        public void Begin()
        {
            Open = true;
            root.style.display = DisplayStyle.Flex;
            if (stage == null)
            {
                float k = PhoneGraphics.Sparing ? 0.6f : 1f, w = Mathf.Min(Screen.width, 1920) * k;
                stage = KinStage.Begin((int)w, (int)(w * Screen.height / Mathf.Max(Screen.width, 1)));
                picture.style.backgroundImage = Background.FromRenderTexture(stage.Picture);
            }
            // The first time there is nothing to choose from yet
            if ((Save?.species?.Count ?? 0) == 0) Make(null); else List();
        }

        public void Back()
        {
            if (!Open) return;
            AudioDirector.Instance?.Play(Cue.Back);
            if (creator != null) { if (creator.Back()) Done(null); return; }
            back?.Invoke();
        }

        public void Close()
        {
            if (!Open) return;
            Open = false;
            if (creator != null) { creator.Close(); creator = null; }
            root.style.display = DisplayStyle.None;
            picture.style.backgroundImage = StyleKeyword.None;
            if (stage != null) UnityEngine.Object.Destroy(stage.gameObject);
            stage = null;
            shown = null;
        }

        void Leaves() { Close(); left(); }

        // ------------------------------------------------------------ lists

        void Page(string title, Action to)
        {
            back = to;
            column.Clear();
            lines.Clear();
            detail.text = "";
            column.style.display = DisplayStyle.Flex;
            detail.style.display = DisplayStyle.Flex;
            stage.shift = -0.62f;
            stage.pitch = 8f;
            stage.yaw = 142f;
            var heading = new Label(title) { pickingMode = PickingMode.Ignore };
            heading.AddToClassList("view__title");
            column.Add(heading);
        }

        void Item(string label, string about, Action chosen, Kin of = null)
        {
            var item = new MenuItem { label = label, detail = about };
            item.AddToClassList("menu-item");
            item.AddToClassList("menu-item--small");
            item.EnableInClassList("is-unavailable", chosen == null);
            item.Chosen += () => { if (!Open || Making) return; AudioDirector.Instance?.Play(chosen == null ? Cue.Adjust : Cue.Confirm); chosen?.Invoke(); };
            item.RegisterCallback<FocusInEvent>(_ => { detail.text = item.detail; if (of != null) Presents(of); });
            (rows ?? column).Add(item);
            lines.Add(item);
            if (rows != null) { var list = rows; item.RegisterCallback<FocusInEvent>(_ => { if (!Mobile.Touching) list.ScrollTo(item); }); }
        }
        ScrollView rows;

        void Text(string text, string style = "group")
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore };
            l.AddToClassList(style);
            l.style.whiteSpace = WhiteSpace.Normal;
            l.style.maxWidth = 760f;
            column.Add(l);
        }

        /// <summary>One of them stands on the stage, and looks at whoever is there.</summary>
        void Presents(Kin kin)
        {
            if (shown == kin && stage.Trying) return;
            shown = kin;
            stage.Frame(KinBody.For(kin.Code), true);
            stage.Try(kin);
            stage.Do("wave");
        }

        void Listed(int count) { float line = Mobile.On ? 60f : 54f; rows.style.height = line * Mathf.Min(count, Mobile.On ? 4 : 8); rows = null; }
        void Scrolls()
        {
            rows = new ScrollView(ScrollViewMode.Vertical) { focusable = false };
            rows.verticalScrollerVisibility = rows.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            rows.AddToClassList("maker__people");
            // What is not chosen stands a little further to the left than the list, which would cut off its first letter
            rows.style.marginLeft = -24f;
            rows.contentContainer.style.paddingLeft = 24f;
            column.Add(rows);
        }

        void List()
        {
            var save = Save;
            Page("YOUR SPECIES", Leaves);
            Item("NEW SPECIES", "Open the Species Creator and begin with a small round body.", () => Make(null));
            if (Uplifts.Open(save) && save.chapter == 4) Text($"Hak Chompjak asked for five  \u00b7  {Mathf.Min(Uplifts.Count(save), Uplifts.Goal)} of {Uplifts.Goal} uplifted");
            else if (save.species.Count > 0) Text("Made in this game");
            Scrolls();
            foreach (var kin in save.species) { var one = kin; Item(one.Called.ToUpperInvariant(), $"{Uplifts.Now(save, one)}.  {one.Reads}", () => One(one), one); }
            Listed(save.species.Count);
            Item("BACK", "", Leaves);
            if (save.species.Count > 0) Presents(shown != null && save.species.Contains(shown) ? shown : save.species[0]);
            focus(lines[Mathf.Min(1, lines.Count - 1)]);
        }

        bool sure;
        void One(Kin kin)
        {
            var save = Save;
            sure = false;
            Page(kin.Called.ToUpperInvariant(), List);
            Presents(kin);
            Text(kin.Reads);
            Item("MAKE A RESIDENT", desk.settle == null ? "Nobody can be sent into the world from here. Come back once you are out of the station." : "One of them gets a name and a mind of their own, and lives in this world from now on.",
                desk.settle == null || save.residents.Count >= Residents.Most ? (Action)null : () => Asks("WHAT IS THEIR NAME?", "Name", "", "NEXT", "Every one of them has a shade of their own.", () => One(kin), name =>
                {
                    int many = save.residents.Count(r => r.look.Made);
                    var look = kin.Somebody(name.ToUpperInvariant(), many + 1);
                    Close();
                    desk.settle(look);
                }));
            if (kin.path != Uplift.None) Text(Uplifts.Now(save, kin) + ".");
            else if (Uplifts.Open(save) && desk.raised != null) Item("UPLIFT THEM", "Give them minds, tools and the stars. You choose what they become, and it is for good.", () => Raise(kin));
            if (kin.path == Uplift.None) Item("CHANGE THEM", "Back into the Species Creator. Residents who are here already stay as they are.", () => Make(kin));
            Item("MAKE A NEW ONE FROM THEM", "A copy to work on. This one stays.", () => { var k = kin.Clone(); k.id = Person.NewId(); k.name = ""; k.path = Uplift.None; k.person = ""; Make(k); });
            if (kin.path == Uplift.None) Item("DELETE", "Residents of them stay in this world.", () =>
            {
                if (!sure) { sure = true; detail.text = "Choose this again to delete them for good."; return; }
                save.species.Remove(kin);
                desk.keep?.Invoke();
                shown = null;
                if (save.species.Count > 0) List(); else Leaves();
            });
            Item("BACK", "", List);
            focus(lines[0]);
        }

        // ------------------------------------------------------------ what they become

        void Raise(Kin kin)
        {
            var save = Save;
            Page("WHAT DO THEY BECOME?", () => One(kin));
            stage.Do("cheer");
            Text("Hak Chompjak: some will fight at your side, some will govern your worlds, and some will build empires that fly your banner.");
            Item("ONE OF YOUR CREW", "The first of them travels with you, takes your orders and fights beside you, like every other companion.", () => Asks("WHO COMES ALONG?", "Name", "", "TAKE THEM ALONG", "The first of their kind to see the stars.", () => Raise(kin), name =>
            {
                Uplifts.Crew(save, kin, name);
                Raised(kin);
            }));
            var worlds = Uplifts.Worlds(save);
            Item("A GOVERNOR", worlds.Count == 0 ? "You have no world for them yet. Land on one that belongs to nobody, and colonise it under Diplomacy, Colonies." : "One of them governs a world of yours while you are away.", worlds.Count == 0 ? (Action)null : () => Worlds(kin));
            Item("AN EMPIRE", "They get a world of their own, build a realm on it under a name you give them, and are your puppet. In a war they come when you call.", () => Homes(kin));
            Item("BACK", "", () => One(kin));
            focus(lines[0]);
        }

        void Worlds(Kin kin)
        {
            var save = Save;
            Page("WHICH WORLD?", () => Raise(kin));
            Scrolls();
            var all = Uplifts.Worlds(save);
            foreach (var (world, name) in all) { var d = world; Item(name.ToUpperInvariant(), d.governor.Length > 0 ? "Has a governor already, who would have to go." : "Nobody governs it.", () => Asks("WHO GOVERNS IT?", "Name", "", "APPOINT THEM", $"{name}.", () => Worlds(kin), who => { Uplifts.Governor(save, kin, who, d); Raised(kin); })); }
            Listed(all.Count);
            Item("BACK", "", () => Raise(kin));
            focus(lines[0]);
        }

        void Homes(Kin kin)
        {
            var save = Save;
            Page("A WORLD FOR THEM", () => Raise(kin));
            Text("Worlds that belong to nobody, the nearest first");
            Scrolls();
            var all = Uplifts.Homes(save);
            foreach (var (at, name, about) in all)
            {
                string key = at;
                Item(name.ToUpperInvariant(), about, () => Asks("WHAT IS THE EMPIRE CALLED?", "Its name", $"The {kin.Called} Empire", "NEXT", $"On {name}.", () => Homes(kin), realm =>
                    Asks("WHO RULES IT?", "Name", "", "RAISE THE EMPIRE", $"{realm}, your puppet.", () => Homes(kin), who => { if (Uplifts.Empire(save, kin, who, realm, key) != null) Raised(kin); else Homes(kin); })));
            }
            Listed(all.Count);
            Item("BACK", "", () => Raise(kin));
            focus(lines[0]);
        }

        void Raised(Kin kin)
        {
            desk.keep?.Invoke();
            AudioDirector.Instance?.Play(Cue.Launch);
            var tell = desk.raised;
            Leaves();
            tell?.Invoke(kin);
        }

        /// <summary>A line to write in.</summary>
        void Asks(string title, string label, string was, string confirm, string about, Action to, Action<string> then)
        {
            Page(title, to);
            var field = new TextField { maxLength = 26, label = label };
            field.AddToClassList("row");
            field.AddToClassList("callsign");
            field.SetValueWithoutNotify(was);
            column.Add(field);
            lines.Add(field);
            void Go() { string name = field.value.Trim(); if (name.Length == 0) { detail.text = "It needs a name first."; field.Focus(); return; } then(name); }
            field.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode is KeyCode.Return or KeyCode.KeypadEnter) { e.StopPropagation(); column.schedule.Execute(Go); } }, TrickleDown.TrickleDown);
            Item(confirm, about, Go);
            Item("BACK", "", to);
            focus(field);
        }

        // ------------------------------------------------------------ the creator

        void Make(Kin kin)
        {
            var save = Save;
            column.style.display = detail.style.display = DisplayStyle.None;
            lines.Clear();
            stage.Stop();
            shown = null;
            bool known = save.growth.told.Contains(KinCreator.Taught);
            creator = new KinCreator(root, stage, kin ?? Kin.Fresh(), kin == null, !known, Done, () => { if (!save.growth.told.Contains(KinCreator.Taught)) save.growth.told.Add(KinCreator.Taught); });
        }

        /// <param name="made">Null when nothing came of it.</param>
        void Done(Kin made)
        {
            creator.Close();
            creator = null;
            var save = Save;
            if (made != null)
            {
                int i = save.species.FindIndex(k => k.id == made.id);
                if (i >= 0) save.species[i] = made; else save.species.Add(made);
                desk.keep?.Invoke();
                AudioDirector.Instance?.Play(Cue.Launch);
                One(made);
                return;
            }
            if (save.species.Count > 0) List(); else Leaves();
        }
    }
}
