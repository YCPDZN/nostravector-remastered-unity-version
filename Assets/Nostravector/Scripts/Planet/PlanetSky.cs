using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>
    /// The sun, the sky and the sea. It is the southern winter: the sun stands over the northern tropic, so Antarctica lies in the
    /// polar night, dawn comes on the way north, and the Arctic has no night at all. A day lasts forty minutes, and only goes by while
    /// somebody plays: the world has a time of its own. Real time is for the Nostraphone.
    /// </summary>
    public class PlanetSky : MonoBehaviour
    {
        public const double DaySeconds = 2400.0;
        const double Tilt = 23.4, Morning = 8.0;

        static readonly int DayId = Shader.PropertyToID("_NVDay"), ZenithId = Shader.PropertyToID("_NVZenith"), HorizonId = Shader.PropertyToID("_NVHorizon"), SunwardId = Shader.PropertyToID("_NVSunward"),
            SeaId = Shader.PropertyToID("_NVSeaAt"), MoonId = Shader.PropertyToID("_NVMoon");

        /// <summary>0 at night, 1 by day.</summary>
        public float Day { get; private set; }
        /// <summary>Degrees Celsius, for the display.</summary>
        public float Warmth { get; private set; }

        /// <summary>The world's own time in seconds, from some midnight on. Kept in the save as Works.clock.</summary>
        public static double Seconds;
        /// <summary>0 for the usual weather, 1 when a super blizzard hides everything.</summary>
        public float Blizzard;
        /// <summary>0 for a clear sky, 1 when it rains and everything is grey.</summary>
        public float Rain;

        Planet planet;
        Light sun;
        Atmosphere air;
        Vector3 towardMoon;
        Vector2 travelled;
        Transform sea;
        float mist = 1f;

        public static PlanetSky Begin(Planet planet, Light moon, Atmosphere air)
        {
            var sky = planet.gameObject.AddComponent<PlanetSky>();
            sky.planet = planet;
            sky.sun = moon;
            sky.air = air;
            sky.towardMoon = -moon.transform.forward;
            RenderSettings.skybox = Resources.Load<Material>("Planet/WorldSky");
            sky.sea = Disc();
            planet.Moved += move =>
            {
                var shift = move(Vector3.zero);
                sky.travelled -= new Vector2(shift.x, shift.z);
            };
            return sky;
        }

        /// <summary>Where the sun stands, in the planet's own axes.</summary>
        static double3 Sun()
        {
            double hour = Seconds % DaySeconds / DaySeconds * 360.0;
            return Terra.Direction(Tilt, 180.0 - hour);
        }

        /// <summary>
        /// The time a world goes on at. One from before it had a clock of its own went by the real one; its sun stays where it stood.
        /// A new one begins in the morning.
        /// </summary>
        public static double Begun(Works works, bool old) =>
            works.clock > 0.0 ? works.clock : old ? (DateTime.UtcNow.Ticks / (double)TimeSpan.TicksPerSecond + works.slept) % DaySeconds + DaySeconds : DaySeconds + Until(Terra.HomeLongitude, Morning, 0.0);

        /// <summary>The hour by the sun at a longitude, 0 to 24.</summary>
        public static double Hour(double longitude) => Wrap(Seconds % DaySeconds / DaySeconds * 24.0 + longitude / 15.0);

        /// <summary>Goes on to the next morning at a longitude. A few hours are slept at the very least.</summary>
        public static void SleepOver(double longitude)
        {
            double wait = Until(longitude, Morning, Hour(longitude) - longitude / 15.0);
            Seconds += wait < DaySeconds / 8.0 ? wait + DaySeconds : wait;
        }

        /// <summary>So many hours of the world's own time go by at once.</summary>
        public static void Pass(double hours) => Seconds += hours / 24.0 * DaySeconds;

        /// <summary>Hours of the world's own time since then.</summary>
        public static double HoursSince(double then) => (Seconds - then) / DaySeconds * 24.0;

        /// <param name="now">The hour at longitude 0.</param>
        /// <returns>Seconds until it is that hour at the longitude.</returns>
        static double Until(double longitude, double hour, double now) => Wrap(hour - longitude / 15.0 - now) / 24.0 * DaySeconds;

        static double Wrap(double hour) => (hour % 24.0 + 24.0) % 24.0;

        /// <summary>For a scene that needs its own light: what Seconds has to be for the sun to stand so many degrees over a place, or as near to that as it comes.</summary>
        public static double SecondsFor(double3 d, double degrees, bool morning)
        {
            double keep = Seconds, best = keep, least = double.MaxValue;
            for (double s = 0.0; s < DaySeconds; s += 6.0)
            {
                Seconds = keep + s;
                double now = SunOver(d);
                Seconds += 6.0;
                double off = math.abs(now - degrees) + (SunOver(d) > now == morning ? 0.0 : 25.0);
                if (off < least) { least = off; best = keep + s; }
            }
            Seconds = keep;
            return best;
        }

        /// <summary>How high the sun stands over a place, in degrees.</summary>
        public static double SunOver(double3 d) => math.degrees(math.asin(math.clamp(math.dot(d, Sun()), -1.0, 1.0)));

        public void Tick(Vector3 player, Soil soil)
        {
            Seconds += Time.deltaTime;
            var d = planet.DirectionAt(player);
            var toward = planet.SceneDirection(Sun()).normalized;
            float height = toward.y, latitude = Mathf.Abs((float)Terra.Place(d).latitude), degrees = Mathf.Asin(height) * Mathf.Rad2Deg;
            Day = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-9f, 6f, degrees));
            float dusk = Mathf.Clamp01(1f - Mathf.Abs(degrees - 1f) / 11f);

            // One light does both jobs. It changes hands while the sun is just under the horizon and neither shines.
            bool day = degrees > -3.5f;
            sun.transform.rotation = Quaternion.LookRotation(day ? -new Vector3(toward.x, Mathf.Max(toward.y, 0.03f), toward.z) : -towardMoon);
            sun.color = day ? Color.Lerp(new Color(1f, 0.46f, 0.20f), new Color(1f, 0.955f, 0.88f), Mathf.InverseLerp(-1f, 20f, degrees)) : new Color(0.62f, 0.76f, 1f);
            sun.intensity = day ? 1.45f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-3f, 9f, degrees)) : 1.05f * Mathf.InverseLerp(-3.5f, -9f, degrees);
            float moon = 0.62f * Mathf.InverseLerp(-3.5f, -9f, degrees);

            Color Mix(Color night, Color noon, Color low) => Color.Lerp(Color.Lerp(night, noon, Day), low, dusk * 0.55f);
            var zenith = Mix(new Color(0.006f, 0.011f, 0.026f), new Color(0.085f, 0.235f, 0.62f), new Color(0.05f, 0.095f, 0.25f));
            var horizon = Mix(new Color(0.036f, 0.058f, 0.098f), new Color(0.50f, 0.66f, 0.88f), new Color(0.44f, 0.27f, 0.23f));
            if (soil.dry > 0.5f) horizon = Color.Lerp(horizon, horizon * new Color(1.10f, 0.98f, 0.80f), Mathf.InverseLerp(0.5f, 0.8f, soil.dry));
            Surround(Mix(new Color(0.31f, 0.38f, 0.53f), new Color(0.55f, 0.68f, 0.90f), new Color(0.56f, 0.50f, 0.62f)),
                Mix(new Color(0.25f, 0.30f, 0.40f), new Color(0.52f, 0.56f, 0.62f), new Color(0.60f, 0.45f, 0.40f)),
                Mix(Color.Lerp(new Color(0.13f, 0.14f, 0.17f), new Color(0.24f, 0.29f, 0.38f), soil.snow), Color.Lerp(new Color(0.20f, 0.18f, 0.13f), new Color(0.55f, 0.60f, 0.68f), soil.snow), new Color(0.32f, 0.26f, 0.24f)));

            // Snow in the air shortens the view; wet lowlands are hazier than deserts.
            mist = Mathf.MoveTowards(mist, soil.snow > 0.5f && Day < 0.5f ? 1f : 0f, Time.deltaTime * 0.1f);
            float ground = player.y;
            if (Rain > 0f)
            {
                var grey = Color.Lerp(new Color(0.020f, 0.026f, 0.036f), new Color(0.40f, 0.45f, 0.51f), Day);
                horizon = Color.Lerp(horizon, grey, 0.75f * Rain);
                zenith = Color.Lerp(zenith, grey * 0.8f, 0.8f * Rain);
                sun.intensity *= 1f - 0.62f * Rain;
                moon *= 1f - 0.8f * Rain;
            }
            if (Blizzard > 0f)
            {
                var white = Color.Lerp(new Color(0.105f, 0.130f, 0.170f), new Color(0.62f, 0.68f, 0.76f), Day);
                horizon = Color.Lerp(horizon, white, Blizzard);
                zenith = Color.Lerp(zenith, white * 0.9f, Blizzard);
                sun.intensity *= 1f - 0.75f * Blizzard;
                moon *= 1f - Blizzard;
            }
            air.towardStar = day ? toward : towardMoon;
            air.density = Mathf.Lerp(Mathf.Lerp(0.00019f, 0.00010f, soil.dry), 0.00042f, mist);
            air.seaLevel = ground - 6f;
            air.heightFalloff = 0.0016f;
            // In the whiteout a hand's breadth is a long way: at most some thirty metres.
            if (Blizzard > 0f) air.density = Mathf.Lerp(air.density, 0.055f, Blizzard * Blizzard);
            air.clearDistance = Mathf.Lerp(30f, 3.5f, Blizzard);
            air.mist = horizon;
            if (Blizzard > 0f) air.mistTowardStar = horizon;
            else air.mistTowardStar = day ? Color.Lerp(horizon * 1.25f, new Color(1.25f, 0.62f, 0.32f), dusk * 0.8f) : horizon * 1.5f;

            Shader.SetGlobalVector(DayId, new Vector4(Day, height, Mathf.InverseLerp(48f, 64f, latitude) * (1f - Day), Mathf.Lerp(Mathf.Lerp(0.30f, 0.85f, soil.green) * (1f - soil.dry * 0.6f), 1f, Rain)));
            Shader.SetGlobalVector(ZenithId, zenith);
            Shader.SetGlobalVector(HorizonId, horizon);
            Shader.SetGlobalVector(SunwardId, air.mistTowardStar);
            Shader.SetGlobalVector(MoonId, new Vector4(towardMoon.x, towardMoon.y, towardMoon.z, moon));
            Shader.SetGlobalVector(SeaId, new Vector4(travelled.x, 0f, travelled.y, (float)Terra.Radius));

            Warmth = Mathf.Lerp(31f, -38f, Mathf.Pow(Mathf.InverseLerp(8f, 84f, latitude + (d.y < 0 ? 8f : -4f)), 1.15f)) - Mathf.Max(soil.height, 0f) * 0.035f + (Day - 0.5f) * (6f + 12f * soil.dry);
        }

        /// <summary>Light from all around: sky above, horizon at the sides, ground below. Set as a probe, because the scene's own colours are only read now and then.</summary>
        static void Surround(Color above, Color sides, Color below)
        {
            var probe = new SphericalHarmonicsL2();
            above = above.linear; sides = sides.linear; below = below.linear;
            probe.AddAmbientLight(sides);
            probe.AddDirectionalLight(Vector3.up, above - sides, 1f);
            probe.AddDirectionalLight(Vector3.down, below - sides, 1f);
            RenderSettings.ambientMode = AmbientMode.Custom;
            RenderSettings.ambientProbe = probe;
        }

        /// <summary>A flat fan out to the horizon and beyond. The shader bends it.</summary>
        static Transform Disc()
        {
            const int Rings = 72, Spokes = 96;
            var points = new Vector3[Rings * Spokes + 1];
            var triangles = new int[(Rings - 1) * Spokes * 6 + Spokes * 3];
            for (int r = 0; r < Rings; r++)
                for (int s = 0; s < Spokes; s++)
                {
                    float a = s * Mathf.PI * 2f / Spokes, far = 2.2f * Mathf.Pow(1.155f, r);
                    points[1 + r * Spokes + s] = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * far;
                }
            int t = 0;
            for (int s = 0; s < Spokes; s++) { triangles[t++] = 0; triangles[t++] = 1 + (s + 1) % Spokes; triangles[t++] = 1 + s; }
            for (int r = 0; r < Rings - 1; r++)
                for (int s = 0; s < Spokes; s++)
                {
                    int a = 1 + r * Spokes + s, b = 1 + r * Spokes + (s + 1) % Spokes, c = a + Spokes, e = b + Spokes;
                    triangles[t++] = a; triangles[t++] = b; triangles[t++] = e; triangles[t++] = a; triangles[t++] = e; triangles[t++] = c;
                }
            var mesh = new Mesh { name = "Sea", vertices = points, triangles = triangles, bounds = new Bounds(Vector3.zero, Vector3.one * 200000f) };
            var disc = new GameObject("Sea", typeof(MeshFilter), typeof(MeshRenderer));
            disc.GetComponent<MeshFilter>().sharedMesh = mesh;
            var view = disc.GetComponent<MeshRenderer>();
            view.sharedMaterial = Resources.Load<Material>("Planet/Sea");
            view.shadowCastingMode = ShadowCastingMode.Off;
            view.receiveShadows = false;
            return disc.transform;
        }
    }
}
