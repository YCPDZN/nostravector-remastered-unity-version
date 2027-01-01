using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The body of a villain on the main menu, with the world between their hands. Never quite still: heavy breathing, hands that shake,
    /// the head cocked. Every few seconds they do something wrong, in held frames, and then they snap back.
    /// </summary>
    [DefaultExecutionOrder(500)]        // before FaceMotion, which follows the head
    public class VillainBody : MonoBehaviour
    {
        enum Act { None, Tilt, Owl, Lean, Buckle, Reach, Crack, Freeze, Stare }

        const float Frames = 9f, Longest = 2.4f, Hold = 1.1f;
        static readonly Act[] Wrong = { Act.Tilt, Act.Tilt, Act.Freeze, Act.Freeze, Act.Lean, Act.Owl, Act.Buckle, Act.Reach, Act.Crack, Act.Crack };
        static readonly string[] Bones = { "Chest", "Head", "Arm_L", "Forearm_L", "Hand_L", "Arm_R", "Forearm_R", "Hand_R" };

        /// <summary>A joint cracks; how hard.</summary>
        public event System.Action<float> Cracked;
        /// <summary>They begin to laugh, and they begin to crush the world.</summary>
        public event System.Action Laughed, Crushed;

        /// <summary>Where the camera is.</summary>
        public Vector3 Watcher { get; set; }
        /// <summary>Right in front of the camera, eye to eye.</summary>
        public bool Face { get; set; }
        /// <summary>For people who asked for less movement: they breathe and hold the world, and that is all.</summary>
        public bool Calm { get; set; }
        /// <summary>It is over, and they wish it had not happened: the head hangs over the world, and nothing twitches (RegretMenu.cs).</summary>
        public bool Sorry { get; set; }
        /// <summary>Thomas Hawthorne: both hands stay on the world, and whoever has them decides when they crush it and when they laugh (HawthorneAlone.cs).</summary>
        public bool Led { get; set; }
        /// <summary>How far each hand is from where it would be, because the world between them is in two pieces.</summary>
        public float Apart { get; set; }
        public void Crush() { if (crush > 0f) return; act = Act.None; laugh = 0f; crush = Hold; Crushed?.Invoke(); }
        public void Laugh() { if (Calm || laugh > 0f) return; act = Act.None; laugh = Longest; Laughed?.Invoke(); }

        public Vector3 World { get; private set; }
        public float Size { get; private set; } = 0.25f;
        /// <summary>How hard they are squeezing, 0 to 1.</summary>
        public float Squeeze { get; private set; }
        /// <summary>They stopped dead, and so does everything else.</summary>
        public bool Still => act == Act.Freeze || act == Act.Stare;
        /// <summary>They laugh, crush, or come for you.</summary>
        public bool Eager => laugh > 0f || crush > 0f || act == Act.Lean || act == Act.Reach || act == Act.Owl;
        public bool Laughing => laugh > 0f;

        WandererBody body;
        WandererIdle idle;
        readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
        readonly Dictionary<Transform, Quaternion> rest = new Dictionary<Transform, Quaternion>();
        readonly List<(float at, float force)> snaps = new List<(float, float)>();
        readonly Vector3[] cracks = new Vector3[4];
        Vector3 chest, head;
        Act act, last;
        float length, clock, lasts, side = 1f, cocked = 1f, wait = 3f, breath, shudder, laugh, laughIn = 6f, crush, crushIn = 9f, twitch, twitchBy, twitchIn = 2f, reaching, gape;
        bool twitchHead;
        int cracked;

        /// <summary>Null for a body without arms to hold anything.</summary>
        public static VillainBody Take(WandererBody body)
        {
            var all = body.GetComponentsInChildren<Transform>();
            var found = new Dictionary<string, Transform>();
            foreach (string name in Bones)
            {
                var bone = System.Array.Find(all, t => t.name == name);
                if (bone == null) return null;
                found[name] = bone;
            }
            var v = body.gameObject.AddComponent<VillainBody>();
            v.body = body;
            v.idle = body.GetComponent<WandererIdle>();
            if (v.idle != null) v.idle.enabled = false;         // that also puts the bones back where they were modelled
            foreach (var pair in found) { v.bones[pair.Key] = pair.Value; v.rest[pair.Value] = pair.Value.localRotation; }
            v.length = (v.Arm("L", 1) - v.Arm("L", 0)).magnitude + (v.Arm("L", 2) - v.Arm("L", 1)).magnitude;
            v.Size = 0.41f * v.length;
            v.World = v.Between();
            return v;
        }

        /// <summary>Back to whoever stands on the ridge.</summary>
        public void Release()
        {
            foreach (var pair in rest) if (pair.Key != null) pair.Key.localRotation = pair.Value;
            if (body != null) body.Possess(0f, false);
            if (idle != null) idle.enabled = true;
            enabled = false;
            Destroy(this);
        }

        public Vector3 HeadAt => bones["Head"].position + transform.up * (0.05f * body.Height);

        // ------------------------------------------------------------ what goes on in them

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            breath += dt * (laugh > 0f || crush > 0f ? 3.6f : act == Act.Lean || act == Act.Reach ? 2.6f : 1.55f);
            shudder = Mathf.Max(0f, shudder - dt * 1.6f);
            crush = Mathf.Max(0f, crush - dt);
            Squeeze = crush <= 0f ? 0f : crush > 0.85f ? (Hold - crush) / (Hold - 0.85f) : Mathf.Pow(crush / 0.85f, 1.6f);     // in hard, and it springs back
            if (Sorry) crush = 0f;
            if (Calm || Face || Sorry) { act = Act.None; laugh = 0f; return; }

            if (laugh > 0f && (laugh -= dt) <= 0f) Begin(Act.Stare);                    // cut off, not faded out
            if (act != Act.None)
            {
                clock += dt;
                for (int i = snaps.Count - 1; i >= 0; i--)
                    if (clock >= snaps[i].at) { shudder = Mathf.Max(shudder, snaps[i].force * 0.6f); Cracked?.Invoke(snaps[i].force); snaps.RemoveAt(i); cracked++; }
                if (clock < lasts) return;
                if (Still) { shudder = Mathf.Max(shudder, act == Act.Freeze ? 0.55f : 0.3f); Cracked?.Invoke(0.4f); }
                act = Act.None;
                return;
            }
            if (laugh > 0f || crush > 0f) return;
            if (!Led && (crushIn -= dt) <= 0f) { crush = Hold; crushIn = Random.Range(10f, 18f); Crushed?.Invoke(); return; }
            if (!Led && (laughIn -= dt) <= 0f) { laugh = Longest; laughIn = Random.Range(8f, 14f); Laughed?.Invoke(); return; }
            twitch = Mathf.Max(0f, twitch - dt);
            if ((twitchIn -= dt) <= 0f)
            {
                twitch = Random.Range(0.14f, 0.34f);
                twitchBy = (Random.value < 0.5f ? -1f : 1f) * Random.Range(14f, 37f);
                twitchHead = Random.value < 0.7f;
                twitchIn = Random.value < 0.3f ? Random.Range(0.3f, 0.45f) : Random.Range(0.6f, 2.6f);      // often two in a row
                if (Random.value < 0.4f) Cracked?.Invoke(0.15f);
            }
            if ((wait -= dt) > 0f) return;
            wait = Random.Range(2.2f, 5.5f);
            Act next;
            do next = Wrong[Random.Range(0, Wrong.Length)]; while (next == last || Led && next == Act.Reach);
            Begin(next);
        }

        void Begin(Act what)
        {
            act = last = what;
            clock = 0f;
            twitch = 0f;
            cracked = 0;
            snaps.Clear();
            side = Random.value < 0.5f ? -1f : 1f;
            if (Random.value < 0.35f) cocked = -cocked;
            switch (what)
            {
                case Act.Tilt: lasts = 4.4f; snaps.Add((3.5f, 0.25f)); break;
                case Act.Owl: lasts = 4.2f; snaps.Add((3.3f, 0.25f)); break;
                case Act.Lean: lasts = 4.6f; break;
                case Act.Buckle: lasts = 3.6f; foreach (float t in new[] { 0f, 1.4f, 2f, 2.6f }) snaps.Add((t, t == 0f ? 0.3f : 0.13f)); break;
                case Act.Reach: lasts = 4.8f; snaps.Add((3.9f, 0.2f)); break;
                case Act.Crack:
                    lasts = 1.4f;
                    for (int i = 0; i < cracks.Length; i++) cracks[i] = new Vector3(Random.Range(-17f, 17f), Random.Range(-26f, 26f), (Random.value < 0.5f ? -1f : 1f) * Random.Range(20f, 43f));
                    foreach (float t in new[] { 0f, 0.26f, 0.5f, 0.86f }) snaps.Add((t, 0.14f));
                    break;
                case Act.Freeze: lasts = Random.Range(1.3f, 2.6f); break;
                case Act.Stare: lasts = Random.Range(0.9f, 1.5f); break;
            }
        }

        static float Ease(float x) => Mathf.SmoothStep(0f, 1f, x);
        static float Swell(float t, float up, float hold, float down) => t < up ? Ease(t / up) : t < hold ? 1f : 1f - Ease((t - hold) / (down - hold));

        // ------------------------------------------------------------ how it looks

        void LateUpdate()
        {
            if (act == Act.Freeze) { Shape(); return; }      // not a breath, until they shudder back
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), t = Time.unscaledTime, u = clock;
            bool held = act == Act.Tilt || act == Act.Owl || act == Act.Buckle || act == Act.Crack;
            if (held) { t = Mathf.Floor(t * Frames) / Frames; u = Mathf.Floor(u * Frames) / Frames; }

            float full = Mathf.Pow((1f - Mathf.Cos(breath)) * 0.5f, 1.7f);
            float merry = laugh > 0f ? Mathf.Min(1f, laugh / 0.4f, (Longest - laugh) / 0.25f) : 0f, shake = Mathf.Abs(Mathf.Sin(t * 21f)) * merry;
            var c = new Vector3(-1.4f * full - 8f * merry - 3f * shake + 6f * Squeeze, 1.7f * Mathf.Sin(t * 0.19f + 1f), 1.4f * Mathf.Sin(t * 0.47f));
            var h = new Vector3(5f - 17f * merry + 6f * shake + 17f * Squeeze - 2.3f * full + 2f * Mathf.Sin(t * 0.37f), 3.4f * Mathf.Sin(t * 0.29f + 2f), cocked * 9f + 2.3f * Mathf.Sin(t * 0.23f));
            float arm = 0f, mouth = 0.10f * full + merry * (0.6f + 0.9f * shake) + 0.5f * Squeeze;

            switch (act)
            {
                case Act.Tilt: { float e = u < 3.5f ? Ease(u / 2.8f) : 0f; h.z += side * 40f * e; h.x += 7f * e; c.z += side * 5f * e; mouth += 0.5f * e; break; }
                case Act.Owl: { float e = u < 3.3f ? Ease(u / 2.3f) : 0f; h.y += side * 78f * e; c.y += side * 16f * e; h.z -= side * 9f * e; break; }
                case Act.Lean: { float e = Swell(u, 2.2f, 3.8f, 4.05f); c.x += 17f * e; h.x -= 15f * e; mouth += 0.9f * e; break; }
                case Act.Buckle:
                {
                    float e = clock < 0.25f ? Ease(clock / 0.25f) : u < 1.3f ? 1f : 1f - Ease((u - 1.3f) / 1.9f);
                    c.x += 27f * e; h.x += 22f * e; h.z += side * 20f * e;
                    break;
                }
                case Act.Reach: { arm = clock < 3.9f ? Ease(u / 2.6f) : 0f; h.z -= side * 14f * arm; h.x -= 6f * arm; c.x += 6f * arm; c.y += side * 9f * arm; mouth += 0.7f * arm; break; }
                case Act.Crack: if (cracked > 0 && clock < 1.15f) h += cracks[Mathf.Min(cracked, cracks.Length) - 1]; break;
                case Act.Stare: c = new Vector3(2f, 0f, 0f); h = new Vector3(11f, 0f, cocked * 5f); mouth = 0f; break;
            }
            if (Face) { c = Vector3.zero; h = new Vector3(2f, 0f, cocked * 17f); mouth = 2.1f; arm = 0f; }
            if (Calm) { mouth = 0f; h.z = cocked * 6f; }
            if (Sorry)
            {
                // They cannot look away from it, and now and then they shake their head
                float no = Mathf.Pow(Mathf.PerlinNoise(t * 0.11f, 3f), 4f) * 2.4f;
                c = new Vector3(9f - 2f * full, 0f, 0f);
                h = new Vector3(25f + 2.5f * full + 3f * Mathf.Sin(t * 0.23f), 11f * no * Mathf.Sin(t * 2.1f), 3f * Mathf.Sin(t * 0.17f));
                mouth = 0f;
            }
            if (shudder > 0f) { float k = shudder * 20f; h += new Vector3(Random.Range(-k, k), Random.Range(-k, k), Random.Range(-k, k)); c += new Vector3(Random.Range(-k, k), 0f, Random.Range(-k, k)) * 0.3f; }
            bool snap = held || Face;
            if (twitch > 0f) { snap = true; if (twitchHead) h += new Vector3(Random.Range(-8f, 8f), 0f, twitchBy); else c += new Vector3(Random.Range(-3f, 3f), -twitchBy * 0.3f, twitchBy * 0.45f); }

            h = new Vector3(Mathf.Clamp(h.x, -24f, 34f), Mathf.Clamp(h.y, -84f, 84f), Mathf.Clamp(h.z, -52f, 52f));
            c = new Vector3(Mathf.Clamp(c.x, -14f, 32f), Mathf.Clamp(c.y, -28f, 28f), Mathf.Clamp(c.z, -15f, 15f));
            float follow = snap ? 1f : 1f - Mathf.Exp(-10f * dt);
            chest = Vector3.Lerp(chest, c, follow);
            head = Vector3.Lerp(head, h, follow);
            reaching = Mathf.Lerp(reaching, arm, snap ? 1f : 1f - Mathf.Exp(-14f * dt));
            gape = Mathf.Lerp(gape, mouth, 1f - Mathf.Exp(-16f * dt));
            body.Possess(gape, !Calm && !Sorry);
            Shape();
        }

        void Shape()
        {
            foreach (var pair in rest) pair.Key.localRotation = pair.Value;
            Spin(bones["Chest"], chest);
            Spin(bones["Head"], head);

            // Hands that never stop shaking. The harder the moment, the worse.
            float t = Time.unscaledTime, nerves = (Still || Calm || Sorry ? 0f : 1f) * length * (0.004f + 0.010f * Mathf.Clamp01(Squeeze + 0.4f * reaching + shudder + (laugh > 0f ? 0.35f : 0f)));
            var tremble = transform.right * (Mathf.Sin(t * 47.1f) + 0.6f * Mathf.Sin(t * 61.7f + 1.3f)) + transform.up * (Mathf.Sin(t * 53.3f + 0.7f) + 0.6f * Mathf.Sin(t * 71.9f + 2.4f));
            World = Between() + tremble * nerves;
            Grasp("L", -1f);
            Grasp("R", 1f);
        }

        Vector3 Arm(string of, int joint) => bones[(joint == 0 ? "Arm_" : joint == 1 ? "Forearm_" : "Hand_") + of].position;
        // Two halves are held a little higher and nearer, or the arms would have to be straight
        Vector3 Between()
        {
            float half = Mathf.Clamp01(Apart / (0.27f * length));
            return (Arm("L", 0) + Arm("R", 0)) * 0.5f - transform.up * (Mathf.Lerp(0.56f, 0.47f, half) * length) + transform.forward * (Mathf.Lerp(0.72f, 0.60f, half) * length);
        }

        void Grasp(string of, float way)
        {
            var outward = transform.right * way;
            var from = Arm(of, 0);
            if (Led) { Grips(of, outward); return; }
            var touch = (outward * 0.93f - transform.up * 0.34f - transform.forward * 0.12f).normalized;
            var hand = World + touch * (Size * (1f - 0.3f * Squeeze) + 0.05f * length) - transform.forward * (0.16f * length) - transform.up * (0.04f * length);
            float gone = way == side ? reaching : 0f;
            if (gone > 0f) hand = Vector3.Lerp(hand, from + (Watcher + (outward * 0.10f - transform.up * 0.16f) * body.Height - from).normalized * (length * 0.96f), gone);
            WorldGrip.Bend(bones["Arm_" + of], bones["Forearm_" + of], bones["Hand_" + of], outward, World, hand, Vector3.Lerp(outward * 0.8f - transform.up * 0.75f - transform.forward * 0.25f, outward * 0.3f - transform.up, gone), 1f - gone);
            // The palm turns up at whoever is watching.
            if (gone > 0f) { var wrist = bones["Hand_" + of]; wrist.rotation = Quaternion.AngleAxis(-55f * gone, transform.right) * wrist.rotation; }
        }

        /// <summary>His hands are fists, and they end well beyond the wrist: it is the fist that has to be at the world, under its outer edge.</summary>
        void Grips(string of, Vector3 outward)
        {
            float half = Mathf.Clamp01(Apart / (0.27f * length));
            var touch = (outward * Mathf.Lerp(0.90f, 0.84f, half) - transform.up * Mathf.Lerp(0.40f, 0.55f, half) - transform.forward * Mathf.Lerp(0.05f, 0.12f, half)).normalized;
            var fist = World + outward * Apart + touch * (Size * (1f - 0.10f * Squeeze) + 0.035f * length);
            var hint = outward * 1.2f - transform.up * 0.4f - transform.forward * 0.3f;
            Transform upper = bones["Arm_" + of], fore = bones["Forearm_" + of], wrist = bones["Hand_" + of];
            WorldGrip.Bend(upper, fore, wrist, outward, World, fist, hint, 0f);
            WorldGrip.Bend(upper, fore, wrist, outward, World + outward * Apart, fist - (wrist.position - fore.position).normalized * (0.14f * length), hint, 1f);
        }

        // x leans ahead, y turns to their right, z hangs over to their left.
        void Spin(Transform bone, Vector3 by) =>
            bone.rotation = Quaternion.AngleAxis(by.y, transform.up) * Quaternion.AngleAxis(by.x, transform.right) * Quaternion.AngleAxis(by.z, transform.forward) * bone.rotation;
    }
}
