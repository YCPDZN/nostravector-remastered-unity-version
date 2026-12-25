using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// A friendly fight between the player and somebody who agreed to it. Both have health and stamina, and the same moves: three quick
    /// blows, a heavy one that is held back first, a guard, a roll and a hop. A guard raised just in time knocks a blow aside and leaves
    /// its owner open. A blow struck in the moment before the other one lands goes straight through them. Whoever has nothing left goes
    /// down on one knee; nobody is hurt, and only the experience goes into the save.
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
            public float Left => Mathf.Clamp01(health / most);
        }

        public const float Breath = 100f, RollCost = 20f, HopCost = 13f;
        const float ReadyFor = 1.8f, OverFor = 3.6f, Lost = 17f, Critical = 2.2f, Through = 2.6f;

        readonly Planet planet;
        readonly Explorer player;
        readonly FrontierView ui;
        readonly Belongings bag;
        readonly Growth growth;
        readonly Func<string> hand;
        readonly Action<AudioClip, float> sound;
        readonly AudioClip clash = Sounds.Clash(), parry = Sounds.Parry(), thud = Sounds.Thud(), flash = Sounds.Flash(), swing = Sounds.Swing();
        readonly Side me = new Side(), them = new Side();
        Foe foe;
        Impacts sparks;
        Stage stage;
        float time, slowFor, slowTo = 1f, act, circle, around, wards, leap;
        int seen, chain;
        bool sharp, won;
        Vector2 aside, leaping;

        public Bout(Planet planet, Explorer player, FrontierView ui, Belongings bag, Growth growth, Func<string> hand, Action<AudioClip, float> sound)
        {
            this.planet = planet; this.player = player; this.ui = ui; this.bag = bag; this.growth = growth; this.hand = hand; this.sound = sound;
        }

        // ------------------------------------------------------------ for the player's side

        public bool On => stage != Stage.None;
        public bool Fighting => stage == Stage.Fight;
        public bool Over => stage == Stage.Over;
        /// <summary>Once it is over: the player won.</summary>
        public bool Won => won;
        /// <summary>The level of the other one.</summary>
        public int Level => foe?.level ?? 1;
        /// <summary>How much health the player and the other one have left, 0 to 1.</summary>
        public float Mine => me.Left;
        public float Theirs => them.Left;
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
        public Vector3 Target => foe.At;
        /// <summary>Enough breath for a blow or a roll, and nothing in the way.</summary>
        public bool Able => stage != Stage.Over && me.stamina > 0f;
        /// <summary>Beaten: they stay where they are.</summary>
        public bool Down => stage == Stage.Over && !won;
        /// <summary>While a flash counter carries the player through, how fast.</summary>
        public Vector2? Leap => leap > 0f ? leaping : (Vector2?)null;
        /// <summary>Away from the other one, for whoever is knocked back.</summary>
        public Vector2 Back => -Way(me.body.ground, foe.At);

        public void Toggle() => Locked = !Locked;

        public void Spend(float breath)
        {
            if (stage != Stage.Fight) return;
            Tire(me, breath);
        }

        static void Tire(Side s, float breath) { s.stamina = Mathf.Max(0f, s.stamina - breath); s.winded = 0.55f; }

        /// <summary>What a plain blow costs.</summary>
        public static float Cost(Grip grip) => grip switch { Grip.None => 9f, Grip.Axe => 17f, Grip.Scythe => 18f, Grip.Naginata => 14f, _ => 12f };

        /// <summary>How close two people have to be for a blow to land.</summary>
        static float Range(Grip grip) => 1.38f + Arms.Reach(grip) * 1.35f;

        // The easier the game, the longer these moments last, and the slower the other one draws back.
        static float Tier => (int)Difficulties.Current / 5f;
        static float FlashWindow => Mathf.Lerp(0.36f, 0.15f, Tier);
        static float ParryWindow => Mathf.Lerp(0.30f, 0.13f, Tier);

        /// <summary>The blow of the other one is about to land: this is the moment.</summary>
        bool Moment => stage == Stage.Fight && foe.Body.ToHit < FlashWindow && Far < Range(them.body.Grip) + 1.1f;

        /// <summary>Strikes through somebody who is about to strike. False when this is not the moment.</summary>
        public bool TryFlash()
        {
            if (!Moment || me.body.Shaken || me.body.Attacking || me.body.Dodging) return false;
            var way = Way(player.at, foe.At);
            leap = PrologueActor.FlashLeap;
            leaping = (way * (Far + 1.5f) + new Vector2(way.y, -way.x) * 0.55f) / leap;
            me.body.Flash();
            Tire(me, 6f);
            sound(flash, 0.9f);
            sparks.Hit(Chest(foe.At), Along(me, player.heading), Impacts.Cold, 1f);
            Hurt(me, them, Damage(me) * Through, "FLASH COUNTER", Blow.Flash);
            them.body.Reel(1.25f);
            Close = 1f;
            Slow(0.55f, 0.20f);
            ui.Flare();
            return true;
        }

        // ------------------------------------------------------------ beginning and end

        public void Begin(Foe other)
        {
            foe = other;
            float seasoned = Mathf.Clamp01(other.level / 110f);
            me.body = player.actor;
            me.armour = Mathf.Clamp01(bag.Guard / 100f);
            them.body = other.Body;
            them.weapon = other.weapon;
            them.armour = 0.32f * seasoned;
            me.health = me.most = Levels.Health(growth.Level);
            them.health = them.most = 115f + other.level * 1.5f;
            foreach (var s in new[] { me, them }) { s.stamina = Breath; s.open = s.winded = 0f; s.inRow = 0; s.heavy = false; s.body.Calm(); }
            them.body.haste = Mathf.Lerp(0.82f, 1.05f, Tier);
            stage = Stage.Ready;
            time = 0f;
            act = 1.2f; chain = 0; wards = circle = leap = slowFor = 0f;
            seen = player.actor.Blows;
            around = Random.value < 0.5f ? 1f : -1f;
            Locked = true;
            won = sharp = false;
            streak = taken = 0; streakFor = Close = 0f;
            them.body.poised = true;
            if (sparks == null) sparks = Impacts.Begin();
            ui.Notice("SPARRING WITH", other.name.ToUpperInvariant(), ReadyFor);
        }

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
            them.body.kneel = them.body.cheer = 0f;
            foe.End(theirs);
            foe = null;
            ui.EndDuel();
        }

        // ------------------------------------------------------------ every frame

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static Vector2 Way(Vector3 from, Vector3 to) { var d = Flat(to - from); return d.sqrMagnitude > 1e-6f ? d.normalized : Vector2.up; }
        static float Angle(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
        float Far => Flat(foe.At - player.at).magnitude;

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
            if (!foe.Here) { Stop("The bout is off"); return; }
            if (stage != Stage.Over && (Far > Lost || player.swimming)) { Stop("You walked away from the bout"); return; }

            time += dt;
            leap -= dt;
            if (streak > 0 && (streakFor -= dt) <= 0f) { streak = taken = 0; ui.Streak(0, 0); }
            them.body.poised = stage != Stage.Over;
            if (stage == Stage.Ready && time >= ReadyFor) { stage = Stage.Fight; time = 0f; ui.Word("BEGIN", 0.9f); }
            if (stage == Stage.Fight)
            {
                // Both blows of the same moment count.
                bool mine = me.body.Struck && !me.body.Flashing, theirs = them.body.Struck;
                if (mine) Land(me, them);
                if (theirs && stage == Stage.Fight) Land(them, me);
                Rest(me, dt);
                Rest(them, dt);
            }
            if (stage == Stage.Over)
            {
                var (loser, winner) = won ? (them, me) : (me, them);
                bool still = time < OverFor - 0.7f;
                loser.body.kneel = Mathf.MoveTowards(loser.body.kneel, still && !loser.body.Shaken ? 1f : 0f, dt * 1.9f);
                if (winner == them) winner.body.cheer = Mathf.MoveTowards(winner.body.cheer, still && time > 0.6f ? 1f : 0f, dt * 2.5f);
                if (time > OverFor) { Finish(!won); return; }
            }
            Think(dt);
            // A hint of when to strike, for those who asked for an easier game.
            bool hint = Tier < 0.5f && Moment;
            string held = hand();
            ui.Hold(string.IsNullOrEmpty(held) ? "Bare hands" : Items.Name(held), Mathf.CeilToInt(me.health), Mathf.CeilToInt(me.most));
            ui.Duel(foe.name, them.Left, them.stamina / Breath, me.Left, me.stamina / Breath, them.body.Back.position, Locked && stage == Stage.Fight, hint, them.open > 0f, view, foe.level, foe.level);
        }

        void Rest(Side s, float dt)
        {
            s.open -= dt;
            if ((s.winded -= dt) > 0f || s.body.Attacking || s.body.Dodging) return;
            s.stamina = Mathf.Min(Breath, s.stamina + (s.body.guarding ? 16f : 40f) * dt);
        }

        void Slow(float seconds, float to) { slowFor = seconds; slowTo = to; }

        // ------------------------------------------------------------ what a blow does

        float Damage(Side by)
        {
            var (grip, matter) = Arms.Of(by == me ? hand() : by.weapon);
            float weight = by == me ? 1f + 1.15f * by.body.Charged : by.heavy ? 1.7f : 1f;
            return Arms.Bite(grip, matter) * weight * (by.body.Combo == 2 ? 1.35f : 1f) * (by == me ? Levels.Might(growth.Level - 1) : foe.might);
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

        void Land(Side by, Side on)
        {
            bool mine = by == me;
            Vector3 from = mine ? player.at : foe.At, to = mine ? foe.At : player.at;
            float heading = mine ? player.heading : foe.Heading, facing = mine ? foe.Heading : player.heading;
            var way = Way(from, to);
            if (Far > Range(by.body.Grip) || Mathf.Abs(from.y - to.y) > 1.7f || Mathf.Abs(Mathf.DeltaAngle(heading, Angle(way))) > Arms.Sweep(by.body.Grip)) return;
            if (on.body.Untouchable)
            {
                // Slipping under a blow gives some breath back.
                if (!mine) { me.stamina = Mathf.Min(Breath, me.stamina + 12f); ui.Word("DODGED", 0.6f, Impacts.Cold); }
                return;
            }
            float hurt = Damage(by);
            var between = Chest(Vector3.Lerp(from, to, 0.62f));
            // From here on: how heavy it is, 0 to 1, and which way it goes.
            float hard = Mathf.Clamp01((mine ? by.body.Charged : by.heavy ? 0.8f : 0f) + (by.body.Combo == 2 ? 0.45f : 0f));
            var along = Along(by, heading);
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
                if (mine ? sharp : on.body.GuardedFor <= ParryWindow)
                {
                    sharp = false;
                    sparks.Parry(between);
                    on.body.Jar(0.7f);
                    sound(parry, 0.9f);
                    by.body.Reel(1.5f);
                    by.open = 1.5f;
                    chain = 0;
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
                Tire(on, 6f + hurt * (by.heavy || by.body.Charged > 0.5f ? 1.3f : 0.9f));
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
            if (!steady) { on.body.Flinch(by.body.Slant, hard); if (on == them) chain = 0; }
            on.inRow++;
            by.inRow = 0;
            Hurt(by, on, hurt, null, hard > 0.4f ? Blow.Heavy : Blow.Plain);
        }

        void Hurt(Side by, Side on, float raw, string word, Blow how)
        {
            raw *= 1f - on.armour;
            int much = by == me ? Difficulties.DamageDealt(raw) : Difficulties.DamageTaken(raw);
            on.health -= much;
            if (by == me)
            {
                ui.Hurt(them.body.Head.position, much, how);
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
            stage = Stage.Over;
            time = 0f;
            won = by == me;
            foreach (var s in new[] { me, them }) { s.body.guarding = s.body.holding = false; s.open = 0f; }
            Slow(0.7f, 0.25f);
            Close = 1f;
            ui.Notice(won ? "THE BOUT IS YOURS" : foe.name.ToUpperInvariant() + " WINS", won ? "WELL FOUGHT" : "BETTER LUCK NEXT TIME", OverFor - 0.4f);
        }

        // ------------------------------------------------------------ the other one

        void Think(float dt)
        {
            var b = them.body;
            Vector2 way = Way(foe.At, player.at), side = new Vector2(way.y, -way.x), go = Vector2.zero;
            float far = Far, face = Angle(way), rush = b.Rush, range = Range(b.Grip);
            bool dash = false;
            if (stage == Stage.Fight) act -= dt;

            if (stage == Stage.Over) { b.guarding = false; if (b.Shaken) { go = -way * rush; dash = rush > 0f; } }
            else if (stage == Stage.Ready) go = way * Mathf.Clamp((far - 3.4f) * 2f, -2.2f, 2.2f);
            else if (b.Dodging) { go = aside * rush; dash = true; if (b.Rolling) face = Angle(aside); }
            else if (b.Shaken) { b.guarding = false; go = -way * rush; dash = rush > 0f; chain = 0; }
            else
            {
                float skill = Mathf.Clamp(0.10f + 0.70f * Tier + 0.15f * foe.level / 110f + foe.wit, 0.05f, 0.92f), fury = Mathf.Clamp01(0.28f + 0.70f * Tier + foe.fire);
                if ((wards -= dt) <= 0f) sharp = false;
                React(far, side, way, skill, dt);
                if (b.Dodging) { foe.Go(aside * b.Rush, true, face, dt); return; }
                b.guarding = wards > 0f && !b.Attacking;

                if (b.Attacking)
                {
                    if (rush > 0f && far > 1.2f) { go = way * rush; dash = true; }
                    if (chain > 0 && far < range + 1.2f && them.stamina > 0f && b.Attack(Tell * 0.4f)) Swung(false);
                }
                else
                {
                    chain = 0;
                    if (act <= 0f && them.stamina > 18f && wards <= 0f)
                    {
                        if (far > range - 0.1f) go = way * (far > 4.5f ? 5.4f : 3.9f);
                        else
                        {
                            bool heavy = Random.value < (me.body.guarding ? 0.45f : 0.16f);
                            chain = heavy ? 1 : 1 + (Random.value < 0.35f + fury * 0.6f ? 1 : 0) + (Random.value < fury ? 1 : 0);
                            if (b.Attack(heavy ? 0.55f + Tell : Tell)) Swung(heavy); else chain = 0;
                        }
                    }
                    else
                    {
                        // Round and round, just out of reach, sometimes with the guard up.
                        if ((circle -= dt) <= 0f)
                        {
                            circle = Random.Range(0.9f, 2.3f);
                            if (Random.value < 0.4f) around = -around;
                            if (far < 4f && Random.value < skill * 0.6f) wards = Random.Range(0.5f, 1.1f);
                        }
                        float want = Mathf.Max(Range(me.body.Grip), range) + 0.75f;
                        go = way * Mathf.Clamp((far - want) * 2.2f, -2.4f, 3.6f) + side * (around * 1.35f);
                        if (wards > 0f) go *= 0.5f;
                    }
                }
            }
            // Not into the sea and not over an edge.
            if (go != Vector2.zero)
            {
                var next = foe.At + new Vector3(go.x, 0f, go.y).normalized * 0.6f;
                float ground = planet.Height(next.x, next.z);
                if (ground < Planet.SeaLevel(next.x, next.z) - 0.4f || foe.At.y - ground > 2.5f) { go = Vector2.zero; around = -around; }
            }
            foe.Go(go, dash, face, dt);
        }

        /// <summary>Seconds that they draw back before the first blow.</summary>
        static float Tell => Mathf.Lerp(0.50f, 0.20f, Tier);

        void Swung(bool heavy)
        {
            chain--;
            them.heavy = heavy;
            Tire(them, Cost(them.body.Grip) * (heavy ? 1.6f : 1f));
            them.inRow = 0;
            act = Mathf.Lerp(2.1f, 0.65f, Mathf.Clamp01(0.28f + 0.70f * Tier + foe.fire)) * Random.Range(0.7f, 1.35f);
            sound(swing, heavy ? 0.6f : 0.4f);
        }

        /// <summary>What they do about the player's blows. How often they see one coming follows from the difficulty, their level and who they are.</summary>
        void React(float far, Vector2 side, Vector2 way, float skill, float dt)
        {
            var b = them.body;
            bool near = far < Range(me.body.Grip) + 0.9f;
            if (them.inRow >= 3 && them.stamina > 0f) { them.inRow = 0; Evade(-way, false); return; }
            if (me.body.Charging && near && Random.value < skill * 2.2f * dt) { if (Random.value < 0.6f) Evade(-way, false); else act = 0f; return; }
            if (me.body.Blows == seen) return;
            seen = me.body.Blows;
            if (!near || b.Attacking || Random.value > skill) return;
            sharp = Tier > 0.5f && Random.value < 0.10f + 0.25f * Tier;
            if (!sharp && them.stamina > 30f && Random.value < 0.45f) { if (Random.value < 0.5f) Evade(-way, false); else Evade((side * around + way * 0.35f).normalized, true); }
            else wards = Random.Range(0.55f, 0.95f);
        }

        void Evade(Vector2 where, bool roll)
        {
            if (!them.body.Dodge(roll)) return;
            aside = where;
            wards = 0f;
            chain = 0;
            Tire(them, roll ? RollCost : HopCost);
            act = Mathf.Min(act, Random.Range(0.25f, 0.9f));
        }
    }
}
