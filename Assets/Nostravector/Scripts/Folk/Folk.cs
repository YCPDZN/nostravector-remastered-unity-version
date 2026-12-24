using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The people of the Earth who are nobody\u2019s residents: townspeople in the cities and at the wonders, and travellers who walk the
    /// country between them alone or in small companies. They are chosen by place and day; a ResidentCrowd gives them their bodies.
    /// </summary>
    public class Folk
    {
        /// <summary>Patches of about 240 metres; about one in four has a company of travellers.</summary>
        const int Level = 10;
        const float Within = 150f, OfTravellers = 0.26f, FromStation = 420f;
        /// <summary>Seconds until a company walks on.</summary>
        const double Rest = 26.0;

        class Company { public Tile tile; public List<Stranger> who; public double3[] way; }

        public readonly ResidentCrowd crowd;
        public readonly FolkSpeech speech;
        readonly Planet planet;
        readonly Settlement town;
        readonly SpeciesCatalog catalog;
        readonly Dictionary<Tile, Company> companies = new Dictionary<Tile, Company>();
        readonly Dictionary<string, Stranger> known = new Dictionary<string, Stranger>();
        readonly List<(Resident, Vector2, float)> here = new List<(Resident, Vector2, float)>();
        Vector3 player;
        /// <summary>Everybody stays indoors.</summary>
        public bool indoors;
        /// <summary>Who does not belong to a place any more, because they joined the player's guild.</summary>
        public Func<string, bool> Taken = _ => false;
        /// <summary>Those of them who have a place of their own instead: the player's tenants at the player's house, and a landlord at their corner.</summary>
        public Func<IEnumerable<(Stranger who, Vector2 centre, float roam)>> Settled = () => Enumerable.Empty<(Stranger, Vector2, float)>();
        /// <summary>Which of the named townspeople are somewhere else at this point of the story.</summary>
        public Func<Local, bool> Absent = _ => false;

        public Folk(Planet planet, Settlement town, SpeciesCatalog catalog, ResidentCrowd residents, Func<float, float, float> height)
        {
            this.planet = planet; this.town = town; this.catalog = catalog;
            speech = new FolkSpeech(Resources.Load<TextAsset>("ResidentLines").text, Resources.Load<TextAsset>("FolkLines").text);
            crowd = new GameObject("Folk").AddComponent<ResidentCrowd>();
            crowd.Present = Present;
            crowd.Solid = p => town.Around(p);
            crowd.Open = p => !town.Sights.Holds(p + new Vector3(0f, 0.5f, 0f), 0.5f) && height(p.x, p.z) - Planet.SeaLevel(p.x, p.z) > 0.2f;
            crowd.Others = residents;
            crowd.scattered = true;
            crowd.digs = false;
            crowd.lost = 80f;
            crowd.Begin(catalog, height, speech, PhoneGraphics.Sparing ? 3 : Mobile.On || QualitySettings.GetQualityLevel() == 0 ? 6 : 10);
        }

        /// <summary>For tests, without a scene.</summary>
        public Folk(Planet planet, Settlement town, FolkSpeech speech) { this.planet = planet; this.town = town; this.speech = speech; }

        public void Shift(Func<Vector3, Vector3> move) { player = move(player); crowd.Shift(move, 900f); }

        public void Tick(Vector3 player, float dt)
        {
            this.player = player;
            crowd.PlayerInScene = new Vector2(player.x, player.z);
            crowd.Tick(dt, DateTime.UtcNow);
        }

        // ------------------------------------------------------------ who is about

        Stranger Person(string id, Species species, bool onTheRoad, int turn) =>
            known.TryGetValue(id, out var s) ? s : known[id] = Stranger.Made(id, species, onTheRoad, speech.Words, catalog, turn);

        /// <summary>All who could be met near the player, and where they stay.</summary>
        public List<(Resident who, Vector2 centre, float roam)> Present(DateTime now)
        {
            var all = About(player, now);
            all.RemoveAll(h => Taken(h.who.id));
            if (!indoors) foreach (var (who, centre, roam) in Settled()) if ((centre - new Vector2(player.x, player.z)).magnitude < Within) all.Add((who, centre, roam));
            return all;
        }

        public List<(Resident who, Vector2 centre, float roam)> About(Vector3 player, DateTime now)
        {
            here.Clear();
            if (indoors) return here;
            int day = (int)(now.Ticks / TimeSpan.TicksPerDay);
            var at = town.Sights.At(player, 40f);
            if (at != null && at.mason != null)
            {
                speech.place = Middle(at.sight.name);
                speech.where = "at." + at.sight.id;
                Townspeople(at, player, day);
                return here;
            }
            var (latitude, longitude) = planet.PlaceOf(player);
            string region = WorldPlaces.Region(latitude, longitude), continent = WorldPlaces.Continent(latitude, longitude);
            speech.place = Middle(region ?? continent);
            speech.where = region != null && speech.Words("land." + region) != null ? "land." + region : continent == Residents.Antarctica ? "land.Antarctica" : "land.any";
            Travellers(player, now, day);
            return here;
        }

        /// <summary>"The Gobi" in the middle of a sentence.</summary>
        static string Middle(string name) => name.StartsWith("The ") ? "the " + name.Substring(4) : name;

        void Townspeople(SightView v, Vector3 player, int day)
        {
            if (v.sight.id == AdNostra.Id)
                foreach (var l in Local.AdNostra)
                {
                    if (Absent(l)) continue;
                    var stands = AdNostra.Scene(v, l.at.x, 0f, l.at.y);
                    if (new Vector2(stands.x - player.x, stands.z - player.z).magnitude > Within) continue;
                    if (!known.TryGetValue("local." + l.name, out var who)) known["local." + l.name] = who = l.Person(catalog);
                    here.Add((who, new Vector2(stands.x, stands.z), l.roam));
                }
            var haunts = v.mason.haunts;
            int turn = (int)(Residents.Hash(v.sight.id + day) * Stranger.Peoples.Length), number = 0;
            // Of every people a man and a woman take turns, or a town could be full of Grek women on one day and have none on the next.
            var turns = new int[Enum.GetValues(typeof(Species)).Length];
            for (int i = 0; i < turns.Length; i++) turns[i] = Residents.Hash($"{day}.{i}.{v.sight.id}") < 0.5f ? 0 : 1;
            for (int i = 0; i < haunts.Count; i++)
            {
                var (spot, roam) = haunts[i];
                int count = roam < 2.5f ? 1 : roam < 6f ? 2 : 3;
                var scene = v.Scene(new Vector3(spot.x, 0f, spot.y));
                float dx = scene.x - player.x, dz = scene.z - player.z;
                bool near = dx * dx + dz * dz < Within * Within;
                for (int k = 0; k < count; k++)
                {
                    // They take turns through the ten, so every town has its share of each.
                    var species = Stranger.Peoples[(turn + number++) % Stranger.Peoples.Length];
                    int sex = turns[(int)species]++;
                    if (near) here.Add((Person($"{v.sight.id}.{day}.{i}.{k}", species, false, sex), new Vector2(scene.x, scene.z), Mathf.Clamp(roam, 2.5f, 14f)));
                }
            }
        }

        void Travellers(Vector3 player, DateTime now, int day)
        {
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                {
                    var tile = Tile.Holding(planet.DirectionAt(player + new Vector3(x * 170f, 0f, z * 170f)), Level);
                    if (!companies.TryGetValue(tile, out var c)) companies[tile] = c = Gather(tile, day);
                    if (c.who == null) continue;
                    // They walk to the end of their way and back again.
                    int stops = c.way.Length, step = (int)(now.Ticks / (TimeSpan.TicksPerSecond * Rest) % (2 * stops - 2));
                    var stand = planet.SceneOf(c.way[step < stops ? step : 2 * stops - 2 - step] * (Terra.Radius + Terra.HomeLevel));
                    if (new Vector2(stand.x - player.x, stand.z - player.z).magnitude > Within) continue;
                    foreach (var who in c.who) if (!here.Exists(h => h.Item1 == who)) here.Add((who, new Vector2(stand.x, stand.z), 6.5f));
                }
            if (companies.Count > 400) companies.Clear();
        }

        /// <summary>The company of a patch, with the way they take over it. Most patches have none.</summary>
        Company Gather(Tile tile, int day)
        {
            var c = new Company { tile = tile };
            var luck = new System.Random(unchecked((int)tile.Seed ^ day * 15485863));
            if (luck.NextDouble() > OfTravellers) return c;
            double3 d = tile.Direction(0.25 + 0.5 * luck.NextDouble(), 0.25 + 0.5 * luck.NextDouble()), home = Terra.Direction(Terra.HomeLatitude, Terra.HomeLongitude);
            if (Planet.Between(d, home) < FromStation) return c;
            var way = new List<double3>();
            double heading = luck.NextDouble() * math.PI_DBL * 2.0;
            float before = 0f;
            for (int i = 0; i < 9; i++)
            {
                float up = planet.Terra.At(d, 1f).height;
                // Dry feet, no cliffs, and not through a town.
                if (up < 0.6f || Sights.Covers(d) || i > 0 && Mathf.Abs(up - before) > 13f) break;
                way.Add(d);
                before = up;
                heading += (luck.NextDouble() - 0.5) * 0.9;
                var north = Planet.North(d);
                d = math.normalize(d + (north * math.cos(heading) + math.cross(d, north) * math.sin(heading)) * (24.0 / Terra.Radius));
            }
            if (way.Count < 2) return c;
            c.way = way.ToArray();
            c.who = new List<Stranger>();
            int count = 1 + luck.Next(3), turn = luck.Next(Stranger.Peoples.Length);
            for (int i = 0; i < count; i++) c.who.Add(Stranger.Made($"road.{tile.face}.{tile.x}.{tile.y}.{day}.{i}", Stranger.Peoples[(turn + i) % Stranger.Peoples.Length], true, speech.Words, catalog));
            return c;
        }

        // ------------------------------------------------------------ talking

        /// <summary>Somewhere the player has not been yet, for whoever asks where to go.</summary>
        public string Advice(ResidentAgent a, List<string> seen, System.Random luck)
        {
            var left = Sights.All.Where(s => !seen.Contains(FrontierDirector.Been + s.id)).ToList();
            if (left.Count == 0) return speech.Say("gone", a.who, a.mind);
            var s = left[luck.Next(left.Count)];
            return $"{speech.Of("go", Middle(s.name), a.who, a.mind)} {s.note}";
        }
    }
}
