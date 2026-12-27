using System;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Another world, or the hall of a station, for everything that was made for the ground of the Earth: companions, buildings and rovers
    /// ask it the same questions and get the answers of the place they are in. The scene is laid out by SpaceDirector, which tells it how.
    /// </summary>
    public class FarWorld : Planet
    {
        /// <summary>Null in a hall.</summary>
        [NonSerialized] public WorldRelief relief;
        public float radius;
        /// <summary>The floor of a hall.</summary>
        public Func<float, float, float> floor;
        /// <summary>Nobody goes into that sea. It burns.</summary>
        public bool burns;
        /// <summary>The spot where the ship stands, and one beside it for so many metres along its side.</summary>
        public Func<float, Vector3> berth;
        /// <summary>Why nobody builds in a place without ground.</summary>
        public string closed = "Nobody builds in a station. Land on a world first";
        /// <summary>Why a spot has to stay free.</summary>
        public Func<Vector3, string> kept;

        /// <summary>From the middle of the world to the middle of the scene, and how the scene is turned against the world.</summary>
        double3 from = new double3(0.0, 1.0, 0.0);
        Quaternion turn = Quaternion.identity, back = Quaternion.identity;
        double far = 1.0;
        const double Hall = 1000.0;

        void Awake() { AtHome = false; Ready = true; }
        protected override void OnDestroy() { }

        public void Lay(double3 from, Quaternion turn)
        {
            this.from = from; this.turn = turn;
            back = Quaternion.Inverse(turn);
            far = math.length(from);
        }

        /// <summary>After that: everything in the scene moves along.</summary>
        public void Shift(Func<Vector3, Vector3> move) => Shifted(move);

        double3 Ball(Vector3 p) => from + (double3)(float3)(back * p);

        public override double Size => relief != null ? radius : Terra.Radius;
        public override float Wide => relief != null ? Mathf.Clamp(radius * 0.45f, 40f, 170f) : 60f;
        public override float Apart(Vector3 a, Vector3 b) => (a - b).magnitude;
        public override string Closed => relief != null ? null : closed;
        public override string Taken(Vector3 at) => kept?.Invoke(at);

        public override double3 DirectionAt(Vector3 p) { if (relief != null) return math.normalize(Ball(p)); var (a, b) = PlaceOf(p); return Terra.Direction(a, b); }
        public override (double latitude, double longitude) PlaceOf(Vector3 p) => relief != null ? Terra.Place(math.normalize(Ball(p))) : (p.z / Hall, p.x / Hall);
        public override Vector3 SceneOf(double3 ball) => turn * (Vector3)(float3)(ball - from);
        public override Vector3 At(double latitude, double longitude, float height) =>
            relief != null ? SceneOf(Terra.Direction(latitude, longitude) * (double)(radius + height)) : new Vector3((float)(longitude * Hall), height, (float)(latitude * Hall));
        public override float GroundAt(double latitude, double longitude) =>
            relief != null ? relief.Height((Vector3)(float3)Terra.Direction(latitude, longitude)) : floor((float)(longitude * Hall), (float)(latitude * Hall));
        public override Vector3 Stand(double latitude, double longitude) => At(latitude, longitude, GroundAt(latitude, longitude));
        public override float Lift(Vector3 p) => relief != null ? (float)(math.length(Ball(p)) - radius) : p.y;
        public override (double latitude, double longitude) HomePlace(float x, float z) => PlaceOf(berth(x));

        public override float NorthIn(Vector3 p)
        {
            if (relief == null) return 0f;
            var way = turn * (Vector3)(float3)North(DirectionAt(p));
            return Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
        }

        public override Quaternion Upright(double latitude, double longitude, float degrees)
        {
            if (relief == null) return Quaternion.Euler(0f, degrees, 0f);
            var up = Terra.Direction(latitude, longitude);
            Vector3 way = (Vector3)(float3)up, north = (Vector3)(float3)North(up);
            return turn * Quaternion.LookRotation(Quaternion.AngleAxis(degrees, way) * north, way);
        }

        /// <summary>Straight down through that spot of the scene, onto a ball of that size.</summary>
        float Down(float x, float z, double size) => (float)(Math.Sqrt(Math.Max(size * size - x * (double)x - z * (double)z, 0.0)) - far);

        public override float Height(float x, float z)
        {
            if (relief == null) return floor(x, z);
            // The ground is round, so what lies under a spot depends on how high it lies there
            float h = relief.Height((Vector3)(float3)math.normalize(Ball(new Vector3(x, 0f, z))));
            float y = Down(x, z, radius + (double)h);
            if (x * x + z * z > 9f) { h = relief.Height((Vector3)(float3)math.normalize(Ball(new Vector3(x, y, z)))); y = Down(x, z, radius + (double)h); }
            return burns ? Mathf.Max(y, Down(x, z, radius) - 0.5f) : y;
        }

        public override float Sea(float x, float z) => relief != null && relief.wet && !burns ? Down(x, z, radius) : -100000f;

        public override Soil SoilAt(Vector3 p) => new Soil { height = relief != null ? Lift(p) : 0f, snow = relief != null && relief.sort == "frozen" ? 1f : 0f, green = relief != null && relief.sort == "lush" ? 1f : 0f };
    }
}
