using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nostravector
{
    /// <summary>
    /// The other half of the open world: the camp and its story, the houses and journeys of the residents, jumps from one place on Earth
    /// to another, and what the map shows.
    /// </summary>
    public partial class FrontierDirector
    {
        const float Met = 260f;

        ResidentLives lives;
        Neighbourhood houses;
        NearMap around;
        Wildlife animals;
        Landmark meeting;               // the one the player stands at, with whoever travelled there
        AudioClip warp;
        float houseAt;

        void Settle(Vector3 from, float heading, bool rich)
        {
            Churchyard.Taken = save.station.timeSkip;
            Farmhouse.Mended = save.station.fled;
            camp = new Camp(planet, life, player, ui, save) { Catalog = catalog };
            story.town = camp.town;
            story.James.town = camp.town;
            story.James.ore = camp.ore;
            lives = new ResidentLives(save.residents, save.works, save.guild);
            OpenHomes();
            houses = new Neighbourhood(planet, camp.town, lives, save.residents);
            houses.Heir = r => Heir(r) is Townsperson t ? Speech.Name(t.look.callsign) : null;
            houses.Lodger = r => Occupant(r) is Townsperson t && t.under ? Speech.Name(t.look.callsign).Split(' ')[0] : null;
            tale = CampStory.Begin(planet, story, ui, camp, player, save);
            escape = Escape.Begin(planet, life, story, party, ui, camp, player, save, real, catalog, step, (clip, loud) => { effects.pitch = 1f; effects.PlayOneShot(clip, loud * GameSettings.Master * GameSettings.Effects); });
            escape.Changed += () => Snapshot();
            escape.Joined = () => contacts = null;
            escape.Good = Deed;
            if (touch != null) escape.Thumbs = () => new Fists { move = Vector2.ClampMagnitude(touch.Move, 1f), punch = attack.Pressed, upper = swap.Pressed, grab = jump.Pressed, block = shield.Held, rage = build.Pressed };
            escape.Tell = (small, big) => tidings.Enqueue((small, big));
            escape.Face = degrees => { orbit = degrees; tilt = 12f; placed = false; };
            escape.Carry = (latitude, longitude) =>
            {
                planet.GoTo(latitude, longitude);
                var there = planet.Stand(latitude, longitude);
                camp.town.Look(there);
                player.Put(there, player.heading);
                placed = false;
                pack.Jumped();
                Gather(false);
            };
            around = new NearMap(planet, camp.town.Sights);
            warp = Sounds.Warp();
            animals = Wildlife.Begin(planet, life, camp.town);
            party.Settle(camp, () => tale.Speaking, SparWith, at =>
            {
                float near = 1f - Mathf.Clamp01((at - player.at).magnitude / 45f);
                if (near > 0f) effects.PlayOneShot(smash, 0.45f * near * near * GameSettings.Master * GameSettings.Effects);
            });

            bout = new Bout(Barred, player, ui, save.belongings, save.growth, () => camp.InHand, (clip, loud) => effects.PlayOneShot(clip, loud * GameSettings.Master * GameSettings.Effects));

            OpenAmbush();

            // Only now are there walls and floors to stand on.
            camp.town.Look(from);
            player.Put(from, heading);
            var rover = camp.town.NearestRover(player.at, 2.4f);
            if (rover != null) player.Put(rover.Beside(1f), heading);

            camp.Changed += () => Snapshot();
            party.Traded = () => Snapshot();
            camp.Made += PutUp;
            camp.Made += Raised;
            camp.Earned += Grow;
            party.Earned = Grow;
            camp.Sounded += (clip, loud) => effects.PlayOneShot(clip, loud * GameSettings.Master * GameSettings.Effects);
            camp.Travel += (latitude, longitude, height) => { if (!jumping) StartCoroutine(Jump(latitude, longitude, height)); };
            camp.Sleep += Sleep;
            tale.Changed += () => Snapshot();
            tale.Fainted += Faint;
            ui.MapChanged += () => { if (ui.MapOpen) Chart(); };

            crowd.Present = Present;
            crowd.Solid = p => camp.town.Around(p);
            crowd.Fire = p => tale.Storm > 0.3f ? null : camp.town.Evening(p, 24f);
            crowd.Route = camp.town.Through;
            crowd.Room = camp.town.Indoor;
            crowd.PlayerInScene = Flat(player.at);
            crowd.Begin(catalog, (x, z) => { float h = planet.Height(x, z); return Mathf.Max(h, camp.town.Top(x, z, h + 0.6f)); }, speech, rich ? 6 : 3);
            folk = new Folk(planet, camp.town, catalog, crowd, (x, z) => { float h = planet.Height(x, z); return Mathf.Max(h, camp.town.Top(x, z, h + 0.6f)); });
            folk.Absent = l => l.name == Local.Irie && (!save.station.arrested || escape.IrieInside || party.Mate(CompanionFile.Irie) != null);
            // The chat in the corner is for what the player can hear.
            folk.crowd.Said += (agent, text) => { if ((agent.at - folk.crowd.Player).magnitude < 12f) ui.Log(agent, text); };
            OpenCrew();
            OpenGuild(rich);
            Idols();
            OpenRevels();
            Gather(false);
            if (StationDirector.JustDreamt) StartCoroutine(Woken());
        }

        /// <summary>Nobody follows the player into the sea or over an edge.</summary>
        bool Barred(Vector3 from, Vector3 to)
        {
            float ground = planet.Height(to.x, to.z);
            return ground < Planet.SeaLevel(to.x, to.z) - 0.4f || from.y - ground > 2.5f;
        }

        IEnumerator Woken()
        {
            StationDirector.JustDreamt = false;
            PlanetSky.SleepOver(planet.PlaceOf(player.at).longitude);
            save.works.rested = PlanetSky.Seconds;
            save.belongings.heat = Belongings.FullHeat;
            yield return new WaitForSeconds(2.5f);
            ui.Notice("A VOICE IN YOUR DREAM", "DO NOT TRUST JAMES BROWN", 6f);
            yield return new WaitForSeconds(7f);
            ui.Notice("JAMES IS UP ALREADY", "SPEAK TO JAMES BROWN", 6f);
        }

        /// <summary>The ocean around Antarctica is too wide for a suit, and nobody has a ship yet: they get as far as the edge of the ice.</summary>
        void Border(Vector3 before)
        {
            const double Edge = -61.4;
            if (save.station.WorldOpen || save.station.roamer || escape.Mine || escape.Quiet || jumping || leaving) return;
            double now = planet.PlaceOf(player.at).latitude;
            if (now < Edge || now <= planet.PlaceOf(before).latitude) return;
            player.at.x = before.x; player.at.z = before.z;
            player.speed = Vector2.zero;
            player.actor.ground.x = before.x; player.actor.ground.z = before.z;
            if (camp.Driving) { camp.Rover.at.x = before.x; camp.Rover.at.z = before.z; camp.Rover.speed = 0f; }
            if (Time.time < warnedAt) return;
            warnedAt = Time.time + 9f;
            ui.Notice("NOTHING BUT OCEAN FROM HERE", "ONLY A SHIP LEAVES ANTARCTICA", 5f);
        }
        float warnedAt;

        // ------------------------------------------------------------ every frame

        void Build(Keys keys)
        {
            if (keys.build && !camp.Driving) { camp.ToggleBuilding(); return; }
            if (!camp.Building) return;
            if (keys.piece != 0) camp.builder.Turn(keys.piece);
            if (keys.matter != 0) camp.builder.TurnMatter(keys.matter);
            if (keys.rotate) camp.builder.Rotate();
            if (keys.tune) camp.builder.TurnGroup();
            if (keys.look) camp.Copy();
            camp.builder.Tick(view.transform.position, view.transform.forward, player.at, orbit);
            if (keys.attack || keys.use) camp.Place();
            else if (keys.remove) camp.Dismantle();
            else if (keys.arms) camp.Undo();
        }

        void Drive(Keys keys, float dt)
        {
            camp.Drive(new Vector2(keys.move.x, keys.move.y), keys.sprint, sky.Day < 0.5f || tale.Storm > 0.2f, dt);
            // The view swings round behind the rover while nobody turns it.
            if (keys.turn.sqrMagnitude > 0.0001f) lookedAround = 1.6f;
            else if ((lookedAround -= dt) <= 0f && Mathf.Abs(camp.Rover.speed) > 1.5f) orbit = Mathf.MoveTowardsAngle(orbit, camp.Rover.heading, Mathf.Abs(Mathf.DeltaAngle(orbit, camp.Rover.heading)) * 1.8f * dt);
            pack.Jumped();
        }

        float lookedAround;

        void Live(float dt, bool free)
        {
            camp.Tick(dt, free, Everybody());
            camp.town.Sights.Tick(player.at, sky.Day, dt);
            // A rover or a jetpack frightens more than somebody on tiptoe.
            animals.Tick(player.at, camp.Driving ? Mathf.Abs(camp.Rover.speed) + 3f : player.Pace, dt);
            bool nearHut = planet.AtHome && (Flat(player.at) - Flat(Hut)).magnitude < 9.5f;
            tale.Tick(dt, free, nearHut);
            Household(dt);
            if (planet.AtHome && (houseAt -= dt) <= 0f) { houseAt = 0.2f; houses.Tick(DateTime.UtcNow); }
            if (ui.MapOpen && ui.MapNear) { around.Around(player.at); around.Tick(3); }
        }

        IEnumerable<Vector3> Everybody()
        {
            if (story.James.actor.gameObject.activeSelf) yield return story.James.at;
            foreach (var c in party.Imported) if (c.Shown) yield return c.who.at;
            foreach (var a in crowd.Around) yield return a.actor.ground;
            foreach (var a in folk.crowd.Around) yield return a.actor.ground;
            foreach (var a in hands.Around) yield return a.actor.ground;
            foreach (var a in band.Around) yield return a.actor.ground;
            foreach (var a in ambush.pack.Around) yield return a.actor.ground;
        }

        // ------------------------------------------------------------ places

        /// <summary>What stands before the name of a place among the things the player has seen.</summary>
        public const string Been = "at.";
        /// <summary>News that waits its turn, when a jump brings the player to a new continent and a wonder at once.</summary>
        readonly Queue<(string small, string big)> tidings = new Queue<(string, string)>();
        float tidingAt;

        /// <summary>The first time somebody comes to a city, a wonder or a camp.</summary>
        void Reached(Sight sight)
        {
            if (!First(sight.id)) return;
            int seen = 0, all = 0;
            // Seven were chosen in our time. The pyramids are the only one left of the seven before them.
            if (sight.id == "giza") { tidings.Enqueue(("THE LAST WONDER OF THE ANCIENT WORLD", sight.name)); return; }
            foreach (var s in Sights.All) if (s.kind == sight.kind && s.id != "giza") { all++; if (save.station.seen.Contains(Been + s.id)) seen++; }
            tidings.Enqueue((sight.kind == SightKind.Camp ? "YOU HAVE REACHED" : $"{(sight.kind == SightKind.City ? "CITY" : "WONDER")} {seen} OF {all}", sight.name));
        }

        /// <summary>The same for a mountain range or a desert.</summary>
        void Reached(string region) { if (!player.airborne && First(region)) tidings.Enqueue(("YOU HAVE REACHED", region)); }

        bool First(string place)
        {
            if (save.station.seen.Contains(Been + place)) return false;
            save.station.seen.Add(Been + place);
            return true;
        }

        // ------------------------------------------------------------ residents

        /// <summary>Who is about: at the lantern and at their doors while the player is by the station, or whoever travelled to the same place.</summary>
        List<(Resident, Vector2, float)> Present(DateTime now)
        {
            var here = new List<(Resident, Vector2, float)>();
            if (tale.Storm > 0.3f && planet.PlaceOf(player.at).latitude < -62.0) return here;      // nobody stands about in that
            // While the crowd is at the lantern, only houses near it count.
            var near = planet.AtHome ? Homes().Where(l => Planet.Between(Terra.Direction(l.latitude, l.longitude), planet.DirectionAt(Stand(Vector2.zero))) < Planet.HomeReach).ToList() : new List<Landmark>();
            foreach (var r in Everyone)
            {
                if (ambush.Has(r)) continue;
                if (revels.On && revels.Has(r)) { here.Add((r, Flat(revels.Floor) - crowd.Origin, 2.6f)); continue; }
                if ((Helps(r) || Follows(r)) && (talkingTo?.who != r || hands.Around.Exists(a => a.who == r) || band.Around.Exists(a => a.who == r))) continue;      // they are with the player
                var stop = lives.Now(r, now);
                if (!stop.Away && stop.landmark != null)
                {
                    if (Ours.Abroad && stop.landmark == lives.Base) continue;      // they live among the stars now
                    // Two homes can be so close together that the crowd of one is the crowd of the other.
                    if (meeting != null ? !Neighbouring(stop.landmark, meeting) : !near.Contains(stop.landmark)) continue;
                    if (stop.landmark == lives.Base)
                    {
                        if (stop.kind == Stop.Kind.House && colony.Porch(r) is Vector3 step) here.Add((r, Flat(step) - crowd.Origin, 3.2f));
                        else here.Add((r, Flat(planet.Stand(stop.landmark.latitude, stop.landmark.longitude)) - crowd.Origin, 12f));
                        continue;
                    }
                    // A roommate is at the player's house, wherever that stands. What counts is the way from where the crowd is gathered.
                    if (Indoors(r) is Vector2 room) here.Add((r, room - crowd.Origin, 2.6f));
                }
                else if (meeting != null) { if (stop.kind == Stop.Kind.There && stop.landmark == meeting) here.Add((r, Vector2.zero, 10f)); }
                else if (stop.kind == Stop.Kind.Station) here.Add((r, Vector2.zero, ResidentCrowd.Roam));
                else if (stop.kind == Stop.Kind.House && houses.Porch(r) is Vector2 porch) here.Add((r, porch, 3.2f));
            }
            return here;
        }

        /// <summary>The player's own houses with somebody in them, and the base of the guild.</summary>
        IEnumerable<Landmark> Homes() => lives.Base is Landmark ours && !Ours.Abroad ? lives.Lodges.Append(ours) : lives.Lodges;

        static bool Neighbouring(Landmark a, Landmark b) => a == b || Planet.Between(Terra.Direction(a.latitude, a.longitude), Terra.Direction(b.latitude, b.longitude)) < Met;

        /// <summary>The crowd belongs to the lantern, or to the landmark the player has come to.</summary>
        void Gather(bool moved)
        {
            if (crowd == null || lives == null) return;
            var before = meeting;
            meeting = null;
            if (!planet.AtHome)
            {
                var here = planet.DirectionAt(player.at);
                // Where two of them overlap, the one the player came to first stays.
                foreach (var l in ResidentLives.Landmarks.Concat(Homes())) if (Planet.Between(here, Terra.Direction(l.latitude, l.longitude)) < Met && (meeting == null || meeting != before)) meeting = l;
            }
            // A party is wherever the player's house stands, and comes along when they drive off with somebody on the roof
            if (meeting == null && !planet.AtHome) meeting = revels?.Venue;
            bool others = meeting != before || meeting == null && !planet.AtHome;
            if (!others && !moved) return;
            if (others && talkingTo != null && CrowdOf(talkingTo) == crowd) StopTalking();
            crowd.MoveTo(meeting != null ? Flat(planet.Stand(meeting.latitude, meeting.longitude)) : Vector2.zero, others);
            speech.place = meeting != null ? WorldPlaces.Continent(meeting.latitude, meeting.longitude) : Residents.Antarctica;
            if (others && meeting != null && meeting == lives.Base) ui.Notice("WELCOME HOME", Ours.name.ToUpperInvariant(), 4f);
            else if (others && meeting != null && meeting == revels?.Venue) { }
            else if (others && meeting != null && lives.Lodges.Contains(meeting)) ui.Notice("WELCOME HOME", string.Join(", ", save.residents.Where(r => lives.Lodge(r) == meeting).Take(3).Select(r => Speech.Name(r.look.callsign))).ToUpperInvariant(), 4f);
            else if (others && meeting != null && camp.town.Sights.At(player.at, 60f) == null) ui.Notice("YOU HAVE REACHED", meeting.name.ToUpperInvariant(), 5f);
        }

        string OfFriends(Resident r, Personality mind) => lives.OfFriends(speech, r, mind);

        string OfBase(Resident r, Personality mind) =>
            lives.Port(r, DateTime.UtcNow) is SpaceStation up ? speech.Of("base", up.name, r, mind) : speech.Say("base.none", r, mind);

        string OfHouse(Resident r, Personality mind) =>
            lives.Aboard(r) ? speech.Say("aboard.home", r, mind) : lives.Lodge(r) == null && lives.Moved(r) ? speech.Say("guild.home", r, mind) : lives.Lodge(r) != null ? speech.Say("room.home", r, mind) : speech.Say(lives.HouseOf(r) < 0 ? "bunk" : ResidentLives.Finished(r, DateTime.UtcNow) ? "house" : "housing", r, mind);

        string OfTravels(Resident r, Personality mind) => meeting != null ? speech.Of("there", meeting.name, r, mind) : lives.OfTravels(speech, r, mind);

        // ------------------------------------------------------------ from one place to another

        IEnumerator Dark(float seconds)
        {
            for (; fade < 1f; fade = Mathf.MoveTowards(fade, 1f, Time.deltaTime / seconds)) yield return null;
        }

        /// <param name="height">Metres above the sea.</param>
        IEnumerator Jump(double latitude, double longitude, float height)
        {
            jumping = true;
            ambush.Leave();
            effects.PlayOneShot(warp, 0.6f * GameSettings.Master * GameSettings.Effects);
            yield return Dark(0.45f);
            planet.GoTo(latitude, longitude);
            var there = planet.SceneOf(Terra.Direction(latitude, longitude) * (Terra.Radius + height));
            camp.town.Look(there);
            player.Put(there + new Vector3(0f, 0.2f, 0f), player.heading);
            placed = false;
            pack.Jumped();
            Gather(false);
            // The picture comes back once there is ground to see.
            yield return null;
            jumping = false;
            Snapshot();
        }

        /// <summary>The suit has no heat left: it brings them back to the station.</summary>
        void Faint()
        {
            if (jumping) return;
            if (camp.Driving) camp.Leave();
            if (camp.Building) camp.ToggleBuilding();
            var (latitude, longitude) = planet.HomePlace(1.5f, -14f);
            StartCoroutine(Jump(latitude, longitude, planet.Terra.At(Terra.Direction(latitude, longitude), 1f).height));
        }

        // ------------------------------------------------------------ sleeping

        void Sleep(SiteView site, Placed bed)
        {
            if (jumping || leaving) return;
            string why = tale.Blowing ? "Nobody sleeps through this storm" : Embattled ? "Not in the middle of a fight" : escape.Urgent ? "Nico needs you. There is no time to sleep" : null;
            if (why != null) { ui.Gain(why, false); return; }
            var told = save.station;
            StartCoroutine(told.bedded && !told.dreamt && real ? Dream() : Rest());
        }

        static readonly string[] Mornings =
        {
            "IT\u2019S A BRAND NEW DAY. GET UP!", "RISE AND SHINE, WANDERER", "FIVE MORE MINUTES? NOT TODAY", "YOU SLEPT LIKE A STONE. TIME TO MOVE", "NEW DAY, SAME GALAXY. OFF YOU GO", "STILL ALIVE. THAT\u2019S A GOOD START"
        };
        static readonly string[] Naps =
        {
            "THAT WAS A GOOD NAP", "BACK ON YOUR FEET", "JUST RESTING YOUR EYES, WERE YOU?", "A LITTLE SLEEP GOES A LONG WAY", "THREE HOURS WELL SPENT", "BRIGHT EYES. ON YOU GO"
        };
        /// <summary>Between Dawn and Night sleep is only a nap. Bedtime is when the suit suggests it. Then hours awake, after which somebody is no longer fresh, or tired.</summary>
        const double Dawn = 5.0, Night = 21.0, Bedtime = 22.0, Fresh = 4.0, Tired = 8.0;
        int woken = -1;
        double yawned = double.MinValue;

        /// <summary>By day it is a nap of three hours, at night a sleep of seven to eight. There is no dream either way, and the suit is warm again.</summary>
        IEnumerator Rest()
        {
            jumping = true;
            double longitude = planet.PlaceOf(player.at).longitude, hour = PlanetSky.Hour(longitude);
            bool nap = hour >= Dawn && hour < Night, fresh = PlanetSky.HoursSince(save.works.rested) < Fresh;
            yield return Dark(1.6f);
            ui.Drift(!nap ? "YOU DRIFT INTO A DREAMLESS SLEEP" : fresh ? "NOT TIRED, BUT YOU REST YOUR EYES" : "YOU DOZE OFF FOR A WHILE");
            yield return new WaitForSeconds(3.4f);
            PlanetSky.Pass(nap ? 3.0 : 7.0 + luck.NextDouble());
            save.works.rested = PlanetSky.Seconds;
            save.belongings.heat = Belongings.FullHeat;
            ui.Drift(null);
            yield return new WaitForSeconds(1.6f);
            jumping = false;
            Snapshot();
            // Never the same words twice in a row.
            var words = nap ? Naps : Mornings;
            woken = woken < 0 ? luck.Next(words.Length) : (woken + 1 + luck.Next(words.Length - 1)) % words.Length;
            hour = PlanetSky.Hour(longitude);
            ui.Notice(hour < 12.0 ? "GOOD MORNING" : hour < 17.0 ? "GOOD AFTERNOON" : "GOOD EVENING", words[woken], 5f);
        }

        /// <summary>Late at night, after a long day, the suit suggests a bed. It says so once a night, and nothing happens to those who stay up.</summary>
        void Yawn(double hour)
        {
            if (hour >= Dawn && hour < Bedtime || PlanetSky.HoursSince(save.works.rested) < Tired || PlanetSky.HoursSince(yawned) < 20.0) return;
            if (jumping || leaving || story.Holds || escape.Mine || escape.Quiet || escape.Urgent || Embattled || tale.Storm > 0f || tale.Speaking) return;
            yawned = PlanetSky.Seconds;
            tidings.Enqueue(("ANY BED WILL DO", "If you\u2019re tired, feel free to sleep"));
        }

        /// <summary>James's bed. Somebody is waiting in the dream, which is staged in the station's scene.</summary>
        IEnumerator Dream()
        {
            leaving = true;
            save.station.dreaming = true;
            Snapshot();
            AudioDirector.Instance?.FadeMusic(0.1f, 2f);
            yield return Dark(2.2f);
            yield return SceneManager.LoadSceneAsync(SaveSystem.SceneFor(save));
        }

        // ------------------------------------------------------------ the map

        void Chart()
        {
            var now = DateTime.UtcNow;
            bool close = ui.MapNear;
            var spots = new List<MapSpot>();
            void Add(string name, string style, (double latitude, double longitude) at, string where = null) => spots.Add(new MapSpot { name = name, style = style, latitude = at.latitude, longitude = at.longitude, where = where });

            var station = (Terra.HomeLatitude, Terra.HomeLongitude);
            var own = planet.PlaceOf(player.at);
            if (close || planet.FromHome(player.at) > 4000.0) Add("Research station", "", station);
            Add(Speech.Name(save.look.callsign) + " (you)", "you", own, meeting != null ? "At " + meeting.name : $"In {continent ?? Here}, {WorldPlaces.Degrees(own.latitude, own.longitude)}");
            foreach (var w in save.others)
            {
                var place = w.place;
                bool out_ = place != null && place.scene == Here;
                var at = out_ && place.roaming ? (place.latitude, place.longitude) : out_ ? planet.HomePlace(place.x, place.z) : station;
                string where = out_ && place.roaming ? $"In {WorldPlaces.Continent(at.Item1, at.Item2)}, {WorldPlaces.Degrees(at.Item1, at.Item2)}" : w.station != null && w.station.left ? "By the research station" : w.chapter > 0 ? "In the research station" : "Has not landed yet";
                if (w.chapter > 0) Add(Speech.Name(w.look.callsign), "wanderer", at, where);
            }
            foreach (var c in party.All)
                if (!c.Follows) Add(c.file.name, "wanderer", planet.PlaceOf(c.who.at), char.ToUpperInvariant(c.Doing[0]) + c.Doing.Substring(1));
            foreach (var r in Everyone)
            {
                var stop = lives.Now(r, now);
                // Not on this map, as long as they are up there.
                if (stop.kind == Stop.Kind.Space && !Helps(r) && !Follows(r) && !ambush.Has(r)) continue;
                if (Ours.Abroad && !stop.Away && stop.landmark != null && stop.landmark == lives.Base && !Follows(r) && !Helps(r)) continue;
                var home = Follows(r) ? own : stop.Away && lives.Moved(r) && !Ours.Abroad ? (Ours.latitude, Ours.longitude) : !stop.Away && stop.landmark != null ? (stop.landmark.latitude, stop.landmark.longitude) : stop.kind == Stop.Kind.House && houses.Place(r) is (double, double) house ? house : station;
                // Those who are about right now are where they can be seen.
                var seen = ambush.pack.Around.Find(a => a.who == r) ?? hands.Around.Find(a => a.who == r) ?? band.Around.Find(a => a.who == r) ?? crowd.Around.Find(a => a.who == r);
                Add(Speech.Name(r.look.callsign), "resident", seen != null ? planet.PlaceOf(seen.actor.ground) : ResidentLives.Place(stop, home), lives.Words(r, now));
                if (close && (colony.Place(r) ?? houses.Place(r)) is (double, double) theirs) Add(Speech.Name((Heir(r)?.look ?? r.look).callsign) + "\u2019s house", "home", theirs);
            }
            foreach (var s in save.works.sites)
            {
                if (s.pieces.Exists(p => p.kind == "floor")) Add("Your building", "home", (s.latitude, s.longitude));
                foreach (var p in s.pieces) if (p.kind == "teleporter") Add(p.text, "pad", (s.latitude, s.longitude));
            }
            foreach (var m in lodging.All)
                if (m.town && Town(m.who) is Townsperson t && lodging.House(m) is SiteView theirs) Add(Speech.Name(t.look.callsign), "resident", (theirs.site.latitude, theirs.site.longitude), m.Tenant ? "Your tenant" : "Lives with you");
            if (Lease.Runs && Town(Lease.who) is Townsperson owner && string.IsNullOrEmpty(owner.world)) Add("Your room", "home", PlaceOf(owner), $"At {Speech.Name(owner.look.callsign)}\u2019s in {Where(owner)}");
            foreach (var s in Sights.All) Add(s.name, s.kind == SightKind.City ? "city" : s.kind == SightKind.Wonder ? "wonder" : "camp", (s.latitude, s.longitude), $"{s.country}{(save.station.seen.Contains(Been + s.id) ? "  \u00b7  visited" : "")}");
            if (!close) foreach (var (name, latitude, longitude) in WorldPlaces.Landscapes) Add(name, "region", (latitude, longitude));
            if (close) foreach (var a in animals.Around) Add(a.kind.name, "animal", planet.PlaceOf(a.at));
            foreach (var s in Sights.Story) if (s.id == "ferry" ? save.station.dreamt : s.id == "farm" ? save.station.called : s.id == Churchyard.Id ? save.station.KnowsChurchyard : save.station.landed) Add(s.name, "camp", (s.latitude, s.longitude), s.country);
            if (lives.Base is Landmark ours && !Ours.Abroad) Add("Base of " + Ours.name, "home", (ours.latitude, ours.longitude), $"In {Ours.place}");
            foreach (var r in save.works.rovers) Add("Rover", "home", (r.latitude, r.longitude));

            var reached = save.station.continents;
            string note = close ? $"{NearMap.Reach * 2f / 1000f:0.0} km across.   North is up." : $"{reached.Count} of 7 continents reached: {string.Join(", ", reached)}.   The way around is 1,000 km.";
            ui.Map(true, note + (Mobile.On ? "   Tap the map to close." : ""));
            if (close) { around.Around(player.at); ui.Spots(spots, around.Picture, around.Spot); }
            else ui.Spots(spots, null, (latitude, longitude) => new Vector2((float)(longitude / 360.0 + 0.5), (float)(0.5 - latitude / 180.0)));
        }
    }
}
