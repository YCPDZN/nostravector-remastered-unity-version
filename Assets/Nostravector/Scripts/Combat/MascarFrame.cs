using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>
    /// The Mascar Frame, the armour of steel as tall as a house that Orion Mascar climbs into. The model of the browser game with its ten joints and its ten
    /// moves (Resources/Mascar/Frame.bytes, made by Tools/Cast/frame.py). It is yellow on the Earth and titanium in orbit. It stands on its own
    /// origin and looks along z.
    /// </summary>
    public class MascarFrame : MonoBehaviour
    {
        /// <summary>From its feet to its head, and to the middle of its chest.</summary>
        public const float Tall = 7.4f, Chest = 4.6f;
        /// <summary>Its moves, by the names they have in the model.</summary>
        public const string Punch = "Piston Punch", Sweep = "Claw Sweep", Stomp = "Seismic Stomp", Barrage = "Shoulder Barrage", Cannon = "Arc Cannon", Dash = "Jet Dash", Strafe = "Aerial Strafe",
            Dive = "Dive Slam", Spin = "Rotor Spin", Hammer = "Twin Hammer";
        static readonly Color Teal = new Color(0.50f, 0.94f, 0.88f), Cold = new Color(0.62f, 0.85f, 1f);

        class Part { public int joint, count; public bool shines; public Vector3[] at, way; public Color32[] yellow, titanium; public ushort[] faces; }
        class Move { public float seconds; public Quaternion[][] keys; }
        static (int parent, Vector3 at)[] joints;
        static List<Part> parts;
        static Dictionary<string, Move> moves;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() { joints = null; parts = null; moves = null; }

        /// <summary>How hard its jets burn, from 0 to 1.</summary>
        [NonSerialized] public float jets;

        readonly List<(Mesh mesh, Part of)> painted = new List<(Mesh, Part)>();
        Transform[] bones;
        Quaternion[] was;
        Streak flame, halo;
        Move move;
        float time, rate, blend = 1f;
        bool loops, titanium;

        static void Load()
        {
            if (joints != null) return;
            var b = Resources.Load<TextAsset>("Mascar/Frame").bytes;
            int p = 0;
            int Int() { int v = BitConverter.ToInt32(b, p); p += 4; return v; }
            float Real() { float v = BitConverter.ToSingle(b, p); p += 4; return v; }
            Vector3 Spot() { float x = Real(), y = Real(), z = Real(); return new Vector3(x, y, z); }
            var bones = new (int, Vector3)[Int()];
            for (int i = 0; i < bones.Length; i++) { int parent = Int(); bones[i] = (parent, Spot()); }
            parts = new List<Part>();
            for (int n = Int(); n > 0; n--)
            {
                var part = new Part { joint = Int(), shines = Int() != 0, count = Int() };
                int corners = Int();
                part.at = new Vector3[part.count]; part.way = new Vector3[part.count]; part.yellow = new Color32[part.count]; part.titanium = new Color32[part.count]; part.faces = new ushort[corners];
                for (int i = 0; i < part.count; i++) part.at[i] = Spot();
                for (int i = 0; i < part.count; i++, p += 3) part.way[i] = new Vector3((sbyte)b[p], (sbyte)b[p + 1], (sbyte)b[p + 2]).normalized;
                foreach (var paint in new[] { part.yellow, part.titanium }) for (int i = 0; i < part.count; i++, p += 3) paint[i] = new Color32(b[p], b[p + 1], b[p + 2], 0);
                for (int i = 0; i < corners; i++, p += 2) part.faces[i] = BitConverter.ToUInt16(b, p);
                parts.Add(part);
            }
            moves = new Dictionary<string, Move>();
            for (int n = Int(); n > 0; n--)
            {
                int letters = b[p++];
                string name = Encoding.UTF8.GetString(b, p, letters);
                p += letters;
                var m = new Move { seconds = Real(), keys = new Quaternion[Int()][] };
                for (int k = 0; k < m.keys.Length; k++)
                {
                    m.keys[k] = new Quaternion[bones.Length];
                    for (int i = 0; i < bones.Length; i++) { float x = Real(), y = Real(), z = Real(), w = Real(); m.keys[k][i] = new Quaternion(x, y, z, w); }
                }
                moves[name] = m;
            }
            joints = bones;
        }

        public static MascarFrame Begin(Transform parent, bool titanium = false)
        {
            Load();
            var o = new GameObject("The Mascar Frame").AddComponent<MascarFrame>();
            o.transform.SetParent(parent, false);
            o.bones = new Transform[joints.Length];
            o.was = new Quaternion[joints.Length];
            for (int i = 0; i < joints.Length; i++)
            {
                var bone = o.bones[i] = new GameObject("Joint " + i).transform;
                bone.SetParent(joints[i].parent < 0 ? o.transform : o.bones[joints[i].parent], false);
                bone.localPosition = joints[i].at;
                o.was[i] = Quaternion.identity;
            }
            foreach (var part in parts)
            {
                var mesh = new Mesh { name = "Mascar Frame", vertices = part.at, normals = part.way, colors32 = titanium ? part.titanium : part.yellow };
                mesh.SetTriangles(Array.ConvertAll(part.faces, f => (int)f), 0);
                mesh.RecalculateBounds();
                var c = part.yellow[0];
                Shown.Mesh(o.bones[part.joint], mesh, part.shines ? Shown.Lamp(new Color32(c.r, c.g, c.b, 255)) : Resources.Load<Material>("Planet/Gear"), "Frame", !part.shines);
                if (!part.shines) o.painted.Add((mesh, part));
            }
            o.flame = Streak.Begin(o.transform, titanium ? Cold : Teal, Streak.Kind.Ball, "Jets");
            o.halo = Streak.Begin(o.transform, titanium ? Cold : Teal, Streak.Kind.Stripe, "Wash of the jets");
            o.titanium = titanium;
            return o;
        }

        /// <summary>The yellow comes off, and there is titanium beneath it.</summary>
        public void Strip()
        {
            if (titanium) return;
            titanium = true;
            foreach (var (mesh, of) in painted) mesh.colors32 = of.titanium;
            flame.Colour(Cold); halo.Colour(Cold);
        }

        /// <summary>One of its moves, in so many seconds.</summary>
        public void Play(string name, float seconds, bool again = false)
        {
            Keeps();
            move = moves[name];
            time = 0f;
            rate = move.seconds / Mathf.Max(0.1f, seconds);
            loops = again;
        }

        /// <summary>Back to how it stands.</summary>
        public void Rest() { if (move == null) return; Keeps(); move = null; }

        /// <summary>From where the limbs are now it goes over into whatever comes next.</summary>
        void Keeps() { for (int i = 0; i < bones.Length; i++) was[i] = bones[i].localRotation; blend = 0f; }

        /// <summary>Every frame, once it stands where it is going to be seen.</summary>
        /// <param name="scale">How large it is drawn.</param>
        public void Tick(float dt, float scale = 1f)
        {
            blend = Mathf.MoveTowards(blend, 1f, dt / 0.22f);
            float soft = Mathf.SmoothStep(0f, 1f, blend);
            if (move != null)
            {
                time += dt * rate;
                if (loops) time = Mathf.Repeat(time, move.seconds);
                else if (time >= move.seconds) Rest();
            }
            if (move != null)
            {
                float k = time / move.seconds * (move.keys.Length - 1);
                int from = Mathf.Clamp((int)k, 0, move.keys.Length - 1), to = Mathf.Min(from + 1, move.keys.Length - 1);
                for (int i = 0; i < bones.Length; i++) bones[i].localRotation = Quaternion.Slerp(was[i], Quaternion.Slerp(move.keys[from][i], move.keys[to][i], k - from), soft);
            }
            else for (int i = 0; i < bones.Length; i++) bones[i].localRotation = Quaternion.Slerp(was[i], Quaternion.identity, soft);

            // Out of the pack on its back, and down
            float burn = jets * (0.88f + 0.12f * Mathf.Sin(Time.time * 47f));
            Vector3 back = transform.TransformPoint(new Vector3(0f, Chest - 0.5f, -1.75f)), down = transform.TransformPoint(new Vector3(0f, Chest - 5.2f, -2.6f));
            flame.Around(back, 3.2f * scale * (0.7f + 0.3f * burn), 1.5f * burn);
            halo.Between(back, down, 1.7f * scale, 0.9f * burn);
        }

        /// <summary>Where one of its hands is, or the pods on its shoulders.</summary>
        public Vector3 Hand(int side) => bones[side < 0 ? 4 : 5].TransformPoint(new Vector3(0f, -1.9f, 0.3f));
        public Vector3 Shoulder(int side) => bones[1].TransformPoint(new Vector3(side * 1.6f, 1.9f, 0f));

        public void Shown_(bool on) { if (gameObject.activeSelf != on) gameObject.SetActive(on); }
    }
}
