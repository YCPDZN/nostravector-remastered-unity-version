using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The Catharsis in their shells, as one of them came aboard the Nostra: on their round in the hold (SpaceHold.cs), and on the decks of the Jewel
    /// (SpaceBrood.cs). They see what is in front of them and hear who runs. Whatever strikes them glances off, except a round from the rifle that was made for
    /// it. Where they can walk and what is in the way is up to whoever puts them there.
    /// </summary>
    public class Brood
    {
        public enum Does { Walks, Looks, Hunts, Claws, Reels, Falls, Kneels }

        public class One
        {
            public PrologueActor actor;
            public Vector3 at;
            public float yaw, time, health, most, size = 1f;
            public Does does = Does.Hunts;
            public bool commander, struck;
            /// <summary>Its round. Where y is 1 it stops and looks across the yard.</summary>
            public Vector3[] round;
            public int next, dir = 1;
            /// <summary>How sure it is that somebody is there, 0 to 1.</summary>
            public float sure;
            public float based, next_claw, wakes, glances;
            /// <summary>Seconds for which it cannot move.</summary>
            public float bound;
            public Streak sight, eye;
            public readonly Dictionary<string, (Transform bone, Quaternion rest)> tail = new Dictionary<string, (Transform, Quaternion)>();
            public bool Up => does != Does.Falls && does != Does.Kneels;
            /// <summary>The one that the player has made, its name and its level; how much harder it strikes; and one that somebody has decided to leave alone.</summary>
            public bool hunter, left;
            public string called = "";
            public int level;
            public float fierce = 1f;
            public string Name => called.Length > 0 ? called : commander ? "The Catharsis Commander" : "Catharsis";
        }

        /// <summary>Metres that they see, degrees to either side, and metres in which they hear somebody run. As in the browser game.</summary>
        public const float Sight = 15f, Angle_ = 44f, Hears = 6.5f;
        const float Strolls = 1.7f, Runs = 4.3f;

        public readonly List<One> all = new List<One>();
        public Func<Vector3, float, Vector3> Inside;
        public Func<Vector3, Vector3, Vector3> Toward;
        /// <summary>How far one can see from one place towards another: 1 for all of the way.</summary>
        public Func<Vector3, Vector3, float> Ray;
        /// <summary>One of them has got its claws into the player.</summary>
        public Action<One> Mauls;
        /// <summary>One of them has seen the player for long enough.</summary>
        public Action<One> Spots;
        public Action<One> Breaks;
        public Action<AudioClip, float, float> Sound;
        /// <summary>Whoever is beaten goes down on its knees and waits for what becomes of it. After a while it crumbles all the same.</summary>
        public bool Yields;
        const float Waits = 45f;

        /// <summary>Whoever is on its knees within reach.</summary>
        public One Beaten(Vector3 from, float within = 3.2f) => all.Find(o => o.does == Does.Kneels && !o.left && Flat(o.at - from).magnitude < within);
        /// <summary>The end of one that was kneeling.</summary>
        public void Finish(One o) { o.does = Does.Falls; o.time = 0f; impacts?.Break(under.TransformPoint(o.at + new Vector3(0f, 1.2f, 0f))); Sound(crack ??= Sounds.Smash(), 0.9f, 0.7f); }
        /// <summary>Gone, as if it had never been there.</summary>
        public void Vanish(One o) { Drop(o); all.Remove(o); }

        readonly Transform under;
        readonly Impacts impacts;
        readonly GameObject made;
        readonly SpeciesCatalog catalog;
        AudioClip growl, crack, clash, step;

        public Brood(Transform under, SpeciesCatalog catalog, Impacts impacts)
        {
            this.under = under; this.catalog = catalog; this.impacts = impacts;
            made = Resources.Load<GameObject>("Nightmare/Cast/CatharsisSpawn");
        }

        /// <param name="shots">How many plain rounds of the player's it takes.</param>
        public One Add(Vector3 at, float yaw, float shots, bool commander, Vector3[] round = null, int from = 0)
        {
            string name = commander ? "The Commander" : "Catharsis";
            var actor = made != null && made.TryGetComponent<WandererBody>(out var model) ? PrologueActor.Cast(name, model, under) : PrologueActor.Cast(name, new WandererLook { species = Species.Minotaurus, gender = Gender.Male }, catalog, under);
            var one = new One { actor = actor, at = at, yaw = yaw, health = shots, most = shots, commander = commander, size = commander ? 1.26f : 0.96f, wakes = 0.6f };
            if (commander) actor.transform.localScale *= one.size;
            actor.pace = 0f;
            if (round != null)
            {
                one.round = round; one.next = from; one.does = Does.Walks;
                one.sight = Streak.Begin(under, Watching, Streak.Kind.Stripe, "Sight", Pieces);
                one.eye = Streak.Begin(under, Hunting, Streak.Kind.Ball, "Eye");
            }
            all.Add(one);
            Shows(one, 0f);
            return one;
        }

        public static readonly Color Watching = new Color(0.46f, 0.20f, 0.92f), Hunting = new Color(1f, 0.15f, 0.10f);
        const int Pieces = 26;

        public int Left { get { int n = 0; foreach (var o in all) if (o.Up) n++; return n; } }
        public void Remove() { foreach (var o in all) Drop(o); all.Clear(); }
        static void Drop(One o)
        {
            if (o.actor != null) UnityEngine.Object.Destroy(o.actor.gameObject);
            if (o.sight != null) UnityEngine.Object.Destroy(o.sight.gameObject);
            if (o.eye != null) UnityEngine.Object.Destroy(o.eye.gameObject);
            o.sight = o.eye = null;
        }
        /// <summary>From now on all of them know where the player is.</summary>
        public void Rouse() { foreach (var o in all) if (o.does is Does.Walks or Does.Looks) Hunts(o); }
        /// <summary>This one alone.</summary>
        public void Wakes(One o) { if (o.does is Does.Walks or Does.Looks) Hunts(o); }
        static void Hunts(One o) { o.does = Does.Hunts; o.time = 0f; o.sure = 1f; o.sight?.Hide(); }

        /// <summary>Back on their rounds, each at the far end of its yard.</summary>
        public void Forget(int from)
        {
            foreach (var o in all) if (o.Up && o.round != null) { o.at = Flat(o.round[from % o.round.Length]); o.next = (from + 1) % o.round.Length; o.dir = 1; o.does = Does.Walks; o.time = 0f; o.sure = 0f; o.actor.Calm(); }
        }
        static Vector3 Flat(Vector3 p) => new Vector3(p.x, 0f, p.z);
        static float Way(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;

        // ------------------------------------------------------------ every frame

        /// <param name="prey">Where the player is.</param>
        /// <param name="free">They can be seen and struck.</param>
        /// <param name="loud">They are running.</param>
        public void Tick(Vector3 prey, bool free, bool loud, float dt)
        {
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var o = all[i];
                o.time += dt;
                float speed = 0f, wants = o.yaw;
                Vector3 to = Flat(prey - o.at);
                float far = to.magnitude;
                o.actor.hunch = 7f;
                if (o.bound > 0f && o.Up)
                {
                    o.bound -= dt;
                    o.does = Does.Reels; o.time = 0f;
                    if (!o.actor.Shaken) o.actor.Reel(Mathf.Max(o.bound, 0.3f));
                    o.next_claw = Mathf.Max(o.next_claw, 0.6f);
                }
                else switch (o.does)
                {
                    case Does.Walks:
                    {
                        var goal = o.round[o.next];
                        var way = Flat(Toward(o.at, Flat(goal)) - o.at);
                        if (Flat(goal - o.at).magnitude < 0.35f) { o.does = Does.Looks; o.time = 0f; o.based = goal.y > 0.5f ? Way(Flat(Middle(o.round) - o.at)) : o.yaw; break; }
                        way = way.normalized;
                        o.at = Inside(o.at + way * (Strolls * dt), 0.5f);
                        speed = Strolls; wants = Way(way);
                        break;
                    }
                    case Does.Looks:
                    {
                        // At a corner one way and then the other; half way along it looks across the yard
                        bool half = o.round[o.next].y > 0.5f;
                        float long_ = half ? 2.2f : 3f, u = o.time / long_;
                        wants = o.based + Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI * 2f) * (half ? 26f : 70f);
                        if (u < 1f) break;
                        if (!half && Random.value < 0.25f) o.dir = -o.dir;
                        o.next = (o.next + o.dir + o.round.Length) % o.round.Length;
                        o.does = Does.Walks; o.time = 0f;
                        break;
                    }
                    case Does.Hunts:
                    {
                        if (o.time < o.wakes) { wants = Way(to); break; }
                        o.next_claw -= dt;
                        float reach = o.commander ? 2.5f : 2.0f;
                        if (!free) { wants = Way(to); break; }
                        if (far < reach && Ray(o.at, prey) > 0.98f)
                        {
                            wants = Way(to);
                            if (o.next_claw <= 0f && o.actor.Attack()) { o.does = Does.Claws; o.time = 0f; o.struck = false; Sound(growl ??= Sounds.Roar(0), 0.30f, o.commander ? 0.48f : Random.Range(0.58f, 0.74f)); }
                            break;
                        }
                        var way = Flat(Toward(o.at, Flat(prey)) - o.at);
                        if (way.sqrMagnitude < 0.0004f) break;
                        way = way.normalized;
                        foreach (var other in all)
                        {
                            if (other == o || !other.Up) continue;
                            var off = o.at - other.at;
                            float near = off.magnitude;
                            if (near < 1.5f && near > 0.01f) way += off / near * ((1.5f - near) * 0.9f);
                        }
                        way = way.normalized;
                        speed = Runs * (o.commander ? 0.86f : 1f) * Mathf.Clamp01(0.55f + o.time * 0.12f);
                        o.at = Inside(o.at + way * (speed * dt), 0.5f);
                        wants = Way(way);
                        break;
                    }
                    case Does.Claws:
                        wants = Way(to);
                        if (far > 1.3f && o.time < 0.4f) o.at = Inside(o.at + to / Mathf.Max(far, 0.01f) * (2.6f * dt), 0.5f);
                        // They land in the middle of it
                        if (!o.struck && o.time > 0.30f) { o.struck = true; if (free && far < (o.commander ? 3.1f : 2.6f)) Mauls(o); }
                        if (o.time > 0.62f) { o.does = Does.Hunts; o.time = o.wakes; o.next_claw = Random.Range(0.8f, 1.4f) * (o.commander ? 0.85f : 1f); }
                        break;
                    case Does.Reels:
                        wants = Way(to);
                        if (o.time > (o.commander ? 0.22f : 0.55f)) { o.does = Does.Hunts; o.time = o.wakes; }
                        break;
                    case Does.Kneels:
                        o.actor.kneel = Mathf.MoveTowards(o.actor.kneel, 1f, dt * 2.2f);
                        o.actor.hunch = 7f + 12f * o.actor.kneel; o.actor.headPitch = 16f * o.actor.kneel;
                        wants = Way(to);
                        if (o.time > (o.left ? 5f : Waits) && !o.hunter) Finish(o);
                        break;
                    case Does.Falls:
                    {
                        o.actor.kneel = Mathf.MoveTowards(o.actor.kneel, 0f, dt * 1.6f);
                        float u = Mathf.Clamp01(o.time / 0.9f);
                        o.actor.collapse = u;
                        o.actor.Body.Darken(Mathf.Clamp01(o.time / 1.6f));
                        // It sinks into itself, and what is left of it is dust
                        if (o.time > 3.2f) o.actor.transform.localScale = Vector3.one * (o.commander ? o.size : 1f) * Mathf.Clamp01(1f - (o.time - 3.2f) / 1.2f);
                        if (o.time > 4.4f) { Drop(o); all.RemoveAt(i); continue; }
                        break;
                    }
                }
                if (o.does is Does.Walks or Does.Looks) Watches(o, prey, far, to, free, loud, dt);
                o.yaw = Mathf.MoveTowardsAngle(o.yaw, wants, (o.does is Does.Walks or Does.Looks ? 150f : 300f) * dt);
                o.actor.headYaw = o.does is Does.Hunts or Does.Claws ? Mathf.Clamp(Mathf.DeltaAngle(o.yaw, Way(to)), -50f, 50f) : 0f;
                Shows(o, speed);
                o.actor.Pose(dt);
                Lashes(o, speed);
                if (o.sight != null) Draws(o);
            }
        }

        static Vector3 Middle(Vector3[] round) { var m = Vector3.zero; foreach (var p in round) m += p; m /= round.Length; m.y = 0f; return m; }

        void Shows(One o, float speed)
        {
            o.actor.ground = o.at;
            o.actor.yaw = o.yaw;
            o.actor.pace = o.does == Does.Falls ? -1f : speed;
        }

        void Watches(One o, Vector3 prey, float far, Vector3 to, bool free, bool loud, float dt)
        {
            bool sees = free && far < Sight && Mathf.Abs(Mathf.DeltaAngle(o.yaw, Way(to))) < Angle_ && Ray(o.at, prey) >= 0.999f, hears = free && loud && far < Hears;
            bool was = o.sure > 0.3f;
            if (sees || hears) o.sure += dt * (sees ? 0.75f + 2.2f * (1f - far / Sight) : 1.2f); else o.sure = Mathf.Max(0f, o.sure - dt * 0.32f);
            if (o.sure > 0.3f && !was) Sound(growl ??= Sounds.Roar(0), 0.16f, 0.9f);
            // It turns to what it has half seen
            if (o.sure > 0.3f && (sees || hears)) { o.based = Mathf.MoveTowardsAngle(o.based, Way(to), 60f * dt); o.yaw = Mathf.MoveTowardsAngle(o.yaw, Way(to), 40f * dt); }
            if (o.sure >= 1f) { o.sure = 1f; Spots(o); }
        }

        readonly Vector3[] near_ = new Vector3[Pieces + 1], far_ = new Vector3[Pieces + 1];
        /// <summary>What it sees, on the floor: violet, and redder the surer it is.</summary>
        void Draws(One o)
        {
            if (!(o.does is Does.Walks or Does.Looks)) { o.sight.Hide(); if (o.Up) Eye(o, 1f); else o.eye.Hide(); return; }
            for (int i = 0; i <= Pieces; i++)
            {
                float a = (o.yaw + Mathf.Lerp(-Angle_, Angle_, i / (float)Pieces)) * Mathf.Deg2Rad;
                var end = o.at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * Sight;
                float t = Ray(o.at, end);
                near_[i] = under.TransformPoint(o.at + (end - o.at).normalized * 0.7f + new Vector3(0f, 0.045f, 0f));
                far_[i] = under.TransformPoint(Vector3.Lerp(o.at, end, t) + new Vector3(0f, 0.045f, 0f));
            }
            o.sight.Colour(Color.Lerp(Watching, Hunting, Mathf.Clamp01(o.sure * 1.25f)));
            o.sight.Edges(near_, far_, 0.20f + 0.24f * o.sure);
            Eye(o, Mathf.InverseLerp(0.15f, 0.9f, o.sure));
        }
        void Eye(One o, float how) { if (how <= 0.01f) o.eye.Hide(); else o.eye.Around(under.TransformPoint(o.at + new Vector3(0f, 2.75f, 0f)), 0.5f, 0.75f * how); }

        static readonly string[] Tail = { "TailB", "TailC", "TailD", "TailE" };
        /// <summary>The rest of its tail, which hangs on what a body with a tail moves by itself.</summary>
        void Lashes(One o, float speed)
        {
            float t = Time.time + o.most;
            for (int i = 1; i <= Tail.Length; i++)
            {
                if (!o.tail.TryGetValue(Tail[i - 1], out var b))
                {
                    var bone = o.actor.Bone(Tail[i - 1]);
                    o.tail[Tail[i - 1]] = b = (bone, bone != null ? bone.localRotation : Quaternion.identity);
                }
                if (b.bone != null) b.bone.localRotation = b.rest * Quaternion.Euler(Mathf.Sin(t * 2.2f - i * 0.7f) * 5f, 0f, Mathf.Sin(t * 1.6f - i * 0.8f) * (6f + 2f * i) * (speed > 2f ? 1.4f : 1f));
            }
        }

        // ------------------------------------------------------------ being struck

        /// <summary>The one that a round would go to: the most straight ahead, and then the nearest.</summary>
        public One Aimed(Vector3 from, float heading, float reach, float within)
        {
            One best = null;
            float least = float.MaxValue;
            foreach (var o in all)
            {
                if (!o.Up) continue;
                var to = Flat(o.at - from);
                float off = Mathf.Abs(Mathf.DeltaAngle(heading, Way(to))), far = to.magnitude;
                if (far > reach || off > within && far > 2.4f || Ray(from, o.at) < 0.98f) continue;
                float cost = off / within + far / reach;
                if (cost < least) { least = cost; best = o; }
            }
            return best;
        }
        public One Nearest(Vector3 from, float within)
        {
            One best = null;
            foreach (var o in all) { float far = Flat(o.at - from).magnitude; if (o.Up && far < within) { within = far; best = o; } }
            return best;
        }

        /// <summary>Whoever is that near, with nothing in between, cannot move for so many seconds; the Commander for fewer.</summary>
        /// <returns>Where each of them stands, for as long as it lasts for them.</returns>
        public List<Func<Vector3?>> Binds(Vector3 at, float wide, float seconds, float his)
        {
            var held = new List<Func<Vector3?>>();
            foreach (var o in all)
            {
                if (!o.Up || Flat(o.at - at).magnitude > wide || Ray(at, o.at) < 0.98f) continue;
                if (o.does is Does.Walks or Does.Looks) Hunts(o);
                o.bound = o.commander ? his : seconds;
                o.actor.Calm(); o.actor.Reel(o.bound);
                held.Add(() => o.Up && o.bound > 0f && o.actor != null ? under.TransformPoint(o.at) : (Vector3?)null);
            }
            return held;
        }

        /// <summary>A blow, or a round.</summary>
        /// <param name="shots">What it is worth in plain rounds. 0 for whatever does not go through a shell.</param>
        /// <param name="most">Through how many of them it goes.</param>
        /// <returns>The first that it met, and where.</returns>
        public (One one, Vector3 at)? Struck(Vector3 from, float heading, float reach, float sweep, float shots, int most = 3)
        {
            (One, Vector3)? first = null;
            int many = 0;
            var those = new List<One>(all);
            those.Sort((a, b) => (a.at - from).sqrMagnitude.CompareTo((b.at - from).sqrMagnitude));
            foreach (var o in those)
            {
                if (!o.Up) continue;
                var to = Flat(o.at - from);
                float far = to.magnitude;
                // Whoever is close is as wide as a door
                if (far > 1.9f + reach || far > 0.8f && Mathf.Abs(Mathf.DeltaAngle(heading, Way(to))) > sweep + Mathf.Atan2(0.55f, far) * Mathf.Rad2Deg || Ray(from, o.at) < 0.98f) continue;
                var at = o.at + new Vector3(0f, 1.45f * o.size, 0f);
                var way = far > 0.01f ? to / far : Vector3.forward;
                if (shots <= 0f) Glances(o, at, way); else Hit(o, at, way, shots * (many == 0 ? 1f : 0.6f));
                first ??= (o, at);
                if (++many >= (shots > 0f ? most : 1)) break;
            }
            return first;
        }

        /// <summary>It does not even feel it, but it is thrown back a step.</summary>
        void Glances(One o, Vector3 at, Vector3 way)
        {
            impacts?.Block(under.TransformPoint(at), -way, 0.6f);
            Sound(clash ??= Sounds.Clash(), 0.5f, 0.7f);
            if (o.does is Does.Walks or Does.Looks) { Spots(o); return; }
            o.at = Inside(o.at + way * (o.commander ? 0.5f : 1.3f), 0.5f);
            o.does = Does.Reels; o.time = o.commander ? 0.05f : 0f;
            o.next_claw = Mathf.Max(o.next_claw, 0.7f);
        }

        void Hit(One o, Vector3 at, Vector3 way, float shots)
        {
            o.health -= shots;
            impacts?.Hit(under.TransformPoint(at), way, Hunting, Mathf.Clamp01(0.5f + 0.3f * shots));
            Sound(crack ??= Sounds.Smash(), 0.55f, 1.35f);
            if (o.does is Does.Walks or Does.Looks) Hunts(o);
            if (o.health <= 0.01f)
            {
                o.health = 0f; o.does = Yields && !o.commander ? Does.Kneels : Does.Falls; o.time = 0f; o.bound = 0f;
                o.actor.Calm();
                o.sight?.Hide(); o.eye?.Hide();
                impacts?.Break(under.TransformPoint(at));
                Sound(crack, 0.9f, 0.7f); Sound(step ??= Sounds.Thud(), 0.8f, 0.6f);
                Breaks(o);
                return;
            }
            if (o.does == Does.Claws && o.time > 0.18f || o.commander && Random.value < 0.6f) return;
            o.at = Inside(o.at + way * (o.commander ? 0.12f : 0.4f), 0.5f);
            o.does = Does.Reels; o.time = 0.15f;
            o.actor.Flinch(0f, 0.6f);
        }
    }
}
