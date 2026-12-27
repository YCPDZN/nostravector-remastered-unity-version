using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>
    /// Shows the part of the planet that can be seen from where the player stands: small squares underfoot, bigger ones further out,
    /// nothing beyond the horizon. The scene is a flat window on the ball, laid against it at an anchor. Around the station the anchor
    /// stays put, so everything there keeps its place; further out it follows the player, so numbers never grow large enough to shake.
    /// </summary>
    public class Planet : MonoBehaviour
    {
        /// <summary>Everything within this many metres of the station lives in the station's own frame.</summary>
        public const float HomeReach = 900f;
        const double Travel = 420.0;
        const int Busy = 10;

        class Piece
        {
            public Tile tile;
            public double3 middle;
            public GameObject shown;
            public Mesh mesh;
            public bool ready, wanted;
            public float used, low, high;
            public GroundJob job;
            public JobHandle handle;
        }

        public Terra Terra { get; private set; }
        /// <summary>The planet's axes as the scene sees them.</summary>
        public Quaternion Turned { get; private set; }
        /// <summary>Raised after the scene was laid against another place. Scene positions change by the given function.</summary>
        public event Action<Func<Vector3, Vector3>> Moved;
        /// <summary>Raised just before the land is thrown away. Whoever has a job that still reads it must complete it now.</summary>
        public event Action Closing;
        public bool AtHome { get; protected set; } = true;
        /// <summary>False while the ground around the player is still being made.</summary>
        public bool Ready { get; protected set; }
        public int Shown { get; private set; }
        public Material Ground { get; private set; }

        double3 up, east, north, home, homeEast, homeNorth;
        readonly Dictionary<Tile, Piece> pieces = new Dictionary<Tile, Piece>();
        readonly List<Piece> working = new List<Piece>(), waiting = new List<Piece>(), stale = new List<Piece>();
        readonly Stack<(GameObject, Mesh)> spare = new Stack<(GameObject, Mesh)>();
        ushort[] triangles;
        NativeArray<float> answer;
        int finest;
        double detail;
        double3 eye;
        double sight;
        float clock, since;
        /// <summary>For tests: what is still being made.</summary>
        public string Missing => $"{waiting.Count} waiting, {working.Count} working" + (waiting.Count > 0 ? $", first level {waiting[0].tile.level} at {Gap(waiting[0]):0} m, ready {waiting[0].ready}" : "");

        static readonly VertexAttributeDescriptor[] Layout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Normal),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4)
        };

        public void Begin(double latitude, double longitude)
        {
            Terra = Terra.Load();
            answer = new NativeArray<float>(1, Allocator.Persistent);
            triangles = GroundJob.Triangles();
            Ground = Resources.Load<Material>("Planet/Ground");
            int quality = QualitySettings.GetQualityLevel();
            finest = quality == 0 ? 12 : 13;
            detail = PhoneGraphics.Sparing ? 0.95 : quality == 0 ? 1.15 : quality == 1 ? 1.5 : 1.8;
            home = Terra.Direction(Terra.HomeLatitude, Terra.HomeLongitude);
            homeNorth = North(home);
            homeEast = math.cross(home, homeNorth);
            var here = Terra.Direction(latitude, longitude);
            if (math.length(here - home) * Terra.Radius < HomeReach) LieAgainst(home, North(home));
            else LieAgainst(here, North(here));
            AtHome = math.length(up - home) < 1e-9;
        }

        protected virtual void OnDestroy()
        {
            Closing?.Invoke();
            foreach (var p in working) { p.handle.Complete(); p.job.points.Dispose(); p.job.extent.Dispose(); }
            foreach (var p in pieces.Values) if (p.mesh != null) Destroy(p.mesh);
            foreach (var (_, mesh) in spare) Destroy(mesh);
            Terra.Dispose();
            if (answer.IsCreated) answer.Dispose();
        }

        // ------------------------------------------------------------ between the ball and the scene

        public static double3 North(double3 d)
        {
            var axis = new double3(0.0, 1.0, 0.0);
            var n = axis - d * math.dot(axis, d);
            return math.lengthsq(n) < 1e-10 ? new double3(1.0, 0.0, 0.0) : math.normalize(n);
        }

        void LieAgainst(double3 d, double3 n)
        {
            up = math.normalize(d);
            north = math.normalize(n - up * math.dot(n, up));
            east = math.cross(up, north);
            // The rows of the turn are the scene's axes; Unity wants to know where forward and up of the planet's frame end up.
            var fz = new Vector3((float)east.z, (float)up.z, (float)north.z);
            var fy = new Vector3((float)east.y, (float)up.y, (float)north.y);
            Turned = Quaternion.LookRotation(fz, fy);
        }

        double3 Ball(Vector3 p) => up * (Terra.Radius + p.y) + east * p.x + north * p.z;
        public virtual double3 DirectionAt(Vector3 scene) => math.normalize(Ball(scene));
        public virtual Vector3 SceneOf(double3 ball) => new Vector3((float)math.dot(ball, east), (float)(math.dot(ball, up) - Terra.Radius), (float)math.dot(ball, north));
        public Vector3 SceneDirection(double3 d) => new Vector3((float)math.dot(d, east), (float)math.dot(d, up), (float)math.dot(d, north));
        public virtual Vector3 Stand(double latitude, double longitude)
        {
            var d = Terra.Direction(latitude, longitude);
            return SceneOf(d * (Terra.Radius + Terra.At(d, 1f).height));
        }

        /// <summary>The spot so many metres east and north of the station's lantern, wherever the player is.</summary>
        public virtual (double latitude, double longitude) HomePlace(float x, float z) => Terra.Place(math.normalize(home * Terra.Radius + homeEast * x + homeNorth * z));

        public virtual (double latitude, double longitude) PlaceOf(Vector3 scene) => Terra.Place(DirectionAt(scene));
        public virtual Soil SoilAt(Vector3 scene) => Terra.At(DirectionAt(scene), 1f);

        /// <summary>How high the ground is in the scene at x and z.</summary>
        public virtual float Height(float x, float z) => HeightIn(up, east, north, x, z);
        /// <summary>The same in the station's own frame, wherever the player is.</summary>
        public float HomeHeight(float x, float z) => HeightIn(home, homeEast, homeNorth, x, z);

        float HeightIn(double3 u, double3 e, double3 n, float x, float z)
        {
            new HeightJob { terra = Terra, up = u, east = e, north = n, x = x, z = z, height = answer }.Run();
            return answer[0];
        }

        /// <summary>The surface of the sea in the scene.</summary>
        public static float SeaLevel(float x, float z) => (float)(-(x * (double)x + z * (double)z) / (2.0 * Terra.Radius));

        // ------------------------------------------------------------ what is different on another world (Space/FarWorld.cs)

        /// <summary>The surface of the sea in the scene, wherever this is. Far below everything where there is none.</summary>
        public virtual float Sea(float x, float z) => SeaLevel(x, z);
        /// <summary>A spot so many metres above the sea.</summary>
        public virtual Vector3 At(double latitude, double longitude, float height) => SceneOf(Terra.Direction(latitude, longitude) * (Terra.Radius + height));
        /// <summary>The ground there, in metres above the sea.</summary>
        public virtual float GroundAt(double latitude, double longitude) => Terra.At(Terra.Direction(latitude, longitude), 1f).height;
        /// <summary>How high a point of the scene is above the sea right under it.</summary>
        public virtual float Lift(Vector3 scene)
        {
            var (latitude, longitude) = PlaceOf(scene);
            return scene.y - At(latitude, longitude, 0f).y;
        }
        /// <summary>How something stands there that is turned so many degrees from north.</summary>
        public virtual Quaternion Upright(double latitude, double longitude, float turn) => Quaternion.Euler(0f, turn + NorthIn(At(latitude, longitude, 0f)), 0f);
        /// <summary>From the middle of the world to the sea.</summary>
        public virtual double Size => Terra.Radius;
        /// <summary>Metres from the player at which the scene still fits the ground. Companions stay within.</summary>
        public virtual float Wide => 170f;
        /// <summary>Metres between two spots, for whoever wants to know whether they can be seen.</summary>
        public virtual float Apart(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
        /// <summary>Why nobody can build at all here, or null.</summary>
        public virtual string Closed => null;
        /// <summary>Why this one spot has to stay free, or null.</summary>
        public virtual string Taken(Vector3 at) => null;
        protected void Shifted(Func<Vector3, Vector3> move) => Moved?.Invoke(move);

        /// <summary>Which way true north lies from a place, in degrees about the scene's up. It only turns slowly as one travels.</summary>
        public virtual float NorthIn(Vector3 scene) => Bearing(SceneDirection(North(DirectionAt(scene))));
        /// <summary>The shortest way back to the station.</summary>
        public float TowardsHome(Vector3 scene) => Bearing(SceneDirection(home - DirectionAt(scene)));
        static float Bearing(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

        /// <summary>Metres along the ground from the station.</summary>
        public double FromHome(Vector3 scene) => math.length(DirectionAt(scene) - home) * Terra.Radius;
        public static double Between(double3 a, double3 b) => math.acos(math.clamp(math.dot(a, b), -1.0, 1.0)) * Terra.Radius;

        /// <summary>Lays the scene against somewhere else on the planet at once, for a loaded game or a jump on the map.</summary>
        public void GoTo(double latitude, double longitude)
        {
            var d = Terra.Direction(latitude, longitude);
            bool near = math.length(d - home) * Terra.Radius < HomeReach;
            Anchor(near ? home : d, North(near ? home : d), near);
            Ready = false;
            since = clock;
        }

        void Anchor(double3 d, double3 n, bool atHome)
        {
            double3 u0 = up, e0 = east, n0 = north;
            LieAgainst(d, n);
            AtHome = atHome;
            foreach (var p in pieces.Values) if (p.shown != null) Put(p);
            double3 u1 = up, e1 = east, n1 = north;
            Moved?.Invoke(p =>
            {
                double3 ball = u0 * (Terra.Radius + p.y) + e0 * p.x + n0 * p.z;
                return new Vector3((float)math.dot(ball, e1), (float)(math.dot(ball, u1) - Terra.Radius), (float)math.dot(ball, n1));
            });
        }

        // ------------------------------------------------------------ every frame

        public void Tick(Vector3 player, Vector3 camera)
        {
            clock += Time.unscaledDeltaTime;
            double away = FromHome(player);
            if (AtHome ? away > HomeReach + 60f : away < HomeReach - 60f || math.length(new double2(player.x, player.z)) > Travel)
            {
                bool back = away < HomeReach - 60f;
                var d = back ? home : DirectionAt(player);
                var ball = Ball(player);
                Anchor(d, back ? North(home) : north, back);
                player = SceneOf(ball);
            }

            // The camera may be a few metres off after the move; the quadtree does not mind.
            eye = Ball(player);
            double high = math.max(player.y, 2.0);
            sight = math.sqrt(2.0 * Terra.Radius * high) + math.sqrt(2.0 * Terra.Radius * 900.0);

            Finish();
            foreach (var p in pieces.Values) p.wanted = false;
            waiting.Clear();
            Shown = 0;
            bool all = true;
            for (int face = 0; face < 6; face++) all &= Visit(new Tile(face, 0, 0, 0), true);
            Ready |= all || clock - since > 9f;
            foreach (var p in pieces.Values) if (p.shown != null && p.shown.activeSelf != p.wanted) p.shown.SetActive(p.wanted);
            Start();
            Forget();
        }

        /// <summary>Metres from the player to the nearest edge of a tile, roughly.</summary>
        double Gap(Piece p) => math.max(math.length(p.middle - eye) - p.tile.Size * 0.72, 0.0);

        Piece Of(Tile t)
        {
            if (pieces.TryGetValue(t, out var p)) return p;
            var d = t.Direction(0.5, 0.5);
            return pieces[t] = new Piece { tile = t, used = clock, middle = d * (Terra.Radius + math.max(Terra.At(d, (float)(t.Size / GroundJob.Cells)).height, -20f)) };
        }

        bool Splits(Piece p) => p.tile.level < finest && Gap(p) < p.tile.Size * detail;

        /// <summary>Shows a tile or, when all four of its quarters can be shown, those. True when nothing is missing.</summary>
        bool Visit(Tile t, bool show)
        {
            var p = Of(t);
            if (t.level > 0 && Gap(p) > sight) return true;                       // over the horizon
            p.used = clock;
            bool made = p.ready;
            // The big squares are only stepping stones: nobody ever sees them from the ground.
            if (!made && t.level >= 4) waiting.Add(p);
            if (Splits(p))
            {
                bool whole = true;
                for (int i = 0; i < 4; i++) whole &= Can(t.Child(i));
                if (whole || t.level < 4)
                {
                    bool done = true;
                    for (int i = 0; i < 4; i++) done &= Visit(t.Child(i), show);
                    return done;
                }
                for (int i = 0; i < 4; i++) Ask(t.Child(i));
                if (show && made) Show(p);
                return false;
            }
            if (made && show) Show(p);
            return made;
        }

        bool Can(Tile t)
        {
            var p = Of(t);
            return p.ready || Gap(p) > sight;
        }

        void Ask(Tile t)
        {
            var p = Of(t);
            p.used = clock;
            if (!p.ready && t.level >= 4) waiting.Add(p);
        }

        void Show(Piece p) { p.wanted = true; Shown++; }

        void Start()
        {
            if (waiting.Count == 0 || working.Count >= Busy) return;
            // Big and near first, so there is always something to stand on.
            waiting.Sort((a, b) => (Gap(a) / a.tile.Size + a.tile.level * 0.35).CompareTo(Gap(b) / b.tile.Size + b.tile.level * 0.35));
            foreach (var p in waiting)
            {
                if (working.Count >= Busy) break;
                if (p.ready || working.Contains(p)) continue;
                p.job = new GroundJob
                {
                    terra = Terra, tile = p.tile, centre = p.middle,
                    points = new NativeArray<GroundVertex>(GroundJob.Points, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
                    extent = new NativeArray<float3>(3, Allocator.Persistent)
                };
                p.handle = p.job.Schedule();
                working.Add(p);
            }
            JobHandle.ScheduleBatchedJobs();
        }

        void Finish()
        {
            for (int i = working.Count - 1; i >= 0; i--)
            {
                var p = working[i];
                if (!p.handle.IsCompleted) continue;
                p.handle.Complete();
                working.RemoveAt(i);
                Build(p);
                p.job.points.Dispose();
                p.job.extent.Dispose();
            }
        }

        void Build(Piece p)
        {
            const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
            if (spare.Count > 0) (p.shown, p.mesh) = spare.Pop();
            else
            {
                p.shown = new GameObject("Ground", typeof(MeshFilter), typeof(MeshRenderer));
                p.shown.transform.SetParent(transform, false);
                p.mesh = new Mesh { name = "Ground" };
                p.mesh.MarkDynamic();
                p.mesh.SetVertexBufferParams(GroundJob.Points, Layout);
                p.mesh.SetIndexBufferParams(GroundJob.Indices, IndexFormat.UInt16);
                p.mesh.SetIndexBufferData(triangles, 0, 0, triangles.Length, Quiet);
                p.shown.GetComponent<MeshFilter>().sharedMesh = p.mesh;
                var view = p.shown.GetComponent<MeshRenderer>();
                view.sharedMaterial = Ground;
                view.shadowCastingMode = ShadowCastingMode.Off;
                view.lightProbeUsage = LightProbeUsage.Off;
                view.reflectionProbeUsage = ReflectionProbeUsage.Off;
                view.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            }
            float3 low = p.job.extent[0], high = p.job.extent[1];
            var box = new Bounds((low + high) * 0.5f, high - low);
            p.mesh.SetVertexBufferData(p.job.points, 0, 0, GroundJob.Points, 0, Quiet);
            p.mesh.subMeshCount = 1;
            p.mesh.SetSubMesh(0, new SubMeshDescriptor(0, GroundJob.Indices) { bounds = box, vertexCount = GroundJob.Points }, Quiet);
            p.mesh.bounds = box;
            p.low = p.job.extent[2].x; p.high = p.job.extent[2].y;
            p.ready = true;
            Put(p);
            p.shown.SetActive(false);
        }

        void Put(Piece p) => p.shown.transform.SetPositionAndRotation(SceneOf(p.middle), Turned);

        void Forget()
        {
            stale.Clear();
            foreach (var p in pieces.Values) if (clock - p.used > 6f && !working.Contains(p)) stale.Add(p);
            foreach (var p in stale)
            {
                pieces.Remove(p.tile);
                if (p.shown == null) continue;
                p.shown.SetActive(false);
                if (spare.Count < 120) spare.Push((p.shown, p.mesh));
                else { Destroy(p.shown); Destroy(p.mesh); }
            }
        }
    }
}
