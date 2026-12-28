using System;
using System.Collections;
using System.Threading.Tasks;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The real Earth under a ship: the same continents, mountains and deserts that one walks on there (Planet/Terra.cs), for a world that is
    /// smaller out here. It is read once and kept, beside the game.
    /// </summary>
    public static class HomeWorld
    {
        static Terra terra;
        static Task reading;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget()
        {
#if UNITY_EDITOR
            Close();
#endif
            reading = null; terra = default; Along = null;
        }

        /// <summary>On the main thread, before anybody asks.</summary>
        public static void Wake()
        {
            if (reading != null) return;
            var map = Resources.Load<TextAsset>("Planet/Planet_Map").bytes;
            reading = Task.Run(() => terra = Terra.Of(map));
#if UNITY_EDITOR
            // A built game gives everything back by itself when it ends. Here it goes when nobody can be reading in it any more: before the
            // next game, or before the scripts are loaded anew, and not while pictures are still being painted from it.
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload += Close;
#endif
        }

#if UNITY_EDITOR
        static void Close()
        {
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload -= Close;
            if (reading == null) return;
            try { reading.Wait(); terra.Dispose(); } catch (Exception e) { Debug.LogException(e); }
            reading = null; terra = default;
        }
#endif

        /// <summary>The flats are lower and the mountains steeper than the real ones: the world is so much smaller, and still has to look like itself.</summary>
        const float Lower = 0.30f;

        /// <param name="spacing">Metres on the real Earth between two points.</param>
        public static float Height(Vector3 way, float spacing)
        {
            reading.Wait();
            var s = terra.At(math.normalize((double3)(float3)way), Mathf.Max(spacing, 260f));
            // One can stand on the ice of the sea
            float ice = s.height > 0f ? 1.6f * Mathf.SmoothStep(0f, 1f, (s.snow - 0.6f) / 0.3f) : 0f;
            return s.height > 0f ? s.height * Lower + ice : Mathf.Max(s.height * 0.5f, -70f);
        }

        /// <summary>How much grows there, 0 to 1: nothing on ice, hardly anything in a desert.</summary>
        public static float Green(Vector3 way)
        {
            reading.Wait();
            float3 c = terra.Weather(math.normalize((double3)(float3)way));
            return Mathf.Clamp01(c.x * 1.15f - 0.55f * Mathf.Max(0f, c.y - 0.45f)) * (1f - Mathf.SmoothStep(0f, 1f, (c.z - 0.25f) / 0.35f));
        }

        public static (double latitude, double longitude) Place(Vector3 way) => Terra.Place(math.normalize((double3)(float3)way));
        public static Vector3 Way(double latitude, double longitude) => (Vector3)(float3)Terra.Direction(latitude, longitude);

        /// <summary>Where the Earth has got to on her way round the sun, so that it is day out here where it is day down there. Null for where the chart has her.</summary>
        public static double? Along { get; private set; }

        /// <param name="clock">The Earth's own time in the save, or 0 if it has never been kept.</param>
        public static void Turn(double clock)
        {
            // The sun stands over this longitude, and she is where she has it on that side
            double noon = 180.0 - clock % PlanetSky.DaySeconds / PlanetSky.DaySeconds * 360.0;
            Along = clock > 0.0 ? math.radians(noon + 90.0) : (double?)null;
        }

        /// <summary>"Africa", or "the Sahara" where the land has a name of its own.</summary>
        public static string Named(double latitude, double longitude)
        {
            string name = WorldPlaces.Region(latitude, longitude) ?? WorldPlaces.Continent(latitude, longitude);
            return name.StartsWith("The ") ? "the " + name.Substring(4) : name;
        }
    }

    /// <summary>Where on Earth their ship stands, if somebody has set her down anywhere but on the square and by the station.</summary>
    [Serializable]
    public class Moorage
    {
        public bool set;
        public double latitude, longitude;
        /// <summary>Degrees from north that she looks.</summary>
        public float yaw;
    }

    public partial class SpaceDirector
    {
        /// <summary>From where on Earth they have taken off. Null for a jump in from elsewhere.</summary>
        public static (double latitude, double longitude)? Rose;

        /// <summary>The two places on Earth with a name on the chart. Whoever comes down near one is offered it.</summary>
        (string name, string offer, Vector3 way, bool south)[] Known_ => known_ ??= new[]
        {
            ("New London", "Land in New London", HomeWorld.Way(Escape.LondonLatitude, Escape.LondonLongitude), false),
            ("The research station", "Land at the research station", HomeWorld.Way(Terra.HomeLatitude, Terra.HomeLongitude), true)
        };
        (string, string, Vector3, bool)[] known_;

        /// <summary>The road past the churchyard outside New London, some way short of its gate.</summary>
        static Vector3 BeforeTheYard
        {
            get
            {
                var (latitude, longitude) = Sights.Get(Churchyard.Id).Place(Churchyard.Gate.x, -64f);
                return HomeWorld.Way(latitude, longitude);
            }
        }

        double Off_(Heavens.Body earth, Vector3 way) => math.length(Ground(earth, way) - here);

        /// <summary>Over the Earth: what one can do with E, or false if this is not the Earth.</summary>
        bool OverHome(Heavens.Body near, float room, ref string offer, ref Action does)
        {
            if (near == null || !near.pictured) return false;
            if (ToAdNostra && Off_(near, BeforeThem) < 620.0)
            {
                offer = ToDaniel ? "Land by the farmhouse  \u00b7  Daniel Brown" : "Land by Ad-Nostra  \u00b7  MC Irie";
                does = () => StartCoroutine(Comes_down(near, BeforeThem));
                return true;
            }
            if (WithJosiah && Off_(near, BeforeTheYard) < 620.0)
            {
                offer = "Land outside New London  \u00b7  Josiah Williams II";
                does = () => StartCoroutine(Comes_down(near, BeforeTheYard));
                return true;
            }
            foreach (var k in Known_)
                if (Off_(near, k.way) < 620.0)
                {
                    offer = k.south && ToJames ? "Land at the research station  \u00b7  James Brown" : k.offer;
                    does = () => StartCoroutine(Land(k.south));
                    return true;
                }
            if (save.station.OrionWaits && Off_(near, BeforeHisHouse) < 620.0)
            {
                offer = "Land by Orion Mascar\u2019s house";
                does = () => StartCoroutine(Comes_down(near, BeforeHisHouse));
                return true;
            }
            if (room > 190f) return true;
            if (Time.time > searched) { searched = Time.time + 0.25f; spot = Spot(near); }
            if (spot is Vector3 on)
            {
                var (latitude, longitude) = HomeWorld.Place(on);
                offer = $"Land in {HomeWorld.Named(latitude, longitude)}";
                does = () => StartCoroutine(Comes_down(near, on));
            }
            else ui.Mode(near.relief.Drowned((Vector3)(float3)math.normalize(here - near.at)) ? "NOTHING BUT WATER" : "TOO STEEP TO LAND");
            return true;
        }

        /// <summary>The names of those two, while one is over the Earth.</summary>
        void HomeMarks(Action<double3, float, string, Color> mark)
        {
            if (heavens.Within == null || !heavens.Within.pictured) return;
            if (save.station.OrionWaits && Vector3.Dot(BeforeHisHouse, (Vector3)(float3)math.normalize(here - heavens.Within.at)) > 0.55f) mark(Ground(heavens.Within, BeforeHisHouse), 0f, "Orion Mascar\u2019s house", Vengeful);
            if (ToAdNostra && Vector3.Dot(BeforeThem, (Vector3)(float3)math.normalize(here - heavens.Within.at)) > 0.55f) mark(Ground(heavens.Within, BeforeThem), 0f, Affair_, Gold);
            foreach (var k in Known_)
            {
                // Not through the middle of the Earth
                if (Vector3.Dot(k.way, (Vector3)(float3)math.normalize(here - heavens.Within.at)) < 0.55f) continue;
                mark(Ground(heavens.Within, k.way), 0f, k.south && ToJames ? "James Brown" : !k.south && WithJosiah ? "Josiah Williams II" : k.name, k.south && ToJames || !k.south && WithJosiah ? Gold : new Color(0.80f, 0.86f, 0.95f));
            }
        }

#if UNITY_EDITOR
        /// <summary>Tools > Nostravector > Land on the Earth: high over a place, by day.</summary>
        void Rehearses_home(string where)
        {
            if (where == "up") { space.docked = false; space.ground = new Grounded(); Arrive(false); return; }
            var (latitude, longitude) = where switch { "alps" => (46.4, 8.6), "london" => (51.9, -0.4), "ice" => (-76.5, 163.0), "rockies" => (44.0, -110.0), _ => (-2.6, 35.6) };
            save.works.clock = PlanetSky.DaySeconds * (1.0 + (180.0 - longitude - 25.0) / 360.0);
            HomeWorld.Turn(save.works.clock);
            space.docked = false; space.ground = new Grounded();
            Arrive(false);
            var earth = InSol("earth");
            var way = HomeWorld.Way(latitude, longitude);
            var ahead = Vector3.ProjectOnPlane(Vector3.up, way).normalized;
            here = earth.at + (double3)(float3)(way - ahead * 0.22f).normalized * (earth.radius * 1.20);
            heading = Quaternion.LookRotation((Vector3)(float3)math.normalize(Ground(earth, way) - here), way);
            speed = Ship.speed * 0.7f; push = 0.6f;
            Settle();
        }
#endif

        /// <summary>Down as on every other world. Where she stands there is the real Earth, so that is where they step out.</summary>
        IEnumerator Comes_down(Heavens.Body earth, Vector3 way)
        {
            yield return Touch(earth, way, true);
            var (latitude, longitude) = HomeWorld.Place(way);
            space.ground = new Grounded();
            space.berth = new Moorage { set = true, latitude = latitude, longitude = longitude, yaw = Yaw(way, shipTurn) };
            space.landed = true;
            space.docked = false;
            doing = Doing.Leaves;
            save.place = new Place { scene = "Antarctica", roaming = true, latitude = latitude, longitude = longitude, heading = space.berth.yaw };
#if UNITY_EDITOR
            // Somebody who only looks at it steps out in a game that is not theirs either
            if (!real)
            {
                FrontierDirector.Visiting = visiting ? save : null;
                UnityEditor.SessionState.SetInt("Nostravector.Trial", 7);
                UnityEditor.SessionState.SetString("Nostravector.TrialAt", JsonUtility.ToJson(space.berth));
            }
#endif
            yield return To("Antarctica");
        }
    }
}
