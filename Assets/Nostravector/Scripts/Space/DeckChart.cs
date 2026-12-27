using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// One deck of a ship as a drawing: its rooms and doors, a number for every place worth walking to, and a dot for everybody who is
    /// on it. The bow is at the top. Small in the corner while one walks about, and large with all the decks beside each other.
    /// </summary>
    public class DeckChart : VisualElement
    {
        static readonly Color Line = new Color(0.62f, 0.76f, 1f, 0.75f), Floor = new Color(0.36f, 0.50f, 0.78f, 0.20f), Here = new Color(0.56f, 0.71f, 1f, 0.42f), Lift = new Color(1f, 0.78f, 0.34f, 0.30f);
        readonly List<(Decks.Place place, Label text)> numbers = new List<(Decks.Place, Label)>();
        readonly List<VisualElement> dots = new List<VisualElement>();
        readonly VisualElement you;
        readonly float dot;
        Decks plan;
        Decks.Deck deck;
        Decks.Room mine;
        float scale;
        Vector2 middle;

        /// <param name="dot">How large the dots are.</param>
        public DeckChart(float dot)
        {
            this.dot = dot;
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            you = new VisualElement { pickingMode = PickingMode.Ignore };
            you.AddToClassList("deck__you");
            you.generateVisualContent += c =>
            {
                // An arrow that points where they look
                var r = you.contentRect;
                var p = c.painter2D;
                p.fillColor = Color.white;
                p.BeginPath();
                p.MoveTo(new Vector2(r.width * 0.5f, 0f)); p.LineTo(new Vector2(r.width * 0.92f, r.height)); p.LineTo(new Vector2(r.width * 0.5f, r.height * 0.74f)); p.LineTo(new Vector2(r.width * 0.08f, r.height));
                p.ClosePath();
                p.Fill();
            };
            Add(you);
            RegisterCallback<GeometryChangedEvent>(_ => Lay());
        }

        public void Show(DeckPlan p, int which)
        {
            var d = p.plan[which];
            bool on = which == p.deck;
            var room = on ? d.RoomAt(p.me) : null;
            if (d != deck || p.plan != plan)
            {
                plan = p.plan;
                deck = d;
                foreach (var n in numbers) n.text.RemoveFromHierarchy();
                numbers.Clear();
                foreach (var q in d.places)
                {
                    var l = new Label(q.number.ToString()) { pickingMode = PickingMode.Ignore };
                    l.AddToClassList("deck__number");
                    Add(l);
                    numbers.Add((q, l));
                }
                Lay();
            }
            if (room != mine) { mine = room; MarkDirtyRepaint(); }
            you.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            if (on)
            {
                you.BringToFront();
                Place(you, p.me, dot * 1.5f);
                you.style.rotate = new Rotate(Angle.Degrees(p.facing));
            }
            int used = 0;
            foreach (var f in p.crew)
            {
                if (f.deck != which) continue;
                if (used == dots.Count)
                {
                    var e = new VisualElement { pickingMode = PickingMode.Ignore };
                    e.AddToClassList("deck__dot");
                    Add(e);
                    dots.Add(e);
                }
                var o = dots[used++];
                o.style.display = DisplayStyle.Flex;
                o.style.backgroundColor = f.colour;
                // The companions are square, so that nobody has to tell colours apart
                float round = f.mate ? dot * 0.15f : dot * 0.5f;
                o.style.borderTopLeftRadius = o.style.borderTopRightRadius = o.style.borderBottomLeftRadius = o.style.borderBottomRightRadius = round;
                Place(o, f.at, dot);
            }
            for (int i = used; i < dots.Count; i++) dots[i].style.display = DisplayStyle.None;
        }

        void Place(VisualElement e, Vector2 at, float size)
        {
            var p = At(at);
            e.style.width = e.style.height = size;
            e.style.translate = new Translate(p.x - size * 0.5f, p.y - size * 0.5f);
        }

        /// <summary>From metres on the deck to the drawing.</summary>
        Vector2 At(Vector2 p) => new Vector2(contentRect.width * 0.5f + (p.x - middle.x) * scale, contentRect.height * 0.5f - (p.y - middle.y) * scale);

        void Lay()
        {
            if (deck == null || float.IsNaN(contentRect.width) || contentRect.width < 4f) return;
            // The same scale on every deck, so that a small deck looks small
            float wide = 2f * plan.decks.Max(d => Mathf.Max(d.bounds.x1, -d.bounds.x0)), stern = plan.decks.Min(d => d.bounds.z0), bow = plan.decks.Max(d => d.bounds.z1);
            scale = Mathf.Min((contentRect.width - 6f) / wide, (contentRect.height - 6f) / (bow - stern));
            middle = new Vector2(0f, (stern + bow) * 0.5f);
            foreach (var (place, text) in numbers)
            {
                var p = At(Numbered(place));
                text.style.translate = new Translate(p.x - 12f, p.y - 12f);
            }
            MarkDirtyRepaint();
        }

        /// <summary>A little towards the middle of the room from where one stands, so that a number is not under the arrow at once.</summary>
        Vector2 Numbered(Decks.Place p) => p.use == "lift" ? plan.lift : deck.RoomAt(p.at) is Decks.Room r && deck.places.Count(q => deck.RoomAt(q.at) == r) == 1 ? r.box.Middle : p.at;

        void Draw(MeshGenerationContext c)
        {
            if (deck == null || scale <= 0f) return;
            var p = c.painter2D;
            void Shape(Decks.Box b) { p.BeginPath(); p.MoveTo(At(new Vector2(b.x0, b.z0))); p.LineTo(At(new Vector2(b.x1, b.z0))); p.LineTo(At(new Vector2(b.x1, b.z1))); p.LineTo(At(new Vector2(b.x0, b.z1))); p.ClosePath(); }
            foreach (var r in deck.rooms)
            {
                p.fillColor = r == mine ? Here : r.kind == Quarter.Lift ? Lift : Floor;
                Shape(r.box);
                p.Fill();
            }
            p.lineWidth = Mathf.Max(1.2f, scale * 0.16f);
            p.strokeColor = Line;
            foreach (var r in deck.rooms) { Shape(r.box); p.Stroke(); }
            // Gaps where the doors are
            p.lineWidth = Mathf.Max(2.4f, scale * 0.42f);
            p.strokeColor = new Color(0.05f, 0.08f, 0.14f, 1f);
            foreach (var d in deck.doors)
            {
                var way = (d.across ? Vector2.up : Vector2.right) * (d.wide * 0.5f);
                p.BeginPath(); p.MoveTo(At(d.at - way)); p.LineTo(At(d.at + way)); p.Stroke();
            }
        }
    }

    public partial class SpaceView
    {
        VisualElement cornerMap, wholeMap, columns;
        DeckChart cornerChart;
        Label cornerTitle, cornerWho, wholeTitle;
        readonly List<(DeckChart chart, VisualElement list)> sheets = new List<(DeckChart, VisualElement)>();
        DeckPlan planned;
        Decks laid;
        string told_, whole_;

        /// <summary>The map of the ship with all her decks is open.</summary>
        public bool PlanOpen { get; private set; }

        void PlanBegin()
        {
            cornerMap = Box(hud, "deck__corner");
            cornerTitle = Text(cornerMap, "deck__title");
            cornerChart = new DeckChart(9f);
            cornerChart.AddToClassList("deck__small");
            cornerMap.Add(cornerChart);
            cornerWho = Text(cornerMap, "deck__who");
            Show(cornerMap, false);

            wholeMap = Box(over, "deck__whole");
            wholeMap.pickingMode = PickingMode.Position;
            wholeTitle = Text(wholeMap, "sheet__title");
            Text(wholeMap, "sheet__sub", Mobile.On ? "Squares are your companions, dots your residents" : "Squares are your companions, dots your residents.  M for the map of the galaxy, Esc to close");
            columns = Box(wholeMap, "deck__columns");
            var close = Text(wholeMap, "space__close", "Close");
            close.pickingMode = PickingMode.Position;
            close.RegisterCallback<ClickEvent>(_ => Unroll(false));
            Show(wholeMap, false);
        }

        /// <summary>The map in the corner, as things are now. Null when they are not aboard.</summary>
        public void Plan(DeckPlan now)
        {
            planned = now;
            Show(cornerMap, now != null && !PlanOpen);
            if (now == null) { if (PlanOpen) Unroll(false); return; }
            if (PlanOpen) { Whole(); return; }
            cornerChart.Show(now, now.deck);
            cornerTitle.text = $"DECK {now.deck}  \u00b7  {(Mobile.On ? "MAP" : "M")}";
            var d = now.plan[now.deck];
            var lines = d.places.Select(q => (q, who: string.Join(", ", now.At(now.deck, q.number).Select(f => f.name)))).Where(l => l.who.Length > 0).Select(l => $"{l.q.number}  {l.q.name}\n     {l.who}");
            string text = string.Join("\n", lines);
            if (text == told_) return;
            told_ = text;
            cornerWho.text = text;
            Show(cornerWho, text.Length > 0);
        }

        /// <summary>All the decks beside each other, with what every number stands for and who is there.</summary>
        public void Unroll(bool on)
        {
            if (on == PlanOpen || on && planned == null) return;
            PlanOpen = on;
            Show(wholeMap, on);
            Show(cornerMap, !on && planned != null);
            whole_ = null;
            if (on) Whole();
        }

        void Whole()
        {
            var p = planned;
            if (laid != p.plan)
            {
                laid = p.plan;
                columns.Clear();
                sheets.Clear();
                wholeTitle.text = p.plan.ship.name.ToUpperInvariant();
                foreach (var d in p.plan.decks)
                {
                    var column = Box(columns, "deck__column");
                    Text(column, "deck__heading", $"DECK {d.number}");
                    Text(column, "deck__name", d.name);
                    var chart = new DeckChart(12f);
                    chart.AddToClassList("deck__large");
                    column.Add(chart);
                    sheets.Add((chart, Box(column, "deck__list")));
                }
            }
            for (int i = 0; i < sheets.Count; i++) sheets[i].chart.Show(p, i + 1);
            string now = p.deck + "|" + string.Join("|", p.crew.Select(f => $"{f.name}{f.deck}.{f.number}"));
            if (now == whole_) return;
            whole_ = now;
            for (int i = 0; i < sheets.Count; i++)
            {
                var list = sheets[i].list;
                list.Clear();
                list.parent.EnableInClassList("is-on", i + 1 == p.deck);
                foreach (var q in p.plan[i + 1].places)
                {
                    var line = Box(list, "deck__line");
                    Text(line, "deck__key", q.number.ToString());
                    var words = Box(line, "deck__words");
                    Text(words, "deck__place", q.name);
                    string who = string.Join(", ", p.At(i + 1, q.number).Select(f => f.name));
                    if (who.Length > 0) Text(words, "deck__names", who);
                }
                string about = string.Join(", ", p.At(i + 1, 0).Select(f => f.name));
                if (about.Length > 0) Text(list, "deck__names", "Walking about: " + about);
            }
        }
    }
}
