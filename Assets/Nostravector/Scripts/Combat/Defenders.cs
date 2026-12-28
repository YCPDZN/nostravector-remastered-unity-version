using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The people of Ad-Nostra against Orion Mascar. Nobody there leaves the Grand Imperarch of Terra Imperia standing outside their gate: three guards keep
    /// their rifles on him from the start, and shoot when he does. Whoever cannot beat him gets the whole town: they come running out of the gate, he has to deal
    /// with them as well, and what they shoot off him stays off. In the end they can drive him away without the wanderer. Like the fight itself (MascarFight.cs)
    /// this knows nothing of the place.
    /// </summary>
    public class Defenders
    {
        /// <summary>How many stand watch, and how many there are once the town has come.</summary>
        public const int Watch = 3, Town = 9;
        /// <summary>So often he has to have brought them down, or so many seconds a fight has to last, before the town comes.</summary>
        public const int Stuck = 2;
        public const float Long = 180f;
        /// <summary>What one bolt takes from him, as a part of all he has. Nine of them need three to four minutes for a phase, if nobody helps them.</summary>
        const float Bite = 0.00115f;
        const float Down = 9f, Nearest = 9f, Farthest = 24f;
        static readonly Color Bolt = new Color(0.40f, 0.72f, 1f);

        public class One
        {
            public PrologueActor who;
            public Transform gun;
            public Vector3 at;
            public float yaw, down, next, aim;
            /// <summary>Where they would like to stand, as seen from him: which way, and how far off.</summary>
            public float side, off;
            public int left;
            /// <summary>They have reached their place.</summary>
            public bool there;
            public bool Stands => down <= 0f;
        }

        public Func<Vector3, Vector3> On;
        public Func<Vector3, float, Vector3> Room;
        public Func<Vector3, Vector3, bool> Sees;
        public Action<AudioClip, float> Sound;
        /// <summary>Where they come from, and where the town lies: he is between them and the open country.</summary>
        public Vector3 gate;

        public readonly List<One> all = new List<One>();
        readonly MascarFight duel;
        readonly Func<int, (PrologueActor who, Transform gun)> calls;
        readonly AudioClip shot = Sounds.Gunshot(), thud = Sounds.Thud();
        MascarFight.Does was;
        float fought, spared;

        /// <summary>The town has come out.</summary>
        public bool Out { get; private set; }
        /// <summary>Whom he is after instead of the wanderer. Null while it is the wanderer.</summary>
        public One Marked { get; private set; }
        /// <summary>It is over, and they are on their way home.</summary>
        public bool Home { get; private set; }

        /// <param name="calls">The one with that number, with what they carry. The first three are the watch.</param>
        public Defenders(MascarFight duel, Func<int, (PrologueActor, Transform)> calls) { this.duel = duel; this.calls = calls; }

        /// <summary>Somebody new, at their place already or at the gate.</summary>
        void Comes(bool placed)
        {
            int n = all.Count;
            var (who, gun) = calls(n);
            var o = new One { who = who, gun = gun, next = Random.Range(0.4f, 2f) };
            // Fanned out on the side of the town, the watch in the middle
            float k = n < Watch ? (n - 1) * 24f : (n % 2 == 0 ? 1f : -1f) * (36f + 13f * ((n - Watch) / 2));
            o.side = k;
            o.off = n < Watch ? 17f : 14f + 3f * (n % 3);
            o.at = On(Room(placed ? Place(o) : gate + new Vector3((n % 3 - 1) * 1.4f, 0f, (n % 2) * 1.6f), 0.5f));
            o.yaw = Facing(o.at, duel.at);
            o.there = placed;
            who.gameObject.SetActive(true);
            all.Add(o);
        }

        /// <summary>The whole town, one more in every few frames.</summary>
        /// <returns>False if they are out already.</returns>
        public bool Rises()
        {
            if (Out) return false;
            return Out = true;
        }

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Facing(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;

        /// <summary>From where he stands now, towards the town.</summary>
        Vector3 Place(One o)
        {
            float a = (Facing(duel.post, gate) + o.side) * Mathf.Deg2Rad;
            return duel.at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * o.off;
        }

        /// <summary>Where he is to look for whoever he is after.</summary>
        public Vector3 Aim(Vector3 player) => Marked != null ? Marked.at : player;

        /// <summary>He leaves the wanderer alone for so long, while they get up.</summary>
        public void Covers(float seconds) { spared = seconds; Picks(true); }

        void Picks(bool must)
        {
            Marked = null;
            if (!Out && !must || !must && Random.value > 0.45f) return;
            var up = all.FindAll(o => o.Stands && o.there);
            if (up.Count > 0) Marked = up[Random.Range(0, up.Count)];
        }

        /// <summary>He has hit the one he was after. They are down for a while, and he turns to somebody else.</summary>
        public void Struck(bool quick)
        {
            if (Marked == null) return;
            // It takes more than a graze
            if (quick && Random.value > 0.3f) { Marked.who.Flinch(); return; }
            Marked.down = Down;
            Marked.left = 0;
            Marked.who.Flinch();
            Sound(thud, 0.5f);
        }

        public void Pulled(Vector3 by) { if (Marked != null) Marked.at = On(Room(Marked.at + by, 0.4f)); }

        /// <summary>He is gone.</summary>
        public void Cheers() { Home = true; fought = 0f; Marked = null; }

        public void Shift(Func<Vector3, Vector3> move)
        {
            gate = move(gate);
            foreach (var o in all) o.at = move(o.at);
        }

        public void Ends()
        {
            foreach (var o in all) { if (o.gun != null) UnityEngine.Object.Destroy(o.gun.gameObject); if (o.who != null) UnityEngine.Object.Destroy(o.who.gameObject); }
            all.Clear();
        }

        /// <summary>One who can be seen and who is standing, to speak for them all.</summary>
        public One Speaker => all.Find(o => o.Stands && o.there);

        /// <param name="live">The fight is going on, and time may run against him.</param>
        /// <param name="strength">1 the first time the town comes, and more each time he has won since.</param>
        /// <returns>False once the last of them has gone home.</returns>
        public bool Tick(float dt, bool live, float strength)
        {
            if (!Home && all.Count < Watch) Comes(true);
            else if (!Home && Out && all.Count < Town && Time.frameCount % 6 == 0) Comes(false);

            bool fights = live && duel.Fights;
            fought += dt;
            spared = Mathf.Max(0f, spared - dt);
            // Whom he goes for next, he makes up his mind about between two attacks
            bool between = duel.does is MascarFight.Does.Stalks or MascarFight.Does.Circles;
            if (duel.does != was) { was = duel.does; if (between && duel.Held <= 0f) Picks(spared > 0f); }
            if (Marked != null && !Marked.Stands && between && duel.Held <= 0f) Picks(spared > 0f);

            float bite = Bite * duel.most * (Out ? strength : 0.5f);
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var o = all[i];
                if (Home) { if (!Goes_home(o, dt, i)) { UnityEngine.Object.Destroy(o.gun.gameObject); UnityEngine.Object.Destroy(o.who.gameObject); all.RemoveAt(i); } continue; }
                o.down = Mathf.Max(0f, o.down - dt);
                float pace = 0f, stray = 0f;
                if (o.Stands)
                {
                    var goal = Place(o);
                    float gap = (Flat(goal) - Flat(o.at)).magnitude, near = (Flat(duel.at) - Flat(o.at)).magnitude;
                    // They hold their ground until he is too near or too far off
                    bool moves = !o.there ? gap > 1.5f && near > o.off : duel.On_ && (near < Nearest || near > Farthest + 0.4f * o.off);
                    if (!moves) o.there = true;
                    else
                    {
                        var way = near < Nearest ? o.at - duel.at : goal - o.at;
                        way.y = 0f;
                        way = way.sqrMagnitude > 0.01f ? way.normalized : Vector3.forward;
                        foreach (var p in all) if (p != o) { var d = o.at - p.at; d.y = 0f; if (d.sqrMagnitude < 2.2f && d.sqrMagnitude > 0.0001f) way += d.normalized * 0.5f; }
                        way.Normalize();
                        pace = o.there ? 3.4f : 5.8f;
                        o.at = On(Room(o.at + way * (pace * dt), 0.45f));
                        if (!o.there) o.yaw = Mathf.MoveTowardsAngle(o.yaw, Facing(Vector3.zero, way), 420f * dt);
                        else stray = Mathf.DeltaAngle(o.yaw, Facing(Vector3.zero, way));
                    }
                    // Nobody stands on anybody's toes
                    foreach (var p in all)
                    {
                        if (p == o) continue;
                        var d = o.at - p.at; d.y = 0f;
                        if (d.sqrMagnitude < 1.7f) o.at = On(Room(o.at + (d.sqrMagnitude > 0.0001f ? d.normalized : new Vector3(i % 2 == 0 ? 1f : -1f, 0f, 0.3f)) * (2.6f * dt), 0.45f));
                    }
                    if (o.there) o.yaw = Mathf.MoveTowardsAngle(o.yaw, Facing(o.at, duel.at), 260f * dt);
                    if (fights && o.there) Shoots(o, dt, bite);
                }
                Poses(o, pace, stray, dt, fights);
            }
            return !Home || all.Count > 0;
        }

        void Shoots(One o, float dt, float bite)
        {
            if ((o.next -= dt) > 0f) return;
            if (o.left == 0) o.left = 3;
            o.left--;
            o.next = o.left > 0 ? 0.15f : Random.Range(2.6f, 4.2f);
            Vector3 muzzle = o.who.Palm + Quaternion.Euler(0f, o.yaw, 0f) * new Vector3(0f, 0.04f, 0.55f), goal = duel.Heart;
            if (!Sees(muzzle, goal)) return;
            bool meets = Random.value < (duel.phase == 2 && duel.Above > 2.6f ? 0.6f : 0.75f);
            if (!meets) goal += (goal - muzzle).normalized * 8f + new Vector3(Random.Range(-1f, 1f), Random.Range(0.4f, 1.6f), Random.Range(-1f, 1f));
            duel.Shot_at(muzzle, goal, Bolt, meets ? bite : 0f);
            float far = Vector3.Distance(o.at, duel.at);
            Sound(shot, 0.20f / (1f + far * far / 1600f));
        }

        void Poses(One o, float pace, float stray, float dt, bool fights)
        {
            var w = o.who;
            bool aims = o.Stands && o.there;
            o.aim = Mathf.MoveTowards(o.aim, !aims ? 0.35f : fights || duel.On_ ? 1f : 0.7f, dt * 4f);
            w.ground = o.at;
            w.yaw = o.yaw;
            w.pace = pace;
            w.stray = stray;
            w.cheer = 0f;
            w.kneel = Mathf.MoveTowards(w.kneel, o.Stands ? 0f : 1f, dt * 3f);
            w.hunch = Mathf.MoveTowards(w.hunch, o.Stands ? 0f : 20f, dt * 70f);
            w.raise = o.aim;
            w.leftArm = (new Vector3(-64f, 0f, 26f), new Vector3(-40f, 0f, 0f), Mathf.Clamp01(o.aim * 1.4f));
            w.Pose(dt);
            Holds(o);
        }

        static void Holds(One o)
        {
            if (o.gun != null) o.gun.SetPositionAndRotation(o.who.Palm, Quaternion.Euler(0f, o.yaw, 0f) * Quaternion.Slerp(Quaternion.Euler(28f, -40f, 0f), Quaternion.Euler(-3f, 0f, 0f), Mathf.InverseLerp(0.45f, 1f, o.aim)));
        }

        /// <summary>A few seconds of joy, and back through the gate.</summary>
        bool Goes_home(One o, float dt, int n)
        {
            var w = o.who;
            o.down = 0f;
            float waits = 7f + n * 0.5f;
            bool walks = fought > waits;
            var way = gate - o.at; way.y = 0f;
            if (walks && (way.magnitude < 2.5f || fought > waits + 60f)) return false;
            if (walks) { way.Normalize(); o.at = On(Room(o.at + way * (1.9f * dt), 0.45f)); }
            o.yaw = Mathf.MoveTowardsAngle(o.yaw, walks ? Facing(Vector3.zero, way) : o.yaw, 200f * dt);
            o.aim = Mathf.MoveTowards(o.aim, 0f, dt * 2f);
            w.ground = o.at; w.yaw = o.yaw; w.stray = 0f;
            w.pace = walks ? 1.9f : 0f;
            w.kneel = Mathf.MoveTowards(w.kneel, 0f, dt * 3f);
            w.hunch = Mathf.MoveTowards(w.hunch, 0f, dt * 70f);
            w.raise = o.aim;
            w.cheer = Mathf.MoveTowards(w.cheer, walks || fought < 0.6f ? 0f : 1f, dt * 3f);
            w.leftArm.much = Mathf.MoveTowards(w.leftArm.much, 0f, dt * 3f);
            w.Pose(dt);
            Holds(o);
            return true;
        }

        /// <summary>A neighbour of Ad-Nostra. The same name is always the same person.</summary>
        public static WandererLook Neighbour(string who, SpeciesCatalog catalog, int n)
        {
            int Roll(Array of, string key) => of == null || of.Length == 0 ? 0 : Mathf.Min((int)(Residents.Hash($"{who}|{key}") * of.Length), of.Length - 1);
            var species = new[] { Species.Human, Species.Chompy, Species.Human, Species.Grek, Species.Human, Species.Erisian }[n % 6];
            var look = new WandererLook { callsign = who, species = species, gender = n % 2 == 0 ? Gender.Female : Gender.Male, beard = Residents.Hash(who + "|beard") < 0.55f };
            var entry = catalog[species];
            look.skin = Roll(entry.skin, "skin"); look.hair = Roll(entry.hair, "hair"); look.armour = Roll(entry.armour, "armour"); look.trim = Roll(entry.trim, "trim"); look.visor = Roll(entry.visor, "visor");
            var wardrobe = entry.WardrobeFor(look);
            look.outfit = Roll(wardrobe.Civil, "outfit"); look.face = Roll(wardrobe.faces, "face"); look.hairStyle = Roll(wardrobe.CivilHair, "style");
            return look;
        }
    }
}
