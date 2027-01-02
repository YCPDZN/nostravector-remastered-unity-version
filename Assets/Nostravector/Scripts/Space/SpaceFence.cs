using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>How the player moves on foot in space, and fights: the same blows, guard, rolls and camera as on Earth. The rules of a bout are in Combat/Bout.cs.</summary>
    public partial class SpaceDirector
    {
        /// <summary>Seconds for which a blow or a dodge is still wanted that could not be begun at once.</summary>
        float wished, dodged;
        /// <summary>Degrees by which the camera looks past an opponent, so that they stand beside the player and not behind.</summary>
        float aslant, jolted;
        Vector2 dodging, going;

        static Vector2 Ahead(float degrees) => new Vector2(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));
        static float Direction(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

        /// <summary>Turns the camera with the keys, or to whoever they fight.</summary>
        void Turns(Keys keys, float dt)
        {
            // The mouse turns the camera as far as on Earth
            const float Turning = 0.11f / 0.09f;
            if (bout.On && keys.pick) bout.Toggle();
            orbit += keys.turn.x * Turning;
            tilt = Mathf.Clamp(tilt - keys.turn.y * Turning, -24f, 74f);
            float before = aslant;
            aslant = Mathf.Lerp(aslant, bout.Locked ? 25f : 0f, 1f - Mathf.Exp(-dt * 4f));
            if (!bout.Locked) { orbit += before - aslant; return; }
            orbit = Mathf.LerpAngle(orbit, Direction(Flat(bout.Target) - Flat(feet)) - aslant, 1f - Mathf.Exp(-dt * 8f));
            tilt = Mathf.Lerp(tilt, 19f, 1f - Mathf.Exp(-dt * 5f));
        }

        // ------------------------------------------------------------ the same body as on Earth (Planet/Explorer.cs)

        const float Gravity = 15f, Spring = 6.1f, Wade = 1.28f, StepUp = 0.55f;
        /// <summary>In the air, in the water, and out of fuel until the key is let go.</summary>
        bool airborne, swims, spent;
        float soars, power, floats, pressed;

        /// <summary>Both feet on the ground, or in the water, wherever they have just been put.</summary>
        void Lands()
        {
            airborne = swims = spent = false;
            height = rising = power = floats = soars = 0f;
            fuel = 1f;
        }

        /// <summary>Up and down: jumping, falling and the jetpack.</summary>
        /// <param name="roof">Metres above the ground at which it goes no higher.</param>
        void Leaps(Keys keys, float roof, float dt)
        {
            bool jets = false;
            if (!airborne)
            {
                fuel = Mathf.MoveTowards(fuel, 1f, dt * (swims ? 0.16f : 0.45f));
                // In a fight the same key dodges. Against the beasts of a mountain it still flies, for whoever holds it
                pressed = keys.hold ? pressed + dt : 0f;
                if (!bout.On && (Battles ? pressed > 0.42f && !walker.Dodging : keys.jump)) { airborne = true; swims = false; rising = Spring; soars = 0f; Sound(thud, 0.12f, 1.4f); }
            }
            else
            {
                soars += dt;
                if (!keys.hold) spent = false;
                jets = keys.hold && fuel > 0f && !spent && soars > 0.24f && !bout.On;
                if (jets)
                {
                    fuel -= dt / (keys.sprint ? 6.5f : 9f);
                    if (fuel <= 0f) { fuel = 0f; spent = true; }
                    rising = Mathf.MoveTowards(rising, height > roof ? 0f : 6.5f, dt * 30f);
                }
                else rising = Mathf.Max(rising - Gravity * dt, -46f);
                height += rising * dt;
                if (height > roof + 1f) { height = roof + 1f; rising = Mathf.Min(rising, 0f); }
                if (height <= 0f && rising <= 0.5f)
                {
                    if (rising < -5.5f) { walker.squash = Mathf.Clamp01(-rising / 15f); jolted = Mathf.Max(jolted, walker.squash * 0.6f); }
                    if (rising < -16f) going *= 0.35f;
                    Sound(thud, Mathf.Clamp(-rising / 18f, 0.10f, 1f), 0.8f);
                    airborne = false;
                    height = rising = 0f;
                }
                height = Mathf.Max(height, 0f);
            }
            power = Mathf.MoveTowards(power, jets ? 1f : 0f, dt * (jets ? 7f : 5f));
        }

        /// <summary>The ground under them is another than a moment ago. In the air that changes how high they are, and over an edge they fall.</summary>
        void Uneven(float before, float now, float pace, float dt)
        {
            if (airborne) height = Mathf.Max(0f, height + before - now);
            else if (!swims && before - now > 0.35f + pace * dt * 1.3f) { airborne = true; soars = 0.2f; rising = 0f; height = before - now; }
        }

        /// <summary>
        /// One step on foot: turns the body, sets its legs going, and says how far to go. In a bout they face whoever they fight, and
        /// blows, rolls and being hit carry them along.
        /// </summary>
        /// <param name="climbs">How steep it is ahead of them, given the way they go: metres up for every metre.</param>
        /// <summary>Which way the next round goes. Null for straight ahead.</summary>
        float? aims;
        /// <summary>Whoever is nearest to the middle of the picture, within the reach of a rifle.</summary>
        void Lines_up()
        {
            aims = orbit + aslant;
            aimedAt = null;
            float reach = 1.5f + Arms.Reach(Grip.Rifle), least = 40f;
            void At(Vector3 at) { var to = Flat(at) - Flat(feet); if (to.magnitude > reach || to.sqrMagnitude < 0.01f) return; float way = Direction(to), off = Mathf.Abs(Mathf.DeltaAngle(orbit + aslant, way)) + to.magnitude * 0.6f; if (off < least) { least = off; aims = way; aimedAt = at; } }
            if (bout.On) { if (bout.Nearest(feet) is Vector3 near) At(bout.Locked ? bout.Target : near); return; }
            if (brood != null) { if (brood.Aimed(feet, orbit + aslant, reach, 40f) is Brood.One o) { aims = Direction(Flat(o.at) - Flat(feet)); aimedAt = o.at; if (cave == null) return; least = Mathf.Abs(Mathf.DeltaAngle(orbit + aslant, aims.Value)) + (Flat(o.at) - Flat(feet)).magnitude * 0.6f; } else if (cave == null) return; }
            if (cave == null) return;
            if (pair != null) { foreach (var h in pair) if (h.Up) At(h.p.at); return; }
            if (pont != null && pont.fights) At(pont.at);
            if (khaz != null && khaz.fights) At(khaz.at);
            if (beasts != null) foreach (var one in beasts.all) if (MarsBeasts.Awake(one) && cave.Sees(feet, one.body.at)) At(one.body.at);
        }

        /// <param name="deep">Metres of water they stand in.</param>
        Vector2 Moves(Keys keys, Func<Vector2, float> climbs, float deep, float dt)
        {
            float a = (orbit + aslant) * Mathf.Deg2Rad;
            var way = new Vector2(keys.move.x * Mathf.Cos(a) + keys.move.y * Mathf.Sin(a), keys.move.y * Mathf.Cos(a) - keys.move.x * Mathf.Sin(a));
            bool fights = bout.On, sprint = keys.sprint, ground = !airborne && !swims, able = !fights || bout.Able, locked = fights && bout.Locked;
            float? face = null;
            Vector2? dash = null;
            if (keys.swap != 0)
            {
                string had = save.belongings.InHand;
                save.belongings.HoldNext(keys.swap);
                string has = save.belongings.InHand;
                folk.Gain(has == had ? has == null ? "There is nothing in your bag to hold" : $"Only the {Items.Called(has)} to hold" : has == null ? $"Empty hands  \u00b7  {Style.Get(save.belongings.style).name}" : $"In your hand: {Items.Called(has)}", has != had);
            }
            // Nobody talks to people past a blade
            walker.Wield(talkingTo != null || attends || Calls || quarrel != null || lesson != null ? null : camping != null ? camping.InHand : save.belongings.InHand);
            float towards = locked ? Direction(Flat(bout.Target) - Flat(feet)) : orbit + aslant;
            var to = way.sqrMagnitude > 0.04f ? way.normalized : Vector2.zero;
            Readies_(towards);
            walker.holding = keys.fire && able;
            walker.poised = fights && !bout.Over;
            walker.guarding = keys.guard && ground && able;
            walker.style = Style.Get(save.belongings.style);
            if (keys.style && talkingTo == null && !attends) camping?.Learn();
            keys.kick &= walker.Grip == Grip.None && walker.style != Style.Plain && !swims && !airborne;
            if (keys.fired || keys.kick) kicks_ = keys.kick && !keys.fired;
            wished = keys.fired || keys.kick ? 0.30f : wished - dt;
            if (able && (Lobs_(keys) || Folds_(keys))) wished = 0f;
            // For ore the pickaxe comes out by itself
            if (wished > 0f && !fights && !swims && !walker.Attacking) camping?.Ready();
            if (ground)
            {
                if (bout.Down) way = Vector2.zero;
                if (walker.Attacking) way *= walker.Folded ? 0f : 0.25f;
                dodged = keys.dodge || keys.jump && (fights || Battles) ? 0.22f : dodged - dt;
                if (dodged > 0f && able && walker.Nimble)
                {
                    bool roll = to != Vector2.zero;
                    if (walker.Dodge(roll)) { dodging = roll ? to : -Ahead(locked ? towards : facing); dodged = wished = 0f; bout.Spend(roll ? Bout.RollCost : Bout.HopCost); Sound(swing, 0.22f, 0.8f); }
                }
                bool running = sprint && way != Vector2.zero && !walker.guarding && !walker.Attacking && able;
                if (fights)
                {
                    sprint = running;
                    if (running) bout.Spend(16f * dt); else way *= walker.guarding ? 0.40f : 0.76f;
                }
                else if (walker.guarding) { sprint = false; way *= 0.40f; }

                if (walker.Dodging) { dash = dodging * walker.Rush; if (walker.Rolling) face = Direction(dodging); else if (locked) face = towards; }
                else if (bout.Leap is Vector2 leap) { dash = leap; face = Direction(leap); }
                else if (walker.Carried) { dash = Ahead(rushes) * walker.Rush; face = rushes; }
                else if (walker.Shaken) dash = fights ? bout.Back * walker.Rush : Vector2.zero;
                else
                {
                    if (locked && !running && !bout.Down || walker.guarding || walker.Charging) face = towards;
                    // A blow carries them forward, but not past whoever it is meant for
                    if (walker.Rush > 0f && (fights || to != Vector2.zero) && !(locked && (Flat(bout.Target) - Flat(feet)).magnitude < 1.15f)) dash = Ahead(locked ? towards : facing) * walker.Rush;
                }
            }
            else dodged = 0f;
            if (wished > 0f && !swims)
            {
                if (fights && bout.TryFlash()) wished = 0f;
                else if (able && Trigger_(keys.sprint, to)) { wished = 0f; if (fights) bout.Spend(Bout.Cost(walker) * (walker.Drill == Drill.Charge ? 1.6f : 1f)); if (walker.Grip == Grip.Rifle) Lines_up(); else Sound(swing, 0.5f, Random.Range(0.9f, 1.15f)); }
            }

            // A rifle looks where it is going to shoot
            if (walker.Grip == Grip.Rifle && walker.Attacking && (!fights || walker.Drill == Drill.Hold) && aims.HasValue && !walker.Dodging && !walker.Carried) face = aims;
            float top = swims ? sprint ? Explorer.SwimSprint : Explorer.SwimPace
                : airborne ? power > 0.2f ? sprint ? Explorer.JetSprint : Explorer.Jet : Mathf.Max(going.magnitude, 3.4f)
                : sprint ? Explorer.Sprint : keys.stroll ? Explorer.Stroll : Explorer.Run;
            float grip = swims ? 5f : airborne ? power > 0.2f ? 15f : 5f : way.sqrMagnitude > 0.01f ? 24f : 30f;
            var wanted = way * top;
            if (airborne && power <= 0.2f && way.sqrMagnitude < 0.01f) wanted = going * 0.98f;
            if (ground)
            {
                // Uphill is slower, and nobody runs up a cliff
                var line = going.sqrMagnitude > 0.05f ? going.normalized : way.normalized;
                float rise = line.sqrMagnitude > 0f && climbs != null ? climbs(line) : 0f;
                wanted *= Mathf.Lerp(1f, 0.42f, Mathf.InverseLerp(0.25f, 1.25f, rise)) * (rise > 1.9f ? 0f : 1f);
                if (deep > 0f) wanted *= Mathf.Lerp(1f, 0.35f, deep / Wade);
            }
            if (dash is Vector2 rush) going = rush; else going = Vector2.MoveTowards(going, wanted, grip * dt);
            float pace = going.magnitude;
            if (face is float to_) facing = Mathf.MoveTowardsAngle(facing, to_, 900f * dt);
            else if (way.sqrMagnitude > 0.01f) facing = Mathf.MoveTowardsAngle(facing, Direction(way), (swims ? 200f : airborne ? 260f : 540f) * dt);
            else if (ground && (keys.fired || walker.Attacking)) facing = Mathf.MoveTowardsAngle(facing, orbit + aslant, 720f * dt);
            walker.pace = dash != null && walker.Drill != Drill.Charge ? 0f : pace;
            walker.stray = face.HasValue && dash == null && pace > 0.3f ? Mathf.DeltaAngle(facing, Direction(going)) : 0f;
            return going * dt;
        }

        /// <summary>Puts the body where it is now, and moves it.</summary>
        /// <param name="up">Metres from their place on the ground to where they stand, float or fly.</param>
        void Poses(float up, float dt)
        {
            walker.airborne = airborne;
            walker.swimming = swims;
            walker.climb = rising;
            walker.thrust = airborne ? power : 0f;
            walker.ground = feet + new Vector3(0f, up, 0f);
            walker.yaw = facing;
            walker.Pose(dt);
            pack?.Tick(dt);
        }

        /// <summary>Somebody with no part in the bout stands between the camera and the player.</summary>
        bool InTheWay(Vector3 at)
        {
            if (!bout.On || bout.Against(at)) return false;
            Vector2 line = Flat(feet) - Flat(eye), off = Flat(at) - Flat(eye);
            float along = Vector2.Dot(off, line.normalized);
            return along > -0.5f && along < line.magnitude + 0.3f && Mathf.Abs(off.x * line.normalized.y - off.y * line.normalized.x) < 1.2f;
        }

        /// <summary>The camera behind the player, or over their shoulder while they talk. It says where it would like to be, and what it looks at.</summary>
        (Vector3 focus, Vector3 wanted, float blend, float angle) Shot(float dt)
        {
            float size = walker.Body.Height / 1.85f;
            jolted = Mathf.MoveTowards(jolted, 0f, dt * 2.2f);
            if (talkingTo != null)
            {
                Vector3 from = walker.ground + new Vector3(0f, 1.38f, 0f), them = talkingTo.actor.ground + new Vector3(0f, 1.42f, 0f), line = (them - from).normalized, side = Vector3.Cross(Vector3.up, line);
                return (Vector3.Lerp(from, them, 0.75f), walker.ground + new Vector3(0f, 1.72f, 0f) - line * 1.55f + side * 0.85f, 4f, 36f);
            }
            float fast = Mathf.InverseLerp(5f, 24f, going.magnitude);
            var focus = walker.ground + new Vector3(0f, (swims ? 0.55f : 1.42f) * size, 0f);
            shoulder = Mathf.Lerp(shoulder, bout.Locked ? 0.72f : 0.35f, 1f - Mathf.Exp(-dt * 4f));
            reach = Mathf.Lerp(reach, (airborne && power > 0f ? 5.6f : bout.On ? 4.9f : 4.4f) * size + fast * 2.4f, 1f - Mathf.Exp(-dt * 3f));
            var turn = Quaternion.Euler(tilt, orbit, 0f);
            focus += turn * new Vector3(shoulder * size, 0f, 0f);
            return (focus, focus - turn * new Vector3(0f, 0f, reach), 26f, Mathf.Lerp(50f, 66f, fast) - (GameSettings.ReducedMotion ? 0f : 7f * bout.Close));
        }

        /// <summary>Under a ship that stands on its legs, and not inside its hull.</summary>
        static Vector3 Beneath(Transform hull, Vector3 wanted)
        {
            var p = hull.InverseTransformPoint(wanted);
            if (Mathf.Abs(p.x) > 10.8f || Mathf.Abs(p.z) > 16.5f || p.y > 6f) return wanted;
            p.y = Mathf.Min(p.y, (Mathf.Abs(p.x) > 6f ? 1.2f : 2.1f) - SpaceStation.Stand);
            return hull.TransformPoint(p);
        }

        /// <summary>Puts the camera there, softly.</summary>
        void Films(Vector3 focus, Vector3 wanted, float blend, float angle, float dt)
        {
            bool talks = talkingTo != null;
            if (!placed) { focusAt = focus; eye = wanted; placed = true; }
            // While they walk it goes along at once; into a conversation and out of it it glides
            if (talks || glide > 0f)
            {
                glide = talks ? 0.5f : glide - dt;
                focusAt = Vector3.Lerp(focusAt, focus, 1f - Mathf.Exp(-dt * (talks ? 5f : 12f)));
                eye = Vector3.Lerp(eye, wanted, 1f - Mathf.Exp(-dt * (talks ? blend : 12f)));
            }
            else
            {
                eye += focus - focusAt;
                focusAt = focus;
                eye = Vector3.Lerp(eye, wanted, 1f - Mathf.Exp(-dt * blend));
            }
            float shake = GameSettings.ReducedMotion ? 0f : jolted * 1.4f;
            view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(focusAt - eye) * Quaternion.Euler(Mathf.Sin(Time.time * 71f) * shake, Mathf.Sin(Time.time * 57f) * shake, 0f));
            view.fieldOfView = Mathf.Lerp(view.fieldOfView, angle, 1f - Mathf.Exp(-dt * 6f));
            walker.Body.gameObject.SetActive((walker.ground + new Vector3(0f, 1.3f, 0f) - eye).sqrMagnitude > 0.65f);
        }
        float glide, shoulder = 0.35f;
    }
}
