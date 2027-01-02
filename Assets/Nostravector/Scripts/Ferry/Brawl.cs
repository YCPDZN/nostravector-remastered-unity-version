using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>What the player does with their fists in this frame.</summary>
    public struct Fists
    {
        /// <summary>Right and away from the camera, at most 1 long.</summary>
        public Vector2 move;
        public bool punch, upper, grab, rage, block;
    }

    /// <summary>
    /// A fist fight in a small room, as in the browser game: Orion Mascar, whom the player plays for as long as it lasts, against Daniel Brown.
    /// Three punches in a row, an uppercut, a grab that ends on the floor, a block, and one big move once the rage is full. It moves the two
    /// bodies, decides what lands and looks after the camera. Who shouts what about it, and what comes of it, is in Cantina.cs.
    /// </summary>
    public class Brawl
    {
        enum State { Idle, Punch, Upper, Grab, Rage, Hit, Down, Held }

        class Fighter
        {
            public PrologueActor body;
            public bool mine;
            public Vector2 at;
            public float yaw, health, most, time, stun, next, pace, stray, lift, fallen, spun;
            public State state;
            public bool done, slammed, blocking, warned;
            /// <summary>Punches in a row, and for how long the next one still counts to them.</summary>
            public int chain;
            public float chaining;
            public State? wanted;
            public float wantedFor;
            public bool Free => state == State.Idle;
        }

        const float Close = 0.86f, Lift = 1.70f;
        const float UpperLasts = 0.72f, UpperHits = 0.40f, GrabLasts = 1.7f, GrabHits = 0.30f, RageLasts = 3.0f, RageHits = 0.45f;
        public const float OrionHealth = 140f, DanielHealth = 230f;

        readonly Fighter orion, daniel;
        readonly Func<Vector2, Vector2> clear;
        readonly Action<AudioClip, float> sound;
        readonly AudioClip swing = Sounds.Swing(), thud = Sounds.Thud(), smash = Sounds.Smash(), clash = Sounds.Clash();
        Vector2 middle, eyeAt;
        readonly float room;
        float floor, rage, slow, tempo = 1f, side = 1f, over;
        Vector3 eye, focus;
        bool placed, told;

        /// <summary>Something for the crowd to shout about: one of the kinds in Cantina.cs, and whether it cannot wait.</summary>
        public Action<string, bool> Shout;
        /// <summary>A blow landed there: how hard, from 0 to 1.</summary>
        public Action<Vector3, float> Landed;
        /// <summary>Punches in a row that have landed.</summary>
        public Action<int> Combo;
        public Action<string, float> Word;

        /// <summary>Somebody lies on the floor for good.</summary>
        public bool Over { get; private set; }
        public bool Won { get; private set; }
        /// <summary>The slow turn around whoever lies there is over too.</summary>
        public bool Finished => Over && over > 4.2f;
        public float Mine => orion.health / orion.most;
        public float Theirs => daniel.health / daniel.most;
        public float Fury => rage / 100f;
        public (Vector3 eye, Vector3 focus, float angle) Shot => (eye, focus, 58f);
        /// <summary>How fast time passes.</summary>
        public float Tempo => tempo;
        /// <summary>For the camera: how hard something just hit. It is told once.</summary>
        public float TakeJolt() { float j = jolt; jolt = 0f; return j; }
        float jolt;
        Vector3 Floor(Vector2 p, float up = 0f) => new Vector3(p.x, floor + up, p.y);

        /// <param name="middle">Of the ring, on the floor.</param>
        /// <param name="room">How far they get from it.</param>
        /// <param name="clear">Keeps somebody out of the furniture.</param>
        public Brawl(PrologueActor orion, PrologueActor daniel, Vector3 orionAt, Vector3 danielAt, Vector3 middle, float room, Func<Vector2, Vector2> clear, Action<AudioClip, float> sound)
        {
            this.middle = Flat(middle); floor = middle.y; this.room = room; this.clear = clear; this.sound = sound;
            this.orion = new Fighter { body = orion, mine = true, at = Flat(orionAt), health = OrionHealth, most = OrionHealth };
            this.daniel = new Fighter { body = daniel, at = Flat(danielAt), health = DanielHealth, most = DanielHealth, next = 1.3f };
            foreach (var f in new[] { this.orion, this.daniel })
            {
                f.body.Wield(null);
                f.body.Calm();
                f.body.kneel = f.body.hunch = f.body.sway = f.body.supine = f.body.collapse = f.body.raise = f.body.lunge = f.body.cheer = f.body.headPitch = f.body.headYaw = 0f;
                f.body.leftArm.much = f.body.rightArm.much = 0f;
                f.body.swimming = f.body.airborne = false;
            }
            orion.style = Style.Get("boxing");
            daniel.haste = 0.86f;
            orion.haste = 1.12f;
            this.orion.yaw = Angle(this.daniel.at - this.orion.at);
            this.daniel.yaw = Angle(this.orion.at - this.daniel.at);
        }

        /// <summary>The scene was laid against another place.</summary>
        public void Shift(Func<Vector3, Vector3> move)
        {
            Vector3 m = move(Floor(middle)), a = move(Floor(orion.at)), b = move(Floor(daniel.at));
            middle = Flat(m); floor = m.y; orion.at = Flat(a); daniel.at = Flat(b); eye = move(eye); focus = move(focus);
        }

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Angle(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
        static Vector2 Way(float degrees) => new Vector2(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));
        static float Part(float t, float from, float to) => Mathf.Clamp01((t - from) / (to - from));
        static float Smooth(float t, float from, float to) => Mathf.SmoothStep(0f, 1f, Part(t, from, to));
        float Far => (orion.at - daniel.at).magnitude;
        Fighter Other(Fighter f) => f == orion ? daniel : orion;

        // ------------------------------------------------------------ every frame

        public void Tick(float dt, Fists fists)
        {
            if (slow > 0f && (slow -= dt) <= 0f) tempo = 1f;
            float real = dt;
            dt *= tempo;
            if (!Over)
            {
                Play(fists, dt);
                Think(dt);
            }
            foreach (var f in new[] { orion, daniel }) Step(f, dt);
            foreach (var f in new[] { orion, daniel }) Pose(f, dt);
            if (Over) over += real;
            Look(real);
        }

        // ------------------------------------------------------------ the player's side

        void Play(Fists k, float dt)
        {
            var f = orion;
            var ask = k.rage ? State.Rage : k.grab ? State.Grab : k.upper ? State.Upper : k.punch ? State.Punch : (State?)null;
            if (ask != null) { f.wanted = ask; f.wantedFor = 0.35f; }
            if ((f.wantedFor -= dt) <= 0f) f.wanted = null;
            f.blocking = k.block && f.Free;
            f.pace = 0f;
            if (f.state == State.Punch && f.wanted == State.Punch && f.body.Attack()) { f.wanted = null; f.chain++; f.done = false; f.time = 0f; sound(swing, 0.4f); return; }
            if (!f.Free) return;
            if (f.wanted is State now)
            {
                if (now == State.Rage && rage < 100f) { f.wanted = null; Word?.Invoke("NOT ANGRY ENOUGH YET", 0.8f); }
                else if (Begin(f, now)) { if (now == State.Rage) rage = 0f; f.wanted = null; return; }
            }
            if (f.blocking || k.move.sqrMagnitude < 0.02f) return;
            var ahead = (f.at - eyeAt).normalized;
            var way = ahead * k.move.y + new Vector2(ahead.y, -ahead.x) * k.move.x;
            Go(f, Vector2.ClampMagnitude(way, 1f) * 2.9f, dt);
        }

        bool Begin(Fighter f, State what)
        {
            if (what == State.Punch)
            {
                if (!f.body.Attack()) return false;
                f.chain = f.chaining > 0f ? f.chain + 1 : 0;
            }
            else f.chain = 0;
            f.state = what;
            f.time = 0f;
            f.done = f.slammed = false;
            if (what != State.Rage) sound(swing, 0.4f);
            return true;
        }

        void Go(Fighter f, Vector2 speed, float dt)
        {
            Shove(f, speed * dt);
            f.pace = speed.magnitude;
            f.stray = Mathf.DeltaAngle(f.yaw, Angle(speed));
        }

        /// <summary>Never out of the ring, into a table, or through each other.</summary>
        void Shove(Fighter f, Vector2 by)
        {
            var to = clear(f.at + by);
            var off = to - middle;
            if (off.magnitude > room) to = middle + off.normalized * room;
            var other = Other(f);
            var gap = to - other.at;
            if (other.state != State.Down && other.state != State.Held && gap.magnitude < Close) to = other.at + (gap.sqrMagnitude > 1e-4f ? gap.normalized : Way(f.yaw + 180f)) * Close;
            f.at = to;
        }

        // ------------------------------------------------------------ Daniel's side

        /// <summary>He closes in, jabs, throws both fists now and then, and gets his arms up when he sees it coming.</summary>
        void Think(float dt)
        {
            Fighter f = daniel, o = orion;
            f.pace = 0f;
            f.chaining -= dt;
            if (f.state == State.Punch && f.chain > 0 && Far < 1.6f && f.body.Attack(0.12f)) { f.chain--; f.done = false; f.time = 0f; sound(swing, 0.35f); return; }
            if (!f.Free) { f.blocking = false; return; }
            float hard = (int)Difficulties.Current / 5f, left = f.health / f.most;
            bool threat = (o.state == State.Punch || o.state == State.Upper) && !o.done && Far < 1.8f;
            if (threat && !f.warned) { f.warned = true; if (Random.value < 0.14f + 0.18f * hard + (1f - left) * 0.22f) f.stun = 0.55f; }
            if (!threat) f.warned = false;
            f.stun -= dt;
            f.blocking = f.stun > 0f;
            if (f.blocking) return;
            var way = (o.at - f.at).normalized;
            f.next -= dt;
            if (Far > 1.32f) Go(f, way * 2.1f, dt);
            else if (Mathf.Sin(Time.time * 0.9f) > 0.55f) Go(f, new Vector2(way.y, -way.x) * 1.0f, dt);
            if (Far > 1.5f || f.next > 0f || o.state == State.Down || o.state == State.Held) return;
            if (!f.body.Attack(Mathf.Lerp(0.30f, 0.10f, hard))) return;
            f.state = State.Punch;
            f.time = 0f;
            f.done = false;
            float r = Random.value;
            f.chain = r < 0.45f ? 0 : r < 0.80f ? 1 : 2;
            f.next = Random.Range(1.5f, 2.4f) * Mathf.Lerp(1.15f, 0.65f, hard);
            sound(swing, 0.35f);
        }

        // ------------------------------------------------------------ what every move does

        void Step(Fighter f, float dt)
        {
            var o = Other(f);
            f.time += dt;
            if (f.mine) f.chaining -= dt;
            switch (f.state)
            {
                case State.Punch:
                    if (f.body.Struck && !f.done)
                    {
                        f.done = true;
                        int blow = f.body.Combo;
                        float hard = f.body.Technique?.hard ?? 0f;
                        // His fists carry him a little further in.
                        Shove(f, Way(f.yaw) * 0.14f);
                        if (Reaches(f, 1.52f)) Land(f, o, f.mine ? 5.8f * (f.body.Technique?.force ?? 1f) + (blow == 2 ? 4f : 0f) : new[] { 5f, 7f, 14f }[blow], blow == 2 || f.mine && hard > 0.21f, false);
                    }
                    if (!f.body.Attacking) { f.state = State.Idle; f.chaining = 0.45f; }
                    break;
                case State.Upper:
                    if (!f.done && f.time >= UpperHits) { f.done = true; sound(swing, 0.5f); if (Reaches(f, 1.45f)) Land(f, o, 18f, true, true); }
                    if (f.time >= UpperLasts) f.state = State.Idle;
                    break;
                case State.Grab:
                case State.Rage:
                {
                    bool big = f.state == State.Rage;
                    float lasts = big ? RageLasts : GrabLasts, u = f.time / lasts;
                    if (!f.done && f.time >= (big ? RageHits : GrabHits))
                    {
                        f.done = true;
                        if (Reaches(f, big ? 1.95f : 1.42f))
                        {
                            o.state = State.Held; o.time = 0f; o.blocking = false; o.body.Calm();
                            sound(thud, 0.4f);
                            if (big) { slow = 1.9f; tempo = 0.45f; Word?.Invoke("RAGE!", 1.1f); Shout?.Invoke("finish", true); }
                        }
                        else f.time = Mathf.Max(f.time, lasts * 0.78f);
                    }
                    if (o.state == State.Held && !f.slammed)
                    {
                        float slam = big ? 0.62f : 0.58f;
                        o.lift = Smooth(u, 0.17f, slam - 0.08f) * (1f - Smooth(u, slam, slam + 0.07f));
                        o.at = f.at + Way(f.yaw + f.spun) * Mathf.Lerp(0.25f, 1.05f, Smooth(u, slam, slam + 0.07f));
                        o.yaw = f.yaw + f.spun + 90f;
                        if (u >= slam + 0.07f)
                        {
                            f.slammed = true;
                            o.lift = 0f;
                            o.fallen = 1f;
                            jolt = 1.1f;
                            sound(smash, 0.55f); sound(thud, 1f);
                            Land(f, o, big ? 46f : 24f, true, true, true);
                        }
                    }
                    if (f.time >= lasts) { f.state = State.Idle; f.spun = 0f; }
                    break;
                }
                case State.Hit:
                    if (f.time >= f.stun) { f.state = State.Idle; f.stun = 0f; f.chain = 0; }
                    break;
                case State.Down:
                    f.fallen = f.health > 0f && f.time > 2f ? 1f - Smooth(f.time, 2f, 2.7f) : Mathf.Max(f.fallen, Smooth(f.time, 0f, 0.42f));
                    if (f.health > 0f && f.time > 2.7f) { f.state = State.Idle; f.fallen = 0f; f.next = Random.Range(0.8f, 1.4f); }
                    break;
            }
        }

        bool Reaches(Fighter f, float far)
        {
            var o = Other(f);
            return o.state != State.Down && o.state != State.Held && Far < far && Mathf.Abs(Mathf.DeltaAngle(f.yaw, Angle(o.at - f.at))) < 62f;
        }

        void Land(Fighter by, Fighter on, float raw, bool hard, bool floors, bool thrown = false)
        {
            bool blocked = on.blocking && !thrown;
            float hurt = raw * (blocked ? 0.2f : 1f);
            on.health = Mathf.Max(0f, on.health - (by.mine ? Difficulties.DamageDealt(hurt) : Difficulties.DamageTaken(hurt)));
            var away = (on.at - by.at).normalized;
            if (blocked)
            {
                Shove(on, away * 0.25f);
                sound(clash, 0.18f); sound(thud, 0.45f);
                jolt = 0.15f;
                if (!by.mine) { Word?.Invoke("BLOCKED", 0.6f); Shout?.Invoke("block", false); }
                if (on.health > 0f) return;
            }
            sound(thud, hard ? 1f : 0.75f);
            jolt = Mathf.Max(jolt, raw >= 18f ? 0.8f : raw >= 12f ? 0.5f : 0.25f);
            Landed?.Invoke(Floor(on.at, thrown ? 0.25f : 1.5f), Mathf.Clamp01(raw / 24f));
            if (by.mine)
            {
                rage = Mathf.Min(100f, rage + (thrown ? raw > 30f ? 0f : 18f : raw + 4f));
                if (rage >= 100f && !told) { told = true; Word?.Invoke("RAGE READY", 1.2f); Shout?.Invoke("rageOn", true); }
                if (rage < 100f) told = false;
            }
            else { rage = Mathf.Min(100f, rage + 5f); if (on.health < on.most * 0.5f) Shout?.Invoke("hurt", false); }

            bool down = on.health <= 0f || thrown || floors && (on.health < on.most * 0.55f || Random.value < 0.35f) || hard && by.mine && by.chain >= 2 && Random.value < 0.4f;
            on.body.Calm();
            on.time = 0f;
            on.wanted = null;
            if (down) { on.body.Flinch(); on.state = State.Down; if (!thrown) on.fallen = 0f; if (by.mine) Shout?.Invoke(thrown ? "slam" : "down", thrown); }
            else
            {
                on.state = State.Hit;
                on.stun = hard ? 0.55f : 0.32f;
                if (hard) on.body.Reel(0.55f); else on.body.Flinch();
                Shove(on, away * 0.3f);
                if (by.mine) Shout?.Invoke(by.chain >= 2 && by.body.Combo == 2 ? "combo" : raw >= 12f ? "big" : "", false);
            }
            if (by.mine && !thrown) Combo?.Invoke(by.chain + 1);
            if (on.health <= 0f) End(by.mine);
        }

        void End(bool won)
        {
            if (Over) return;
            Over = true;
            Won = won;
            over = 0f;
            slow = 1.6f;
            tempo = 0.25f;
            orion.blocking = daniel.blocking = false;
            Word?.Invoke(won ? "K.O." : "DOWN", 2.4f);
            Shout?.Invoke(won ? "ko" : "lost", true);
        }

        // ------------------------------------------------------------ the bodies

        void Pose(Fighter f, float dt)
        {
            var b = f.body;
            var o = Other(f);
            if (f.state != State.Down && f.state != State.Held && f.state != State.Grab && f.state != State.Rage || !f.done && f.state != State.Down && f.state != State.Held)
                f.yaw = Mathf.MoveTowardsAngle(f.yaw, Angle(o.at - f.at), 620f * dt);
            b.guarding = f.blocking;
            b.hunch = b.headPitch = b.headYaw = b.sway = 0f;
            b.leftArm.much = Mathf.MoveTowards(b.leftArm.much, 0f, dt * 7f);
            b.rightArm.much = Mathf.MoveTowards(b.rightArm.much, 0f, dt * 7f);
            b.pace = f.Free ? f.pace : 0f;
            b.stray = f.pace > 0.1f ? f.stray : 0f;
            b.supine = 0f;
            float hop = 0f;

            if (f.state == State.Down || f.state == State.Held)
            {
                // Only the older poses know how to lie down; feet towards whoever did it.
                b.pace = -1f;
                b.supine = f.state == State.Held ? Mathf.Clamp01(f.lift * 1.6f + 0.15f) : f.fallen;
                float kick = Mathf.Sin(Time.time * 17f);
                if (f.state == State.Held)
                {
                    b.leftArm = (new Vector3(-60f + 30f * kick, 0f, -40f), new Vector3(-50f, 0f, 0f), 0.9f);
                    b.rightArm = (new Vector3(-60f - 30f * kick, 0f, 40f), new Vector3(-50f, 0f, 0f), 0.9f);
                    // Held by the middle: his feet are half a length away from there.
                    var half = Way(f.yaw) * (0.92f * b.supine);
                    b.ground = Floor(f.at + half, f.lift * Lift);
                }
                else b.ground = Floor(f.at);
                b.yaw = f.yaw;
                b.Pose(dt);
                return;
            }
            switch (f.state)
            {
                case State.Idle:
                    if (!f.blocking && f.pace < 0.1f)
                    {
                        // Fists up, never quite still.
                        float t = Time.time * 6f + (f.mine ? 0f : 2f), s = Mathf.Sin(t);
                        b.leftArm = (new Vector3(-58f + 3f * s, 0f, 10f), new Vector3(-104f - 4f * s, 0f, 0f), Mathf.MoveTowards(b.leftArm.much, 0.95f, dt * 14f));
                        b.rightArm = (new Vector3(-46f - 3f * s, 0f, -10f), new Vector3(-116f + 4f * s, 0f, 0f), Mathf.MoveTowards(b.rightArm.much, 0.95f, dt * 14f));
                        b.hunch = 7f; b.lunge = Mathf.MoveTowards(b.lunge, 0.35f, dt * 4f); b.sway = 1.2f * s;
                    }
                    break;
                case State.Upper:
                {
                    float wind = Smooth(f.time, 0f, UpperHits - 0.08f), up = Smooth(f.time, UpperHits - 0.08f, UpperHits + 0.09f), back = Smooth(f.time, UpperHits + 0.14f, UpperLasts);
                    b.rightArm = (Vector3.Lerp(Vector3.Lerp(new Vector3(-46f, 0f, -10f), new Vector3(26f, 0f, 10f), wind), new Vector3(-158f, 0f, -10f), up), Vector3.Lerp(new Vector3(-112f, 0f, 0f), new Vector3(-62f, 0f, 0f), up), 1f - 0.7f * back);
                    b.leftArm = (new Vector3(-52f, 0f, 12f), new Vector3(-108f, 0f, 0f), 1f - 0.5f * back);
                    b.hunch = 22f * wind * (1f - up) - 12f * up * (1f - back);
                    b.squash = Mathf.Max(b.squash, 0.6f * wind * (1f - up));
                    hop = 0.10f * up * (1f - back);
                    break;
                }
                case State.Grab:
                case State.Rage:
                {
                    bool big = f.state == State.Rage;
                    float u = f.time / (big ? RageLasts : GrabLasts), slam = big ? 0.62f : 0.58f;
                    bool has = o.state == State.Held || f.slammed;
                    float reach = Smooth(f.time, 0f, big ? RageHits : GrabHits), lift = has ? Smooth(u, 0.17f, slam - 0.08f) : 0f, down = Smooth(u, slam, slam + 0.07f), back = Smooth(u, 0.80f, 1f);
                    var upper = Vector3.Lerp(Vector3.Lerp(new Vector3(-88f * reach, 0f, 0f), new Vector3(-168f, 0f, 0f), lift), new Vector3(-58f, 0f, 0f), down);
                    var fore = Vector3.Lerp(new Vector3(-24f, 0f, 0f), new Vector3(-14f, 0f, 0f), lift);
                    b.leftArm = (upper + new Vector3(0f, 0f, -8f), fore, reach * (1f - back)); b.rightArm = (upper + new Vector3(0f, 0f, 8f), fore, reach * (1f - back));
                    b.hunch = 8f * reach * (1f - lift) - 8f * lift * (1f - down) + 34f * down * (1f - back);
                    if (big && has) { f.spun = 360f * Smooth(u, 0.15f, 0.55f); hop = 0.75f * Mathf.Sin(Part(u, 0.18f, 0.62f) * Mathf.PI); o.lift += f.slammed ? 0f : hop / Lift; }
                    break;
                }
            }
            if (f.state != State.Idle || f.pace > 0.1f || f.blocking) b.lunge = Mathf.MoveTowards(b.lunge, 0f, dt * 5f);
            b.yaw = f.yaw + f.spun;
            b.ground = Floor(f.at, hop);
            b.Pose(dt);
        }

        // ------------------------------------------------------------ the camera

        /// <summary>Close behind Orion's shoulder with both of them in the picture, and a slow turn around whoever has gone down for good.</summary>
        void Look(float dt)
        {
            Vector2 a = orion.at, b = daniel.at, way = b - a;
            way = way.sqrMagnitude > 1e-4f ? way.normalized : Vector2.up;
            Vector3 wanted, at;
            if (Over)
            {
                var fallen = Won ? daniel : orion;
                float turn = over * 0.5f + 1f;
                var p = fallen.at + new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * 2.3f;
                wanted = Floor(clear(p), 1.35f);
                at = Floor(fallen.at, 0.45f);
            }
            else
            {
                Vector2 Behind(float s) => a - way * 2.35f + new Vector2(way.y, -way.x) * (1.25f * s);
                Vector2 here = Behind(side), there = clear(here);
                if ((there - here).magnitude > 0.8f && (clear(Behind(-side)) - Behind(-side)).magnitude < 0.3f) { side = -side; there = clear(Behind(side)); }
                wanted = Floor(there, 1.92f);
                at = Floor((a + b) * 0.5f, 1.12f);
            }
            float ease = placed ? 1f - Mathf.Exp(-dt * (Over ? 2.2f : 5f)) : 1f;
            placed = true;
            eye = Vector3.Lerp(eye, wanted, ease);
            focus = Vector3.Lerp(focus, at, placed ? 1f - Mathf.Exp(-dt * 9f) : 1f);
            if (ease >= 1f) focus = at;
            eyeAt = Flat(eye);
        }
    }
}
