using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Esc while walking around: carry on, see to the residents, save, load, or go to the main menu. Time stands still behind it.</summary>
    public class PauseMenu
    {
        readonly VisualElement cover = new VisualElement(), list = new VisualElement { pickingMode = PickingMode.Ignore }, slotsRoot = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly List<VisualElement> lines = new List<VisualElement>();
        readonly SlotsView slots;
        readonly Action resumed;
        VisualElement remembered;
        bool inSlots;
        readonly SettingsView settings;
        readonly VisualElement settingsRoot = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly Func<ExpeditionSave> reached;
        bool inSettings;
        readonly VisualElement page;
        /// <summary>Everything about residents. Null where nobody can be sent into the world.</summary>
        readonly ResidentMaker maker;
        /// <summary>Its page was opened by its own key, so going back leads into the game.</summary>
        bool direct;
        bool Making => maker != null && maker.Open;
        /// <summary>The species of this game, and the Species Creator.</summary>
        readonly KinView kins;
        bool Creating => kins != null && kins.Open;
        int changedAt = -10;

        public bool Open { get; private set; }
        /// <summary>The press that opened or closed it must not count twice.</summary>
        public bool JustChanged => Time.frameCount - changedAt < 3;
        /// <summary>Another game has been loaded and its scene is on the way. From here on this one must not be written over it.</summary>
        public bool Loading { get; private set; }

        /// <param name="current">Writes the game as it is now and hands it over. Null when there is nothing to save.</param>
        /// <param name="chart">Opens the alignment chart, where there is one.</param>
        /// <param name="guild">Opens the page of the guild, where there can be one.</param>
        /// <param name="home">Opens the page about tenants and rent, where there is one.</param>
        /// <param name="phone">The same for the Nostraphone.</param>
        /// <param name="orders">Opens the orders for the companions, where they have no button on the glass.</param>
        /// <param name="diplomacy">Opens the page about the realms, wars and colonies, where there is one.</param>
        /// <param name="desk">For the page about residents, where there is one.</param>
        /// <param name="species">The game, for the page about species where there is none about residents.</param>
        /// <param name="raised">One of the species has been uplifted. Null where that cannot be done.</param>
        public PauseMenu(VisualElement root, Func<ExpeditionSave> current, Action resumed, Action leave, Action chart = null, Action phone = null, Action guild = null, Action home = null, Action orders = null,
            ResidentDesk desk = null, Action diplomacy = null, Func<ExpeditionSave> species = null, Action<Kin> raised = null)
        {
            this.resumed = resumed;
            page = root;
            // The style sheets may sit on the screen beside this rather than on the root above it.
            foreach (var other in root.Children())
                for (int i = 0; i < other.styleSheets.count; i++) cover.styleSheets.Add(other.styleSheets[i]);
            cover.AddToClassList("pause");
            list.AddToClassList("pause__column");
            slotsRoot.AddToClassList("pause__column");
            settingsRoot.AddToClassList("pause__column");
            settingsRoot.style.display = DisplayStyle.None;
            title = new Label("PAUSED") { pickingMode = PickingMode.Ignore };
            title.AddToClassList("view__title");
            list.Add(title);
            Add("RESUME", Close);
            if (orders != null) Add("ORDERS", () => { Close(); orders(); });
            if (chart != null) Add("ALIGNMENT", () => { Close(); chart(); });
            if (phone != null) Add("NOSTRAPHONE", () => { Close(); phone(); });
            if (guild != null) Add("GUILD", () => { Close(); guild(); });
            if (home != null) Add("HOME AND RENT", () => { Close(); home(); });
            if (diplomacy != null) Add("DIPLOMACY", () => { Close(); diplomacy(); });
            if (desk != null) Add("RESIDENTS", () => ShowMaker());
            if (desk != null || species != null) Add("SPECIES CREATOR", ShowKins);
            Add("SAVE GAME", () => { if (preview) Home(); else ShowSlots(SlotMode.Save); });
            saves = (MenuItem)lines[lines.Count - 1];
            Add("LOAD GAME", () => ShowSlots(SlotMode.Load));
            Add("DELETE A SAVE", () => ShowSlots(SlotMode.Delete));
            Add("SETTINGS", ShowSettings);
            Add("MAIN MENU", () => { Close(); leave(); });
            slots = new SlotsView(slotsRoot, current, _ =>
            {
                Loading = true;
                Close();
                SceneManager.LoadScene(SaveSystem.SceneFor(SaveSystem.Load()));
            }, ShowList);
            cover.Add(list);
            cover.Add(slotsRoot);
            settings = new SettingsView(settingsRoot, ShowList, true);
            cover.Add(settingsRoot);
            reached = desk != null ? desk.save : species;
            if (desk != null) maker = new ResidentMaker(cover, desk, FocusSoon, () => { AudioDirector.Instance?.Play(Cue.Launch); Close(); }, () => { if (direct) Close(); else ShowList(); });
            if (desk != null || species != null)
                kins = new KinView(cover, new KinDesk
                {
                    save = desk != null ? desk.save : species, keep = () => current(), raised = raised == null ? (Action<Kin>)null : kin => { Close(); raised(kin); },
                    settle = maker == null ? (Action<WandererLook>)null : look => { direct = false; maker.Settle(look, ShowKins); }
                }, FocusSoon, ShowList);
            cover.style.display = DisplayStyle.None;
            root.Add(cover);

            cover.RegisterCallback<NavigationMoveEvent>(e =>
            {
                e.StopPropagation();
                cover.focusController.IgnoreEvent(e);
                int step = e.direction == NavigationMoveEvent.Direction.Down || e.direction == NavigationMoveEvent.Direction.Next ? 1
                    : e.direction == NavigationMoveEvent.Direction.Up || e.direction == NavigationMoveEvent.Direction.Previous ? -1 : 0;
                var at = cover.focusController.focusedElement as VisualElement;
                if (KeyRow.Listening) return;
                if (inSettings && at is SettingRow option && e.direction is NavigationMoveEvent.Direction.Right or NavigationMoveEvent.Direction.Left)
                {
                    option.Step(e.direction == NavigationMoveEvent.Direction.Right ? 1 : -1);
                    return;
                }
                if (Creating && (kins.Making || at is TextField && Typing_)) return;
                if (Making)
                {
                    if (maker.Typing(at)) return;
                    at = maker.Line(at);
                    int aside = e.direction == NavigationMoveEvent.Direction.Right ? 1 : e.direction == NavigationMoveEvent.Direction.Left ? -1 : 0;
                    if (aside != 0 && at is SettingRow row) { row.Step(aside); return; }
                }
                if (step == 0) return;
                int index = Mathf.Max(Lines.IndexOf(at), 0);
                var next = Lines[(index + step + Lines.Count) % Lines.Count];
                next.Focus();
                if (Mobile.On) next.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(next);
            }, TrickleDown.TrickleDown);
            cover.RegisterCallback<NavigationCancelEvent>(e =>
            {
                e.StopPropagation();
                if (JustChanged || KeyRow.Listening) return;
                if (Creating) kins.Back(); else if (Making) maker.Back(); else if (inSlots || inSettings) ShowList(); else Close();
            }, TrickleDown.TrickleDown);
            cover.RegisterCallback<FocusInEvent>(e => remembered = Making ? maker.Line(e.target as VisualElement) ?? remembered : e.target as VisualElement);
        }

        /// <summary>A letter that also walks belongs into the name.</summary>
        static bool Typing_ => UnityEngine.InputSystem.Keyboard.current is var k && k != null && (k.wKey.isPressed || k.aKey.isPressed || k.sKey.isPressed || k.dKey.isPressed);

        List<VisualElement> Lines => Creating ? kins.Lines : Making ? maker.Lines : inSettings ? settings.Lines : inSlots ? slots.Lines : lines;

        void Add(string text, Action chosen)
        {
            var item = new MenuItem { label = text };
            item.AddToClassList("menu-item");
            item.AddToClassList("menu-item--small");
            item.Chosen += () => { if (!Open) return; AudioDirector.Instance?.Play(Cue.Confirm); chosen(); };
            list.Add(item);
            lines.Add(item);
        }

        readonly Label title;
        readonly MenuItem saves;
        bool preview;
        /// <summary>
        /// A scene that was started from the menu of the Editor. Nothing of it is ever written, so it says so, and in place of saving it leads
        /// into the player's own game.
        /// </summary>
        public bool Preview
        {
            get => preview;
            set
            {
                preview = value;
                title.text = value ? "PREVIEW  \u00b7  NOT SAVED" : "PAUSED";
                saves.label = value ? "PLAY MY OWN GAME" : "SAVE GAME";
            }
        }
        /// <summary>Out of the preview, to where their own game stands.</summary>
        void Home()
        {
            Loading = true;
            Close();
            SceneManager.LoadScene(SaveSystem.SceneFor(SaveSystem.Load()));
        }

        public void Show()
        {
            if (Open) return;
            Open = true;
            changedAt = Time.frameCount;
            Time.timeScale = 0f;
            cover.style.display = DisplayStyle.Flex;
            Around(false);
            ShowList();
        }

        /// <summary>Straight to the page on which a resident is made.</summary>
        public void Make()
        {
            if (Open || maker == null) return;
            Show();
            ShowMaker(true);
        }

        /// <summary>To the page about residents.</summary>
        public void See()
        {
            if (maker == null || Making) return;
            Show();
            ShowMaker();
        }

        public void Close()
        {
            if (!Open) return;
            Open = false;
            if (Creating) kins.Close();
            if (Making) maker.Close();
            if (inSettings) Leave_settings();
            settingsRoot.style.display = DisplayStyle.None;
            changedAt = Time.frameCount;
            Time.timeScale = 1f;
            (cover.focusController?.focusedElement as VisualElement)?.Blur();
            cover.style.display = DisplayStyle.None;
            Around(true);
            resumed?.Invoke();
        }

        /// <summary>Objectives, prompts and name tags step aside while the menu is open.</summary>
        void Around(bool on)
        {
            foreach (var other in cover.parent.Children())
                if (other != cover) other.style.opacity = on ? new StyleFloat(StyleKeyword.Null) : 0f;
        }

        void ShowList()
        {
            var from = inSettings ? lines.Find(l => l is MenuItem { label: "SETTINGS" }) : inSlots ? remembered : null;
            if (inSettings) Leave_settings();
            inSlots = false;
            settingsRoot.style.display = DisplayStyle.None;
            list.style.display = DisplayStyle.Flex;
            slotsRoot.style.display = DisplayStyle.None;
            FocusSoon(from != null && lines.Contains(from) ? from : lines[0]);
        }

        /// <summary>White or blood red: it has been chosen while the game goes on.</summary>
        void Leave_settings()
        {
            inSettings = false;
            GameSettings.Save();
            if (reached?.Invoke() is ExpeditionSave s && Era.Chapter(s) >= 5) Era.Dress(page, s);
        }

        void ShowSettings()
        {
            inSettings = true;
            settings.Reach(Era.Chapter(reached?.Invoke()));
            settings.Refresh();
            list.style.display = slotsRoot.style.display = DisplayStyle.None;
            settingsRoot.style.display = DisplayStyle.Flex;
            FocusSoon(settings.Lines[0]);
        }

        void ShowKins()
        {
            direct = inSlots = false;
            list.style.display = slotsRoot.style.display = DisplayStyle.None;
            kins.Begin();
        }

        void ShowMaker(bool byKey = false)
        {
            direct = byKey;
            inSlots = false;
            list.style.display = slotsRoot.style.display = DisplayStyle.None;
            if (direct) maker.BeginNew(); else maker.Begin();
        }

        void ShowSlots(SlotMode mode)
        {
            inSlots = true;
            slots.Begin(mode);
            list.style.display = DisplayStyle.None;
            slotsRoot.style.display = DisplayStyle.Flex;
            FocusSoon(slots.Lines[0]);
        }

        // An element that was hidden a moment ago can only take the focus after the next layout.
        void FocusSoon(VisualElement line)
        {
            remembered = line;
            cover.schedule.Execute(() => { if (Open && remembered == line) line.Focus(); }).StartingIn(20);
        }

        /// <summary>Clicking beside the list drops the focus; this picks it up again.</summary>
        public void Tick()
        {
            if (Open && !(Creating && kins.Making) && !JustChanged && cover.panel != null && cover.focusController.focusedElement == null && remembered != null && !(Mobile.On && remembered is TextField)) remembered.Focus();
        }
    }
}
