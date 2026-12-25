using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>How a blow got through, for how it is written on the screen.</summary>
    public enum Blow { Plain, Heavy, Blocked, Opening, Flash }

    /// <summary>
    /// A bar cut at a slant, like the marks in the menu: health, breath or rage. What was just lost stays lit for a moment before it
    /// drains away, so a blow can be read from the bar.
    /// </summary>
    public class Gauge : VisualElement
    {
        /// <summary>The colour of what is left, and of what was just lost.</summary>
        public Color full = Palette.Frost, lost = new Color(1f, 0.42f, 0.30f);
        /// <summary>Marks that cut it into so many parts. 0 for none.</summary>
        public int parts;
        /// <summary>Empties towards the right instead of the left.</summary>
        public bool turned;
        /// <summary>Empties towards the middle.</summary>
        public bool both;
        float left = 1f, trail = 1f, wait, flash;
        bool set;

        public Gauge(string style)
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("gauge");
            foreach (string one in style.Split(' ')) AddToClassList(one);
            generateVisualContent += Draw;
        }

        /// <summary>Fills it to where it is, without a fuss.</summary>
        public void Reset() => set = false;

        public void Show(float to, Color colour)
        {
            to = Mathf.Clamp01(to);
            if (!set) { set = true; left = trail = to; flash = wait = 0f; full = colour; MarkDirtyRepaint(); return; }
            if (Mathf.Approximately(to, left) && colour == full) return;
            if (to < left - 0.012f) { wait = 0.42f; flash = 1f; }
            left = to;
            full = colour;
            trail = Mathf.Max(trail, left);
            MarkDirtyRepaint();
        }

        public void Tick(float dt)
        {
            if (flash <= 0f && trail <= left) return;
            flash = Mathf.MoveTowards(flash, 0f, dt * 4.5f);
            if ((wait -= dt) <= 0f) trail = Mathf.MoveTowards(trail, left, dt * (0.25f + 1.6f * (trail - left)));
            MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext context)
        {
            var r = contentRect;
            if (r.width < 4f || r.height < 1f) return;
            var p = context.painter2D;
            float lean = r.height * 0.55f;
            void Piece(float from, float to, float top, float bottom, Color colour)
            {
                if (to - from < 0.0005f || colour.a <= 0f) return;
                float Across(float k, float y) => k * (r.width - lean) + lean * (1f - y);
                p.fillColor = colour;
                p.BeginPath();
                p.MoveTo(new Vector2(Across(from, top), top * r.height)); p.LineTo(new Vector2(Across(to, top), top * r.height));
                p.LineTo(new Vector2(Across(to, bottom), bottom * r.height)); p.LineTo(new Vector2(Across(from, bottom), bottom * r.height));
                p.ClosePath();
                p.Fill();
            }
            void Part(float from, float to, float top, float bottom, Color colour)
            {
                if (both) { Piece(0.5f - to * 0.5f, 0.5f - from * 0.5f, top, bottom, colour); Piece(0.5f + from * 0.5f, 0.5f + to * 0.5f, top, bottom, colour); }
                else if (turned) Piece(1f - to, 1f - from, top, bottom, colour);
                else Piece(from, to, top, bottom, colour);
            }
            Piece(0f, 1f, 0f, 1f, new Color(0.012f, 0.016f, 0.032f, 0.72f));
            Part(left, trail, 0.10f, 0.90f, lost);
            if (left > 0f)
            {
                Part(0f, left, 0.10f, 0.90f, Color.Lerp(full, new Color(0f, 0f, 0f, full.a), 0.20f));
                Part(0f, left, 0.10f, 0.50f, full);
                Part(0f, left, 0.10f, 0.24f, new Color(1f, 1f, 1f, 0.28f));
                if (flash > 0f) Part(0f, left, 0.10f, 0.90f, new Color(1f, 1f, 1f, 0.75f * flash));
                // A bright edge where it ends
                float end = Mathf.Min(left, 2.5f / Mathf.Max(r.width, 1f) * (both ? 2f : 1f));
                if (left < 0.999f) Part(left - end, left, 0f, 1f, Color.white);
            }
            for (int i = 1; i < parts; i++) { float k = (float)i / parts, w = 0.8f / r.width; Piece(k - w, k + w, 0f, 1f, new Color(0.012f, 0.016f, 0.032f, 0.85f)); }
            p.strokeColor = Color.Lerp(new Color(0.80f, 0.83f, 0.88f, 0.42f), Color.white, flash);
            p.lineWidth = 1.2f;
            p.lineJoin = LineJoin.Miter;
            p.BeginPath();
            p.MoveTo(new Vector2(lean, 0f)); p.LineTo(new Vector2(r.width, 0f)); p.LineTo(new Vector2(r.width - lean, r.height)); p.LineTo(new Vector2(0f, r.height));
            p.ClosePath();
            p.Stroke();
        }
    }

    /// <summary>
    /// The mark on whoever is fought: four short arcs that turn slowly. When the moment to strike back has come they snap shut around a
    /// bright point, and while the other one is open they burn.
    /// </summary>
    public class Reticle : VisualElement
    {
        float turn, near = 1f, heat;
        bool now, open;

        public Reticle()
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("duel__reticle");
            generateVisualContent += Draw;
        }

        public void Set(bool now, bool open)
        {
            if (now && !this.now) near = 2.3f;
            this.now = now; this.open = open;
        }

        public void Tick(float dt)
        {
            turn = Mathf.Repeat(turn + dt * (open ? 130f : 26f), 360f);
            near = Mathf.MoveTowards(near, now ? 0.62f : 1f, dt * (now ? 6.5f : 3f));
            heat = Mathf.MoveTowards(heat, open || now ? 1f : 0f, dt * 7f);
            MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            var c = contentRect.center;
            float size = contentRect.width * 0.25f * near;
            var colour = now ? Color.white : Color.Lerp(new Color(0.92f, 0.95f, 1f, 0.62f), Palette.Ember, open ? heat : 0f);
            p.lineCap = LineCap.Butt;
            for (int pass = 0; pass < 2; pass++)
            {
                // First dark, a little wider, so it can be seen against snow.
                p.strokeColor = pass == 0 ? new Color(0.012f, 0.016f, 0.032f, 0.55f * colour.a) : colour;
                p.lineWidth = (now ? 4.5f : 3f + heat) + (pass == 0 ? 2.4f : 0f);
                for (int i = 0; i < 4; i++)
                {
                    float a = turn + i * 90f;
                    p.BeginPath();
                    p.Arc(c, size, Angle.Degrees(a - 24f), Angle.Degrees(a + 24f));
                    p.Stroke();
                }
                float d = (now ? 8.5f : 5.4f + 2f * heat) + (pass == 0 ? 1.6f : 0f);
                p.fillColor = pass == 0 ? new Color(0.012f, 0.016f, 0.032f, 0.6f) : colour;
                p.BeginPath();
                p.MoveTo(c + new Vector2(0f, -d)); p.LineTo(c + new Vector2(d, 0f)); p.LineTo(c + new Vector2(0f, d)); p.LineTo(c + new Vector2(-d, 0f));
                p.ClosePath();
                p.Fill();
            }
        }
    }
}
