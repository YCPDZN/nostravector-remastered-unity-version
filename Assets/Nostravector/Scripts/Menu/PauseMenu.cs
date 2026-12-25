using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Esc while walking around: carry on, save, load, or go to the main menu. Time stands still behind it.</summary>
    public class PauseMenu
    {
        readonly VisualElement cover = new VisualElement(), list = new VisualElement { pickingMode = PickingMode.Ignore }, slotsRoot = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly List<VisualElement> lines = new List<VisualElement>();
        readonly SlotsView slots;
        readonly Action resumed;
        VisualElement remembered;
        bool inSlots;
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
        public PauseMenu(VisualElement root, Func<ExpeditionSave> current, Action resumed, Action leave, Action chart = null, Action phone = null, Action guild = null, Action home = null, Action orders = null)
        {
            this.resumed = resumed;
            // The style sheets may sit on the screen beside this rather than on the root above it.
            foreach (var other in root.Children())
                for (int i = 0; i < other.styleSheets.count; i++) cover.styleSheets.Add(other.styleSheets[i]);
            cover.AddToClassList("pause");
            list.AddToClassList("pause__column");
            slotsRoot.AddToClassList("pause__column");
            var title = new Label("PAUSED") { pickingMode = PickingMode.Ignore };
            title.AddToClassList("view__title");
            list.Add(title);
            Add("RESUME", Close);
            if (orders != null) Add("ORDERS", () => { Close(); orders(); });
            if (chart != null) Add("ALIGNMENT", () => { Close(); chart(); });
            if (phone != null) Add("NOSTRAPHONE", () => { Close(); phone(); });
            if (guild != null) Add("GUILD", () => { Close(); guild(); });
            if (home != null) Add("HOME AND RENT", () => { Close(); home(); });
            Add("SAVE GAME", () => ShowSlots(SlotMode.Save));
            Add("LOAD GAME", () => ShowSlots(SlotMode.Load));
            Add("DELETE A SAVE", () => ShowSlots(SlotMode.Delete));
            Add("MAIN MENU", () => { Close(); leave(); });
            slots = new SlotsView(slotsRoot, current, _ =>
            {
                Loading = true;
                Close();
                SceneManager.LoadScene(SaveSystem.SceneFor(SaveSystem.Load()));
            }, ShowList);
            cover.Add(list);
            cover.Add(slotsRoot);
            cover.style.display = DisplayStyle.None;
            root.Add(cover);

            cover.RegisterCallback<NavigationMoveEvent>(e =>
            {
                e.StopPropagation();
                cover.focusController.IgnoreEvent(e);
                int step = e.direction == NavigationMoveEvent.Direction.Down || e.direction == NavigationMoveEvent.Direction.Next ? 1
                    : e.direction == NavigationMoveEvent.Direction.Up || e.direction == NavigationMoveEvent.Direction.Previous ? -1 : 0;
                if (step == 0) return;
                int index = Mathf.Max(Lines.IndexOf(cover.focusController.focusedElement as VisualElement), 0);
                Lines[(index + step + Lines.Count) % Lines.Count].Focus();
            }, TrickleDown.TrickleDown);
            cover.RegisterCallback<NavigationCancelEvent>(e =>
            {
                e.StopPropagation();
                if (JustChanged) return;
                if (inSlots) ShowList(); else Close();
            }, TrickleDown.TrickleDown);
            cover.RegisterCallback<FocusInEvent>(e => remembered = e.target as VisualElement);
        }

        List<VisualElement> Lines => inSlots ? slots.Lines : lines;

        void Add(string text, Action chosen)
        {
            var item = new MenuItem { label = text };
            item.AddToClassList("menu-item");
            item.AddToClassList("menu-item--small");
            item.Chosen += () => { if (!Open) return; AudioDirector.Instance?.Play(Cue.Confirm); chosen(); };
            list.Add(item);
            lines.Add(item);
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

        public void Close()
        {
            if (!Open) return;
            Open = false;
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
            var from = inSlots ? remembered : null;
            inSlots = false;
            list.style.display = DisplayStyle.Flex;
            slotsRoot.style.display = DisplayStyle.None;
            FocusSoon(from != null && lines.Contains(from) ? from : lines[0]);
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
            cover.schedule.Execute(() => { if (Open) line.Focus(); }).StartingIn(20);
        }

        /// <summary>Clicking beside the list drops the focus; this picks it up again.</summary>
        public void Tick()
        {
            if (Open && !JustChanged && cover.panel != null && cover.focusController.focusedElement == null && remembered != null) remembered.Focus();
        }
    }
}
