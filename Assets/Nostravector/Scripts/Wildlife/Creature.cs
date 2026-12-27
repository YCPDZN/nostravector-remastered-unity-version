using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>One animal in the scene: a skin on its bones, where it stands, and what it is up to.</summary>
    public class Creature
    {
        /// <summary>What all animals of a kind share.</summary>
        class Model { public Flesh flesh; public Mesh mesh; public Limbs limbs; public Vector3[] rest; }

        public enum Mood { Eats, Strolls, Watches, Flees, Hunts, Follows, Sits }

        static readonly Dictionary<Kind, Model> models = new Dictionary<Kind, Model>();

        public readonly Kind kind;
        public readonly Herd herd;
        public readonly Transform root;
        public readonly float size;
        readonly Model model;
        readonly Transform[] bones;
        readonly Quaternion[] turns;
        readonly SkinnedMeshRenderer skin;

        public Vector3 at, goal;
        public float heading, speed, wish;
        public Mood mood = Mood.Eats;
        /// <summary>Seconds until it thinks of something else, and until its fright is over.</summary>
        public float bored, afraid;
        /// <summary>Its own place in the flock, and for birds on the ground the flight they are on: from where to where, and how far they have come.</summary>
        public Vector3 place, from, to;
        public float flight = -1f, flightTime = 1f, bank, climb, slope;
        public Stance stance;
        public float bowing, looking, raising, wagging, sitting, flapping;
        float height, heightAt = float.MinValue, heightZ, tiltX;

        public Creature(Kind kind, Herd herd, Transform parent, Vector3 at, float heading, System.Random luck, bool plain)
        {
            this.kind = kind; this.herd = herd; this.at = at; this.heading = heading;
            goal = at;
            size = 1f - kind.varies * (float)luck.NextDouble() * 1.4f + kind.varies * 0.4f;
            stance.phase = (float)luck.NextDouble();
            stance.clock = (float)luck.NextDouble() * 60f;
            bored = (float)luck.NextDouble() * 6f;
            model = Of(kind, plain);

            var o = new GameObject(kind.name) { layer = parent.gameObject.layer };
            root = o.transform;
            root.SetParent(parent, false);
            root.localScale = Vector3.one * size;
            bones = new Transform[model.limbs.count];
            turns = new Quaternion[bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                var b = model.flesh.bones[i];
                bones[i] = new GameObject(b.name).transform;
                bones[i].SetParent(b.parent < 0 ? root : bones[b.parent], false);
                bones[i].localPosition = model.rest[i];
            }
            skin = o.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh = model.mesh;
            skin.bones = bones;
            skin.sharedMaterial = Resources.Load<Material>("Planet/Gear");
            var box = model.mesh.bounds;
            box.Expand(box.size.magnitude * 0.5f);
            skin.localBounds = box;
            skin.quality = SkinQuality.Bone2;
            skin.shadowCastingMode = plain ? ShadowCastingMode.Off : ShadowCastingMode.On;
            skin.lightProbeUsage = LightProbeUsage.Off;
            skin.reflectionProbeUsage = ReflectionProbeUsage.Off;
            skin.motionVectorGenerationMode = MotionVectorGenerationMode.Camera;
        }

        /// <summary>One whose body comes from somewhere else, and is moved there (Space/Trooper.cs).</summary>
        protected Creature(Kind kind, Transform root, Vector3 at, float heading)
        {
            this.kind = kind; this.root = root; this.at = at; this.heading = heading;
            goal = at;
            size = 1f;
        }

        static Model Of(Kind kind, bool plain)
        {
            if (models.TryGetValue(kind, out var known) && known.mesh != null) return known;
            var m = new Model { flesh = kind.draw(plain) };
            m.mesh = m.flesh.Make(kind.name);
            m.limbs = new Limbs(m.flesh);
            m.rest = new Vector3[m.limbs.count];
            for (int i = 0; i < m.rest.Length; i++) { var b = m.flesh.bones[i]; m.rest[i] = b.parent < 0 ? b.at : b.at - m.flesh.bones[b.parent].at; }
            return models[kind] = m;
        }

        /// <summary>The scene is left: nobody needs the skins any more.</summary>
        public static void Forget() { foreach (var m in models.Values) if (m.mesh != null) Object.Destroy(m.mesh); models.Clear(); }

        public bool Flying => flight >= 0f || kind.moves == Moves.Flies;
        public Vector3 Ahead => new Vector3(Mathf.Sin(heading * Mathf.Deg2Rad), 0f, Mathf.Cos(heading * Mathf.Deg2Rad));

        /// <summary>The ground under it. Asked again only after it moved a little.</summary>
        public float Ground(System.Func<float, float, float> ask, bool always)
        {
            if (Mathf.Abs(at.x - heightAt) + Mathf.Abs(at.z - heightZ) > (always ? 0.08f : 0.8f)) { heightAt = at.x; heightZ = at.z; height = ask(at.x, at.z); }
            return height;
        }

        public void Moved() => heightAt = float.MinValue;

        /// <summary>Moves the bones. Animals far away hold still for some frames at a time.</summary>
        public virtual void Pose(float dt, bool bend)
        {
            stance.clock += dt;
            stance.speed = speed / size;
            stance.phase += speed * dt / (Gait.Stride(kind, speed / size) * size);
            if (stance.phase > 1000f) stance.phase -= 1000f;
            float soon = 1f - Mathf.Exp(-dt * 3.2f), quick = 1f - Mathf.Exp(-dt * 6f);
            stance.bow += (bowing - stance.bow) * soon;
            stance.look += (looking - stance.look) * quick;
            stance.raise += (raising - stance.raise) * soon;
            stance.wag += (wagging - stance.wag) * quick;
            stance.sit += (sitting - stance.sit) * soon;
            stance.air = Flying ? 1f : 0f;
            stance.flap += (flapping - stance.flap) * quick;
            tiltX += (climb - tiltX) * quick;
            if (!bend) { root.SetPositionAndRotation(at, Quaternion.Euler(tiltX, heading, bank)); return; }
            float lift = Gait.Pose(kind, model.limbs, stance, turns);
            root.SetPositionAndRotation(at + new Vector3(0f, lift * size, 0f), Quaternion.Euler(tiltX, heading, bank));
            for (int i = 0; i < bones.Length; i++) bones[i].localRotation = turns[i];
        }

        public virtual void Remove() { if (root != null) Object.Destroy(root.gameObject); }
    }

    /// <summary>Animals that belong together, and the patch of the planet they belong to.</summary>
    public class Herd
    {
        public Kind kind;
        public readonly List<Creature> all = new List<Creature>();
        /// <summary>Which patch it came from, so it does not come twice.</summary>
        public long key;
        /// <summary>Where it lives, and how far it roams from there.</summary>
        public Vector3 middle;
        public float roam = 30f;
        /// <summary>It lives with the people of a place.</summary>
        public bool tame;
        /// <summary>Seconds of alarm left, and where it came from.</summary>
        public float alarm;
        public Vector3 danger;
        /// <summary>For hunters: whom they are after, for how long, and when they may again.</summary>
        public Herd prey;
        public float hunting, hungry = 20f;
        /// <summary>For birds in the air: how far round they are and how wide they circle.</summary>
        public float round, wide = 40f;
        public int waiting;
        public System.Random luck;
    }
}
