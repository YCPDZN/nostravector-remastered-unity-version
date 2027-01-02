using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What the page about residents needs to know of the game that is being played.</summary>
    public class ResidentDesk
    {
        public SpeciesCatalog catalog;
        public Func<ExpeditionSave> save;
        /// <summary>Where somebody is and what they are at.</summary>
        public Func<Resident, string> where;
        /// <summary>Somebody has been sent into the world.</summary>
        public Action<Resident> sent;
        /// <summary>Somebody who lives here already has been changed: who they are, or with true how they look and what they are called.</summary>
        public Action<Resident, bool> changed;
    }

    /// <summary>
    /// Residents, without leaving the game: who lives in this world, changing them, making somebody new, and sending a wanderer into it. These are
    /// pages of the pause menu, with the same two forms as in the main menu, and a picture instead of the ridge.
    /// </summary>
    public class ResidentMaker : ILookStage
    {
        enum Page { People, Person, Wanderers, Looks, Mind }

        readonly Dictionary<Page, VisualElement> pages = new Dictionary<Page, VisualElement>();
        readonly VisualElement figure = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly Label detail = new Label { pickingMode = PickingMode.Ignore };
        readonly List<VisualElement> people = new List<VisualElement>();
        readonly CreatorView creator;
        readonly MindForm mind;
        readonly ResidentDesk desk;
        readonly Action<VisualElement> focus;
        readonly Action done, left;
        Portrait portrait;
        Page page, before;
        /// <summary>Opened by its own key, so there is no list to go back to.</summary>
        bool direct;
        /// <summary>Who is about to be sent: a wanderer of this save, or somebody new when that is null.</summary>
        Wanderer wanderer;
        /// <summary>Who is being changed, of those who live here. Null while somebody is made or sent.</summary>
        Resident known;
        WandererLook look;
        /// <summary>Theirs from the start, because it decides their temperament.</summary>
        string id = "";
        bool sure;

        public SpeciesCatalog Catalog => desk.catalog;
        public bool Open { get; private set; }
        public List<VisualElement> Lines => page == Page.Mind ? mind.Lines : page == Page.Looks ? creator.Lines : people;

        /// <param name="focus">Selects a line.</param>
        /// <param name="done">Somebody goes into the world, and the menu closes.</param>
        /// <param name="left">Back, from the first page.</param>
        public ResidentMaker(VisualElement cover, ResidentDesk desk, Action<VisualElement> focus, Action done, Action left)
        {
            this.desk = desk;
            this.focus = focus;
            this.done = done;
            this.left = left;
            foreach (Page p in Enum.GetValues(typeof(Page)))
            {
                var root = pages[p] = new VisualElement { pickingMode = PickingMode.Ignore };
                foreach (string style in p == Page.Looks ? new[] { "view", "view--creator", "maker" } : new[] { "view", "view--person", "maker__mind" }) root.AddToClassList(style);
            }
            var looks = pages[Page.Looks];
            Box(looks, "creatorForm", "creator__form");
            var lore = Box(looks, "", "creator__lore");
            Note(lore, "speciesHome", "creator__home");
            Note(lore, "speciesLore", "creator__text");
            figure.AddToClassList("maker__figure");
            detail.AddToClassList("detail");
            detail.AddToClassList("detail--low");
            cover.Add(figure);
            foreach (var root in pages.Values) cover.Add(root);
            cover.Add(detail);
            creator = new CreatorView(looks, this, null, () => { if (Open) { AudioDirector.Instance?.Play(Cue.Confirm); look = creator.Finish(); if (known != null) Dressed(); else Ask(); } }, Back);
            foreach (var line in creator.Everything()) Watch(line);
            mind = new MindForm(pages[Page.Mind], Send, Back, Watch);
            Away();
        }

        // ------------------------------------------------------------ opening and going back

        /// <summary>Everybody who lives here, and what can be done.</summary>
        public void Begin() { direct = false; Start(); List(); }

        /// <summary>Straight to somebody new.</summary>
        public void BeginNew()
        {
            if (desk.save().residents.Count >= Residents.Most) { Begin(); return; }
            direct = true;
            Start();
            New();
        }

        Action returns;
        /// <summary>Somebody of a species from the Species Creator, who has a body and a name already: only who they are is left to say.</summary>
        public void Settle(WandererLook made, Action back)
        {
            direct = false;
            Start();
            wanderer = null;
            known = null;
            id = Person.NewId();
            look = made;
            returns = back;
            before = Page.Mind;
            mind.Open("WHO ARE THEY?", id, look, Alignment.Neutral, "", "SEND " + look.callsign, "They live in this world from now on, and beam over to you first.");
            Turn(Page.Mind, true);
            portrait.Dress(look, Catalog, 0f);
        }

        void Start()
        {
            Open = true;
            if (portrait == null) portrait = Portrait.Begin(620, 760);
            figure.style.backgroundImage = Background.FromRenderTexture(portrait.Picture);
            Visible(detail, true);
        }

        public void Back()
        {
            if (!Open) return;
            AudioDirector.Instance?.Play(Cue.Back);
            if (page == Page.Mind && returns != null) { var to = returns; Close(); to(); }
            else if (known != null && page is Page.Mind or Page.Looks) Show(known);
            else if (page == Page.Person) List(known);
            else if (page == Page.Mind) { if (before == Page.Looks) Turn(Page.Looks, true); else Waiting(); }
            else if (page == Page.People || direct) { Close(); left(); }
            else List();
        }

        public void Close()
        {
            Open = false;
            returns = null;
            Away();
            if (portrait == null) return;
            figure.style.backgroundImage = StyleKeyword.None;
            UnityEngine.Object.Destroy(portrait.gameObject);
            portrait = null;
        }

        void Away()
        {
            foreach (var root in pages.Values) Visible(root, false);
            Visible(figure, false);
            Visible(detail, false);
        }

        void Turn(Page to, bool pictured)
        {
            page = to;
            foreach (var p in pages) Visible(p.Value, p.Key == page);
            Visible(figure, pictured);
            portrait.Near = false;
            // On a phone a text field waits to be tapped.
            focus(Mobile.On ? Lines.Find(l => l is not TextField) : Lines[0]);
        }

        // ------------------------------------------------------------ who there is

        /// <param name="from">Whose line is selected.</param>
        void List(Resident from = null)
        {
            known = null;
            var save = desk.save();
            bool full = save.residents.Count >= Residents.Most;
            var root = Fresh(Page.People, "RESIDENTS");
            Item(root, "NEW RESIDENT", full ? "This world is full." : "Somebody of any people, made here and now. They beam over to you.", full ? null : New);
            Item(root, "SEND INTO THE WORLD", full ? "This world is full." : save.others.Count == 0 ? "This is for your other wanderers, and you have none. New resident makes somebody without one."
                : "One of your other wanderers goes to live in this world, for good.", save.CanSend ? Waiting : (Action)null);
            if (save.residents.Count > 0)
            {
                var title = new Label($"Living in this world  \u00b7  {save.residents.Count} / {Residents.Most}") { pickingMode = PickingMode.Ignore };
                title.AddToClassList("group");
                root.Add(title);
                var now = DateTime.UtcNow;
                Rows(root, save.residents.Select(r => ((Person)r, $"Level {Residents.Level(r, now)}  \u00b7  {desk.where(r)}", $"{r.alignment} {r.look.People}. {new Personality(r).Summary}")), p => Show((Resident)p));
            }
            Item(root, "BACK", "", Back);
            Turn(Page.People, false);
            if (from != null && people.Find(l => l is PersonItem p && p.Person == from) is VisualElement line) focus(line);
        }

        /// <summary>Somebody who lives here, and what can be changed about them.</summary>
        void Show(Resident r)
        {
            known = r;
            wanderer = null;
            (id, look) = (r.id, r.look);
            var now = DateTime.UtcNow;
            var root = Fresh(Page.Person, r.look.callsign);
            foreach (string text in new[] { $"{r.alignment} {r.look.People}, level {Residents.Level(r, now)}. {desk.where(r)}.", new Personality(r).Summary })
            {
                var line = new Label(text) { pickingMode = PickingMode.Ignore };
                line.AddToClassList("mind__note");
                root.Add(line);
            }
            Item(root, "PERSONALITY", "How they talk, what they love and whose side they are on.", () =>
            {
                mind.Open("PERSONALITY", id, look, r.alignment, r.personality, "SAVE", "They change from now on.");
                Turn(Page.Mind, true);
            });
            Item(root, "NAME AND LOOKS", "Their level and personality stay theirs.", () =>
            {
                creator.Begin(look, Difficulties.Current, true, false, true);
                creator.Call("NAME AND LOOKS", "SAVE", "Keeps these changes.", "Any people you like.");
                Turn(Page.Looks, true);
            });
            Item(root, "BACK", "", Back);
            Turn(Page.Person, true);
            portrait.Dress(look, Catalog, 0f);
        }

        void Dressed()
        {
            desk.save().Keep(known.id, look);
            known.look = look;
            desk.changed?.Invoke(known, true);
            Show(known);
        }

        /// <summary>The wanderers who are not being played.</summary>
        void Waiting()
        {
            var save = desk.save();
            var root = Fresh(Page.Wanderers, "SEND INTO THE WORLD");
            Rows(root, save.others.Select(w => ((Person)w, $"Level {(w.growth ?? new Growth()).Level}  \u00b7  {w.look.species}", "They live on by themselves, for good. You can meet them, but never play them again.")),
                p => { wanderer = (Wanderer)p; id = p.id; look = p.look; Ask(); });
            Item(root, "BACK", "", Back);
            Turn(Page.Wanderers, true);
        }

        VisualElement Fresh(Page which, string heading)
        {
            var root = pages[which];
            root.Clear();
            people.Clear();
            var title = new Label(heading) { pickingMode = PickingMode.Ignore };
            title.AddToClassList("view__title");
            root.Add(title);
            return root;
        }

        void Rows(VisualElement root, IEnumerable<(Person who, string note, string about)> all, Action<Person> chosen)
        {
            var (list, on) = (new ScrollView(ScrollViewMode.Vertical) { focusable = false }, root);
            list.verticalScrollerVisibility = list.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            list.AddToClassList("maker__people");
            root.Add(list);
            foreach (var (who, note, about) in all)
            {
                var row = new PersonItem(who, who.look.callsign, note) { detail = about };
                row.Chosen += () => { if (!Open || pages[page] != on) return; AudioDirector.Instance?.Play(Cue.Confirm); chosen(who); };
                list.Add(row);
                people.Add(row);
                Watch(row);
                row.RegisterCallback<FocusInEvent>(_ => { if (!Mobile.Touching) list.ScrollTo(row); });
            }
            // A scrolling list has no height of its own: as tall as its lines, up to eight of them.
            float line = Mobile.On ? 60f : 54f;
            list.style.height = line * Mathf.Min(list.childCount, Mobile.On ? 4 : 8);
        }

        void Item(VisualElement root, string label, string about, Action chosen)
        {
            var item = new MenuItem { label = label, detail = about };
            item.AddToClassList("menu-item");
            item.AddToClassList("menu-item--small");
            item.EnableInClassList("is-unavailable", chosen == null);
            item.Chosen += () => { if (!Open) return; AudioDirector.Instance?.Play(chosen == null ? Cue.Adjust : Cue.Confirm); chosen?.Invoke(); };
            root.Add(item);
            people.Add(item);
            Watch(item);
        }

        // ------------------------------------------------------------ somebody new, and who they are

        void New()
        {
            wanderer = null;
            known = null;
            id = Person.NewId();
            mind.Open("", id, new WandererLook(), Alignment.Neutral, "", "", "");
            creator.Begin(new WandererLook(), Difficulties.Current, false, false);
            creator.Call("NEW RESIDENT", "NEXT", "Who they are, and then into the world with them.", "Any people you like.");
            Turn(Page.Looks, true);
        }

        void Ask()
        {
            before = page;
            sure = false;
            if (wanderer != null) mind.Open("SEND INTO THE WORLD", id, look, wanderer.standing?.Side ?? Alignment.Neutral, "", "SEND " + look.callsign, "For good. They can never be played again.");
            else
            {
                var (alignment, words) = mind.Mind;
                mind.Open("WHO ARE THEY?", id, look, alignment, words, "SEND " + look.callsign, "They live in this world from now on, and beam over to you first.");
            }
            Turn(Page.Mind, true);
        }

        void Send()
        {
            if (!Open) return;
            var (alignment, words) = mind.Mind;
            if (known != null)
            {
                (known.alignment, known.personality) = (alignment, words);
                AudioDirector.Instance?.Play(Cue.Confirm);
                desk.changed?.Invoke(known, false);
                Show(known);
                return;
            }
            // A wanderer can never be played again, so that has to be chosen twice.
            if (wanderer != null && !sure)
            {
                sure = true;
                AudioDirector.Instance?.Play(Cue.Adjust);
                mind.Confirm($"YES, SEND {look.callsign} FOR GOOD", "Choose this again. They can never be played again.");
                detail.text = "Choose this again. They can never be played again.";
                return;
            }
            var resident = wanderer != null ? desk.save().Send(wanderer, alignment, words) : Residents.Made(id, look, alignment, words, DateTime.UtcNow);
            if (resident == null) return;
            Close();
            done();
            desk.sent(resident);
        }

        // ------------------------------------------------------------ for the menu around it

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
            if (portrait == null) return;
            portrait.Near = page == Page.Looks && creator.WantsPortrait(line);
            if (page is Page.Looks or Page.Mind) return;
            if (line is PersonItem somebody) { Visible(figure, true); portrait.Dress(somebody.Person.look, Catalog, 0f); }
            else if (page == Page.People) Visible(figure, false);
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
