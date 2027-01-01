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
    public partial class NightmareDirector : MonoBehaviour
    {
        /// <summary>The scene, and the chapter it belongs to.</summary>
        public const string Here = "Nightmare";
        const int Chapter = 3;

        /// <summary>Tools > Nostravector > Preview a nightmare: whose it is. Nothing of it is saved.</summary>
        public const string Preview = "Nostravector.NightmarePreview";
        /// <summary>And the place it starts in, for whoever only wants to see the second half. Empty for all of it.</summary>
        public const string PreviewFrom = Preview + ".From";
        string from = "";
        /// <summary>What to show instead of a nightmare: the name of a file in Resources/Nightmare. Whoever loads this scene for it sets it first, and it is asked once.</summary>
        public static string Showing;
        /// <summary>The same for Tools > Nostravector.</summary>
        public const string PreviewFilm = Preview + ".Film";
        /// <summary>Somebody who only looks wants to see it with Orion Mascar among the Catharsis.</summary>
        public const string PreviewFallen = Preview + ".Fallen";
        /// <summary>The trial in the House of Commons, at the end of Chapter II.</summary>
        public const string Trial = "Trial";
        /// <summary>Thomas Hawthorne on Mars, once they have come out of Olympus Mons with Khazglar.</summary>
        public const string Sol = "Sol";
        /// <summary>James Brown is taken out of the Southern Ocean, once they have spoken to Charon and Kizna.</summary>
        public const string Rise = "Rise";
        /// <summary>Alexia Erisconos takes Eris from her sister, once James Brown is beaten. With Nyrexia, if nobody took her along.</summary>
        public const string Coup = "Coup";
        /// <summary>Karribassa burns, ten minutes from now. On the bridge, once Hak Chompjak has told them that Sol has fallen.</summary>
        public const string Vision = "Vision";
        /// <summary>Orion Mascar aboard the Nostra, if his son was killed at the siege of Janira Prime.</summary>
        public const string Grief = "Grief";
        /// <summary>Hawthorne hears that Janira Prime is lost, and Silas Brennan leaves him with everybody who has had enough: once Hak Chompjak has called the War of Restoration.</summary>
        public const string Fracture = "Fracture";
        /// <summary>Vishara and Alexia Erisconos, once the siege of Eris is won.</summary>
        public const string Sister = "Sister";
        /// <summary>How Thomas Hawthorne dies on Mercury, and Sol free after it.</summary>
        public const string End = "End";
        /// <summary>Darius Ancin on the bridge of a black ship, once the Nostra is gone.</summary>
        public const string Betrayal = "Betrayal";
        /// <summary>Where the escape pod comes down, and who finds the wanderer there.</summary>
        public const string Landfall = "Landfall";
        string showing;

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
        static readonly Color Fire = new Color(0.42f, 1f, 0.10f), Falling = new Color(1f, 0.10f, 0.16f), Blast = new Color(1f, 0.48f, 0.16f), Alarm = new Color(1f, 0.08f, 0.05f), White = new Color(1f, 0.95f, 0.86f), Violet_ = new Color(0.63f, 0.44f, 1f);
        static readonly int StarsId = Shader.PropertyToID("_Stars");
        const float Knees = 0.45f, Fallen = 0.75f;

        /// <summary>Somebody in the nightmare.</summary>
        class Part
        {
            public NightmareFile.Role role;
            public PrologueActor actor;
            public float stood = -1f, standsX, standsZ, spread;
            public bool spreads;
            public NightmareFile.Place place;
            public bool falling, speaking;
            /// <summary>Whom their blow is meant for, what becomes of them, and how long it has been on its way.</summary>
            public string whom, then;
            public float swinging, seed;
            /// <summary>How far their arms have come to where the shot wants them. Seconds that they have been laughing. Seconds since they fell out of the sky, or below 0.</summary>
            public float gesture, laughing, landing = -1f;
            /// <summary>How long they laugh, or 0 for as long as the shot takes.</summary>
            public float laughs;
            /// <summary>Seconds since a blow threw them, or below 0, and from where to where. How long they keep up their guard, and an arm that throws or pushes magic.</summary>
            public float thrown = -1f, warding, casting;
            public Vector3 from, to;
            public bool raised;
            public Transform crown;
            /// <summary>What their blade leaves behind it, for a duellist, and whether this blow breaks the ground.</summary>
            public Sweep sweep;
            public bool heavy;
            /// <summary>Seconds since they leapt, or lifted their weapon to bring it down on the ground, or below 0; whom the wave goes to.</summary>
            public float leaping = -1f, slamming = -1f, sliding = -1f, slideIn = 0.4f;
            public string wave;
            /// <summary>Seconds that their blade still binds somebody else's, and until the next blow of a fight in the background. They no longer walk.</summary>
            public float locking, spark, rest;
            public Part bound;
            public bool still;
            /// <summary>An arm goes up, and how far it has come.</summary>
            public bool lifts;
            public float lifted;
            /// <summary>Where they turn to, whether they go down on a knee, and whether what brings them down draws blood.</summary>
            public float? facing;
            public bool bowing, unhurt, rising;
            /// <summary>What they carry in both hands, and the child that somebody holds.</summary>
            public Transform gun, child;
            public Quaternion[] wings;
            public float beating, flap;
            /// <summary>How far they are off the ground, a neck that is bent to one side for a moment, somebody else behind their eyes, and the light of those.</summary>
            public float lift, snap;
            /// <summary>For a ghost: how far he has stepped out of whom, 0 to 1.</summary>
            public float beside;
            public Part haunted;
            public bool possessed;
            public Stare stare;
        }

        ExpeditionSave save;
        bool rehearsal, next, skip;
        PrologueView ui;
        NightmareFile file;
        readonly Dictionary<string, Part> parts = new Dictionary<string, Part>();
        /// <summary>Those who are only heard, and what stands over their lines.</summary>
        readonly Dictionary<string, string> heard = new Dictionary<string, string>(), mouths = new Dictionary<string, string>();
        readonly Dictionary<string, Transform> sets = new Dictionary<string, Transform>();
        NightmareSets.Mood mood;
        PrologueActor wanderer, orion, nico;
        Blood blood;
        Motes green, crimson, gold, violet, ember, arrival;
        Light lava;
        Rift rift;
        Aurora aurora;
        /// <summary>The missiles or the clouds of this place, if it has any, and the stars of Shakhak.</summary>
        Reckoning reckoning;
        Starfall starfall;
        /// <summary>The sea of this place, if it has one that can go away.</summary>
        Tide tide;
        /// <summary>The slab at the edge of the ice, and all that is done there.</summary>
        Revival revival;
        /// <summary>How much of a light that does not go out at once is still in everybody's eyes.</summary>
        float glare;
        /// <summary>The fire of the rift in this place is violet and not green.</summary>
        bool dark;
        NightmareMagic magic;
        AudioClip song;
        string before;
        Color flash;
        Material sky;
        Light rim, other, fill;

        AudioSource voice, effects, score, ring;
        AudioClip heart, swing, thud, smash, gasp, kindle, warp, clash, sear, answer, parry, thunder, roar;
        /// <summary>Real seconds for which time stands still, or nearly, and how fast it goes just now.</summary>
        float held_, slowed, going = 1f, surge;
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
#if UNITY_EDITOR
            // Or at the end of something else that is only looked at (SpaceWar.cs)
            rehearsal |= UnityEditor.SessionState.GetInt(Preview, -1) >= 0;
#endif
            var whose = save?.look.species ?? Species.Chompy;
#if UNITY_EDITOR
            int chosen = UnityEditor.SessionState.GetInt(Preview, -1);
            UnityEditor.SessionState.EraseInt(Preview);
            if (rehearsal && chosen >= 0) from = UnityEditor.SessionState.GetString(PreviewFrom, "");
            UnityEditor.SessionState.EraseString(PreviewFrom);
            if (rehearsal && chosen >= 0) whose = (Species)chosen;
#endif
            if (rehearsal && (save == null || save.look.species != whose)) save = new ExpeditionSave { look = new WandererLook { species = whose } };
            showing = Showing;
            Showing = null;
            bool fallen = Era.OrionTaken(save);
#if UNITY_EDITOR
            fallen |= rehearsal && UnityEditor.SessionState.GetBool(PreviewFallen, false);
            UnityEditor.SessionState.EraseBool(PreviewFallen);
            string shown = UnityEditor.SessionState.GetString(PreviewFilm, "");
            UnityEditor.SessionState.EraseString(PreviewFilm);
            if (rehearsal && shown.Length > 0) showing = shown;
#endif
            file = showing != null ? NightmareFile.Named(showing) : NightmareFile.Of(whose);
            if (rehearsal && file == null) file = NightmareFile.Of(Species.Chompy);
            if (file == null) { Leave(); return; }
            if (save.station?.nyrexia == true) file.Spares(Fate.Nyrexia);
            // What Orion Mascar says about Malia de Toro depends on whether she lives
            file.Needs(id => Ending_ ? Ends_(id) : showing == ToCarax ? id == "orion.taken" ? fallen : Along_(id, fallen) : id == "orion.taken" ? fallen : save.party?.Exists(c => c.id == id) == true || rehearsal || Cutscenes.On && save.station?.company.Contains(id) == true);
            CompanionFile.Kept = save;
            Gathers_crew();
            if (showing == Grief) file.Spares(save.station?.chosenBadly.Contains(Fate.Malia) == true ? "malia.dead" : "malia.lives");
            Tells_two_years();

            Mobile.Fit(GetComponent<UIDocument>(), true);
            Era.Dress(GetComponent<UIDocument>().rootVisualElement, save);
            ui = new PrologueView(GetComponent<UIDocument>().rootVisualElement);
            ui.Next += () => next = true;
            ui.Skip += () => skip = true;
            ui.FadeColour = Color.black;
            ui.Fade = 1f;
            Maps();

            AudioDirector.Instance?.FadeMusic(0f, 0.8f);
            voice = Source(false); effects = Source(false); score = Source(true); ring = Source(true);
            if (file.song.Length > 0) theme = Resources.Load<AudioClip>("Nightmare/" + file.song) ?? theme;
            score.clip = theme;
            ring.clip = Sounds.Ringing();
            heart = Sounds.Heart(); swing = Sounds.Swing(); thud = Sounds.Thud(); smash = Sounds.Smash(); gasp = Sounds.Gasp(false);
            kindle = Sounds.Kindle(true); warp = Sounds.Warp(); clash = Sounds.Clash(); sear = Sounds.Sear(); answer = Sounds.Flash();
            parry = Sounds.Parry(); thunder = Sounds.Gunshot(); roar = Sounds.Roar(0);
            song = file.plain ? null : theme;
            NightmareMagic.Light_ = ColorUtility.TryParseHtmlString(file.lit, out var lit) ? lit : NightmareMagic.Gold;
            NightmareMagic.Dark = ColorUtility.TryParseHtmlString(file.dim, out var dim) ? dim : NightmareMagic.Violet;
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
            if (Ending_ || Array.Exists(file.shots, s => Array.Exists(s.acts, a => a.act == "bolt" || a.act == "beam" || a.act == "light" || a.then == "guard")))
            {
                gold = Motes.Begin(transform, NightmareMagic.Light_, 460, "Sparks of light");
                violet = Motes.Begin(transform, NightmareMagic.Dark, 460, "Sparks of dark");
                ember = Motes.Begin(transform, new Color(1f, 0.44f, 0.12f), 260, "Lava");
                magic = NightmareMagic.Begin(transform);
                if (Array.Exists(file.shots, s => Array.Exists(s.acts, a => a.act == "stars"))) starfall = Starfall.Begin(transform, NightmareMagic.Light_, Landed);
            }

            if (Array.Exists(file.shots, s => Array.Exists(s.acts, a => a.act == "ranks"))) arrival = Motes.Begin(transform, Violet_, 420, "Arrivals");

            Crowd.From(catalog);
            wanderer = PrologueActor.Cast("The wanderer", save.look, catalog, transform);
            orion = Friend("orion");
            nico = Friend("nico");
            foreach (var role in file.cast) if (!role.spare || !PhoneGraphics.Sparing) Cast(role);
            StartCoroutine(Play());
        }

        void OnDestroy()
        {
            Time.timeScale = 1f;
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
            if (role.voice) { heard[role.id] = role.who; if (role.mouth.Length > 0) mouths[role.id] = role.mouth; return; }
            PrologueActor actor;
            if (role.companion.Length > 0)
            {
                // Somebody without a body here is left out, and the rest goes on without them
                var known = CompanionFile.Get(role.companion);
                var look = known?.Look(catalog);
                if (look == null) return;
                actor = PrologueActor.Cast(known.name, look, catalog, transform);
                if (string.IsNullOrEmpty(role.arms)) role.arms = known.arms ?? "";
            }
            else if (role.brennan) actor = JamesMeeting.SilasBrennan(catalog, transform);
            else if (role.self) actor = PrologueActor.Cast(role.id, save.look, catalog, transform);
            else if (role.model.Length > 0)
            {
                var made = Resources.Load<GameObject>("Nightmare/Cast/" + role.model);
                if (made == null || !made.TryGetComponent<WandererBody>(out var body)) { Debug.LogWarning($"The nightmare has no body for \"{role.model}\". Use Tools > Nostravector > Rebuild the war's people."); return; }
                actor = PrologueActor.Cast(role.who, body, transform);
                if (actor.Body.Painted) actor.Body.LetLimbsPart();
            }
            else if (role.file.Length > 0)
            {
                WandererBody model = null;
                foreach (var section in files.sections) foreach (var entry in section.entries) if (entry.id == role.file) model = entry.body;
                // Somebody whose model is missing is left out, and the rest goes on without them.
                if (model == null) { Debug.LogWarning($"The nightmare has nobody for \"{role.file}\". Rebuild the Nostrapedia."); return; }
                actor = PrologueActor.Cast(role.who, model, transform, body => { body.EmptyHands(); if (role.limbs) Supple.Give(body); });
                if (ColorUtility.TryParseHtmlString(role.armour, out var plate) && ColorUtility.TryParseHtmlString(role.trim, out var edging)) actor.Body.Dye(plate, edging);
                if (role.wears.Length > 0) Dress(actor.Body, role.wears);
                if (role.capeless) actor.Body.WearCape(false);
                if (actor.Body.Painted) actor.Body.LetLimbsPart();
            }
            else
            {
                Enum.TryParse(role.species, out Species kind);
                var look = new WandererLook { species = kind, gender = role.female ? Gender.Female : Gender.Male, beard = role.beard, hair = role.hair, skin = role.skin };
                if (role.army.Length > 0) look = catalog.Soldier(role.who.Length > 0 ? role.who : role.id, role.army, role.goggles, look.gender);
                else if (role.outfit.Length > 0)
                {
                    var wardrobe = catalog[kind].WardrobeFor(look);
                    look.outfit = Mathf.Max(0, Array.FindIndex(wardrobe.outfits, o => o.name == role.outfit));
                    look.face = Mathf.Max(0, Array.FindIndex(wardrobe.faces, f => f.name == role.face));
                    look.hairStyle = Mathf.Max(0, Array.FindIndex(wardrobe.hair, h => h.name == role.style));
                }
                actor = PrologueActor.Cast(role.who.Length > 0 ? role.who : role.id, look, catalog, transform);
                if (ColorUtility.TryParseHtmlString(role.armour, out var cloth) && ColorUtility.TryParseHtmlString(role.trim, out var hem)) actor.Body.Dye(cloth, hem);
                bool caped = ColorUtility.TryParseHtmlString(role.cape, out var wool);
                actor.Body.WearCape(caped);
                if (caped)
                {
                    actor.Body.WearCape(Resources.Load<GameObject>("Menu/HawthorneCape").GetComponentInChildren<MeshFilter>(true).sharedMesh);
                    actor.Body.DyeCape(wool);
                }
            }
            if (role.size > 0f && role.size != 1f) actor.transform.localScale *= role.size;
            if (role.arms.Length > 0) actor.Wield(role.arms);
            if (role.shade) actor.Body.Redact(true);
            Transform crown = null;
            if (ColorUtility.TryParseHtmlString(role.crown, out var gold)) crown = Crown(actor, gold, role.seat);
            actor.gameObject.SetActive(false);
            parts[role.id] = new Part { role = role, actor = actor, crown = crown, seed = parts.Count * 7.3f + 1f, gun = Rifle(role.rifle) };
            if (magic != null && ColorUtility.TryParseHtmlString(role.edge, out var edge)) { parts[role.id].sweep = new Sweep(magic.transform, edge); actor.traceless = true; }
        }

        /// <summary>What a soldier carries. Null for everybody else.</summary>
        Transform Rifle(string of)
        {
            if (of.Length == 0) return null;
            var o = new GameObject("Rifle").transform;
            o.SetParent(transform, false);
            o.gameObject.SetActive(false);
            if (catalog.Rifle(of) is GameObject real) { Instantiate(real, o, false); return o; }
            var pen = new Pen();
            NightmareSets.DrawRifle(pen, of == "pact");
            Shown.Under(o, pen, "Rifle");
            return o;
        }

        /// <summary>In somebody else's clothes, who has the same shape.</summary>
        void Dress(WandererBody body, string whose)
        {
            foreach (var section in files.sections)
                foreach (var entry in section.entries)
                {
                    if (entry.id != whose || entry.body == null) continue;
                    var from = entry.body.GetComponentInChildren<SkinnedMeshRenderer>(true);
                    var to = body.GetComponentInChildren<SkinnedMeshRenderer>(true);
                    if (from != null && to != null) to.sharedMaterials = from.sharedMaterials;
                }
        }

        /// <summary>Seven points on a band, around the horns of an Oilkoumene.</summary>
        static Transform Crown(PrologueActor who, Color gold, float[] seat)
        {
            who.AtRest();
            float size = who.Body.Height / 2.3f;
            var crown = new GameObject("Crown") { layer = who.gameObject.layer }.transform;
            var pen = new Pen();
            NightmareSets.DrawCrown(pen, gold);
            Shown.Under(crown, pen, "Crown");
            bool fitted = seat != null && seat.Length > 4;
            crown.localScale = Vector3.one * (fitted ? seat[3] : size);
            crown.SetPositionAndRotation(who.Head.position + who.transform.rotation * (fitted ? new Vector3(seat[0], seat[1], seat[2]) : NightmareSets.CrownAt * size), who.transform.rotation * Quaternion.Euler(fitted ? -seat[4] : -9f, 0f, 0f));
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
            grade.saturation.Override(file.faded);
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
            ui.Letterbox(map == null);
            ui.Hint(true, "Skip");
            int first = from.Length > 0 ? Mathf.Max(0, Array.FindIndex(file.shots, s => s.set == from)) : 0;
            if (first > 0) { score.Play(); louder = 1f; }
            else if (!file.plain)
            {
                // Watched again, it goes straight into the memories
                if (!Cutscenes.On) yield return Taken();
                if (!skip) yield return Title();
            }
            foreach (var shot in file.shots)
            {
                if (first-- > 0) continue;
                if (skip) break;
                yield return Remember(shot);
            }
            if (file.plain)
            {
                // Whoever skips it is where it would have ended.
                louder = 0f;
                voice.Stop();
                ui.Hush();
                ui.Hint(false);
                Fade(1f, 0.6f);
                skip = false;
                yield return Wait(0.8f);
                Finish();
                yield break;
            }
            yield return Black();
            skip = false;
            if (!Cutscenes.On) yield return Woken();
            Finish();
        }

        void Finish()
        {
            if (Ended()) return;
            if (!rehearsal)
            {
                if (showing == Trial) save.station.tried = true;
                else if (showing == Sol) save.station.imperarch = true;
                else if (showing == Rise) save.station.jamesRisen = true;
                else if (showing == Coup) save.station.Usurped();
                else if (showing == Vision) save.station.karrVision = true;
                else if (showing == Grief) save.station.orionGone = true;
                else if (showing == Fracture) save.station.fractured = save.station.noxImperia = true;
                else if (showing == Sister) save.station.erisFree = true;
                else if (showing == End) save.station.hawthorneBeaten = true;
                else if (showing == Betrayal) save.station.betrayed = true;
                else if (showing == Landfall) save.station.landfall = true;
                else if (showing == Slept) save.station.timeSkip = true;
                else if (showing == Zark) { save.station.zarkDream = true; save.station.Meets("zark"); }
                else if (showing == TaroCall) save.station.taroCall = true;
                else if (showing == Taken_) save.station.taken = true;
                else if (showing == ToCarax) { save.station.caraxSeen = save.station.caraxReached = true; }
                else if (showing == Ulmira) { save.station.ulmiraSeen = true; save.station.Meets("draven"); }
                else save.station.nightmare = true;
                SaveSystem.Write(save);
            }
            Leave();
        }

        void Leave()
        {
            if (showing == Landfall && !Cutscenes.On && save != null)
            {
                // One goes over into the other
#if UNITY_EDITOR
                if (rehearsal) { UnityEditor.SessionState.SetInt(Preview, (int)save.look.species); UnityEditor.SessionState.SetString(PreviewFilm, Slept); }
#endif
                Showing = Slept;
                SceneManager.LoadScene(Here);
                return;
            }
            AudioDirector.Instance?.FadeMusic(1f, 2f);
            SceneManager.LoadScene(rehearsal || save == null || Cutscenes.On ? menuScene : SaveSystem.SceneFor(save));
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
            if (ColorUtility.TryParseHtmlString(shot.ink, out var c)) ink = c;
            if (ColorUtility.TryParseHtmlString(shot.flare, out c)) flare = c;
            bool card = shot.big.Length > 0;
            if (card) ui.Card(shot.small, shot.big, ink); else ui.Chapter(false);
            foreach (var place in shot.place) if (parts.TryGetValue(place.id, out var p)) Put(p, place);
            // Whoever comes out of the light later is not there yet.
            foreach (var act in shot.acts) if (act.act == "ranks") foreach (var p in parts.Values) if (Ranked(p, act)) { p.actor.gameObject.SetActive(false); if (p.gun != null) p.gun.gameObject.SetActive(false); }
            if (magic != null && parts.TryGetValue(shot.light, out var blessed)) magic.Shine(() => blessed.actor.ground, true);
            float length = shot.lines.Length == 0 ? shot.seconds : 0f;
            var clips = new AudioClip[shot.lines.Length];
            for (int i = 0; i < clips.Length; i++) { clips[i] = Resources.Load<AudioClip>(shot.lines[i].clip.Contains("/") ? shot.lines[i].clip : "Nightmare/" + shot.lines[i].clip); length += Length(clips[i], shot.lines[i].text) + shot.lines[i].pause; }
            stage = dt => { foreach (var p in parts.Values) if (p.actor.gameObject.activeSelf) Act(p, dt); };
            parts.TryGetValue(shot.follow, out var followed);
            Glide(shot.From, shot.To, shot.At, shot.angle, length, shot.Look, followed, shot.rides);
            if (magic != null) magic.war = shot.storm;
            roll = shot.roll * Calm;
            if (shot.set == NightmareSets.Black) Darken(true); else if (file.plain && black > 0.5f) Fade(0f, 1.1f); else Darken(false);
            if (file.plain) { jolt = red = 0f; }
            else if (same) { Sound(swing, 0.16f); jolt = 0.12f; red = 0f; }
            else Cut(0.35f);
            heartRate = revival != null ? revival.Rate : file.plain ? file.pulse : file.gentle ? 1.1f : 1.62f;
            dreaming = file.plain ? file.haze : 1f;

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

            // The name of a place is gone before the next picture, whoever is still speaking
            if (card) StartCoroutine(After(4.4f, () => ui.Chapter(false)));
            for (int i = 0; i < shot.lines.Length && !skip; i++)
            {
                var line = shot.lines[i];
                // Somebody else may be speaking with their mouth
                bool borrowed = mouths.TryGetValue(line.who, out string mouth);
                parts.TryGetValue(borrowed ? mouth : line.who, out var speaker);
                int n = i, done = 0;
                float said = Length(clips[i], line.text);
                float When(NightmareFile.Act a) => a.after ? said + a.at : a.at;
                var due = Array.FindAll(shot.acts, a => a.line == n);
                Array.Sort(due, (a, b) => When(a).CompareTo(When(b)));
                if (speaker != null) speaker.speaking = true;
                yield return Say((borrowed ? null : speaker?.role.who) ?? (heard.TryGetValue(line.who, out var unseen) ? unseen : ""), line.text, clips[i], speaker?.actor.Body, line.pause, line.turns, t =>
                {
                    while (done < due.Length && t >= When(due[done])) Do(due[done++]);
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
            p.landing = p.thrown = -1f;
            p.warding = p.casting = 0f;
            p.raised = p.heavy = p.still = false;
            p.leaping = p.slamming = p.sliding = -1f;
            p.locking = 0f;
            p.bound = null;
            p.facing = null;
            p.bowing = p.unhurt = p.rising = p.lifts = p.spreads = false;
            p.stood = -1f; p.spread = 0f;
            a.Body.Dozes(false);
            a.seated = 0f;
            p.lifted = 0f;
            a.raise = 0f;
            // Whoever hangs there already does not have to be lifted again
            p.lift = place.pose == "held" ? 0.52f : place.pose == "impaled" ? 0.24f : 0f;
            if (Array.IndexOf(Holds, place.pose) >= 0 && place.pose != "plead" && place.pose != "cower") p.gesture = 1f;
            p.snap = 0f;
            if (p.role.stare.Length > 0 && !p.role.self) { p.possessed = place.possessed; a.Body.Possess(place.possessed ? 0.10f : 0f, place.possessed); }
            if (p.gun != null) p.gun.gameObject.SetActive(!place.bare && place.pose != "sky");
            p.rest = Random.Range(0.1f, 0.9f);
            p.sweep?.End();
            if (p.role.arms.Length > 0) a.Wield(place.bare ? null : p.role.arms);
            a.leftArm.much = a.rightArm.much = 0f;
            a.Calm();
            if (place.haste > 0f) a.haste = place.haste;
            a.airborne = false;
            a.ground = new Vector3(place.x, place.y, place.z);
            a.yaw = place.yaw;
            a.kneel = place.pose == "kneel" ? 1f : 0f;
            a.aloft = place.pose == "aloft" ? 1f : 0f;
            a.collapse = place.pose == "knees" || place.pose == "cradle" || place.pose == "weep" ? Knees : place.pose == "down" ? 1f : 0f;
            Hand_(p, place.pose == "cradle");
            a.supine = place.pose == "back" ? 1f : 0f;
            a.pace = a.collapse > 0f || a.supine > 0f || place.pose == "still" ? -1f : 0f;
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
            if (Slumbers(p, dt)) return;
            if (place.speed > 0f && a.collapse <= 0f && p.thrown < 0f && !p.still)
            {
                var goal = new Vector3(place.toX, place.y, place.toZ);
                a.ground = Vector3.MoveTowards(a.ground, goal, place.speed * dt);
                a.pace = (goal - a.ground).sqrMagnitude > 1e-4f ? place.speed : 0f;
            }
            if (p.facing.HasValue) a.yaw = Mathf.MoveTowardsAngle(a.yaw, p.facing.Value, dt * 270f);
            if (p.bowing) a.kneel = Mathf.MoveTowards(a.kneel, 1f, dt / 0.75f);
            if (p.rising)
            {
                a.kneel = Mathf.MoveTowards(a.kneel, 0f, dt / 1.1f);
                a.collapse = Mathf.MoveTowards(a.collapse, 0f, dt / 1.1f * Knees);
                if (a.supine > 0f)
                {
                    // Up again after they were thrown on their back
                    p.thrown = -1f;
                    a.supine = Mathf.MoveTowards(a.supine, 0f, dt / 1.3f);
                    if (Lordly(p)) a.ground.y = Mathf.MoveTowards(a.ground.y, 0f, dt * 0.3f);
                    if (a.supine <= 0f) Settle(p);
                }
                if (a.collapse <= 0f && a.supine <= 0f && a.pace < 0f) a.pace = 0f;
                if (a.collapse <= 0f && a.kneel <= 0f && a.supine <= 0f) p.rising = false;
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
                    if (!p.unhurt) blood.Pool(new Vector3(under.x, 0.03f, under.z), goal > Knees ? 1.9f : 0.8f, 5f);
                }
            }
            if (a.collapse >= 1f) { a.hunch = a.sway = 0f; a.headPitch = a.headYaw = 0f; }
            else
            {
                Nod(a, p.speaking, p.seed);
                a.hunch += place.hunch;
                a.headPitch += place.pitch;
                a.headYaw += place.turn;
                // The neck, bent to one side the way Sevirrus did it
                if (p.snap > 0f) { float bent = Mathf.Sin(Mathf.Clamp01(p.snap / 0.7f) * Mathf.PI); a.sway += 11f * bent; a.headYaw += 26f * bent; a.headPitch -= 7f * bent; }
            }
            Gesture(p, dt);
            Enthroned(p, dt);
            Bears(p);
            if (p.lifts)
            {
                p.lifted = Mathf.MoveTowards(p.lifted, 1f, dt / 0.26f);
                a.raise = 0f;
                a.rightArm = (new Vector3(-162f, 0f, 9f), new Vector3(-14f, 0f, 0f), Mathf.SmoothStep(0f, 1f, p.lifted));
            }
            bool up = p.raised || place.pose == "aloft";
            a.aloft = Mathf.MoveTowards(a.aloft, up ? 1f : 0f, dt / (up ? 0.32f : 0.14f));
            if (magic != null) Duel(p, dt);
            if (p.warding > 0f && (p.warding -= dt) <= 0f) a.guarding = false;
            if (p.casting > 0f)
            {
                p.casting -= dt;
                float much = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(p.casting * 6f));
                a.leftArm = (new Vector3(-86f, 0f, -4f), new Vector3(-4f, 0f, 0f), much);
                a.hunch += 6f * much;
            }
            if (p.thrown >= 0f)
            {
                const float Air = 0.62f;
                float was = p.thrown;
                p.thrown += dt;
                float k = Mathf.Clamp01(p.thrown / Air);
                a.pace = -1f;
                a.supine = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(k * 1.35f));
                a.ground = Vector3.Lerp(p.from, p.to, 1f - (1f - k) * (1f - k)) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * 0.85f);
                a.leftArm.much = 0f;
                if (was < Air && k >= 1f)
                {
                    Sound(thud, 1f); Sound(smash, 0.55f);
                    jolt = Mathf.Max(jolt, 0.75f);
                    (violet ?? crimson).Burst(a.ground + new Vector3(0f, 0.12f, 0f), 46, 3.6f, 0.9f, 0.035f, 0.8f);
                    magic?.Break(a.ground, false, 4.4f, 9);
                }
            }
            if (p.laughing > 0f)
            {
                // Their head goes back, and it shakes all of them.
                p.laughing += dt;
                float ends = p.laughs > 0f ? Mathf.Clamp01((p.laughs - p.laughing) * 4f) : 1f, much = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(p.laughing * 2.5f)) * ends, shake = Mathf.Sin(p.laughing * 21f) * Mathf.Clamp01(1.2f + Mathf.Sin(p.laughing * 3.1f));
                a.headPitch += (-17f + shake * 2.6f) * much;
                a.hunch += (-6f + shake * 1.7f) * much;
                a.Body.Possess(much * (0.45f + 0.35f * shake), false);
                if (p.laughs > 0f && p.laughing >= p.laughs) { p.laughing = 0f; a.Body.Possess(0f, false); }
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
            if (magic != null && a.Winged && !a.HasLegs && p.thrown < 0f && p.leaping < 0f && a.supine <= 0f) Lord(p, dt); else { revival?.Ready(p.role.id, a, dt); a.Pose(dt); Soars(p); revival?.Settle(p.role.id, a); }
            Carry(p);
            if (p.falling && !p.unhurt) a.Body.Bleed(a.Bone("Chest").position, 0.24f);
            p.sweep?.Follow(a.Palm, a.Fist, p.whom != null || a.Attacking || p.leaping >= 0f, dt);
            if (p.whom == null) return;
            // The arm says when it lands. Somebody who has no arm to strike with is not waited for.
            p.swinging += dt;
            if (a.Struck || p.swinging > (Lordly(p) ? 0.22f : 0.9f)) Land(p);
        }

        /// <summary>What their arms are doing while they talk. Upper arm and forearm, the left one mirrored.</summary>
        void Gesture(Part p, float dt)
        {
            var a = p.actor;
            if (Grips(p, dt)) return;
            if (Array.IndexOf(Gestures, p.place.pose) < 0) { a.raise = p.gun != null && p.gun.gameObject.activeSelf ? 0.45f : 0f; return; }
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
            else if (p.place.pose == "aim")
            {
                // The way the Federation's soldiers hold theirs in The Salt Lantern
                a.raise = k;
                a.leftArm = (new Vector3(-64f, 0f, 26f), new Vector3(-40f, 0f, 0f), k);
                a.hunch += 4f * k;
            }
            else if (p.place.pose == "hug")
            {
                a.leftArm = (new Vector3(-54f + small * 0.5f, 0f, 11f), new Vector3(-46f, 0f, 0f), 1f);
                a.rightArm = (new Vector3(-62f - small * 0.5f, 0f, -11f), new Vector3(-42f, 0f, 0f), 1f);
                a.hunch += 4f;
                a.headPitch += 3f;
            }
            else if (p.place.pose == "rage")
            {
                float shake = Mathf.Sin(t * 30f) * 4.5f * Calm;
                a.leftArm = (new Vector3(-74f + shake, 0f, -20f), new Vector3(-46f, 0f, 0f), k);
                a.rightArm = (new Vector3(-74f - shake, 0f, 20f), new Vector3(-46f, 0f, 0f), k);
                a.hunch += 9f * k;
                a.headPitch -= 5f * k;
            }
            else if (p.place.pose == "clutch")
            {
                // The palm over the eye that is gone. What that hand held is on the ground.
                a.rightArm = (new Vector3(-66f, -3f, -3f), new Vector3(-105f, -42f, 0f), Mathf.Max(k, 0.6f));
                a.hunch += 9f + Mathf.Sin(t * 7f) * 1.2f * Calm;
                a.headPitch += 4f;
            }
            else if (p.place.pose == "weep")
            {
                // On his knees, folded over, with both hands before his eyes
                float sobs = Mathf.Max(0f, Mathf.Sin(t * 5.2f)) * Mathf.Max(0f, Mathf.Sin(t * 0.9f + 0.6f)) * Calm;
                a.leftArm = (new Vector3(-68f, 3f, 3f), new Vector3(-104f, 42f, 0f), 1f);
                a.rightArm = (new Vector3(-68f, -3f, -3f), new Vector3(-104f, -42f, 0f), 1f);
                a.hunch += 17f + 5f * sobs;
                a.headPitch += 15f + 4f * sobs;
                a.sway = Mathf.Sin(t * 0.8f) * 2.2f;
            }
            else if (p.place.pose == "cradle")
            {
                a.leftArm = (new Vector3(-30f, 0f, -4f), new Vector3(-74f, 42f, 0f), 1f);
                a.rightArm = (new Vector3(-26f, 0f, 4f), new Vector3(-72f, -42f, 0f), 1f);
                a.headPitch += 17f;
                a.sway = Mathf.Sin(t * 1.1f) * 1.6f;
            }
            else a.leftArm = (new Vector3(-84f + small * 0.4f, 0f, -6f), new Vector3(-8f, 0f, 0f), k);
        }

        /// <summary>Nobody goes anywhere with their arms around somebody.</summary>
        static void LetGo(Part p)
        {
            if (p.place.pose != "hug") return;
            p.place = p.place.Now(o => o.pose = "");
            p.actor.leftArm.much = p.actor.rightArm.much = 0f;
        }

        static readonly string[] Gestures = { "offer", "spread", "point", "aim", "hug", "rage", "clutch", "cradle", "weep" };

        /// <summary>The child is in their arms, or it is not there.</summary>
        void Hand_(Part p, bool on)
        {
            if (on && p.child == null)
            {
                p.child = new GameObject("Child").transform;
                p.child.SetParent(transform, false);
                var pen = new Pen();
                NightmareSets.DrawChild(pen);
                Shown.Under(p.child, pen, "Child");
            }
            if (p.child != null) p.child.gameObject.SetActive(on);
        }

        /// <summary>What they carry goes where their hands have gone.</summary>
        void Carry(Part p)
        {
            var a = p.actor;
            if (p.gun != null && p.gun.gameObject.activeSelf)
                p.gun.SetPositionAndRotation(a.Palm, Quaternion.Euler(0f, a.yaw, 0f) * (p.place.pose == "aim" ? Quaternion.Euler(-3f, 0f, 0f) : Quaternion.Slerp(Quaternion.Euler(34f, -58f, 0f), Quaternion.Euler(-80f, 0f, 0f), p.lifted)));
            if (p.child == null || !p.child.gameObject.activeSelf) return;
            Vector3 l = a.PalmOf("L", new Vector3(0f, -0.6f, 0f)), r = a.PalmOf("R", new Vector3(0f, -0.6f, 0f));
            p.child.SetPositionAndRotation(Vector3.Lerp(l, r, 0.5f) + new Vector3(0f, 0.10f, 0f) - a.transform.forward * 0.03f, Quaternion.LookRotation(a.transform.forward, Vector3.up) * Quaternion.Euler(-14f, 0f, 12f));
        }

        static bool Ranked(Part p, NightmareFile.Act act) => p.place != null && p.role.id.StartsWith(act.whom, StringComparison.Ordinal);

        void Do(NightmareFile.Act act)
        {
            if (act.act == "open" || act.act == "shut")
            {
                if (rift == null) return;
                rift.opened = act.act == "open";
                Sound(warp, 0.7f);
                if (!rift.opened) Swallow(rift.transform.position, 0.4f);
                return;
            }
            if (Grasps(act) || Creaks(act)) return;
            if (act.act == "omen") { if (aurora != null) aurora.redTo = 1f; Sound(thunder, 0.7f); Sound(warp, 0.6f); jolt = Mathf.Max(jolt, 0.5f); return; }
            if (act.act == "slow") { slowed = act.seconds; return; }
            if (act.act == "shatter")
            {
                if (!sets.TryGetValue(before, out var glass) || glass.GetComponentInChildren<Shatter>() is not Shatter columns) return;
                columns.Break();
                Sound(smash, 1f); Sound(parry, 0.9f); Sound(answer, 0.6f);
                jolt = Mathf.Max(jolt, 0.8f);
                red = Mathf.Max(red, 0.5f * Calm);
                flash = flare;
                return;
            }
            if (act.act == "boom")
            {
                Sound(thunder, 0.9f); Sound(smash, 0.8f); Sound(thud, 1f);
                jolt = Mathf.Max(jolt, 0.9f);
                red = Mathf.Max(red, 0.5f * Calm);
                flash = Blast;
                return;
            }
            if (act.act == "cue") { if (revival != null) { revival.Cue(act.whom); heartRate = revival.Rate; } return; }
            if (act.act == "song") { StartCoroutine(Change(act.whom)); return; }
            if (act.act == "ebb") { if (tide != null) tide.Ebb(act.seconds); return; }
            if (act.act == "hush") { louder = 0f; return; }
            if (act.act == "doors")
            {
                if (sets.TryGetValue(before, out var house) && house.GetComponentInChildren<Portal>() is Portal doors) doors.Open();
                Sound(smash, 0.8f); Sound(thud, 1f);
                jolt = Mathf.Max(jolt, 0.8f);
                return;
            }
            if (act.act == "thunder")
            {
                if (sets.TryGetValue(before, out var plain) && plain.GetComponentInChildren<Tempest>() is Tempest storm) storm.Strike();
                bool blinds = act.whom == "white";
                Sound(thud, 1f);
                if (blinds) { Sound(smash, 0.9f); Sound(warp, 0.7f); glare = 1.1f * Calm; }
                jolt = Mathf.Max(jolt, blinds ? 1f : 0.45f);
                red = Mathf.Max(red, (blinds ? 1f : 0.38f) * Calm);
                flash = blinds ? White : flare;
                return;
            }
            if (act.act == "ranks" || act.act == "fists")
            {
                bool any = false;
                foreach (var man in parts.Values)
                {
                    if (!Ranked(man, act) || act.act == "fists" && !man.actor.gameObject.activeSelf) continue;
                    any = true;
                    if (act.act == "fists") { man.lifts = true; continue; }
                    man.actor.gameObject.SetActive(true);
                    if (man.gun != null) man.gun.gameObject.SetActive(!man.place.bare);
                    arrival?.Burst(man.actor.ground + new Vector3(0f, 1f, 0f), 12, 2.4f, 0.7f, 0.05f, 0.9f);
                }
                if (!any) return;
                Sound(thud, 0.9f);
                if (act.act == "ranks") { Sound(warp, 0.35f); red = Mathf.Max(red, 0.26f * Calm); flash = Violet_; }
                jolt = Mathf.Max(jolt, 0.35f);
                return;
            }
            if (act.act == "press")
            {
                if (reckoning != null) reckoning.Press();
                Sound(clash, 0.9f); Sound(thud, 1f); Sound(warp, 0.5f);
                held_ = 0.12f;
                jolt = Mathf.Max(jolt, 0.35f);
                red = Mathf.Max(red, 0.45f * Calm);
                flash = Alarm;
                return;
            }
            if (act.act == "launch")
            {
                if (reckoning != null) reckoning.Launch();
                Sound(thunder, 0.9f); Sound(kindle, 1f); Sound(roar, 0.6f);
                jolt = Mathf.Max(jolt, 1f);
                return;
            }
            if (act.act == "doom")
            {
                if (reckoning != null) reckoning.Burst();
                Sound(thunder, 1f); Sound(smash, 1f); Sound(answer, 0.8f);
                jolt = 1f;
                glare = 1.25f * Calm;
                flash = White;
                return;
            }
            if (!parts.TryGetValue(act.who, out var one)) return;
            if (act.act == "land") { one.actor.gameObject.SetActive(true); one.landing = 0f; Sound(warp, 0.8f); return; }
            if (!one.actor.gameObject.activeSelf) return;
            if (act.act == "laugh") { one.laughing = 0.001f; one.laughs = act.seconds; return; }
            if (act.act == "raise") { one.raised = true; return; }
            if (act.act == "rise") { one.rising = true; one.falling = one.bowing = false; return; }
            if (act.act == "rage") { one.place = one.place.Now(p => p.pose = "rage"); one.gesture = 0f; Sound(thud, 0.5f); return; }
            if (act.act == "fall") { one.falling = one.unhurt = true; one.then = ""; return; }
            if (act.act == "walk")
            {
                one.place = one.place.Now(p => { p.toX = act.x; p.toZ = act.z; p.speed = act.speed > 0f ? act.speed : 1.6f; });
                one.facing = Mathf.Atan2(act.x - one.actor.ground.x, act.z - one.actor.ground.z) * Mathf.Rad2Deg;
                one.still = false;
                LetGo(one);
                return;
            }
            if (act.act == "bow") { one.bowing = true; Sound(thud, 0.22f); return; }
            if (act.act == "ready") { one.actor.guarding = true; one.warding = 99f; Sound(clash, 0.14f); return; }
            if (act.act == "turn")
            {
                if (!parts.TryGetValue(act.whom, out var other_)) return;
                var to = other_.actor.ground - one.actor.ground;
                one.facing = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
                one.still = true;
                Sound(swing, 0.25f);
                return;
            }
            if (act.act == "light") { Answer(one); return; }
            if (act.act == "stars")
            {
                if (starfall == null || !parts.TryGetValue(act.whom, out var under)) return;
                one.raised = true;
                starfall.Fall(under.actor.ground, act.seconds, 9f);
                Sound(answer, 0.8f); Sound(warp, 0.7f);
                return;
            }
            if (magic != null && Begins(act, one)) return;
            if (act.act == "bolt" || act.act == "beam")
            {
                if (magic == null || !parts.TryGetValue(act.whom, out var two) || !two.actor.gameObject.activeSelf) return;
                if (act.act == "bolt") Bolt(one, two, act.then); else Push(one, two, act.then);
                return;
            }
            if (act.act == "fire")
            {
                Swallow(one.actor.Bone("Chest").position, 0.75f);
                one.actor.Body.Hush();
                one.actor.gameObject.SetActive(false);
                return;
            }
            if (act.act != "strike" || !parts.TryGetValue(act.who, out var p) || !p.actor.gameObject.activeSelf) return;
            Strike(p, act.whom, act.then);
        }

        void Strike(Part p, string whom, string then, bool at_once = false)
        {
            p.whom = whom;
            p.then = then;
            p.swinging = 0f;
            if ((then == "guard" || then == "parry") && parts.TryGetValue(whom, out var ready)) { ready.actor.guarding = true; ready.warding = 1.1f; }
            if (at_once) p.actor.Flash(); else p.actor.Attack();
        }

        // ------------------------------------------------------------ a duel

        /// <summary>What only happens where two fight who are more than people. False if it is something else.</summary>
        bool Begins(NightmareFile.Act act, Part one)
        {
            parts.TryGetValue(act.whom, out var two);
            var a = one.actor;
            switch (act.act)
            {
                case "leap":
                    if (two == null) return true;
                    one.from = a.ground;
                    one.to = two.actor.ground + (a.ground - two.actor.ground).normalized * 1.75f;
                    one.to.y = 0f;
                    one.whom = null;
                    one.leaping = 0f;
                    one.wave = act.whom; one.then = act.then;
                    one.raised = one.still = true;
                    Sound(swing, 1f); Sound(warp, 0.3f);
                    magic.Break(a.ground, one.sweep != null && !Obscure(one), 2.6f, 7);
                    return true;
                case "slam":
                    one.slamming = 0f;
                    one.wave = act.whom; one.then = act.then;
                    one.raised = true;
                    Sound(kindle, 1f);
                    return true;
                case "lock":
                    if (two == null) return true;
                    one.locking = act.seconds;
                    one.bound = two;
                    one.whom = null;
                    two.warding = 0f;
                    a.guarding = two.actor.guarding = true;
                    one.still = two.still = true;
                    Sound(clash, 1f); Sound(sear, 0.8f);
                    jolt = Mathf.Max(jolt, 0.5f);
                    return true;
                case "roll": Slide(one, a.transform.forward * 2.3f, 0.55f); a.Dodge(true); Sound(swing, 0.5f); return true;
                case "hop": Slide(one, a.transform.forward * -1.5f, 0.34f); a.Dodge(false); Sound(swing, 0.4f); return true;
                case "counter": Strike(one, act.whom, act.then, true); Sound(answer, 0.7f); return true;
                case "smite":
                    // The light comes down on somebody who never asked for it. Whoever sends it has not moved.
                    if (two == null || !two.actor.gameObject.activeSelf) return true;
                    Answer(two);
                    Sound(smash, 1f); Sound(thunder, 0.9f);
                    magic.Break(two.actor.ground, true, 15f, 26);
                    gold.Burst(Heart(two), 170, 9f, 1.5f, 0.06f, 0.5f); ember.Burst(Heart(two), 90, 6f, 1.3f, 0.06f, 0.5f);
                    Hurl(two, (a.ground - two.actor.ground).normalized, act.then == "back" ? 2.6f : 0f);
                    held_ = 0.10f;
                    slowed = 0.8f;
                    jolt = 1f;
                    red = Mathf.Max(red, 0.75f * Calm);
                    return true;
                case "hail":
                    one.raised = true;
                    surge = 1f;
                    Sound(roar, 0.9f); Sound(kindle, 0.8f);
                    ember.Burst(one.actor.ground + new Vector3(0f, 0.4f, 0f), 150, 6.5f, 1.9f, 0.07f, 1.4f);
                    jolt = Mathf.Max(jolt, 0.4f);
                    return true;
                default: return false;
            }
        }

        /// <summary>One of the stars of Shakhak has come down.</summary>
        void Landed(Vector3 at)
        {
            magic.Break(at, true, 6.5f, 9);
            gold.Burst(at + new Vector3(0f, 0.2f, 0f), 46, 7f, 1f, 0.05f, 0.4f);
            Sound(smash, 0.55f); Sound(thunder, 0.35f);
            jolt = Mathf.Max(jolt, 0.55f);
        }

        static bool Obscure(Part p) => p.role.dark;

        static void Slide(Part p, Vector3 way, float seconds)
        {
            p.from = p.actor.ground;
            p.to = p.from + new Vector3(way.x, 0f, way.z);
            p.sliding = 0f;
            p.slideIn = seconds;
            p.still = true;
        }

        void Duel(Part p, float dt)
        {
            var a = p.actor;
            if (p.sliding >= 0f && p.thrown < 0f)
            {
                p.sliding += dt;
                float k = Mathf.Clamp01(p.sliding / p.slideIn);
                a.ground = Vector3.Lerp(p.from, p.to, 1f - (1f - k) * (1f - k));
                if (k >= 1f) p.sliding = -1f;
            }
            if (p.leaping >= 0f)
            {
                const float Air = 0.86f;
                float was = p.leaping;
                p.leaping += dt;
                float k = Mathf.Clamp01(p.leaping / Air);
                a.ground = Vector3.Lerp(p.from, p.to, k) + Vector3.up * (4f * 2.3f * k * (1f - k));
                a.airborne = k < 0.96f;
                a.climb = 5f * (1f - 2f * k);
                a.pace = 0f;
                // The arm needs a moment to come down, and it comes down when they do.
                if (was < Air * 0.74f && p.leaping >= Air * 0.74f) { p.raised = false; p.heavy = true; Strike(p, p.wave, p.then); }
                if (k >= 1f) { p.leaping = -1f; a.airborne = false; a.climb = 0f; a.squash = 1f; Settle(p); }
            }
            if (p.slamming >= 0f)
            {
                const float Lifts = 0.62f;
                float was = p.slamming;
                p.slamming += dt;
                a.hunch -= 9f * a.aloft;
                if (was < 0.34f && p.slamming >= 0.34f)
                {
                    // It calls the lightning down into the blade first.
                    magic.Lightning(a.Fist + new Vector3(Random.Range(-5f, 5f), 34f, Random.Range(-14f, -8f)), a.Fist, 0.10f);
                    Sound(thunder, 0.8f);
                    violet.Burst(a.Fist, 60, 5f, 0.8f, 0.045f, 0.2f);
                    jolt = Mathf.Max(jolt, 0.5f);
                }
                if (p.slamming >= Lifts) { p.slamming = -1f; p.raised = false; p.heavy = true; Strike(p, "floor", p.then); }
            }
            if (p.locking > 0f)
            {
                var b = p.bound.actor;
                p.locking -= dt;
                a.guarding = b.guarding = true;
                b.kneel = Mathf.MoveTowards(b.kneel, 1f, dt / 2.6f);
                a.hunch += 10f; a.headPitch += 12f;
                b.hunch += 6f; b.headPitch -= 14f;
                jolt = Mathf.Max(jolt, 0.24f + 0.08f * Mathf.Sin(time * 13f));
                if ((p.spark -= dt) <= 0f)
                {
                    p.spark = 0.07f;
                    var at = Between(p, p.bound);
                    gold.Burst(at, 7, 5f, 0.5f, 0.03f, 0.06f); violet.Burst(at, 5, 4.4f, 0.5f, 0.03f, 0.06f);
                    if (Random.value < 0.16f) Sound(sear, 0.35f);
                }
                if (p.locking <= 0f) { a.guarding = false; p.bound.warding = 0.2f; p.bound = null; }
            }
            // Those further back keep each other busy.
            if (p.place.versus.Length == 0 || p.whom != null || p.thrown >= 0f || !parts.TryGetValue(p.place.versus, out var foe) || !foe.actor.gameObject.activeSelf) return;
            if ((p.rest -= dt) > 0f || (foe.actor.ground - a.ground).sqrMagnitude > 9f) return;
            p.rest = foe.whom != null ? 0.25f : Random.Range(0.9f, 1.9f);
            if (foe.whom == null) Strike(p, p.place.versus, "guard");
        }

        /// <summary>Somebody with wings who watches from above: they are open, and they beat while he hovers. His arm is one piece with what he holds.</summary>
        void Lord(Part p, float dt)
        {
            var a = p.actor;
            bool up = p.raised || p.place.pose == "hover";
            p.beating = Mathf.MoveTowards(p.beating, up ? 1f : 0f, dt / 0.8f);
            p.flap = Mathf.Repeat(p.flap + dt * Mathf.Lerp(1.4f, 6.4f, p.beating), Mathf.PI * 2f);
            float high = Mathf.SmoothStep(0f, 1f, p.beating), lift = p.raised ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(p.beating * 1.4f)) : 0f;
            // He goes where he is sent, and never on foot.
            var over = p.place.speed > 0f ? a.ground : new Vector3(p.place.x, 0f, p.place.z);
            a.ground = new Vector3(over.x, p.place.y + high * (1.15f - 0.16f * Mathf.Sin(p.flap)), over.z);
            if (p.casting <= 0f && Array.IndexOf(Gestures, p.place.pose) < 0)
            {
                a.rightArm = (new Vector3(-52f, 0f, 16f), Vector3.zero, lift);
                a.leftArm = (new Vector3(-30f, 0f, -34f), Vector3.zero, lift);
            }
            a.headPitch += 8f * high;
            Transform l = a.Bone("Wing_L"), r = a.Bone("Wing_R");
            // As they were modelled, which is open
            p.wings ??= new[] { l.localRotation, r.localRotation };
            a.Pose(dt);
            float beat = Mathf.Lerp(3f * Mathf.Sin(p.flap), 6f + 27f * Mathf.Sin(p.flap), high), sweep = Mathf.Cos(p.flap) * 9f * high;
            Vector3 ahead = a.transform.forward, rises = a.transform.up;
            float side = Mathf.Sign(Vector3.Dot(l.position - a.transform.position, a.transform.right));
            l.localRotation = p.wings[0]; r.localRotation = p.wings[1];
            l.rotation = Quaternion.AngleAxis(beat * side, ahead) * Quaternion.AngleAxis(sweep * side, rises) * l.rotation;
            r.rotation = Quaternion.AngleAxis(-beat * side, ahead) * Quaternion.AngleAxis(-sweep * side, rises) * r.rotation;
            if (p.beating > 0.3f && Random.value < dt * 9f) ember.Burst(a.ground + new Vector3(0f, 1f, 0f), 2, 1.4f, 1.6f, 0.05f, 1.4f);
        }

        /// <summary>Where two blades meet.</summary>
        static Vector3 Between(Part p, Part held) => Vector3.Lerp(Heart(p), Heart(held), 0.55f) + new Vector3(0f, 0.18f, 0f);

        /// <summary>The ground breaks under a blow. Whoever the wave is meant for is thrown by it, or only shaken.</summary>
        void Break(Part by, Vector3 at, float wide)
        {
            bool light = !Obscure(by);
            magic.Break(at, light, wide, light ? 14 : 22);
            (light ? gold : violet).Burst(at + new Vector3(0f, 0.15f, 0f), 110, 8.5f, 1.2f, 0.05f, 0.5f);
            Sound(smash, 1f); Sound(thunder, 0.65f);
            jolt = 1f;
            held_ = 0.09f;
        }

        // ------------------------------------------------------------ light and dark

        static Vector3 Heart(Part p) => p.actor.Bone("Chest").position + new Vector3(0f, 0.12f, 0f);
        static Vector3 Hand(Part p) => p.actor.PalmOf("L", new Vector3(0f, -0.6f, 0f)) + p.actor.transform.forward * 0.16f;

        /// <summary>From one hand to the other's heart. "guard": a ward catches it. "back": it goes through, and throws them.</summary>
        void Bolt(Part from, Part to, string then)
        {
            from.casting = 0.55f;
            Sound(kindle, 0.5f); Sound(swing, 0.8f);
            if (then == "miss")
            {
                var stood = to.actor.ground;
                magic.Throw(() => Hand(from), () => stood, () =>
                {
                    magic.Break(stood, false, 5.5f, 12);
                    violet.Burst(stood + new Vector3(0f, 0.15f, 0f), 90, 6.5f, 1f, 0.05f, 0.4f);
                    Sound(smash, 0.9f); Sound(sear, 0.7f);
                    jolt = Mathf.Max(jolt, 0.7f);
                });
                return;
            }
            magic.Throw(() => Hand(from), () => Heart(to), () =>
            {
                var way = (from.actor.ground - to.actor.ground).normalized;
                var at = Heart(to) + way * 0.75f;
                bool through = then != "guard" && then != "none";
                magic.Ward(() => Heart(to) + way * 0.75f, () => way, through);
                Sound(sear, 0.9f); Sound(clash, through ? 0.5f : 0.7f);
                violet.Burst(at, through ? 90 : 44, 6f, 0.9f, 0.05f, 0.35f);
                gold.Burst(at, through ? 60 : 30, 4.5f, 0.7f, 0.04f, 0.35f);
                jolt = Mathf.Max(jolt, through ? 0.9f : 0.42f);
                red = Mathf.Max(red, (through ? 0.45f : 0.14f) * Calm);
                flash = flare;
                if (through) Hurl(to, way, then == "back" ? 3.1f : 0f); else if (then != "none") to.actor.Flinch();
            });
        }

        /// <summary>Off their feet and onto their back, away from whatever hit them.</summary>
        void Hurl(Part who, Vector3 towards, float far)
        {
            if (far <= 0f) { who.actor.Reel(0.8f); return; }
            LetGo(who);
            who.from = who.actor.ground;
            who.to = who.from - towards * far;
            who.thrown = 0f;
            who.warding = who.locking = 0f;
            who.leaping = who.slamming = who.sliding = -1f;
            who.raised = false;
            who.actor.airborne = false;
            who.actor.kneel = 0f;
            who.actor.Calm();
            who.actor.yaw = Mathf.Atan2(towards.x, towards.z) * Mathf.Rad2Deg;
            // On top of his wings and not in them
            if (Lordly(who)) who.to.y = who.place.y + 0.34f;
        }

        /// <summary>Somebody with wings and no legs to stand on: Horpmala, in his crown.</summary>
        static bool Lordly(Part p) => p.actor.Winged && !p.actor.HasLegs;

        /// <summary>From now on he belongs where he has come down, and not where the shot began with him.</summary>
        static void Settle(Part p)
        {
            if (!Lordly(p)) return;
            var here = p.actor.ground;
            p.place = p.place.Now(o => { o.x = here.x; o.y = here.y; o.z = here.z; o.speed = 0f; });
        }

        /// <summary>The light comes down on somebody who called for it.</summary>
        void Answer(Part on)
        {
            if (magic == null) return;
            magic.Shine(() => on.actor.ground, false);
            Sound(answer, 0.9f); Sound(warp, 0.4f);
            gold.Burst(on.actor.ground + new Vector3(0f, 0.3f, 0f), 120, 5f, 1.6f, 0.05f, 1.2f);
            jolt = Mathf.Max(jolt, 0.35f);
            red = Mathf.Max(red, 0.32f * Calm);
            flash = NightmareMagic.Light_;
        }

        /// <summary>A beam from each, point blank.</summary>
        void Push(Part light, Part dark, string then)
        {
            light.casting = dark.casting = 5f;
            Sound(kindle, 1f); Sound(sear, 0.8f);
            jolt = Mathf.Max(jolt, 0.6f);
            magic.Push(() => Hand(light), () => Hand(dark), () => Answer(light), () =>
            {
                light.casting = Mathf.Min(light.casting, 0.5f);
                dark.casting = 0f;
                var way = (light.actor.ground - dark.actor.ground).normalized;
                gold.Burst(Heart(dark), 170, 9f, 1.5f, 0.06f, 0.5f);
                violet.Burst(Heart(dark), 80, 7f, 1.2f, 0.05f, 0.5f);
                Sound(smash, 1f); Sound(answer, 1f); Sound(thunder, 0.8f);
                magic.Break(dark.actor.ground, true, 17f, 30);
                slowed = 0.9f;
                held_ = 0.10f;
                jolt = 1f;
                red = Mathf.Max(red, 0.7f * Calm);
                flash = NightmareMagic.Light_;
                Hurl(dark, way, then == "back" ? 3.4f : 0f);
            });
        }

        /// <summary>The music sinks away, and something else comes up in its place.</summary>
        IEnumerator Change(string to)
        {
            var next = to.Length > 0 ? Resources.Load<AudioClip>(to.Contains("/") ? to : "Nightmare/" + to) : theme;
            if (next == null || next == song) yield break;
            song = next;
            louder = 0f;
            while (loudness > 0.02f) yield return null;
            // It may have been over in the meantime.
            if (heartRate <= 0f || song != next) yield break;
            score.clip = next;
            score.time = 0f;
            score.Play();
            louder = 1f;
        }

        /// <summary>Green or violet fire, and nobody where it was.</summary>
        void Swallow(Vector3 where, float bright)
        {
            Sound(kindle, 1f); Sound(swing, 0.8f);
            (dark && violet != null ? violet : green).Burst(where, 190, 7.5f, 1.8f, 0.075f, 1.1f);
            jolt = Mathf.Max(jolt, 0.4f);
            red = Mathf.Max(red, bright * Calm);
            flash = dark ? NightmareMagic.Dark : Fire;
        }

        void Land(Part p)
        {
            string whom = p.whom;
            p.whom = null;
            Sound(swing, 0.9f);
            if (whom == "floor" && magic != null)
            {
                Break(p, p.actor.ground + p.actor.transform.forward * 1.3f, 11f);
                red = Mathf.Max(red, 0.30f * Calm);
                flash = flare;
                p.heavy = false;
                if (parts.TryGetValue(p.wave ?? "", out var far) && far.actor.gameObject.activeSelf) Hurl(far, (p.actor.ground - far.actor.ground).normalized, p.then == "back" ? 3.4f : 0f);
                return;
            }
            if (whom == "floor")
            {
                Sound(smash, 0.7f);
                jolt = 0.7f;
                red = Mathf.Max(red, 0.18f * Calm);
                flash = flare;
                return;
            }
            if (p.then == "guard" && parts.TryGetValue(whom, out var held) && held.actor.gameObject.activeSelf)
            {
                var between = Between(p, held);
                if (p.place.versus == whom)
                {
                    Sound(clash, 0.16f);
                    gold?.Burst(between, 12, 4.5f, 0.5f, 0.03f, 0.1f);
                    return;
                }
                if (p.heavy) { p.heavy = false; Break(p, Vector3.Lerp(p.actor.ground, held.actor.ground, 0.6f), 8f); }
                else if (magic != null) held_ = 0.045f;
                // Steel on steel, and a step back
                Sound(clash, 0.9f);
                gold?.Burst(between, 46, 5.5f, 0.55f, 0.032f, 0.12f);
                violet?.Burst(between, 20, 4.5f, 0.6f, 0.032f, 0.12f);
                jolt = Mathf.Max(jolt, 0.45f);
                red = Mathf.Max(red, 0.07f * Calm);
                flash = Color.white;
                return;
            }
            if (p.then == "parry" && parts.TryGetValue(whom, out var quick) && quick.actor.gameObject.activeSelf)
            {
                // Knocked aside, and for a moment they stand open
                Sound(parry, 1f); Sound(clash, 0.8f);
                gold.Burst(Between(p, quick), 120, 8f, 0.9f, 0.04f, 0.1f);
                p.actor.Reel(1.1f);
                quick.actor.guarding = false;
                quick.warding = 0f;
                held_ = 0.12f;
                slowed = 0.55f;
                jolt = 0.6f;
                red = Mathf.Max(red, 0.30f * Calm);
                flash = Color.white;
                return;
            }
            if (p.then == "yield" && parts.TryGetValue(whom, out var beaten) && beaten.actor.gameObject.activeSelf)
            {
                Sound(clash, 1f); Sound(parry, 0.8f); Sound(smash, 0.7f);
                gold.Burst(Between(p, beaten), 140, 8f, 1.1f, 0.045f, 0.2f); violet.Burst(Heart(beaten), 110, 7f, 1.2f, 0.05f, 0.3f);
                Break(p, beaten.actor.ground, 9f);
                beaten.actor.Wield(null);
                beaten.actor.Calm();
                beaten.warding = 0f;
                beaten.falling = beaten.unhurt = true;
                beaten.then = "knees";
                red = Mathf.Max(red, 0.45f * Calm);
                flash = Color.white;
                return;
            }
            if (p.then == "reel" && parts.TryGetValue(whom, out var driven) && driven.actor.gameObject.activeSelf)
            {
                var away = (driven.actor.ground - p.actor.ground).normalized;
                Sound(clash, 0.9f); Sound(sear, 0.9f); Sound(thud, 0.8f);
                (Obscure(driven) ? violet : gold)?.Burst(Heart(driven), 90, 6.5f, 1f, 0.05f, 0.3f);
                Slide(driven, away * 1.5f, 0.45f);
                driven.actor.guarding = false;
                driven.actor.Reel(1.0f);
                held_ = 0.08f;
                jolt = 0.9f;
                red = Mathf.Max(red, 0.34f * Calm);
                flash = Obscure(driven) ? NightmareMagic.Light_ : flare;
                return;
            }
            if (p.then == "eye" && parts.TryGetValue(whom, out var hurt) && hurt.actor.gameObject.activeSelf)
            {
                // It is dark before anybody sees it
                Sound(clash, 0.6f); Sound(thud, 1f); Sound(gasp, 0.6f);
                jolt = 1f;
                blood.Spray(hurt.actor.Head.position + new Vector3(0f, 0.08f, 0f), (hurt.actor.ground - p.actor.ground).normalized * 0.8f + Vector3.up * 0.9f, 14);
                hurt.actor.Reel(0.9f);
                hurt.actor.Wield(null);
                hurt.place = hurt.place.Now(o => o.pose = "clutch");
                hurt.gesture = 0.5f;
                black = 1f;
                Fade(0f, 1.5f);
                return;
            }
            if (magic != null && p.then == "back") held_ = 0.08f;
            Sound(thud, 1f);
            jolt = 0.9f;
            red = Mathf.Max(red, 0.55f * Calm);
            flash = flare;
            if (whom == "you") { Darken(true); return; }
            if (!parts.TryGetValue(whom, out var v) || !v.actor.gameObject.activeSelf) return;
            if (p.then == "back" || p.then == "out") { Hurl(v, (p.actor.ground - v.actor.ground).normalized, p.then == "out" ? 1.2f : 3.0f); return; }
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
            float real = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            time += dt;
            if (magic != null)
            {
                held_ -= real; slowed -= real;
                going = Mathf.MoveTowards(going, slowed > 0f ? 0.24f : 1f, real * (slowed > 0f ? 9f : 3.2f));
                Time.timeScale = held_ > 0f ? 0.03f : going;
            }
            stage?.Invoke(dt);
            blood.Tick(dt);
            magic?.Tick(dt);
            // Before the first picture there is nobody to light
            if (magic != null && mood != null)
            {
                if (magic.Pushing > 0.4f) jolt = Mathf.Max(jolt, 0.22f);
                // Whoever stands in it is lit by it.
                float warm = magic.Shining;
                key.color = Color.Lerp(mood.key, new Color(1f, 0.84f, 0.56f), warm);
                key.intensity = mood.power * (1f + 0.9f * warm + 0.35f * magic.war + 0.7f * magic.Flashing * magic.Flashing * Calm);
                rim.color = Color.Lerp(mood.rim, NightmareMagic.Light_, warm);
                other.color = Color.Lerp(mood.other, NightmareMagic.Light_, warm * 0.8f);
                if (aurora != null && aurora.isActiveAndEnabled && aurora.red > 0f)
                {
                    var blood_ = new Color(1f, 0.12f, 0.14f);
                    key.color = Color.Lerp(key.color, blood_, aurora.red * 0.55f); rim.color = Color.Lerp(rim.color, blood_, aurora.red); other.color = Color.Lerp(other.color, blood_, aurora.red);
                }
            }

            if (lava != null)
            {
                surge = Mathf.MoveTowards(surge, 0f, dt / 1.8f);
                lava.intensity = 34f + 5f * Mathf.Sin(time * 5.3f) + 3f * Mathf.Sin(time * 13.1f) + 60f * surge;
            }

            if (revival != null)
            {
                jolt = Mathf.Max(jolt, revival.shake);
                if (revival.flash > 0f) { red = Mathf.Max(red, revival.flash * Calm); flash = revival.hue; }
                revival.shake = revival.flash = 0f;
            }
            jolt = Mathf.MoveTowards(jolt, 0f, real * 2.2f);
            red = Mathf.MoveTowards(red, 0f, real * 2.4f);
            if (glare > 0f) { glare -= real * 0.62f; red = Mathf.Max(red, Mathf.Clamp01(glare)); }
            black = Mathf.MoveTowards(black, blackTo, dt / Mathf.Max(blackIn, 0.001f));
            beat = Mathf.MoveTowards(beat, 0f, dt * 4.2f);
            if (heartRate > 0f && (nextBeat -= dt) <= 0f) { nextBeat = 1f / heartRate; beat = 1f; Sound(heart, 0.8f); }
            loudness = Mathf.MoveTowards(loudness, louder, dt / 0.35f);
            float music = GameSettings.Master * GameSettings.Music;
            score.volume = loudness * 0.62f * music * music * (voice.isPlaying ? 0.62f : 1f) * Mathf.Lerp(0.55f, 1f, going);

            // One sheet does for both: red while something hits, black for the rest.
            bool nothing = revival != null && revival.Dark;
            ui.FadeColour = red > 0f && black < 1f && !nothing ? Color.Lerp(flash, Color.black, black) : Color.black;
            ui.Fade = nothing ? 1f : Mathf.Max(black, red);
            ui.Lids = lids;
            lens.weight = dreaming;
            edge.intensity.Override(0.38f + 0.10f * beat * Mathf.Max(Calm, 0.3f));
            split.intensity.Override(Mathf.Clamp01(0.08f + 0.18f * beat + jolt * 0.7f) * Calm);
            camera_?.Invoke(dt);
            Grasped(dt);
            Dimming(dt);
        }

        void Glide(Vector3 from, Vector3 to, Vector3 at, float angle, float seconds, Vector3? atLast = null, Part along = null, bool rides = false)
        {
            float t = 0f;
            var start = along != null ? along.actor.ground : Vector3.zero;
            var gone = Vector3.zero;
            camera_ = dt =>
            {
                t += dt;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / Mathf.Max(seconds, 0.1f)) * 0.5f + 0.25f) * 1.4545f - 0.2273f;
                if (Calm <= 0f) k = 1f;
                if (along != null) gone = Vector3.Lerp(gone, along.actor.ground - start, rides ? 1f : 1f - Mathf.Exp(-dt * 9f));
                if (rides) { Aim(Vector3.Lerp(from, to, k) + gone, (atLast.HasValue ? Vector3.Lerp(at, atLast.Value, k) : at) + gone, angle, at + gone); return; }
                Aim(Vector3.Lerp(from, to, k) + gone * 0.55f, (atLast.HasValue ? Vector3.Lerp(at, atLast.Value, k) : at) + gone * 0.85f, angle, at + gone * 0.85f);
            };
        }

        void Aim(Vector3 from, Vector3 at, float angle, Vector3? lit = null)
        {
            float t = Time.time;
            var turn = Quaternion.LookRotation(at - from, Vector3.up) * Quaternion.Euler(0f, 0f, roll);
            // Somebody holds it, and is afraid as well.
            float Noise(float speed, float seed) => Mathf.PerlinNoise(t * speed, seed) - 0.5f;
            float held = (0.5f + 0.9f * dreaming) * Calm, hard = jolt * jolt * 7f * Calm;
            turn *= Quaternion.Euler(Noise(0.9f, 2f) * held + Noise(17f, 5f) * hard, Noise(0.8f, 8f) * held + Noise(16f, 11f) * hard, Noise(0.6f, 14f) * held + Noise(15f, 17f) * hard);
            view.transform.SetPositionAndRotation(from, turn);
            view.fieldOfView = angle;
            // Whoever it is about stays in the light when the camera looks past them.
            Shine(from, lit ?? at);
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
            if (!Ending_) return;
            // It is darker up there than anywhere, and this is about their faces
            fill.range = 14f;
            fill.color = new Color(1f, 0.86f, 0.76f);
            fill.intensity = Mathf.Clamp((at - from).sqrMagnitude * 0.9f, 1.3f, 12f) * (1f - dims);
        }

        void Enter(string set)
        {
            if (!sets.ContainsKey(set))
            {
                sets[set] = NightmareSets.Build(set, transform);
                if (set == NightmareSets.Citadel) aurora = sets[set].GetComponentInChildren<Aurora>();
                if (set == NightmareSets.Rock_) rift = Rift.Begin(sets[set], NightmareSets.RiftAt);
                if (set == NightmareSets.Conqrix || set == NightmareSets.Tribes || set == NightmareSets.Landed) rift = Rift.Begin(sets[set], NightmareSets.BreachAt, true);
                // There it is open already, and stays that way
                if (set == NightmareSets.Landed) rift.opened = true;
                if (set == NightmareSets.Conqrix)
                {
                    lava = VillainMenu.Lamp("Lava", LightType.Point, new Color(1f, 0.42f, 0.12f), false, sets[set]);
                    lava.transform.position = NightmareSets.CragAt + new Vector3(1.5f, 1.3f, 2.3f);
                    lava.range = 13f;
                }
            }
            foreach (var pair in sets) pair.Value.gameObject.SetActive(pair.Key == set);
            reckoning = sets[set].GetComponentInChildren<Reckoning>();
            tide = sets[set].GetComponentInChildren<Tide>();
            bunker = sets[set].GetComponentInChildren<Bunker>();
            if (bunker != null) { bunker.steady = false; bunker.Open = false; }
            revival = sets[set].GetComponentInChildren<Revival>();
            dark = set == NightmareSets.Conqrix || set == NightmareSets.Tribes || set == NightmareSets.Landed || set == NightmareSets.Empire;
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
            foreach (var p in parts.Values)
            {
                p.actor.gameObject.SetActive(false);
                p.whom = null;
                if (p.gun != null) p.gun.gameObject.SetActive(false);
                if (p.child != null) p.child.gameObject.SetActive(false);
            }
            foreach (var who in new[] { wanderer, orion, nico }) who.gameObject.SetActive(false);
            held_ = slowed = surge = glare = 0f;
            starfall?.End();
            going = 1f;
            if (aurora != null) aurora.red = aurora.redTo = 0f;
            Time.timeScale = 1f;
            foreach (var p in parts.Values) p.sweep?.End();
            ember?.Quench();
            blood.Clean();
            foreach (var p in parts.Values) if (p.laughing > 0f) { p.actor.Body.Possess(0f, false); p.laughing = 0f; }
            green?.Quench();
            crimson?.Quench();
            gold?.Quench();
            violet?.Quench();
            arrival?.Quench();
            magic?.End();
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

        IEnumerator Say(string who, string text, AudioClip clip, WandererBody face, float pause, Action<float> each = null) => Say(who, text, clip, face, pause, null, each);

        /// <summary>A long speech has its words page by page, each from its own second of the recording on.</summary>
        IEnumerator Say(string who, string text, AudioClip clip, WandererBody face, float pause, float[] turns, Action<float> each)
        {
            var pages = text.Split('|');
            text = text.Replace('|', ' ');
            float length = Length(clip, text);
            float Begins(int i) => i == 0 ? 0f : i >= pages.Length ? length : turns != null && i <= turns.Length ? turns[i - 1] : length * i / pages.Length;
            if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
            if (face != null) face.Speak(voice, text, length);
            ui.Speak(who);
            next = false;
            int page = 0, whole = -1;       // the page they have asked to see all of
            for (float t = 0f; t < length + pause && !skip; t += Time.deltaTime)
            {
                while (page + 1 < pages.Length && t >= Begins(page + 1)) page++;
                string words = pages[page];
                float begun = Begins(page), rate = Mathf.Clamp((Begins(page + 1) - begun) * 0.82f / words.Length, 0.012f, 0.055f);
                if (next)
                {
                    next = false;
                    if (whole < page && t - begun < words.Length * rate) whole = page;       // the voice goes on
                    else if (page + 1 >= pages.Length) break;
                    else
                    {
                        // On to the next page, and the voice with it
                        t = Begins(page + 1);
                        if (voice.isPlaying) voice.time = Mathf.Min(t, length - 0.05f);
                        continue;
                    }
                }
                ui.Type(words, whole == page ? words.Length : (int)((t - begun) / rate));
                each?.Invoke(t);
                yield return null;
            }
            voice.Stop();
            if (face != null) face.Hush();
            ui.Hush();
        }
    }
}
