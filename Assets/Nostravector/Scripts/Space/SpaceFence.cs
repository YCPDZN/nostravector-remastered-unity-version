using UnityEngine;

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
        void Turns(Keys keys, float low, float high, float dt)
        {
            if (bout.On && keys.pick) bout.Toggle();
            orbit += keys.turn.x * 1.5f;
            tilt = Mathf.Clamp(tilt - keys.turn.y * 1.5f, low, high);
            float before = aslant;
            aslant = Mathf.Lerp(aslant, bout.Locked ? 25f : 0f, 1f - Mathf.Exp(-dt * 4f));
            if (!bout.Locked) { orbit += before - aslant; return; }
            orbit = Mathf.LerpAngle(orbit, Direction(Flat(bout.Target) - Flat(feet)) - aslant, 1f - Mathf.Exp(-dt * 8f));
            tilt = Mathf.Lerp(tilt, 19f, 1f - Mathf.Exp(-dt * 5f));
        }

        /// <summary>
        /// One step on foot: turns the body, sets its legs going, and says how far to go. In a bout they face whoever they fight, and
        /// blows, rolls and being hit carry them along.
        /// </summary>
        Vector2 Moves(Keys keys, float walk, float run, bool ground, float dt)
        {
            float a = (orbit + aslant) * Mathf.Deg2Rad;
            var way = new Vector2(keys.move.x * Mathf.Cos(a) + keys.move.y * Mathf.Sin(a), keys.move.y * Mathf.Cos(a) - keys.move.x * Mathf.Sin(a));
            bool fights = bout.On, sprint = keys.sprint;
            float? face = null;
            Vector2? dash = null;
            walker.Wield(fights ? save.belongings.InHand : null);
            if (fights)
            {
                if (keys.swap) { save.belongings.HoldNext(1); folk.Gain(save.belongings.InHand == null ? "Empty hands" : $"In your hand: {Items.Called(save.belongings.InHand)}"); }
                bool able = bout.Able, locked = bout.Locked;
                float towards = locked ? Direction(Flat(bout.Target) - Flat(feet)) : orbit + aslant;
                var to = way.sqrMagnitude > 0.04f ? way.normalized : Vector2.zero;
                walker.holding = keys.fire && able;
                walker.poised = !bout.Over;
                walker.guarding = keys.guard && ground && able;
                if (bout.Down) way = Vector2.zero;
                if (walker.Attacking) way *= 0.25f;
                dodged = keys.jump ? 0.22f : dodged - dt;
                if (dodged > 0f && able && ground && walker.Nimble)
                {
                    bool roll = to != Vector2.zero;
                    if (walker.Dodge(roll)) { dodging = roll ? to : -Ahead(locked ? towards : facing); dodged = wished = 0f; bout.Spend(roll ? Bout.RollCost : Bout.HopCost); Sound(swing, 0.22f, 0.8f); }
                }
                bool running = sprint && way != Vector2.zero && !walker.guarding && !walker.Attacking && able;
                sprint = running;
                if (running) bout.Spend(16f * dt); else way *= walker.guarding ? 0.40f : 0.76f;

                if (walker.Dodging) { dash = dodging * walker.Rush; if (walker.Rolling) face = Direction(dodging); else if (locked) face = towards; }
                else if (bout.Leap is Vector2 leap) { dash = leap; face = Direction(leap); }
                else if (walker.Shaken) dash = bout.Back * walker.Rush;
                else
                {
                    if (locked && !running && !bout.Down || walker.guarding || walker.Charging) face = towards;
                    // A blow carries them forward, but not past whoever it is meant for
                    if (walker.Rush > 0f && !(locked && (Flat(bout.Target) - Flat(feet)).magnitude < 1.15f)) dash = Ahead(locked ? towards : facing) * walker.Rush;
                }

                wished = keys.fired ? 0.30f : wished - dt;
                if (wished > 0f && ground)
                {
                    if (bout.TryFlash()) wished = 0f;
                    else if (bout.Able && walker.Attack()) { wished = 0f; bout.Spend(Bout.Cost(walker.Grip)); Sound(swing, 0.5f, Random.Range(0.9f, 1.15f)); }
                }
            }
            else { walker.holding = walker.poised = walker.guarding = false; wished = dodged = 0f; }

            if (dash is Vector2 rush) going = rush;
            else going = Vector2.MoveTowards(going, way * (sprint ? run : walk), dt * (ground ? 24f : 8f));
            if (face is float to_) facing = Mathf.MoveTowardsAngle(facing, to_, 900f * dt);
            else if (dash == null && way.sqrMagnitude > 0.01f) facing = Mathf.MoveTowardsAngle(facing, Direction(way), 640f * dt);
            float pace = going.magnitude;
            walker.pace = dash != null ? 0f : pace;
            walker.stray = face.HasValue && dash == null && pace > 0.3f ? Mathf.DeltaAngle(facing, Direction(going)) : 0f;
            return going * dt;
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
        (Vector3 focus, Vector3 wanted, float blend, float angle) Shot(float back, float angle, float dt)
        {
            float size = walker.Body.Height / 1.85f;
            jolted = Mathf.MoveTowards(jolted, 0f, dt * 2.2f);
            if (talkingTo != null)
            {
                Vector3 from = walker.ground + new Vector3(0f, 1.38f, 0f), them = talkingTo.actor.ground + new Vector3(0f, 1.42f, 0f), line = (them - from).normalized, side = Vector3.Cross(Vector3.up, line);
                return (Vector3.Lerp(from, them, 0.75f), walker.ground + new Vector3(0f, 1.72f, 0f) - line * 1.55f + side * 0.85f, 4f, 36f);
            }
            var focus = walker.ground + new Vector3(0f, 1.42f * size, 0f);
            reach = Mathf.Lerp(reach, (back + (bout.On ? 0.7f : 0f) + 0.25f * walker.pace) * size, 1f - Mathf.Exp(-dt * 3f));
            var turn = Quaternion.Euler(tilt, orbit, 0f);
            focus += turn * new Vector3((bout.Locked ? 0.7f : 0.35f) * size, 0f, 0f);
            return (focus, focus - turn * new Vector3(0f, 0f, reach), 22f, angle - 7f * bout.Close);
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
        float glide;
    }
}
