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

        class Bolt { public Streak look; public Vector3 at, way; public float left; }
        readonly List<Bolt> bolts = new List<Bolt>();
        class Burst { public Streak ball; public double3 at; public float age, size; }
        readonly List<Burst> bursts = new List<Burst>();

        ShipDesign Ship => hangar.Flown;

        void Bring()
        {
            if (ship != null) Destroy(ship.gameObject);
            ship = ShipModel.Begin(transform, Ship);
        }

        /// <summary>Into the system of the save: beside the station, beside the Earth, or on foot in the hall.</summary>
        void Arrive(bool docked)
        {
            if (heavens != null) Destroy(heavens.gameObject);
            heavens = Heavens.Begin(transform, Galaxy.Get(space.system));
            key.color = heavens.light;
            whole = 1f;
            Bring();
            var earth = heavens.bodies.Find(b => b.world.id == "earth");
            if (docked) { Enter(false); return; }
            var mouth = heavens.stationTurn * Vector3.forward;
            if (FromEarth && earth != null)
            {
                // Out of the air of the Earth, with the station ahead
                double3 to = math.normalize(heavens.stationAt - earth.at);
                here = earth.at + to * (earth.radius * 1.22);
                heading = Quaternion.LookRotation((Vector3)(float3)to);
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
            doing = Doing.Flies;
            ui.Flying(true);
            Settle();
            if (!space.taught)
            {
                space.taught = true;
                ui.Notice("THE NOSTRA IS YOURS", "FLY", 11f, Mobile.On ? "Your right thumb steers. Your left thumb pushes and brakes. Hold PULSE to cross from world to world." : "The mouse steers.  W and S push and brake.  A and D roll.  Hold Shift for the pulse drive.  F fires.  M opens the galaxy.");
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
            if (Mathf.Abs(keys.roll) < 0.05f)
            {
                // She levels out by herself, unless she flies straight up or down
                var level = Quaternion.LookRotation(heading * Vector3.forward, Vector3.up);
                float steep = 1f - Mathf.Abs(Vector3.Dot(heading * Vector3.forward, Vector3.up));
                heading = Quaternion.Slerp(heading, level, dt * 0.7f * Mathf.Clamp01(steep * 3f));
            }

            var (near, room, name) = Closest();
            bool may = room > 900f;
            if (keys.pulse && !may && !pulsing) slowed = Mathf.Max(slowed, 0.4f);
            pulsing = keys.pulse && may;
            if (keys.push != 0f) push = Mathf.Clamp(push + keys.push * dt * 0.8f, 0f, 1f);
            if (keys.brake) push = Mathf.MoveTowards(push, 0f, dt * 1.6f);
            // Never faster than she could still stop before whatever is nearest
            float top = pulsing ? Mathf.Min(Ship.pulse, 260f + room * 0.85f) : Ship.speed * push;
            speed = Mathf.Lerp(speed, top, 1f - Mathf.Exp(-dt * (speed > top ? 2.6f : pulsing ? 0.9f : 1.6f)));
            here += (double3)(float3)(heading * Vector3.forward * (speed * dt));
            slowed -= dt;

            // Nobody flies through a world, or into a star
            foreach (var b in heavens.bodies) Keep(b.at, b.radius * 1.045f + 26f);
            Keep(default, heavens.starRadius * 1.25f);
            if (math.length(here) < heavens.starRadius * 2.1) { Hurt(9f * dt, false); if (slowed <= 0f) { slowed = 3f; ui.Notice("TOO CLOSE TO THE STAR", "TURN AWAY", 2.4f); } }
            Bump();
            if (whole <= 0f) { StartCoroutine(Lost()); return; }
            whole = Mathf.Min(1f, whole + dt * 0.006f);

            ship.transform.SetPositionAndRotation(Vector3.zero, heading * Quaternion.Euler(-rate.y * 0.10f, 0f, -rate.x * 0.34f));
            ship.thrust = pulsing ? 1.9f : 0.12f + 0.88f * push;
            engine.volume = (0.10f + 0.24f * push + (pulsing ? 0.2f : 0f)) * GameSettings.Master * GameSettings.Effects;
            engine.pitch = 0.55f + 0.35f * push + (pulsing ? 0.55f : 0f);
            Look(dt);
            Dust(dt);
            if (keys.fire && Time.time > coolUntil && !pulsing) Fire();

            ui.Dash(speed, pulsing ? "PULSE DRIVE" : slowed > 0f && keys.pulse ? "TOO CLOSE FOR PULSE" : speed < 3f ? "ADRIFT" : "THRUST", pulsing ? 1f : push, whole);
            Marks();
            Offer(keys, near, room);
            // Sooner or later they sleep, and then it comes. Not in the middle of anything.
            if (real && space.flown > 100f && !leaving && !pulsing && NightmareDirector.Due(save) && Application.CanStreamedLevelBeLoaded(NightmareDirector.Here)) StartCoroutine(Sleeps());
        }

        /// <summary>The nearest world or the station, and the metres to its surface.</summary>
        (Heavens.Body body, float room, string name) Closest()
        {
            Heavens.Body best = null;
            double room = math.length(heavens.stationAt - here) - 620.0;
            string name = heavens.station.name;
            foreach (var b in heavens.bodies)
            {
                double far = math.length(b.at - here) - b.radius;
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

        void Bump()
        {
            // The station is as solid as it looks: its keel, and the mouth is opened only by the harbour master
            var q = Quaternion.Inverse(heavens.stationTurn) * (Vector3)(float3)(here - heavens.stationAt);
            if (Mathf.Abs(q.x) < 84f && Mathf.Abs(q.y) < 58f && q.z > -345f && q.z < SpaceStation.Mouth + 24f)
            {
                float x = 84f - Mathf.Abs(q.x), y = 58f - Mathf.Abs(q.y), z = SpaceStation.Mouth + 24f - q.z;
                if (z < x && z < y) q.z += z; else if (x < y) q.x += Mathf.Sign(q.x) * x; else q.y += Mathf.Sign(q.y) * y;
                here = heavens.stationAt + (double3)(float3)(heavens.stationTurn * q);
                if (speed > 60f) { Hurt(speed * 0.10f, true); speed = 20f; push = 0f; }
            }
            foreach (var r in heavens.rocks)
            {
                if (r.gone) continue;
                float room = r.size * 0.46f + 8f;
                if (math.lengthsq(r.at - here) > room * room) continue;
                Hurt(16f + speed * 0.06f, true);
                Broken(r, false);
                speed *= 0.4f;
                push *= 0.5f;
            }
        }

        void Hurt(float much, bool loud)
        {
            whole -= much / Ship.armour;
            if (!loud) return;
            Sound(smash, 0.9f, 0.7f);
            shake = 1f;
        }

        /// <summary>She breaks up. Somebody tows what is left to the station, and that costs something.</summary>
        IEnumerator Lost()
        {
            doing = Doing.Leaves;
            Sound(smash, 1f, 0.5f);
            Flash(here, 90f);
            ship.gameObject.SetActive(false);
            for (float t = 0f; t < 1.6f; t += Time.deltaTime) { black = Mathf.Clamp01(t - 0.6f); ui.Black = black; yield return null; }
            int bill = Mathf.Min(space.credits, 2500);
            space.credits -= bill;
            whole = 1f;
            space.docked = true;
            ship.gameObject.SetActive(true);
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
            On(heavens.stationAt, 330f, heavens.station.name, heavens.station.light);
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
            ui.MarksEnd();
        }

        void Offer(Keys keys, Heavens.Body near, float room)
        {
            double far = math.length(heavens.stationAt - here);
            string offer = null;
            bool dock = far < 2600.0 && !pulsing;
            bool earth = near != null && near.world.id == "earth" && heavens.system.id == "sol" && room < near.radius * 0.45f && !pulsing;
            if (dock) offer = $"Dock at {heavens.station.name}";
            else if (earth) offer = "Set down in New London";
            else if (near != null && room < near.radius * 0.25f && !pulsing) offer = null;
            ui.Prompt(offer);
            if (!keys.use || offer == null) return;
            ui.Prompt(null);
            if (dock) StartCoroutine(Dock());
            else StartCoroutine(Land());
        }

        // ------------------------------------------------------------ guns

        int side;
        void Fire()
        {
            coolUntil = Time.time + (Ship.make == ShipDesign.Make.Interceptor ? 0.11f : 0.17f);
            side = -side;
            if (side == 0) side = 1;
            var from = ship.transform.TransformPoint(new Vector3(side * 0.112f * Ship.shape.x, 0.058f * Ship.shape.y, 0.2f * Ship.shape.z) * ShipModel.Length);
            // They meet far ahead, where the ship points
            var goal = heading * new Vector3(0f, 0f, 1600f);
            var bolt_ = bolts.Find(b => b.left <= 0f);
            if (bolt_ == null) bolts.Add(bolt_ = new Bolt { look = Streak.Begin(transform, Ship.engine, Streak.Kind.Stripe, "Bolt") });
            bolt_.at = from; bolt_.way = (goal - from).normalized; bolt_.left = 1.4f;
            Sound(bolt, 0.22f, Random.Range(1.5f, 1.7f));
        }

        void Shots(float dt)
        {
            var moved = doing == Doing.Flies ? heading * Vector3.forward * (speed * dt) : Vector3.zero;
            foreach (var b in bolts)
            {
                if (b.left <= 0f) continue;
                b.left -= dt;
                float step = (1500f + speed) * dt;
                var rock = heavens.Hit(here + (double3)(float3)b.at, b.way, step, out float far);
                if (rock != null)
                {
                    var at = here + (double3)(float3)(b.at + b.way * far);
                    b.left = 0f;
                    b.look.Hide();
                    rock.heart -= 14f * (1f + 0.25f * Ship.grade);
                    Flash(at, rock.heart <= 0f ? rock.size * 1.5f : 9f);
                    if (rock.heart <= 0f) Broken(rock, true); else Sound(thud, 0.18f, 1.6f);
                    continue;
                }
                b.at += b.way * step - moved;
                if (b.left <= 0f) b.look.Hide(); else b.look.Between(b.at, b.at + b.way * 26f, 0.9f, 1.6f);
            }
            foreach (var f in bursts)
            {
                if (f.age >= 1f) { f.ball.Hide(); continue; }
                f.age += dt * 1.9f;
                var (at, s) = Heavens.Drawn(f.at, here);
                f.ball.Around(at, f.size * s * (0.6f + 1.5f * Mathf.Sqrt(f.age)), 1.7f * (1f - f.age));
            }
        }

        void Flash(double3 at, float size)
        {
            var f = bursts.Find(b => b.age >= 1f);
            if (f == null) bursts.Add(f = new Burst { ball = Streak.Begin(transform, new Color(1f, 0.72f, 0.42f), Streak.Kind.Ball, "Burst") });
            f.at = at; f.size = size; f.age = 0f;
        }

        void Broken(Heavens.Rock rock, bool shot)
        {
            Sound(smash, 0.6f, Random.Range(0.55f, 0.75f));
            Flash(rock.at, rock.size * 1.7f);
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
                    key.color = heavens.light;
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
            speed = Ship.speed * 0.6f;
            push = 0.5f;
            pulsing = false;
            ui.Letterbox(false);
            AudioDirector.Instance?.FadeMusic(0.72f, 2f);
            doing = Doing.Flies;
            ui.Flying(true);
            var s = heavens.station;
            ui.Notice(s.realm.ToUpperInvariant(), heavens.system.name.ToUpperInvariant(), 5f, $"{s.name}  \u00b7  {s.trade}  \u00b7  {s.Wealth}");
        }

        // ------------------------------------------------------------ away from here

        /// <summary>Down to the square in New London, where the story left from.</summary>
        IEnumerator Land()
        {
            doing = Doing.Leaves;
            ui.Letterbox(true);
            ui.Notice("THE EARTH", "NEW LONDON", 4f);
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
            save.place = new Place { scene = "Antarctica", roaming = true, latitude = Escape.LondonLatitude, longitude = Escape.LondonLongitude };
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
