using UnityEngine;

namespace Nostravector
{
    /// <summary>What the player wants this frame.</summary>
    public struct Wish
    {
        /// <summary>Along the scene's x and z, at most 1 long.</summary>
        public Vector2 way;
        public bool stroll, sprint, jump, holdJump;
        /// <summary>Where to look, in degrees, for walking one way and facing another. Null looks where it goes.</summary>
        public float? face;
        /// <summary>A roll, a hop or a lunge decides the speed for itself, in metres a second. Only with both feet on the ground.</summary>
        public bool dashing;
        public Vector2 dash;
    }

    /// <summary>
    /// Moves one body over the planet: on foot, through the air, on the jetpack and in the water. Somebody else decides where to;
    /// the player and James both use it.
    /// </summary>
    public class Explorer : Fighter
    {
        public const float Stroll = 1.7f, Run = 4.7f, Sprint = 9.2f, Jet = 17f, JetSprint = 27f, SwimPace = 1.5f, SwimSprint = 2.7f;
        const float Gravity = 15f, Spring = 6.1f, Wade = 1.28f, StepUp = 0.55f, Tall = 1.9f;

        readonly Planet planet;
        readonly PlanetLife life;
        /// <summary>Walls and floors, and boulders with something in them. Null until there are any.</summary>
        public Settlement town;
        public OreField ore;

        public float fuel = 1f, climb;
        public Vector2 speed;
        public bool airborne, spent;
        public float Pace => speed.magnitude;
        /// <summary>True for the frame in which they hit the ground or the water.</summary>
        public bool Landed { get; private set; }
        public bool Splashed { get; private set; }
        public bool Jumped { get; private set; }
        /// <summary>Metres above whatever is below.</summary>
        public float Above { get; private set; }

        /// <summary>Somebody who stays by the station: their place is in the station's frame even while the player is far away.</summary>
        public bool homebound;
        /// <summary>The ground, or whatever was built on it that is not over their head.</summary>
        float Floor(float x, float z)
        {
            float ground = homebound ? planet.HomeHeight(x, z) : planet.Height(x, z);
            return town == null ? ground : Mathf.Max(ground, town.Top(x, z, Mathf.Max(at.y, was, ground) + StepUp));
        }

        float aloft, afloat, shownY, power, sinceGround, was = float.NegativeInfinity;

        /// <summary>Where they sit and which way they look there, or null while they are on their feet. The point is the middle of the seat.</summary>
        public System.Func<(Vector3 at, float yaw)?> seat;
        /// <summary>They get up. Says where they stand then.</summary>
        public System.Func<Vector3> rises;
        float sat;
        /// <summary>A body sits this far above its own ground.</summary>
        public const float SeatHigh = 0.5f;

        public Explorer(PrologueActor actor, Planet planet, PlanetLife life)
        {
            this.actor = actor;
            this.planet = planet;
            this.life = life;
            actor.pace = 0f;
            actor.terrain = Floor;
        }

        public void Put(Vector3 where, float yaw)
        {
            at = where;
            was = float.NegativeInfinity;
            float floor = Floor(where.x, where.z), sea = planet.Sea(where.x, where.z);
            swimming = floor < sea - Wade;
            afloat = swimming ? 1f : 0f;
            at = new Vector3(where.x, swimming ? sea : floor, where.z);
            shownY = at.y;
            heading = yaw;
            speed = Vector2.zero;
            climb = 0f;
            airborne = false;
            actor.ground = at;
            actor.yaw = yaw;
        }

        /// <summary>In space something else moves the player, and this only says where they are, for whoever follows them.</summary>
        public void Mirror(Vector3 where, float yaw, Vector2 pace, float above, bool flies, bool swims)
        {
            at = where;
            was = where.y;
            heading = yaw;
            speed = pace;
            Above = above;
            airborne = flies;
            swimming = swims;
        }

        /// <summary>The scene was laid against another place.</summary>
        public void Shift(System.Func<Vector3, Vector3> move)
        {
            var before = at;
            at = move(at);
            shownY += at.y - before.y;
            was = float.NegativeInfinity;
            actor.ground = move(actor.ground);
        }

