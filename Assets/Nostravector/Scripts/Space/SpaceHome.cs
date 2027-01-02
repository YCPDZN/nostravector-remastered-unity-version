using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// What the wanderer brings along to other worlds: their companions, who follow them and take the same orders as on Earth, and everything
    /// that can be built, made and driven there. It is all done by the classes that do it on Earth (Companions/Party.cs, Frontier/Camp.cs,
    /// Crafting/Builder.cs). FarWorld.cs tells them about the ground. The teleporters are in SpaceGates.cs.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>One place to be on foot in: a world, or the hall of a station.</summary>
        class Haunt
        {
            public GameObject root;
            public FarWorld world;
            public FarLife life;
            public FarOre ore;
            public Settlement town;
            public Outland land;
            public Heavens.Body on;
            /// <summary>Trees and stones that were felled there since the game began.</summary>
            public List<Vector3> felled;
        }

        Haunt haunt;
        Party party;
        Camp camping;
        /// <summary>The player, for whoever follows them. SpaceFence.cs moves them.</summary>
        Explorer body;
        /// <summary>The building the scene is laid against while they are in it or beside it. Null for the ground under their feet.</summary>
        SiteView leaning;
        bool dozes;
        float strode, lookedAround;
        readonly Dictionary<string, List<Vector3>> felledOn = new Dictionary<string, List<Vector3>>();

        bool Building => camping != null && camping.Building;
        bool Driving => camping != null && camping.Driving;

        // ------------------------------------------------------------ the place itself

        Outland Built_(Heavens.Body b) => save.outlands.Find(o => o.system == heavens.system.id && o.world == b.world.id);

        void Raise(Heavens.Body b)
        {
            var h = haunt = new Haunt { on = b, root = new GameObject(b != null ? "Here" : "Hall") };
            h.world = h.root.AddComponent<FarWorld>();
            h.life = h.root.AddComponent<FarLife>();
            h.ore = h.root.AddComponent<FarOre>();
            h.life.world = h.ore.world = h.world;
            h.ore.life = h.life;
            h.life.dust = (at, size, many) =>
            {
                blasts.Chips(here + (double3)(float3)(Quaternion.Inverse(transform.rotation) * at), size, many, h.life.vein);
                blasts.Puff(here + (double3)(float3)(Quaternion.Inverse(transform.rotation) * at), 0.10f + size * 0.22f, Quaternion.Inverse(transform.rotation) * new Vector3(Random.Range(-1f, 1f), 1.6f, Random.Range(-1f, 1f)), b != null ? Galaxy.Colour(b.world.low, Color.gray) : Color.gray);
            };
            if (b != null)
            {
                h.land = Built_(b) ?? new Outland { system = heavens.system.id, world = b.world.id };
                string key = $"{heavens.system.id}/{b.world.id}";
                if (!felledOn.TryGetValue(key, out h.felled)) felledOn[key] = h.felled = new List<Vector3>();
                h.world.relief = b.relief;
                h.world.radius = b.radius;
                h.world.burns = b.world.seaGlow || b.relief.sort == "lava";
                h.life.land = () => b.land;
                h.life.walls = AroundHouses;
                h.life.felled = r =>
                {
                    h.felled.Add(r.way);
                    // By the time somebody has felled so many, the first may have grown again
                    if (h.felled.Count > 400) h.felled.RemoveAt(0);
                    b.land?.Fell(r);
                    Opened(0f);
                };
                h.life.mown = () => Opened(40f);
                h.ore.dug = Unearth;
                h.world.berth = x => transform.rotation * ((Vector3)(float3)(shipAt - here) + shipTurn * new Vector3(13f, 0f, x - 4f));
                h.world.kept = Kept;
            }
            else
            {
                h.land = new Outland { system = heavens.system.id };
                if (cave != null)
                {
                    h.world.name = cave.nest ? Outpost.Name : cave.camp ? cave.bastion.name : cave.aboard ? Cygnus.Name : cave.house ? Commons.Name : cave.hold ? Gaol.Name : Tower ? CaraxTower.Name : cave.pinnacle ? Pinnacle.Name : "Mountain";
                    h.world.closed = cave.nest ? "Nobody builds with the Catharsis next door" : cave.camp ? "Nobody builds in the middle of a siege" : cave.aboard ? "Nobody builds on a warship" : cave.house ? "Nobody builds in the House of Commons" : cave.hold ? "Nobody builds down here" : cave.pinnacle ? "Nobody builds in the middle of a siege" : "Nobody builds inside the mountain";
                    h.world.floor = (_, _) => 0f;
                    h.world.berth = x => cave.down + cave.downWay * 2.4f;
                    h.life.walls = (p, room) => { float y = p.y; p = cave.Inside(p, Mathf.Max(room, 0.34f)); p.y = y; return p; };
                    Remeasure();
                    Lay();
                    h.town = Settlement.Out(h.world, h.life, h.land.works);
                    return;
                }
                if (decks != null)
                {
                    h.world.name = Ship.name;
                    h.world.closed = "Nobody builds inside a ship";
                    h.world.floor = (_, _) => 0f;
                    h.world.berth = x => new Vector3(decks.landing.x, 0f, decks.landing.y);
                    h.life.walls = (p, room) => { float y = p.y; p = decks.Inside(deck, p, Mathf.Max(room, 0.34f)); p.y = y; return p; };
                    Remeasure();
                    Lay();
                    h.town = Settlement.Out(h.world, h.life, h.land.works);
                    return;
                }
                h.world.floor = (x, z) => Within(new Vector3(x, 0f, z), 0.4f).y;
                h.world.berth = x => SpaceStation.Own + new Vector3(12.5f, 0f, x - 9f);
                h.life.walls = (p, _) => { var q = Clear(p, false); q.y = p.y; return q; };
            }
            Remeasure();
            Lay();
            h.town = Settlement.Out(h.world, h.life, h.land.works);
            if (b != null) OpenColony(b);
        }

        void Fall()
        {
            if (haunt == null) return;
            leaning = null;
            colony = null;
            if (haunt.town != null) Destroy(haunt.town.gameObject);
            Destroy(haunt.root);
            haunt = null;
            Remeasure();
        }

        void Lay()
        {
            if (haunt.on != null) haunt.world.Lay(here - haunt.on.at, transform.rotation);
        }

        /// <summary>What stands on the world below, seen from the ship as well. Every frame.</summary>
        void Homes(float dt)
        {
            if (inside != null) return;
            var b = doing is Doing.Ashore or Doing.Lands or Doing.Rises ? on ?? Lowest() : doing == Doing.Flies ? Lowest() : null;
            if (b != null && b.relief.gas) b = null;
            if (haunt != null && haunt.on != b) Fall();
            if (b == null) return;
            if (haunt == null) { if (towns.Count > 0 || GreatCity() is var great && great.b == b && great.far < great.m.reach + 900f || Built_(b)?.Any == true || Ours.At(heavens.system.id, b.world.id)) Raise(b); else return; }
            Pads();
            if (doing == Doing.Ashore) return;
            Lay();
            haunt.world.Shift(p => p);
            haunt.town.Tick(Vector3.zero, dt);
        }

        /// <summary>Why nothing can be built on a spot of this world, or null.</summary>
        string Kept(Vector3 at)
        {
            if (within_ || Sheltered) return "Not in here";
            if (manor != null && (manor.position - at).sqrMagnitude < 16f * 16f) return "Too close to Tyrotaronus\u2019s house";
            var ship_ = Quaternion.Inverse(shipTurn) * (Quaternion.Inverse(transform.rotation) * at - (Vector3)(float3)(shipAt - here));
            if (Mathf.Abs(ship_.x) < 12.5f && Mathf.Abs(ship_.z) < 18f && Mathf.Abs(ship_.y) < 30f) return "Too close to your ship";
            return (AroundHouses(at, 1.8f) - at).sqrMagnitude > 1e-4f ? "Too close to somebody\u2019s house" : null;
        }

        // ------------------------------------------------------------ where nothing grows any more

        /// <summary>For the ground of a world, which asks beside the game: a picture of how it is now, that nobody changes.</summary>
        Func<Vector3, float, bool> Gaps(Heavens.Body b)
        {
            var spots = new List<Vector4>();
            void Spot_(Vector3 way, float room) => spots.Add(new Vector4(way.x, way.y, way.z, room));
            if (Built_(b) is Outland o)
                foreach (var s in o.works.sites)
                    foreach (var p in s.pieces)
                    {
                        var (latitude, longitude) = SiteView.PlaceOf(s, p, b.radius);
                        Spot_((Vector3)(float3)Terra.Direction(latitude, longitude), p.kind == "floor" || p.kind == "roof" ? 2.3f : p.kind == "teleporter" ? 1.8f : Mathf.Max(0.9f, Pieces.Get(p.kind) is PieceKind k && k.snap == Snap.Free && k.hang == Hang.No ? Mathf.Max(k.room.y, k.room.x * 0.7f) + 0.3f : 0f));
                    }
            // The guild has put its houses up there
            if (haunt != null && haunt.on == b && haunt.town != null)
                foreach (var v in haunt.town.Sites)
                    if (v.site.owner.Length > 0)
                        foreach (var p in v.site.pieces)
                        {
                            var (latitude, longitude) = SiteView.PlaceOf(v.site, p, b.radius);
                            Spot_((Vector3)(float3)Terra.Direction(latitude, longitude), p.kind == "floor" || p.kind == "roof" ? 2.3f : 1.4f);
                        }
            if (felledOn.TryGetValue($"{heavens.system.id}/{b.world.id}", out var felled)) foreach (var way in felled) Spot_(way, -1f);
            if (b == Mars) Spot_(Olympus.Shelf, 47f);
            if (b == Hollow) Spot_(Caloris.Way, 62f);
            if (b == Tamez_) { Spot_(Tamez.Way, 14f); Spot_(Tamez.At(14f), 7f); Spot_(Tamez.At(Tamez.Pad), 27f); }
            if (b == Eris) Spot_(Erisconos.Way, 102f);
            if (b == Janira) Spot_(Karribassa.Way, 156f);
            else if (b.world != null && Bastion.On(b.world.id) is Bastion post_ && Stands(post_)) Spot_(post_.way, 100f);
            if (b.world != null && Metropolis.On(b.world.id) is Metropolis great) { Spot_(great.way, great.reach + 27f); Spot_(great.At(great.reach + 32f), 26f); Spot_(great.At(great.Pad), 34f); }
            if (b == Moon && reactor != null) Spot_(reactorWay, 8.5f);
            if (spots.Count == 0) return null;
            var all = spots.ToArray();
            float radius = b.radius;
            return (way, girth) =>
            {
                foreach (var s in all)
                {
                    float x = (way.x - s.x) * radius, y = (way.y - s.y) * radius, z = (way.z - s.z) * radius, far = x * x + y * y + z * z;
                    // A felled one is itself and nobody beside it
                    if (s.w < 0f ? girth > 0f && far < 0.04f : far < (s.w + girth) * (s.w + girth)) return true;
                }
                return false;
            };
        }

        /// <summary>Something was built or felled: the ground is told, and what grows within so many metres is sown again.</summary>
        void Opened(float within)
        {
            var b = haunt?.on;
            if (b?.land == null) return;
            b.land.cleared = Gaps(b);
            if (within > 0f) b.land.Resow((Vector3)(float3)math.normalize(here - b.at), within);
            haunt.life.Watch(feet);
        }

        // ------------------------------------------------------------ on foot there

        /// <summary>The wanderer has just stepped out, and so do those who travel with them.</summary>
        void Joins()
        {
            if (inside != null) { Fall(); Raise(null); if (cave == null && decks == null) Pads(); }
            else if (haunt == null || haunt.on != on) { Fall(); Raise(on); Pads(); }
            leaning = null;
            Lay();
            haunt.world.Shift(p => p);
            body = new Explorer(walker, haunt.world, haunt.life);
            Mirror();
            haunt.life.Watch(feet);
            haunt.ore.Watch(feet);
            haunt.town.Look(feet);
            party = new Party(haunt.world, haunt.life, body, folk, save, null, catalog, decks != null)
            {
                Shared = c => Share(c.file), Threatened = c => Threaten(c.file), Charted = OpenChart, Guild = OpenGuild, Home = OpenHome, Risen = () => Reborn.Any(save) ? OpenRisen : (Action)null, Earned = Teach, Traded = () => Snapshot(),
                Recorded = text => OfPlan(text) ?? Siege.ChatRecording(text),
                Chat = c => c.file.id == "orion" ? Told_(save.station.OrionAway ? new[] { Siege.Waits } : OrionSays) : c.file.id == "croxian" ? Told_(Siege.CroxianChats) : c.file.id == "malia" ? Told_(Siege.MaliaChats) : c.file.id == "nico" ? Told_(NicoSays) : c.file.id == "khazglar" ? Told_(Olympus.Chats) : c.file.id == "nyrexia" ? Told_(Erisconos.Chats) : c.file.id == "james-ti" ? Told_(Crypt.Chats) : c.file.id == Fate.Tigris ? Told_(TigrisChats) : c.file.id == CompanionFile.Irie ? Told_(IrieChats) : c.file.id == "silas" ? Told_(SilasChats) : null
            };
            camping = new Camp(haunt.world, haunt.life, body, folk, save, haunt.town, haunt.ore, radio) { Catalog = catalog, Gates = OpenGates, Beside = () => decks != null && decks[deck].places.Exists(p => p.use == "craft" && (p.at - Flat(feet)).magnitude < 2.6f) };
            camping.Changed += () => { Keep(); Snapshot(); };
            camping.Sounded += (clip, loud) => Sound(clip, loud);
            camping.Earned += Teach;
            camping.Made += kind => { Raised(); Notices(kind); };
            camping.Hands = HandRows;
            camping.Sleep += (_, _) => { if (Braving) folk.Gain("Nobody sleeps through this storm", false); else if (!dozes) StartCoroutine(Nap()); };
            party.Settle(camping, () => talkingTo != null || attends, SparWith, at =>
            {
                float near = 1f - Mathf.Clamp01((at - feet).magnitude / 45f);
                if (near > 0f) Sound(smash, 0.45f * near * near);
            });
            Rallies();
        }

        /// <summary>One more piece in all the worlds than there has ever been.</summary>
        void Raised()
        {
            Keep();
            int standing = save.works.sites.Sum(s => s.pieces.Count) + save.outlands.Sum(o => o.works.sites.Sum(s => s.pieces.Count));
            if (standing <= save.growth.built) return;
            save.growth.built = standing;
            Teach(Levels.Piece);
        }

        int chatted;
        Func<string> Told_(string[] lines) => () => lines[chatted++ % lines.Length];

        /// <summary>And all of them are gone again. What was built stays.</summary>
        void Parts()
        {
            if (camping == null) return;
            if (camping.Driving) camping.Leave();
            if (camping.Building) camping.builder.Close();
            folk.Plan(null);
            folk.Hush();
            Keep();
            party.Close();
            party = null;
            camping = null;
            if (sunk > 0f && walker != null) walker.seated = 0f;
            sunk = 0f;
            body = null;
            leaning = null;
            if (haunt?.on == null) Fall();
        }

        /// <summary>A world that somebody has built on is worth remembering.</summary>
        void Keep()
        {
            if (haunt?.on == null) return;
            if (!haunt.land.Any) save.outlands.Remove(haunt.land);
            else if (!save.outlands.Contains(haunt.land)) save.outlands.Add(haunt.land);
            if (Driving) camping.Rover.Note();
            // A house that was just begun: nothing grows in it from now on
            if (haunt.on.land != null) haunt.on.land.cleared = Gaps(haunt.on);
        }

        void Mirror() => body?.Mirror(feet + new Vector3(0f, height, 0f), facing, going, height, airborne, swims);

        /// <summary>The ground under a place of the scene, or the floor that somebody built over it.</summary>
        /// <param name="limit">Nothing higher than that. Whoever walks steps up no higher.</param>
        (Vector3 at, Vector3 way, float high) Footed(Vector3 p, float limit)
        {
            var (at, way, high) = Onto(p);
            if (haunt == null || haunt.town == null) return (at, way, high);
            float top = haunt.town.Top(at.x, at.z, limit);
            if (top > at.y) { high += top - at.y; at.y = top; }
            return (at, way, high);
        }

        /// <summary>Round the trees, the stones and the walls.</summary>
        Vector3 Past(Vector3 p)
        {
            if (haunt == null) return AroundHouses(p, 0.45f);
            float y = p.y;
            p = AroundManor(AroundBunker(p, 0.45f), 0.45f);
            if (power < 0.5f) { p = haunt.life.Around(p, 0.26f); p = haunt.ore.Around(p, 0.24f); }
            p = haunt.town.Around(p);
            p.y = y;
            return p;
        }

        /// <summary>Not through a roof.</summary>
        void Under(float before)
        {
            if (within_ && height > Caloris.H - 2.2f) { height = Caloris.H - 2.2f; rising = Mathf.Min(rising, 0f); }
            if (height > Tamez.H - 2.15f && Sheltered) { height = Tamez.H - 2.15f; rising = Mathf.Min(rising, 0f); }
            if (!airborne || rising <= 0f || haunt == null) return;
            float over = haunt.town.Ceiling(new Vector3(feet.x, feet.y + before, feet.z)) - 1.9f - feet.y;
            if (height > over && over > before - 0.4f) { height = Mathf.Max(over, 0f); rising = 0f; }
        }

        /// <summary>Before the player moves: what the keys do with whatever they build.</summary>
        void Works_(ref Keys keys)
        {
            if (camping == null) return;
            Mirror();
            if (!camping.Building) return;
            if (keys.piece != 0) camping.builder.Turn(keys.piece);
            if (keys.matter != 0) camping.builder.TurnMatter(keys.matter);
            if (keys.rotate) camping.builder.Rotate();
            if (keys.tune) camping.builder.TurnGroup();
            if (keys.copy) camping.Copy();
            camping.builder.Tick(view.transform.position, view.transform.forward, body.at, orbit);
            if (keys.fired || keys.use) camping.Place();
            else if (keys.remove) camping.Dismantle();
            else if (keys.arms) camping.Undo();
            // The press that puts the last piece up does nothing else, although the building may be over by now.
            keys.fired = keys.fire = keys.use = keys.guard = keys.pick = keys.tune = keys.arms = keys.kick = keys.style = false;
            keys.swap = 0;
        }

        /// <summary>How far the player has sat down, 0 to 1.</summary>
        float sunk;

        /// <summary>On a seat that somebody built: the middle of it, or null while they stand. A step or a jump gets them up.</summary>
        Vector3? Rests(ref Keys keys, float dt)
        {
            if (camping?.Seat is (Vector3 at, float yaw) && !airborne && !swims)
            {
                // Something has taken them somewhere else meanwhile
                bool gone = sunk > 0f && (at - feet).magnitude > 2.5f;
                if (gone) { camping.Rise(); camping.Stood = null; }
                else if (bout.On || keys.jump || keys.dodge || keys.move.sqrMagnitude > 0.09f) camping.Rise();
                else
                {
                    sunk = Mathf.MoveTowards(sunk, 1f, dt / 0.45f);
                    walker.seated = Mathf.SmoothStep(0f, 1f, sunk);
                    feet = Vector3.Lerp(feet, new Vector3(at.x, feet.y, at.z), Mathf.Max(sunk, dt * 9f));
                    facing = Mathf.MoveTowardsAngle(facing, yaw, 540f * dt);
                    going = Vector2.zero;
                    keys.move = Vector2.zero;
                    keys.fired = keys.fire = keys.guard = keys.arms = keys.kick = keys.jump = keys.hold = keys.dodge = false;
                    return at;
                }
            }
            // Back to where they stood before, whoever got them up
            if (camping?.Stood is Vector3 back) { if (sunk > 0f) feet = new Vector3(back.x, feet.y, back.z); camping.Stood = null; }
            if (sunk > 0f) walker.seated = Mathf.SmoothStep(0f, 1f, sunk = Mathf.MoveTowards(sunk, 0f, dt / 0.3f));
            return null;
        }

        /// <summary>After they have moved: everybody and everything around them.</summary>
        void Around_(float dt)
        {
            if (camping == null) return;
            Mirror();
            bool free = !Pocketed && !dozes && !attends && talkingTo == null && !bout.On && !pause.Open && !ui.SheetOpen && !ui.MapOpen;
            haunt.life.Look(feet, dt);
            camping.Tick(dt, free, Everybody());
            party.Watching = bout.On;
            party.Storm = Braving;
            party.Tick(dt, camping.Driving, Braving);
            Answers_();
            party.Listen(bout, dt);
            folk.Plan(camping.Building && !Pocketed && !ui.MapOpen ? camping.builder : null);
            Feels_();
            if (decks != null) { if (intruder != null && walker.Struck && !bout.On) Glances_off(); else if (brood != null && walker.Struck && !bout.On) Strikes_brood(); }
            else if (cave != null) { if (walker.Struck && !bout.On) Strikes(); }
            else if (walker.Struck && !bout.On && !camping.Driving && camping.Struck()) { Sound(smash, 0.6f, 1.1f); jolted = Mathf.Max(jolted, 0.5f); }
            if (!airborne && !swims && !camping.Driving && (strode += going.magnitude * dt) >= Levels.Walk) { strode = 0f; Teach(1f); }
        }

        IEnumerable<Vector3> Everybody()
        {
            foreach (var c in party.Imported) if (c.Shown) yield return c.who.at;
            foreach (var a in crowd.Around) yield return a.actor.ground;
            foreach (var a in band.Around) yield return a.actor.ground;
            foreach (var a in hands.Around) yield return a.actor.ground;
            foreach (var a in ambush.pack.Around) yield return a.actor.ground;
        }

        /// <summary>What E does with the thing or the companion in front of them, when nothing else is there to do.</summary>
        void Offers(ref string offer, ref Action does, bool gives)
        {
            if (camping == null || airborne) return;
            if (camping.Building) { offer = null; does = null; return; }
            if (!gives) return;
            if (cave == null && decks == null && camping.Offer is string thing) { offer = thing; does = () => { page = Page.None; camping.Use(); if (!camping.Driving) return; airborne = swims = false; Lands(); ui.Prompt(null); }; }
            else if (!swims && party.Facing(orbit) is Companion mate) { offer = $"Give {mate.file.First} orders"; does = () => { page = Page.Orders; party.Toggle(mate); }; }
            else if (offer == null && Helpable() is Resident next) { offer = $"Help with {Speech.Name(next.look.callsign)}\u2019s house"; does = () => Help(next); }
        }

        void SparWith(Companion who)
        {
            if (!who.Close || airborne || swims || bout.On) { folk.Gain("Not here", false); return; }
            who.Take(Order.Follow);
            wished = dodged = 0f;
            bout.Begin(new FoeCompanion(who, camping.InHand, () => camping != null && doing is Doing.Walks or Doing.Ashore));
        }

        // ------------------------------------------------------------ driving

        void Rolls(Keys keys, float dt)
        {
            Turns(keys, dt);
            camping.Drive(new Vector2(keys.move.x, keys.move.y), keys.sprint, torch.enabled, dt);
            var rover = camping.Rover;
            // Not through the walls of a base, however fast it is
            var clear = AroundFort(rover.at, 3f);
            if ((clear - rover.at).sqrMagnitude > 1e-4f) { rover.at = clear; rover.speed *= 0.4f; }
            // The view swings round behind the rover while nobody turns it.
            if (keys.turn.sqrMagnitude > 0.0001f) lookedAround = 1.6f;
            else if ((lookedAround -= dt) <= 0f && Mathf.Abs(rover.speed) > 1.5f) orbit = Mathf.MoveTowardsAngle(orbit, rover.heading, Mathf.Abs(Mathf.DeltaAngle(orbit, rover.heading)) * 1.8f * dt);
            if (keys.tune) { camping.Tune(); }
            else if (keys.skip || keys.rocket) camping.Skip();
            feet = rover.at;
            facing = rover.heading;
            height = rising = power = 0f;
            going = body.speed;
            airborne = swims = false;
            walker.ground = feet;
            walker.yaw = facing;
            Around_(dt);
            People(dt);
            Behind(dt);
            Follows();
            string offer = camping.Offer;
            ui.Prompt(offer);
            if (!keys.use || offer == null) return;
            camping.Use();
            feet = body.at;
            facing = body.heading;
            Lands();
            pack.Jumped();
            ui.Prompt(null);
        }

        // ------------------------------------------------------------ the round ground

        /// <summary>
        /// The ground is round, and the scene is flat. Every few steps it is laid out again around their feet. In a house of their own and
        /// beside it the scene lies as the house does, so that its floors are level however small the world is.
        /// </summary>
        void Follows()
        {
            if (haunt?.on == null) return;
            if (leaning != null && (!haunt.town.Sites.Contains(leaning) || Flat(leaning.at - feet).magnitude > leaning.reach + 20f)) leaning = null;
            if (leaning == null)
            {
                float near = 14f;
                foreach (var v in haunt.town.Sites)
                {
                    float far = Flat(v.at - feet).magnitude - v.reach;
                    if (v.site.owner.Length > 0 || far > near || Mathf.Abs(v.at.y - feet.y) > 60f) continue;
                    near = far;
                    leaning = v;
                }
                if (leaning != null)
                {
                    var way = (Vector3)(float3)Terra.Direction(leaning.site.latitude, leaning.site.longitude);
                    Relay(on.at + (double3)(float3)way * (double)(on.radius + leaning.site.height), way);
                    return;
                }
            }
            if (leaning == null && feet.x * feet.x + feet.z * feet.z > 20f * 20f) { var up = Onto(feet).way; Relay(Ground(on, up), up); }
        }

        void Relay(double3 to, Vector3 up)
        {
            var had = transform.rotation;
            var was = had * (Vector3)(float3)(to - here);
            here = to;
            Upright(up);
            var turned = transform.rotation * Quaternion.Inverse(had);
            Vector3 Move(Vector3 p) => turned * (p - was);
            eye = Move(eye); focusAt = Move(focusAt);
            float stood = walker.ground.y - feet.y;
            feet = Move(feet);
            walker.ground = feet + new Vector3(0f, stood, 0f);
            walker.transform.position = Move(walker.transform.position);
            pack.Jumped();
            Lay();
            haunt.world.Shift(Move);
            // Only now is the ground they are to stand on in its new place
            Relaid(Move);
            Mirror();
            haunt.life.Watch(feet);
            haunt.ore.Watch(feet);
            view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(focusAt - eye));
            Stands();
            Towns();
        }

        // ------------------------------------------------------------ what comes of it

        /// <summary>A pickaxe has broken it up. What it held is on its way into the bag.</summary>
        void Unearth(WorldLand.Deposit d)
        {
            space.dug.Add(Key(on, d));
            if (space.dug.Count > 300) space.dug.RemoveAt(0);
            on.land?.Take(d);
        }

        /// <param name="raw">Before the difficulty has its say.</param>
        void Teach(float raw)
        {
            var growth = save.growth;
            int before = growth.Level;
            if (raw <= 0f || before >= Levels.Top) return;
            growth.experience += Difficulties.Experience(raw);
            Residents.PlayerLevel = growth.Level;
            if (growth.Level > before) ui.Notice($"LEVEL {growth.Level}", Levels.Brings(before, growth.Level), 5f);
        }

        static readonly string[] Naps = { "THAT WAS A GOOD NAP", "BACK ON YOUR FEET", "A LITTLE SLEEP GOES A LONG WAY", "BRIGHT EYES. ON YOU GO" };

        /// <summary>Out here a day is as long as the world likes, so sleep is a nap and nothing else changes.</summary>
        IEnumerator Nap(bool rented = false) => Nap(rented ? "YOU SLEPT IN YOUR ROOM" : "YOU SLEPT IN YOUR OWN BED");
        IEnumerator Nap(string where)
        {
            dozes = true;
            ui.Prompt(null);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 1.4f)) yield return null;
            yield return new WaitForSeconds(2.4f);
            save.belongings.heat = Belongings.FullHeat;
            dozes = false;
            ui.Notice(where, Naps[Random.Range(0, Naps.Length)], 4.5f);
            Snapshot();
        }
    }
}
