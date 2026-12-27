using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A ship you can see. The hull is the model of the Nostra, in three parts so a sister can leave some of her engines away; the rest of
    /// what makes a sister is drawn onto it. One unit of the model is the length of the Nostra, so everything here is scaled by Length.
    /// Her nose is at +z, and the lowest point of her at y 0.
    /// </summary>
    public class ShipModel : MonoBehaviour
    {
        /// <summary>Metres from the nose of the Nostra to her engines.</summary>
        public const float Length = 28f;

        static readonly int Mask = Shader.PropertyToID("_MaskMap"), Hull = Shader.PropertyToID("_ArmourTint"), Trim = Shader.PropertyToID("_TrimTint"), Engine = Shader.PropertyToID("_HairTint"), Glow = Shader.PropertyToID("_Glow");
        static readonly string[] Parts = { "Hull", "Inner engines", "Outer engines" };
        static readonly Dictionary<string, Mesh[]> meshes = new Dictionary<string, Mesh[]>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => meshes.Clear();

        [System.NonSerialized] public ShipDesign design;
        /// <summary>How hard the engines push: 0 to 1, and up to 2 in pulse.</summary>
        public float thrust;
        Material skin;
        readonly List<(Streak ball, Transform plume, Vector3 at, float wide)> fires = new List<(Streak, Transform, Vector3, float)>();
        Material flame, shield;
        MeshRenderer bubble;
        float struck = 1f;
        static readonly int Power = Shader.PropertyToID("_Power"), Hit = Shader.PropertyToID("_Hit");
        float shown;

        /// <summary>
        /// The three parts of a hull: "Nostra", or "Jewel", the ship of Archamus, which nobody can buy. The file holds one set of points for
        /// all of them, and each part gets its own.
        /// </summary>
        static Mesh[] Load(string name)
        {
            if (meshes.TryGetValue(name, out var known) && known[0] != null) return known;
            var b = Resources.Load<TextAsset>("Space/" + name).bytes;
            if (b[0] != 'N' || b[1] != 'V' || b[2] != 'S' || b[3] != 'H') throw new InvalidOperationException(name + ".bytes is not a ship.");
            int count = BitConverter.ToInt32(b, 8), at = 24;
            var points = new Vector3[count]; var normals = new Vector3[count]; var tangents = new Vector4[count]; var uv = new Vector2[count];
            float Short() { float v = BitConverter.ToInt16(b, at) / 32767f; at += 2; return v; }
            float Tiny() => (sbyte)b[at++] / 127f;
            for (int i = 0; i < count; i++) { float x = Short(), y = Short(), z = Short(); points[i] = new Vector3(x, y, z) * 0.6f; }
            for (int i = 0; i < count; i++) { float x = Tiny(), y = Tiny(), z = Tiny(); normals[i] = new Vector3(x, y, z); }
            for (int i = 0; i < count; i++) { float x = Tiny(), y = Tiny(), z = Tiny(), w = Tiny(); tangents[i] = new Vector4(x, y, z, w < 0f ? -1f : 1f); }
            for (int i = 0; i < count; i++, at += 4) uv[i] = new Vector2(BitConverter.ToUInt16(b, at) / 65535f, BitConverter.ToUInt16(b, at + 2) / 65535f);
            // Where two sides of a thin plate share a point, their directions cancelled out when the file was made. Without one it would be a black
            // dot, which the glow of the camera makes a blotch of: such a point takes the direction of a face it belongs to.
            for (int i = at, end = at + 4 * (BitConverter.ToInt32(b, 12) + BitConverter.ToInt32(b, 16) + BitConverter.ToInt32(b, 20)); i + 12 <= end; i += 12)
            {
                int p = BitConverter.ToInt32(b, i), q = BitConverter.ToInt32(b, i + 4), r = BitConverter.ToInt32(b, i + 8);
                if (normals[p].sqrMagnitude > 0.25f && normals[q].sqrMagnitude > 0.25f && normals[r].sqrMagnitude > 0.25f) continue;
                // Longer than it is, because the points lie close together and Unity gives up on very short ones
                var way = Vector3.Cross((points[q] - points[p]) * 1000f, (points[r] - points[p]) * 1000f).normalized;
                if (way == Vector3.zero) continue;
                foreach (int k in new[] { p, q, r }) if (normals[k].sqrMagnitude <= 0.25f) normals[k] = way;
            }
            for (int i = 0; i < count; i++)
            {
                if (normals[i] == Vector3.zero) normals[i] = Vector3.up;
                var t = (Vector3)tangents[i];
                if (t.sqrMagnitude > 0.25f) continue;
                t = Vector3.Cross(normals[i], Mathf.Abs(normals[i].y) < 0.9f ? Vector3.up : Vector3.right).normalized;
                tangents[i] = new Vector4(t.x, t.y, t.z, tangents[i].w);
            }
            var made = new Mesh[Parts.Length];
            for (int p = 0; p < made.Length; p++)
            {
                var now = new Dictionary<int, int>();
                var mine = new List<int>();
                var faces = new int[BitConverter.ToInt32(b, 12 + p * 4)];
                for (int i = 0; i < faces.Length; i++, at += 4)
                {
                    int old = BitConverter.ToInt32(b, at);
                    if (!now.TryGetValue(old, out int fresh)) { now[old] = fresh = mine.Count; mine.Add(old); }
                    faces[i] = fresh;
                }
                var mesh = new Mesh { name = name + " " + Parts[p] };
                mesh.SetVertices(mine.ConvertAll(i => points[i])); mesh.SetNormals(mine.ConvertAll(i => normals[i])); mesh.SetTangents(mine.ConvertAll(i => tangents[i])); mesh.SetUVs(0, mine.ConvertAll(i => uv[i]));
                // The paint of the characters looks here for hair in the wind and for holes. There are none.
                mesh.SetColors(mine.ConvertAll(_ => new Color32(0, 0, 0, 255)));
                mesh.SetTriangles(faces, 0);
                mesh.RecalculateBounds();
                made[p] = mesh;
            }
            return meshes[name] = made;
        }

        /// <param name="lettered">With her name on her side. Nobody reads it from far away.</param>
        public static ShipModel Begin(Transform parent, ShipDesign design, bool lettered = true)
        {
            bool jewel = design.number == Decks.Jewel, her = design.number == ShipDesign.Nostra || jewel;
            var o = new GameObject(design.name).AddComponent<ShipModel>();
            o.design = design;
            o.transform.SetParent(parent, false);
            if (design.number == Decks.Cygnus) return Swan(o);
            if (design.number == Decks.Pod) return Capsule(o);
            var body = new GameObject("Body").transform;
            body.SetParent(o.transform, false);
            body.localScale = design.shape * Length;
            o.skin = new Material(Resources.Load<Material>(jewel ? "Space/Jewel" : her ? "Space/Nostra" : "Space/Plain")) { name = design.name };
            if (!her)
            {
                if (design.livery > 0) o.skin.SetTexture(Mask, Resources.Load<Texture2D>("Space/Livery_" + design.livery));
                Color hull = design.hull, trim = design.trim, engine = design.engine;
                hull.a = trim.a = engine.a = 1f;
                o.skin.SetColor(Hull, hull); o.skin.SetColor(Trim, trim); o.skin.SetColor(Engine, engine);
            }
            var parts = Load(jewel ? "Jewel" : "Nostra");
            for (int p = 0; p < parts.Length; p++)
                if (p == 0 || (p == 1 ? design.inner : design.outer)) 
                {
                    // Not with Shown, which would take the mesh along when the first of all these ships goes.
                    var part = new GameObject(Parts[p], typeof(MeshFilter), typeof(MeshRenderer));
                    part.transform.SetParent(body, false);
                    part.GetComponent<MeshFilter>().sharedMesh = parts[p];
                    var view = part.GetComponent<MeshRenderer>();
                    view.sharedMaterial = o.skin;
                    view.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                    view.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
                }
            if (!her) Outfit(body, design, lettered);

            void Fire(float x, float y, float z, float wide)
            {
                var s = design.shape;
                o.Burns(new Vector3(x * s.x, y * s.y, z * s.z) * Length, wide * Length);
            }
            Fire(0f, 0.115f, -0.47f, 0.10f);
            foreach (int s in new[] { -1, 1 })
            {
                if (design.inner) Fire(s * 0.172f, 0.078f, -0.445f, 0.085f);
                if (design.outer) Fire(s * 0.289f, 0.037f, -0.405f, 0.075f);
            }
            return o;
        }

        /// <summary>One engine: its glow, and the flame behind it.</summary>
        void Burns(Vector3 at, float wide)
        {
            flame ??= SpaceSkins.Fire(0, Color.Lerp(design.engine, Color.white, 0.55f), design.engine, Mathf.Abs(design.number) % 50);
            var plume = SpaceSkins.Put(transform, SpaceSkins.Cone, flame, "Plume").transform;
            plume.localPosition = at;
            fires.Add((Streak.Begin(transform, design.engine, Streak.Kind.Ball, "Engine"), plume, at, wide));
        }

        /// <summary>
        /// The Cygnus Terra Imperius is no sister of the Nostra. She is drawn as in the film of her landing (NightmareFleet.cs), with her prow at -x
        /// there, and brought to the length that the game gives her.
        /// </summary>
        static ShipModel Swan(ShipModel o)
        {
            const float Drawn = 253f, Middle = -11.5f, Under = 28f;
            float k = Length * o.design.shape.z / Drawn;
            var body = new GameObject("Body").transform;
            body.SetParent(o.transform, false);
            body.localScale = Vector3.one * k;
            body.localRotation = Quaternion.Euler(0f, 90f, 0f);
            Vector3 In(Vector3 p) => new Vector3(p.z, p.y + Under, Middle - p.x) * k;
            body.localPosition = In(Vector3.zero);
            var pen = new Pen().Seed(7);
            NightmareSets.DrawCygnus(pen, true);
            Shown.Under(body, pen, "Cygnus", false);
            foreach (var (at, _) in NightmareSets.Engines) o.Burns(In(at - NightmareSets.CygnusAt), 13f * k);
            return o;
        }

        static ShipModel Capsule(ShipModel o)
        {
            var body = new GameObject("Body").transform;
            body.SetParent(o.transform, false);
            var pen = new Pen().Seed(3);
            EscapePod.Draw(pen);
            Shown.Under(body, pen, "Escape pod", false);
            for (int i = 0; i < 4; i++) o.Burns(EscapePod.Thruster(i), 0.34f);
            return o;
        }

        /// <summary>What a sister has that the Nostra has not, in parts of her length.</summary>
        static void Outfit(Transform body, ShipDesign d, bool lettered)
        {
            var pen = new Pen();
            Color dark = Pen.Shade(d.hull, 0.42f), steel = Items.Hex(0x4A5058);
            foreach (int s in new[] { -1, 1 })
            {
                if ((d.extras & 1) != 0)
                    // Two tanks under each wing
                    for (int i = 0; i < 2; i++)
                    {
                        float x = s * (0.125f + i * 0.045f), y = 0.040f + i * 0.004f, z = -0.17f - i * 0.03f;
                        pen.Paint(i == 0 ? d.trim : dark).Tube(new Vector3(x, y, z - 0.10f), new Vector3(x, y, z + 0.09f), 0.019f, 0.019f, 14);
                        pen.Dome(new Vector3(x, y, z + 0.09f), new Vector3(0.019f, 0.019f, 0.022f), -1f, 1f, 12, 5);
                        pen.Paint(steel).Tube(new Vector3(x, y, z + 0.02f), new Vector3(x, y, z + 0.03f), 0.0205f, 0.0205f, 14).Tube(new Vector3(x, y, z - 0.05f), new Vector3(x, y, z - 0.04f), 0.0205f, 0.0205f, 14);
                    }
                if ((d.extras & 4) != 0)
                {
                    // A long gun beside the hull
                    float x = s * 0.112f, y = 0.058f;
                    pen.Paint(dark).Box(x, y, -0.06f, 0.024f, 0.022f, 0.15f, 0.9f).Paint(steel).Tube(new Vector3(x, y, 0.01f), new Vector3(x, y, 0.19f), 0.0055f, 0.0045f, 10).Tube(new Vector3(x, y, 0.165f), new Vector3(x, y, 0.195f), 0.008f, 0.008f, 10);
                    pen.Shine(d.engine).Tube(new Vector3(x, y, 0.194f), new Vector3(x, y, 0.197f), 0.004f, 0.004f, 8);
                }
                if ((d.extras & 8) != 0)
                {
                    // A fin on either side of the stern, leaning outwards
                    Vector3 a = new Vector3(s * 0.070f, 0.135f, -0.44f), b = new Vector3(s * 0.070f, 0.135f, -0.24f), c = new Vector3(s * 0.118f, 0.250f, -0.41f), e = new Vector3(s * 0.118f, 0.250f, -0.47f), w = new Vector3(0.005f, 0f, 0f);
                    pen.Paint(d.hull).Block(a - w, a + w, b + w, b - w, e - w * 0.4f, e + w * 0.4f, c + w * 0.4f, c - w * 0.4f);
                    pen.Paint(d.trim).Block(Vector3.Lerp(a, e, 0.8f) - w * 1.3f, Vector3.Lerp(a, e, 0.8f) + w * 1.3f, Vector3.Lerp(b, c, 0.8f) + w * 1.3f, Vector3.Lerp(b, c, 0.8f) - w * 1.3f, e - w * 0.9f, e + w * 0.9f, c + w * 0.9f, c - w * 0.9f);
                    pen.Shine(d.engine).Box(s * 0.118f, 0.251f, -0.44f, 0.004f, 0.004f, 0.05f);
                }
            }
            if ((d.extras & 2) != 0)
            {
                // A mast with a dish and two whips, behind the bridge
                pen.Paint(steel).Tube(new Vector3(0f, 0.155f, -0.12f), new Vector3(0f, 0.235f, -0.13f), 0.0055f, 0.003f, 8);
                foreach (int s in new[] { -1, 1 }) pen.Tube(new Vector3(s * 0.02f, 0.155f, -0.17f), new Vector3(s * 0.036f, 0.240f, -0.21f), 0.002f, 0.001f, 5);
                pen.Paint(d.trim).Tube(new Vector3(0f, 0.196f, -0.118f), new Vector3(0f, 0.200f, -0.100f), 0.006f, 0.030f, 18, false).Tube(new Vector3(0f, 0.200f, -0.100f), new Vector3(0f, 0.196f, -0.118f), 0.030f, 0.006f, 18, false);
                pen.Shine(Items.Hex(0xFF5040)).Dome(new Vector3(0f, 0.237f, -0.13f), Vector3.one * 0.004f, -1f, 1f, 8, 4);
            }
            if (lettered)
            {
                // Her name, on a plate on either side of the bow
                string name = d.name.Split(' ')[0];
                float letter = Mathf.Min(0.024f, 0.19f / name.Length * 7f / 6f), wide = name.Length * 6f / 7f * letter + 0.012f;
                foreach (int s in new[] { -1, 1 })
                {
                    float x = s * 0.0815f;
                    pen.Paint(Pen.Shade(d.hull, 0.34f)).Box(s * 0.0755f, 0.106f, 0.05f, 0.0116f, letter + 0.012f, wide, 0.97f);
                    // The letters run towards the stern on one side and towards the bow on the other, so both can be read
                    pen.On(new Vector3(x + s * 0.0006f, 0.106f, 0.05f), new Vector3(0f, 0f, s), Vector3.up, new Vector3(-s, 0f, 0f));
                    pen.Shine(Items.Hex(0xF4EBD2)).Write(name, Vector3.zero, letter);
                    pen.At(Vector3.zero);
                }
            }
            Shown.Under(body, pen, "Outfit", false);
        }

        /// <summary>The middle of her, and how far from it she reaches.</summary>
        public Vector3 Heart => new Vector3(0f, (design.number == Decks.Cygnus ? 0.13f : 0.09f) * design.shape.y, 0f) * Length;
        public float Reach => 0.5f * Length * Mathf.Max(design.shape.z, design.shape.x * 0.7f);

        /// <summary>Her shield holds something off that came from there, in the scene.</summary>
        public void Struck(Vector3 from)
        {
            if (bubble == null)
            {
                shield = SpaceSkins.Fire(1, Color.white, Color.Lerp(design.engine, new Color(0.35f, 0.7f, 1f), design.number < 0 ? 0f : 0.6f));
                bubble = SpaceSkins.Put(transform, SpaceSkins.Ball, shield, "Shield");
                bubble.transform.localPosition = Heart;
                bubble.transform.localScale = new Vector3(0.44f * design.shape.x, 0.24f * design.shape.y, 0.66f * design.shape.z) * Length;
            }
            var way = bubble.transform.InverseTransformPoint(from).normalized;
            struck = 0f;
            shield.SetVector(Hit, new Vector4(way.x, way.y, way.z, 0f));
        }

        void LateUpdate()
        {
            shown = Mathf.MoveTowards(shown, thrust, Time.deltaTime * 2.4f);
            float flicker = 0.94f + 0.06f * Mathf.Sin(Time.time * 47f + design.number);
            if (flame != null) flame.SetFloat(Power, shown <= 0.02f ? 0f : 0.55f + 0.75f * shown);
            foreach (var (ball, plume, at, wide) in fires)
            {
                float size = transform.lossyScale.x * wide;
                ball.Around(transform.TransformPoint(at), size * (1.5f + 0.9f * shown) * flicker, shown <= 0.001f ? 0f : 0.35f + 0.6f * shown);
                bool on = shown > 0.02f;
                if (plume.gameObject.activeSelf != on) plume.gameObject.SetActive(on);
                if (on) plume.localScale = new Vector3(wide * 0.46f, wide * 0.46f, wide * (0.8f + 5.6f * shown) * flicker);
            }
            if (bubble == null) return;
            struck = Mathf.MoveTowards(struck, 1f, Time.deltaTime * 1.7f);
            bubble.enabled = struck < 1f;
            var h = shield.GetVector(Hit);
            h.w = struck;
            shield.SetVector(Hit, h);
        }

        void OnDestroy() { foreach (var m in new[] { skin, flame, shield }) if (m != null) Destroy(m); }
    }
}
