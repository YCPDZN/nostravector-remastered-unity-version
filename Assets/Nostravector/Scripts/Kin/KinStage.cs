using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The place high above the world where a species is made: a round floor, three lamps, and a camera that goes round it and films into a picture. It goes
    /// on while time stands still. Small pictures of all the parts are taken here as well.
    /// </summary>
    public class KinStage : MonoBehaviour
    {
        const int Layer = 30;
        const float Small = 40f;
        static readonly Color Back = new Color(0.030f, 0.036f, 0.052f, 1f);

        Camera eye, small;
        Transform body, played;
        MeshFilter shape;
        PrologueActor actor;
        float clock, busy;
        string doing = "";
        Vector3 aim, aimed;
        float far_ = 4f, away;

        /// <summary>Degrees round it and above it, and metres away: where the camera is going.</summary>
        public float yaw = 128f, pitch = 10f, distance = 4f;
        /// <summary>How much of the picture is covered on the left and on the right, so that the body stands in what is left.</summary>
        public float shift;
        public RenderTexture Picture { get; private set; }
        public bool Trying => actor != null;
        /// <summary>Called after every frame.</summary>
        public Action Ticked;

        public static KinStage Begin(int wide, int high)
        {
            var s = new GameObject("Species").AddComponent<KinStage>();
            s.transform.position = new Vector3(0f, 2700f, 0f);
            s.Picture = new RenderTexture(Mathf.Max(wide, 64), Mathf.Max(high, 64), 24, RenderTextureFormat.ARGB32) { antiAliasing = PhoneGraphics.Sparing ? 2 : 4, name = "Species" };
            s.eye = s.Eye("Species Camera", s.Picture, 34f, 0f);
            s.Lamps(Vector3.zero, 1f);
            var floor = new GameObject("Floor").transform;
            floor.SetParent(s.transform, false);
            var pen = new Pen();
            var edge = Color.Lerp(Palette.Signal, Color.black, 0.35f);
            pen.Paint(new Color(0.055f, 0.065f, 0.09f)).Tube(new Vector3(0f, -0.10f, 0f), Vector3.zero, 2.75f, 2.7f, 64).Paint(edge).Ring(new Vector3(0f, 0.004f, 0f), 2.58f, 2.61f, 0.006f, 72).Ring(new Vector3(0f, 0.004f, 0f), 1.5f, 1.512f, 0.006f, 64);
            // Which way it looks
            pen.Paint(edge).Tube(new Vector3(0f, 0.006f, 2.05f), new Vector3(0f, 0.006f, 2.36f), 0.09f, 0f, 3);
            Shown.Under(floor, pen, "Floor", false);
            Laid(floor);
            s.body = new GameObject("Body").transform;
            s.body.SetParent(s.transform, false);
            s.shape = s.body.gameObject.AddComponent<MeshFilter>();
            s.body.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Resources.Load<Material>("Planet/Gear");
            Laid(s.body);
            return s;
        }

        Camera Eye(string name, RenderTexture into, float wide, float x)
        {
            var c = new GameObject(name).AddComponent<Camera>();
            c.transform.SetParent(transform, false);
            c.transform.localPosition = new Vector3(x, 1f, 4f);
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = x == 0f ? Back : new Color(0.06f, 0.07f, 0.10f, 1f);
            c.cullingMask = 1 << Layer;
            c.nearClipPlane = 0.05f;
            c.farClipPlane = 22f;
            c.fieldOfView = wide;
            c.allowHDR = false;
            c.targetTexture = into;
            return c;
        }

        void Lamps(Vector3 at, float strong)
        {
            foreach (var (p, colour, strength) in new[]
            {
                (new Vector3(2.4f, 3.6f, 3.4f), new Color(1f, 0.96f, 0.90f), 34f), (new Vector3(-3.2f, 3.0f, -2.8f), new Color(0.66f, 0.84f, 1f), 24f), (new Vector3(-2.8f, 1.4f, 3.2f), new Color(0.82f, 0.88f, 1f), 13f), (new Vector3(3.2f, 1.6f, -2.6f), new Color(1f, 0.90f, 0.80f), 9f)
            })
            {
                var lamp = new GameObject("Lamp").AddComponent<Light>();
                lamp.transform.SetParent(transform, false);
                lamp.transform.localPosition = at + p;
                lamp.type = LightType.Point;
                lamp.color = colour;
                lamp.intensity = strength * strong;
                lamp.range = 14f;
                lamp.cullingMask = 1 << Layer;
            }
        }

        static void Laid(Transform t) { foreach (var o in t.GetComponentsInChildren<Transform>(true)) o.gameObject.layer = Layer; }

        // ------------------------------------------------------------ what stands there

        int shownVersion = -1, shownBit = -2;

        /// <summary>The body on the workbench, with the chosen part a little brighter.</summary>
        public void Show(KinWork work, int bright)
        {
            if (work.version == shownVersion && bright == shownBit) return;
            shownVersion = work.version; shownBit = bright;
            var mesh = work.body.flesh.Make("Species");
            if (bright >= 0)
            {
                var c = mesh.colors32;
                foreach (var p in work.body.pieces)
                {
                    if (p.bit != bright) continue;
                    var seen = new HashSet<int>();
                    for (int i = p.from; i < p.to; i++)
                    {
                        int k = work.body.flesh.triangles[i];
                        if (seen.Add(k)) c[k] = Color.Lerp(c[k], Color.white, 0.28f);
                    }
                }
                mesh.colors32 = c;
            }
            if (shape.sharedMesh != null) Destroy(shape.sharedMesh);
            shape.sharedMesh = mesh;
            aim = new Vector3(0f, Mathf.Clamp(work.body.height * 0.48f, 0.2f, 1.4f), Mathf.Clamp((work.body.front + work.body.back) * 0.5f, -0.8f, 0.8f));
        }

        /// <summary>The camera stands where all of it can be seen.</summary>
        public void Frame(KinBody b, bool now = false)
        {
            distance = Mathf.Clamp(Mathf.Max(b.height * 1.25f, b.Length * 0.95f) * 2.15f + 0.5f, 2.2f, 8.5f);
            aim = new Vector3(0f, Mathf.Clamp(b.height * 0.48f, 0.2f, 1.4f), Mathf.Clamp((b.front + b.back) * 0.5f, -0.8f, 0.8f));
            if (!now) return;
            far_ = distance; aimed = aim;
        }

        // ------------------------------------------------------------ between the picture and the body

        /// <summary>From a place in the picture, 0 to 1 from the lower left, into the scene of the body.</summary>
        public (Vector3 from, Vector3 way) Ray(Vector2 at) { var r = eye.ViewportPointToRay(at); return (r.origin - transform.position, r.direction); }
        public Vector2 Seen(Vector3 at) { var v = eye.WorldToViewportPoint(transform.position + at); return v.z > 0f ? new Vector2(v.x, v.y) : new Vector2(-9f, -9f); }
        public Vector3 Ahead => eye.transform.forward;
        /// <summary>Where the ray meets a plane through a point. Null when it runs along it.</summary>
        public Vector3? Meets(Vector2 at, Vector3 through, Vector3 normal)
        {
            var (from, way) = Ray(at);
            float d = Vector3.Dot(way, normal);
            if (Mathf.Abs(d) < 0.05f) return null;
            float t = Vector3.Dot(through - from, normal) / d;
            return t > 0f && t < 30f ? from + way * t : (Vector3?)null;
        }

        // ------------------------------------------------------------ trying it out

        public void Try(Kin kin)
        {
            Stop();
            actor = PrologueActor.Cast("Trial", kin.Somebody("TRIAL"), null, transform);
            Laid(actor.transform);
            actor.pace = 0f;
            actor.ownClock = 0f;
            actor.terrain = (_, _) => transform.position.y;
            body.gameObject.SetActive(false);
            played = actor.transform;
            Do("");
        }
        public void Stop()
        {
            if (actor != null) { actor.gameObject.SetActive(false); Destroy(actor.gameObject); }
            actor = null; played = null;
            if (body != null) body.gameObject.SetActive(true);
        }

        /// <summary>Walk, run, fly, dance, wave, cheer, talk, hit or lie down. Nothing for standing about.</summary>
        public void Do(string what)
        {
            doing = what; busy = 0f;
            if (actor == null) return;
            actor.pace = actor.greet = actor.cheer = actor.dance = actor.collapse = 0f;
            actor.airborne = actor.talks = false;
            actor.thrust = 0f;
        }

        void Plays(float dt)
        {
            busy += dt;
            clock += dt;
            actor.ownClock = clock;
            float To(float v, float goal) => Mathf.MoveTowards(v, goal, dt * 2.5f);
            float wants = doing == "walk" ? 1.4f : doing == "run" ? 5.4f : doing == "fly" ? 4f : 0f;
            actor.pace = Mathf.MoveTowards(actor.pace, wants, dt * 6f);
            actor.greet = To(actor.greet, doing == "wave" ? 1f : 0f); actor.cheer = To(actor.cheer, doing == "cheer" ? 1f : 0f); actor.dance = To(actor.dance, doing == "dance" ? 1f : 0f); actor.collapse = To(actor.collapse, doing == "sleep" ? 1f : 0f);
            actor.talks = doing == "talk";
            actor.airborne = doing == "fly"; actor.thrust = doing == "fly" ? 0.8f : 0f;
            if (doing == "hit" && Mathf.Repeat(busy, 1.1f) < dt * 1.5f) actor.Attack();
            // Round in a circle, or on the spot
            const float Wide = 1.55f;
            float moved = Mathf.Clamp01(actor.pace / 1.4f);
            turned += actor.pace * dt / Wide;
            out_ = Mathf.MoveTowards(out_, moved > 0.05f ? Wide : 0f, dt * 1.6f);
            high = Mathf.MoveTowards(high, doing == "fly" ? 0.75f : 0f, dt * 1.1f);
            actor.ground = transform.position + new Vector3(Mathf.Sin(turned) * out_, high, Mathf.Cos(turned) * out_);
            float goal = moved > 0.05f ? turned * Mathf.Rad2Deg + 90f : 0f;
            actor.yaw = Mathf.MoveTowardsAngle(actor.yaw, goal, dt * 260f);
            actor.Pose(dt);
        }
        float turned, out_, high;

        // ------------------------------------------------------------ small pictures

        readonly Dictionary<string, RenderTexture> thumbs = new Dictionary<string, RenderTexture>();
        readonly Queue<KinPart> wanted = new Queue<KinPart>();
        GameObject posing;

        /// <summary>A picture of one part. It is empty at first, and taken as soon as it is its turn.</summary>
        public RenderTexture Thumb(KinPart part)
        {
            if (thumbs.TryGetValue(part.id, out var known)) return known;
            var t = new RenderTexture(144, 144, 16, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = part.id };
            thumbs[part.id] = t;
            wanted.Enqueue(part);
            return t;
        }

        void Snaps()
        {
            if (posing != null) { posing.SetActive(false); Destroy(posing.GetComponent<MeshFilter>().sharedMesh); Destroy(posing); posing = null; }
            if (wanted.Count == 0) { if (small != null) small.enabled = false; return; }
            var part = wanted.Dequeue();
            if (small == null) { small = Eye("Small Camera", null, 26f, Small); Lamps(new Vector3(Small, 0f, 0f), 0.9f); }
            var kin = Kin.Fresh();
            kin.skin = new Color32(92, 130, 150, 255); kin.mark = new Color32(40, 60, 84, 255); kin.trim = new Color32(224, 156, 82, 255); kin.pattern = 0;
            var work = new KinWork(kin);
            var (along, round) = work.Usual(part);
            work.Put(part.id, along, round);
            var piece = work.body.pieces.Last(p => p.bit == 0 && p.side >= 0);
            var mesh = work.body.flesh.Make(part.id);
            var those = work.body.flesh.triangles.GetRange(piece.from, piece.to - piece.from);
            mesh.SetTriangles(those, 0);
            var box = new Bounds(work.body.flesh.points[those[0]], Vector3.zero);
            foreach (int i in those) box.Encapsulate(work.body.flesh.points[i]);
            posing = new GameObject("Part") { layer = Layer };
            posing.transform.SetParent(transform, false);
            posing.transform.localPosition = new Vector3(Small, 0f, 0f);
            posing.AddComponent<MeshFilter>().sharedMesh = mesh;
            posing.AddComponent<MeshRenderer>().sharedMaterial = Resources.Load<Material>("Planet/Gear");
            var from = Quaternion.Euler(part.Limb ? 6f : 14f, part.kind == KinPart.Kind.Mouth || part.kind == KinPart.Kind.Eye ? -148f : -122f, 0f) * Vector3.back;
            var mid = new Vector3(Small, 0f, 0f) + box.center;
            small.targetTexture = thumbs[part.id];
            small.transform.localPosition = mid + from * (box.extents.magnitude * 4.5f + 0.02f);
            small.transform.localRotation = Quaternion.LookRotation(mid - small.transform.localPosition);
            small.nearClipPlane = 0.01f;
            small.enabled = true;
        }

        // ------------------------------------------------------------ every frame

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (actor != null) Plays(dt);
            float soon = 1f - Mathf.Exp(-dt * 9f);
            far_ = Mathf.Lerp(far_, distance, soon);
            aimed = Vector3.Lerp(aimed, actor != null ? new Vector3(0f, aim.y + high * 0.6f, 0f) : aim, soon);
            away = Mathf.Lerp(away, actor != null && doing is "walk" or "run" or "fly" ? 2.2f : 0f, soon);
            var turn = Quaternion.Euler(pitch, yaw, 0f);
            float d = far_ + away;
            var at = aimed - turn * Vector3.forward * d + turn * Vector3.right * (shift * d * 0.6f);
            at.y = Mathf.Max(at.y, 0.08f);
            eye.transform.localPosition = at;
            eye.transform.localRotation = turn;
            Snaps();
            Ticked?.Invoke();
        }

        void OnDestroy()
        {
            if (eye != null) eye.targetTexture = null;
            if (small != null) small.targetTexture = null;
            if (Picture != null) { Picture.Release(); Destroy(Picture); }
            foreach (var t in thumbs.Values) { t.Release(); Destroy(t); }
            if (shape != null && shape.sharedMesh != null) Destroy(shape.sharedMesh);
        }
    }
}
