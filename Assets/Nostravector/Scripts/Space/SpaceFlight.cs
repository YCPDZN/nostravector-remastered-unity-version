using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>How a ship flies: under her own thrust, in pulse between the worlds, and through a jump to another star. She stays at the middle of the scene.</summary>
    public partial class SpaceDirector
    {
        ShipModel ship;
        Quaternion heading = Quaternion.identity;
        Vector2 rate;
        float rolling, speed, push = 0.35f, whole = 1f, coolUntil, zoom, shake, slowed;
        bool pulsing;
        Vector3 eyeAt = new Vector3(0f, 8f, -50f);
        readonly List<Streak> dust = new List<Streak>();
        readonly List<(Vector3 at, float life)> specks = new List<(Vector3, float)>();

        ShipDesign Ship => hangar.Flown;

        void Bring()
        {
            if (ship != null) Destroy(ship.gameObject);
            ship = ShipModel.Begin(transform, space.docked || space.ground.Any ? Ship.Small : Ship);
        }

        /// <summary>The Cygnus is too long for a station and too heavy for the ground: she stays above, and her lander goes down. For every other ship nothing happens.</summary>
        IEnumerator Swaps(bool down)
        {
            var want = down ? Ship.Small : Ship;
            if (ship.design == want) yield break;
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.35f)) { ui.Black = black; yield return null; }
            var turn = ship.transform.rotation;
            Destroy(ship.gameObject);
            ship = ShipModel.Begin(transform, want);
            ship.transform.SetPositionAndRotation(Vector3.zero, turn);
            ship.thrust = 0.4f;
            eyeAt = turn * (down ? new Vector3(0f, 9f, -52f) : new Vector3(0f, 50f, -270f));
            if (down) ui.Notice("THE CYGNUS STAYS IN ORBIT", "HER LANDER TAKES YOU DOWN", 3.6f);
            StartCoroutine(Brightens());
        }
        IEnumerator Brightens() { while (black > 0f && doing is Doing.Lands or Doing.Docks) { black = Mathf.MoveTowards(black, 0f, Time.deltaTime / 0.35f); ui.Black = black; yield return null; } }

        /// <summary>Into the system of the save: beside the station, beside the Earth, or on foot in the hall.</summary>
        void Arrive(bool docked)
        {
            if (heavens != null) Destroy(heavens.gameObject);
            heavens = Heavens.Begin(transform, Galaxy.Get(space.system));
            key.color = heavens.light;
            whole = 1f;
            heavens.Taken = Dug;
            heavens.Cleared = Gaps;
            Bring();
            NewSky();
            var earth = heavens.bodies.Find(b => b.world.id == "earth");
            if (docked) { heavens.port = heavens.Find(space.port); Enter(false); return; }
            if (space.ground.Any && heavens.bodies.Find(b => b.world.id == space.ground.world) is Heavens.Body on && Landable(on)) { StartCoroutine(WakeAshore(on)); return; }
            space.ground = new Grounded();
            var mouth = heavens.stationTurn * Vector3.forward;
            if (Flies_on()) { }
            else if (FromEarth && earth != null)
            {
                // Out of the air of the Earth, with the station ahead
                // Over the place where they took off, and for a ship that is only coming out of a story towards the station
                double3 to = Rose is (double, double) from_ ? (double3)(float3)HomeWorld.Way(from_.Item1, from_.Item2) : math.normalize(heavens.stationAt - earth.at);
                here = earth.at + to * (earth.radius * 1.22);
                heading = Rose != null ? Quaternion.LookRotation(Vector3.Slerp((Vector3)(float3)to, Vector3.ProjectOnPlane((Vector3)(float3)math.normalize(heavens.stationAt - here), (Vector3)(float3)to).normalized, 0.55f), (Vector3)(float3)to) : Quaternion.LookRotation((Vector3)(float3)to);
                speed = Ship.speed;
                push = 0.9f;
            }
            else
            {
                here = heavens.stationAt + (double3)(float3)(mouth * 3600f + heavens.stationTurn * new Vector3(500f, 220f, 0f));
                heading = Quaternion.LookRotation((Vector3)(float3)math.normalize(heavens.stationAt - here));
                speed = Ship.speed * 0.4f;
            }
            FromEarth = false;
            Rose = null;
            if (ship.design != Ship) Bring();
            doing = Doing.Flies;
            ui.Flying(true);
            Settle();
            if (!space.taught)
            {
                space.taught = true;
                ui.Notice("THE NOSTRA IS YOURS", "FLY", 11f, Mobile.On ? "Your right thumb steers. Your left thumb pushes and brakes. Hold PULSE to cross from world to world." : "The mouse steers.  W and S push and brake.  A and D roll.  Hold Shift for the pulse drive.  Left mouse fires.  M opens the galaxy.");
            }
        }

        void Settle() { ship.transform.SetPositionAndRotation(Vector3.zero, heading); eyeAt = heading * new Vector3(0f, 9f, -52f); Look(1f); }

        // ------------------------------------------------------------ every frame

        void Fly(Keys keys, float dt)
        {
            space.flown += dt;
            // Steering: the ship follows, and leans into it
            float quick = Ship.turn * (pulsing ? 0.35f : 1f);
            var wish = Vector2.ClampMagnitude(keys.turn / Mathf.Max(dt, 0.001f) / 34f, 1f) * quick;
            rate = Vector2.Lerp(rate, wish, 1f - Mathf.Exp(-dt * 5.5f));
            rolling = Mathf.Lerp(rolling, keys.roll * Ship.turn * 1.5f, 1f - Mathf.Exp(-dt * 6f));
            heading = heading * Quaternion.Euler(-rate.y * dt, rate.x * dt, rolling * dt);
            // Near a world, up is away from it
            var (near, room, name) = Closest();
            var up = Vector3.up;
            if (near != null) up = Vector3.Slerp(up, (Vector3)(float3)math.normalize(here - near.at), Mathf.InverseLerp(near.radius * 0.55f, near.radius * 0.12f, room));
            if (Mathf.Abs(keys.roll) < 0.05f)
            {
                // She levels out by herself, unless she flies straight up or down
                var level = Quaternion.LookRotation(heading * Vector3.forward, up);
                float steep = 1f - Mathf.Abs(Vector3.Dot(heading * Vector3.forward, up));
                heading = Quaternion.Slerp(heading, level, dt * 0.7f * Mathf.Clamp01(steep * 3f));
            }

            // How steeply she leaves the world behind: nothing in front of her that she would have to stop for
            float climbs = near == null ? 0f : Mathf.InverseLerp(0.05f, 0.35f, Vector3.Dot(heading * Vector3.forward, (Vector3)(float3)math.normalize(here - near.at)));
            bool hunted = foes.Exists(f => math.length(f.at - here) < 6500.0), may = (room > 900f || climbs > 0.5f && room > 60f) && !hunted;
            // While somebody is after her the drive is jammed, but the engines can still give all they have for a moment
            bool burst = keys.pulse && hunted && spare > 0f && !winded;
            spare = Mathf.MoveTowards(spare, burst ? 0f : 1f, dt * (burst ? 0.30f : 0.22f));
            if (spare <= 0f) winded = true; else if (spare > 0.45f) winded = false;
            if (keys.pulse && !may && !hunted && !pulsing) slowed = Mathf.Max(slowed, 0.4f);
            pulsing = keys.pulse && may;
            if (keys.push != 0f) push = Mathf.Clamp(push + keys.push * dt * 0.8f, 0f, 1f);
            if (keys.brake) push = Mathf.MoveTowards(push, 0f, dt * 1.6f);
            // Never faster than she could still stop before whatever is nearest
            float low = near != null && Landable(near) ? Mathf.Lerp(55f + room * 1.1f, Mathf.Max(1600f, 55f + room * 1.1f), climbs) : float.PositiveInfinity;
            float top = pulsing ? Mathf.Min(Ship.pulse, 260f + room * 0.85f + climbs * (700f + room * 0.6f)) : burst ? Ship.speed * 1.75f : Mathf.Min(Ship.speed * push * Climb(near, room, climbs), low);
            speed = Mathf.Lerp(speed, top, 1f - Mathf.Exp(-dt * (speed > top ? 2.6f : pulsing ? 0.9f + 0.9f * climbs : burst ? 3f : 1.6f)));
            here += (double3)(float3)(heading * Vector3.forward * (speed * dt));
            slowed -= dt;
            heavens.Nearest(here);

            // Nobody flies through a world, or into a star
            foreach (var b in heavens.bodies) if (Landable(b)) Skim(b, dt); else Keep(b.at, b.radius * 1.02f + 26f);
            if (Falls_in(dt)) { }
            else if (heavens.system.hole && math.length(here) < heavens.starRadius * 2.1) { Keep(default, heavens.starRadius * 1.7f); if (slowed <= 0f) { slowed = 4f; ui.Notice("THE EVENT HORIZON", "YOUR SHIP PULLS AWAY", 3f); } }
            else Keep(default, heavens.starRadius * 1.25f);
            if (!heavens.system.hole && math.length(here) < heavens.starRadius * 2.1) { Hurt(9f * dt, false); if (slowed <= 0f) { slowed = 3f; ui.Notice("TOO CLOSE TO THE STAR", "TURN AWAY", 2.4f); } }
            Bump();
            if (cygnus != null) Keep(CygnusPlace(InSol(Cygnus.World)), 120f);
            if (whole <= 0f) { StartCoroutine(Lost()); return; }
            whole = Mathf.Min(1f, whole + dt * (foes.Count > 0 ? 0.002f : 0.012f));
            Burn(dt);

            ship.transform.SetPositionAndRotation(Vector3.zero, heading * Quaternion.Euler(-rate.y * 0.10f, 0f, -rate.x * 0.34f));
            ship.thrust = pulsing ? 1.9f : burst ? 1.6f : 0.12f + 0.88f * push;
            engine.volume = (0.10f + 0.24f * push + (pulsing ? 0.2f : 0f)) * GameSettings.Master * GameSettings.Effects;
            engine.pitch = 0.55f + 0.35f * push + (pulsing ? 0.55f : 0f);
            Look(dt);
            Dust(dt);
            if (keys.fire && Time.time > coolUntil && !pulsing) Fire();
            Fight(keys, dt);
            if (doing != Doing.Flies) return;

            string high = near != null && room < near.radius * 0.5f && Landable(near) ? $"{Mathf.Max(0f, room - 3f):N0} m above ground" : "";
            ui.Dash(speed, pulsing ? "PULSE DRIVE" : burst ? "BURST" : winded && keys.pulse ? "ENGINES TOO HOT" : slowed > 0f && keys.pulse ? "TOO CLOSE FOR PULSE" : hunted ? "DRIVE JAMMED" : speed < 3f ? "HOLDING" : "THRUST", pulsing ? 1f : burst ? spare : push, whole, guard / hangar.Shield, space.rockets, high);
            Marks();
            Glass();
            Offer(keys, near, room);
            // Sooner or later they sleep, and then it comes. Not in the middle of anything.
            if (real && space.flown > 100f && !leaving && !pulsing && foes.Count == 0 && heavens.Depth < 0.05f && doing == Doing.Flies && NightmareDirector.Due(save) && Application.CanStreamedLevelBeLoaded(NightmareDirector.Here)) StartCoroutine(Sleeps());
        }

        float spare = 1f;
        bool winded;

        /// <summary>On her way up her engines give several times as much, until the world is well below her.</summary>
        static float Climb(Heavens.Body from, float room, float climbs) => from == null || !Landable(from) ? 1f : 1f + 4f * climbs * Mathf.InverseLerp(from.radius * 1.4f, from.radius * 0.7f, room);

        /// <summary>The nearest world or the station, and the metres to its surface.</summary>
        (Heavens.Body body, float room, string name) Closest()
        {
            Heavens.Body best = null;
            double room = math.length(heavens.stationAt - here) - (heavens.station.Flower ? Archiostal.Reach * 0.9 : 620.0);
            string name = heavens.station.name;
            foreach (var b in heavens.bodies)
            {
                double far = math.length(b.at - here) - b.radius;
                // Close to the ground it is the ground that counts, and not the sea
                if (far < b.radius * 0.3 && (Landable(b) || b.pictured)) { float h = b.relief.Height((Vector3)(float3)math.normalize(here - b.at)); far -= b.relief.wet ? Mathf.Max(0f, h) : h; }
                if (far < room) { room = far; best = b; name = b.world.name; }
            }
            double star = math.length(here) - heavens.starRadius * 1.6;
            if (star < room) { room = star; best = null; name = heavens.system.star; }
            return (best, (float)room, name);
        }

        void Keep(double3 from, float out_)
        {
            double3 gap = here - from;
            double far = math.length(gap);
            if (far >= out_ || far < 0.001) return;
            here = from + gap / far * out_;
            speed = Mathf.MoveTowards(speed, 40f, Time.deltaTime * 400f);
        }

        /// <summary>Over the ground of a world: she never quite touches it, and whoever dives at it is pulled up, not without paying.</summary>
        void Skim(Heavens.Body b, float dt)
        {
            double far = math.length(here - b.at);
            if (far > b.radius * 1.3) return;
            var up = (Vector3)(float3)((here - b.at) / far);
            float h = b.relief.Height(up);
            // Also what comes in a moment: hills are flown over and not into
            var soon = (Vector3)(float3)math.normalize(here + (double3)(float3)(heading * Vector3.forward * (speed * 0.35f)) - b.at);
            float floor = Mathf.Max(h, b.relief.Height(soon)), least = b.radius + (b.relief.wet ? Mathf.Max(0f, floor) : floor) + (Ship.shape.y > 2f ? 32f : 7f);
            if (far >= least) return;
            float into = -Vector3.Dot(heading * Vector3.forward, up) * speed;
            here = b.at + (double3)(float3)up * math.lerp(far, least, 1f - math.exp(-dt * 9.0));
            if (math.length(here - b.at) < least - 4f) here = b.at + (double3)(float3)up * (double)(least - 4f);
            if (into > 45f && Time.time > scraped) { scraped = Time.time + 1f; Hurt(into * 0.22f, true, -up); }
            var flat = Vector3.ProjectOnPlane(heading * Vector3.forward, up);
            if (flat.sqrMagnitude > 0.01f && into > 0f) heading = Quaternion.Slerp(heading, Quaternion.LookRotation(flat + up * 0.08f, up), 1f - Mathf.Exp(-dt * 4f));
        }
        float scraped;

        /// <summary>Fast into the air of a world: the bow glows, and everything shakes.</summary>
        void Burn(float dt)
        {
            float hot = Mathf.Clamp01((speed - 240f) / 500f) * Mathf.Clamp01(heavens.Depth * 3f);
            if (burning.Count == 0) for (int i = 0; i < 10; i++) burning.Add(Streak.Begin(transform, new Color(1f, 0.52f, 0.20f), Streak.Kind.Stripe, "Heat"));
            var way = heading * Vector3.forward;
            for (int i = 0; i < burning.Count; i++)
            {
                if (hot <= 0.01f) { burning[i].Hide(); continue; }
                float a = i * 0.628f, w = 5f + 3f * Mathf.PerlinNoise(i * 3.1f, Time.time * 7f);
                var at = heading * (ship.Heart + new Vector3(Mathf.Cos(a) * w * Ship.shape.x, Mathf.Sin(a) * w * 0.55f, ShipModel.Length * 0.42f));
                burning[i].Between(at, at - way * (24f + 26f * Mathf.PerlinNoise(i * 5.7f, Time.time * 9f)), 3.2f, hot * (0.5f + 0.7f * Mathf.PerlinNoise(i * 9.3f, Time.time * 13f)));
            }
            shake = Mathf.Max(shake, hot * 0.35f);
        }
        readonly List<Streak> burning = new List<Streak>();

        /// <summary>Metres a second from which on a collision is not any worse: in pulse a single rock would be the end of her.</summary>
        const float Hardest = 330f;

        void Bump()
        {
            // A station is as solid as it looks: its keel, and the mouth is opened only by the harbour master
            var q = Quaternion.Inverse(heavens.stationTurn) * (Vector3)(float3)(here - heavens.stationAt);
            bool lair_ = heavens.port == heavens.den;
            // How much further than any other ship the Cygnus reaches
            float more = Mathf.Max(0f, ship.Reach - 24f);
            if (heavens.station.Flower)
            {
                if (Archiostal.Pushes(ref q, 14f + more * 0.4f))
                {
                    here = heavens.stationAt + (double3)(float3)(heavens.stationTurn * q);
                    if (speed > 60f) { Hurt(Mathf.Min(speed, Hardest) * 0.10f, true); speed = 20f; push = 0f; }
                }
            }
            float wide = (lair_ ? 170f : 84f) + more * 0.4f, tall = (lair_ ? 145f : 58f) + more * 0.2f;
            if (!heavens.station.Flower && Mathf.Abs(q.x) < wide && Mathf.Abs(q.y) < tall && q.z > heavens.station.Stern - 15f && q.z < SpaceStation.Mouth + 24f)
            {
                float x = wide - Mathf.Abs(q.x), y = tall - Mathf.Abs(q.y), z = SpaceStation.Mouth + 24f - q.z;
                if (z < x && z < y) q.z += z; else if (x < y) q.x += Mathf.Sign(q.x) * x; else q.y += Mathf.Sign(q.y) * y;
                here = heavens.stationAt + (double3)(float3)(heavens.stationTurn * q);
                if (speed > 60f) { Hurt(Mathf.Min(speed, Hardest) * 0.10f, true); speed = 20f; push = 0f; }
            }
            MeetsTowers();
            foreach (var r in heavens.rocks)
            {
                if (r.gone) continue;
                float room = r.size * 0.46f + 8f + more * 0.3f;
                if (math.lengthsq(r.at - here) > room * room) continue;
                // Rocks break on the Cygnus, and not the other way round
                Hurt((16f + Mathf.Min(speed, Hardest) * 0.06f) * (more > 0f ? 0.2f : 1f), true);
                Broken(r, false);
                speed *= more > 0f ? 0.9f : 0.4f;
                push *= more > 0f ? 0.95f : 0.5f;
            }
        }

        /// <summary>She breaks up. Somebody tows what is left to the station, and that costs something.</summary>
        IEnumerator Lost()
        {
            doing = Doing.Leaves;
            Sound(smash, 1f, 0.5f);
            blasts.Boom(here, 34f, Moving, Ship.hull, 14);
            Sound(blast, 1f, 0.8f);
            ship.gameObject.SetActive(false);
            NoDust();
            for (float t = 0f; t < 2.6f; t += Time.deltaTime) { black = Mathf.Clamp01(t - 1.6f); ui.Black = black; yield return null; }
            NewSky();
            foreach (var b in burning) b.Hide();
            if (heavens.port == heavens.den) heavens.port = heavens.ports[0];
            int bill = Mathf.Min(space.credits, 2500);
            space.credits -= bill;
            whole = 1f;
            space.docked = true;
            Bring();
            Enter(false);
            ui.Notice("THE HARBOUR MASTER TOWED YOU IN", $"{bill:N0} CREDITS", 6f);
            Snapshot();
        }

        // ------------------------------------------------------------ what the camera does

        void Look(float dt)
        {
            zoom = Mathf.MoveTowards(zoom, pulsing ? 1f : 0f, dt * 1.4f);
            shake = Mathf.MoveTowards(shake, 0f, dt * 2f);
            float size = Mathf.Max(Ship.shape.z, Ship.shape.x);
            var wanted = heading * new Vector3(rate.x * 0.05f, 8.6f * size - rate.y * 0.03f, -(43f + 9f * zoom) * size);
            eyeAt = Vector3.Lerp(eyeAt, wanted, 1f - Mathf.Exp(-dt * 7f));
            float jolt = GameSettings.ReducedMotion ? 0f : shake * 1.6f + zoom * 0.12f;
            var up = heading * Vector3.up;
            view.transform.SetPositionAndRotation(eyeAt, Quaternion.LookRotation(heading * new Vector3(0f, 7f, 90f) - eyeAt, up) * Quaternion.Euler(Mathf.Sin(Time.time * 63f) * jolt, Mathf.Sin(Time.time * 51f) * jolt, 0f));
            view.fieldOfView = Mathf.Lerp(58f, GameSettings.ReducedMotion ? 64f : 78f, zoom) + 4f * push;
            if (gated_ > 0f) Through_gate(size);
            Lens(zoom, shake);
        }

        /// <summary>Specks that rush past, so that one can see how fast it goes.</summary>
        void Dust(float dt)
        {
            if (dust.Count == 0)
                for (int i = 0; i < 26; i++) { dust.Add(Streak.Begin(transform, new Color(0.80f, 0.90f, 1f), Streak.Kind.Stripe, "Dust")); specks.Add((default, 0f)); }
            var way = heading * Vector3.forward;
            float pace = Mathf.Min(speed, 1500f), long_ = Mathf.Lerp(0.5f, 46f, Mathf.InverseLerp(30f, 3000f, speed));
            for (int i = 0; i < dust.Count; i++)
            {
                var (at, life) = specks[i];
                at -= way * (pace * dt);
                life -= dt;
                if (life <= 0f || Vector3.Dot(at - eyeAt, way) < -20f)
                {
                    float a = Random.value * Mathf.PI * 2f, r = Random.Range(22f, 120f);
                    at = way * Random.Range(160f, 420f) + heading * new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
                    life = 5f;
                }
                specks[i] = (at, life);
                dust[i].Between(at, at + way * long_, 0.26f + 0.5f * zoom, Mathf.Clamp01(speed / 90f) * (0.18f + 0.5f * zoom));
            }
        }
        void NoDust() { foreach (var d in dust) d.Hide(); }

        void Marks()
        {
            ui.MarksBegin();
            void On(double3 what, float surface, string name, Color c)
            {
                double far = math.length(what - here) - surface;
                string how = far < 1000.0 ? $"{far:0} m" : far < 100000.0 ? $"{far / 1000.0:0.0} km" : $"{far / 1000.0:0} km";
                if (speed > 50f && far > 2000.0) { int s = (int)(far / speed); how += s < 60 ? $"  \u00b7  {s} s" : $"  \u00b7  {s / 60} min"; }
                ui.Mark(view, Heavens.Drawn(what, here).at, name.ToUpperInvariant(), how, c);
            }
            bool below = heavens.Depth > 0.3f;
            HermitMark(On);
            HomeMarks(On);
            if (orion != null) On(orionAt, 0f, "Orion Mascar", Vengeful);
            foreach (var p in heavens.ports)
            {
                double far = math.length(p.at - here);
                if (p == heavens.den) { bool met = far < 30000.0 || space.cleared.Contains(space.system); if (!below) On(p.at, 330f, met ? p.station.name : "Unknown signal", new Color(1f, 0.36f, 0.26f)); }
                else if (p == heavens.ports[0] ? !below : p == heavens.port && far < 90000.0) On(p.at, 330f, p.station.name, p.station.light);
            }
            // The worlds one could mean: those the ship points at, and the nearest
            var way = heading * Vector3.forward;
            Heavens.Body meant = null;
            float best = 0.985f;
            foreach (var b in heavens.bodies)
            {
                float d = Vector3.Dot(((Vector3)(float3)math.normalize(b.at - here)), way);
                if (d > best) { best = d; meant = b; }
            }
            if (meant != null) On(meant.at, meant.radius, meant.world.name, new Color(0.80f, 0.86f, 0.95f));
            TownMarks(Vector3.zero, 60f);
            ui.MarksEnd();
        }

        void Offer(Keys keys, Heavens.Body near, float room)
        {
            double far = math.length(heavens.stationAt - here);
            string offer = null;
            System.Action does = null;
            bool friends = heavens.port != heavens.den || Peace;
            Den(keys, ref offer, ref does);
            // Nobody opens a gate for a pod, and the Earth is not the way back: it has to come down by itself
            bool pod = save.station.Adrift;
            if (offer != null) { }
            else if (!pod && Leads(ref offer, ref does)) { }
            else if (!pod && OverCygnus && !pulsing && foes.Count == 0) { offer = "Board the Cygnus Terra Imperius"; does = Boarding; }
            else if (!pod && far < 2600.0 && !pulsing && friends && !(foes.Count > 0 && far > (heavens.station.Flower ? 1900.0 : 900.0)) && Barred) ui.Mode("THE WARDS ARE SHUT");
            else if (!pod && far < 2600.0 && !pulsing && friends && !(foes.Count > 0 && far > (heavens.station.Flower ? 1900.0 : 900.0))) { offer = $"Dock at {heavens.station.name}"; does = () => StartCoroutine(Dock()); }
            else if (!pod && !pulsing && foes.Count == 0 && OverHome(near, room, ref offer, ref does)) { }
            else if (OverHermit(near) && !pulsing && foes.Count == 0) { offer = "Land at Khazglar\u2019s hermitage"; does = () => StartCoroutine(Touch(near, Olympus.At(Olympus.Pad))); }
            else if (OverBunker(near) && !pulsing && foes.Count == 0) { offer = "Land before the old bunker"; does = () => StartCoroutine(Touch(near, Caloris.At(Caloris.Pad))); }
            else if (OverManor(near) && !pulsing && foes.Count == 0) { offer = "Land at Tyrotaronus\u2019s house"; does = () => StartCoroutine(Touch(near, Tamez.At(Tamez.Pad))); }
            else if (OverPost(near) is Bastion below_ && !pulsing && foes.Count == 0) { offer = $"Land before {(below_ == Bastion.Venus ? "the base of Nox Imperia" : below_.name)}"; does = () => StartCoroutine(Touch(near, below_.At(Bastion.Pad))); }
            else if (OverCourt(near) && !pulsing && foes.Count == 0) { offer = "Land at the Citadel el Erisconos"; does = () => StartCoroutine(Touch(near, Erisconos.At(Erisconos.Pad))); }
            else if (OverCity(near) && !pulsing && foes.Count == 0) { offer = "Land in Karribassa"; does = () => StartCoroutine(Touch(near, Karribassa.At(Karribassa.Pad))); }
            else if (OverMetro(near) is Metropolis great_ && !pulsing && foes.Count == 0) { offer = $"Land at the spaceport of {great_.name}"; does = () => StartCoroutine(Touch(near, great_.At(great_.Pad))); }
            else if (near != null && Landable(near) && Guided(near, room, ref offer, ref does)) { }
            else if (near != null && Landable(near) && room < 190f && !pulsing && foes.Count == 0)
            {
                // Only looked for now and then: it is a good deal of ground
                if (Time.time > searched) { searched = Time.time + 0.25f; spot = Spot(near); }
                if (spot is Vector3 on) { offer = $"Land on {near.world.name}"; does = () => StartCoroutine(Touch(near, on)); }
                else ui.Mode(near.relief.wet && near.relief.Drowned((Vector3)(float3)math.normalize(here - near.at)) ? near.world.seaGlow ? "THAT WOULD MELT HER" : "NOTHING BUT WATER" : "TOO STEEP TO LAND");
            }
            // With nothing else to do she can look after herself for a while
            bool idle = Ship.number != Decks.Pod && offer == null && !pulsing && foes.Count == 0 && heavens.Within == null && far > 2600.0 && lair != Lair.Fights;
            if (idle) { offer = $"Walk about in the {Ship.name}"; does = () => StartCoroutine(Boards(1, "helm")); }
            // It is only said while the engines are off, or it would be there all the time
            ui.Prompt(idle && push > 0.1f ? null : offer);
            if (!keys.use || does == null) return;
            ui.Prompt(null);
            does();
        }
        float searched;
        Vector3? spot;

        // ------------------------------------------------------------ rocks

        void Broken(Heavens.Rock rock, bool shot)
        {
            Near(smash, rock.at, 0.8f, Random.Range(0.55f, 0.75f));
            blasts.Boom(rock.at, rock.size * 0.55f, Vector3.zero, Color.gray, 6);
            var (id, many) = heavens.Break(rock);
            if (!shot) return;
            save.belongings.Add(id, many);
            ui.Gain($"+{many}  {Items.Called(id)}");
        }

        // ------------------------------------------------------------ further than that

        IEnumerator Jump(StarSystem to)
        {
            doing = Doing.Jumps;
            ui.Prompt(null);
            ui.Letterbox(true);
            ui.Notice($"{Galaxy.Distance(heavens.system, to):N0} LIGHT YEARS", to.name.ToUpperInvariant(), 5f);
            Sound(warp, 0.9f);
            AudioDirector.Instance?.FadeMusic(0.35f, 1f);
            var way = heading * Vector3.forward;
            // She draws the stars together, and is through
            var lines = new List<Streak>();
            for (int i = 0; i < 70; i++) lines.Add(Streak.Begin(transform, i % 3 == 0 ? heavens.station.light : new Color(0.72f, 0.86f, 1f), Streak.Kind.Stripe, "Line"));
            var tube = SpaceSkins.Fire(3, new Color(0.75f, 0.92f, 1f), Color.Lerp(Ship.engine, new Color(0.25f, 0.45f, 1f), 0.5f));
            var walls = SpaceSkins.Put(transform, SpaceSkins.Pipe, tube, "Tunnel");
            foreach (var b in burning) b.Hide();
            const float Long = 4.6f;
            bool there = false;
            for (float t = 0f; t < Long; t += Time.deltaTime)
            {
                float k = Mathf.Clamp01(t / 1.4f), end = Mathf.Clamp01((Long - t) / 0.8f);
                NoDust();
                ship.thrust = 2f;
                ship.transform.SetPositionAndRotation(way * (k * k * 14f), heading * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 3f) * 2f));
                view.fieldOfView = Mathf.Lerp(62f, GameSettings.ReducedMotion ? 70f : 104f, k * end);
                float jolt = GameSettings.ReducedMotion ? 0f : 0.35f * k * end;
                view.transform.rotation = Quaternion.LookRotation(way * 90f + heading * new Vector3(0f, 7f, 0f) - eyeAt, heading * Vector3.up) * Quaternion.Euler(Mathf.Sin(t * 60f) * jolt, Mathf.Sin(t * 47f) * jolt, 0f);
                walls.transform.localRotation = heading;
                walls.transform.localPosition = way * -120f;
                walls.transform.localScale = new Vector3(95f, 95f, 1500f);
                tube.SetFloat("_Power", 1.7f * k * k * end);
                Lens(0.4f + 0.6f * k * end, 0f);
                for (int i = 0; i < lines.Count; i++)
                {
                    float a = i * 2.39996f, r = 26f + 150f * Mathf.Repeat(i * 0.618f, 1f), z = 420f - Mathf.Repeat(t * (900f + 900f * k) + i * 97f, 560f);
                    var at = heading * new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, z);
                    lines[i].Between(at, at + way * (20f + 220f * k), 0.7f + 1.4f * k, 1.1f * k * end);
                }
                black = t > 2.1f && t < 2.7f ? Mathf.Sin((t - 2.1f) / 0.6f * Mathf.PI) * 0.9f : 0f;
                ui.Black = black;
                if (!there && t > 2.4f)
                {
                    there = true;
                    hangar.Jump(to);
                    var keep = heading;
                    Destroy(heavens.gameObject);
                    heavens = Heavens.Begin(transform, to);
                    heavens.Taken = Dug;
            heavens.Cleared = Gaps;
                    key.color = heavens.light;
                    truce = "";
                    space.ground = new Grounded();
                    NewSky();
                    // Out of it a little way before the station, and looking at it
                    var mouth = heavens.stationTurn * Vector3.forward;
                    here = heavens.stationAt + (double3)(float3)(mouth * 5200f + heavens.stationTurn * new Vector3(900f, 420f, 0f));
                    heading = Quaternion.LookRotation((Vector3)(float3)math.normalize(heavens.stationAt - here));
                    var turn = heading * Quaternion.Inverse(keep);
                    eyeAt = turn * eyeAt;
                    way = heading * Vector3.forward;
                    view.transform.position = eyeAt;
                    Snapshot();
                }
                yield return null;
            }
            foreach (var l in lines) Destroy(l.gameObject);
            Destroy(walls.gameObject);
            Destroy(tube);
            speed = Ship.speed * 0.6f;
            push = 0.5f;
            pulsing = false;
            ui.Letterbox(false);
            AudioDirector.Instance?.FadeMusic(0.72f, 2f);
            doing = Doing.Flies;
            ui.Flying(true);
            var s = heavens.station;
            if (ToCarax && to.id == Pinnacle.Next) { Reaches_Carax(); yield break; }
            ui.Notice(s.Flies.ToUpperInvariant(), heavens.system.name.ToUpperInvariant(), 5f, $"{s.name}  \u00b7  {s.trade}  \u00b7  {s.Wealth}" + (heavens.den != null && !space.cleared.Contains(space.system) ? "\nPirates have a station in this system" : ""));
            Wanders_();
        }

        // ------------------------------------------------------------ away from here

        /// <summary>Down to the square in New London, where the story left from, or to the station on the ice, where it began.</summary>
        IEnumerator Land(bool south)
        {
            doing = Doing.Leaves;
            ui.Letterbox(true);
            ui.Notice("THE EARTH", south ? "ANTARCTICA" : "NEW LONDON", 4f);
            Sound(motor, 0.4f);
            for (float t = 0f; t < 1.6f; t += Time.deltaTime)
            {
                heading *= Quaternion.Euler(9f * Time.deltaTime, 0f, 0f);
                here += (double3)(float3)(heading * Vector3.forward * (speed * Time.deltaTime));
                ship.transform.rotation = heading;
                Look(Time.deltaTime);
                shake = 0.4f;
                yield return null;
            }
            space.landed = true;
            space.docked = false;
            space.berth = new Moorage();
            save.place = south ? new Place { scene = "Antarctica", x = 1.6f, z = -9f, heading = 180f, orbit = 180f } : new Place { scene = "Antarctica", roaming = true, latitude = Escape.LondonLatitude, longitude = Escape.LondonLongitude };
            yield return To("Antarctica");
        }

        /// <summary>They put her on her course and close their eyes. What comes then is in NightmareDirector.cs, and it brings them back here.</summary>
        IEnumerator Sleeps()
        {
            doing = Doing.Leaves;
            ui.Prompt(null);
            ui.Letterbox(true);
            ui.Speak("", "Orion has the watch. You close your eyes, only for a moment.");
            AudioDirector.Instance?.FadeMusic(0f, 2.5f);
            for (float t = 0f; t < 4.2f; t += Time.deltaTime)
            {
                here += (double3)(float3)(heading * Vector3.forward * (speed * Time.deltaTime));
                Look(Time.deltaTime);
                Dust(Time.deltaTime);
                yield return null;
            }
            Snapshot();
            yield return To(NightmareDirector.Here);
        }
    }
}
