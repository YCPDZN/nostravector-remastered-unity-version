using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>Into a station, out of it again, and on foot in between: the hall with its pads, the people there, and whom one can speak to.</summary>
    public partial class SpaceDirector
    {
        /// <summary>The hall, for as long as somebody is in it.</summary>
        Transform inside;
        PrologueActor walker;
        Vector3 feet;
        float facing, orbit = 180f, tilt = 8f, reach = 4.6f;
        readonly List<(ShipModel model, int pad)> shown = new List<(ShipModel, int)>();

        class Person { public PrologueActor who; public string name = ""; public string[] lines = Array.Empty<string>(); public Vector3 from, to; public float waits, home; public int said; public bool walks; }
        readonly List<Person> people = new List<Person>();
        Person speaker;
        float talks;

        static readonly string[] Dealer =
        {
            "Six on the pads today, and every one of them the only one of her name. Have a walk round.", "They are all sisters of an old Federation hull. The Nostra's, if you believe the stories.", "I take ships in part exchange. I do not take excuses about the scratches.",
            "Read the plate before you buy. She keeps her name, and you will be the one shouting it."
        };
        static readonly string[] Trader =
        {
            "Ore, stones, crystal. If it came out of a rock I will weigh it.", "Prices are what they are. Try the next system if you think it is better there. It might be.", "Warp cells are fresh this week. One takes you two and a half thousand light years, give or take a prayer.",
            "Sunstone? For that I would close the shop and buy you lunch."
        };
        static readonly string[] Courier =
        {
            "Parcels do not ask what is in them, and neither should you.", "The further it goes, the better it pays. That is the whole trade.", "One at a time. The last pilot took three and we found two."
        };
        static readonly string[] Master =
        {
            "Ten slots to a pilot, and not one more. The eleventh always ends up in somebody's way.", "I can have any of yours on the pad before you have finished your sentence.", "Pad one is yours for as long as you stay. We do not charge. We do remember."
        };
        static readonly string[] Passers =
        {
            "I came for a week. That was four years ago.", "Is that the Nostra out there? I had a poster of her.", "They say Hawthorne has ships as far out as Vesnis now.", "The coffee is better on the terrace. Everything is better on the terrace.",
            "I sold a Courier here last month and I still dream about her.", "Never fly pulse with something in your cargo you are fond of.", "Somebody screamed at nothing on pad four last night. Nightmares, the medic said. There is a lot of it about.", "My sister works in the wheel. She says you stop noticing after a year.",
            "If you see rocks that glitter, shoot first and be rich afterwards.", "The station master counts slots in her sleep. Ten, ten, ten."
        };

        static readonly string[] Fence =
        {
            "I did not ask where you got it, so do not ask me where it goes.", "We pay better than the honest ones. That is how you know we are not.", "You broke a lot of my friends out there. Friends are expensive. Buy something.", "Nobody saw you here. Nobody ever sees anybody here."
        };
        static readonly string[] Crew =
        {
            "You are the one who came through the front door. Respect.", "I was an accountant. Do not laugh. I still am.", "Touch my drink and you go out of the mouth without a ship.", "Hawthorne's people came once and offered us uniforms. Uniforms!", "Is it true you can hear them scream out there? It is not true. I checked."
        };

        // ------------------------------------------------------------ in and out

        /// <summary>The harbour master has the ship: round to the mouth, in through it, and down onto the pad.</summary>
        IEnumerator Dock()
        {
            doing = Doing.Docks;
            pulsing = false;
            ui.Letterbox(true);
            ui.Notice("INITIATING DOCKING PROCEDURE", heavens.station.name.ToUpperInvariant(), 6f, "Space station");
            Sound(beep, 0.6f);
            engine.volume = 0.12f;
            Quaternion turn = heavens.stationTurn, back = turn * Quaternion.Euler(0f, 180f, 0f), had = heading;
            double3 Place(float x, float y, float z) => heavens.stationAt + (double3)(float3)(turn * new Vector3(x, y, z));
            var start = here;
            var q = Quaternion.Inverse(turn) * (Vector3)(float3)(start - heavens.stationAt);
            // Whoever comes from behind is taken round it first
            var via = q.z < SpaceStation.Mouth + 260f ? new Vector3(Mathf.Sign(q.x == 0f ? 1f : q.x) * 420f, 90f, SpaceStation.Mouth + 420f) : new Vector3(q.x * 0.35f, q.y * 0.35f, Mathf.Max(SpaceStation.Mouth + 520f, q.z * 0.55f));
            Vector3 gate = new Vector3(0f, -4f, SpaceStation.Mouth + 210f), door = new Vector3(0f, -4f, SpaceStation.Mouth - 20f);
            Vector3 On(float u) => Curve(q, via, gate, u);
            float long_ = Mathf.Clamp((q - gate).magnitude / 260f, 3.4f, 7.5f);
            for (float t = 0f; t < long_ + 2.6f; t += Time.deltaTime)
            {
                float dt = Time.deltaTime;
                Vector3 at, ahead;
                if (t < long_) { float u = Mathf.SmoothStep(0f, 1f, t / long_); at = On(u); ahead = On(Mathf.Min(1f, u + 0.03f)) - at; if (ahead.sqrMagnitude < 0.01f) ahead = door - gate; }
                else { float u = (t - long_) / 2.6f; at = Vector3.Lerp(gate, door, u * u * 0.6f + u * 0.4f); ahead = door - gate; }
                here = Place(at.x, at.y, at.z);
                var goal = Quaternion.LookRotation(turn * ahead, turn * Vector3.up);
                heading = Quaternion.Slerp(heading, goal, 1f - Mathf.Exp(-dt * 2.6f));
                rate = Vector2.Lerp(rate, Vector2.zero, dt * 3f);
                ship.transform.SetPositionAndRotation(Vector3.zero, heading);
                ship.thrust = 0.35f;
                push = 0.3f; speed = 60f;
                Look(dt);
                Dust(dt);
                black = Mathf.Clamp01((t - long_ - 1.9f) / 0.6f);
                ui.Black = black;
                yield return null;
            }
            black = 1f;
            ui.Black = 1f;
            yield return null;
            Enter(true);
        }

        static Vector3 Curve(Vector3 a, Vector3 b, Vector3 c, float u) => Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(b, c, u), u);

        /// <param name="flying">She comes down in front of us. Otherwise she stands there already.</param>
        void Enter(bool flying)
        {
            space.docked = true;
            space.port = heavens.station.id;
            space.ground = new Grounded();
            NewSky();
            foreach (var b in burning) b.Hide();
            if (!space.visited.Contains(space.system)) space.visited.Add(space.system);
            NoDust();
            ui.Flying(false);
            here = heavens.stationAt;
            inside = heavens.station.Inside(transform);
            // The hall lies as the station lies, so the worlds outside its mouth are where they were
            transform.rotation = Quaternion.Inverse(heavens.stationTurn);
            inside.localRotation = heavens.stationTurn;
            key.intensity = 0.35f;
            heavens.Indoors();
            Fill();
            Populate();
            if (flying) StartCoroutine(Touchdown());
            else { Rest(); Step(false); }
        }

        /// <summary>Everything in the hall is said in its own terms: the mouth at +z.</summary>
        void Rest()
        {
            ship.transform.SetParent(inside, false);
            ship.transform.localPosition = SpaceStation.Own + new Vector3(0f, SpaceStation.Stand, 0f);
            ship.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            ship.thrust = 0f;
            engine.volume = 0f;
            if (ship.transform.Find("Legs") == null) SpaceStation.Legs(ship.transform, Ship);
        }

        IEnumerator Touchdown()
        {
            ui.Letterbox(true);
            ship.transform.SetParent(inside, false);
            SpaceStation.Legs(ship.transform, Ship);
            Vector3 from = new Vector3(0f, 15f, SpaceStation.Front + 60f), over = SpaceStation.Own + new Vector3(0f, 9f, 4f), down = SpaceStation.Own + new Vector3(0f, SpaceStation.Stand, 0f);
            const float In = 5.6f, Down = 2.6f;
            for (float t = 0f; t < In + Down + 0.7f; t += Time.deltaTime)
            {
                float u = Mathf.Clamp01(t / In), e = 1f - (1f - u) * (1f - u), d = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - In * 0.92f) / Down));
                ship.transform.localPosition = Vector3.Lerp(Vector3.Lerp(from, over, e), down, d);
                ship.transform.localRotation = Quaternion.Euler(Mathf.Sin(u * Mathf.PI) * -3f, 180f, Mathf.Sin(t * 0.9f) * 1.5f * (1f - d));
                ship.thrust = Mathf.Lerp(0.55f, 0f, d);
                engine.volume = 0.16f * (1f - d) * GameSettings.Master * GameSettings.Effects;
                // First with her down the hall, then from the side as she sinks
                if (t < In * 0.66f) { view.transform.SetPositionAndRotation(ship.transform.localPosition + new Vector3(9f, 6.5f, 44f), Quaternion.LookRotation(new Vector3(-6f, -6f, -60f))); view.fieldOfView = 60f; }
                else { view.transform.SetPositionAndRotation(new Vector3(-27f + t * 0.5f, 4.2f, 19f), Quaternion.LookRotation(ship.transform.localPosition + new Vector3(0f, 3f, 0f) - new Vector3(-27f + t * 0.5f, 4.2f, 19f))); view.fieldOfView = 52f; }
                if (t > In + Down * 0.9f && t - Time.deltaTime <= In + Down * 0.9f) { Sound(thud, 0.7f, 0.6f); }
                black = Mathf.Clamp01(1f - t / 0.7f);
                ui.Black = black;
                yield return null;
            }
            Rest();
            ui.Letterbox(false);
            var s = heavens.station;
            ui.Notice("WELCOME ABOARD", s.name.ToUpperInvariant(), 6.5f, $"{s.realm}  \u00b7  {s.trade}  \u00b7  {s.Wealth}  \u00b7  {s.mood}");
            Step(true);
            Snapshot();
        }

        /// <summary>The wanderer beside their ship, with their hands back.</summary>
        void Step(bool fresh)
        {
            if (walker == null)
            {
                walker = PrologueActor.Cast("Wanderer", save.look, catalog, inside);
                Armoury.Dress(walker, save.look, catalog, save.belongings);
                walker.pace = 0f;
            }
            feet = SpaceStation.Own + new Vector3(8.4f, 0.14f, -9f);
            facing = 180f;
            orbit = 180f;
            tilt = 7f;
            walker.gameObject.SetActive(true);
            doing = Doing.Walks;
            placed = false;
            if (!fresh) black = Mathf.Max(black, 0.6f);
        }

        IEnumerator TakeOff()
        {
            doing = Doing.Leaves;
            ui.Prompt(null);
            ui.Letterbox(true);
            walker.gameObject.SetActive(false);
            Sound(motor, 0.5f);
            Vector3 down = ship.transform.localPosition, over = down + new Vector3(0f, 10f, 3f), out_ = new Vector3(0f, 16f, SpaceStation.Front + 80f);
            for (float t = 0f; t < 6.4f; t += Time.deltaTime)
            {
                float up = Mathf.SmoothStep(0f, 1f, t / 2.2f), round = Mathf.SmoothStep(0f, 1f, (t - 1.2f) / 2.2f), away = Mathf.Clamp01((t - 3.2f) / 3f);
                ship.transform.localPosition = Vector3.Lerp(Vector3.Lerp(down, over, up), out_, away * away);
                ship.transform.localRotation = Quaternion.Euler(0f, 180f + 180f * round, 12f * Mathf.Sin(round * Mathf.PI));
                ship.thrust = 0.3f + 0.7f * away;
                engine.volume = (0.14f + 0.2f * away) * GameSettings.Master * GameSettings.Effects;
                var eye = new Vector3(-16f, 5.2f, -27f);
                view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(ship.transform.localPosition + new Vector3(0f, 2f, 0f) - eye));
                view.fieldOfView = 56f;
                black = Mathf.Clamp01((t - 5.6f) / 0.7f);
                ui.Black = black;
                yield return null;
            }
            // And out in front of the mouth she is ours again
            Empty();
            space.docked = false;
            Bring();
            var turn = heavens.stationTurn;
            here = heavens.stationAt + (double3)(float3)(turn * new Vector3(0f, 0f, SpaceStation.Mouth + 260f));
            heading = turn;
            speed = Ship.speed * 0.6f;
            push = 0.6f;
            whole = 1f;
            Settle();
            ui.Letterbox(false);
            ui.Flying(true);
            doing = Doing.Flies;
            Snapshot();
        }

        void Empty()
        {
            foreach (var p in people) if (p.who != null) Destroy(p.who.gameObject);
            people.Clear();
            shown.Clear();
            speaker = null;
            walker = null;
            if (ship != null) Destroy(ship.gameObject);
            ship = null;
            if (inside != null) Destroy(inside.gameObject);
            inside = null;
            transform.rotation = Quaternion.identity;
            key.intensity = Sunlight;
            heavens.Lit();
        }
        const float Sunlight = 2.3f;

        // ------------------------------------------------------------ what stands there

        /// <summary>The ships that are for sale, without those that somebody has taken home.</summary>
        void Fill()
        {
            foreach (var (model, _) in shown) if (model != null) Destroy(model.gameObject);
            shown.Clear();
            var sold = heavens.station.Sold;
            for (int i = 0; i < sold.Length; i++)
            {
                if (hangar.Has(sold[i])) continue;
                var (at, turn) = SpaceStation.Pad(i);
                var m = ShipModel.Begin(inside, ShipDesign.Of(sold[i]));
                m.transform.localPosition = at + new Vector3(0f, SpaceStation.Stand + 0.14f, 0f);
                m.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
                SpaceStation.Legs(m.transform, m.design);
                shown.Add((m, i));
            }
        }

        void Populate()
        {
            var luck = new System.Random(heavens.station.seed + 5);
            bool lair_ = heavens.station.kind == SpaceStation.Kind.Den;
            var folk = heavens.station.realm switch { "The Chompy Empire" => Species.Chompy, "The Grek Empire" or "The Grek" => Species.Grek, "The Republic of Timpur" => Species.Taredesiban, "Human Federation of Sol" or "Terra Imperia" => Species.Human, _ => (Species?)null };
            WandererLook Somebody()
            {
                var kinds = new[] { Species.Human, Species.Chompy, Species.Grek, Species.Erisian, Species.Taredesiban, Species.Oilkoumene, Species.Hamadalian };
                var look = new WandererLook { species = folk.HasValue && luck.Next(3) > 0 ? folk.Value : kinds[luck.Next(kinds.Length)], gender = luck.Next(2) == 0 ? Gender.Male : Gender.Female };
                var entry = catalog[look.species];
                look.build = look.gender == Gender.Female ? 1 : 0;
                int Of(int count) => count > 0 ? luck.Next(count) : 0;
                var w = catalog[look.species].WardrobeFor(look);
                look.skin = Of(entry.skin.Length); look.hair = Of(entry.hair.Length); look.armour = Of(entry.armour.Length); look.trim = Of(entry.trim.Length); look.visor = Of(entry.visor.Length);
                look.outfit = Of(w.outfits.Length); look.face = Of(w.faces.Length); look.hairStyle = Of(w.hair.Length); look.beard = luck.Next(2) == 0;
                return look;
            }
            Person Add(string name, WandererLook look, Vector3 at, float turn, string[] lines, bool cape = false)
            {
                var a = PrologueActor.Cast(name, look, catalog, inside);
                a.Body.WearCape(cape);
                a.pace = 0f;
                a.ground = at; a.yaw = turn;
                var p = new Person { who = a, name = name, lines = lines, from = at, to = at, home = turn, said = luck.Next(lines.Length), waits = 2f + luck.Next(8) };
                people.Add(p);
                return p;
            }
            string[] names = { "SHIP DEALER", "TRADER", "COURIER", "HANGAR MASTER" };
            var says = lair_ ? new[] { Fence, Fence, Fence, Fence } : new[] { heavens.station.Sold.Length > 0 ? Dealer : Fence, Trader, Courier, Master };
            for (int i = 0; i < 4; i++) Add(names[i], Somebody(), SpaceStation.Desks[i] + new Vector3(0.6f, 0f, -0.5f), 0f, says[i]);
            int few = Mobile.On ? 3 : 7;
            for (int i = 0; i < few; i++)
            {
                bool above = i % 3 == 0;
                var at = above ? new Vector3((float)luck.NextDouble() * 60f - 30f, SpaceStation.Terrace, -39.5f - (float)luck.NextDouble() * 3f) : new Vector3((luck.Next(2) == 0 ? -1f : 1f) * (10.5f + (float)luck.NextDouble() * 2f), 0f, -20f + (float)luck.NextDouble() * 90f);
                var p = Add("", Somebody(), at, (float)luck.NextDouble() * 360f, lair_ ? Crew : Passers);
                p.walks = true;
            }
            // Those who fled with them never go far from the Nostra
            foreach (var (id, x, turn) in new[] { ("orion", -9.4f, 60f), ("nico", -11.0f, 100f) })
            {
                if (!save.station.fled && real) break;
                var file = CompanionFile.Get(id);
                if (file?.Look(catalog) is WandererLook look) Add(file.name.ToUpperInvariant(), look, SpaceStation.Own + new Vector3(x, 0f, -8f + (id == "nico" ? 2f : 0f)), turn, id == "orion" ? OrionSays : NicoSays, id == "orion");
            }
        }

        static readonly string[] OrionSays =
        {
            "I have slept in worse places than a landing pad. Go on, I will watch her.", "Thirty years I told people the Federation would never turn on its own. Ask me how that went.", "If you buy another ship, fine. But the Nostra got us out. You do not sell that."
        };
        static readonly string[] NicoSays =
        {
            "My son is safe with my mother. I ring them from every station.", "I shot at a Head of Government. I keep waiting to feel bad about it.", "You talk in your sleep, you know. It is always the same name."
        };

        // ------------------------------------------------------------ on foot

        void Walk(Keys keys, float dt)
        {
            orbit += keys.turn.x * 1.5f;
            tilt = Mathf.Clamp(tilt - keys.turn.y * 1.5f, -24f, 60f);
            float a = orbit * Mathf.Deg2Rad;
            var way = new Vector3(keys.move.x * Mathf.Cos(a) + keys.move.y * Mathf.Sin(a), 0f, keys.move.y * Mathf.Cos(a) - keys.move.x * Mathf.Sin(a));
            float pace = way.magnitude * (keys.sprint ? 7.6f : 4.2f);
            walker.pace = Mathf.MoveTowards(walker.pace, pace, dt * 22f);
            if (way.sqrMagnitude > 0.01f)
            {
                facing = Mathf.MoveTowardsAngle(facing, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 640f * dt);
                feet += way.normalized * (walker.pace * dt);
            }
            feet = Within(feet, 0.45f);
            walker.ground = feet;
            walker.yaw = facing;
            walker.Pose(dt);
            if (walker.Stepped) Sound(thud, 0.05f, 1.9f);
            Crowd(dt);
            Watch(dt);

            // What is nearest of what one can do here
            string offer = null;
            Action does = null;
            float best = float.PositiveInfinity;
            void Can(Vector3 at, float within, string what, Action then)
            {
                float far = new Vector2(at.x - feet.x, at.z - feet.z).magnitude;
                if (far > within || far / within > best) return;
                best = far / within;
                offer = what; does = then;
            }
            Can(SpaceStation.Own, 11.5f, $"Take off in the {Ship.name}", () => StartCoroutine(TakeOff()));
            foreach (var (model, pad) in shown) { int p = pad; var d = model.design; Can(SpaceStation.Pad(pad).at, 15f, $"Look at the {d.name}  \u00b7  {d.price:N0} credits", () => ShipSheet(d, null)); }
            for (int i = 0; i < 4; i++) { int n = i; Can(SpaceStation.Desks[i] + new Vector3(0f, 0f, 2.6f), 3.8f, new[] { "See the ships that are for sale", "Trade goods and warp cells", "Look for work", "Open your hangar" }[i], () => Desk(n)); }
            foreach (var p in people) if (p.walks || p.name.StartsWith("ORION") || p.name == "NICO") { var who = p; Can(p.who.ground, 2.4f, p.name.Length > 0 ? $"Talk to {Speech_(p.name)}" : "Talk", () => Talk(who)); }
            ui.Prompt(offer);
            if (keys.use && does != null) { ui.Prompt(null); does(); }
        }
        static string Speech_(string name) => name.Substring(0, 1) + name.Substring(1).ToLowerInvariant().Replace(" mascar", " Mascar");

        /// <summary>Onto a floor, inside the walls, and round the desks.</summary>
        static Vector3 Within(Vector3 p, float wide)
        {
            p.x = Mathf.Clamp(p.x, -SpaceStation.Half + 3.4f, SpaceStation.Half - 3.4f);
            p.z = Mathf.Clamp(p.z, -46.2f + wide, SpaceStation.Front - 3f);
            // The legs of the ship in the middle
            p.y = SpaceStation.Floor(p.x, p.z);
            for (int i = -1; i < ShipDesign.Berths; i++)
            {
                var at = i < 0 ? SpaceStation.Own : SpaceStation.Pad(i).at;
                float r = new Vector2(p.x - at.x, p.z - at.z).magnitude;
                if (r < 15.2f) p.y = Mathf.Max(p.y, 0.14f * Mathf.Clamp01((15.4f - r) / 0.4f));
            }
            return p;
        }

        void Crowd(float dt)
        {
            foreach (var p in people)
            {
                var w = p.who;
                var gap = p.to - w.ground;
                gap.y = 0f;
                bool there = gap.magnitude < 0.3f;
                bool listens = p == speaker && talks > 0f || (feet - w.ground).sqrMagnitude < 9f;
                if (there && !listens && p.walks && (p.waits -= dt) <= 0f)
                {
                    p.waits = Random.Range(3f, 11f);
                    p.to = p.from + new Vector3(Random.Range(-1.6f, 1.6f), 0f, p.from.y > 1f ? 0f : Random.Range(-14f, 14f)) + (p.from.y > 1f ? new Vector3(Random.Range(-12f, 12f), 0f, 0f) : Vector3.zero);
                    p.to = Within(p.to, 0.5f);
                    p.to.y = p.from.y;
                }
                w.pace = Mathf.MoveTowards(w.pace, there || listens ? 0f : 1.25f, dt * 5f);
                if (!there && !listens) { w.ground += gap.normalized * Mathf.Min(w.pace * dt, gap.magnitude); w.yaw = Mathf.MoveTowardsAngle(w.yaw, Mathf.Atan2(gap.x, gap.z) * Mathf.Rad2Deg, 220f * dt); }
                else if (listens) { var to = feet - w.ground; w.yaw = Mathf.MoveTowardsAngle(w.yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 200f * dt); }
                else if (!p.walks) w.yaw = Mathf.MoveTowardsAngle(w.yaw, p.home, 120f * dt);
                bool says = p == speaker && talks > 0f;
                w.headPitch = says ? Mathf.Sin(Time.time * 6.2f) * 2.6f + 1f : 1.5f;
                w.headYaw = Mathf.Sin(Time.time * 0.6f + p.home) * 6f;
                var g = w.ground; g.y = SpaceStation.Floor(g.x, g.z); w.ground = g;
                w.Pose(dt);
                // Nobody is seen from the inside when the camera backs into them
                w.Body.gameObject.SetActive((w.ground + new Vector3(0f, 1.3f, 0f) - view.transform.position).sqrMagnitude > 0.8f);
            }
        }

        void Talk(Person p)
        {
            if (p.lines.Length == 0) return;
            string line = p.lines[p.said++ % p.lines.Length];
            speaker = p;
            talks = 0.6f + line.Length * 0.055f;
            p.who.Body.Speak(null, line, line.Length * 0.055f);
            ui.Speak(p.name, line);
        }
        void Speech(float dt) { if (talks > 0f) talks -= dt; }

        bool placed;
        Vector3 focusAt, eye;
        void Watch(float dt)
        {
            float size = walker.Body.Height / 1.85f;
            var focus = feet + new Vector3(0f, 1.42f * size, 0f);
            reach = Mathf.Lerp(reach, (4.4f + 0.25f * walker.pace) * size, 1f - Mathf.Exp(-dt * 3f));
            var turn = Quaternion.Euler(tilt, orbit, 0f);
            focus += turn * new Vector3(0.35f * size, 0f, 0f);
            var wanted = focus - turn * new Vector3(0f, 0f, reach);
            wanted.x = Mathf.Clamp(wanted.x, -SpaceStation.Half + 2.6f, SpaceStation.Half - 2.6f);
            wanted.z = Mathf.Clamp(wanted.z, SpaceStation.End + 1.5f, SpaceStation.Front - 1f);
            wanted.y = Mathf.Max(wanted.y, SpaceStation.Floor(wanted.x, wanted.z) + 0.35f);
            if (!placed) { focusAt = focus; eye = wanted; placed = true; }
            eye += focus - focusAt;
            focusAt = focus;
            eye = Vector3.Lerp(eye, wanted, 1f - Mathf.Exp(-dt * 24f));
            view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(focusAt - eye));
            view.fieldOfView = Mathf.Lerp(view.fieldOfView, 54f, 1f - Mathf.Exp(-dt * 6f));
            walker.Body.gameObject.SetActive((feet + new Vector3(0f, 1.3f, 0f) - eye).sqrMagnitude > 0.65f);
        }
    }
}
