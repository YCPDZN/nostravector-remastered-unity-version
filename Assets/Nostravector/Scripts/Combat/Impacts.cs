using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What a blow looks like where it lands: the line that the blade drew, a flash, a ring in the air and sparks that fly on the way the
    /// blow went. Everything is light that is added to the picture, so it reads in snow as well as at night. Bout.cs says what happened.
    /// </summary>
    public class Impacts : MonoBehaviour
    {
        public static readonly Color Cold = new Color(0.62f, 0.82f, 1f), Hot = new Color(1f, 0.66f, 0.34f), Red = new Color(1f, 0.30f, 0.20f);

        /// <summary>One of them at a time, and the oldest gives way to a new one.</summary>
        class Shock
        {
            public Streak ball, ring, cut, core;
            public Vector3 at, along;
            public float gone = 9f, lasts, wide, bright;
        }

        const int Most = 5, Grains = 110;
        readonly Shock[] shocks = new Shock[Most];
        int next, grain;
        Light glow;
        float lit;

        // The sparks are one mesh: a small stripe each, drawn out along the way it flies.
        readonly Vector3[] at = new Vector3[Grains], way = new Vector3[Grains], corners = new Vector3[Grains * 4];
        readonly float[] left = new float[Grains], life = new float[Grains], size = new float[Grains];
        Mesh mesh;
        Material skin;
        MeshRenderer view;
        Color colour;
        bool flying;

        public static Impacts Begin()
        {
            var o = new GameObject("Impacts", typeof(MeshFilter), typeof(MeshRenderer));
            var s = o.AddComponent<Impacts>();
            for (int i = 0; i < Most; i++)
                s.shocks[i] = new Shock
                {
                    ball = Streak.Begin(o.transform, Color.white, Streak.Kind.Ball, "Flash"), ring = Streak.Begin(o.transform, Color.white, Streak.Kind.Wave, "Ring"),
                    cut = Streak.Begin(o.transform, Color.white, Streak.Kind.Stripe, "Cut"), core = Streak.Begin(o.transform, Color.white, Streak.Kind.Stripe, "Edge")
                };
            var uv = new Vector2[Grains * 4];
            var triangles = new int[Grains * 6];
            for (int i = 0; i < Grains; i++)
            {
                int p = i * 4, t = i * 6;
                uv[p] = new Vector2(0f, 0f); uv[p + 1] = new Vector2(0f, 1f); uv[p + 2] = new Vector2(1f, 1f); uv[p + 3] = new Vector2(1f, 0f);
                triangles[t] = p; triangles[t + 1] = p + 1; triangles[t + 2] = p + 2; triangles[t + 3] = p; triangles[t + 4] = p + 2; triangles[t + 5] = p + 3;
            }
            s.mesh = new Mesh { name = "Sparks" };
            s.mesh.MarkDynamic();
            s.mesh.vertices = s.corners;
            s.mesh.uv = uv;
            s.mesh.triangles = triangles;
            s.skin = Streak.Skin(Streak.Kind.Stripe, "Sparks");
            s.view = o.GetComponent<MeshRenderer>();
            s.view.sharedMaterial = s.skin;
            s.view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            s.view.receiveShadows = false;
            s.view.enabled = false;
            o.GetComponent<MeshFilter>().sharedMesh = s.mesh;
            s.glow = new GameObject("Glow").AddComponent<Light>();
            s.glow.transform.SetParent(o.transform, false);
            s.glow.type = LightType.Point;
            s.glow.range = 5f;
            s.glow.enabled = false;
            return s;
        }

        void OnDestroy() { Destroy(mesh); Destroy(skin); }

        /// <param name="along">The way the blade went.</param>
        /// <param name="hard">0 for a plain blow, 1 for the heaviest.</param>
        public void Hit(Vector3 where, Vector3 along, Color of, float hard)
        {
            Shake(where, along, of, 0.24f + 0.08f * hard, 0.75f + 0.65f * hard, 1.5f + 0.9f * hard, 1f);
            Fly(where, along * (2.6f + 2f * hard), 12 + (int)(18 * hard), 3.2f + 1.6f * hard, of);
        }

        /// <summary>Metal on metal, and nothing gives way.</summary>
        public void Block(Vector3 where, Vector3 along, float hard)
        {
            Shake(where, along, Hot, 0.18f, 0.55f + 0.4f * hard, 1.5f, 0f);
            Fly(where, Vector3.up * 1.2f - along * 1.5f, 14 + (int)(12 * hard), 3.6f, Hot);
        }

        public void Parry(Vector3 where)
        {
            Shake(where, Vector3.zero, Cold, 0.36f, 2.1f, 3f, 0f);
            Fly(where, Vector3.up * 1.6f, 46, 5.4f, Cold);
        }

        /// <summary>A guard gives way.</summary>
        public void Break(Vector3 where)
        {
            Shake(where, Vector3.zero, Red, 0.42f, 2.5f, 2.6f, 0f);
            Fly(where, Vector3.up, 38, 4.6f, Hot);
        }

        void Shake(Vector3 where, Vector3 along, Color of, float lasts, float wide, float bright, float cuts)
        {
            next = (next + 1) % Most;
            var s = shocks[next];
            s.at = where; s.along = along * cuts; s.gone = 0f; s.lasts = lasts; s.wide = wide; s.bright = bright * (GameSettings.ReducedMotion ? 0.5f : 1f);
            s.ball.Colour(Color.Lerp(of, Color.white, 0.35f)); s.ring.Colour(of); s.cut.Colour(of); s.core.Colour(Color.Lerp(of, Color.white, 0.8f));
            glow.transform.position = where;
            glow.color = of;
            lit = Mathf.Max(lit, 0.5f + 0.35f * bright);
        }

        void Fly(Vector3 where, Vector3 push, int count, float speed, Color of)
        {
            colour = of;
            for (int i = 0; i < count; i++)
            {
                grain = (grain + 1) % Grains;
                var out_ = Random.onUnitSphere;
                out_.y = out_.y * 0.8f + 0.15f;
                at[grain] = where + out_ * 0.08f;
                way[grain] = out_ * (speed * Random.Range(0.35f, 1f)) + push * Random.Range(0.2f, 1f);
                life[grain] = left[grain] = Random.Range(0.16f, 0.46f);
                size[grain] = Random.Range(0.014f, 0.034f);
            }
            flying = true;
        }

        public void Tick(float dt)
        {
            foreach (var s in shocks)
            {
                if (s.gone > s.lasts) { s.ball.Hide(); s.ring.Hide(); s.cut.Hide(); s.core.Hide(); continue; }
                s.gone += dt;
                float u = Mathf.Clamp01(s.gone / s.lasts), fast = 1f - Mathf.Pow(1f - u, 3f), dies = (1f - u) * (1f - u);
                s.ball.Around(s.at, s.wide * Mathf.Lerp(0.55f, 0.95f, fast), s.bright * 0.5f * Mathf.Pow(1f - u, 4f));
                s.ring.Around(s.at, s.wide * Mathf.Lerp(0.25f, 1.7f, fast), s.bright * 0.3f * dies);
                if (s.along.sqrMagnitude < 0.01f) { s.cut.Hide(); s.core.Hide(); continue; }
                // The line that the blade drew runs on past them and gets thinner.
                float reach = s.wide * 1.35f, run = Mathf.Lerp(-0.2f, 0.45f, fast);
                Vector3 a = s.at + s.along * (reach * (run - 1f)), b = s.at + s.along * (reach * (run + 0.75f));
                s.cut.Between(a, b, 0.22f * s.wide * dies + 0.01f, s.bright * 0.8f * dies);
                s.core.Between(a, b, 0.055f * s.wide * dies + 0.004f, s.bright * 1.2f * dies);
            }
            lit = Mathf.MoveTowards(lit, 0f, dt * 5.5f);
            glow.enabled = lit > 0f;
            glow.intensity = lit * 1.1f;
            if (!flying) return;
            var from = Camera.main != null ? Camera.main.transform.position : transform.position;
            flying = false;
            for (int i = 0; i < Grains; i++)
            {
                int p = i * 4;
                if (left[i] > 0f) left[i] -= dt;
                if (left[i] <= 0f) { corners[p] = corners[p + 1] = corners[p + 2] = corners[p + 3] = Vector3.zero; continue; }
                flying = true;
                way[i] = way[i] * Mathf.Exp(-dt * 1.6f) + new Vector3(0f, -10f * dt, 0f);
                at[i] += way[i] * dt;
                float k = Mathf.Clamp01(left[i] / life[i] * 1.6f);
                var tail = at[i] - way[i] * (0.034f * k);
                var side = Vector3.Cross(way[i], from - at[i]).normalized * (size[i] * k);
                corners[p] = tail - side; corners[p + 1] = at[i] - side; corners[p + 2] = at[i] + side; corners[p + 3] = tail + side;
            }
            view.enabled = flying;
            if (!flying) return;
            mesh.SetVertices(corners);
            mesh.bounds = new Bounds(glow.transform.position, Vector3.one * 60f);
            Streak.Lit(skin, Color.Lerp(colour, Color.white, 0.25f), 5f);
        }
    }
}
