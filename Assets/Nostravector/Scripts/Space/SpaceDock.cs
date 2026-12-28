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
            yield return Swaps(true);
            Quaternion turn = heavens.stationTurn, back = turn * Quaternion.Euler(0f, 180f, 0f), had = heading;
            double3 Place(float x, float y, float z) => heavens.stationAt + (double3)(float3)(turn * new Vector3(x, y, z));
            var start = here;
            var q = Quaternion.Inverse(turn) * (Vector3)(float3)(start - heavens.stationAt);
            // Whoever comes from behind is taken round it first
            var via = q.z < SpaceStation.Mouth + 260f ? new Vector3(Mathf.Sign(q.x == 0f ? 1f : q.x) * 420f, 90f, SpaceStation.Mouth + 420f) : new Vector3(q.x * 0.35f, q.y * 0.35f, Mathf.Max(SpaceStation.Mouth + 520f, q.z * 0.55f));
            Vector3 gate = heavens.station.Gate + new Vector3(0f, -4f, SpaceStation.Mouth + 210f), door = heavens.station.Gate + new Vector3(0f, -4f, SpaceStation.Mouth - 20f);
            var petals = heavens.station.Flower ? Archiostal.Way(q) : null;
            Vector3 On(float u) => petals != null ? Archiostal.Along(petals, u) : Curve(q, via, gate, u);
            float long_ = Mathf.Clamp((q - gate).magnitude / 260f, 3.4f, petals != null ? 9.5f : 7.5f);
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
            key.intensity = heavens.station.Flower ? 1.25f : 0.35f;
            if (heavens.station.Flower) inside.gameObject.AddComponent<Sanctum.Morning>().key = key;
            heavens.Indoors();
            Fill();
            tenantsAt = -99f;
            _ = Tenants;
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
            if (ship.transform.Find("Legs") == null) SpaceStation.Legs(ship.transform, ship.design);
        }

        IEnumerator Touchdown()
        {
            ui.Letterbox(true);
            ship.transform.SetParent(inside, false);
            SpaceStation.Legs(ship.transform, ship.design);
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
            ui.Notice("WELCOME ABOARD", s.name.ToUpperInvariant(), 6.5f, $"{s.Flies}  \u00b7  {s.trade}  \u00b7  {s.Wealth}  \u00b7  {s.mood}");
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
                pack = Jetpack.Wear(walker, save.look);
            }
            Lands();
            feet = SpaceStation.Own + new Vector3(8.4f, 0.14f, -9f);
            facing = 180f;
            orbit = 180f;
            bool beamed = Through != null && Through.hall;
            Through = null;
            if (beamed) { feet = HallPad + new Vector3(0f, 0f, -1.8f); }
            tilt = 7f;
            if (Back(Station_) is Stood was) { feet = Within(was.Spot, 0.45f); Faces(was); }
            walker.gameObject.SetActive(true);
            doing = Doing.Walks;
            placed = false;
            Meet();
            if (beamed) Beam.Flash(feet);
            Finds(Hall_);
            if (!fresh) black = Mathf.Max(black, 0.6f);
        }

        IEnumerator TakeOff()
        {
            doing = Doing.Leaves;
            ui.Prompt(null);
            Unmeet();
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
            here = heavens.stationAt + (double3)(float3)(turn * (heavens.station.Gate + new Vector3(0f, 0f, SpaceStation.Mouth + 260f)));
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
            if (race != null) Unrace(false);
            Unmeet();
            shown.Clear();
            walker = null;
            pack = null;
            if (ship != null) Destroy(ship.gameObject);
            ship = null;
            if (inside != null) Destroy(inside.gameObject);
            inside = null;
            hosts.Clear(); hosting = null; holo = null;
            circuitRoot = null; shownBoards.Clear();
            clubMusic = partyMusic = null; partying = Precincts.Lights.Partying = false;
            if (decks == null) ui.Plan(null);
            crowd.Most = busy_;
            cabins = null;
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

        // ------------------------------------------------------------ on foot

        /// <summary>Metres up to which the jetpack goes under the roof of a hall.</summary>
        const float Ceiling = 13f;

        void Walk(Keys keys, float dt)
        {
            if (race != null) { Races(keys, dt); return; }
            if (cave != null) { Delve(keys, dt); return; }
            if (decks != null) { Aboard_(keys, dt); return; }
            Works_(ref keys);
            Turns(keys, dt);
            Leaps(keys, Underneath ? 3.4f : InGardens ? Sanctum.Ceiling : Ceiling, dt);
            var step = Moves(keys, null, 0f, dt);
            var was = feet;
            feet = Clear(feet + new Vector3(step.x, 0f, step.y), false);
            if (haunt != null) feet.y = Mathf.Max(feet.y, haunt.town.Top(feet.x, feet.z, feet.y + StepUp));
            Uneven(was.y, feet.y, going.magnitude, dt);
            Poses(height, dt);
            if (walker.Stepped && !airborne) Sound(thud, 0.05f, 1.9f);
            Around_(dt);
            People(dt);
            if (InPrecincts) Hosted(dt);
            if (films_ != null) { films_(dt); ui.Prompt(null); return; }
            if (attends && hosting != null) { Films_host(); ui.Prompt(null); return; }
            Watch(dt);
            if (InPrecincts) { crowd.Most = Mobile.On ? 14 : 30; Precincts_(dt); }
            if (bout.On || talkingTo != null) { ui.Prompt(null); return; }

            if (airborne) { ui.Prompt(null); return; }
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
            if (Overrun) Can(SpaceStation.Own, 11.5f, $"Go aboard. The Catharsis are in the {Ship.name}", () => StartCoroutine(Boards(99, "ramp")));
            else Can(SpaceStation.Own, 11.5f, $"Take off in the {Ship.name}", () => StartCoroutine(TakeOff()));
            var ramp = ship.transform.TransformPoint(SpaceStation.RampOf(ship.design));
            if (Ship.number != Decks.Pod) Can(ramp, 3.4f, $"Go aboard the {Ship.name}", () => StartCoroutine(Boards(99, "ramp")));
            foreach (var (model, pad) in shown) { int p = pad; var d = model.design; Can(SpaceStation.Pad(pad).at, 15f, $"Look at the {d.name}  \u00b7  {d.price:N0} credits", () => ShipSheet(d, null)); }
            if (InPrecincts) { Offers_precincts(Can); Offers_hosts(Can); }
            for (int i = 0; i < 4; i++) { int n = i; Can(SpaceStation.Desks[i] + new Vector3(0f, 0f, 2.6f), 3.8f, new[] { "See the ships that are for sale", "Trade goods and warp cells", "Look for work", "Open your hangar" }[i], () => Desk(n)); }
            for (int i = 0; i < Mathf.Min(ResidentLives.Cabins, tenants.Count); i++) { var t = tenants[i]; Can(CabinAt(i) + new Vector3(1.4f, 0f, CabinDeep * 0.5f + 0.9f), 1.8f, $"Knock at {Speech.Name(t.who.look.callsign)}\u2019s base", () => Knock(t.who, t.there)); }
            if (Beside() is ResidentAgent near) Can(near.actor.ground, Reach, $"Talk to {Speech.Name(near.who.look.callsign)}", () => StartTalking(near));
            else Offers(ref offer, ref does, Building || Flat(ramp - feet).magnitude > 3.4f);
            ui.Prompt(offer);
            if (keys.use && does != null) { ui.Prompt(null); does(); }
        }

        /// <summary>Onto a floor, inside the walls, and round the desks.</summary>
        Vector3 Within(Vector3 p, float wide)
        {
            if (heavens.station.Flower && p.z < -46.2f + wide) return Sanctum.Within(p, wide);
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

        /// <summary>Behind the desks of Archiostal, where the Sanctum Ring begins.</summary>
        bool InGardens => inside != null && cave == null && decks == null && heavens.station.Flower && feet.z < -46f;

        bool placed;
        Vector3 focusAt, eye;
        void Watch(float dt)
        {
            var (focus, wanted, blend, angle) = Shot(dt);
            if (InGardens) { Films(focus, Sanctum.Seen(wanted), blend, angle, dt); return; }
            wanted.x = Mathf.Clamp(wanted.x, -SpaceStation.Half + 2.6f, SpaceStation.Half - 2.6f);
            wanted.z = Mathf.Clamp(wanted.z, SpaceStation.End + 1.5f, SpaceStation.Front - 1f);
            wanted.y = Mathf.Max(wanted.y, SpaceStation.Floor(wanted.x, wanted.z) + 0.35f);
            wanted = Beneath(ship.transform, wanted);
            foreach (var (m, _) in shown) if (m != null) wanted = Beneath(m.transform, wanted);
            Films(focus, Unwalled(focus, wanted), blend, angle, dt);
        }

        /// <summary>Not into a cabin: up to its wall.</summary>
        static Vector3 Unwalled(Vector3 focus, Vector3 wanted)
        {
            float free = 1f;
            for (float t = 0.1f; t <= 1f; t += 0.1f)
            {
                var p = Vector3.Lerp(focus, wanted, t);
                if (p.y < CabinHigh + 0.4f && (AroundCabins(p, 0.25f) - p).sqrMagnitude > 1e-6f) { free = Mathf.Max(0.12f, t - 0.1f); break; }
            }
            return Vector3.Lerp(focus, wanted, free);
        }
    }
}
