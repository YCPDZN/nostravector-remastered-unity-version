using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The animals around the player. Every patch of the planet has its own, chosen by its climate and its part of the world, and the same
    /// ones all day. Herds graze and stroll, run from people and from hunters, and settle down again. In the cities live those who live
    /// with people.
    /// </summary>
    public class Wildlife : MonoBehaviour
    {
        /// <summary>Patches of about 240 metres. Their animals come when the player is this near and go when they are out of sight.</summary>
        const int Level = 10;
        const float Come = 270f, Gone = 360f, Sea = 0.25f;

        readonly List<Herd> herds = new List<Herd>();
        readonly List<(Tile tile, float far)> patches = new List<(Tile, float)>();
        readonly float[] weights = new float[Fauna.All.Length];
        Planet planet;
        PlanetLife life;
        Settlement town;
        bool plain;
        int most;
        float lookAt;
        int frame;

        /// <summary>All that are about, for the map.</summary>
        public IEnumerable<Creature> Around { get { foreach (var h in herds) foreach (var c in h.all) yield return c; } }
        public int Count { get { int n = 0; foreach (var h in herds) n += h.all.Count; return n; } }

        public static Wildlife Begin(Planet planet, PlanetLife life, Settlement town)
        {
            var w = new GameObject("Animals").AddComponent<Wildlife>();
            w.planet = planet;
            w.life = life;
            w.town = town;
            w.plain = PhoneGraphics.Sparing;
            w.most = PhoneGraphics.Sparing ? 12 : Mobile.On || QualitySettings.GetQualityLevel() == 0 ? 22 : 38;
            planet.Moved += w.Shift;
            return w;
        }

        void OnDestroy() { if (planet != null) planet.Moved -= Shift; Creature.Forget(); }

        void Shift(Func<Vector3, Vector3> move)
        {
            foreach (var h in herds)
            {
                h.middle = move(h.middle);
                h.danger = move(h.danger);
                foreach (var c in h.all) { c.at = move(c.at); c.goal = move(c.goal); c.from = move(c.from); c.to = move(c.to); c.Moved(); c.root.position = c.at; }
            }
        }

        // ------------------------------------------------------------ who lives here

        static float Flat(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return Mathf.Sqrt(x * x + z * z); }

        void Look(Vector3 player)
        {
            for (int i = herds.Count - 1; i >= 0; i--)
            {
                var h = herds[i];
                float near = Flat(h.middle, player);
                foreach (var c in h.all) near = Mathf.Min(near, Flat(c.at, player));
                if (near < Gone) continue;
                foreach (var c in h.all) c.Remove();
                herds.RemoveAt(i);
            }
            if (Count >= most) return;

            foreach (var v in town.Sights.All)
            {
                if (v.mason == null || v.Far(player.x, player.z, 40f)) continue;
                var with = Fauna.With(v.sight.id);
                for (int i = 0; i < with.Length; i++) if (Settle(v, with[i], i, player)) return;
            }

            patches.Clear();
            for (int x = -2; x <= 2; x++)
                for (int z = -2; z <= 2; z++)
                {
                    var tile = Tile.Holding(planet.DirectionAt(player + new Vector3(x * 150f, 0f, z * 150f)), Level);
                    if (patches.Exists(p => p.tile.Equals(tile))) continue;
                    patches.Add((tile, Flat(planet.SceneOf(tile.Direction(0.5, 0.5) * Terra.Radius), player)));
                }
            patches.Sort((a, b) => a.far.CompareTo(b.far));
            // One patch at a time, so that nothing stutters.
            foreach (var (tile, far) in patches)
                if (far < Come) for (int layer = 0; layer < 2; layer++) if (Settle(tile, layer, player)) return;
        }

        bool Here(long key) => herds.Exists(h => h.key == key);

        /// <summary>What a spot on the planet is like.</summary>
        public static Habitat At(in Terra terra, double3 d)
        {
            var (latitude, longitude) = Terra.Place(d);
            var soil = terra.At(d, 1f);
            var h = new Habitat { latitude = latitude, longitude = longitude, continent = WorldPlaces.Continent(latitude, longitude), region = WorldPlaces.Region(latitude, longitude), soil = soil, sea = soil.height < -5f };
            if (soil.height < Sea || soil.height > 30f) return h;
            var north = Planet.North(d);
            var east = math.cross(d, north);
            for (int i = 0; i < 8 && !h.shore; i++) { double a = i * math.PI_DBL * 0.25; h.shore = terra.At(math.normalize(d + (north * math.cos(a) + east * math.sin(a)) * (110.0 / Terra.Radius)), 8f).height < -0.5f; }
            return h;
        }

        /// <summary>The animals of a patch: first those on the ground or in the water, then those in the air. False if they are here already.</summary>
        bool Settle(Tile tile, int layer, Vector3 player)
        {
            long key = ((long)tile.GetHashCode() << 8) | (uint)layer;
            if (Here(key)) return false;
            // Herds move on: tomorrow others are here.
            var luck = new System.Random(unchecked((int)tile.Seed ^ layer * 7919 ^ (int)(DateTime.UtcNow.Ticks / TimeSpan.TicksPerDay) * 104729));
            var d = tile.Direction(0.2 + 0.6 * luck.NextDouble(), 0.2 + 0.6 * luck.NextDouble());
            var herd = new Herd { key = key, luck = luck };
            herds.Add(herd);              // an empty one stands for a patch where nobody lives
            var h = At(planet.Terra, d);
            herd.middle = planet.SceneOf(d * (Terra.Radius + h.soil.height));
            var kind = Fauna.Choose(h, (float)luck.NextDouble(), (float)luck.NextDouble(), weights, layer);
            if (kind == null) return true;
            bool flies = kind.moves == Moves.Flies;
            if (flies && herds.Exists(o => o.all.Count + o.waiting > 0 && (o.kind == kind || o.kind.moves == Moves.Flies && o.all.Count > 4))) return true;      // enough wings for one sky
            if (!flies && (Sights.Covers(d) || planet.FromHome(herd.middle) < 70.0 || Flat(herd.middle, player) < 26f)) return true;
            if (h.shore && !flies && kind.moves != Moves.Walks) herd.middle = Beach(herd.middle);
            Fill(herd, kind, luck.Next(kind.least, kind.most + 1));
            return true;
        }

        /// <summary>Those who like the sea are found close to it.</summary>
        Vector3 Beach(Vector3 from)
        {
            var best = from;
            float least = from.y - Planet.SeaLevel(from.x, from.z);
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI / 8f, r = 30f + 45f * (i % 3);
                float x = from.x + Mathf.Sin(a) * r, z = from.z + Mathf.Cos(a) * r, y = planet.Height(x, z), up = y - Planet.SeaLevel(x, z);
                if (up < 0.7f || up > least) continue;
                least = up;
                best = new Vector3(x, y, z);
            }
            return best;
        }

        /// <summary>The animals of a city or a camp.</summary>
        bool Settle(SightView v, string id, int number, Vector3 player)
        {
            int place = town.Sights.All.IndexOf(v);
            long key = ~(((long)place << 8) | (uint)number);
            if (Here(key)) return false;
            var kind = Fauna.Get(id);
            var haunts = v.mason.haunts;
            if (kind == null || haunts.Count == 0) return false;
            var luck = new System.Random(place * 977 + number * 31 + (int)(DateTime.UtcNow.Ticks / TimeSpan.TicksPerDay));
            var (at, roam) = haunts[(number * 5 + place) % haunts.Count];
            var middle = v.Scene(new Vector3(at.x, 0f, at.y));
            if (Flat(middle, player) > Come) return false;
            var herd = new Herd { key = key, luck = luck, tame = true, roam = Mathf.Clamp(roam + 3f, 5f, 16f), middle = middle };
            herds.Add(herd);
            Fill(herd, kind, luck.Next(kind.least, kind.most + 1));
            return true;
        }

        void Fill(Herd herd, Kind kind, int count)
        {
            herd.kind = kind;
            herd.hungry = 15f + 60f * (float)herd.luck.NextDouble();
            herd.round = (float)herd.luck.NextDouble() * 360f;
            herd.wide = kind.high > 25f ? 30f + 25f * (float)herd.luck.NextDouble() : 55f + 30f * (float)herd.luck.NextDouble();
            if (!herd.tame) herd.roam = kind.moves == Moves.Swims || kind.moves == Moves.Leaps ? 70f : Mathf.Clamp(10f + count * kind.room * 3.5f, 14f, 40f);
            herd.waiting = count;
        }

        /// <summary>One more joins its herd.</summary>
        void Join(Herd herd)
        {
            herd.waiting--;
            var kind = herd.kind;
            int number = herd.all.Count;
            var at = herd.middle;
            float heading = (float)herd.luck.NextDouble() * 360f;
            bool stands = false;
            for (int i = 0; i < 9 && !stands; i++)
            {
                float a = (float)herd.luck.NextDouble() * Mathf.PI * 2f, r = Mathf.Sqrt((float)herd.luck.NextDouble()) * herd.roam * 0.7f;
                at = herd.middle + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                stands = kind.moves == Moves.Flies || Good(kind, at, herd.tame);
            }
            if (!stands) return;
            at.y = Stand(at.x, at.z);
            var c = new Creature(kind, herd, transform, at, heading, herd.luck, plain);
            if (kind.moves == Moves.Flies)
            {
                // Geese fly in a wedge, parrots in a loose bunch, vultures one above the other.
                int side = number % 2 == 0 ? 1 : -1, row = (number + 1) / 2;
                c.place = kind.id == "goose" ? new Vector3(side * row * 1.9f, 0f, -row * 1.7f) : kind.high > 25f ? new Vector3(0f, number * 3.4f, 0f) : new Vector3((float)herd.luck.NextDouble() * 9f - 4.5f, (float)herd.luck.NextDouble() * 4f, (float)herd.luck.NextDouble() * 9f - 4.5f);
            }
            herd.all.Add(c);
        }

        float Stand(float x, float z) { float h = planet.Height(x, z); return Mathf.Max(h, town.Top(x, z, h + 0.6f)); }

        /// <summary>Whether this animal could be at a spot: land for the ones, deep water for the others, and out of the towns for all that are wild.</summary>
        bool Good(Kind kind, Vector3 p, bool tame)
        {
            float up = planet.Height(p.x, p.z) - Planet.SeaLevel(p.x, p.z);
            if (kind.moves == Moves.Swims || kind.moves == Moves.Leaps) return up < -2.5f - kind.room;
            if (up < Sea) return false;
            p.y = up + Planet.SeaLevel(p.x, p.z) + 0.3f;
            return tame ? !town.Sights.Holds(p, kind.room) : town.Sights.At(p, 2f) == null && !town.Built(p);
        }

        // ------------------------------------------------------------ every frame

        /// <param name="fuss">Metres a second the player moves, for how much they frighten.</param>
        public void Tick(Vector3 player, float fuss, float dt)
        {
            if (!planet.Ready) return;
            frame++;
            if ((lookAt -= dt) <= 0f) { lookAt = 0.05f; Look(player); }
            foreach (var h in herds) if (h.waiting > 0 && Count < most) { Join(h); break; }
            foreach (var h in herds) if (h.all.Count > 0) Tick(h, player, fuss, dt);
        }

        void Tick(Herd h, Vector3 player, float fuss, float dt)
        {
            h.alarm -= dt;
            if (h.kind.moves == Moves.Flies) { Circle(h, dt); }
            else
            {
                Scare(h, player, fuss);
                if (h.kind.temper == Temper.Hunter && h.kind.moves == Moves.Walks) Hunt(h, dt);
                foreach (var c in h.all)
                    if (c.flight >= 0f) Fly(c, dt);
                    else if (h.kind.moves == Moves.Swims || h.kind.moves == Moves.Leaps) Swim(c, dt);
                    else { Think(c, player, fuss, dt); Walk(c, player, dt); }
            }
            for (int i = 0; i < h.all.Count; i++)
            {
                var c = h.all[i];
                float far = Flat(c.at, player);
                c.Pose(dt, far < 60f || (frame + i) % (far < 140f ? 2 : 4) == 0);
            }
        }

        // ------------------------------------------------------------ fear and hunger

        /// <summary>How near the player may come before the herd runs. Who walks slowly gets closer.</summary>
        static float Nerve(Kind k, float fuss) => k.shy * (fuss < 0.3f ? 0.45f : fuss < 2.4f ? 0.65f : fuss < 6f ? 1f : 1.45f);

        void Scare(Herd h, Vector3 player, float fuss)
        {
            var k = h.kind;
            if (h.tame && k.moves != Moves.Flutters || k.temper == Temper.Calm || k.moves == Moves.Swims || k.moves == Moves.Leaps) return;
            float nerve = Nerve(k, fuss);
            foreach (var c in h.all)
                if (c.flight < 0f && Flat(c.at, player) < nerve && Mathf.Abs(c.at.y - player.y) < 12f + nerve) { Alarm(h, player, k.temper == Temper.Hunter ? 2.2f : 3.5f); return; }
        }

        void Alarm(Herd h, Vector3 danger, float seconds)
        {
            bool fresh = h.alarm <= 0f;
            h.alarm = Mathf.Max(h.alarm, seconds);
            h.danger = danger;
            h.hunting = 0f;
            if (h.kind.moves != Moves.Flutters || !fresh) return;
            foreach (var c in h.all) if (c.flight < 0f) TakeOff(c, danger);
        }

        /// <summary>Hunters run after a herd for some seconds and never quite get there.</summary>
        void Hunt(Herd h, float dt)
        {
            if (h.hunting > 0f)
            {
                h.hunting -= dt;
                if (h.prey == null || h.prey.all.Count == 0 || h.alarm > 0f) h.hunting = 0f;
                else if (Flat(h.all[0].at, h.prey.all[0].at) < 34f) Alarm(h.prey, h.all[0].at, 1.5f);
                return;
            }
            if (h.alarm > 0f || (h.hungry -= dt) > 0f) return;
            h.hungry = Random.Range(45f, 100f);
            h.prey = null;
            float best = 95f;
            foreach (var other in herds)
            {
                if (other.all.Count == 0 || other.tame || other.kind.temper != Temper.Shy || other.kind.moves == Moves.Flies || other.kind.moves == Moves.Flutters) continue;
                float far = Flat(other.all[0].at, h.all[0].at);
                if (far < best) { best = far; h.prey = other; }
            }
            if (h.prey != null) h.hunting = Random.Range(8f, 14f);
        }

        // ------------------------------------------------------------ on the ground

        void Think(Creature c, Vector3 player, float fuss, float dt)
        {
            var (h, k) = (c.herd, c.kind);
            float near = Flat(c.at, player);
            c.afraid -= dt;
            if (h.alarm > 0f || c.afraid > 0f)
            {
                if (c.mood != Creature.Mood.Flees) { c.mood = Creature.Mood.Flees; c.bored = 0f; }
                if ((c.bored -= dt) <= 0f)
                {
                    // Away, but not all in the very same direction.
                    c.bored = Random.Range(0.5f, 1.1f);
                    var away = c.at - h.danger;
                    away.y = 0f;
                    c.goal = c.at + Quaternion.Euler(0f, Random.Range(-28f, 28f), 0f) * (away.sqrMagnitude > 0.01f ? away.normalized : c.Ahead) * 30f;
                }
                c.wish = k.run * (k.temper == Temper.Hunter && c.afraid <= 0f ? 0.4f : 0.86f);
                Settled(c, 0f, 0f);
                return;
            }
            if (c.mood == Creature.Mood.Flees) { c.mood = Creature.Mood.Watches; c.bored = Random.Range(1.5f, 4f); if (!h.tame) h.middle = Vector3.Lerp(h.middle, c.at, 0.5f); }
            if (h.hunting > 0f)
            {
                c.mood = Creature.Mood.Hunts;
                c.goal = h.prey.all[c.GetHashCode() % h.prey.all.Count].at;
                c.wish = k.run * 0.80f;
                c.bored = 1f;
                Settled(c, 0f, 0f);
                return;
            }
            if (c.mood == Creature.Mood.Hunts) { c.mood = Creature.Mood.Watches; c.bored = 3f; h.middle = Vector3.Lerp(h.middle, c.at, 0.4f); }

            bool notices = near < (k.temper == Temper.Tame ? 7f : Mathf.Max(k.shy * 1.7f, 7f)) && fuss < 14f;
            bool dog = k.temper == Temper.Tame && (k.id == "dog" || k.id == "husky");
            if (c.mood == Creature.Mood.Follows)
            {
                // Whoever was kind to a dog has company for a while.
                c.goal = player;
                bool there = near < 2.4f;
                c.wish = there ? 0f : near > 6f ? k.run : k.run * 0.45f;
                Settled(c, 0f, 1f);
                Face(c, player);
                c.sitting = there && c.speed < 0.2f ? 1f : 0f;
                if ((c.bored -= dt) <= 0f || near > 40f) { c.mood = Creature.Mood.Strolls; c.bored = 0f; }
                return;
            }
            // Big calm ones step aside for somebody who comes running.
            if (k.temper == Temper.Calm && near < k.shy * 0.4f && fuss > 3f && k.moves != Moves.Crawls) { c.afraid = 1.4f; h.danger = player; return; }

            c.bored -= dt;
            if (notices && c.mood != Creature.Mood.Strolls && near < k.shy * 1.5f + 3f) { c.mood = Creature.Mood.Watches; c.bored = Mathf.Max(c.bored, 0.8f); }
            if (c.bored <= 0f)
            {
                float luck = Random.value;
                if (c.mood != Creature.Mood.Strolls && luck < 0.55f || Flat(c.at, h.middle) > h.roam * 1.3f)
                {
                    c.mood = Creature.Mood.Strolls;
                    c.bored = Random.Range(5f, 14f);
                    var spot = Random.insideUnitCircle * h.roam;
                    c.goal = h.middle + new Vector3(spot.x, 0f, spot.y);
                    if (!h.tame && c == h.all[0] && Random.value < 0.4f) Drift(h);
                }
                else if (luck < 0.68f) { c.mood = Creature.Mood.Watches; c.bored = Random.Range(2f, 5f); c.looking = Random.Range(-50f, 50f); }
                else if (luck < 0.80f && Sits(k)) { c.mood = Creature.Mood.Sits; c.bored = Random.Range(6f, 16f); }
                else { c.mood = Creature.Mood.Eats; c.bored = Random.Range(4f, 11f); }
            }
            switch (c.mood)
            {
                case Creature.Mood.Strolls:
                    c.wish = k.walk;
                    if (Flat(c.at, c.goal) < 1.2f + k.room) { c.mood = Creature.Mood.Eats; c.bored = Random.Range(3f, 9f); }
                    Settled(c, 0f, dog ? 0.25f : 0f);
                    break;
                case Creature.Mood.Watches:
                    c.wish = 0f;
                    Settled(c, 0f, notices && k.temper == Temper.Tame ? 1f : 0f);
                    if (notices) Face(c, player);
                    break;
                case Creature.Mood.Sits: c.wish = 0f; Settled(c, 0f, 0f); c.sitting = 1f; break;
                default: c.wish = 0f; Settled(c, Eats(k) ? 1f : 0f, 0f); if (!Eats(k)) c.looking = Mathf.Sin(c.stance.clock * 0.35f) * 34f; break;
            }
        }

        static bool Sits(Kind k) => k.moves == Moves.Walks && k.temper != Temper.Shy && k.leg < 0.75f && !(k.leg < 0.7f && k.id == "caiman") && k.id != "yak" && k.id != "horse" && k.id != "goat" && k.id != "boar" && k.id != "tapir";
        /// <summary>Those that eat from the ground. The others look about.</summary>
        static bool Eats(Kind k) => k.temper != Temper.Hunter && k.moves != Moves.Waddles && k.moves != Moves.Crawls && k.temper != Temper.Tame || k.id == "horse" || k.id == "goat" || k.id == "pigeon";

        static void Settled(Creature c, float bow, float wag) { c.bowing = bow; c.wagging = wag; c.sitting = 0f; c.raising = 0f; if (c.mood != Creature.Mood.Watches) c.looking = 0f; }

        /// <summary>Turns the head to somebody, as far as a neck goes.</summary>
        static void Face(Creature c, Vector3 to)
        {
            float way = Mathf.Atan2(to.x - c.at.x, to.z - c.at.z) * Mathf.Rad2Deg;
            c.looking = Mathf.Clamp(Mathf.DeltaAngle(c.heading, way), -75f, 75f);
            c.raising = Mathf.Clamp(14f - c.kind.leg * 14f, -8f, 14f);
        }

        /// <summary>The whole herd moves on to other pasture.</summary>
        void Drift(Herd h)
        {
            var step = Random.insideUnitCircle.normalized * Random.Range(12f, 30f);
            var to = h.middle + new Vector3(step.x, 0f, step.y);
            if (Good(h.kind, to, false)) h.middle = to;
        }

        void Walk(Creature c, Vector3 player, float dt)
        {
            var k = c.kind;
            bool close = Flat(c.at, player) < 90f;
            c.speed = Mathf.MoveTowards(c.speed, c.wish, dt * (c.wish > c.speed ? 5f + k.run * 0.8f : 9f));
            c.bank = 0f;
            c.flapping = 0f;
            if (c.speed > 0.02f)
            {
                var way = c.goal - c.at;
                way.y = 0f;
                way = way.sqrMagnitude > 0.01f ? way.normalized : c.Ahead;
                // Apart from each other and around the player.
                foreach (var o in c.herd.all)
                {
                    if (o == c) continue;
                    float x = c.at.x - o.at.x, z = c.at.z - o.at.z, d = x * x + z * z, room = (k.room + o.kind.room) * 1.1f;
                    if (d < room * room && d > 1e-4f) { float m = Mathf.Sqrt(d); way += new Vector3(x, 0f, z) * ((1f - m / room) * 1.6f / m); }
                }
                float goal = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
                // Look before you leap: water, steep slopes, and towns.
                if ((frame + c.GetHashCode()) % 6 == 0 && !Free(c, goal))
                {
                    int side = Random.value < 0.5f ? 1 : -1;
                    float turn = goal;
                    for (int i = 1; i <= 5; i++) { if (Free(c, turn = goal + side * i * 36f)) break; if (Free(c, turn = goal - side * i * 36f)) break; }
                    goal = turn;
                    c.goal = c.at + Quaternion.Euler(0f, goal, 0f) * new Vector3(0f, 0f, 14f);
                    if (c.mood == Creature.Mood.Strolls) c.bored = Mathf.Min(c.bored, 4f);
                }
                c.heading = Mathf.MoveTowardsAngle(c.heading, goal, dt * Mathf.Lerp(130f, 260f, c.speed / k.run) / Mathf.Max(k.room, 0.6f));
                float off = Mathf.Abs(Mathf.DeltaAngle(c.heading, goal));
                c.at += c.Ahead * (c.speed * dt * Mathf.Lerp(1f, 0.35f, off / 120f));
            }
            if (close)
            {
                var kept = life.Around(c.at, Mathf.Min(k.room * 0.6f, 0.9f));
                c.at = town.Around(kept, Mathf.Min(k.room * 0.55f, 0.8f));
                // The player cannot walk through a cow, nor a cow through the player.
                float x = c.at.x - player.x, z = c.at.z - player.z, d = Mathf.Sqrt(x * x + z * z), room = k.room * 0.7f + 0.3f;
                if (d < room && d > 0.01f && Mathf.Abs(c.at.y - player.y) < 2f) { c.at.x += x / d * (room - d); c.at.z += z / d * (room - d); }
            }
            float ground = c.Ground(Stand, close);
            c.at.y = Mathf.Abs(ground - c.at.y) > 3f ? ground : Mathf.Lerp(c.at.y, ground, 1f - Mathf.Exp(-dt * 14f));
            c.climb = 0f;
            if (!close || k.moves == Moves.Waddles || k.leg < 0.15f && k.moves != Moves.Crawls || k.moves == Moves.Hops) return;
            // Four feet stand along the slope.
            var ahead = c.Ahead * Mathf.Max(k.room * 0.8f, 0.3f);
            if ((frame + c.GetHashCode()) % (c.speed > 0.05f ? 3 : 20) == 0) c.slope = Mathf.Clamp(-Mathf.Atan2(planet.Height(c.at.x + ahead.x, c.at.z + ahead.z) - planet.Height(c.at.x - ahead.x, c.at.z - ahead.z), ahead.magnitude * 2f) * Mathf.Rad2Deg, -32f, 32f);
            c.climb = c.slope;
        }

        bool Free(Creature c, float heading)
        {
            float far = 1.5f + c.kind.room + c.speed * 0.7f, a = heading * Mathf.Deg2Rad;
            var to = c.at + new Vector3(Mathf.Sin(a) * far, 0f, Mathf.Cos(a) * far);
            float y = planet.Height(to.x, to.z);
            // Whoever is somewhere wrong already may go anywhere.
            if (!Good(c.kind, c.at, c.herd.tame)) return y > c.at.y - 0.2f || c.herd.tame;
            return Mathf.Abs(y - c.at.y) < far * (c.kind.id == "ibex" || c.kind.id == "bighorn" || c.kind.id == "snowleopard" ? 1.7f : 1.0f) && Good(c.kind, to, c.herd.tame);
        }

        // ------------------------------------------------------------ in the air

        /// <summary>Up and away, and down again a little further on.</summary>
        void TakeOff(Creature c, Vector3 danger)
        {
            var away = c.at - danger;
            away.y = 0f;
            float far = c.herd.tame ? Random.Range(9f, 20f) : Random.Range(26f, 48f);
            c.from = c.at;
            c.to = c.at;
            for (int i = 0; i < 6; i++)
            {
                var to = c.at + Quaternion.Euler(0f, Random.Range(-50f, 50f) * (1 + i), 0f) * (away.sqrMagnitude > 0.01f ? away.normalized : c.Ahead) * far;
                if (c.herd.tame && Flat(to, c.herd.middle) > 45f || !Good(c.kind, to, c.herd.tame)) continue;
                to.y = Stand(to.x, to.z);
                c.to = to;
                break;
            }
            c.flight = 0f;
            c.flightTime = Mathf.Max(2.6f, Flat(c.from, c.to) / c.kind.run * 1.5f) * Random.Range(0.9f, 1.2f);
            c.bored = Random.Range(1f, 4f);
        }

        void Fly(Creature c, float dt)
        {
            c.flight += dt / c.flightTime;
            float t = c.flight;
            if (t >= 1f) { c.flight = -1f; c.at = c.to; c.Moved(); c.speed = 0f; c.climb = 0f; c.bank = 0f; c.mood = Creature.Mood.Eats; if (!c.herd.tame) c.herd.middle = Vector3.Lerp(c.herd.middle, c.to, 0.5f); return; }
            Vector3 On(float s)
            {
                s = Mathf.Clamp01(s);
                var line = c.to - c.from;
                var side = new Vector3(line.z, 0f, -line.x) * (0.35f * Mathf.Sin(s * Mathf.PI) * (c.GetHashCode() % 2 == 0 ? 1f : -1f));
                return c.from + line * Mathf.SmoothStep(0f, 1f, s) + side + new Vector3(0f, Mathf.Sin(Mathf.Pow(s, 0.8f) * Mathf.PI) * c.kind.high * (0.35f + 0.012f * line.magnitude), 0f);
            }
            var next = On(t + 0.02f) - On(t - 0.02f);
            c.at = On(t);
            if (new Vector2(next.x, next.z).sqrMagnitude > 1e-6f) c.heading = Mathf.MoveTowardsAngle(c.heading, Mathf.Atan2(next.x, next.z) * Mathf.Rad2Deg, 540f * dt);
            c.climb = Mathf.Clamp(-Mathf.Atan2(next.y, new Vector2(next.x, next.z).magnitude) * Mathf.Rad2Deg * 0.6f, -38f, 26f);
            c.speed = c.kind.run;
            c.flapping = t > 0.82f || t < 0.55f ? 1f : 0.45f;
            Settled(c, 0f, 0f);
        }

        /// <summary>Birds that stay up: wide circles, on held wings or with a steady beat.</summary>
        void Circle(Herd h, float dt)
        {
            var k = h.kind;
            h.round = Mathf.Repeat(h.round + k.walk / h.wide * Mathf.Rad2Deg * dt, 360f);
            float ground = h.all[0].Ground(planet.Height, false);
            ground = Mathf.Max(ground, Planet.SeaLevel(h.middle.x, h.middle.z));
            for (int i = 0; i < h.all.Count; i++)
            {
                var c = h.all[i];
                bool soars = k.high > 25f && k.id != "goose";
                float round = h.round + (soars ? i * 137f : 0f), a = round * Mathf.Deg2Rad, wide = h.wide * (soars ? 1f - 0.12f * (i % 3) : 1f), t = c.stance.clock;
                var turn = Quaternion.Euler(0f, round + 90f, 0f);
                var at = h.middle + new Vector3(Mathf.Sin(a) * wide, 0f, Mathf.Cos(a) * wide) + turn * new Vector3(c.place.x, 0f, c.place.z);
                at.y = Mathf.Lerp(c.at.y < ground + 3f ? ground + k.high : c.at.y, ground + k.high + c.place.y + Mathf.Sin(t * 0.4f) * 1.6f, 1f - Mathf.Exp(-dt * 0.8f));
                c.at = at;
                c.heading = round + 90f;
                c.bank = Mathf.Lerp(-24f, -10f, Mathf.InverseLerp(30f, 80f, wide));
                c.climb = 0f;
                c.speed = k.walk;
                // The big ones hold their wings still and beat them now and then.
                c.flapping = soars ? Mathf.Sin(t * 0.55f) > 0.86f ? 1f : 0f : 0.85f;
            }
        }

        // ------------------------------------------------------------ in the sea

        void Swim(Creature c, float dt)
        {
            var (h, k) = (c.herd, c.kind);
            if ((c.bored -= dt) <= 0f || Flat(c.at, c.goal) < 6f)
            {
                c.bored = Random.Range(8f, 20f);
                for (int i = 0; i < 6; i++) { var spot = Random.insideUnitCircle * h.roam; c.goal = h.middle + new Vector3(spot.x, 0f, spot.y); if (Good(k, c.goal, false)) break; }
                // Dolphins stay together.
                if (c != h.all[0] && k.moves == Moves.Leaps) c.goal = h.all[0].goal + new Vector3(Random.Range(-7f, 7f), 0f, Random.Range(-7f, 7f));
            }
            c.wish = k.walk * (h.alarm > 0f ? 1.8f : 1f);
            c.speed = Mathf.MoveTowards(c.speed, c.wish, dt * 2f);
            float goal = Mathf.Atan2(c.goal.x - c.at.x, c.goal.z - c.at.z) * Mathf.Rad2Deg;
            if ((frame + c.GetHashCode()) % 12 == 0 && !Good(k, c.at + c.Ahead * (6f + k.room * 2f), false)) { c.goal = h.middle; c.bored = 6f; }
            float before = c.heading;
            c.heading = Mathf.MoveTowardsAngle(c.heading, goal, dt * 60f / Mathf.Max(1f, k.room * 0.5f));
            c.bank = Mathf.Lerp(c.bank, Mathf.Clamp(Mathf.DeltaAngle(c.heading, before) / Mathf.Max(dt, 0.001f) * 0.3f, -20f, 20f), 1f - Mathf.Exp(-dt * 3f));
            c.at += c.Ahead * (c.speed * dt);
            float sea = Planet.SeaLevel(c.at.x, c.at.z);
            if (k.moves == Moves.Leaps)
            {
                // Out of the water in a bow, every few seconds.
                var (up, slope) = Leap(c.stance.clock, k.room);
                c.at.y = sea + up;
                c.climb = slope;
            }
            else
            {
                // A shark keeps its fin above the water. A whale comes up to breathe.
                bool whale = k.id == "whale";
                float t = c.stance.clock * (whale ? 0.22f : 0.4f), deep = whale ? 1.9f + 2.2f * (0.5f + 0.5f * Mathf.Sin(t)) - 1.4f : 0.36f + 0.12f * Mathf.Sin(t);
                c.at.y = sea - deep * c.size;
                c.climb = whale ? Mathf.Cos(t) * 8f : 0f;
            }
        }

        /// <summary>Metres above the sea, and degrees nose down, at a moment of a dolphin\u2019s swim.</summary>
        public static (float up, float slope) Leap(float clock, float room)
        {
            const float Round = 5.2f, Up = 1.25f;
            float t = Mathf.Repeat(clock, Round), high = 0.9f + room * 0.7f, deep = 0.35f + room * 0.22f;
            if (t < Up) { float s = t / Up; return (-deep + (high + deep) * 4f * s * (1f - s), Mathf.Lerp(-48f, 48f, s)); }
            float rest = (t - Up) / (Round - Up);
            return (-deep - Mathf.Sin(rest * Mathf.PI) * 0.35f, Mathf.Lerp(48f, -48f, Mathf.SmoothStep(0f, 1f, rest)));
        }

        // ------------------------------------------------------------ people

        /// <summary>The player swung at something. Nothing is hurt, but everything near runs.</summary>
        /// <param name="further">Metres that a weapon adds to the arm.</param>
        /// <returns>What it hit, or null.</returns>
        public Kind Struck(Vector3 at, float heading, float further = 0f)
        {
            float a = heading * Mathf.Deg2Rad;
            var ahead = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            foreach (var h in herds)
                foreach (var c in h.all)
                {
                    if (c.Flying || Flat(c.at, at + ahead * (1.1f + further)) > 1.3f + further * 0.5f + c.kind.room * 0.7f || Mathf.Abs(c.at.y - at.y) > 2.5f) continue;
                    foreach (var o in h.all) if (Flat(o.at, at) < 14f) { o.afraid = 4f; if (o.mood == Creature.Mood.Follows) o.mood = Creature.Mood.Watches; }
                    Alarm(h, at, 2.5f);
                    return h.kind;
                }
            return null;
        }

        static bool Friendly(Kind k) => k.temper == Temper.Tame || k.temper == Temper.Calm && k.shy <= 5f && k.moves == Moves.Walks;

        /// <summary>An animal at hand that lets itself be stroked.</summary>
        public Creature Friend(Vector3 player, float heading)
        {
            Creature best = null;
            float least = 1.5f;
            foreach (var h in herds)
            {
                if (h.kind == null || !Friendly(h.kind) || h.alarm > 0f) continue;
                foreach (var c in h.all)
                {
                    float d = Flat(c.at, player) - c.kind.room * 0.8f;
                    if (c.afraid > 0f || Mathf.Abs(c.at.y - player.y) > 1.6f || d >= least) continue;
                    if (Mathf.Abs(Mathf.DeltaAngle(heading, Mathf.Atan2(c.at.x - player.x, c.at.z - player.z) * Mathf.Rad2Deg)) > 80f) continue;
                    best = c;
                    least = d;
                }
            }
            return best;
        }

        public static string Called(Kind k) => char.ToLowerInvariant(k.name[0]) + k.name.Substring(1);

        /// <summary>Strokes it, and says how it likes that.</summary>
        public string Stroke(Creature c)
        {
            c.mood = Creature.Mood.Watches;
            c.bored = 5f;
            if (c.kind.id == "dog" || c.kind.id == "husky") { c.mood = Creature.Mood.Follows; c.bored = 45f; return $"The {Called(c.kind)} wags its tail and comes along"; }
            if (c.kind.id == "cat" || c.kind.id == "blackcat") { c.mood = Creature.Mood.Sits; c.bored = 9f; return "The cat purrs"; }
            return c.kind.id switch
            {
                "horse" => "The horse snorts and leans into your hand", "llama" => "The llama hums", "capybara" => "The capybara does not mind at all", "panda" => "The giant panda goes on chewing",
                "cow" => "The cow licks your glove", "goat" => "The goat tries to eat your sleeve", "dromedary" => "The dromedary looks down at you, not unkindly", "bactrian" => "The camel grunts", "yak" => "The yak is very warm",
                _ => $"The {Called(c.kind)} likes that"
            };
        }
    }
}