        /// <summary>Sits, until whoever decides wants to go somewhere.</summary>
        bool Rests(Wish wish, float dt)
        {
            if (seat?.Invoke() is (Vector3 place, float yaw))
            {
                if (wish.jump || wish.dashing || wish.face.HasValue || wish.way.sqrMagnitude > 0.09f) Put(rises(), yaw);
                else
                {
                    sat = Mathf.MoveTowards(sat, 1f, dt / 0.45f);
                    at = place - new Vector3(0f, SeatHigh, 0f);
                    shownY = at.y;
                    heading = yaw;
                    speed = Vector2.zero;
                    climb = 0f;
                    airborne = swimming = false;
                    actor.ground = Vector3.Lerp(actor.ground, at, Mathf.Max(sat, dt * 9f));
                    actor.yaw = Mathf.MoveTowardsAngle(actor.yaw, yaw, 540f * dt);
                    actor.pace = actor.stray = actor.thrust = actor.climb = 0f;
                    actor.airborne = actor.swimming = false;
                    actor.seated = Mathf.SmoothStep(0f, 1f, sat);
                    actor.Pose(dt);
                    return true;
                }
            }
            if (sat > 0f) actor.seated = Mathf.SmoothStep(0f, 1f, sat = Mathf.MoveTowards(sat, 0f, dt / 0.3f));
            return false;
        }

