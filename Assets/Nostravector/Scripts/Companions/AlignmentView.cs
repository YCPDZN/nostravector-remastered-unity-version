using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Somebody on the alignment screen: the player, or a companion who is with them.</summary>
    public class Charted
    {
        public string id = "", name = "", title = "";
        public float at, influence;
        /// <summary>UNKNOWN, with a question mark.</summary>
        public bool unread;
        /// <summary>The player has no influence bar.</summary>
        public bool you;
        /// <summary>Null for the player.</summary>
        public CompanionFile file;
        public float Dusk => you ? Morals.Dusk(at) : Morals.Dusk(at, file);
        /// <summary>"Chaotic Good", and for the player their rank.</summary>
        public string Called => unread ? "UNKNOWN" : you || file == null ? Morals.Rank(at) : Morals.Named(file, at).ToUpperInvariant();
        public Func<Transform, PrologueActor> dress;
    }

    /// <summary>
    /// L: the alignment chart, as in the browser game. Whoever is selected stands beside the large chart, and everybody who travels with
    /// the player has a card with a small one.
    /// </summary>
    public class AlignmentView
    {
        const string Note = "Heroic companions favour good deeds and dislike evil ones, and villainous companions the reverse. Gain influence with them and they move towards your side; lose it and they move away from it. Those who have not made up their minds drift with whatever you do. Nobody leaves you over it.";

        class Card : MenuItem { public Charted who; }

        readonly VisualElement cover = new VisualElement(), figure = Box("align__figure"), trust = Box("align__trust"), cards = Box("align__cards");
        readonly Label name = Line("align__name"), rank = Line("align__rank"), number = Line("align__number"), none = Line("align__none");
        readonly AlignmentChart chart = new AlignmentChart(26f, 36f);
        readonly List<MenuItem> lines = new List<MenuItem>();
        readonly VisualElement bar;
        readonly MenuItem away;
        readonly Action closed;
        Portrait stage;
        Charted now;
        int changedAt = -10;

        public bool Open { get; private set; }
        /// <summary>The press that opened or closed it must not count twice.</summary>
        public bool JustChanged => Time.frameCount - changedAt < 3;

        public AlignmentView(VisualElement root, Action closed)
        {
            this.closed = closed;
            // The style sheets may sit on the screen beside this rather than on the root above it.
            foreach (var other in root.Children())
                for (int i = 0; i < other.styleSheets.count; i++) if (!cover.styleSheets.Contains(other.styleSheets[i])) cover.styleSheets.Add(other.styleSheets[i]);
            cover.AddToClassList("align");
            var page = Box("align__page");
            cover.Add(page);
            page.Add(Line("align__title", "ALIGNMENT"));
            var body = Box("align__body");
            page.Add(body);

            var large = Box("align__large");
            body.Add(large);
            chart.AddToClassList("align__chart");
            large.Add(chart);
            var names = Box("align__names");
            names.Add(Line("align__hero", "ENLIGHTENED HERO"));
            names.Add(Line("align__grey", "NEUTRAL"));
            names.Add(Line("align__villain", "AWAKENED VILLAIN"));
            large.Add(names);
            large.Add(figure);

            var side = Box("align__side");
            body.Add(side);
            side.Add(name);
            side.Add(rank);
            side.Add(number);
            trust.Add(Line("align__small", "INFLUENCE"));
            bar = Influence(trust);
            side.Add(trust);
            var list = Mobile.Rows(side);
            list.Add(cards);
            none.text = "No companions with you right now.";
            side.Add(none);

            page.Add(Line("align__note", Note));
            away = new MenuItem { label = "BACK" };
            away.AddToClassList("menu-item");
            away.AddToClassList("menu-item--small");
            away.Chosen += Close;
            page.Add(away);
            cover.style.display = DisplayStyle.None;
            root.Add(cover);

            cover.RegisterCallback<NavigationMoveEvent>(e =>
            {
                e.StopPropagation();
                cover.focusController.IgnoreEvent(e);
                int step = e.direction == NavigationMoveEvent.Direction.Down || e.direction == NavigationMoveEvent.Direction.Right || e.direction == NavigationMoveEvent.Direction.Next ? 1
                    : e.direction == NavigationMoveEvent.Direction.Up || e.direction == NavigationMoveEvent.Direction.Left || e.direction == NavigationMoveEvent.Direction.Previous ? -1 : 0;
                if (step == 0) return;
                int index = Mathf.Max(lines.IndexOf(cover.focusController.focusedElement as MenuItem), 0);
                lines[(index + step + lines.Count) % lines.Count].Focus();
            }, TrickleDown.TrickleDown);
            cover.RegisterCallback<NavigationCancelEvent>(e => { e.StopPropagation(); if (!JustChanged) Close(); }, TrickleDown.TrickleDown);
        }

        public void Show(List<Charted> people)
        {
            Open = true;
            changedAt = Time.frameCount;
            cover.style.display = DisplayStyle.Flex;
            Around(false);
            if (stage == null) { stage = Portrait.Begin(620, 760); figure.style.backgroundImage = Background.FromRenderTexture(stage.Picture); }
            cards.Clear();
            lines.Clear();
            foreach (var who in people)
            {
                var card = new Card { who = who, label = who.name };
                card.AddToClassList("align__card");
                var small = new AlignmentChart(12f, 18f);
                small.AddToClassList("align__mini");
                small.Show(who.at, who.unread);
                card.Insert(0, small);
                var text = Box("align__about");
                var called = card[1];
                text.Add(called);
                var state = Line("align__state", who.unread ? "UNKNOWN" : $"{who.Called}   {Morals.Number(who.at)}");
                state.style.color = who.unread ? Palette.Slate : Morals.Colour(who.at);
                text.Add(state);
                if (!who.you) Fill(Influence(text), who.influence);
                card.Add(text);
                card.RegisterCallback<FocusEvent>(_ => Feature(who));
                lines.Add(card);
                cards.Add(card);
            }
            lines.Add(away);
            none.style.display = people.Count > 1 ? DisplayStyle.None : DisplayStyle.Flex;
            now = null;
            Feature(people[0]);
            cover.schedule.Execute(() => { if (Open) lines[0].Focus(); }).StartingIn(20);
        }

        /// <summary>Puts one of them beside the large chart.</summary>
        void Feature(Charted who)
        {
            if (now == who) return;
            bool first = now == null;
            now = who;
            foreach (var l in lines) if (l is Card card) card.EnableInClassList("is-chosen", card.who == who);
            chart.Show(who.at, who.unread, !first);
            name.text = who.title.Length > 0 ? $"{who.name}  \u00b7  {who.title}" : who.name;
            rank.text = who.unread ? "UNKNOWN" : Morals.Rank(who.at);
            rank.style.color = who.unread ? Palette.Slate : Morals.Colour(who.at);
            number.text = who.unread ? "Nobody can read him." : who.you ? Morals.Number(who.at) : $"{Morals.Number(who.at)}  \u00b7  {Morals.Named(who.file, who.at)}";
            trust.style.display = who.you ? DisplayStyle.None : DisplayStyle.Flex;
            Fill(bar, who.influence);
            stage.Show(who.id, who.dress, who.Dusk);
        }

        public void Close()
        {
            if (!Open) return;
            Open = false;
            changedAt = Time.frameCount;
            (cover.focusController?.focusedElement as VisualElement)?.Blur();
            cover.style.display = DisplayStyle.None;
            Around(true);
            figure.style.backgroundImage = StyleKeyword.None;
            if (stage != null) UnityEngine.Object.Destroy(stage.gameObject);
            stage = null;
            closed();
        }

        /// <summary>Objectives, prompts and name tags step aside while the chart is open.</summary>
        void Around(bool on)
        {
            foreach (var other in cover.parent.Children())
                if (other != cover) other.style.opacity = on ? new StyleFloat(StyleKeyword.Null) : 0f;
        }

        public void Tick(float dt)
        {
            if (!Open) return;
            chart.Tick(dt);
            // Clicking beside the cards drops the focus; this picks it up again.
            if (!JustChanged && cover.panel != null && cover.focusController.focusedElement == null && lines.Count > 0) (lines.Find(l => l is Card c && c.who == now) ?? lines[0]).Focus();
        }

        // ------------------------------------------------------------ pieces

        static VisualElement Influence(VisualElement parent)
        {
            var track = Box("align__track");
            var left = Box("align__left");
            track.Add(left);
            parent.Add(track);
            return left;
        }

        static void Fill(VisualElement left, float influence) => left.style.width = Length.Percent(influence);

        static VisualElement Box(string style)
        {
            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.AddToClassList(style);
            return box;
        }

        static Label Line(string style, string text = "")
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(style);
            return label;
        }
    }
}
