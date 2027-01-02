using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// A friendly fight between the player and somebody who agreed to it. Both have health and stamina, and the same moves: three quick
    /// blows, a heavy one that is held back first, a guard, a roll and a hop. A guard raised just in time knocks a blow aside and leaves
    /// its owner open. A blow struck in the moment before the other one lands goes straight through them. Whoever has nothing left goes
    /// down on one knee; nobody is hurt, and only the experience goes into the save.
    /// It begins with one of them, but others can jump in: then the player has all of them to beat. They take turns, or nobody could stand
    /// up to ten at once, and whoever comes later has less in them than the first.
    /// FrontierDirector moves the player (Swordplay.cs); this moves the other one, and decides what every blow does.
    /// </summary>
    public class Bout
    {
        enum Stage { None, Ready, Fight, Over }

        class Side
        {
            public PrologueActor body;
            public float health, most, stamina, armour, open;
            /// <summary>Seconds until the breath comes back.</summary>
            public float winded;
            /// <summary>Blows taken without an answer.</summary>
            public int inRow;
            public bool heavy;
            public string weapon;
            /// <summary>They are in the air, and this is what the ground will do to them.</summary>
            public float falls;
            public float Left => Mathf.Clamp01(health / most);
        }

        /// <summary>One of those against the player, and what they are up to.</summary>
        class Rival : Side
        {
            public Foe foe;
            public float act, circle, around, wards;
            public int seen, chain, number;
            public bool sharp, down;
            /// <summary>Seconds for which they cannot move.</summary>
            public float bound;
            public Vector2 aside;
        }

        public const float Breath = 100f, RollCost = 20f, HopCost = 13f;
        const float ReadyFor = 1.8f, OverFor = 3.6f, Lost = 17f, Chase = 45f, Critical = 2.2f, Through = 2.6f;
        /// <summary>What those who jump in have of the health of somebody who fights alone, and what beating one of several gives back.</summary>
        const float Thin = 0.42f, Heart = 0.12f;
        /// <summary>Seconds after a blow of one of several in which the next one does nothing, so that nobody is held in place by a crowd.</summary>
        const float Mercy = 0.55f;

        readonly Fighter player;
        readonly FrontierView ui;
        readonly Belongings bag;
        readonly Growth growth;
        readonly Func<string> hand;
        readonly Action<AudioClip, float> sound;
        readonly AudioClip clash = Sounds.Clash(), parry = Sounds.Parry(), thud = Sounds.Thud(), flash = Sounds.Flash(), swing = Sounds.Swing();
        readonly Side me = new Side();
        readonly List<Rival> rivals = new List<Rival>();
        /// <summary>From where to where; true when nobody can go there, because it is deep water or an edge.</summary>
        readonly Func<Vector3, Vector3, bool> bars;
        /// <summary>Whoever the player has their eyes on.</summary>
        Rival them;
        Impacts sparks;
        Stage stage;
        float time, slowFor, slowTo = 1f, leap, spared, closer;
        bool won, wild;
        Vector2 leaping;

        public Bout(Func<Vector3, Vector3, bool> bars, Fighter player, FrontierView ui, Belongings bag, Growth growth, Func<string> hand, Action<AudioClip, float> sound)
        {
            this.bars = bars; this.player = player; this.ui = ui; this.bag = bag; this.growth = growth; this.hand = hand; this.sound = sound;
        }

        // ------------------------------------------------------------ for the player's side

        public bool On => stage != Stage.None;
        public bool Fighting => stage == Stage.Fight;
        public bool Over => stage == Stage.Over;
        /// <summary>Once it is over: the player won.</summary>
        public bool Won => won;
        /// <summary>Nobody agreed to this one: they came to beat the player.</summary>
        public bool Wild => On && wild;
        /// <summary>How many there were in all, and how many of them still stand.</summary>
        public int Many => rivals.Count;
        public int Standing { get { int n = 0; foreach (var r in rivals) if (!r.down) n++; return n; } }
        public bool Against(Vector3 at) { foreach (var r in rivals) if ((at - r.foe.At).sqrMagnitude < 0.01f) return true; return false; }
        /// <summary>What it teaches: everybody who was beaten counts, and whoever came later has less to teach.</summary>
        public float Taught(int own)
        {
            float sum = 0f;
            foreach (var r in rivals) if (won || r.down) sum += Levels.Bout(own, r.foe.level, true) * (r.number == 0 ? 1f : 0.5f);
            return won ? sum : sum + Levels.Bout(own, rivals.Count > 0 ? rivals[0].foe.level : 1, false);
        }
        /// <summary>How much health the player and the other one have left, 0 to 1.</summary>
        public float Mine => me.Left;
        public float Theirs => them?.Left ?? 0f;
        /// <summary>The camera and the player keep their eyes on the other one.</summary>
        public bool Locked { get; private set; }
        /// <summary>How fast time passes: slower for the blink of an eye when something lands.</summary>
        public float Tempo => slowFor > 0f ? slowTo : 1f;
        /// <summary>For the camera: how hard something just hit. It is told once.</summary>
        public float TakeJolt() { float j = jolt; jolt = 0f; return j; }
        float jolt;
        /// <summary>For the camera: 1 when something heavy lands, and gone soon after. The picture closes in by that much.</summary>
        public float Close { get; private set; }
        /// <summary>Blows that got through one after the other, and what they took. A blow of the other one ends it.</summary>
        int streak, taken;
        float streakFor;
        public Vector3 Target => them.foe.At;
        /// <summary>Enough breath for a blow or a roll, and nothing in the way.</summary>
        public bool Able => stage != Stage.Over && me.stamina > 0f;
        /// <summary>Beaten: they stay where they are.</summary>
        public bool Down => stage == Stage.Over && !won;
        /// <summary>While a flash counter carries the player through, how fast.</summary>
        public Vector2? Leap => leap > 0f ? leaping : (Vector2?)null;
        /// <summary>Away from the other one, for whoever is knocked back.</summary>
        public Vector2 Back => -Way(me.body.ground, (last ?? them).foe.At);
        /// <summary>Whoever hit the player last.</summary>
        Rival last;

        /// <summary>Looks at the next of them, or away from the only one.</summary>
        public void Toggle()
        {
            if (Standing < 2 || !Locked) { Locked = !Locked; return; }
            for (int i = 1, at = rivals.IndexOf(them); i <= rivals.Count; i++) { var r = rivals[(at + i) % rivals.Count]; if (r.down) continue; them = r; closer = 0f; return; }
        }

        /// <summary>The eyes go to the next one when somebody is beaten, and to whoever stands right there when the one they look at is far away.</summary>
        void Pick(float dt)
        {
            Rival near = null;
            foreach (var r in rivals) if (!r.down && (near == null || Far(r) < Far(near))) near = r;
            if (near == null || near == them) { closer = 0f; return; }
            closer = Far(near) + 2.2f < Far(them) ? closer + dt : 0f;
            if (!them.down && closer < 0.7f) return;
            them = near;
            closer = 0f;
        }

        public void Spend(float breath)
        {
            if (stage != Stage.Fight) return;
            Tire(me, breath);
        }

        static void Tire(Side s, float breath) { s.stamina = Mathf.Max(0f, s.stamina - breath); s.winded = 0.55f; }

        /// <summary>What a plain blow costs.</summary>
        public static float Cost(Grip grip) => grip switch { Grip.None => 9f, Grip.Axe => 17f, Grip.Scythe => 18f, Grip.Naginata => 14f, _ => 12f };

        /// <summary>What the blow costs that somebody has just begun.</summary>
        public static float Cost(PrologueActor body) => body.Technique is Technique t ? t.Cost : Cost(body.Grip);

        /// <summary>How close two people have to be for a blow to land.</summary>
        static float Range(Grip grip) => 1.38f + Arms.Reach(grip) * 1.35f;

        // The easier the game, the longer these moments last, and the slower the other one draws back.
        static float Tier => (int)Difficulties.Current / 5f;
        static float FlashWindow => Mathf.Lerp(0.36f, 0.15f, Tier);
        static float ParryWindow => Mathf.Lerp(0.30f, 0.13f, Tier);

        /// <summary>The blow of one of them is about to land: this is the moment, and that is whose it is.</summary>
        Rival Moment
        {
            get
            {
                if (stage != Stage.Fight) return null;
                Rival best = null;
                foreach (var r in rivals)
                    if (!r.down && r.body.ToHit < FlashWindow && Far(r) < Range(r.body.Grip) + 1.1f && (best == null || r == them || best != them && r.body.ToHit < best.body.ToHit)) best = r;
                return best;
            }
        }

        /// <summary>Strikes through somebody who is about to strike. False when this is not the moment.</summary>
        public bool TryFlash()
        {
            if (me.body.Shaken || me.body.Attacking || me.body.Dodging || !(Moment is Rival r)) return false;
            them = r;
            var way = Way(player.at, r.foe.At);
            leap = PrologueActor.FlashLeap;
            leaping = (way * (Far(r) + 1.5f) + new Vector2(way.y, -way.x) * 0.55f) / leap;
            me.body.Flash();
            Tire(me, 6f);
            sound(flash, 0.9f);
            sparks.Hit(Chest(r.foe.At), Along(me, player.heading), Impacts.Cold, 1f);
            Hurt(me, r, Damage(me) * Through, "FLASH COUNTER", Blow.Flash);
            r.body.Reel(1.25f);
            Close = 1f;
            Slow(0.55f, 0.20f);
            ui.Flare();
            return true;
        }

        // ------------------------------------------------------------ beginning and end

        /// <param name="small">What stands over their name. Null for a friendly bout.</param>
        /// <param name="attack">Nobody asked the player.</param>
        public void Begin(Foe other, string small = null, string big = null, bool attack = false)
        {
            rivals.Clear();
            Ends = null;
            me.body = player.actor;
            me.armour = Mathf.Clamp01(bag.Guard / 100f);
            me.health = me.most = Levels.Health(growth.Level);
            Fresh(me);
            stage = Stage.Ready;
            time = 0f;
            leap = slowFor = spared = closer = 0f;
            Locked = true;
            won = false;
            wild = attack;
            last = null;
            streak = taken = 0; streakFor = Close = 0f;
            them = Against(other, 1f);
            if (sparks == null) sparks = Impacts.Begin();
            ui.Notice(small ?? "SPARRING WITH", big ?? other.name.ToUpperInvariant(), ReadyFor);
        }

        static void Fresh(Side s) { s.stamina = Breath; s.open = s.winded = s.falls = 0f; s.inRow = 0; s.heavy = false; s.body.Calm(); }

        Rival Against(Foe other, float part)
        {
            float seasoned = Mathf.Clamp01(other.level / 110f);
            var r = new Rival
            {
                foe = other, body = other.Body, weapon = other.weapon, armour = 0.32f * seasoned, number = rivals.Count,
                act = 1.2f + 0.35f * (rivals.Count % 4), around = Random.value < 0.5f ? 1f : -1f, seen = player.actor.Blows
            };
            r.health = r.most = (115f + other.level * 1.5f) * part;
            Fresh(r);
            r.body.haste = Mathf.Lerp(0.82f, 1.05f, Tier);
            r.body.poised = true;
            rivals.Add(r);
            return r;
        }

        /// <summary>Somebody jumps in, against the player. False when it is too late for that.</summary>
        public bool Join(Foe other)
        {
            if (stage != Stage.Ready && stage != Stage.Fight) return false;
            Against(other, Thin);
            wild = true;
            foreach (var r in rivals) if (r.foe is FoeInCrowd turned) turned.grim = true;
            ui.Word($"1 AGAINST {Standing}", 1.3f, Impacts.Red);
            return true;
        }

        /// <summary>For a fight in the middle of a scene: what stands there when it is over. True if the player won. It counts for one bout.</summary>
        public Func<bool, (string small, string big)> Ends;

        /// <summary>Calls it off, for whatever reason.</summary>
        public void Stop(string why)
        {
            if (!On) return;
            bool over = stage == Stage.Over;
            Finish(over ? !won : (bool?)null);
            if (!over && why != null) ui.Gain(why, false);
        }

        void Finish(bool? theirs)
        {
            stage = Stage.None;
            Locked = false;
            leap = slowFor = Close = 0f;
            me.body.Calm();
            foreach (var r in rivals)
            {
                r.body.kneel = r.body.cheer = 0f;
                r.foe.End(r.down ? false : theirs);
            }
            rivals.Clear();
            them = last = null;
            ui.EndDuel();
        }

        // ------------------------------------------------------------ every frame

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static Vector2 Way(Vector3 from, Vector3 to) { var d = Flat(to - from); return d.sqrMagnitude > 1e-6f ? d.normalized : Vector2.up; }
        static float Angle(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
        float Far(Rival r) => Flat(r.foe.At - player.at).magnitude;

        /// <summary>Before anything else moves. In real seconds.</summary>
        public void Breathe(float seconds)
        {
            if (slowFor > 0f) slowFor -= seconds;
            Close = Mathf.MoveTowards(Close, 0f, seconds * 3.2f);
        }

        /// <summary>After the player has moved.</summary>
        public void Tick(float dt, Camera view)
        {
            sparks?.Tick(dt);
            if (!On)
            {
                if (me.body != null) me.body.kneel = Mathf.MoveTowards(me.body.kneel, 0f, dt * 2.2f);
                return;
            }
            // Whoever is gone is out of it, and without anybody left it is over.
            for (int i = rivals.Count - 1; i >= 0; i--)
                if (!rivals[i].foe.Here)
                {
                    if (rivals.Count == 1) { Stop("The bout is off"); return; }
                    if (rivals[i] == last) last = null;
                    bool eyes = rivals[i] == them;
                    rivals.RemoveAt(i);
                    if (eyes) them = rivals[0];
                }
            if (stage != Stage.Over)
            {
                float nearest = float.PositiveInfinity;
                foreach (var r in rivals) if (!r.down) nearest = Mathf.Min(nearest, Far(r));
                if (nearest > (wild ? Chase : Lost) || player.swimming) { Stop(wild ? "You got away" : "You walked away from the bout"); return; }
            }

            time += dt;
            leap -= dt;
            spared -= dt;
            if (streak > 0 && (streakFor -= dt) <= 0f) { streak = taken = 0; ui.Streak(0, 0); }
            foreach (var r in rivals) r.body.poised = stage != Stage.Over && !r.down;
            if (stage == Stage.Ready && time >= ReadyFor) { stage = Stage.Fight; time = 0f; ui.Word("BEGIN", 0.9f); }
            if (stage == Stage.Fight)
            {
                // Both blows of the same moment count, and one swing goes through everybody it reaches.
                bool mine = me.body.Struck && !me.body.Flashing;
                for (int i = 0; i < rivals.Count; i++)
                {
                    var r = rivals[i];
                    if (r.down) continue;
                    bool theirs = r.body.Struck;
                    if (mine) Land(me, r, r);
                    if (theirs && stage == Stage.Fight && !r.down) Land(r, me, r);
                    if (stage != Stage.Fight) break;
                    Rest(r, dt);
                }
                // Whoever was thrown comes down
                for (int i = 0; i < rivals.Count && stage == Stage.Fight; i++) Falls(me, rivals[i]);
                if (stage == Stage.Fight) Falls(last ?? them, me);
                Rest(me, dt);
                Pick(dt);
            }
            foreach (var r in rivals)
                if (r.down && !(stage == Stage.Over && time > OverFor - 0.7f)) r.body.kneel = Mathf.MoveTowards(r.body.kneel, r.body.Shaken ? 0f : 1f, dt * 1.9f);
            if (stage == Stage.Over)
            {
                bool still = time < OverFor - 0.7f;
                if (won) foreach (var r in rivals) { if (!still) r.body.kneel = Mathf.MoveTowards(r.body.kneel, 0f, dt * 1.9f); }
                else
                {
                    me.body.kneel = Mathf.MoveTowards(me.body.kneel, still && !me.body.Shaken ? 1f : 0f, dt * 1.9f);
                    foreach (var r in rivals) if (!r.down) r.body.cheer = Mathf.MoveTowards(r.body.cheer, still && time > 0.6f ? 1f : 0f, dt * 2.5f);
                }
                if (time > OverFor) { Finish(!won); return; }
            }
            int busy = 0;
            foreach (var r in rivals) if (!r.down && (r.body.Attacking || r.chain > 0)) busy++;
            foreach (var r in rivals) Think(r, busy, dt);
            // A hint of when to strike, for those who asked for an easier game.
            bool hint = Tier < 0.5f && Moment == them;
            string held = hand();
            ui.Hold(string.IsNullOrEmpty(held) ? me.body.style.name : Items.Name(held), Mathf.CeilToInt(me.health), Mathf.CeilToInt(me.most));
            ui.Duel(them.foe.name, them.Left, them.stamina / Breath, me.Left, me.stamina / Breath, them.body.Back.position, Locked && stage == Stage.Fight, hint, them.open > 0f, view, them.foe.level, them.foe.level);
            ui.Rest(Standing - (them.down ? 0 : 1));
        }

        void Rest(Side s, float dt)
        {
            s.open -= dt;
            if ((s.winded -= dt) > 0f || s.body.Attacking || s.body.Dodging) return;
            s.stamina = Mathf.Min(Breath, s.stamina + (s.body.guarding ? 16f : 40f) * dt);
        }

        /// <summary>Whoever of them stands nearest, for those who help.</summary>
        public Vector3? Nearest(Vector3 from)
        {
            Vector3? best = null;
            float least = float.MaxValue;
            foreach (var r in rivals)
            {
                if (r.down) continue;
                float far = (r.foe.At - from).sqrMagnitude;
                if (far < least) { least = far; best = r.foe.At; }
            }
            return best;
        }

        /// <summary>A blow of somebody who helps the player. The last one standing is left for the player.</summary>
        public bool Aid(Vector3 from, float heading, float further, float sweep, float hurt)
        {
            if (stage != Stage.Fight) return false;
            foreach (var r in rivals)
            {
                if (r.down || r.body.Untouchable) continue;
                var way = Flat(r.foe.At - from);
                if (way.magnitude > 1.9f + further || way.magnitude > 0.8f && Mathf.Abs(Mathf.DeltaAngle(heading, Angle(way))) > sweep) continue;
                r.health -= hurt * (1f - r.armour) * 0.6f;
                sparks.Hit(Chest(r.foe.At), new Vector3(way.x, 0f, way.y).normalized, Impacts.Cold, 0.2f);
                if (r.body.Attacking) { } else r.body.Flinch(0f, 0.25f);
                if (r.health > 0f) return true;
                if (Standing < 2) { r.health = 1f; return true; }
                r.health = 0f; r.open = 0f; r.down = true; r.chain = 0; r.wards = 0f;
                r.body.guarding = r.body.holding = false;
                ui.Word($"{r.foe.name.ToUpperInvariant()} IS DOWN  \u00b7  {Standing} LEFT", 1.2f, Impacts.Hot);
                Pick(1f);
                return true;
            }
            return false;
        }

        void Slow(float seconds, float to) { slowFor = seconds; slowTo = to; }

        /// <summary>Whoever is that near and on their feet cannot move for so many seconds.</summary>
        /// <returns>Where each of them stands, for as long as it lasts for them.</returns>
        public List<Func<Vector3?>> Binds(Vector3 at, float wide, float seconds)
        {
            var held = new List<Func<Vector3?>>();
            if (stage != Stage.Fight) return held;
            foreach (var r in rivals)
            {
                if (r.down || Flat(r.foe.At - at).magnitude > wide || Mathf.Abs(r.foe.At.y - at.y) > 4f) continue;
                r.bound = seconds;
                r.body.Reel(seconds);
                held.Add(() => On && !r.down && r.bound > 0f && r.foe.Here ? r.foe.At : (Vector3?)null);
            }
            return held;
        }

        /// <summary>Something of the player's went off there. It takes no notice of a guard.</summary>
        public bool Blast(Vector3 at, float wide, float force)
        {
            if (stage != Stage.Fight) return false;
            bool any = false;
            var (grip, matter) = Arms.Of(hand());
            foreach (var r in rivals.ToArray())
            {
                if (r.down || r.body.Untouchable || Flat(r.foe.At - at).magnitude > wide) continue;
                any = true;
                var way = Flat(r.foe.At - at);
                sparks.Hit(Chest(r.foe.At), way.sqrMagnitude > 0.01f ? new Vector3(way.x, 0.4f, way.y).normalized : Vector3.up, Impacts.Hot, 1f);
                r.body.Flinch(0f, 1f);
                r.chain = 0;
                Hurt(me, r, Arms.Bite(grip, matter) * force * Levels.Might(growth.Level - 1), null, Blow.Heavy);
                if (stage != Stage.Fight) break;
            }
            return any;
        }

        // ------------------------------------------------------------ what a blow does

        float Damage(Side by)
        {
            var (grip, matter) = Arms.Of(by == me ? hand() : by.weapon);
            float weight = by == me ? by.body.Force : by.body.Technique is Technique t ? t.force : (by.heavy ? 1.7f : 1f) * (by.body.Combo == 2 ? 1.35f : 1f);
            return Arms.Bite(grip, matter) * (matter == null && them != null ? them.foe.fists : 1f) * weight * (by == me ? Levels.Might(growth.Level - 1) : ((Rival)by).foe.might);
        }

        /// <summary>The way a blade goes through somebody, as seen by whoever holds it.</summary>
        static Vector3 Along(Side by, float heading)
        {
            var turn = Quaternion.Euler(0f, heading, 0f);
            bool thrust = by.body.Grip == Grip.Spear && by.body.Combo < 2;
            return turn * (thrust ? new Vector3(0.15f, -0.1f, 1f) : by.body.Combo switch { 0 => new Vector3(-0.88f, -0.46f, 0.1f), 1 => new Vector3(0.97f, 0.22f, 0.1f), _ => new Vector3(-0.10f, -0.98f, 0.15f) }).normalized;
        }

        /// <summary>The colour of what somebody strikes with, or that of cold air.</summary>
        static Color Shine(Side by) => by.body.Grip == Grip.None ? Impacts.Cold : Color.Lerp(by.body.Wake, Color.white, 0.15f);
        Vector3 Chest(Vector3 feet) => feet + new Vector3(0f, 1.18f, 0f);

        void Land(Side by, Side on, Rival r)
        {
            var foe = r.foe;
            bool mine = by == me;
            Vector3 from = mine ? player.at : foe.At, to = mine ? foe.At : player.at;
            float heading = mine ? player.heading : foe.Heading, facing = mine ? foe.Heading : player.heading;
            var way = Way(from, to);
            if (Far(r) > (by.body.Drill is Drill.None or Drill.Burst or Drill.Hold ? Range(by.body.Grip) + (by.body.Technique?.reach ?? 0f) : 1.9f + by.body.Reaches) || Mathf.Abs(from.y - to.y) > 1.7f || Mathf.Abs(Mathf.DeltaAngle(heading, Angle(way))) > by.body.Sweeps) return;
            if (!mine) { if (spared > 0f) return; last = r; }
            if (on.body.Untouchable)
            {
                // Slipping under a blow gives some breath back.
                if (!mine) { me.stamina = Mathf.Min(Breath, me.stamina + 12f); ui.Word("DODGED", 0.6f, Impacts.Cold); }
                return;
            }
            float hurt = Damage(by);
            var between = Chest(Vector3.Lerp(from, to, 0.62f));
            // From here on: how heavy it is, 0 to 1, and which way it goes.
            float hard = mine || by.body.Technique != null ? by.body.Hardness : Mathf.Clamp01((by.heavy ? 0.8f : 0f) + (by.body.Combo == 2 ? 0.45f : 0f));
            var along = Along(by, heading);
            if (by.body.Technique is Technique { grabs: true } hold) { Throws(by, on, r, hold, hurt, between, along, facing, way); return; }
            if (on.open > 0f && on.body.Shaken)
            {
                on.open = 0f;
                sparks.Hit(between, along, mine ? Impacts.Hot : Impacts.Red, 1f);
                sound(thud, 1f);
                sound(parry, 0.35f);
                Slow(0.16f, 0.15f);
                Close = 1f;
                Hurt(by, on, hurt * Critical, mine ? "OPENING" : null, Blow.Opening);
                on.body.Flinch(by.body.Slant, 1f);
                return;
            }
            if (on.body.Guarded && Mathf.Abs(Mathf.DeltaAngle(facing, Angle(-way))) < 80f)
            {
                if (mine ? r.sharp : on.body.GuardedFor <= ParryWindow)
                {
                    r.sharp = false;
                    sparks.Parry(between);
                    on.body.Jar(0.7f);
                    sound(parry, 0.9f);
                    by.body.Reel(1.5f);
                    by.open = 1.5f;
                    if (!mine) r.chain = 0;
                    if (!mine) me.stamina = Mathf.Min(Breath, me.stamina + 20f);
                    ui.Word(mine ? "PARRIED BY " + foe.name.ToUpperInvariant() : "PARRY", 0.9f, mine ? Impacts.Red : Impacts.Cold);
                    Slow(0.24f, 0.25f);
                    jolt = 0.5f;
                    Close = 0.7f;
                    return;
                }
                bool armed = on.body.Grip != Grip.None;
                sparks.Block(between, along, hard);
                on.body.Jar(0.75f + 0.25f * hard);
                by.body.Bounce();
                sound(clash, 0.6f);
                jolt = 0.25f;
                Tire(on, 6f + hurt * (by.heavy || by.body.Charged > 0.5f || !by.body.Shoots && by.body.Hardness > 0.5f && by.body.Drill != Drill.None ? 1.3f : 0.9f));
                Hurt(by, on, hurt * (armed ? 0.12f : 0.4f), null, Blow.Blocked);
                if (on.stamina > 0f || stage != Stage.Fight) return;
                on.body.Reel(1.3f);
                on.open = 1.3f;
                sparks.Break(between);
                Close = 0.6f;
                ui.Word("GUARD BROKEN", 0.9f, Impacts.Hot);
                return;
            }
            sparks.Hit(between, along, mine ? Shine(by) : Color.Lerp(Shine(by), Impacts.Red, 0.45f), hard);
            sound(thud, 0.8f + 0.2f * hard);
            Slow(0.06f + 0.07f * hard, 0.08f);
            jolt = (mine ? 0.35f : 0.9f) + 0.35f * hard;
            if (mine) Close = Mathf.Max(Close, hard * 0.8f);
            // Somebody in the middle of a swing with something heavy keeps swinging.
            bool steady = (on.body.Grip == Grip.Axe || on.body.Grip == Grip.Scythe) && on.body.Attacking && !on.body.Charging && hurt < 26f;
            if (!steady)
            {
                if (by.body.Technique is Technique { fells: true } low) { on.body.Toss(false); ui.Word(low.name.ToUpperInvariant(), 0.8f, mine ? Impacts.Hot : Impacts.Red); }
                else on.body.Flinch(by.body.Slant, hard);
                if (mine) r.chain = 0;
            }
            on.inRow++;
            by.inRow = 0;
            if (!mine && rivals.Count > 1) spared = Mercy;
            Hurt(by, on, hurt, null, hard > 0.4f ? Blow.Heavy : Blow.Plain);
        }

        /// <summary>A hand on somebody. A guard is no help against that, but whoever saw it coming has their arms in the way.</summary>
        void Throws(Side by, Side on, Rival r, Technique hold, float hurt, Vector3 between, Vector3 along, float facing, Vector2 way)
        {
            bool mine = by == me, front = Mathf.Abs(Mathf.DeltaAngle(facing, Angle(-way))) < 80f;
            if (front && on.open <= 0f && on.body.Guarded && (mine ? r.sharp : on.body.GuardedFor <= ParryWindow))
            {
                r.sharp = false;
                on.body.Jar(0.6f);
                sparks.Block(between, along, 0.3f);
                sound(thud, 0.5f);
                by.body.Reel(0.7f);
                if (!mine) r.chain = 0;
                ui.Word(mine ? "THEY BROKE FREE" : "YOU BROKE FREE", 0.8f, mine ? Impacts.Red : Impacts.Cold);
                return;
            }
            sound(clash, 0.12f);
            sound(swing, 0.7f);
            if (mine) { r.chain = 0; r.wards = 0f; }
            on.body.guarding = on.body.holding = false;
            on.open = 0f;
            on.inRow = 0;
            on.body.Toss(hold.over);
            on.falls = hurt;
            Slow(0.10f, 0.35f);
            Close = Mathf.Max(Close, 0.5f);
            ui.Word(hold.name.ToUpperInvariant(), 0.9f, mine ? Impacts.Hot : Impacts.Red);
        }

        /// <summary>The ground, for whoever was thrown or had their legs taken away.</summary>
        void Falls(Side by, Side on)
        {
            bool lands = on.body.Slammed;
            if (!lands && (on.falls <= 0f || on.body.Felled)) return;
            float hurt = on.falls;
            on.falls = 0f;
            sound(thud, hurt > 0f ? 1f : 0.6f);
            jolt = Mathf.Max(jolt, hurt > 0f ? 1f : 0.35f);
            sparks.Hit(on.body.ground + new Vector3(0f, 0.25f, 0f), Vector3.up, on == me ? Impacts.Red : Impacts.Cold, hurt > 0f ? 0.8f : 0.2f);
            if (hurt <= 0f || on is Rival { down: true }) return;
            Slow(0.12f, 0.12f);
            if (on == me && rivals.Count > 1) spared = Mercy;
            Hurt(by, on, hurt, null, Blow.Heavy);
        }

        void Hurt(Side by, Side on, float raw, string word, Blow how)
        {
            raw *= 1f - on.armour;
            int much = by == me ? Difficulties.DamageDealt(raw) : Difficulties.DamageTaken(raw);
            on.health -= much;
            if (by == me)
            {
                ui.Hurt(on.body.Head.position, much, how);
                if (how != Blow.Blocked) { streak++; taken += much; streakFor = 2.2f; ui.Streak(streak, taken); }
            }
            else
            {
                ui.Pain(much / me.most);
                if (how != Blow.Blocked && streak > 0) { streak = taken = 0; ui.Streak(0, 0); }
            }
            if (word != null) ui.Word(word, 1f, how == Blow.Flash ? Impacts.Cold : Impacts.Hot);
            if (on.health > 0f) return;
            on.health = 0f;
            on.open = 0f;
            on.body.guarding = on.body.holding = false;
            Slow(0.7f, 0.25f);
            Close = 1f;
            if (on is Rival beaten)
            {
                beaten.down = true;
                beaten.chain = 0;
                beaten.wards = 0f;
                int left = Standing;
                if (left > 0)
                {
                    // One less. It gives some heart to whoever has the rest of them to face.
                    me.health = Mathf.Min(me.most, me.health + me.most * Heart);
                    me.stamina = Breath;
                    Slow(0.35f, 0.3f);
                    ui.Word($"{beaten.foe.name.ToUpperInvariant()} IS DOWN  \u00b7  {left} LEFT", 1.4f, Impacts.Hot);
                    Pick(1f);
                    return;
                }
            }
            stage = Stage.Over;
            time = 0f;
            won = by == me;
            me.body.guarding = me.body.holding = false;
            me.open = 0f;
            foreach (var r in rivals) r.body.guarding = r.body.holding = false;
            if (Ends != null) { var (above, main) = Ends(won); ui.Notice(above, main, OverFor - 0.8f); return; }
            // Among friends, with nothing but their hands, each bout is a lesson
            var taught = them.body.style;
            bool lesson = !wild && rivals.Count == 1 && taught != Style.Plain && me.body.Grip == Grip.None && them.body.Grip == Grip.None && !bag.Knows(taught.id);
            if (lesson && bag.Learn(taught.id, won)) { ui.Notice("YOU HAVE LEARNED", taught.name.ToUpperInvariant(), OverFor - 0.4f); return; }
            if (lesson) ui.Gain($"{taught.name}: lesson {bag.Lessons(taught.id)} of {Style.Lessons}");
            string small = won ? wild ? "YOU BEAT THEM OFF" : "THE BOUT IS YOURS" : wild ? "YOU WERE BEATEN" : them.foe.name.ToUpperInvariant() + " WINS";
            ui.Notice(small, won ? rivals.Count > 1 ? $"1 AGAINST {rivals.Count}, AND STILL STANDING" : "WELL FOUGHT" : wild ? rivals.Count > 1 ? $"{rivals.Count} AGAINST ONE" : "THEY WALK AWAY LAUGHING" : "BETTER LUCK NEXT TIME", OverFor - 0.4f);
        }

        // ------------------------------------------------------------ the other one

        void Think(Rival r, int busy, float dt)
        {
            var b = r.body;
            var foe = r.foe;
            Vector2 way = Way(foe.At, player.at), side = new Vector2(way.y, -way.x), go = Vector2.zero;
            float far = Far(r), face = Angle(way), rush = b.Rush, range = Range(b.Grip);
            bool dash = false;
            // Only so many of them strike at the same time.
            bool turn = b.Attacking || r.chain > 0 || busy < 1 + (Tier > 0.45f && Standing > 2 ? 1 : 0) + (Tier > 0.75f && Standing > 5 ? 1 : 0);
            if (stage == Stage.Fight && !r.down) r.act -= dt;

            if (stage == Stage.Over || r.down) { b.guarding = false; if (b.Shaken) { go = -way * rush; dash = rush > 0f; } }
            else if (stage == Stage.Ready) go = way * Mathf.Clamp((far - 3.4f) * 2f, -2.2f, wild ? 5.4f : 2.2f);
            else if (r.bound > 0f)
            {
                // They only sway where they stand
                r.bound -= dt;
                b.guarding = b.holding = r.sharp = false;
                r.wards = r.chain = 0;
                r.act = Mathf.Max(r.act, 0.5f);
                r.seen = me.body.Blows;
                if (!b.Shaken) b.Reel(Mathf.Max(r.bound, 0.3f));
            }
            else if (b.Dodging) { go = r.aside * rush; dash = true; if (b.Rolling) face = Angle(r.aside); }
            else if (b.Shaken && r.inRow >= 4 && me.body.Grip == Grip.None && r.stamina > 0f && b.Nimble)
            {
                // Fists are quicker than anybody gets over them. After a few they get out of the way, or nobody would ever strike back
                r.inRow = 0;
                if (Random.value < 0.6f) Evade(r, -way, false); else Evade(r, (side * r.around - way * 0.3f).normalized, true);
                r.act = Mathf.Min(r.act, 0.4f);
            }
            else if (b.Shaken) { b.guarding = false; go = -way * rush; dash = rush > 0f; r.chain = 0; }
            else
            {
                float skill = Mathf.Clamp(0.10f + 0.70f * Tier + 0.15f * foe.level / 110f + foe.wit, 0.05f, 0.92f), fury = Mathf.Clamp01(0.28f + 0.70f * Tier + foe.fire);
                // With several of them, each one leaves some of the watching to the others.
                if (rivals.Count > 1) skill *= r == them ? 0.8f : 0.45f;
                if ((r.wards -= dt) <= 0f) r.sharp = false;
                React(r, far, side, way, skill, dt);
                if (b.Dodging) { foe.Go(r.aside * b.Rush, true, face, dt); return; }
                b.guarding = r.wards > 0f && !b.Attacking;

                if (b.Attacking)
                {
                    if (rush > 0f && far > 1.2f) { go = way * rush; dash = true; }
                    if (r.chain > 0 && far < range + 1.2f && r.stamina > 0f && b.Attack(Tell * (b.Grip == Grip.None ? 0.15f : 0.4f))) Swung(r, false);
                }
                else
                {
                    r.chain = 0;
                    if (r.act <= 0f && r.stamina > 18f && r.wards <= 0f && turn)
                    {
                        if (far > range - 0.1f) go = way * (far > 4.5f ? 5.4f : 3.9f);
                        else
                        {
                            bool heavy = Random.value < (me.body.guarding ? 0.45f : 0.16f);
                            r.chain = heavy ? 1 : 1 + (Random.value < 0.35f + fury * 0.6f ? 1 : 0) + (Random.value < fury ? 1 : 0);
                            // Fists are quick, and there is more than one thing to do with two hands
                            bool bare = b.Grip == Grip.None, takes = bare && Random.value < (me.body.guarding ? 0.55f : 0.07f);
                            if (takes) { r.chain = 1; heavy = false; }
                            else if (bare && !heavy) r.chain += Random.value < 0.5f ? 2 : 1;
                            if (takes ? b.Seizes(Tell) : bare && heavy ? b.Swings(0.55f + Tell) : b.Attack(heavy ? 0.55f + Tell : Tell)) Swung(r, heavy); else r.chain = 0;
                        }
                    }
                    else
                    {
                        // Round and round, just out of reach, sometimes with the guard up.
                        if ((r.circle -= dt) <= 0f)
                        {
                            r.circle = Random.Range(0.9f, 2.3f);
                            if (Random.value < 0.4f) r.around = -r.around;
                            if (far < 4f && Random.value < skill * 0.6f) r.wards = Random.Range(0.5f, 1.1f);
                        }
                        float want = Mathf.Max(Range(me.body.Grip), range) + 0.75f + (rivals.Count > 1 && r != them ? 0.8f + 0.7f * (r.number % 3) : 0f);
                        // Whoever comes running, runs.
                        go = way * Mathf.Clamp((far - want) * 2.2f, -2.4f, far > want + 4f ? 6.2f : 3.6f) + side * (r.around * 1.35f);
                        if (r.wards > 0f) go *= 0.5f;
                        go += Room(r) * 2.4f;
                    }
                }
            }
            if (go != Vector2.zero && bars(foe.At, foe.At + new Vector3(go.x, 0f, go.y).normalized * 0.6f)) { go = Vector2.zero; r.around = -r.around; }
            foe.Go(go, dash, face, dt);
        }

        /// <summary>Away from the others on their side, so that they come from all around and not one behind the other.</summary>
        Vector2 Room(Rival r)
        {
            var push = Vector2.zero;
            foreach (var o in rivals)
            {
                if (o == r || o.down) continue;
                var off = Flat(r.foe.At - o.foe.At);
                float far = off.magnitude;
                if (far < 2.6f) push += (far > 0.01f ? off / far : new Vector2(r.around, 0f)) * (1f - far / 2.6f);
            }
            return push;
        }

        /// <summary>Seconds that they draw back before the first blow.</summary>
        static float Tell => Mathf.Lerp(0.50f, 0.20f, Tier);

        void Swung(Rival r, bool heavy)
        {
            r.chain--;
            r.heavy = heavy;
            Tire(r, Cost(r.body) * (heavy && r.body.Technique == null ? 1.6f : 1f));
            r.inRow = 0;
            r.act = Mathf.Lerp(2.1f, 0.65f, Mathf.Clamp01(0.28f + 0.70f * Tier + r.foe.fire)) * Random.Range(0.7f, 1.35f);
            sound(swing, heavy ? 0.6f : 0.4f);
        }

        /// <summary>What they do about the player's blows. How often they see one coming follows from the difficulty, their level and who they are.</summary>
        void React(Rival r, float far, Vector2 side, Vector2 way, float skill, float dt)
        {
            var b = r.body;
            bool near = far < Range(me.body.Grip) + 0.9f;
            if (r.inRow >= 3 && r.stamina > 0f) { r.inRow = 0; Evade(r, -way, false); return; }
            if (me.body.Charging && near && Random.value < skill * 2.2f * dt) { if (Random.value < 0.6f) Evade(r, -way, false); else r.act = 0f; return; }
            if (me.body.Blows == r.seen) return;
            r.seen = me.body.Blows;
            if (!near || b.Attacking || Random.value > skill) return;
            if (me.body.Technique is Technique { grabs: true })
            {
                // A guard alone is no help now
                if (Random.value < 0.5f) Evade(r, -way, false); else { r.sharp = true; r.wards = 0.7f; }
                return;
            }
            r.sharp = Tier > 0.5f && Random.value < 0.10f + 0.25f * Tier;
            if (!r.sharp && r.stamina > 30f && Random.value < 0.45f) { if (Random.value < 0.5f) Evade(r, -way, false); else Evade(r, (side * r.around + way * 0.35f).normalized, true); }
            else r.wards = Random.Range(0.55f, 0.95f);
        }

        void Evade(Rival r, Vector2 where, bool roll)
        {
            if (!r.body.Dodge(roll)) return;
            r.aside = where;
            r.wards = 0f;
            r.chain = 0;
            Tire(r, roll ? RollCost : HopCost);
            r.act = Mathf.Min(r.act, Random.Range(0.25f, 0.9f));
        }
    }
}