        public void Tick(Wish wish, float dt)
        {
            Landed = Splashed = Jumped = false;
            if (Rests(wish, dt)) return;
            was = at.y;                     // nobody falls through a floor between two frames
            float sea = planet.Sea(at.x, at.z), floor = Floor(at.x, at.z);

            // ---- up and down
            bool jetting = false;
            if (!airborne)
            {
                sinceGround = 0f;
                fuel = Mathf.MoveTowards(fuel, 1f, dt * (swimming ? 0.16f : 0.45f));
                if (wish.jump)
                {
                    airborne = Jumped = true;
                    swimming = false;
                    climb = Spring;
                    aloft = 0f;
                }
            }
            else
            {
                aloft += dt;
                sinceGround += dt;
                if (!wish.holdJump) spent = false;
                jetting = wish.holdJump && fuel > 0f && !spent && (aloft > 0.24f || wish.jump);
                if (jetting)
                {
                    fuel -= dt / (wish.sprint ? 6.5f : 9f);
                    if (fuel <= 0f) { fuel = 0f; spent = true; }
                    climb = Mathf.MoveTowards(climb, at.y - Mathf.Max(floor, sea) > 260f ? 0f : 6.5f, dt * 30f);
                }
                else climb = Mathf.Max(climb - Gravity * dt, -46f);
            }
            power = Mathf.MoveTowards(power, jetting ? 1f : 0f, dt * (jetting ? 7f : 5f));

            // ---- along the ground
            float top = swimming ? wish.sprint ? SwimSprint : SwimPace
                : airborne ? power > 0.2f ? wish.sprint ? JetSprint : Jet : Mathf.Max(speed.magnitude, 3.4f)
                : wish.sprint ? Sprint : wish.stroll ? Stroll : Run;
            float grip = swimming ? 5f : airborne ? power > 0.2f ? 15f : 5f : wish.way.sqrMagnitude > 0.01f ? 24f : 30f;
            var wanted = wish.way * top;
            if (airborne && power <= 0.2f && wish.way.sqrMagnitude < 0.01f) wanted = speed * 0.98f;
            if (!airborne && !swimming)
            {
                // Uphill is slower, and nobody runs up a cliff.
                float ahead = 0.6f;
                var way = speed.sqrMagnitude > 0.05f ? speed.normalized : wish.way.normalized;
                float rise = way.sqrMagnitude > 0f ? (Floor(at.x + way.x * ahead, at.z + way.y * ahead) - floor) / ahead : 0f;
                wanted *= Mathf.Lerp(1f, 0.42f, Mathf.InverseLerp(0.25f, 1.25f, rise)) * (rise > 1.9f ? 0f : 1f);
                if (rise > 1.9f) speed = Vector2.zero;
                float depth = sea - floor;
                if (depth > 0f) wanted *= Mathf.Lerp(1f, 0.35f, depth / Wade);
            }
            speed = Vector2.MoveTowards(speed, wanted, grip * dt);
            bool dashes = wish.dashing && !airborne && !swimming;
            if (dashes)
            {
                speed = wish.dash;
                // Not up a wall, and not into the sea.
                var ahead = at + new Vector3(speed.x, 0f, speed.y).normalized * 0.5f;
                float there = Floor(ahead.x, ahead.z);
                if (there - floor > 0.95f || there < planet.Sea(ahead.x, ahead.z) - Wade * 0.8f) speed = Vector2.zero;
            }
            var step = at + new Vector3(speed.x, 0f, speed.y) * dt;
            if (life != null && !swimming && power < 0.5f) step = life.Around(step);
            if (ore != null && !swimming) step = ore.Around(step, 0.24f);
            if (town != null) step = town.Around(step);
            at.x = step.x; at.z = step.z;
            floor = Floor(at.x, at.z);
            sea = planet.Sea(at.x, at.z);

            // ---- which of the three they are in now
            if (airborne)
            {
                at.y += climb * dt;
                if (town != null && climb > 0f)
                {
                    float over = town.Ceiling(new Vector3(at.x, was, at.z)) - Tall;
                    if (at.y > over && over > was - 0.4f) { at.y = Mathf.Max(over, floor); climb = 0f; }
                }
                if (floor < sea - Wade && at.y < sea - Wade * 0.6f && climb < 0f)
                {
                    airborne = false;
                    swimming = Splashed = true;
                    speed *= 0.4f;
                    climb = 0f;
                    at.y = sea;
                }
                else if (at.y <= floor && climb <= 0.5f)
                {
                    Landed = true;
                    if (climb < -5.5f) actor.squash = Mathf.Clamp01(-climb / 15f);
                    if (climb < -16f) speed *= 0.35f;
                    airborne = false;
                    at.y = floor;
                    climb = 0f;
                }
                else if (at.y < floor) at.y = floor;
            }
            else if (swimming)
            {
                at.y = sea;
                if (floor > sea - Wade + 0.08f) { swimming = false; at.y = floor; }
            }
            else
            {
                if (floor < sea - Wade) { swimming = Splashed = true; at.y = sea; }
                else if (at.y - floor > 0.35f + Pace * dt * 1.3f) { airborne = true; aloft = 0.2f; climb = 0f; }
                else at.y = floor;
            }
            Above = at.y - Mathf.Max(floor, sea);

            // ---- the body
            if (wish.face.HasValue) heading = Mathf.MoveTowardsAngle(heading, wish.face.Value, 900f * dt);
            else if (wish.way.sqrMagnitude > 0.01f)
            {
                float goal = Mathf.Atan2(wish.way.x, wish.way.y) * Mathf.Rad2Deg;
                heading = Mathf.MoveTowardsAngle(heading, goal, (swimming ? 200f : airborne ? 260f : 540f) * dt);
            }
            afloat = Mathf.MoveTowards(afloat, swimming ? 1f : 0f, dt / 0.45f);
            // Swimmers hang from the surface; waders stand on the bottom. The pose changes over at the same rate.
            float goalY = swimming ? Mathf.Lerp(sea - Wade, sea, afloat) : !airborne && afloat > 0f ? Mathf.Lerp(floor, sea, afloat) : at.y;
            shownY = airborne || swimming || afloat > 0f ? goalY : Mathf.Lerp(shownY, goalY, 1f - Mathf.Exp(-dt * 22f));
            actor.ground = new Vector3(at.x, shownY, at.z);
            actor.yaw = heading;
            actor.pace = dashes && actor.Drill != Drill.Charge ? 0f : Pace;
            actor.stray = wish.face.HasValue && !dashes && Pace > 0.3f ? Mathf.DeltaAngle(heading, Mathf.Atan2(speed.x, speed.y) * Mathf.Rad2Deg) : 0f;
            actor.airborne = airborne;
            actor.swimming = swimming;
            actor.climb = climb;
            actor.thrust = airborne ? power : 0f;
            actor.Pose(dt);
        }
    }
}
