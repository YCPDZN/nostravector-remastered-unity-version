using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>One option. Left and right change it; the pointer can drag or click.</summary>
    public abstract class SettingRow : VisualElement
    {
        public string Detail { get; set; }
        protected readonly VisualElement Control = new VisualElement();

        protected SettingRow(string label, string detail)
        {
            Detail = detail;
            focusable = true;
            AddToClassList("row");
            var text = new Label(label) { pickingMode = PickingMode.Ignore };
            text.AddToClassList("row__label");
            Control.AddToClassList("row__control");
            Add(text);
            Add(Control);
            RegisterCallback<PointerEnterEvent>(_ => Focus());
        }

        public abstract void Step(int direction);
        public abstract void Refresh();
    }

    public class SliderRow : SettingRow
    {
        readonly Func<float> get;
        readonly Action<float> set;
        readonly VisualElement area = new VisualElement(), fill = new VisualElement(), knob = new VisualElement();
        readonly Label value = new Label { pickingMode = PickingMode.Ignore };

        public SliderRow(string label, string detail, Func<float> get, Action<float> set) : base(label, detail)
        {
            this.get = get;
            this.set = set;
            var track = new VisualElement { pickingMode = PickingMode.Ignore };
            area.AddToClassList("slider");
            track.AddToClassList("slider__track");
            fill.AddToClassList("slider__fill");
            knob.AddToClassList("slider__knob");
            value.AddToClassList("slider__value");
            fill.pickingMode = knob.pickingMode = PickingMode.Ignore;
            track.Add(fill);
            area.Add(track);
            area.Add(knob);
            Control.Add(area);
            Control.Add(value);

            area.RegisterCallback<PointerDownEvent>(e => { area.CapturePointer(e.pointerId); Drag(e.localPosition.x); });
            area.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (!area.HasPointerCapture(e.pointerId)) return;
                e.StopPropagation();        // or the list around it scrolls along
                Drag(e.localPosition.x);
            });
            area.RegisterCallback<PointerUpEvent>(e => { if (area.HasPointerCapture(e.pointerId)) area.ReleasePointer(e.pointerId); });
            Refresh();
        }

        void Drag(float x) => Write(x / Mathf.Max(area.contentRect.width, 1f), 0.01f);
        public override void Step(int direction) => Write(get() + direction * 0.05f, 0.05f);

        void Write(float raw, float snap)
        {
            float next = Mathf.Clamp01(Mathf.Round(raw / snap) * snap);
            if (Mathf.Approximately(next, get())) return;
            int before = Mathf.RoundToInt(get() * 20f);
            set(next);
            Refresh();
            if (Mathf.RoundToInt(next * 20f) != before) AudioDirector.Instance?.Play(Cue.Adjust);
        }

        public override void Refresh()
        {
            float v = get();
            fill.style.width = Length.Percent(v * 100f);
            knob.style.left = Length.Percent(v * 100f);
            value.text = Mathf.RoundToInt(v * 100f).ToString();
        }
    }

    public class ChoiceRow : SettingRow
    {
        readonly Func<int> get;
        readonly Action<int> set;
        readonly Func<IReadOnlyList<string>> options;
        readonly Label value = new Label { pickingMode = PickingMode.Ignore };

        public ChoiceRow(string label, string detail, Func<IReadOnlyList<string>> options, Func<int> get, Action<int> set) : base(label, detail)
        {
            this.options = options;
            this.get = get;
            this.set = set;
            value.AddToClassList("stepper__value");
            Control.Add(Arrow("‹", -1));
            Control.Add(value);
            Control.Add(Arrow("›", 1));
            Refresh();
        }

        Label Arrow(string glyph, int direction)
        {
            var arrow = new Label(glyph);
            arrow.AddToClassList("stepper__arrow");
            arrow.RegisterCallback<ClickEvent>(_ => Step(direction));
            return arrow;
        }

        public override void Step(int direction)
        {
            int count = options().Count;
            set(((get() + direction) % count + count) % count);
            Refresh();
            AudioDirector.Instance?.Play(Cue.Adjust);
        }

        public override void Refresh()
        {
            var list = options();
            value.text = list[Mathf.Clamp(get(), 0, list.Count - 1)];
        }
    }

    /// <summary>A key and what it does. Chosen, it waits for the next key that is pressed.</summary>
    public class KeyRow : SettingRow
    {
        /// <summary>The next key belongs to a row, so nothing else may answer to it.</summary>
        public static bool Listening => waiting != null || Time.frameCount - heard < 3;
        static KeyRow waiting;
        static int heard = -10;

        readonly Key action;
        readonly string what;
        readonly Action<string> said;
        readonly Action<KeyRow, int> aside;
        readonly Label cap = new Label { pickingMode = PickingMode.Ignore };
        IDisposable ear;

        /// <param name="said">Hears what has come of it.</param>
        /// <param name="aside">Left and right go to the key beside this one.</param>
        public KeyRow(Key action, string label, string detail, Action<string> said, Action<KeyRow, int> aside) : base(label, detail)
        {
            this.action = action; what = detail; this.said = said; this.aside = aside;
            AddToClassList("row--key");
            cap.AddToClassList("keycap");
            Control.Add(cap);
            RegisterCallback<ClickEvent>(_ => Listen());
            RegisterCallback<NavigationSubmitEvent>(e => { e.StopPropagation(); Listen(); });
            RegisterCallback<FocusOutEvent>(_ => { if (waiting == this) Stop(what); });
            RegisterCallback<DetachFromPanelEvent>(_ => { if (waiting == this) Stop(what); });
            Refresh();
        }

        void Listen()
        {
            if (Listening || Keyboard.current == null) return;
            waiting = this;
            cap.text = "PRESS A KEY";
            AddToClassList("is-waiting");
            Say("Press the key you want, or Esc to leave it as it is.");
            AudioDirector.Instance?.Play(Cue.Adjust);
            ear = InputSystem.onAnyButtonPress.CallOnce(Heard);
        }

        void Heard(InputControl control)
        {
            if (waiting != this) return;
            if (!(control is KeyControl key) || key.keyCode == Key.Escape) { Stop(what); return; }
            if (!Keymap.Free(key.keyCode)) { Stop($"{Keymap.Name(key.keyCode)} always does the same. Try another one."); return; }
            string lost = "";
            foreach (var (other, name, _) in Keymap.All) if (other != action && Keymap.Of(other) == key.keyCode) lost = $"{name} is on {Keymap.Name(Keymap.Of(action))} now.";
            Keymap.Set(action, key.keyCode);
            AudioDirector.Instance?.Play(Cue.Confirm);
            Stop(lost.Length > 0 ? lost : what);
        }

        void Stop(string why)
        {
            waiting = null;
            heard = Time.frameCount;
            ear?.Dispose(); ear = null;
            RemoveFromClassList("is-waiting");
            Say(why);
        }

        void Say(string text) { Detail = text; said(text); if (text == what) return; schedule.Execute(() => Detail = what).StartingIn(4000); }

        public override void Step(int direction) => aside(this, direction);
        public override void Refresh() { if (waiting != this) cap.text = Keymap.Name(Keymap.Of(action)); }
    }

    /// <summary>The pages of the settings, side by side.</summary>
    public class PagesRow : SettingRow
    {
        readonly List<Label> names = new List<Label>();
        readonly Action<int> turned;
        int at;

        public PagesRow(Action<int> turned, params string[] pages) : base("", "Left and right turn the page.")
        {
            this.turned = turned;
            AddToClassList("row--pages");
            foreach (string page in pages)
            {
                int mine = names.Count;
                var name = new Label(page);
                name.AddToClassList("page-name");
                name.RegisterCallback<ClickEvent>(_ => Turn(mine));
                Control.Add(name);
                names.Add(name);
            }
            Refresh();
        }

        void Turn(int to)
        {
            if (to == at) return;
            at = to;
            Refresh();
            turned(at);
            AudioDirector.Instance?.Play(Cue.Adjust);
        }

        public override void Step(int direction) => Turn((at + direction + names.Count) % names.Count);
        public override void Refresh() { for (int i = 0; i < names.Count; i++) names[i].EnableInClassList("is-on", i == at); }
    }

    /// <summary>Fills the settings panel and hands its focusable lines back to the menu.</summary>
    public class SettingsView
    {
        /// <summary>What can be chosen on the page that is open.</summary>
        public readonly List<VisualElement> Lines = new List<VisualElement>();
        /// <summary>The same for all pages together.</summary>
        public readonly List<VisualElement> All = new List<VisualElement>();
        readonly List<(VisualElement root, List<VisualElement> lines)> pages = new List<(VisualElement, List<VisualElement>)>();
        readonly List<VisualElement> ends = new List<VisualElement>();
        readonly VisualElement rowsRoot;
        readonly List<SettingRow> rows = new List<SettingRow>();
        readonly SettingRow red, head;
        readonly Label tells;
        bool there;
        int at;

        /// <param name="alone">Nobody else on the screen says what the chosen line is about, so the page does it itself.</param>
        public SettingsView(VisualElement root, Action back, bool alone = false)
        {
            var title = new Label("SETTINGS") { pickingMode = PickingMode.Ignore };
            title.AddToClassList("view__title");
            root.Add(title);
            // A phone has no keyboard
            var names = new List<string> { "SOUND", "PICTURE", "GAME", "CONTROLS" };
            if (!Mobile.On) names.Add("KEYS");
            head = new PagesRow(Turn, names.ToArray());
            root.Add(head);
            All.Add(head);
            rows.Add(head);
            rowsRoot = Mobile.Rows(root);

            Page();
            Row(new SliderRow("Master volume", "Everything you hear.", () => GameSettings.Master, v => GameSettings.Master = v));
            Row(new SliderRow("Music", "The score.", () => GameSettings.Music, v => GameSettings.Music = v));
            Row(new SliderRow("Effects", "Interface and world sound.", () => GameSettings.Effects, v => GameSettings.Effects = v));

            Page();
            // A phone has one screen and one window, and always waits for the display.
            if (!Mobile.On) Row(new ChoiceRow("Resolution", "Takes effect immediately in a build.", ResolutionNames, () => GameSettings.ResolutionIndex, v => GameSettings.Resolution = v));
            if (!Mobile.On) Row(new ChoiceRow("Window mode", "Takes effect immediately in a build.", () => GameSettings.WindowModes, () => GameSettings.WindowMode, v => GameSettings.WindowMode = v));
            Row(new ChoiceRow("Graphics quality", "Shadows, cloud detail, star density and render scale.", () => QualitySettings.names, () => GameSettings.Quality, v => GameSettings.Quality = v));
            if (!Mobile.On) Row(new ChoiceRow("VSync", "Matches the frame rate to your screen.", () => OffOn, () => GameSettings.VSync ? 1 : 0, v => GameSettings.VSync = v == 1));
            Row(new ChoiceRow("Frame rate limit", Mobile.On ? "30 keeps the phone cooler and the battery fuller." : "Used only while VSync is off.", FrameLimitNames, () => GameSettings.FrameLimit, v => GameSettings.FrameLimit = v));
            Row(new SliderRow("Brightness", "Raise it until the far peaks are just visible.", () => GameSettings.Brightness, v => GameSettings.Brightness = v));
            Row(red = new ChoiceRow("Interface", "Blood red, as it was in Chapter IV, or the way it has always been.", () => NormalRed, () => GameSettings.BloodRed ? 1 : 0, v => GameSettings.BloodRed = v == 1));

            Page();
            Row(new ChoiceRow("Autosave", "Keeps your place while you play, and when you close the game. Off: only when you save, go back to the menu or get on in the story.", () => GameSettings.AutosaveNames, () => GameSettings.Autosave, v => GameSettings.Autosave = v));
            Row(new ChoiceRow("Subtitle size", "The words at the bottom when somebody speaks.", () => GameSettings.SubtitleSizes, () => GameSettings.Subtitles, v => { GameSettings.Subtitles = v; Sample(); }));
            Row(new ChoiceRow("Reduced motion", "Shorter camera moves, no drift or pointer parallax.", () => OffOn, () => GameSettings.ReducedMotion ? 1 : 0, v => GameSettings.ReducedMotion = v == 1));
            sample = new Label("This is how large they are.") { pickingMode = PickingMode.Ignore };
            sample.AddToClassList("subs-sample");
            pages[pages.Count - 1].root.Add(sample);

            Page();
            Row(new SliderRow("Mouse sensitivity", "How far you turn when you move the mouse. 50 is how it has always been.", () => GameSettings.Mouse, v => GameSettings.Mouse = v));
            Row(new ChoiceRow("Invert mouse up and down", "On: pull the mouse towards you to look up.", () => OffOn, () => GameSettings.InvertY ? 1 : 0, v => GameSettings.InvertY = v == 1));

            if (!Mobile.On)
            {
                Page("keys");
                foreach (var (key, name, about) in Keymap.All) Row(new KeyRow(key, name, about, Tell, Aside));
            }

            var actions = new VisualElement { pickingMode = PickingMode.Ignore };
            actions.AddToClassList("settings__actions");
            root.Add(actions);
            Action(actions, "RESET TO DEFAULTS", "Restores every option on every page, the keys too.", () =>
            {
                GameSettings.ResetToDefaults();
                Keymap.Reset();
                Refresh();
                AudioDirector.Instance?.Play(Cue.Confirm);
            });
            Action(actions, "BACK", "", back);

            if (alone)
            {
                tells = new Label { pickingMode = PickingMode.Ignore };
                tells.AddToClassList("settings__tells");
                root.Add(tells);
                foreach (var line in All) line.RegisterCallback<FocusInEvent>(_ => Tell(line is SettingRow row ? row.Detail : line is MenuItem item ? item.detail : ""));
            }
            // A key that has moved shows on another row too
            root.RegisterCallback<AttachToPanelEvent>(_ => { GameSettings.Changed -= Refresh; GameSettings.Changed += Refresh; });
            root.RegisterCallback<DetachFromPanelEvent>(_ => GameSettings.Changed -= Refresh);
            if (root.panel != null) GameSettings.Changed += Refresh;
            Turn(0);
            Sample();
        }

        readonly Label sample;
        static readonly float[] sizes = { 27f, 33f, 41f, 50f };
        void Sample() => sample.style.fontSize = sizes[GameSettings.Subtitles];
        void Tell(string text) { if (tells != null) tells.text = text; else Told?.Invoke(text); }
        /// <summary>What a line has to say while it stays chosen.</summary>
        public Action<string> Told;

        void Aside(KeyRow from, int direction)
        {
            int next = Lines.IndexOf(from) + direction;
            if (next > 0 && next < Lines.Count) Lines[next].Focus();
        }

        /// <summary>The colour of everything is a choice only once Chapter V has begun.</summary>
        public void Reach(int chapter)
        {
            there = chapter >= 5;
            red.style.display = there ? DisplayStyle.Flex : DisplayStyle.None;
            Turn(at);
        }

        void Turn(int to)
        {
            at = to;
            for (int i = 0; i < pages.Count; i++) pages[i].root.style.display = i == at ? DisplayStyle.Flex : DisplayStyle.None;
            // Whoever holds this list goes on holding it
            Lines.Clear();
            Lines.Add(head);
            foreach (var line in pages[at].lines) if (there || line != red) Lines.Add(line);
            Lines.AddRange(ends);
        }

        static readonly string[] NormalRed = { "Normal", "Blood red" };
        static readonly string[] OffOn = { "Off", "On" };

        static IReadOnlyList<string> ResolutionNames()
        {
            var names = new List<string>();
            foreach (var r in GameSettings.Resolutions) names.Add($"{r.x} × {r.y}");
            return names;
        }

        static IReadOnlyList<string> FrameLimitNames()
        {
            var names = new List<string>();
            foreach (int limit in GameSettings.FrameLimits) if (!Mobile.On || limit > 0 && limit <= 120) names.Add(limit > 0 ? $"{limit} fps" : "Unlimited");
            return names;
        }

        public void Refresh() { foreach (var row in rows) row.Refresh(); Sample(); }

        void Page(string style = null)
        {
            var page = new VisualElement { pickingMode = PickingMode.Ignore };
            page.AddToClassList("settings__page");
            if (style != null) page.AddToClassList("settings__page--" + style);
            rowsRoot.Add(page);
            pages.Add((page, new List<VisualElement>()));
        }

        void Row(SettingRow row) { var page = pages[pages.Count - 1]; page.root.Add(row); rows.Add(row); page.lines.Add(row); All.Add(row); }

        void Action(VisualElement parent, string label, string detail, Action chosen)
        {
            var item = new MenuItem { label = label, detail = detail };
            item.AddToClassList("menu-item");
            item.AddToClassList("menu-item--small");
            item.Chosen += chosen;
            parent.Add(item);
            ends.Add(item);
            All.Add(item);
        }
    }
}
