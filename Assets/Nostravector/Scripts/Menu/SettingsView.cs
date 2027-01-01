using System;
using System.Collections.Generic;
using UnityEngine;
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

    /// <summary>Fills the settings panel and hands its focusable lines back to the menu.</summary>
    public class SettingsView
    {
        public readonly List<VisualElement> Lines = new List<VisualElement>();
        readonly VisualElement rowsRoot;
        readonly List<SettingRow> rows = new List<SettingRow>();
        readonly SettingRow red;
        readonly int place;

        public SettingsView(VisualElement root, Action back)
        {
            var title = new Label("SETTINGS") { pickingMode = PickingMode.Ignore };
            title.AddToClassList("view__title");
            root.Add(title);
            rowsRoot = Mobile.Rows(root);

            Group("Audio");
            Row(new SliderRow("Master volume", "Everything you hear.", () => GameSettings.Master, v => GameSettings.Master = v));
            Row(new SliderRow("Music", "The score.", () => GameSettings.Music, v => GameSettings.Music = v));
            Row(new SliderRow("Effects", "Interface and world sound.", () => GameSettings.Effects, v => GameSettings.Effects = v));

            Group("Display");
            // A phone has one screen and one window, and always waits for the display.
            if (!Mobile.On) Row(new ChoiceRow("Resolution", "Takes effect immediately in a build.", ResolutionNames, () => GameSettings.ResolutionIndex, v => GameSettings.Resolution = v));
            if (!Mobile.On) Row(new ChoiceRow("Window mode", "Takes effect immediately in a build.", () => GameSettings.WindowModes, () => GameSettings.WindowMode, v => GameSettings.WindowMode = v));
            Row(new ChoiceRow("Graphics quality", "Shadows, cloud detail, star density and render scale.", () => QualitySettings.names, () => GameSettings.Quality, v => GameSettings.Quality = v));
            if (!Mobile.On) Row(new ChoiceRow("VSync", "Matches the frame rate to your screen.", () => OffOn, () => GameSettings.VSync ? 1 : 0, v => GameSettings.VSync = v == 1));
            Row(new ChoiceRow("Frame rate limit", Mobile.On ? "30 keeps the phone cooler and the battery fuller." : "Used only while VSync is off.", FrameLimitNames, () => GameSettings.FrameLimit, v => GameSettings.FrameLimit = v));
            Row(new SliderRow("Brightness", "Raise it until the far peaks are just visible.", () => GameSettings.Brightness, v => GameSettings.Brightness = v));

            red = new ChoiceRow("Interface", "Blood red, as it was in Chapter IV, or the way it has always been.", () => NormalRed, () => GameSettings.BloodRed ? 1 : 0, v => GameSettings.BloodRed = v == 1);
            place = Lines.Count;
            Row(red);
            Reach(0);

            Group("Game");
            Row(new ChoiceRow("Autosave", "Keeps your place while you play, and when you close the game. Off: only when you save, go back to the menu or get on in the story.", () => GameSettings.AutosaveNames, () => GameSettings.Autosave, v => GameSettings.Autosave = v));

            Group("Accessibility");
            Row(new ChoiceRow("Reduced motion", "Shorter camera moves, no drift or pointer parallax.", () => OffOn, () => GameSettings.ReducedMotion ? 1 : 0, v => GameSettings.ReducedMotion = v == 1));

            var actions = new VisualElement { pickingMode = PickingMode.Ignore };
            actions.AddToClassList("settings__actions");
            root.Add(actions);
            Action(actions, "RESET TO DEFAULTS", "Restores every option on this page.", () =>
            {
                GameSettings.ResetToDefaults();
                Refresh();
                AudioDirector.Instance?.Play(Cue.Confirm);
            });
            Action(actions, "BACK", "", back);
        }

        /// <summary>The colour of everything is a choice only once Chapter V has begun.</summary>
        public void Reach(int chapter)
        {
            bool there = chapter >= 5;
            red.style.display = there ? DisplayStyle.Flex : DisplayStyle.None;
            if (there == Lines.Contains(red)) return;
            if (there) Lines.Insert(place, red); else Lines.Remove(red);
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

        public void Refresh() { foreach (var row in rows) row.Refresh(); }

        void Group(string name)
        {
            var label = new Label(name) { pickingMode = PickingMode.Ignore };
            label.AddToClassList("group");
            rowsRoot.Add(label);
        }

        void Row(SettingRow row) { rowsRoot.Add(row); rows.Add(row); Lines.Add(row); }

        void Action(VisualElement parent, string label, string detail, Action chosen)
        {
            var item = new MenuItem { label = label, detail = detail };
            item.AddToClassList("menu-item");
            item.AddToClassList("menu-item--small");
            item.Chosen += chosen;
            parent.Add(item);
            Lines.Add(item);
        }
    }
}
