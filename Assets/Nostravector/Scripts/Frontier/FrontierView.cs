using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Everything flat out in the world: name tags, speech bubbles, the chat in the corner and the conversation box. The compass, signs and map are in PlanetView.cs.</summary>
    public partial class FrontierView
    {
        static int LogLines => Mobile.On ? 3 : 6;

        class Tag
        {
            public VisualElement root;
            public Label bubble, name, about;
        }

        /// <summary>Esc: ends the conversation, or leaves for the menu.</summary>
        public event Action Cancelled;

        readonly VisualElement screen, tags, log, talk, choices, prompt, fader, hints;
        readonly Label talkWho, talkAbout, talkLine, promptText, count;
        readonly Dictionary<ResidentAgent, Tag> shown = new Dictionary<ResidentAgent, Tag>();
        readonly List<ResidentAgent> gone = new List<ResidentAgent>();
        readonly List<(Label line, float until)> entries = new List<(Label, float)>();
        /// <summary>How many live in this world.</summary>
        public int residents;
        float clock, ready;

        public FrontierView(VisualElement root, int residents)
        {
            this.residents = residents;
            screen = root.Q("screen"); tags = root.Q("tags"); log = root.Q("log"); fader = root.Q("fader"); hints = root.Q("hints");
            talk = root.Q("talk"); choices = root.Q("choices"); talkWho = root.Q<Label>("talkWho"); talkAbout = root.Q<Label>("talkAbout"); talkLine = root.Q<Label>("talkLine");
            prompt = root.Q("prompt"); promptText = root.Q<Label>("promptText"); count = root.Q<Label>("count");

            screen.RegisterCallback<NavigationCancelEvent>(e => { e.StopPropagation(); Cancelled?.Invoke(); }, TrickleDown.TrickleDown);
            // The keys that walk also mean "move the selection", which only makes sense while there is something to choose.
            screen.RegisterCallback<NavigationMoveEvent>(e =>
            {
                e.StopPropagation();
                screen.focusController.IgnoreEvent(e);
                bool left = e.direction == NavigationMoveEvent.Direction.Left, right = e.direction == NavigationMoveEvent.Direction.Right;
                int step = e.direction == NavigationMoveEvent.Direction.Down || e.direction == NavigationMoveEvent.Direction.Next ? 1
                    : e.direction == NavigationMoveEvent.Direction.Up || e.direction == NavigationMoveEvent.Direction.Previous ? -1 : 0;
                if (Sheet.Open) { Sheet.Move(step, left ? -1 : right ? 1 : 0); return; }
                if (MapOpen) { MoveChip(left ? -1 : right ? 1 : step); return; }
                if (step == 0 || choices.childCount == 0) return;
                int index = choices.IndexOf(screen.focusController.focusedElement as VisualElement);
                choices[(Mathf.Max(index, 0) + step + choices.childCount) % choices.childCount].Focus();
            }, TrickleDown.TrickleDown);
            FindSigns(root);
            FindCamp(root);
            FindDuel(root);
            // On a phone the chat hangs under the corner, however many lines that has.
            if (Mobile.On) corner.RegisterCallback<GeometryChangedEvent>(_ => log.style.top = corner.layout.yMax + 6f);
            screen.schedule.Execute(() => screen.Focus());
        }

        /// <summary>After something else had the keyboard.</summary>
        public void Refocus() => screen.Focus();

        /// <summary>What E would do now. Null for nothing.</summary>
        public void Prompt(string text)
        {
            Show(prompt, text != null);
            if (text != null) promptText.text = Keymap.Words(text);
        }

        public void Talk(ResidentAgent who, string line, params (string text, Action chosen)[] options) =>
            Ask(Speech.Name(who.who.look.callsign), Residents.Colour(who.who.alignment),
                who.who is Stranger s ? $"{s.Role}  \u00b7  {s.look.species}" : $"Level {who.level}  \u00b7  {who.who.look.People}  \u00b7  {who.who.alignment}", line, options);

        /// <summary>The same for somebody in a scene.</summary>
        public void Ask(string name, Color colour, string about, string line, params (string text, Action chosen)[] options)
        {
            bool opening = choices.childCount == 0;
            int kept = opening ? 0 : Mathf.Max(0, choices.IndexOf(screen.focusController.focusedElement as VisualElement));
            talkWho.text = name;
            talkWho.style.color = Hues.Of(name, colour);
            talkAbout.text = about;
            talkLine.text = line;
            choices.Clear();
            foreach (var (text, chosen) in options)
            {
                var item = new MenuItem { label = text };
                item.AddToClassList("talk__choice");
                item.Chosen += () => { if (clock < ready) return; AudioDirector.Instance?.Play(Cue.Confirm); chosen(); };
                choices.Add(item);
            }
            // The gamepad button that starts a conversation also means "choose", in the same moment.
            if (opening) ready = clock + 0.25f;
            Show(talk, true);
            Show(hints, false);
            choices[Mathf.Min(kept, choices.childCount - 1)].Focus();
        }

        public void StopTalking()
        {
            choices.Clear();
            Show(talk, false);
            Show(hints, !dueling);
            screen.Focus();
        }

        public void Log(ResidentAgent who, string text)
        {
            var line = new Label($"<color=#{ColorUtility.ToHtmlStringRGB(Residents.Colour(who.who.alignment))}>{Speech.Name(who.who.look.callsign)}</color>  {text}") { pickingMode = PickingMode.Ignore };
            line.AddToClassList("log__line");
            log.Add(line);
            entries.Add((line, clock + 16f));
            while (entries.Count > LogLines) Drop();
        }

        void Drop()
        {
            entries[0].line.RemoveFromHierarchy();
            entries.RemoveAt(0);
        }

        public void Tick(float dt, float fade, List<ResidentAgent> around, int ours, ResidentAgent talking, Camera view, bool home)
        {
            clock += dt;
            TickSigns();
            TickLevel();
            TickDuel(dt);
            fader.style.opacity = fade;
            while (entries.Count > 0 && entries[0].until < clock) Drop();
            foreach (var (line, until) in entries) line.style.opacity = Mathf.Clamp01((until - clock) / 2f);
            count.text = purse != null ? purse : !home ? ""
                : residents == 0 ? Mobile.On ? "Nobody lives here yet. Choose Residents in the menu." : "Nobody lives here yet. Press J to make a resident."
                : ours == 0 ? "Everybody is elsewhere on Earth. They come and go every few minutes."
                : ours == 1 ? "1 resident nearby" : $"{ours} residents nearby";

            foreach (var a in around) Place(a, talking, view);
            gone.Clear();
            foreach (var a in shown.Keys) if (!around.Contains(a)) gone.Add(a);
            foreach (var a in gone) { shown[a].root.RemoveFromHierarchy(); shown.Remove(a); }
        }

        void Place(ResidentAgent a, ResidentAgent talking, Camera view)
        {
            if (!shown.TryGetValue(a, out var tag)) shown[a] = tag = Make(a);
            var head = a.actor.Head.position + Vector3.up * 0.42f;
            float away = (head - view.transform.position).magnitude;
            bool ahead = view.WorldToViewportPoint(head).z > 0.2f && talking == null && !dueling && a.actor.gameObject.activeSelf && screen.panel != null;
            tag.root.style.display = ahead ? DisplayStyle.Flex : DisplayStyle.None;
            if (!ahead) return;
            var spot = RuntimePanelUtils.CameraTransformWorldToPanel(screen.panel, head, view);
            tag.root.style.left = spot.x;
            tag.root.style.top = spot.y;
            tag.root.style.opacity = Mathf.Clamp01((36f - away) / 10f);
            tag.bubble.text = a.saying ?? "";
            tag.bubble.style.display = a.saying != null && away < 24f ? DisplayStyle.Flex : DisplayStyle.None;
            tag.about.text = a.who is Stranger s ? $"{s.Role}  \u00b7  {s.look.species}" : $"Level {a.level}  \u00b7  {a.who.look.People}";
            tag.about.style.display = away < 14f ? DisplayStyle.Flex : DisplayStyle.None;
        }

        Tag Make(ResidentAgent a)
        {
            Label Text(VisualElement parent, string style)
            {
                var label = new Label { pickingMode = PickingMode.Ignore };
                label.AddToClassList(style);
                parent.Add(label);
                return label;
            }
            var tag = new Tag { root = new VisualElement { pickingMode = PickingMode.Ignore } };
            tag.root.AddToClassList("tag");
            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.AddToClassList("tag__box");
            tag.root.Add(box);
            tag.bubble = Text(box, "tag__bubble");
            tag.name = Text(box, "tag__name");
            tag.about = Text(box, "tag__about");
            tag.name.text = Speech.Name(a.who.look.callsign);
            tag.name.style.color = Residents.Colour(a.who.alignment);
            tags.Add(tag.root);
            return tag;
        }

        static void Show(VisualElement element, bool on) => element.EnableInClassList("is-on", on);
    }
}
