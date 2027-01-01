using System.Collections;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Down onto a world, on foot there, and up again, all without leaving space. While they walk, the scene is turned so that up is up
    /// for them, and laid out again around their feet every few steps, because the ground they walk on is round.
    /// </summary>
    public partial class SpaceDirector
    {
        Heavens.Body on;
        double3 shipAt;
        Quaternion shipTurn;
        float height, rising, fuel = 1f;
        Transform camp;
        Light torch, fill;
        Jetpack pack;

        /// <summary>The first time they come into a town.</summary>
        void Greets()
        {
            foreach (var t in towns)
            {
                if (t.greeted || Away(t) > 34f) continue;
                t.greeted = true;
                Finds(At(t));
                ui.Notice("YOU HAVE COME TO", t.plan.name.ToUpperInvariant(), 4.5f, Populace.About(t.plan.realm));
                return;
            }
        }

        /// <summary>Where they can get out as they are. The Earth has ground as well, but there it is another scene (HomeWorld.cs).</summary>
        static bool Landable(Heavens.Body b) => b != null && !b.relief.gas && !b.pictured;

        /// <summary>Somewhere under her that is dry and nearly level, or nothing.</summary>
        Vector3? Spot(Heavens.Body b)
        {
            var below = (Vector3)(float3)math.normalize(here - b.at);
            var a = Vector3.Cross(below, heading * Vector3.right).normalized;
            var c = Vector3.Cross(a, below);
            for (int ring = 0; ring < 5; ring++)
                for (int i = 0; i < (ring == 0 ? 1 : 8); i++)
                {
                    float turn = i * Mathf.PI * 0.25f, far = ring * 22f / b.radius;
                    var way = (below + (a * Mathf.Cos(turn) + c * Mathf.Sin(turn)) * far).normalized;
                    if (Level(b, way) && Clear(b, way)) return way;
                }
            return null;
        }

        static bool Level(Heavens.Body b, Vector3 way)
        {
            var r = b.relief;
            float h = r.Height(way);
            if (r.wet && h < 1.2f) return false;
            var a = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            var c = Vector3.Cross(a, way);
            for (int i = 0; i < 6; i++)
            {
                float t = i * Mathf.PI / 3f, q = r.Height((way + (a * Mathf.Cos(t) + c * Mathf.Sin(t)) * (9f / r.radius)).normalized);
                if (Mathf.Abs(q - h) > 3.4f) return false;
            }
            return true;
        }

        double3 Ground(Heavens.Body b, Vector3 way) => b.at + (double3)(float3)way * (double)(b.radius + b.relief.Height(way));

        // ------------------------------------------------------------ down

        /// <param name="home">On Earth: she is down, and what comes then is somebody else's.</param>
        IEnumerator Touch(Heavens.Body b, Vector3 way, bool home = false)
        {
            doing = Doing.Lands;
            pulsing = false;
            ui.Letterbox(true);
            foreach (var h in burning) h.Hide();
            Sound(motor, 0.4f);
            yield return Swaps(true);
            if (ship.transform.Find("Legs") == null) SpaceStation.Legs(ship.transform, ship.design);
            var from = here;
            var goal = Ground(b, way) + (double3)(float3)way * (double)SpaceStation.Stand;
            var had = heading;
            var flat = Vector3.ProjectOnPlane(heading * Vector3.forward, way);
            var turn = Quaternion.LookRotation(flat.sqrMagnitude > 0.01f ? flat : Vector3.Cross(way, Vector3.right), way);
            var eye0 = eyeAt;
            float far = (float)math.length(goal - from), long_ = Mathf.Clamp(far / 24f, 3.2f, 7f), start = view.fieldOfView, puff = 0f;
            NoDust();
            Color soil = Galaxy.Colour(b.world.low, Color.gray);
            for (float t = 0f; t < long_ + 0.5f; t += Time.deltaTime)
            {
                float dt = Time.deltaTime, u = Mathf.Clamp01(t / long_), across = Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, u * 1.6f)), sink = 1f - Mathf.Pow(1f - u, 2.2f);
                // First over the spot, then straight down onto it
                var hover = goal + (double3)(float3)way * (double)(math.dot(from - goal, (double3)(float3)way) * (1f - sink));
                here = math.lerp(from + (hover - goal) - (double3)(float3)way * math.dot(from - goal, (double3)(float3)way), hover, across);
                heading = Quaternion.Slerp(had, turn, Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, u * 1.5f)));
                float above = (float)math.length(here - goal);
                ship.transform.SetPositionAndRotation(Vector3.zero, heading * Quaternion.Euler(Mathf.Sin(u * Mathf.PI) * -4f, 0f, Mathf.Sin(t * 1.3f) * 1.4f * (1f - u)));
                ship.thrust = Mathf.Lerp(0.75f, 0f, Mathf.Clamp01((u - 0.72f) / 0.28f));
                engine.volume = 0.26f * (1f - u * 0.8f) * GameSettings.Master * GameSettings.Effects;
                engine.pitch = 0.6f + 0.2f * (1f - u);
                if (above < 34f && u < 1f && (puff -= dt) <= 0f)
                {
                    puff = 0.09f;
                    float a = Random.value * 6.283f;
                    var side = turn * new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    blasts.Puff(goal + (double3)(float3)(side * Random.Range(5f, 13f) - way * 1f), Random.Range(4f, 8f), side * Random.Range(7f, 15f) + way * 1.5f, soil);
                }
                var eye = turn * new Vector3(Mathf.Lerp(8f, 27f, u), Mathf.Lerp(13f, 6.5f, u), Mathf.Lerp(-50f, -36f, u)) + (Vector3)(float3)(goal - here) * (0.35f * u);
                eyeAt = Vector3.Lerp(eye0, eye, Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, u * 2f)));
                eyeAt = Above(b, eyeAt, way, 2.5f);
                view.transform.SetPositionAndRotation(eyeAt, Quaternion.LookRotation(heading * ship.Heart - eyeAt, Vector3.Slerp(had * Vector3.up, way, u * 1.6f)));
                view.fieldOfView = Mathf.Lerp(start, 54f, u);
                if (t >= long_ && t - dt < long_) { Sound(thud, 0.7f, 0.6f); }
                yield return null;
            }
            shipAt = goal; shipTurn = turn;
            if (home) yield break;
            space.ground = new Grounded { world = b.world.id, x = way.x, y = way.y, z = way.z, yaw = Yaw(way, turn) };
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.35f)) { ui.Black = black; yield return null; }
            Ashore(b, true);
            Fell();
        }

        /// <summary>A direction on the ground as one number, so that it can be kept: degrees from where the north pole is.</summary>
        static Quaternion Facing(Vector3 up, float yaw)
        {
            var north = Vector3.ProjectOnPlane(Mathf.Abs(up.y) < 0.99f ? Vector3.up : Vector3.forward, up).normalized;
            return Quaternion.LookRotation(Quaternion.AngleAxis(yaw, up) * north, up);
        }
        static float Yaw(Vector3 up, Quaternion turn)
        {
            var north = Vector3.ProjectOnPlane(Mathf.Abs(up.y) < 0.99f ? Vector3.up : Vector3.forward, up).normalized;
            return Vector3.SignedAngle(north, turn * Vector3.forward, up);
        }

        /// <summary>A point of the scene, lifted out of the ground if it is in it.</summary>
        Vector3 Above(Heavens.Body b, Vector3 p, Vector3 up, float least)
        {
            var at = here + (double3)(float3)p;
            var way = (Vector3)(float3)math.normalize(at - b.at);
            float room = (float)(math.length(at - b.at) - b.radius) - Mathf.Max(b.relief.Height(way), b.relief.wet ? 0f : -9999f);
            return room < least ? p + up * (least - room) : p;
        }

        /// <summary>They went to bed on a world, and there they are.</summary>
        /// <param name="gate">They come out of this teleporter, and the ship has come after them.</param>
        IEnumerator WakeAshore(Heavens.Body b, Gate gate = null)
        {
            doing = Doing.Lands;
            NoDust();
            if (Through != null && !Through.hall && Through.world == b.world.id) gate = Through;
            Through = null;
            if (gate != null)
            {
                var spot = Berth(b, gate);
                space.ground = new Grounded { world = b.world.id, x = spot.x, y = spot.y, z = spot.z, yaw = Random.Range(0f, 360f) };
            }
            var way = space.ground.Way;
            shipAt = Ground(b, way) + (double3)(float3)way * (double)SpaceStation.Stand;
            shipTurn = Facing(way, space.ground.yaw);
            // They may have walked a long way from her
            here = gate == null && back != null && back.at == Shore_ ? Ground(b, back.Spot.normalized) : shipAt;
            ship.thrust = 0f;
            ship.transform.SetPositionAndRotation((Vector3)(float3)(shipAt - here), shipTurn);
            if (ship.transform.Find("Legs") == null) SpaceStation.Legs(ship.transform, ship.design);
            black = 1f;
            // Until there is ground to stand on
            for (float t = 0f; t < 12f; t += Time.deltaTime) { ui.Black = 1f; if (t > 1.2f && b.land != null && b.land.Ready && b.land.Tiles > 30) break; yield return null; }
            Ashore(b, false, gate);
        }

        // ------------------------------------------------------------ on foot

        void Ashore(Heavens.Body b, bool fresh, Gate gate = null)
        {
            on = b;
            doing = Doing.Ashore;
            ui.Letterbox(false);
            ui.Flying(false);
            var up = (Vector3)(float3)math.normalize(shipAt - b.at);
            var way = ((Vector3)(float3)(shipAt - b.at) + shipTurn * new Vector3(9.5f, 0f, 2f)).normalized;
            if (gate != null) way = (Vector3)(float3)Terra.Direction(gate.latitude, gate.longitude);
            // Out of the mountain, with their back to its door
            bool out_ = doorstep.HasValue;
            if (out_) way = doorstep.Value;
            doorstep = null;
            var was = gate == null && !out_ ? Back(Shore_) : null;
            if (was != null) way = was.Spot.normalized;
            here = Ground(b, way);
            transform.rotation = Quaternion.identity;
            Upright(way);
            if (camp == null) camp = new GameObject("Ashore").transform;
            walker = PrologueActor.Cast("Wanderer", save.look, catalog, camp);
            Armoury.Dress(walker, save.look, catalog, save.belongings);
            pack = Jetpack.Wear(walker, save.look);
            walker.pace = 0f;
            feet = Vector3.zero;
            Lands();
            // In front of the teleporter, with their back to it
            if (gate != null) feet = Onto(new Vector3(0f, 0f, 1.7f)).at;
            var to = transform.rotation * (shipTurn * Vector3.forward);
            facing = orbit = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg + 35f;
            if (gate != null) facing = orbit = 0f;
            // The hermit's hut is what they came for
            if (gate == null && !out_ && b == Mars && Seeks && math.length(HutAt(b) - here) < 60.0) { var hut = transform.rotation * (Vector3)(float3)(HutAt(b) - here); facing = orbit = Mathf.Atan2(hut.x, hut.z) * Mathf.Rad2Deg; }
            if (gate == null && b == Hollow && math.length(BunkerAt(b) - here) < 110.0) { var hall = transform.rotation * (Vector3)(float3)(BunkerAt(b) - here); facing = orbit = Mathf.Atan2(hall.x, hall.z) * Mathf.Rad2Deg; }
            if (gate == null && b == Eris && math.length(CourtAt(b) - here) < 110.0) { var hall = transform.rotation * (Vector3)(float3)(CourtAt(b) - here); facing = orbit = Mathf.Atan2(hall.x, hall.z) * Mathf.Rad2Deg; }
            if (gate == null && b == Janira && math.length(CityAt(b) - here) < 160.0) { var hall = transform.rotation * (Vector3)(float3)(CityAt(b) - here); facing = orbit = Mathf.Atan2(hall.x, hall.z) * Mathf.Rad2Deg; }
            if (gate == null && !out_ && Bastion.On(b.world.id) is Bastion camp_ && camp_ != Bastion.Janira && Stands(camp_) && math.length(PostAt(camp_, b) - here) < 160.0) { var hall = transform.rotation * (Vector3)(float3)(PostAt(camp_, b) - here); facing = orbit = Mathf.Atan2(hall.x, hall.z) * Mathf.Rad2Deg; }
            if (out_) { var north = transform.rotation * (Facing(way, 0f) * Vector3.forward); facing = orbit = Mathf.Atan2(north.x, north.z) * Mathf.Rad2Deg; }
            tilt = 5f;
            if (was != null) Faces(was, way);
            placed = false;
            engine.volume = 0f;
            black = 1f;
            Stands();
            Meet();
            // On the floor of whatever has been built there
            if (was != null && was.up > 0.05f) { feet = Footed(feet, feet.y + was.up + 0.3f).at; Mirror(); }
            if (gate != null) Beam.Flash(feet);
            var w = b.world;
            if (fresh)
            {
                ui.Notice("YOU ARE STANDING ON", w.name.ToUpperInvariant(), 7f, string.Join("  \u00b7  ", new[] { w.type, w.weather, w.Temperature }.Where(t => !string.IsNullOrEmpty(t))) + (Hamlet.Lived(w, b.relief) ? "\n" + Populace.About(Populace.Realm(w)) : "") + (Mobile.On ? "" : "\nSpace jumps, and hold it to fly.  Shift runs.  E picks things up\nB builds.  G gives your companions orders"));
                Snapshot();
            }
            Omens(b);
            Settles(b);
            Lends(b);
        }

        /// <summary>Turns everything so that this direction of the world points up, and as little as possible otherwise.</summary>
        void Upright(Vector3 way)
        {
            var had = transform.rotation;
            transform.rotation = Quaternion.FromToRotation(had * way, Vector3.up) * had;
        }

        /// <summary>The ground under a place of the scene, and how high it lies above the sea.</summary>
        (Vector3 at, Vector3 way, float high) Onto(Vector3 p)
        {
            var from = here - on.at;
            var back = Quaternion.Inverse(transform.rotation);
            // Straight down, and not towards the middle of the world: otherwise every step on a small one leads back a little
            double far = math.length(from), flat = p.x * (double)p.x + p.z * (double)p.z;
            float Drop(double size) => (float)(System.Math.Sqrt(System.Math.Max(size * size - flat, 0.0)) - far);
            var way = Vector3.up;
            float h = 0f, y = Drop(far);
            for (int i = 0; i < (flat > 9.0 ? 2 : 1); i++)
            {
                way = (Vector3)(float3)math.normalize(from + (double3)(float3)(back * new Vector3(p.x, y, p.z)));
                h = on.relief.Height(way);
                y = Drop(on.radius + (double)h);
            }
            return (new Vector3(p.x, y, p.z), way, h);
        }

        void Stands()
        {
            ship.transform.localPosition = (Vector3)(float3)(shipAt - here);
            ship.transform.localRotation = shipTurn;
            ship.thrust = 0f;
        }

        void Stroll(Keys keys, float dt)
        {
            if (dozes || attends) keys = default;
            if (attends && speaks?.actor != null) facing = Mathf.MoveTowardsAngle(facing, Direction(Flat(speaks.actor.ground) - Flat(feet)), 300f * dt);
            if (Driving)
            {
                Rolls(keys, dt);
                ui.MarksBegin();
                TownMarks(feet, 60f);
                HermitMark(feet);
                HomeMarks();
                ShipMark(((Vector3)(float3)(shipAt - here) - Quaternion.Inverse(transform.rotation) * feet).magnitude);
                ui.MarksEnd();
                return;
            }
            Works_(ref keys);
            var rest = Rests(ref keys, dt);
            Turns(keys, dt);
            float stood = height;
            Leaps(keys, 260f, dt);
            Under(stood);
            float Deep(float high) => on.relief.wet ? Mathf.Max(0f, -high) : 0f;
            // Nobody swims in lava
            bool burns = on.world.seaGlow || on.relief.sort == "lava";
            // As high as somebody steps up without a jump
            float reaches = feet.y + height + StepUp;
            var (now, _, high) = Footed(feet, reaches);
            float before = now.y + (Deep(high) > Wade ? Deep(high) : 0f);
            var way = Moves(keys, line => { var ahead = Footed(feet + new Vector3(line.x, 0f, line.y) * 0.6f, reaches); return (Mathf.Max(ahead.at.y, ahead.at.y + Deep(ahead.high) - Wade) - Mathf.Max(now.y, now.y + Deep(high) - Wade)) / 0.6f; }, Deep(high), dt);
            float run = way.magnitude;
            if (run > 1e-5f)
            {
                var step = Past(feet + new Vector3(way.x, height, way.y));
                var (then, _, below) = Footed(step, reaches);
                if (burns && Deep(below) > 0.7f && Deep(below) > Deep(high)) { walker.pace = Mathf.Min(walker.pace, 1f); going = Vector2.ClampMagnitude(going, 1f); }
                // Not into the side of a hill
                else if (airborne && then.y - now.y > height + StepUp + run) going = Vector2.zero;
                else { feet = new Vector3(then.x, 0f, then.z); high = below; }
            }
            var (ground, up, stands) = Footed(feet, reaches);
            feet = ground;
            high = stands;
            float sea = Deep(high);
            Uneven(before, ground.y + (sea > Wade ? sea : 0f), going.magnitude, dt);
            if (!airborne)
            {
                if (!swims && sea > Wade) { swims = true; going *= 0.4f; Sound(smash, 0.3f, 1.7f); }
                else if (swims && sea < Wade - 0.08f) swims = false;
            }
            floats = Mathf.MoveTowards(floats, swims ? 1f : 0f, dt / 0.45f);
            // Swimmers hang from the surface, waders stand on the bottom
            Poses(swims ? Mathf.Lerp(sea - Wade, sea, floats) : airborne ? height + (sea > Wade ? sea : 0f) : rest is Vector3 chair ? (chair.y - Explorer.SeatHigh - ground.y) * Mathf.SmoothStep(0f, 1f, sunk) : Mathf.Lerp(0f, sea, floats), dt);
            if (walker.Stepped && !airborne && !swims) Sound(thud, 0.05f, 1.7f);
            Around_(dt);
            People(dt);
            if (attends) Frames_(); else Behind(dt);
            Follows();
            up = Onto(feet).way;
            if (bout.On || talkingTo != null || dozes || attends) { ui.Prompt(null); ui.MarksBegin(); ui.MarksEnd(); return; }

            string offer = null;
            System.Action does = null;
            float toShip = Vector3.ProjectOnPlane((Vector3)(float3)(shipAt - here) - Quaternion.Inverse(transform.rotation) * feet, up).magnitude;
            var find = on.land != null && height < 1f && !swims ? on.land.Near(up, 3.4f) : null;
            if (find != null) { offer = $"Dig out {find.many} {Items.Called(find.id)}"; does = () => Dig(find); }
            else if (toShip < 13f && Overrun) { offer = $"Go aboard. The Catharsis are in the {Ship.name}"; does = () => StartCoroutine(Boards(99, "ramp")); }
            else if (toShip < 13f) { offer = $"Take off in the {Ship.name}"; does = () => StartCoroutine(Rise()); }
            if (find == null && Beside() is ResidentAgent near) { offer = $"Talk to {Speech.Name(near.who.look.callsign)}"; does = () => StartTalking(near); }
            else if (find == null && Ship.number != Decks.Pod && AtRamp(up)) { offer = $"Go aboard the {Ship.name}"; does = () => StartCoroutine(Boards(99, "ramp")); }
            else Offers(ref offer, ref does, find == null);
            if (find == null && !AtRamp(up)) Hermit_(ref offer, ref does, toShip);
            Bunker_(ref offer, ref does);
            Manor_(ref offer, ref does);
            Court_(ref offer, ref does, toShip);
            City_(ref offer, ref does);
            if (Building) { offer = null; does = null; }
            ui.Prompt(offer);
            if (keys.use && does != null) { ui.Prompt(null); does(); }

            ui.MarksBegin();
            TownMarks(feet, 60f);
            HermitMark(feet);
            HomeMarks();
            Greets();
            CityGreets();
            ShipMark(toShip);
            ui.MarksEnd();
        }

        void ShipMark(float far)
        {
            if (far > 40f) ui.Mark(view, ship.transform.TransformPoint(ship.Heart + new Vector3(0f, 6f, 0f)), Ship.name.ToUpperInvariant(), $"{far:N0} m", Ship.engine);
        }

        /// <summary>The nearest thing the player has built, so that they find it again.</summary>
        void HomeMarks()
        {
            if (haunt == null) return;
            SiteView best = null;
            float least = 2500f;
            foreach (var v in haunt.town.Sites)
            {
                float far = (v.at - feet).magnitude;
                if (v.site.owner.Length > 0 || far > least) continue;
                least = far;
                best = v;
            }
            if (colony?.Hearth is Vector3 hearth && (hearth - feet).magnitude is float far_ && far_ > 60f && far_ < 2500f) ui.Mark(view, hearth + new Vector3(0f, 5f, 0f), Ours.name.ToUpperInvariant(), far_ < 1000f ? $"Your base  \u00b7  {far_:N0} m" : $"Your base  \u00b7  {far_ / 1000f:0.0} km", Palette.Ember);
            if (best != null && least > 45f + best.reach) ui.Mark(view, best.Scene(new Vector3(0f, 6f, 0f)), "YOUR PLACE", least < 1000f ? $"{least:N0} m" : $"{least / 1000f:0.0} km", Palette.Signal);
        }

        void Behind(float dt)
        {
            var (focus, wanted, blend, angle) = Shot(dt);
            wanted.y = Mathf.Max(wanted.y, Mathf.Max(Onto(wanted).at.y, on.relief.wet ? Onto(wanted).at.y - Onto(wanted).high : -9999f) + 0.45f);
            wanted = Beneath(ship.transform, wanted);
            if (haunt != null && talkingTo == null) wanted = haunt.town.Clear(walker.ground + new Vector3(0f, 1.4f, 0f), wanted);
            if (within_) wanted = bunker.TransformPoint(Caloris.Seen(bunker.InverseTransformPoint(wanted)));
            wanted = Before_wall(focus, wanted);
            // Not into a house
            var clear = AroundHouses(wanted, 0.3f);
            if (!within_ && !Sheltered && talkingTo == null && (clear - wanted).sqrMagnitude > 1e-6f) wanted = Vector3.Lerp(focus, wanted, 0.45f) + new Vector3(0f, 0.6f, 0f);
            Films(focus, wanted, blend, angle, dt);
        }

        // ------------------------------------------------------------ what lies there

        string Key(Heavens.Body b, WorldLand.Deposit d) => $"{heavens.system.id}/{b.world.id}/{Mathf.RoundToInt(d.way.x * 30000f)},{Mathf.RoundToInt(d.way.y * 30000f)},{Mathf.RoundToInt(d.way.z * 30000f)}";
        bool Dug(Heavens.Body b, WorldLand.Deposit d) => space.dug.Contains(Key(b, d));

        void Dig(WorldLand.Deposit d)
        {
            space.dug.Add(Key(on, d));
            // By the time somebody has found so many, the first may have grown again
            if (space.dug.Count > 300) space.dug.RemoveAt(0);
            on.land.Take(d);
            save.belongings.Add(d.id, d.many);
            ui.Gain($"+{d.many}  {Items.Called(d.id)}");
            Sound(smash, 0.35f, 1.3f);
            Sound(ping, 0.3f, 1.4f);
        }

        // ------------------------------------------------------------ and up

        IEnumerator Rise()
        {
            doing = Doing.Rises;
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.3f)) { ui.Black = black; yield return null; }
            Unmeet();
            Destroy(walker.gameObject);
            walker = null;
            pack = null;
            ui.Letterbox(true);
            transform.rotation = Quaternion.identity;
            here = shipAt;
            heading = shipTurn;
            rate = Vector2.zero; rolling = 0f;
            var up = (Vector3)(float3)math.normalize(shipAt - on.at);
            Sound(motor, 0.5f);
            Color soil = Galaxy.Colour(on.world.low, Color.gray);
            var from = heading * new Vector3(24f, 5f, -34f);
            float puff = 0f;
            const float Long = 3.6f;
            for (float t = 0f; t < Long; t += Time.deltaTime)
            {
                float dt = Time.deltaTime, u = t / Long, lift = u * u * 200f, away = Mathf.Pow(Mathf.Clamp01((u - 0.45f) / 0.55f), 2f) * 125f;
                here = shipAt + (double3)(float3)(up * lift + shipTurn * Vector3.forward * away);
                heading = shipTurn * Quaternion.Euler(-42f * Mathf.SmoothStep(0f, 1f, (u - 0.35f) / 0.5f), 0f, 0f);
                ship.transform.SetPositionAndRotation(Vector3.zero, heading);
                ship.thrust = Mathf.Lerp(0.35f, 1f, u);
                engine.volume = (0.14f + 0.22f * u) * GameSettings.Master * GameSettings.Effects;
                engine.pitch = 0.6f + 0.35f * u;
                if (lift < 26f && (puff -= dt) <= 0f)
                {
                    puff = 0.08f;
                    float a = Random.value * 6.283f; var side = shipTurn * new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    blasts.Puff(shipAt + (double3)(float3)(side * Random.Range(4f, 12f) - up * 2f), Random.Range(4f, 8f), side * Random.Range(8f, 17f) + up * 1.5f, soil);
                }
                eyeAt = Vector3.Lerp(from + (Vector3)(float3)(shipAt - here) * 0.5f, heading * new Vector3(0f, 9f, -52f), Mathf.SmoothStep(0f, 1f, u));
                eyeAt = Above(on, eyeAt, up, 2.5f);
                view.transform.SetPositionAndRotation(eyeAt, Quaternion.LookRotation(heading * Vector3.Lerp(ship.Heart, new Vector3(0f, 7f, 90f), u * u) - eyeAt, up));
                view.fieldOfView = 58f;
                black = Mathf.Clamp01(1f - t / 0.4f);
                ui.Black = black;
                yield return null;
            }
            yield return Swaps(false);
            var legs = ship.transform.Find("Legs");
            if (legs != null) Destroy(legs.gameObject);
            on = null;
            space.ground = new Grounded();
            speed = 165f;
            push = 1f;
            ui.Letterbox(false);
            ui.Flying(true);
            doing = Doing.Flies;
            Snapshot();
        }

        // ------------------------------------------------------------ light

        static readonly int TorchId = Shader.PropertyToID("_NVTorch"), TorchColour = Shader.PropertyToID("_NVTorchColour");

        void Lamps()
        {
            torch = new GameObject("Torch").AddComponent<Light>();
            torch.type = LightType.Point; torch.shadows = LightShadows.None; torch.color = new Color(1f, 0.86f, 0.66f); torch.range = 14f; torch.enabled = false;
            // The gas all around shines a little on the side the star does not see
            fill = new GameObject("Fill").AddComponent<Light>();
            fill.type = LightType.Directional; fill.shadows = LightShadows.None; fill.intensity = 0f;
        }

        /// <summary>The star as it stands here: behind a world it is night, low in the air it is red, and in the dark somebody has a lamp.</summary>
        void Daylight()
        {
            if (inside != null) { torch.enabled = false; fill.intensity = 0f; Shader.SetGlobalVector(TorchColour, Vector4.zero); if (decks != null) return; if (cave != null) cavern.Tick((khaz != null || pont != null) && staged ? Vector3.Lerp(feet, pont != null ? pont.at : khaz.at, 0.5f) : feet, key, Mathf.Min(Time.deltaTime, 0.05f)); return; }
            var up = Vector3.up;
            float day = 1f;
            var toStar = -key.transform.forward;
            var c = heavens.light;
            if (heavens.Within != null)
            {
                up = transform.rotation * (Vector3)(float3)math.normalize(here - heavens.Within.at);
                float mu = Vector3.Dot(up, toStar);
                day = Mathf.Lerp(1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.06f, 0.10f, mu)), heavens.Depth);
                if (heavens.Within.relief.air) c = Color.Lerp(c, new Color(1f, 0.46f, 0.22f), heavens.Depth * Mathf.InverseLerp(0.36f, 0f, mu) * 0.8f);
            }
            key.color = c;
            // A storm lets less of it through
            key.intensity = Sunlight * heavens.Lightness * day * (1f - 0.62f * Stormy) * (1f + 1.5f * flash);
            fill.transform.rotation = Quaternion.LookRotation(toStar + new Vector3(0.2f, -0.5f, 0.1f));
            fill.color = Color.Lerp(RenderSettings.ambientEquatorColor, Color.white, 0.25f);
            fill.intensity = 0.42f * (1f - 0.7f * heavens.Depth);

            float dark = 1f - heavens.Lightness * day;
            bool walks = doing == Doing.Ashore;
            torch.enabled = walks && dark > 0.35f;
            var at = Vector3.zero;
            float far = 0f, strong = 0f;
            if (walks && walker != null)
            {
                at = walker.ground + Quaternion.Euler(0f, facing, 0f) * new Vector3(0.3f, 2.1f, 0.9f);
                far = 17f; strong = 26f * dark;
                torch.transform.position = at + new Vector3(0f, 0.4f, 0f);
                torch.intensity = 16f * dark;
            }
            else if (heavens.Within != null && doing is Doing.Flies or Doing.Lands or Doing.Rises)
            {
                at = ship.transform.position + ship.transform.rotation * new Vector3(0f, 1f, 22f);
                far = 210f; strong = 5200f * dark * dark;
            }
            Shader.SetGlobalVector(TorchId, new Vector4(at.x, at.y, at.z, far));
            Shader.SetGlobalVector(TorchColour, new Vector4(strong, strong * 0.84f, strong * 0.62f, 0f));
        }

        // ------------------------------------------------------------ the picture as a whole

        VolumeProfile look;
        Bloom bloom;
        ChromaticAberration fringe;
        LensDistortion bend;
        float shadows;

        /// <summary>Space glows more than the rest of the game, and shadows reach further: a ship is longer than a room.</summary>
        void Eye()
        {
            look = ScriptableObject.CreateInstance<VolumeProfile>();
            bloom = look.Add<Bloom>();
            bloom.threshold.Override(1.05f); bloom.intensity.Override(0.45f); bloom.scatter.Override(0.74f);
            fringe = look.Add<ChromaticAberration>();
            fringe.intensity.Override(0f);
            bend = look.Add<LensDistortion>();
            bend.intensity.Override(0f);
            var grade = look.Add<ColorAdjustments>();
            grade.contrast.Override(12f); grade.saturation.Override(10f); grade.postExposure.Override(0.35f);
            var v = new GameObject("Space grade").AddComponent<Volume>();
            v.isGlobal = true; v.priority = 5f; v.sharedProfile = look;
            if (UniversalRenderPipeline.asset != null) { shadows = UniversalRenderPipeline.asset.shadowDistance; UniversalRenderPipeline.asset.shadowDistance = PhoneGraphics.Sparing ? 90f : 190f; }
        }

        void Lens(float fast, float jolt)
        {
            if (fringe == null) return;
            bool calm = GameSettings.ReducedMotion;
            fringe.intensity.value = calm ? 0f : Mathf.Clamp01(0.55f * fast + 0.5f * jolt);
            bend.intensity.value = calm ? 0f : -0.24f * fast;
        }

        void Closes()
        {
            if (shadows > 0f && UniversalRenderPipeline.asset != null) UniversalRenderPipeline.asset.shadowDistance = shadows;
            shadows = 0f;
            Shader.SetGlobalVector(TorchColour, Vector4.zero);
            if (look != null) Destroy(look);
        }
    }
}
