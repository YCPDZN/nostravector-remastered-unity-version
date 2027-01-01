using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The ridge of Chapter V, in the user's words: still the ridge, but everybody who has come along so far stands on it with the wanderer, those who were brought over from another game too.
    /// They look where the wanderer looks. Each finds a place on the rock that the camera of the main menu sees, so nobody has to lay one out for them.
    /// </summary>
    [DefaultExecutionOrder(600)]
    public class RidgeCrew : MonoBehaviour
    {
        class One { public string id; public Vector3 at; public float yaw, seed; public PrologueActor who; }

        WandererStage stage;
        Camera view;
        MenuCamera menuCamera;
        readonly Queue<(string id, WandererLook look)> coming = new Queue<(string, WandererLook)>();
        readonly List<One> there = new List<One>();
        List<Vector3> places;
        string shown = "";

        public bool On { get; private set; }

        /// <summary>Whoever is with them in this game, and alive.</summary>
        public static List<string> Of(ExpeditionSave save)
        {
            var all = new List<string>();
            if (save == null) return all;
            foreach (string id in (save.party?.Select(c => c.id) ?? Enumerable.Empty<string>()).Concat(save.station?.company ?? new List<string>()))
                if (!string.IsNullOrEmpty(id) && !all.Contains(id) && CompanionFile.Get(id) != null && !Dead(save.station, id)) all.Add(id);
            return all;
        }

        /// <summary>Somebody who only stays behind on the ship still stands here.</summary>
        static bool Dead(StationProgress s, string id) => s != null && (s.fallen.Contains(id) || s.duelDead == id || s.maliaTurned && id == "malia");

        /// <summary>From Chapter V on, unless there is another picture for them.</summary>
        public static bool Holds(ExpeditionSave save) => save != null && save.chapter >= 5;

        public static RidgeCrew Begin(WandererStage stage, MenuCamera menuCamera)
        {
            var m = new GameObject("The Crew on the Ridge").AddComponent<RidgeCrew>();
            m.stage = stage; m.menuCamera = menuCamera; m.view = menuCamera.GetComponent<Camera>();
            return m;
        }

        public void Turn(bool on, ExpeditionSave save)
        {
            if (on)
            {
                var ids = Of(save);
#if UNITY_EDITOR
                if (ids.Count < 3 && UnityEditor.SessionState.GetString(EndingMenu.Preview, "") == "ridge") ids = new List<string> { "nico", "khazglar", "irie", "javek", "kizna", "tyrotaronus", "charon", "silas", "pbc-kevin", "pbc-gareth" };
#endif
                string now = string.Join(",", ids);
                if (now != shown)
                {
                    Clears();
                    shown = now;
                    foreach (string id in ids) coming.Enqueue((id, CompanionFile.Get(id).Look(stage.Catalog)));
                }
            }
            On = on;
            foreach (var one in there) one.who.gameObject.SetActive(on);
        }

        void OnDestroy() => Clears();
        void Clears()
        {
            foreach (var one in there) if (one.who != null) Destroy(one.who.gameObject);
            there.Clear(); coming.Clear(); shown = "";
        }

        /// <summary>Where somebody can stand: on rock that is not too steep and not far below the wanderer, in the part of the picture that the menu leaves free, and in front of nobody.</summary>
        List<Vector3> Finds()
        {
            var found = new List<Vector3>();
            var rock = stage.gameObject.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MeshFilter>()).FirstOrDefault(f => f.name == "Outcrop");
            if (rock == null || rock.sharedMesh == null || !rock.sharedMesh.isReadable) return found;
            var ground = rock.gameObject.AddComponent<MeshCollider>();
            ground.sharedMesh = rock.sharedMesh;
            Physics.SyncTransforms();
            float? High(float x, float z) => ground.Raycast(new Ray(new Vector3(x, 30f, z), Vector3.down), out var hit, 60f) ? hit.point.y : (float?)null;
            var (eye, look, angle) = menuCamera.Frames(MenuShot.Main);
            var back = Quaternion.Inverse(look);
            float high = Mathf.Tan(angle * 0.5f * Mathf.Deg2Rad), wide = high * Mathf.Max(1.3f, view.aspect);
            Vector2 Seen(Vector3 p) { var q = back * (p - eye); return q.z < 1f ? new Vector2(9f, 9f) : new Vector2(q.x / q.z / wide, q.y / q.z / high); }
            var me = stage.transform.position;
            var can = new List<(Vector3 at, float worth, float across)>();
            for (float z = -1.6f; z <= 5.5f; z += 0.25f)
                for (float x = -5f; x <= 5f; x += 0.25f)
                {
                    var p = me + new Vector3(x, 0f, z);
                    if (!(High(p.x, p.z) is float y) || y < me.y - 2.1f) continue;
                    float steep = 0f;
                    foreach (var d in new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right }) steep = Mathf.Max(steep, High(p.x + d.x * 0.22f, p.z + d.y * 0.22f) is float o ? Mathf.Abs(o - y) : 9f);
                    if (steep > 0.30f) continue;
                    p.y = y;
                    var head = Seen(p + Vector3.up * 1.7f);
                    if (head.x < -0.22f || head.x > 0.94f || head.y < -0.95f) continue;
                    can.Add((p, (me.y - y) * 1.1f + Mathf.Abs(x) * 0.25f + Mathf.Abs(z) * 0.2f + steep, head.x));
                }
            Destroy(ground);
            float mine = Seen(me + Vector3.up * 1.7f).x;
            foreach (float apart in new[] { 0.085f, 0.055f, 0.03f })
                foreach (var c in can.OrderBy(c => c.worth))
                {
                    if (found.Count >= 24) break;
                    if (Mathf.Abs(c.across - mine) < 0.10f || (c.at - me).magnitude < 0.9f) continue;
                    if (found.Exists(o => (o - c.at).magnitude < 0.8f || Mathf.Abs(Seen(o + Vector3.up * 1.7f).x - c.across) < apart)) continue;
                    found.Add(c.at);
                }
            return found;
        }

        void Update()
        {
            if (!On || coming.Count == 0) return;
            places ??= Finds();
            if (there.Count >= (PhoneGraphics.Sparing || Mobile.On ? 7 : 24) || there.Count >= places.Count) { coming.Clear(); return; }
            // A body is a lot of work, so there is only one in a frame
            var (id, look) = coming.Dequeue();
            if (look == null) return;
            var file = CompanionFile.Get(id);
            int n = there.Count;
            var one = new One { id = id, at = places[n], seed = 5.3f * n + 1f, yaw = 8f + 26f * (Mathf.PerlinNoise(n * 3.7f, 0.4f) - 0.5f) };
            one.who = PrologueActor.Cast(file.name, look, stage.Catalog, transform);
            one.who.pace = 0f;
            if (!string.IsNullOrEmpty(file.arms)) one.who.Wield(file.arms);
            there.Add(one);
            Poses(one, 0f);
        }

        void LateUpdate()
        {
            if (!On) return;
            // From the front there is only the wanderer: that is where they are made, and where somebody else is shown
            bool all = !stage.FrontView && menuCamera.Current is MenuShot.Main or MenuShot.Arrival or MenuShot.Launch or MenuShot.Credits;
            foreach (var one in there)
            {
                if (one.who.gameObject.activeSelf != all) one.who.gameObject.SetActive(all);
                if (all) Poses(one, Mathf.Min(Time.unscaledDeltaTime, 0.05f));
            }
        }

        void Poses(One one, float dt)
        {
            float t = Time.unscaledTime, calm = GameSettings.ReducedMotion ? 0.3f : 1f;
            var a = one.who;
            a.ground = one.at; a.yaw = one.yaw;
            a.headPitch = 5f * calm * (Mathf.PerlinNoise(t * 0.12f, one.seed) - 0.5f);
            // Now and then one of them looks over to somebody else
            a.headYaw = 46f * calm * Mathf.Pow(Mathf.PerlinNoise(t * 0.09f, one.seed + 4f), 3f) * (one.seed % 2f < 1f ? 1f : -1f);
            a.Pose(dt);
        }
    }
}
