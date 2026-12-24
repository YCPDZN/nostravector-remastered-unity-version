using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>
    /// The studio of NostraTube, high above the world where nothing else is. Here people act in their own bodies, on a set drawn for the
    /// film, and a camera turns it into the picture on the phone. What they do is in FilmActing.cs, and what stands around them in
    /// FilmSets.cs. It has a daylight of its own, whatever the hour and the weather are below.
    /// </summary>
    public class FilmStage : MonoBehaviour
    {
        /// <summary>The same layer as the portraits, which are never up at the same time as a phone.</summary>
        const int Layer = 30;
        const int StillWide = 480, StillHigh = 270;
        static readonly Vector3 Place = new Vector3(0f, 2800f, 0f);

        /// <summary>Who plays in a film that has no star: the player, a resident, or somebody thought up.</summary>
        public static Func<string, WandererLook> Look;
        static SpeciesCatalog catalog;
        static FilmStage stage;

        class Actor { public PrologueActor body; public Transform tool; public string holds = ""; public float size = 1f; public FilmStar star; }

        readonly List<Actor> guests = new List<Actor>();
        readonly List<Creature> rats = new List<Creature>();
        readonly Dictionary<string, RenderTexture> stills = new Dictionary<string, RenderTexture>();
        readonly Queue<(Film film, RenderTexture into)> waiting = new Queue<(Film, RenderTexture)>();
        Camera eye;
        Light sun;
        readonly List<Light> outside = new List<Light>();
        RenderTexture picture;
        Transform set, line, prize;
        Film film;
        Actor host;
        Creature penguin;
        ResourceRequest coming;
        FilmReel owner;
        string said;
        float time, size = 1f;
        bool leaders;

        /// <summary>The picture that moves.</summary>
        public RenderTexture Picture => picture;
        /// <summary>The set stands and everybody is on it.</summary>
        public bool Ready => film != null && host != null;

        public static void Open(SpeciesCatalog people, Func<string, WandererLook> look) { catalog = people; Look = look; }

        /// <summary>The studio, built when it is first needed. Null where nobody can act.</summary>
        public static FilmStage Get()
        {
            if (stage != null || catalog == null) return stage;
            stage = new GameObject("Film stage").AddComponent<FilmStage>();
            stage.Build();
            return stage;
        }

        /// <summary>The phone is put away: everybody goes home, and whoever was loaded for this leaves the memory.</summary>
        public static void Strike()
        {
            if (stage == null) return;
            bool loaded = stage.leaders;
            Destroy(stage.gameObject);
            stage = null;
            if (loaded) Resources.UnloadUnusedAssets();
        }

        void Build()
        {
            transform.position = Place;
            // Whoever flies high enough must not find a kitchen in the sky.
            if (Camera.main != null) Camera.main.cullingMask &= ~(1 << Layer);
            bool plain = PhoneGraphics.Sparing;
            picture = new RenderTexture(plain ? 480 : 720, plain ? 270 : 405, 24, RenderTextureFormat.ARGB32) { antiAliasing = plain ? 2 : 4, name = "Film" };
            eye = new GameObject("Film camera").AddComponent<Camera>();
            eye.transform.SetParent(transform, false);
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.cullingMask = 1 << Layer;
            eye.nearClipPlane = 0.1f;
            eye.farClipPlane = 90f;
            eye.allowHDR = false;
            eye.targetTexture = picture;
            eye.enabled = false;
            sun = new GameObject("Film light").AddComponent<Light>();
            sun.transform.SetParent(transform, false);
            sun.type = LightType.Directional;
            sun.shadows = plain ? LightShadows.None : LightShadows.Soft;
            sun.shadowStrength = 0.72f;
            sun.enabled = false;
        }

        void OnEnable() { RenderPipelineManager.beginCameraRendering += Before; RenderPipelineManager.endCameraRendering += After; }

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= Before;
            RenderPipelineManager.endCameraRendering -= After;
            if (lit) Restore();
        }

        void OnDestroy()
        {
            Clear();
            if (eye != null) eye.targetTexture = null;
            if (picture != null) { picture.Release(); Destroy(picture); }
            foreach (var s in stills.Values) if (s != null) { s.Release(); Destroy(s); }
            if (stage == this) stage = null;
        }

        // ------------------------------------------------------------ what a phone asks for

        /// <summary>This one is going to be watched. Everybody else has to wait.</summary>
        public void Show(FilmReel by, Film next)
        {
            owner = by;
            time = 0f;
            if (film != next) Cast(next);
            said = null;
        }

        /// <summary>Nobody watches any more.</summary>
        public void Leave(FilmReel by)
        {
            if (owner != by) return;
            owner = null;
            eye.enabled = false;
            FaceMotion.Filmed = null;
        }

        public void At(FilmReel by, float seconds) { if (owner == by) time = seconds; }

        /// <summary>
        /// The picture that stands for a film. The leaders have theirs in Resources/Stars, so that a page full of films does not have to
        /// load every one of them; the others are taken here, one after another.
        /// </summary>
        public static Texture Still(Film film)
        {
            if (film.star.Length > 0) return Resources.Load<Texture2D>("Stars/" + film.id);
            var studio = Get();
            if (studio == null) return null;
            string key = $"{film.id}|{film.scene}|{film.maker}|{film.with}|{film.land}";
            if (studio.stills.TryGetValue(key, out var known) && known != null) return known;
            var into = new RenderTexture(StillWide, StillHigh, 24, RenderTextureFormat.ARGB32) { antiAliasing = 2, name = "Still" };
            studio.stills[key] = into;
            studio.waiting.Enqueue((film, into));
            return into;
        }

        // ------------------------------------------------------------ who and what is on the set

        void Clear()
        {
            film = null;
            coming = null;
            if (host != null && host.body != null) Destroy(host.body.gameObject);
            host = null;
            foreach (var g in guests) if (g.body != null) Destroy(g.body.gameObject);
            guests.Clear();
            foreach (var r in rats) r.Remove();
            rats.Clear();
            penguin?.Remove();
            penguin = null;
            if (set != null) Destroy(set.gameObject);
            set = line = prize = null;
        }

        void Cast(Film next)
        {
            Clear();
            film = next;
            if (film.star.Length == 0) { Set(PrologueActor.Cast("Star", Look(film.maker) ?? Thought(film.maker, "Human"), catalog, transform)); return; }
            leaders = true;
            coming = Resources.LoadAsync<FilmStar>("Stars/" + film.star);
        }

        /// <summary>The star has arrived. A leader whose file is missing has no film, only its picture and the words.</summary>
        void Arrive()
        {
            var star = coming.asset as FilmStar;
            coming = null;
            if (star == null || star.body == null) return;
            var body = PrologueActor.Cast("Star", star.body, transform, b => b.EmptyHands());
            if (body.Body.Painted) body.Body.LetLimbsPart();
            Set(body, star);
        }

        void Set(PrologueActor body, FilmStar star = null)
        {
            host = new Actor { body = body, star = star };
            size = Mathf.Clamp(body.Body.Height / 1.85f, 0.9f, 1.8f);
            host.size = size;
            set = new GameObject("Set") { layer = Layer }.transform;
            set.SetParent(transform, false);
            set.localScale = Vector3.one * size;
            var pen = new Pen();
            FilmSets.Draw(pen, film);
            Shown.Under(set, pen, "Set");
            for (int i = 0; i < film.guests.Length; i++)
            {
                var who = film.guests[i];
                var look = (who.species.Length == 0 ? Look(who.name) : null) ?? Thought(film.id + "." + who.name, who.species);
                guests.Add(new Actor { body = PrologueActor.Cast(who.name, look, catalog, transform) });
            }
            if (film.scene == "inspection") for (int i = 0; i < FilmActing.Rats; i++) rats.Add(new Creature(Fauna.Rat, null, set, set.position, 0f, new System.Random(i * 7 + 3), PhoneGraphics.Sparing));
            if (film.scene == "fishing")
            {
                prize = new GameObject("Catch") { layer = Layer }.transform;
                prize.SetParent(set, false);
                pen = new Pen();
                FilmSets.Catch(pen, film.prize);
                Shown.Under(prize, pen, "Catch");
                line = new GameObject("Line") { layer = Layer }.transform;
                line.SetParent(set, false);
                pen = new Pen();
                pen.Paint(Palette.Frost).Tube(Vector3.zero, new Vector3(0f, 0f, 1f), 0.0035f, 0.0035f, 4, false);
                Shown.Under(line, pen, "Line", false);
                if (film.land == "ice" && Array.Find(Fauna.All, k => k.id == "penguin") is Kind bird) penguin = new Creature(bird, null, set, set.position, 0f, new System.Random(5), PhoneGraphics.Sparing);
            }
            foreach (var a in Everybody()) { a.body.pace = 0f; a.body.terrain = (_, _) => Place.y; Layered(a.body.transform); }
            foreach (var r in rats) Layered(r.root);
            if (penguin != null) Layered(penguin.root);
        }

        IEnumerable<Actor> Everybody() { yield return host; foreach (var g in guests) yield return g; }

        static void Layered(Transform all) { foreach (var t in all.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Layer; }

        /// <summary>A citizen of a people, always the same one in the same film.</summary>
        static WandererLook Thought(string id, string people)
        {
            Enum.TryParse(people, out Species species);
            float H(string key) => Residents.Hash($"{key}|{id}");
            int Roll(Array options, string key) => options == null || options.Length == 0 ? 0 : Mathf.Min((int)(H(key) * options.Length), options.Length - 1);
            var look = new WandererLook { species = species, gender = H("gender") < 0.5f ? Gender.Male : Gender.Female, build = H("build") < 0.5f ? 0 : 1, beard = H("beard") < 0.5f };
            var entry = catalog[species];
            look.skin = Roll(entry.skin, "skin"); look.hair = Roll(entry.hair, "hair"); look.armour = Roll(entry.armour, "armour"); look.trim = Roll(entry.trim, "trim"); look.visor = Roll(entry.visor, "visor");
            var wardrobe = entry.WardrobeFor(look);
            look.outfit = Roll(wardrobe.outfits, "outfit"); look.face = Roll(wardrobe.faces, "face"); look.hairStyle = Roll(wardrobe.hair, "style");
            return look;
        }

        // ------------------------------------------------------------ every frame

        void LateUpdate()
        {
            if (coming != null && coming.isDone) Arrive();
            if (owner == null) { Develop(); return; }
            eye.targetTexture = picture;
            eye.enabled = Ready;
            if (Ready) Play(Mathf.Min(Time.unscaledDeltaTime, 0.05f));
        }

        /// <summary>One still at a time, and only while no film runs.</summary>
        void Develop()
        {
            eye.enabled = false;
            if (waiting.Count == 0 || coming != null) return;
            var (next, into) = waiting.Dequeue();
            if (into == null) return;
            if (film != next) Cast(next);
            if (!Ready) return;
            time = FilmActing.Best(film);
            said = null;
            Play(0.02f);
            eye.targetTexture = into;
            eye.enabled = true;     // for this frame. The next one turns it off again.
        }

        void Play(float dt)
        {
            var m = FilmMoment.Of(film, time);
            Move(host, FilmActing.Host(film.scene, m), dt);
            for (int i = 0; i < guests.Count; i++) Move(guests[i], FilmActing.Guest(film.scene, i, film.guests[i], m), dt);
            Talk(m);
            for (int i = 0; i < rats.Count; i++)
            {
                var r = rats[i];
                var (at, heading, speed, sit) = FilmActing.Rat(i, m);
                r.at = set.TransformPoint(at);
                r.heading = Mathf.LerpAngle(r.heading, heading, 1f - Mathf.Exp(-dt * 12f));
                r.speed = speed;
                r.stance.sit = r.sitting = sit;
                r.bowing = sit > 0.5f ? 0.2f : 0f;
                r.Pose(dt, true);
            }
            if (penguin != null)
            {
                penguin.at = set.TransformPoint(new Vector3(1.95f, 0f, -0.55f));
                penguin.heading = -62f + 10f * Mathf.Sin(m.time * 0.5f);
                penguin.bowing = m.line == m.lines - 2 ? 0.6f : 0f;
                penguin.Pose(dt, true);
            }
            if (film.scene == "fishing") Fish(m);

            var shot = FilmActing.Camera(film.scene, m);
            var shake = shot.shake > 0f && !GameSettings.ReducedMotion ? new Vector3(Mathf.PerlinNoise(m.time * 7f, 0.3f) - 0.5f, Mathf.PerlinNoise(0.7f, m.time * 7f) - 0.5f, 0f) * 0.035f : Vector3.zero;
            eye.transform.position = set.TransformPoint(shot.eye + shake);
            eye.transform.rotation = Quaternion.LookRotation(set.TransformPoint(shot.at) - eye.transform.position, Vector3.up);
            eye.fieldOfView = shot.angle;
            eye.backgroundColor = FilmSets.Sky(film);
            sun.transform.rotation = Quaternion.LookRotation(FilmSets.Indoors(film.scene) ? new Vector3(-0.42f, -0.62f, -0.78f) : new Vector3(-0.62f, -0.66f, -0.60f));
            sun.color = FilmSets.Indoors(film.scene) ? new Color(1f, 0.93f, 0.84f) : new Color(1f, 0.96f, 0.90f);
            sun.intensity = film.scene == "inspection" ? 0.85f : FilmSets.Indoors(film.scene) ? 1.0f : 1.25f;
            FaceMotion.Filmed = eye.transform;
        }

        void Move(Actor a, Part p, float dt)
        {
            bool left = a.star != null && a.star.lefty;
            if (left) p = Mirrored(p);
            if (a.star != null) { p.left.much *= a.star.reachLeft; p.right.much *= a.star.reachRight; }
            var b = a.body;
            b.ground = set.TransformPoint(p.at);
            b.yaw = p.yaw; b.headYaw = p.headYaw; b.headPitch = p.headPitch; b.hunch = p.hunch; b.sway = p.sway; b.greet = p.greet; b.cheer = p.cheer;
            b.leftArm = p.left; b.rightArm = p.right;
            b.Pose(dt);
            string tool = p.tool ?? "";
            if (tool != a.holds)
            {
                a.holds = tool;
                if (a.tool != null) Destroy(a.tool.gameObject);
                a.tool = null;
                if (tool.Length > 0)
                {
                    a.tool = new GameObject("Tool") { layer = Layer }.transform;
                    a.tool.SetParent(b.transform, false);
                    var pen = new Pen();
                    FilmSets.Tool(pen, tool);
                    Shown.Under(a.tool, pen, "Tool");
                }
            }
            if (a.tool == null) return;
            a.tool.localScale = Vector3.one * a.size;
            a.tool.SetPositionAndRotation(b.PalmOf(left ? "L" : "R", a.star != null ? a.star.grip : new Vector3(0f, -0.6f, 0f)), b.transform.rotation * Quaternion.LookRotation(p.points, Quaternion.AngleAxis(-90f, Vector3.right) * p.points));
        }

        /// <summary>The same with the other hand. In a kitchen they stand on the other side of the pot.</summary>
        Part Mirrored(Part p)
        {
            (Vector3, Vector3, float) Other((Vector3 upper, Vector3 fore, float much) arm) => (new Vector3(arm.upper.x, -arm.upper.y, -arm.upper.z), new Vector3(arm.fore.x, -arm.fore.y, -arm.fore.z), arm.much);
            (p.left, p.right) = (Other(p.right), Other(p.left));
            p.points.x = -p.points.x;
            if (film.scene == "kitchen") p.at.x += 0.55f;
            return p;
        }

        /// <summary>Lips move to the words on the screen. Nobody can be heard: there are only subtitles.</summary>
        void Talk(in FilmMoment m)
        {
            string words = film.captions.Length > 0 ? film.captions[m.line] : "";
            if (words == said) return;
            said = words;
            host.body.Body.Hush();
            foreach (var g in guests) g.body.Body.Hush();
            if (m.speaker == FilmMoment.Nobody) return;
            var who = m.speaker == FilmMoment.Host ? host : guests[m.speaker];
            who.body.Body.Speak(null, words, Film.Stay(words) * 0.86f);
        }

        /// <summary>The line from the tip of the rod to the water, and whatever comes up on it.</summary>
        void Fish(in FilmMoment m)
        {
            if (host.tool == null) return;
            var tip = set.InverseTransformPoint(host.tool.position + host.tool.forward * (FilmSets.Rod * host.size));
            var water = new Vector3(0.95f + 0.03f * Mathf.Sin(m.time * 1.3f), -0.10f, 0.35f);
            float up = FilmActing.Caught(m);
            var end = Vector3.Lerp(water, tip + new Vector3(0.05f * Mathf.Sin(m.time * 2.4f), -0.62f, 0.05f * Mathf.Cos(m.time * 2.1f)), up);
            line.localPosition = tip;
            line.localRotation = Quaternion.LookRotation(end - tip, Vector3.forward);
            line.localScale = new Vector3(1f, 1f, (end - tip).magnitude);
            prize.gameObject.SetActive(up > 0.02f && film.prize != "nothing");
            prize.localPosition = end;
            prize.localRotation = Quaternion.Euler(0f, 60f + 40f * Mathf.Sin(m.time * 1.6f), up < 1f || m.line < m.lines - 1 ? 9f * Mathf.Sin(m.time * 11f) : 0f);
        }

        // ------------------------------------------------------------ the light in the studio

        static readonly int StormId = Shader.PropertyToID("_NVStorm"), LampId = Shader.PropertyToID("_NVLamp"), LampColourId = Shader.PropertyToID("_NVLampColor"), DayId = Shader.PropertyToID("_NVDay"),
            FogId = Shader.PropertyToID("_NVFogParams"), HorizonId = Shader.PropertyToID("_NVHorizon"), SunwardId = Shader.PropertyToID("_NVSunward");
        static readonly int[] Kept = { StormId, LampId, LampColourId, DayId, FogId, HorizonId, SunwardId };
        readonly Vector4[] keep = new Vector4[Kept.Length];
        SphericalHarmonicsL2 around;
        AmbientMode mode;
        bool lit;

        /// <summary>For this one camera the storm outside stands still and the sun hands over to the lamp of the studio.</summary>
        void Before(ScriptableRenderContext _, Camera which)
        {
            if (which != eye || film == null || lit) return;
            lit = true;
            outside.Clear();
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l != sun && l.enabled && l.type == LightType.Directional) { outside.Add(l); l.enabled = false; }
            sun.enabled = true;
            for (int i = 0; i < Kept.Length; i++) keep[i] = Shader.GetGlobalVector(Kept[i]);
            around = RenderSettings.ambientProbe; mode = RenderSettings.ambientMode;
            bool inside = FilmSets.Indoors(film.scene);
            Color sky = FilmSets.Sky(film).linear;
            Shader.SetGlobalVector(StormId, Vector4.zero);
            Shader.SetGlobalVector(DayId, new Vector4(1f, 0.6f, 0f, 0.3f));
            var lamp = set != null ? set.TransformPoint(new Vector3(0.1f, 2.45f, -0.4f)) : transform.position;
            Shader.SetGlobalVector(LampId, new Vector4(lamp.x, lamp.y, lamp.z, 6f * size));
            Shader.SetGlobalVector(LampColourId, inside ? new Vector4(1f, 0.70f, 0.40f, 0f) * (0.55f * size * size) : Vector4.zero);
            Shader.SetGlobalVector(FogId, inside ? Vector4.zero : new Vector4(0.028f / size, transform.position.y - 50f, 0f, 5f * size));
            Shader.SetGlobalVector(HorizonId, sky);
            Shader.SetGlobalVector(SunwardId, sky);
            var probe = new SphericalHarmonicsL2();
            Color sides = (inside ? new Color(0.50f, 0.48f, 0.48f) : new Color(0.58f, 0.64f, 0.72f)).linear, above = (inside ? new Color(0.56f, 0.54f, 0.52f) : new Color(0.66f, 0.74f, 0.88f)).linear;
            probe.AddAmbientLight(sides);
            probe.AddDirectionalLight(Vector3.up, above - sides, 1f);
            RenderSettings.ambientMode = AmbientMode.Custom;
            RenderSettings.ambientProbe = probe;
        }

        void After(ScriptableRenderContext _, Camera which) { if (which == eye && lit) Restore(); }

        void Restore()
        {
            lit = false;
            if (sun != null) sun.enabled = false;
            foreach (var l in outside) if (l != null) l.enabled = true;
            for (int i = 0; i < Kept.Length; i++) Shader.SetGlobalVector(Kept[i], keep[i]);
            RenderSettings.ambientMode = mode;
            RenderSettings.ambientProbe = around;
        }
    }
}
