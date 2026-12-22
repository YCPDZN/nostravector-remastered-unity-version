using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>The compass, the sign that says where you are, the fuel gauge, what people of the story say, and the map of the world.</summary>
    public partial class FrontierView
    {
        const float Seen = 75f;
        static readonly string[] Winds = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };

        VisualElement marks, goal, tank, fuel, notice, speech, skip, barTop, barBottom, atlas, sheet, corner, compass;
        Label place, where, goalText, noticeSmall, noticeBig, who, line, atlasNote, goalMark;
        readonly Label[] winds = new Label[8];
        readonly Dictionary<string, VisualElement> dots = new Dictionary<string, VisualElement>();
        float noticeUntil, tankUntil;
        bool filming;

        public bool MapOpen { get; private set; }

        void FindSigns(VisualElement root)
        {
            marks = root.Q("marks"); goal = root.Q("goal"); tank = root.Q("tank"); fuel = root.Q("fuel"); notice = root.Q("notice"); speech = root.Q("speech");
            skip = root.Q("skip"); barTop = root.Q("barTop"); barBottom = root.Q("barBottom"); atlas = root.Q("atlas"); sheet = root.Q("sheet"); corner = root.Q("corner"); compass = root.Q("compass");
            place = root.Q<Label>("place"); where = root.Q<Label>("where"); goalText = root.Q<Label>("goalText"); noticeSmall = root.Q<Label>("noticeSmall"); noticeBig = root.Q<Label>("noticeBig");
            who = root.Q<Label>("who"); line = root.Q<Label>("line"); atlasNote = root.Q<Label>("atlasNote");
            for (int i = 0; i < 8; i++)
            {
                winds[i] = new Label(Winds[i]) { pickingMode = PickingMode.Ignore };
                winds[i].AddToClassList("compass__mark");
                marks.Add(winds[i]);
            }
            goalMark = new Label { pickingMode = PickingMode.Ignore };
            goalMark.AddToClassList("compass__mark");
            goalMark.AddToClassList("compass__mark--goal");
            marks.Add(goalMark);
            sheet.style.backgroundImage = new StyleBackground(Resources.Load<Texture2D>("Planet/Planet_Chart"));
        }

        public void Sign(string name, string details)
        {
            place.text = name.ToUpperInvariant();
            where.text = details;
        }

        public void Goal(string text)
        {
            goal.style.display = text == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (text != null) goalText.text = text;
        }

        /// <param name="north">Where true north lies, in the camera's own degrees.</param>
        /// <param name="toGoal">The same for the goal; null for none.</param>
        public void Compass(float facing, float north, float? toGoal, string distance)
        {
            float wide = compass.resolvedStyle.width;           // narrower on a phone
            if (float.IsNaN(wide)) return;
            void Set(Label label, float angle)
            {
                float off = Mathf.DeltaAngle(facing, angle);
                label.style.display = Mathf.Abs(off) < Seen ? DisplayStyle.Flex : DisplayStyle.None;
                label.style.left = wide * 0.5f + off / Seen * wide * 0.5f;
                label.style.opacity = Mathf.Clamp01((Seen - Mathf.Abs(off)) / 18f);
            }
            for (int i = 0; i < 8; i++) Set(winds[i], north + i * 45f);
            goalMark.style.display = DisplayStyle.None;
            if (!toGoal.HasValue) return;
            // A goal behind you waits at the edge.
            float turn = Mathf.Clamp(Mathf.DeltaAngle(facing, toGoal.Value), -Seen * 0.86f, Seen * 0.86f);
            Set(goalMark, facing + turn);
            goalMark.style.opacity = 1f;
            goalMark.style.top = 22f;
            goalMark.text = distance;
        }

        public void Fuel(float amount, bool used)
        {
            if (used) tankUntil = clock + 1.6f;
            Show(tank, clock < tankUntil || amount < 0.99f);
            fuel.style.width = Length.Percent(amount * 100f);
            fuel.style.backgroundColor = amount < 0.22f ? Palette.Ember : Palette.Signal;
        }

        public void Notice(string small, string big, float seconds)
        {
            noticeSmall.text = small;
            noticeBig.text = big;
            noticeUntil = clock + seconds;
            Show(notice, true);
        }

        public void Speak(string name, bool cold)
        {
            who.text = name;
            line.text = "";
            speech.EnableInClassList("speech--cold", cold);
            Show(speech, true);
        }

        /// <summary>The rest of the words are already there but unseen, so the lines do not jump while they are typed.</summary>
        public void Type(string text, int letters)
        {
            letters = Mathf.Clamp(letters, 0, text.Length);
            line.text = letters >= text.Length ? text : $"{text.Substring(0, letters)}<alpha=#00>{text.Substring(letters)}";
        }

        public void Hush() => Show(speech, false);
        public void Skip(bool on) => Show(skip, on);
        public bool SkipTapped => skip.ClassListContains("is-on") && Mobile.TappedOn(skip);

        public void Letterbox(bool on)
        {
            filming = on;
            Show(barTop, on);
            Show(barBottom, on);
            Show(hints, !on);
            if (on) { noticeUntil = 0f; Prompt(null); }
        }

        void TickSigns()
        {
            if (clock > noticeUntil) Show(notice, false);
            float shown = filming || MapOpen ? 0f : 1f;
            corner.style.opacity = compass.style.opacity = log.style.opacity = tags.style.opacity = shown;
        }

        // ------------------------------------------------------------ the map

        public void Map(bool open, string note)
        {
            MapOpen = open;
            Show(atlas, open);
            Show(hints, !open);
            atlasNote.text = note;
        }

        public void Dot(string name, string style, double latitude, double longitude, bool on)
        {
            if (!dots.TryGetValue(name, out var dot))
            {
                dots[name] = dot = new VisualElement { pickingMode = PickingMode.Ignore };
                dot.AddToClassList("atlas__dot");
                if (style.Length > 0) dot.AddToClassList("atlas__dot--" + style);
                var label = new Label(name) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("atlas__name");
                dot.Add(label);
                sheet.Add(dot);
            }
            dot.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            dot.style.left = Length.Percent((float)(longitude / 360.0 + 0.5) * 100f);
            dot.style.top = Length.Percent((float)(0.5 - latitude / 180.0) * 100f);
        }
    }
}
