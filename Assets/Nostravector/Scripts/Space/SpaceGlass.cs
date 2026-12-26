using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What the cockpit draws over a fight: where the nose points, who is out there and how much is left of them, and where to shoot so that it hits.</summary>
    public class SpaceGlass : VisualElement
    {
        struct Mark { public Vector2 at; public Color colour; public bool aimed, away, thing; public float shield, hull, turn; }
        readonly List<Mark> marks = new List<Mark>();
        readonly List<Label> labels = new List<Label>();
        int used;
        Vector2? nose, aim;
        bool wide;
        float struck;

        public SpaceGlass()
        {
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.left = style.top = style.right = style.bottom = 0f;
            generateVisualContent += Draw;
        }

        public void Clear_() { marks.Clear(); used = 0; nose = aim = null; }
        public void Struck() => struck = 1f;

        /// <summary>Where a place of the scene is on the glass, and whether it is in front.</summary>
        (Vector2 at, bool ahead) On(Camera view, Vector3 at)
        {
            var p = view.WorldToViewportPoint(at);
            var size = contentRect.size;
            return (new Vector2(p.x * size.x, (1f - p.y) * size.y), p.z > 0f);
        }

        public void Nose(Camera view, Vector3 at, bool pulsing) { var (p, ahead) = On(view, at); nose = ahead ? p : (Vector2?)null; wide = pulsing; }
        public void Aim(Camera view, Vector3 at) { var (p, ahead) = On(view, at); aim = ahead ? p : (Vector2?)null; }

        public void Foe(Camera view, Vector3 at, Color c, bool aimed, float shield, float hull, string text)
        {
            var (p, ahead) = On(view, at);
            var size = contentRect.size;
            if (float.IsNaN(size.x) || size.x < 1f) return;
            var middle = size * 0.5f;
            bool away = !ahead || p.x < 24f || p.y < 24f || p.x > size.x - 24f || p.y > size.y - 24f;
            float turn = 0f;
            if (away)
            {
                // On a ring around the middle, in the direction they are to be found
                var way = (p - middle) * (ahead ? 1f : -1f);
                if (way.sqrMagnitude < 1f) way = new Vector2(0f, 1f);
                way.Normalize();
                p = middle + way * (Mathf.Min(size.x, size.y) * 0.36f);
                turn = Mathf.Atan2(way.y, way.x);
            }
            marks.Add(new Mark { at = p, colour = c, aimed = aimed, away = away, shield = Mathf.Clamp01(shield), hull = Mathf.Clamp01(hull), turn = turn });
            if (text.Length == 0 || away && !aimed) return;
            if (used == labels.Count) { var l = new Label { pickingMode = PickingMode.Ignore }; l.AddToClassList("glass__text"); Add(l); labels.Add(l); }
            var label = labels[used++];
            label.style.display = DisplayStyle.Flex;
            label.style.color = c;
            label.text = text;
            label.style.translate = new Translate(p.x - 100f, p.y + (aimed ? 40f : 22f));
        }

        public void Thing(Camera view, Vector3 at, Color c)
        {
            var (p, ahead) = On(view, at);
            if (ahead) marks.Add(new Mark { at = p, colour = c, thing = true });
        }

        public void Show_()
        {
            for (int i = used; i < labels.Count; i++) labels[i].style.display = DisplayStyle.None;
            struck = Mathf.MoveTowards(struck, 0f, Time.deltaTime * 5f);
            MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext c)
        {
            // Not before it has been given its place
            if (float.IsNaN(contentRect.width) || contentRect.width < 1f) return;
            var p = c.painter2D;
            void Line(Color colour, float width, params Vector2[] points)
            {
                p.strokeColor = colour; p.lineWidth = width;
                p.BeginPath();
                p.MoveTo(points[0]);
                for (int i = 1; i < points.Length; i++) p.LineTo(points[i]);
                p.Stroke();
            }
            void Bar(Vector2 at, float w, float much, Color colour)
            {
                Line(new Color(1f, 1f, 1f, 0.16f), 3f, at, at + new Vector2(w, 0f));
                if (much > 0.01f) Line(colour, 3f, at, at + new Vector2(w * much, 0f));
            }
            if (nose is Vector2 n)
            {
                var frost = new Color(0.95f, 0.96f, 1f, wide ? 0.35f : 0.85f);
                foreach (float a in new[] { 0f, 90f, 180f, 270f })
                {
                    float r = a * Mathf.Deg2Rad; var way = new Vector2(Mathf.Cos(r), Mathf.Sin(r));
                    Line(frost, 1.6f, n + way * (wide ? 26f : 11f), n + way * (wide ? 34f : 20f));
                }
                p.strokeColor = frost; p.lineWidth = 1.4f;
                p.BeginPath(); p.Arc(n, 2.2f, 0f, 360f); p.Stroke();
                if (struck > 0f)
                    foreach (float a in new[] { 45f, 135f, 225f, 315f }) { float r = a * Mathf.Deg2Rad; var way = new Vector2(Mathf.Cos(r), Mathf.Sin(r)); Line(new Color(1f, 0.85f, 0.6f, struck), 2.4f, n + way * 9f, n + way * 18f); }
            }
            foreach (var m in marks)
            {
                if (m.thing) { Line(m.colour, 1.6f, m.at + new Vector2(0f, -8f), m.at + new Vector2(8f, 0f), m.at + new Vector2(0f, 8f), m.at + new Vector2(-8f, 0f), m.at + new Vector2(0f, -8f)); continue; }
                if (m.away)
                {
                    Vector2 way = new Vector2(Mathf.Cos(m.turn), Mathf.Sin(m.turn)), side = new Vector2(-way.y, way.x);
                    p.fillColor = m.colour;
                    p.BeginPath(); p.MoveTo(m.at + way * 17f); p.LineTo(m.at + side * 10f - way * 4f); p.LineTo(m.at - side * 10f - way * 4f); p.ClosePath(); p.Fill();
                    continue;
                }
                float s = m.aimed ? 24f : 13f, k = s * 0.42f;
                foreach (int x in new[] { -1, 1 }) foreach (int y in new[] { -1, 1 }) Line(m.colour, m.aimed ? 2.4f : 1.6f, m.at + new Vector2(x * s, y * (s - k)), m.at + new Vector2(x * s, y * s), m.at + new Vector2(x * (s - k), y * s));
                if (m.shield > 0f) Bar(m.at + new Vector2(-s, -s - 12f), s * 2f, m.shield, new Color(0.45f, 0.75f, 1f));
                Bar(m.at + new Vector2(-s, -s - 7f), s * 2f, m.hull, m.colour);
            }
            if (aim is Vector2 a_)
            {
                var gold = new Color(1f, 0.82f, 0.38f, 0.95f);
                p.strokeColor = gold; p.lineWidth = 2f;
                p.BeginPath(); p.Arc(a_, 11f, 0f, 360f); p.Stroke();
                p.fillColor = gold;
                p.BeginPath(); p.Arc(a_, 2.4f, 0f, 360f); p.Fill();
                if (nose is Vector2 from && (a_ - from).magnitude > 30f) { var way = (a_ - from).normalized; Line(new Color(1f, 0.82f, 0.38f, 0.28f), 1.2f, from + way * 24f, a_ - way * 13f); }
            }
        }
    }
}
