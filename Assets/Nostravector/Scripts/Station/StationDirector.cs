using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// After the rescue: the wanderer comes round in the research station, hears James Brown out, looks at five things and sleeps.
    /// In the dream the leader of their own species speaks to them. When they wake James is gone and the hatch is open.
    /// Words, voices and the floor plan are from the browser game. One metre is one unit; the door between the rooms is at the origin.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public partial class StationDirector : MonoBehaviour
    {
        const float WalkSpeed = 1.75f, RunSpeed = 3.0f, Girth = 0.27f;
        const string Here = "Station";

        class Spot
        {
            public string id, label, text;
            public Vector2 at;
            public float reach;
        }

        static readonly Spot[] Spots =
        {
            new Spot { id = "bunk", at = new Vector2(-6.2f, 1.6f), reach = 1.35f, label = "Bunk", text = "The blanket is still warm. Someone kept watch while you slept." },
            new Spot { id = "heater", at = new Vector2(-3.4f, -2.6f), reach = 1.25f, label = "Heater", text = "A battered thermal unit, glowing orange. It\u2019s the only reason you can feel your hands." },
            new Spot { id = "window", at = new Vector2(5.6f, -2.75f), reach = 1.25f, label = "Window", text = "Nothing but white. The blizzard is still screaming against the glass." },
            new Spot { id = "radio", at = new Vector2(2.85f, -2.5f), reach = 1.2f, label = "Radio", text = "Static hisses from the speaker. Whoever runs this station has been trying to reach someone." },
            new Spot { id = "hatch", at = new Vector2(6.85f, 0f), reach = 1.35f, label = "Outer hatch", text = "The outer hatch is sealed tight. Through the porthole, the storm hasn\u2019t eased." }
        };

        static readonly string[] James =
        {
            "You\u2019re up. Good \u2014 for a while there I wasn\u2019t sure you\u2019d wake.",
            "The storm\u2019s got us boxed in. Nothing\u2019s flying in or out until it clears.",
            "Rest. Warm up. When you can stand properly, we\u2019ll figure out what happened to you out there."
        };

        static readonly Dictionary<Species, string[]> Dreams = new Dictionary<Species, string[]>
        {
            // Darius Ancin
            [Species.Human] = new[]
            {
                "Thirty years of rebuilding, and still the sky keeps calling you.",
                "Earth sent you because no one else would go. I sent you because no one else could.",
                "What you found out there on the ice was no accident.",
                "Trust the man who pulled you from the snow \u2014 for now.",
                "When the storm breaks, the real journey begins. Humanity is watching you, wanderer."
            },
            // Hak Chompjak V
            [Species.Chompy] = new[]
            {
                "Three hundred years I waited for our worlds to be whole again. Do not make me wait for you.",
                "Janira Prime remembers every oath ever sworn. So do I.",
                "The shadow that broke our empire was never truly banished.",
                "Even here, at the bottom of a frozen world, you serve the throne.",
                "Rise, wanderer. The empire has need of you yet."
            },
            // Vishara Erisconos
            [Species.Erisian] = new[]
            {
                "Eris is cold too, little wanderer. We learned long ago to listen to the cold.",
                "Our merchants bring Earth its treasures. Our guardians bring it silence. You bring something else.",
                "I have kept my vows longer than Earth\u2019s nobles have kept their names.",
                "Do not mistake a stranger\u2019s kindness for loyalty.",
                "Wake now. And remember who reached the stars first."
            },
            // Am-Grek
            [Species.Grek] = new[]
            {
                "Archamus sees you, child of Archiostal, even beneath the ice.",
                "The garden grows quiet when one of its own is far from home.",
                "Seek guidance before you seek answers. The answers will wound.",
                "The one who carried you walks his own path. Walk beside it, not upon it.",
                "Sleep is a door. When you wake, step through it."
            },
            // Timpur IV
            [Species.Taredesiban] = new[]
            {
                "The edge of the galaxy is a long way from this ice, child of Timpur. The Republic still counts you among its own.",
                "I wear a king\u2019s crown and answer to a senate. Remember that power can be held lightly, and still be held.",
                "Aridaxx pulls our strings. Do not let anyone out here pull yours.",
                "The man who brought you in from the storm has his reasons. Learn them before you trust them.",
                "Wake now, and walk carefully. Timpur is watching, even from so far away."
            },
            // Tyrotaronus, though he does not say so
            [Species.Oilkoumene] = new[]
            {
                "You are a long way from Cyrannus, little one. So am I.",
                "Our people ruled once, across a whole galaxy. Empires forget that. We do not.",
                "I will not tell you what to do. I never tell anyone. I only keep the scales level, and watch.",
                "The man who brought you in from the snow means well. Most do, at the start.",
                "Wake now. When you are ready to find me, I will still be here. I am very good at waiting."
            },
            // Flandra and Flacario, who take turns
            [Species.Hamadalian] = new[]
            {
                "You dream of sand and you will wake in snow. Mars owns you either way, little one.",
                "There is water all around you out there, frozen solid, and nobody is charging for it. What a waste.",
                "They will ask you what Jacobus did. Look them in the eye and tell them that he finished it. Then ask what they have ever finished.",
                "The man who carried you out of the storm is hiding something from you. Find out what it is worth before you let him tell you.",
                "There is a hermit on our mountain who would have you be kind. Do not listen to him. Stand up. Keep the ranks. Wake."
            },
            // Horpmala
            [Species.Minotaurus] = new[]
            {
                "So. One of mine, asleep in the ice. My father would laugh until the stars went out.",
                "You were born beside rivers of fire. Do not let a little snow teach you fear.",
                "A king came to break my walls. A god came after him, to wash them clean. Ask me which of them is still in Mintropolis.",
                "The soft one who dragged you out of the storm wants something. They always do. Let him think you have not noticed.",
                "Get up. The Scourge does not die lying down."
            },
            // Javek
            [Species.Grob] = new[]
            {
                "Ah. There you are. Do not get up. You cannot, in any case.",
                "I once led everybody like us. Every part in its place, and every part replaceable. It turned out that this included me.",
                "Stand at the back, little one, and listen. You would be amazed at what people say in front of a machine.",
                "The man who pulled you out of the storm has been very kind. I was a royal chancellor once. I know exactly what kindness is for.",
                "Wake up now. You have seven billion years of bad example behind you. Do try to improve on it."
            },
            // Obsidnia, from his cell
            [Species.Conqrix] = new[]
            {
                "So one of mine still dreams. Come closer. I cannot. They have seen to that.",
                "This is Steca. The plains are blue, the rivers are red, and all of it was mine. Now I have four walls of it, and a window.",
                "I built machines that never tired and never questioned. Remember what they did to me, the next time somebody offers you help.",
                "The one who dragged you out of the snow wants something. I always did. Watch his hands when he answers you.",
                "Chains rust. I do not. Wake up, little Conqrix, and grow strong. And when you are strong, remember the way to my door."
            }
        };

        // Am-Grek's warning. The first lines are for everybody.
        static readonly string[] Warning =
        {
            "Wanderer. Do not be afraid. Archamus has let my voice reach you here, beneath the ice, where no one else can listen.",
            "Do not trust James Brown.",
            "Did you see who he was speaking to, out on the ice? The soldier in black, trimmed in cyan."
        };
        static readonly string[] WarningToHumans =
        {
            "That armour was forged for your Federation of Sol. Those colours were not. They are radical humans.",
            "They gather in secret beneath a new banner: an empire of Earth that answers to no federation, and bows to no other people.",
            "Their master still stands at the right hand of your Federation\u2019s ruler. He smiles at that man in the daylight, and despises him in the dark.",
            "If James Brown walks with them, then every step you take beside him is a step towards their banner. Watch him. Say nothing. Now wake."
        };
        static readonly string[] WarningToOthers =
        {
            "That armour was forged for the humans\u2019 Federation of Sol. Those colours were not. They are radical humans.",
            "They gather in secret beneath a new banner: an empire of Earth that would see every people beyond it kneel, yours among them.",
            "Their master still stands at the right hand of the human Federation\u2019s ruler. He smiles at that man in the daylight, and despises him in the dark.",
            "You are not human, wanderer, and they will never forget it. If James Brown walks with them, every step beside him is a step towards their banner. Watch him. Say nothing. Now wake."
        };

        // What stands on the floor: x from and to, z from and to.
        static readonly Vector4[] Solid =
        {
            new Vector4(-0.15f, 0.15f, -3f, -0.92f), new Vector4(-0.15f, 0.15f, 0.92f, 3f), new Vector4(-6.8f, -5.6f, 0.45f, 2.75f), new Vector4(-3.9f, -2.9f, -3f, -2.5f),
            new Vector4(-1.4f, -0.6f, 1.95f, 3f), new Vector4(-1.98f, -1.32f, 2.2f, 3f), new Vector4(2.45f, 4.75f, -3f, -2.2f), new Vector4(3.45f, 4.95f, 0.9f, 1.9f),
            new Vector4(3.1f, 3.6f, 1.15f, 1.65f), new Vector4(4.8f, 5.3f, 1.15f, 1.65f), new Vector4(5.85f, 6.75f, 1.85f, 2.75f)
        };

        [Header("Stage")]
        [SerializeField] Camera view;
        [SerializeField] SpeciesCatalog catalog;
        [SerializeField] GameObject room;
        [SerializeField] Transform door;
        [SerializeField] Renderer radioLight;
        [SerializeField] Light heat, screenLight, cold;
        [Header("The dream")]
        [SerializeField] GameObject dream;
        [SerializeField] Transform ring, outerRing;
        [SerializeField, Tooltip("Who speaks to each species, in the order of the Species list.")] WandererBody[] leaders;
        [Header("Sound")]
        [SerializeField] AudioClip[] jamesVoices;
        [SerializeField, Tooltip("Five lines for each species, in the order of the Species list.")] AudioClip[] dreamVoices;
        [SerializeField] AudioClip wind, step, heart, alarm;
        [Header("Afterwards")]
        [SerializeField] string worldScene = "Antarctica";
        [SerializeField] string menuScene = "MainMenu";

        StationView ui;
        PauseMenu pause;
        TouchPad touch;                 // null without a touch screen
        PrologueActor player, james;
        AudioSource voice, effects, windSource;
        ExpeditionSave save;
        StationProgress progress;
        Quaternion doorRest;
        Action<float> shot;             // takes over the camera: seconds into the shot
        Vector2 at = new Vector2(-5f, 1.1f);
        float heading = 90f, pace, orbit = 90f, tilt = 13f, reach = 2.7f, shotTime, dreamTime;
        float fade = 1f, fadeTo, fadeSpeed = 1f, lids, lidsTo, lidsSpeed = 1f, heartRate, nextBeat, jamesYaw = 180f, doorAngle, doorTo, windTo = 0.07f;
        bool busy = true, talking, skip, leaving, rehearsal, snap = true;
        Color ambientSky, ambientEquator, ambientGround;

        /// <summary>Tools > Nostravector > Preview a dream: whose it is. Nothing of it is saved.</summary>
        public const string DreamPreview = "Nostravector.DreamPreview";

        void Start()
        {
            save = SaveSystem.Load();
            // Played on its own in the Editor it starts from the beginning and leaves the save alone.
            rehearsal = Application.isEditor && Time.time < 1f;
            bool asleep = false;
#if UNITY_EDITOR
            int dreamer = UnityEditor.SessionState.GetInt(DreamPreview, -1);
            UnityEditor.SessionState.EraseInt(DreamPreview);
            if (rehearsal && dreamer >= 0) { asleep = true; save = new ExpeditionSave { look = new WandererLook { species = (Species)dreamer } }; }
#endif
            stormed = Stormed;
#if UNITY_EDITOR
            rehearsal |= stormed && Trial;
            Trial = false;
            stormed |= rehearsal && UnityEditor.SessionState.GetBool(StormPreview, false);
            UnityEditor.SessionState.EraseBool(StormPreview);
#endif
            Stormed = false;
            progress = rehearsal || save == null ? new StationProgress() : save.station;
            Mobile.Fit(GetComponent<UIDocument>(), true);
            var root = GetComponent<UIDocument>().rootVisualElement;
            Era.Dress(root, save);
            ui = new StationView(root);
            if (Mobile.On) touch = new TouchPad(root, "Left thumb walks, past the ring runs.  Right thumb looks around.");
            pause = new PauseMenu(root, Snapshot, null, () => StartCoroutine(Leave(menuScene)), species: () => save ??= new ExpeditionSave());
            if (!stormed && progress.woke && save.place.scene == Here)
            {
                at = new Vector2(save.place.x, save.place.z);
                heading = save.place.heading;
                orbit = save.place.orbit;
            }
            voice = Source(false);
            effects = Source(false);
            effects.volume = 1f;
            windSource = Source(true);
            windSource.clip = wind;
            windSource.Play();
            doorRest = door.rotation;
            ambientSky = RenderSettings.ambientSkyColor; ambientEquator = RenderSettings.ambientEquatorColor; ambientGround = RenderSettings.ambientGroundColor;

            player = PrologueActor.Cast("Wanderer", save?.look ?? new WandererLook(), catalog, transform);
            player.Body.Darken(Morals.Dusk(save?.standing?.at ?? 0f));
            // The ceiling is low for somebody with wings, so they fold them and duck a little.
            if (player.Winged) { player.furled = 1f; player.transform.localScale = Vector3.one * 0.84f; reach = 3.1f; }
            else if (player.Body.Height > 2.4f) { player.transform.localScale = Vector3.one * 0.86f; reach = 3.1f; }     // chimneys
            james = PrologueActor.Cast("James Brown", PrologueDirector.JamesLook(catalog), catalog, transform);
            james.walk = player.walk = 0f;
            dream.SetActive(false);
            AudioDirector.Instance?.FadeMusic(0.22f, 3f);
            if (stormed)
            {
                Storms();
                AudioDirector.Instance?.FadeMusic(0f, 1.5f);
                StartCoroutine(StormIn());
                return;
            }
            Closes_();
            if (save != null && !progress.dreaming && save.location != "Research station") { save.location = "Research station"; Keep(); }
            if (Cutscenes.On) ui.Skip(true);
            StartCoroutine(asleep || Cutscenes.Is(Cutscenes.Dream) ? Sleep() : progress.dreaming ? Warned() : progress.woke ? Resume() : ComeRound());
        }

        AudioSource Source(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.volume = 0f;
            return source;
        }

        void Keep()
        {
            if (save == null || rehearsal || stormed || pause?.Loading == true) return;
            if (!progress.left) save.place = new Place { scene = Here, x = at.x, z = at.y, heading = heading, orbit = orbit };
            SaveSystem.Write(save);
        }

        /// <summary>For the save slots: the game with the wanderer standing where they stand now.</summary>
        ExpeditionSave Snapshot()
        {
            Keep();
            return rehearsal ? null : save;
        }

        void OnDisable() => Time.timeScale = 1f;

        /// <summary>A phone may close the game for good any time after it leaves the screen.</summary>
        void OnApplicationPause(bool away) { if (away && progress != null && progress.woke) Keep(); }
        void OnApplicationQuit() => OnApplicationPause(GameSettings.Autosaves);

        int SeenCount { get { int n = 0; foreach (var s in Spots) if (progress.seen.Contains(s.id)) n++; return n; } }
        bool AllSeen => SeenCount >= Spots.Length;
        bool SleepReady => progress.talked && AllSeen && !progress.slept;

        void Objectives()
        {
            if (progress.slept) { ui.Tasks(("Sleep", true), ("Find James Brown", false)); return; }
            if (!progress.talked) { ui.Tasks(("Speak to James Brown", false)); return; }
            var inspect = ($"Inspect the station  \u00b7  {SeenCount}/{Spots.Length}", AllSeen);
            if (AllSeen) ui.Tasks(("Speak to James Brown", true), inspect, ("Sleep", false));
            else ui.Tasks(("Speak to James Brown", true), inspect);
        }

        // ------------------------------------------------------------ the story

        /// <summary>From the bunk: the ceiling, then a stranger watching over them.</summary>
        IEnumerator ComeRound()
        {
            player.gameObject.SetActive(false);
            StandJames(new Vector2(-4.6f, -0.6f), Mathf.Atan2(-1.6f, 2.8f) * Mathf.Rad2Deg);
            ui.Skip(true);
            fade = 1f; lids = 1f; lidsTo = 1f;
            heartRate = 0.9f;
            var ceiling = new Vector3(-6.05f, 3f, 1.75f);
            Film(t =>
            {
                float turn = Mathf.SmoothStep(0f, 1f, (t - 3.2f) / 4.3f), sit = Mathf.SmoothStep(0f, 1f, (t - 8.5f) / 2f);
                var from = new Vector3(-6.2f, Mathf.Lerp(0.95f, 1.42f, sit), Mathf.Lerp(2.2f, 1.95f, sit));
                var face = james.Head.position + new Vector3(0f, 0.04f, 0f);
                var to = Vector3.Slerp((ceiling - from).normalized, (face - from).normalized, turn);
                var up = Vector3.Slerp(Vector3.back, Vector3.up, Mathf.Clamp01(turn * 1.6f));
                view.transform.SetPositionAndRotation(from, Quaternion.LookRotation(to, up) * Quaternion.Euler(0f, 0f, Mathf.Lerp(7f, 0f, turn)));
                view.fieldOfView = Mathf.Lerp(58f, 46f, turn);
            });
            FadeTo(0f, 1.2f);
            LidsTo(0.45f, 1.6f);
            yield return Wait(1.8f);
            LidsTo(0.85f, 0.5f);
            yield return Wait(0.6f);
            LidsTo(0.04f, 1.8f);
            yield return Wait(3f);
            heartRate = 0f;
            LidsTo(0f, 1f);
            yield return Wait(6f);
            FadeTo(1f, 0.6f);
            skip = false;
            yield return Wait(0.7f);
            ui.Skip(false);
            progress.woke = true;
            Keep();
            yield return Resume();
        }

        IEnumerator Resume()
        {
            shot = null; skip = false;
            heartRate = 0f; lids = lidsTo = 0f; fade = 1f;
            player.gameObject.SetActive(true);
            StandJames(new Vector2(4.15f, -1.55f), 180f);
            if (progress.slept) Opened();
            Objectives();
            ui.Walking(true);
            snap = true;
            busy = false;
            FadeTo(0f, 1.4f);
            yield return new WaitForSeconds(0.8f);
            if (!progress.talked) ui.Notice("New objective", "SPEAK TO JAMES BROWN", 3.6f);
        }

        void StandJames(Vector2 p, float yaw)
        {
            james.gameObject.SetActive(true);
            james.ground = new Vector3(p.x, 0f, p.y);
            james.yaw = jamesYaw = yaw;
        }

        /// <summary>James has gone out and left the hatch open behind him.</summary>
        void Opened()
        {
            james.gameObject.SetActive(false);
            doorAngle = doorTo = -98f;
            cold.enabled = true;
            screenLight.enabled = false;
            windTo = 0.24f;
        }

        IEnumerator TalkToJames()
        {
            busy = talking = true;
            ui.Walking(false);
            for (int i = 0; i < James.Length; i++) yield return Say("JAMES BROWN", James[i], Clip(jamesVoices, i));
            ui.Hush();
            bool first = !progress.talked;
            progress.talked = true;
            Keep();
            Objectives();
            busy = talking = false;
            ui.Walking(true);
            if (!first) yield break;
            AudioDirector.Instance?.Play(Cue.Confirm);
            ui.Notice("New objective", SleepReady ? "SLEEP" : "INSPECT THE STATION", 3.4f);
        }

        IEnumerator Inspect(Spot spot)
        {
            busy = true;
            ui.Walking(false);
            yield return Say(spot.label.ToUpperInvariant(), spot.text, null);
            ui.Hush();
            if (!progress.seen.Contains(spot.id))
            {
                progress.seen.Add(spot.id);
                Keep();
                AudioDirector.Instance?.Play(Cue.Adjust);
                if (SleepReady) ui.Notice("New objective", "SLEEP", 3.4f);
            }
            Objectives();
            ui.Walking(true);
            busy = false;
        }

        IEnumerator Sleep()
        {
            busy = true;
            ui.Walking(false);
            windTo = 0.03f;
            FadeTo(1f, 2.4f);
            yield return new WaitForSeconds(1.6f);
            ui.Drift(true);
            yield return new WaitForSeconds(1.7f);

            int species = (int)(save?.look.species ?? Species.Human);
            var lines = Dreams[(Species)species];
            var known = catalog[(Species)species].leaders;
            var speakers = known != null && known.Length > 0 && known[0] != null ? known : new[] { Leader(species) };
            // Recordings of the first six belong to the scene. Later ones are found by their names, for example Resources/Dreams/Minotaurus_1.mp3.
            yield return Vision(speakers, species == (int)Species.Oilkoumene ? "????" : "???", lines, i => Clip(dreamVoices, species * 5 + i) ?? Resources.Load<AudioClip>($"Dreams/{(Species)species}_{i + 1}"), species == (int)Species.Conqrix);
            if (Cutscenes.On) { yield return Leave(menuScene); yield break; }

            // Awake, and alone
            shot = null;
            dream.SetActive(false);
            room.SetActive(true);
            RenderSettings.ambientSkyColor = ambientSky; RenderSettings.ambientEquatorColor = ambientEquator; RenderSettings.ambientGroundColor = ambientGround;
            player.gameObject.SetActive(true);
            at = new Vector2(-5.15f, 1.5f);
            heading = orbit = 90f;
            pace = 0f;
            snap = true;
            progress.slept = true;
            Keep();
            Opened();
            Objectives();
            yield return new WaitForSeconds(0.9f);
            FadeTo(0f, 3f);
            yield return new WaitForSeconds(1.6f);
            PlayOnce(alarm, 0.25f);
            ui.Notice("You wake to the cold", "THE HATCH IS OPEN", 2.8f);
            ui.Walking(true);
            busy = false;
            yield return new WaitForSeconds(3.6f);
            if (leaving) yield break;
            AudioDirector.Instance?.Play(Cue.Confirm);
            ui.Notice("James Brown is gone", "FIND JAMES BROWN", 3.4f);
        }

        WandererBody Leader(int species) => species < leaders.Length ? leaders[species] : null;

        /// <summary>One of the leaders in the dream, or two of them side by side who take turns, from the black before it to the black after it. The room is still away when it ends.</summary>
        /// <param name="jailed">The Conqrix see theirs where he is: in a cell on Steca.</param>
        IEnumerator Vision(WandererBody[] who, string speaker, string[] lines, Func<int, AudioClip> voiced, bool jailed = false)
        {
            // It is already there behind the black, so whatever the graphics card still has to prepare never shows.
            room.SetActive(false);
            player.gameObject.SetActive(false);
            james.gameObject.SetActive(false);
            dream.SetActive(true);
            var steca = jailed ? Steca.Raise(ring.GetComponent<Renderer>().sharedMaterial, dream.transform.Find("Floor").GetComponent<Renderer>().sharedMaterial, dream.transform.Find("Dream Motes")) : null;
            var stage = steca != null ? steca.transform : dream.transform;
            float far = view.farClipPlane;
            if (steca != null) { dream.SetActive(false); view.farClipPlane = Steca.Far; }
            RenderSettings.ambientSkyColor = new Color(0.115f, 0.100f, 0.200f);
            RenderSettings.ambientEquatorColor = new Color(0.060f, 0.056f, 0.110f);
            RenderSettings.ambientGroundColor = new Color(0.018f, 0.016f, 0.034f);
            windTo = steca != null ? 0.10f : 0f;
            const float Apart = 0.86f;
            var there = new WandererBody[who.Length];
            float height = 0f, wide = (who.Length - 1) * Apart;
            for (int i = 0; i < who.Length; i++)
            {
                if (who[i] == null) continue;
                there[i] = Instantiate(who[i], stage);
                // The first stands on the left of the picture. Two of them turn towards each other a little.
                float side = who.Length > 1 ? 1f - 2f * i / (who.Length - 1) : 0f;
                there[i].transform.SetLocalPositionAndRotation(new Vector3(side * wide, 0f, 0f), Quaternion.Euler(0f, side * -13f, 0f));
                height = Mathf.Max(height, there[i].Height);
            }
            if (height <= 0f) height = 2f;
            dreamed = there[0];
            if (steca != null) steca.Hold(dreamed);
            float gaze = 0f;
            var centre = stage.position;
            dreamTime = 0f;
            Film(t =>
            {
                dreamTime = t;
                if (steca != null) { steca.Film(view, t, height); return; }
                float away = Mathf.Lerp(4.6f, 3.0f, Mathf.SmoothStep(0f, 1f, t / 16f)) * Mathf.Max(1f, height / 2.2f) + 0.55f * wide;
                // Whoever speaks draws the eye.
                gaze = Mathf.Lerp(gaze, dreamed != null ? dreamed.transform.localPosition.x * 0.3f : 0f, 1f - Mathf.Exp(-1.6f * Time.deltaTime));
                // They face the camera, which stands on the side they look towards.
                var from = centre + new Vector3(Mathf.Sin(t * 0.12f) * 0.35f, 1.5f + Mathf.Sin(t * 0.3f) * 0.04f, away);
                view.transform.SetPositionAndRotation(from, Quaternion.LookRotation(centre + new Vector3(gaze, height * 0.73f, 0f) - from, Vector3.up));
                view.fieldOfView = 42f;
                for (int i = 0; i < there.Length; i++)
                    if (there[i] != null) { var at = there[i].transform.localPosition; at.y = Mathf.Sin(t * 1.1f + i * 1.7f) * 0.025f; there[i].transform.localPosition = at; }
                ring.localRotation = Quaternion.Euler(0f, t * 17f, 0f);
                outerRing.localRotation = Quaternion.Euler(0f, -t * 10f, 0f);
            });
            yield return new WaitForSeconds(1.3f);
            ui.Drift(false);
            yield return new WaitForSeconds(1.2f);
            shotTime = 0f;
            FadeTo(0f, 2.6f);
            yield return new WaitForSeconds(steca != null ? Steca.Flight - 0.7f : 1.9f);
            for (int i = 0; i < lines.Length; i++)
            {
                dreamed = there[i % there.Length];
                yield return Say(speaker, lines[i], voiced(i), true);
            }
            ui.Hush();
            FadeTo(1f, 2.4f);
            yield return new WaitForSeconds(2.7f);
            foreach (var leader in there) if (leader != null) Destroy(leader.gameObject);
            if (steca != null) { Film(_ => { }); view.farClipPlane = far; Destroy(steca.gameObject); }
        }

        /// <summary>Later, in the bed James made. Whoever they are, it is Am-Grek who speaks. Afterwards they wake where they lay.</summary>
        IEnumerator Warned()
        {
            busy = true;
            fade = fadeTo = 1f;
            lids = lidsTo = 0f;
            ui.Drift(true);
            bool human = (save?.look.species ?? Species.Human) == Species.Human;
            var lines = new List<string>(Warning);
            lines.AddRange(human ? WarningToHumans : WarningToOthers);
            var voices = new AudioClip[lines.Count];
            for (int i = 0; i < voices.Length; i++) voices[i] = Resources.Load<AudioClip>($"Camp/Grek_{i + 1}{(human || i < Warning.Length ? "" : "_Other")}");
            yield return Vision(new[] { Leader((int)Species.Grek) }, "????", lines.ToArray(), i => voices[i]);
            if (Cutscenes.On) { yield return Leave(menuScene); yield break; }
            progress.dreaming = false;
            progress.dreamt = JustDreamt = true;
            yield return Leave(worldScene);
        }

        /// <summary>True until the open world has welcomed them back from that dream.</summary>
        public static bool JustDreamt;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => JustDreamt = Stormed = Trial = Failed = false;

        IEnumerator Leave(string scene)
        {
            busy = leaving = true;
            Keep();
            ui.Walking(false);
            FadeTo(1f, 0.8f);
            yield return new WaitForSeconds(0.9f);
            yield return SceneManager.LoadSceneAsync(scene);
        }

        void GoOutside()
        {
            progress.left = true;
            if (save != null) { save.location = "Antarctica"; save.place = new Place(); }
            Keep();
            StartCoroutine(Leave(Application.CanStreamedLevelBeLoaded(worldScene) ? worldScene : menuScene));
        }

        // ------------------------------------------------------------ words and sound

        /// <summary>Types a line in time with its voice and waits to be told to go on. A voiced line also goes on by itself.</summary>
        WandererBody dreamed;
        IEnumerator Say(string name, string text, AudioClip clip, bool dreaming = false)
        {
            ui.Speak(name, dreaming);
            var face = name == "JAMES BROWN" ? james.Body : dreamed;
            float length = clip != null ? clip.length : 0f, rate = clip != null ? Mathf.Clamp(length * 0.82f / text.Length, 0.012f, 0.055f) : 0.026f;
            if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
            if (face != null) face.Speak(voice, text, clip != null ? length : text.Length * 0.055f);
            yield return null;          // the press that opened this line must not also finish it
            // The first press shows all the words while the voice goes on, and the second goes on to the next line
            bool all = false;
            for (float t = 0f; ; t += Time.deltaTime)
            {
                bool whole = all || t >= text.Length * rate;
                if (Onward())
                {
                    if (whole) break;
                    all = true;
                }
                if (clip != null && t > length + 0.9f) break;
                ui.Type(text, all ? text.Length : (int)(t / rate));
                yield return null;
            }
            voice.Stop();
            if (face != null) face.Hush();
            yield return null;
        }

        static bool Onward()
        {
            var keys = Keymap.Current; var mouse = Mouse.current; var pad = Gamepad.current;
            return keys != null && (keys.eKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame || keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame)
                || mouse != null && mouse.leftButton.wasPressedThisFrame || pad != null && pad.buttonSouth.wasPressedThisFrame || Mobile.Tapped;
        }

        static bool Cancelled()
        {
            var keys = Keymap.Current; var pad = Gamepad.current;
            return keys != null && keys.escapeKey.wasPressedThisFrame || pad != null && (pad.buttonEast.wasPressedThisFrame || pad.startButton.wasPressedThisFrame);
        }

        static AudioClip Clip(AudioClip[] clips, int i) => clips != null && i < clips.Length ? clips[i] : null;

        void PlayOnce(AudioClip clip, float volume) { if (clip != null) effects.PlayOneShot(clip, volume * GameSettings.Master * GameSettings.Effects); }

        IEnumerator Wait(float seconds) { for (float t = 0f; t < seconds && !skip; t += Time.deltaTime) yield return null; }

        void Film(Action<float> frame) { shot = frame; shotTime = 0f; }
        void FadeTo(float value, float seconds) { fadeTo = value; fadeSpeed = 1f / Mathf.Max(seconds, 0.01f); }
        void LidsTo(float value, float seconds) { lidsTo = value; lidsSpeed = Mathf.Abs(value - lids) / Mathf.Max(seconds, 0.01f); }

        // ------------------------------------------------------------ every frame

        float autosaved;
        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            fade = Mathf.MoveTowards(fade, fadeTo, fadeSpeed * dt);
            lids = Mathf.MoveTowards(lids, lidsTo, lidsSpeed * dt);
            ui.Fade = Mathf.SmoothStep(0f, 1f, fade);
            ui.Lids = lids;
            ui.Tick();
            if (heartRate > 0f && (nextBeat -= dt) <= 0f) { nextBeat = 1f / heartRate; PlayOnce(heart, 0.35f); }
            windSource.volume = Mathf.MoveTowards(windSource.volume, windTo * GameSettings.Master * GameSettings.Effects, dt * 0.25f);

            pause.Tick();
            touch?.Tick(!busy && !pause.Open && !pause.JustChanged);
            if (!busy && !pause.Open && progress != null && progress.woke && (autosaved += dt) > GameSettings.AutosaveEvery) { autosaved = 0f; Keep(); if (!rehearsal) Autosaving.Show(GetComponent<UIDocument>()); }
            if (!leaving && !pause.Open && !pause.JustChanged && (Cancelled() || ui.SkipTapped || touch != null && touch.Menu.Pressed))
            {
                if (Cutscenes.On && !ui.SkipTapped && !SkipKey.Pressed()) { }
                else if (Cutscenes.On)
                {
                    StopAllCoroutines();
                    voice.Stop();
                    ui.Hush();
                    ui.Drift(false);
                    ui.Skip(false);
                    StartCoroutine(Leave(menuScene));
                }
                else if (!progress.woke) skip |= ui.SkipTapped || SkipKey.Pressed();
                else if (!busy) pause.Show();
            }

            if (room.activeSelf) Breathe(dt);
            Vector2 move = Vector2.zero;
            bool run = false, use = false;
            bool free = !busy && !pause.Open && !pause.JustChanged;
            if (free) ReadControls(dt, out move, out run, out use);
            if (player.gameObject.activeSelf && !sinks) Walk(move, run, dt);
            if (stormed) Flares(dt);
            if (james.gameObject.activeSelf) TurnJames(dt);

            shotTime += dt;
            if (shot != null) shot(shotTime);
            else Follow(dt);
            if (free && !busy) Offer(use);
        }

        /// <summary>The heater flickers, the radio's lamp blinks and the hatch swings.</summary>
        void Breathe(float dt)
        {
            float t = Time.time;
            heat.intensity = 5.2f * (1f + 0.055f * Mathf.Sin(t * 9f) + 0.035f * Mathf.Sin(t * 23f));
            radioLight.enabled = Mathf.Repeat(t, 1.7f) < 0.9f;
            doorAngle = Mathf.MoveTowards(doorAngle, doorTo, dt * 60f);
            door.rotation = Quaternion.AngleAxis(doorAngle + (progress.slept ? Mathf.Sin(t * 0.9f) * 1.6f : 0f), Vector3.up) * doorRest;
        }

        void ReadControls(float dt, out Vector2 move, out bool run, out bool use)
        {
            move = Vector2.zero;
            run = use = false;
            var keys = Keymap.Current;
            if (keys != null)
            {
                move.x = (keys.dKey.isPressed || keys.rightArrowKey.isPressed ? 1f : 0f) - (keys.aKey.isPressed || keys.leftArrowKey.isPressed ? 1f : 0f);
                move.y = (keys.wKey.isPressed || keys.upArrowKey.isPressed ? 1f : 0f) - (keys.sKey.isPressed || keys.downArrowKey.isPressed ? 1f : 0f);
                run = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed;
                use = keys.eKey.wasPressedThisFrame;
            }
            var mouse = Mouse.current;
            if (mouse != null && (mouse.leftButton.isPressed || mouse.rightButton.isPressed))
            {
                var drag = mouse.delta.ReadValue() * GameSettings.MouseTurn;
                orbit += drag.x * 0.20f;
                tilt = Mathf.Clamp(tilt - drag.y * 0.12f, -12f, 42f);
            }
            var pad = Gamepad.current;
            if (pad != null)
            {
                move += pad.leftStick.ReadValue();
                var turn = pad.rightStick.ReadValue();
                orbit += turn.x * 140f * dt;
                tilt = Mathf.Clamp(tilt - turn.y * 80f * dt, -12f, 42f);
                run |= pad.leftStick.ReadValue().magnitude > 0.92f;
                use |= pad.buttonSouth.wasPressedThisFrame;
            }
            if (touch != null)
            {
                move += touch.Move;
                orbit += touch.Turn.x;
                tilt = Mathf.Clamp(tilt - touch.Turn.y * 0.6f, -12f, 42f);
                run |= touch.Sprint;
                use |= touch.Use.Pressed;
            }
            move = Vector2.ClampMagnitude(move, 1f);
        }

        void Walk(Vector2 move, bool run, float dt)
        {
            float wanted = move.magnitude * (run ? RunSpeed : WalkSpeed);
            pace = Mathf.MoveTowards(pace, wanted, dt * 8f);
            if (wanted > 0.05f) heading = Mathf.MoveTowardsAngle(heading, orbit + Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg, 420f * dt);
            else if (talking) heading = Mathf.MoveTowardsAngle(heading, Towards(at, Flat(james.ground)), 240f * dt);
            float a = heading * Mathf.Deg2Rad;
            var stepBy = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (pace * dt);
            // One axis at a time, so walking into something slides along it.
            var before = at;
            if (!Blocked(new Vector2(at.x + stepBy.x, at.y))) at.x += stepBy.x;
            if (!Blocked(new Vector2(at.x, at.y + stepBy.y))) at.y += stepBy.y;
            float really = dt > 0f ? (at - before).magnitude / dt : 0f;

            player.ground = new Vector3(at.x, 0f, at.y);
            player.yaw = heading;
            player.pace = Mathf.MoveTowards(Mathf.Max(player.pace, 0f), really, dt * 14f);
            player.hunch = 2f;
            player.Pose(dt);
            if (player.Stepped) PlayOnce(step, 0.10f);
        }

        bool Blocked(Vector2 p)
        {
            if (p.x < -6.9f + Girth || p.x > 6.82f - Girth || Mathf.Abs(p.y) > 2.9f - Girth) return true;
            foreach (var s in Solid)
                if (p.x > s.x - Girth && p.x < s.y + Girth && p.y > s.z - Girth && p.y < s.w + Girth) return true;
            if (stormed && p.x > Well.x - Girth && p.x < Well.y + Girth && p.y > Well.z - 0.08f - Girth && p.y < Well.w + 0.08f + Girth) return true;
            return james.gameObject.activeSelf && (p - Flat(james.ground)).magnitude < (player.Winged ? 1.35f : 0.62f);
        }

        void TurnJames(float dt)
        {
            var him = Flat(james.ground);
            bool near = !busy && (at - him).magnitude < 2.6f || talking;
            if (player.gameObject.activeSelf) jamesYaw = Mathf.MoveTowardsAngle(jamesYaw, near ? Towards(him, at) : 180f, 150f * dt);
            james.yaw = jamesYaw;
            float t = Time.time;
            james.headPitch = talking && voice.isPlaying ? Mathf.Sin(t * 6.5f) * 2.2f + 2f : 1f;
            james.headYaw = Mathf.Sin(t * 0.5f) * (near ? 3f : 12f);
            james.hunch = 2f + Mathf.Sin(t * 0.7f);
            james.Pose(dt);
        }

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Towards(Vector2 from, Vector2 to) => Mathf.Atan2(to.x - from.x, to.y - from.y) * Mathf.Rad2Deg;

        // ------------------------------------------------------------ what is in reach

        void Offer(bool use)
        {
            if (stormed) { StormOffer(use); return; }
            Spot best = null;
            float nearest = float.MaxValue;
            bool toJames = false;
            if (james.gameObject.activeSelf)
            {
                float d = (Flat(james.ground) - at).magnitude;
                if (d < 1.9f) { toJames = true; nearest = d - 0.6f; }
            }
            foreach (var s in Spots)
            {
                float d = (s.at - at).magnitude;
                if (d < s.reach && d < nearest) { best = s; nearest = d; toJames = false; }
            }
            // It is not one of the five, and nobody has to look at it
            if (progress.talked && (Trapdoor.at - at).magnitude is float off && off < Trapdoor.reach && off < nearest) { best = Trapdoor; toJames = false; }
            if (best == null && !toJames) { ui.Prompt(null); return; }

            bool sleep = best?.id == "bunk" && SleepReady, exit = best?.id == "hatch" && progress.slept;
            ui.Prompt(toJames ? "Talk to James Brown" : sleep ? "Sleep" : exit ? "Go outside" : $"Inspect  \u00b7  {best.label}");
            if (!use) return;
            if (toJames) StartCoroutine(TalkToJames());
            else if (sleep) StartCoroutine(Sleep());
            else if (exit) GoOutside();
            else StartCoroutine(Inspect(best));
        }

        // ------------------------------------------------------------ the camera

        void Follow(float dt)
        {
            float tall = Mathf.Clamp(player.Head.position.y, 1.3f, 2.3f);
            Vector3 focus = new Vector3(at.x, tall - 0.12f, at.y), wanted;
            float fov = 54f;
            if (talking)
            {
                // Over the shoulder, on whichever side has room.
                var them = james.Head.position;
                var line = Vector3.ProjectOnPlane(them - focus, Vector3.up).normalized;
                var side = Vector3.Cross(Vector3.up, line);
                if ((focus + side).z > 2f || (focus + side).z < -2.2f) side = -side;
                wanted = focus + new Vector3(0f, 0.16f, 0f) - line * 0.95f + side * 0.52f;
                // Past the horns and the wings instead of over the shoulder.
                if (player.Winged) wanted = new Vector3(player.Head.position.x, wanted.y + 0.1f, player.Head.position.z) - line * 0.45f + side * 0.98f;
                focus = Vector3.Lerp(focus, them, 0.86f);
                fov = 38f;
            }
            else wanted = focus - Quaternion.Euler(tilt, orbit, 0f) * new Vector3(0f, 0f, reach);

            var eye = Clear(new Vector3(at.x, tall - 0.12f, at.y), wanted);
            float blend = snap ? 1f : 1f - Mathf.Exp(-dt * (talking ? 4.5f : 12f));
            var position = Vector3.Lerp(view.transform.position, eye, blend);
            var towards = Quaternion.LookRotation(focus - position, Vector3.up);
            view.transform.SetPositionAndRotation(position, snap ? towards : Quaternion.Slerp(view.transform.rotation, towards, blend));
            view.fieldOfView = snap ? fov : Mathf.Lerp(view.fieldOfView, fov, blend * 0.6f);
            snap = false;
        }

        /// <summary>Keeps the camera inside, sliding along the walls, and never on the other side of the partition from what it looks at.</summary>
        static Vector3 Clear(Vector3 focus, Vector3 wanted)
        {
            wanted = new Vector3(Mathf.Clamp(wanted.x, -6.75f, 6.70f), Mathf.Clamp(wanted.y, 0.30f, 2.62f), Mathf.Clamp(wanted.z, -2.70f, 2.70f));
            const int steps = 30;
            var clear = focus;
            for (int i = 1; i <= steps; i++)
            {
                var p = Vector3.Lerp(focus, wanted, i / (float)steps);
                if (Mathf.Abs(p.x) < 0.28f && (Mathf.Abs(p.z) > 0.80f || p.y > 2.2f)) break;
                clear = p;
            }
            return clear;
        }
    }
}
