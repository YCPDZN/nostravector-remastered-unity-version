using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The nightmare of Chapter III. The wanderer stands at the window of the ship, high over the Earth, when it takes hold of them: what
    /// their people have never got over, cut hard from one memory to the next. Then Orion and Nico have them back. What is dreamt is
    /// written in Resources/Nightmare, one file for each species; NightmareFile.cs says how. Words and voices are from the browser game.
    /// Space or a click moves a line along; Esc skips the nightmare, and once more what comes after it.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(600)]        // before FaceMotion, which follows the head
    public class NightmareDirector : MonoBehaviour
    {
        /// <summary>The scene, and the chapter it belongs to.</summary>
        public const string Here = "Nightmare";
        const int Chapter = 3;

        /// <summary>Tools > Nostravector > Preview a nightmare: whose it is. Nothing of it is saved.</summary>
        public const string Preview = "Nostravector.NightmarePreview";

        /// <summary>This wanderer still has it before them. Whatever takes them out into space in Chapter III asks, and loads Here.</summary>
        public static bool Due(ExpeditionSave save) => save != null && save.chapter == Chapter && !save.station.nightmare && NightmareFile.Exists(save.look.species);

        [SerializeField] Camera view;
        [SerializeField] Light key;
        [SerializeField] SpeciesCatalog catalog;
        [SerializeField] Nostrapedia files;
        [SerializeField] AudioClip theme;
        [SerializeField] string menuScene = "MainMenu";

        /// <summary>The cards, and the flash of a cut. A nightmare can have others.</summary>
        Color ink = new Color(0.86f, 0.13f, 0.09f), flare = new Color(1f, 0.16f, 0.07f);
        static readonly Color Fire = new Color(0.42f, 1f, 0.10f), Falling = new Color(1f, 0.10f, 0.16f);
        static readonly int StarsId = Shader.PropertyToID("_Stars");
        const float Knees = 0.45f, Fallen = 0.75f;

        /// <summary>Somebody in the nightmare.</summary>
        class Part
        {
            public NightmareFile.Role role;
            public PrologueActor actor;
            public NightmareFile.Place place;
            public bool falling, speaking;
            /// <summary>Whom their blow is meant for, what becomes of them, and how long it has been on its way.</summary>
            public string whom, then;
            public float swinging, seed;
            /// <summary>How far their arms have come to where the shot wants them. Seconds that they have been laughing. Seconds since they fell out of the sky, or below 0.</summary>
            public float gesture, laughing, landing = -1f;
            public Transform crown;
        }

        ExpeditionSave save;
        bool rehearsal, next, skip;
        PrologueView ui;
        NightmareFile file;
        readonly Dictionary<string, Part> parts = new Dictionary<string, Part>();
        readonly Dictionary<string, Transform> sets = new Dictionary<string, Transform>();
        NightmareSets.Mood mood;
        PrologueActor wanderer, orion, nico;
        Blood blood;
        Motes green, crimson;
        Rift rift;
        string before;
        Color flash;
        Material sky;
        Light rim, other, fill;

        AudioSource voice, effects, score, ring;
        AudioClip heart, swing, thud, smash, gasp, kindle, warp;
        float loudness, louder;

        Volume lens;
        VolumeProfile profile;
        ColorAdjustments grade;
        Vignette edge;
        ChromaticAberration split;

        Action<float> camera_;
        Action<float> stage;
        float time, roll, jolt, red, black = 1f, blackTo = 1f, blackIn = 1f, dreaming, beat, heartRate, nextBeat, lids;
        static float Calm => GameSettings.ReducedMotion ? 0f : 1f;

        // ------------------------------------------------------------ putting it together

        void Start()
        {
            save = SaveSystem.Load();
            // Played on its own in the Editor it leaves the save alone.
            rehearsal = Application.isEditor && Time.time < 1f;
            var whose = save?.look.species ?? Species.Chompy;
#if UNITY_EDITOR
            int chosen = UnityEditor.SessionState.GetInt(Preview, -1);
            UnityEditor.SessionState.EraseInt(Preview);
            if (rehearsal && chosen >= 0) whose = (Species)chosen;
#endif
            if (rehearsal && (save == null || save.look.species != whose)) save = new ExpeditionSave { look = new WandererLook { species = whose } };
            file = NightmareFile.Of(whose);
            if (rehearsal && file == null) file = NightmareFile.Of(Species.Chompy);
            if (file == null) { Leave(); return; }

            Mobile.Fit(GetComponent<UIDocument>(), true);
            ui = new PrologueView(GetComponent<UIDocument>().rootVisualElement);
            ui.Next += () => next = true;
            ui.Skip += () => skip = true;
            ui.FadeColour = Color.black;
            ui.Fade = 1f;

            AudioDirector.Instance?.FadeMusic(0f, 0.8f);
            voice = Source(false); effects = Source(false); score = Source(true); ring = Source(true);
            score.clip = theme;
            ring.clip = Sounds.Ringing();
            heart = Sounds.Heart(); swing = Sounds.Swing(); thud = Sounds.Thud(); smash = Sounds.Smash(); gasp = Sounds.Gasp(false);
            kindle = Sounds.Kindle(true); warp = Sounds.Warp();
            if (ColorUtility.TryParseHtmlString(file.ink, out var c)) ink = c;
            if (ColorUtility.TryParseHtmlString(file.flare, out c)) flare = c;

            sky = new Material(RenderSettings.skybox);
            RenderSettings.skybox = sky;
            rim = VillainMenu.Lamp("Rim", LightType.Spot, Color.white, false, transform);
            other = VillainMenu.Lamp("Other Rim", LightType.Spot, Color.white, false, transform);
            fill = VillainMenu.Lamp("Fill", LightType.Point, Color.white, false, transform);
            fill.range = 5f;
            Lens();
            blood = Blood.Begin(_ => 0f);
            green = Motes.Begin(transform, Fire, 420, "Green fire");
            crimson = Motes.Begin(transform, Falling, 260, "Red fire");

            wanderer = PrologueActor.Cast("The wanderer", save.look, catalog, transform);
            orion = Friend("orion");
            nico = Friend("nico");
            foreach (var role in file.cast) if (!role.spare || !PhoneGraphics.Sparing) Cast(role);
            StartCoroutine(Play());
        }

        void OnDestroy()
        {
            if (sky != null) Destroy(sky);
            if (profile != null) Destroy(profile);
        }

        AudioSource Source(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.volume = 0f;
            return source;
        }

        PrologueActor Friend(string id)
        {
            var known = CompanionFile.Get(id);
            var actor = PrologueActor.Cast(known.name, known.Look(catalog), catalog, transform);
            actor.gameObject.SetActive(false);
            return actor;
        }

        void Cast(NightmareFile.Role role)
        {
            PrologueActor actor;
            if (role.file.Length > 0)
            {
                WandererBody model = null;
                foreach (var section in files.sections) foreach (var entry in section.entries) if (entry.id == role.file) model = entry.body;
                // Somebody whose model is missing is left out, and the rest goes on without them.
                if (model == null) { Debug.LogWarning($"The nightmare has nobody for \"{role.file}\". Rebuild the Nostrapedia."); return; }
                actor = PrologueActor.Cast(role.who, model, transform, body => body.EmptyHands());
                if (actor.Body.Painted) actor.Body.LetLimbsPart();
            }
            else
            {
                Enum.TryParse(role.species, out Species kind);
                var look = new WandererLook { species = kind, gender = role.female ? Gender.Female : Gender.Male, beard = role.beard, hair = role.hair, skin = role.skin };
                actor = PrologueActor.Cast(role.who.Length > 0 ? role.who : role.id, look, catalog, transform);
                if (ColorUtility.TryParseHtmlString(role.armour, out var cloth) && ColorUtility.TryParseHtmlString(role.trim, out var hem)) actor.Body.Dye(cloth, hem);
                actor.Body.WearCape(false);
            }
            if (role.arms.Length > 0) actor.Wield(role.arms);
            Transform crown = null;
            if (ColorUtility.TryParseHtmlString(role.crown, out var gold)) crown = Crown(actor, gold);
            actor.gameObject.SetActive(false);
            parts[role.id] = new Part { role = role, actor = actor, crown = crown, seed = parts.Count * 7.3f + 1f };
        }

        /// <summary>Seven points on a band, around the horns of an Oilkoumene.</summary>
        static Transform Crown(PrologueActor who, Color gold)
        {
            who.AtRest();
            float size = who.Body.Height / 2.3f;
            var crown = new GameObject("Crown") { layer = who.gameObject.layer }.transform;
            var pen = new Pen();
            NightmareSets.DrawCrown(pen, gold);
            Shown.Under(crown, pen, "Crown");
            crown.localScale = Vector3.one * size;
            crown.SetPositionAndRotation(who.Head.position + who.transform.rotation * (NightmareSets.CrownAt * size), who.transform.rotation * Quaternion.Euler(-9f, 0f, 0f));
            crown.SetParent(who.Head, true);
            return crown;
        }

        void Lens()
        {
            lens = gameObject.AddComponent<Volume>();
            lens.isGlobal = true;
            lens.priority = 40f;
            lens.weight = 0f;
            lens.profile = profile = ScriptableObject.CreateInstance<VolumeProfile>();
            grade = profile.Add<ColorAdjustments>();
            grade.colorFilter.Override(ColorUtility.TryParseHtmlString(file.tint, out var seen) ? seen : new Color(1f, 0.86f, 0.74f));
            grade.contrast.Override(24f);
            grade.saturation.Override(4f);
            grade.postExposure.Override(0.35f);
            edge = profile.Add<Vignette>();
            edge.color.Override(new Color(0.05f, 0.004f, 0.004f));
            edge.smoothness.Override(0.55f);
            edge.intensity.Override(0.4f);
            split = profile.Add<ChromaticAberration>();
            split.intensity.Override(0f);
            var grain = profile.Add<FilmGrain>();
            grain.type.Override(FilmGrainLookup.Medium1);
            grain.intensity.Override(0.42f);
        }

        // ------------------------------------------------------------ from the window to the window

        IEnumerator Play()
        {
            ui.Letterbox(true);
            ui.Hint(true, "Skip");
            yield return Taken();
            if (!skip) yield return Title();
            foreach (var shot in file.shots)
            {
                if (skip) break;
                yield return Remember(shot);
            }
            yield return Black();
            skip = false;
            yield return Woken();
            Finish();
        }

        void Finish()
        {
            if (!rehearsal)
            {
                save.station.nightmare = true;
                SaveSystem.Write(save);
            }
            Leave();
        }

        void Leave()
        {
            AudioDirector.Instance?.FadeMusic(1f, 2f);
            SceneManager.LoadScene(rehearsal || save == null ? menuScene : SaveSystem.SceneFor(save));
        }

        static readonly Vector3 Window = new Vector3(0.25f, 0f, 1.35f);

        /// <summary>High over the Earth, and quiet, until it is not.</summary>
        IEnumerator Taken()
        {
            Enter(NightmareSets.Cabin);
            var w = wanderer;
            w.gameObject.SetActive(true);
            w.ground = Window;
            float size = w.Body.Height / 1.85f, big = Big(w);
            stage = dt => { w.pace = 0f; w.headPitch = 5f; w.headYaw = 6f * Mathf.Sin(time * 0.4f); w.Pose(dt); };
            Fade(0f, 2.2f);
            Glide(new Vector3(-1.15f, 1.72f, -1.9f), new Vector3(-0.95f, 1.70f, -1.4f), new Vector3(0.75f, 1.45f * size, 3f), 46f, 5.2f);
            yield return Wait(4.6f);
            if (skip) yield break;

            // It gets hold of them. The camera is outside, where only the Earth is.
            ring.Play();
            float gasped = 0.4f;
            bool down = false;
            time = 0f;
            stage = dt =>
            {
                float k = Part_(time, 2.5f, 2.8f), push = Mathf.Clamp01(time / 4.2f);
                w.pace = -1f;
                w.yaw = 0f;
                float hands = Mathf.SmoothStep(0f, 1f, Part_(time, 0.5f, 1.3f));
                w.leftArm = (new Vector3(-122f, 0f, -34f), new Vector3(-128f, 0f, 0f), hands);
                w.rightArm = (new Vector3(-122f, 0f, 34f), new Vector3(-128f, 0f, 0f), hands);
                w.collapse = Knees * k;
                w.hunch = 6f + 14f * push + Mathf.Sin(time * 31f) * 1.5f * hands * Calm;
                w.sway = Mathf.Sin(time * 27f) * 1.5f * hands * Calm;
                w.headPitch = Mathf.Lerp(6f + 10f * push, -6f, big);
                w.headYaw = 0f;
                heartRate = 1.6f + time * 0.4f;
                dreaming = 0.75f * push;
                ring.volume = 0.12f * push * Loud;
                if (k >= 1f && !down) { down = true; Sound(thud, 0.8f); jolt = 0.5f; }
                if (time > gasped) { gasped += 0.85f; Sound(gasp, 0.35f); }
                w.Pose(dt);
            };
            // The big ones need more room before the window.
            Glide(Vector3.Lerp(new Vector3(0.95f, 1.45f * size, 2.62f), new Vector3(1.55f, 1.95f, 2.60f), big), Vector3.Lerp(new Vector3(0.62f, 1.10f * size, 2.5f), new Vector3(1.40f, 1.50f, 2.55f), big),
                Window + new Vector3(0f, 1.38f * size, 0f), 44f + 16f * big, 4.2f, Window + new Vector3(0f, Mathf.Lerp(0.95f * size, 1.36f, big), 0f));
            yield return Wait(4.2f);
        }

        /// <summary>1 for a head taller than everybody else, or more.</summary>
        static float Big(PrologueActor who) => Mathf.InverseLerp(1.08f, 1.24f, who.Body.Height / 1.85f);

        IEnumerator Title()
        {
            Cut(0.4f);
            Darken(true);
            Clear();
            heartRate = 1.6f;
            dreaming = 1f;
            score.time = 0f;
            score.Play();
            louder = 1f;
            ui.Card(file.small, file.big, ink);
            yield return Wait(2.9f);
            ui.Chapter(false);
            yield return Wait(0.7f);
        }

        /// <summary>Everything stops, a long way before anybody is there.</summary>
        IEnumerator Black()
        {
            voice.Stop();
            foreach (var p in parts.Values) p.actor.Body.Hush();
            ui.Hush();
            ui.Chapter(false);
            Sound(thud, 1f);
            Darken(true);
            red = 0f;
            heartRate = 0f;
            loudness = louder = 0f;
            Clear();
            if (!ring.isPlaying) ring.Play();
            ring.volume = 0.12f * Loud;
            skip = false;
            yield return Wait(1.1f);
        }

        IEnumerator Woken()
        {
            PrologueActor w = wanderer, o = orion, n = nico;
            Enter(NightmareSets.Cabin);
            dreaming = 0f;
            roll = 0f;
            foreach (var who in new[] { w, o, n }) { who.gameObject.SetActive(true); who.leftArm.much = who.rightArm.much = 0f; who.sway = 0f; }
            w.ground = Window;
            Vector3 front = Window + new Vector3(0.12f, 0f, -1.25f), beside = Window + new Vector3(-1.15f, 0f, -0.75f);
            float bent = 1f, big = Big(w);
            // Past somebody that broad, or over their head
            Vector3 past = new Vector3(0.42f, 0.22f, 0.05f) * big, over = new Vector3(0.05f, 0.62f, 0.10f) * big;
            PrologueActor speaker = null;
            void Turned(PrologueActor who, Vector3 to) => who.yaw = Mathf.Atan2(to.x - who.ground.x, to.z - who.ground.z) * Mathf.Rad2Deg;
            bool up = false;
            stage = dt =>
            {
                bent = Mathf.MoveTowards(bent, up ? 0f : 1f, dt * 0.55f);
                float down = Mathf.SmoothStep(0f, 1f, bent);
                w.pace = down > 0f ? -1f : 0f;
                w.collapse = Knees * down;
                w.hunch = 14f * down;
                w.headPitch = -10f * down;
                w.headYaw = 0f;
                // They have turned away from the window by then, towards whoever holds them.
                Turned(w, front);
                o.ground = front; n.ground = beside;
                Turned(o, w.ground); Turned(n, w.ground);
                o.pace = n.pace = 0f;
                Nod(o, speaker == o, 3f); Nod(n, speaker == n, 9f);
                o.kneel = down;
                o.hunch += 12f * down;
                n.hunch += 7f * down;
                n.headPitch += 10f * down;
                o.leftArm = (new Vector3(-58f, 0f, 10f), new Vector3(-20f, 0f, 0f), 0.85f * down);
                o.rightArm = (new Vector3(-58f, 0f, -10f), new Vector3(-20f, 0f, 0f), 0.85f * down);
                ring.volume = Mathf.MoveTowards(ring.volume, 0f, dt * 0.03f);
                lids = Mathf.MoveTowards(lids, 0f, dt * 1.6f);
                w.Pose(dt); o.Pose(dt); n.Pose(dt);
            };
            // Through their own eyes, for as long as he shouts.
            lids = 1f;
            Fade(0f, 0.5f);
            jolt = 0.3f;
            camera_ = _ =>
            {
                var eye = w.Head.position + w.transform.forward * 0.16f;
                w.gameObject.SetActive(false);
                Aim(eye, o.Head.position, 44f);
            };
            speaker = o;
            yield return Say("ORION MASCAR", "Hey! HEY! Look at me! Snap out of it!", Resources.Load<AudioClip>("Ferry/Vision_1"), o.Body, 0.5f);
            w.gameObject.SetActive(true);
            for (int i = 0; i < file.wake.Length && !skip; i++)
            {
                var line = file.wake[i];
                bool his = line.who == "orion", last = i == file.wake.Length - 1;
                speaker = his ? o : n;
                var listener = w;
                if (last) up = true;
                if (last) Glide(new Vector3(-1.05f, 1.62f, -2.7f), new Vector3(-0.85f, 1.60f, -2.2f), Window + new Vector3(0.35f, 1.25f, 0f), 46f, 7f);
                else if (his) Glide(Window + new Vector3(0.85f, 1.30f, 0.35f) + past, Window + new Vector3(0.72f, 1.30f, 0.22f) + past, front + new Vector3(0f, 1.18f, 0f), 38f, 5f);
                else Glide(Window + new Vector3(0.62f, 1.55f, 0.75f) + over, Window + new Vector3(0.48f, 1.55f, 0.60f) + over, beside + new Vector3(0f, 1.52f, 0f), 34f, 5f);
                yield return Say(his ? "ORION MASCAR" : "NICO", line.text, Resources.Load<AudioClip>("Nightmare/" + line.clip), speaker.Body, last ? 1.2f : 0.5f);
            }
            speaker = null;
            ui.Hush();
            ui.Hint(false);
            if (!skip) yield return Wait(1.4f);
            float close = skip ? 0.4f : 1.8f;
            skip = false;
            Fade(1f, close);
            yield return Wait(close + 0.1f);
        }

        // ------------------------------------------------------------ one memory

        IEnumerator Remember(NightmareFile.Shot shot)
        {
            bool same = file.gentle && shot.set == before;
            before = shot.set;
            Enter(shot.set);
            Clear();
            bool card = shot.big.Length > 0;
            if (card) ui.Card(shot.small, shot.big, ink); else ui.Chapter(false);
            foreach (var place in shot.place) if (parts.TryGetValue(place.id, out var p)) Put(p, place);
            float length = shot.lines.Length == 0 ? shot.seconds : 0f;
            var clips = new AudioClip[shot.lines.Length];
            for (int i = 0; i < clips.Length; i++) { clips[i] = Resources.Load<AudioClip>("Nightmare/" + shot.lines[i].clip); length += Length(clips[i], shot.lines[i].text) + shot.lines[i].pause; }
            stage = dt => { foreach (var p in parts.Values) if (p.actor.gameObject.activeSelf) Act(p, dt); };
            Glide(shot.From, shot.To, shot.At, shot.angle, length);
            roll = shot.roll * Calm;
            Darken(false);
            if (same) { Sound(swing, 0.16f); jolt = 0.12f; red = 0f; }
            else Cut(0.35f);
            heartRate = file.gentle ? 1.1f : 1.62f;
            dreaming = 1f;

            if (shot.lines.Length == 0)
            {
                var acts = (NightmareFile.Act[])shot.acts.Clone();
                Array.Sort(acts, (a, b) => a.at.CompareTo(b.at));
                int did = 0;
                bool shown = card;
                for (float t = 0f; t < shot.seconds && !skip; t += Time.deltaTime)
                {
                    // Whoever has read the card may go on. What happens is seen to its end.
                    if (next && acts.Length == 0 && t > 0.6f) break;
                    next = false;
                    while (did < acts.Length && t >= acts[did].at) Do(acts[did++]);
                    if (shown && t > shot.seconds - 0.9f) { shown = false; ui.Chapter(false); }
                    yield return null;
                }
                ui.Chapter(false);
                yield break;
            }

            for (int i = 0; i < shot.lines.Length && !skip; i++)
            {
                var line = shot.lines[i];
                parts.TryGetValue(line.who, out var speaker);
                int n = i, done = 0;
                var due = Array.FindAll(shot.acts, a => a.line == n);
                Array.Sort(due, (a, b) => a.at.CompareTo(b.at));
                if (speaker != null) speaker.speaking = true;
                yield return Say(speaker?.role.who ?? "", line.text, clips[i], speaker?.actor.Body, line.pause, t =>
                {
                    while (done < due.Length && t >= due[done].at) Do(due[done++]);
                    if (line.loud) jolt = Mathf.Max(jolt, 0.14f + 0.10f * Mathf.PerlinNoise(t * 9f, 3f));
                });
                if (speaker != null) speaker.speaking = false;
                // Whoever hurries the words along still sees what happens.
                if (done < due.Length && !skip)
                {
                    while (done < due.Length) Do(due[done++]);
                    yield return Wait(1.1f);
                }
            }
        }

        void Put(Part p, NightmareFile.Place place)
        {
            var a = p.actor;
            p.place = place;
            p.falling = p.speaking = false;
            p.whom = null;
            p.gesture = 0f;
            p.laughing = 0f;
            p.landing = -1f;
            if (p.role.arms.Length > 0) a.Wield(place.bare ? null : p.role.arms);
            a.leftArm.much = a.rightArm.much = 0f;
            a.Calm();
            a.ground = new Vector3(place.x, place.y, place.z);
            a.yaw = place.yaw;
            a.kneel = place.pose == "kneel" ? 1f : 0f;
            a.aloft = place.pose == "aloft" ? 1f : 0f;
            a.collapse = place.pose == "knees" ? Knees : place.pose == "down" ? 1f : 0f;
            a.pace = a.collapse > 0f ? -1f : 0f;
            a.Body.Bleed(Vector3.zero, 0f);
            // Somebody who is still in the sky comes when they land.
            a.gameObject.SetActive(place.pose != "sky");
            if (place.pose != "down") return;
            a.Pose(0f);
            var under = a.Bone("Chest").position;
            blood.Pool(new Vector3(under.x, 0.03f, under.z), 1.7f, 0.05f);
        }

        void Act(Part p, float dt)
        {
            var a = p.actor;
            var place = p.place;
            if (place.speed > 0f && a.collapse <= 0f)
            {
                var goal = new Vector3(place.toX, place.y, place.toZ);
                a.ground = Vector3.MoveTowards(a.ground, goal, place.speed * dt);
                a.pace = (goal - a.ground).sqrMagnitude > 1e-4f ? place.speed : 0f;
            }
            if (p.falling)
            {
                float goal = p.then == "knees" ? Knees : 1f, before = a.collapse;
                a.pace = -1f;
                a.collapse = Mathf.MoveTowards(a.collapse, goal, dt / Fallen * (goal > Knees ? 1f : 0.8f));
                // The blow turns them, so they come to lie beside whoever dealt it and not on top of them.
                if (goal > Knees) a.yaw = place.yaw + 78f * Mathf.SmoothStep(0f, 1f, a.collapse);
                if (a.collapse >= goal && before < goal)
                {
                    Sound(thud, 0.7f);
                    jolt = Mathf.Max(jolt, 0.25f);
                    var under = a.Bone("Chest").position;
                    blood.Pool(new Vector3(under.x, 0.03f, under.z), goal > Knees ? 1.9f : 0.8f, 5f);
                }
            }
            if (a.collapse >= 1f) { a.hunch = a.sway = 0f; a.headPitch = a.headYaw = 0f; }
            else
            {
                Nod(a, p.speaking, p.seed);
                a.hunch += place.hunch;
                a.headPitch += place.pitch;
                a.headYaw += place.turn;
            }
            Gesture(p, dt);
            if (p.laughing > 0f)
            {
                // Their head goes back, and it shakes all of them.
                p.laughing += dt;
                float much = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(p.laughing * 2.5f)), shake = Mathf.Sin(p.laughing * 21f) * Mathf.Clamp01(1.2f + Mathf.Sin(p.laughing * 3.1f));
                a.headPitch += (-17f + shake * 2.6f) * much;
                a.hunch += (-6f + shake * 1.7f) * much;
                a.Body.Possess(much * (0.45f + 0.35f * shake), false);
            }
            if (p.landing >= 0f)
            {
                const float Drop = 0.42f;
                float was = p.landing;
                p.landing += dt;
                float k = Mathf.Clamp01(p.landing / Drop);
                a.ground = new Vector3(place.x, place.y + 34f * (1f - k), place.z);
                a.pace = 0f;
                a.kneel = p.landing < 1.1f ? 1f : 1f - Mathf.SmoothStep(0f, 1f, (p.landing - 1.1f) / 1.3f);
                a.headPitch += 16f * a.kneel;
                if (k < 1f) crimson.Burst(a.ground + new Vector3(0f, 1.5f, 0f), 6, 1.2f, 0.7f, 0.07f, 0.8f);
                if (was < Drop && k >= 1f)
                {
                    Sound(smash, 1f); Sound(thud, 1f);
                    jolt = 1f;
                    red = Mathf.Max(red, 0.35f * Calm);
                    flash = Falling;
                    crimson.Burst(a.ground + new Vector3(0f, 0.15f, 0f), 130, 9f, 1.3f, 0.06f, 0.5f);
                }
            }
            a.Pose(dt);
            if (p.falling) a.Body.Bleed(a.Bone("Chest").position, 0.24f);
            if (p.whom == null) return;
            // The arm says when it lands. Somebody who has no arm to strike with is not waited for.
            p.swinging += dt;
            if (a.Struck || p.swinging > 0.9f) Land(p);
        }

        /// <summary>What their arms are doing while they talk. Upper arm and forearm, the left one mirrored.</summary>
        void Gesture(Part p, float dt)
        {
            if (p.place.pose != "offer" && p.place.pose != "spread" && p.place.pose != "point") return;
            var a = p.actor;
            p.gesture = Mathf.MoveTowards(p.gesture, 1f, dt / 0.9f);
            float k = Mathf.SmoothStep(0f, 1f, p.gesture), t = Time.time + p.seed, small = Mathf.Sin(t * 1.3f) * 3f + (p.speaking ? Mathf.Sin(t * 3.7f) * 3f : 0f);
            if (p.place.pose == "spread")
            {
                a.leftArm = (new Vector3(-22f + small, 0f, -58f), new Vector3(-26f, 0f, -10f), k);
                a.rightArm = (new Vector3(-22f - small, 0f, 58f), new Vector3(-26f, 0f, 10f), k);
            }
            else if (p.place.pose == "offer")
            {
                a.leftArm = (new Vector3(-34f + small, 0f, -20f), new Vector3(-58f - small, 0f, -14f), k);
                a.rightArm = (new Vector3(-8f, 0f, 14f), new Vector3(-22f, 0f, 0f), k);
            }
            else a.leftArm = (new Vector3(-84f + small * 0.4f, 0f, -6f), new Vector3(-8f, 0f, 0f), k);
        }

        void Do(NightmareFile.Act act)
        {
            if (act.act == "open" || act.act == "shut")
            {
                if (rift == null) return;
                rift.opened = act.act == "open";
                Sound(warp, 0.7f);
                if (!rift.opened) Swallow(NightmareSets.RiftAt, 0.4f);
                return;
            }
            if (!parts.TryGetValue(act.who, out var one)) return;
            if (act.act == "land") { one.actor.gameObject.SetActive(true); one.landing = 0f; Sound(warp, 0.8f); return; }
            if (!one.actor.gameObject.activeSelf) return;
            if (act.act == "laugh") { one.laughing = 0.001f; return; }
            if (act.act == "fire")
            {
                Swallow(one.actor.Bone("Chest").position, 0.75f);
                one.actor.Body.Hush();
                one.actor.gameObject.SetActive(false);
                return;
            }
            if (act.act != "strike" || !parts.TryGetValue(act.who, out var p) || !p.actor.gameObject.activeSelf) return;
            p.whom = act.whom;
            p.then = act.then;
            p.swinging = 0f;
            p.actor.Attack();
        }

        /// <summary>Green fire, and nobody where it was.</summary>
        void Swallow(Vector3 where, float bright)
        {
            Sound(kindle, 1f); Sound(swing, 0.8f);
            green.Burst(where, 190, 7.5f, 1.8f, 0.075f, 1.1f);
            jolt = Mathf.Max(jolt, 0.4f);
            red = Mathf.Max(red, bright * Calm);
            flash = Fire;
        }

        void Land(Part p)
        {
            string whom = p.whom;
            p.whom = null;
            Sound(swing, 0.9f);
            if (whom == "floor")
            {
                Sound(smash, 0.7f);
                jolt = 0.7f;
                red = Mathf.Max(red, 0.18f * Calm);
                flash = flare;
                return;
            }
            Sound(thud, 1f);
            jolt = 0.9f;
            red = Mathf.Max(red, 0.55f * Calm);
            flash = flare;
            if (whom == "you") { Darken(true); return; }
            if (!parts.TryGetValue(whom, out var v) || !v.actor.gameObject.activeSelf) return;
            v.falling = true;
            v.then = p.then;
            v.actor.Body.Hush();
            var chest = v.actor.Bone("Chest").position + new Vector3(0f, 0.15f, 0f);
            var way = (v.actor.ground - p.actor.ground).normalized;
            var across = Vector3.Cross(Vector3.up, way);
            blood.Spray(chest, way * 1.4f + across * 1.6f + Vector3.up * 1.5f, 34);
            blood.Spray(chest, way * 0.5f - across * 0.8f + Vector3.up * 0.9f, 16);
        }

        // ------------------------------------------------------------ every frame

        void LateUpdate()
        {
            if (file == null) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            time += dt;
            stage?.Invoke(dt);
            blood.Tick(dt);

            jolt = Mathf.MoveTowards(jolt, 0f, dt * 2.2f);
            red = Mathf.MoveTowards(red, 0f, dt * 2.4f);
            black = Mathf.MoveTowards(black, blackTo, dt / Mathf.Max(blackIn, 0.001f));
            beat = Mathf.MoveTowards(beat, 0f, dt * 4.2f);
            if (heartRate > 0f && (nextBeat -= dt) <= 0f) { nextBeat = 1f / heartRate; beat = 1f; Sound(heart, 0.8f); }
            loudness = Mathf.MoveTowards(loudness, louder, dt / 0.35f);
            float music = GameSettings.Master * GameSettings.Music;
            score.volume = loudness * 0.62f * music * music * (voice.isPlaying ? 0.62f : 1f);

            // One sheet does for both: red while something hits, black for the rest.
            ui.FadeColour = red > 0f && black < 1f ? Color.Lerp(flash, Color.black, black) : Color.black;
            ui.Fade = Mathf.Max(black, red);
            ui.Lids = lids;
            lens.weight = dreaming;
            edge.intensity.Override(0.38f + 0.10f * beat * Mathf.Max(Calm, 0.3f));
            split.intensity.Override(Mathf.Clamp01(0.08f + 0.18f * beat + jolt * 0.7f) * Calm);
            camera_?.Invoke(dt);
        }

        void Glide(Vector3 from, Vector3 to, Vector3 at, float angle, float seconds, Vector3? atLast = null)
        {
            float t = 0f;
            camera_ = dt =>
            {
                t += dt;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / Mathf.Max(seconds, 0.1f)) * 0.5f + 0.25f) * 1.4545f - 0.2273f;
                if (Calm <= 0f) k = 1f;
                Aim(Vector3.Lerp(from, to, k), atLast.HasValue ? Vector3.Lerp(at, atLast.Value, k) : at, angle);
            };
        }

        void Aim(Vector3 from, Vector3 at, float angle)
        {
            float t = Time.time;
            var turn = Quaternion.LookRotation(at - from, Vector3.up) * Quaternion.Euler(0f, 0f, roll);
            // Somebody holds it, and is afraid as well.
            float Noise(float speed, float seed) => Mathf.PerlinNoise(t * speed, seed) - 0.5f;
            float held = (0.5f + 0.9f * dreaming) * Calm, hard = jolt * jolt * 7f * Calm;
            turn *= Quaternion.Euler(Noise(0.9f, 2f) * held + Noise(17f, 5f) * hard, Noise(0.8f, 8f) * held + Noise(16f, 11f) * hard, Noise(0.6f, 14f) * held + Noise(15f, 17f) * hard);
            view.transform.SetPositionAndRotation(from, turn);
            view.fieldOfView = angle;
            Shine(from, at);
        }

        /// <summary>The light goes with the camera, so nobody ever has their face in the dark.</summary>
        void Shine(Vector3 from, Vector3 at)
        {
            var ahead = at - from;
            ahead.y = 0f;
            ahead.Normalize();
            var right = Vector3.Cross(Vector3.up, ahead);
            float s = mood.side * Mathf.Deg2Rad, h = mood.high * Mathf.Deg2Rad;
            key.transform.rotation = Quaternion.LookRotation(ahead * (Mathf.Cos(s) * Mathf.Cos(h)) + right * (Mathf.Sin(s) * Mathf.Cos(h)) + Vector3.down * Mathf.Sin(h));
            var body = new Vector3(at.x, 1.35f, at.z);
            VillainMenu.Rim(rim, body + ahead * 2.6f + right * 1.9f + Vector3.up * 1.7f, body, mood.rims);
            VillainMenu.Rim(other, body + ahead * 2.2f - right * 2.4f + Vector3.up * 1.2f, body, mood.rims * 0.7f);
            fill.transform.position = from + Vector3.up * 0.2f;
            fill.intensity = 0.35f;
        }

        void Enter(string set)
        {
            if (!sets.ContainsKey(set))
            {
                sets[set] = NightmareSets.Build(set, transform);
                if (set == NightmareSets.Rock_) rift = Rift.Begin(sets[set], NightmareSets.RiftAt);
            }
            foreach (var pair in sets) pair.Value.gameObject.SetActive(pair.Key == set);
            mood = NightmareSets.Of(set);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = mood.sky;
            RenderSettings.ambientEquatorColor = mood.middle;
            RenderSettings.ambientGroundColor = mood.ground;
            sky.SetFloat(StarsId, 1.4f * mood.stars);
            key.color = mood.key;
            key.intensity = mood.power;
            rim.color = mood.rim;
            other.color = mood.other;
            fill.color = mood.key;
        }

        /// <summary>Empties the stage.</summary>
        void Clear()
        {
            foreach (var p in parts.Values) { p.actor.gameObject.SetActive(false); p.whom = null; }
            foreach (var who in new[] { wanderer, orion, nico }) who.gameObject.SetActive(false);
            blood.Clean();
            foreach (var p in parts.Values) if (p.laughing > 0f) { p.actor.Body.Possess(0f, false); p.laughing = 0f; }
            green?.Quench();
            crimson?.Quench();
            stage = null;
        }

        /// <summary>From one memory straight into the next.</summary>
        void Cut(float hard)
        {
            Sound(swing, 0.7f);
            Sound(thud, 0.55f);
            jolt = hard;
            red = 0.8f * Calm;
            flash = flare;
        }

        void Darken(bool on) { black = blackTo = on ? 1f : 0f; }
        void Fade(float to, float seconds) { blackTo = to; blackIn = seconds; }

        static void Nod(PrologueActor who, bool talks, float seed)
        {
            float t = Time.time + seed;
            who.headPitch = talks ? Mathf.Sin(t * 6.2f) * 2.6f + 1f : 1.5f;
            who.headYaw = Mathf.Sin(t * 0.6f) * (talks ? 3f : 4f);
            who.hunch = 1.5f + Mathf.Sin(t * 0.8f);
            who.sway = 0f;
        }

        static float Part_(float t, float from, float to) => Mathf.Clamp01((t - from) / (to - from));

        // ------------------------------------------------------------ words and sound

        static float Loud => GameSettings.Master * GameSettings.Effects;
        void Sound(AudioClip clip, float volume) { effects.volume = 1f; effects.PlayOneShot(clip, volume * Loud); }

        IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds && !skip; t += Time.deltaTime) yield return null;
        }

        static float Length(AudioClip clip, string text) => clip != null ? clip.length : text.Length * 0.058f + 1.1f;

        IEnumerator Say(string who, string text, AudioClip clip, WandererBody face, float pause, Action<float> each = null)
        {
            float length = Length(clip, text), rate = Mathf.Clamp(length * 0.82f / text.Length, 0.012f, 0.055f);
            if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
            if (face != null) face.Speak(voice, text, length);
            ui.Speak(who);
            next = false;
            for (float t = 0f; t < length + pause && !skip; t += Time.deltaTime)
            {
                if (next)
                {
                    next = false;
                    if (t >= text.Length * rate) break;
                    t = text.Length * rate;
                }
                ui.Type(text, (int)(t / rate));
                each?.Invoke(t);
                yield return null;
            }
            voice.Stop();
            if (face != null) face.Hush();
            ui.Hush();
        }
    }
}
