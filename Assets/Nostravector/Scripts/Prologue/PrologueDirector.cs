using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The opening of the game. The Milky Way, down to Earth, what happened to the world (Introduction.cs), in words on black, and onto the Antarctic ice, where the wanderer
    /// collapses and James Brown finds them. Words and voices are from the browser game.
    /// Space or a click moves a line along; Esc skips to the next part.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class PrologueDirector : MonoBehaviour
    {
        static readonly string[] Quotes =
        {
            "\u201cBefore we could reach the stars, we gave them names.\u201d",
            "\u201cBeyond our small blue world, the galaxy kept turning.\u201d",
            "\u201cCountless lights. Unwritten histories. Worlds waiting in the dark.\u201d",
            "\u201cInto that silence, we sent a single wanderer.\u201d",
            "\u201cEvery journey begins with a choice. Yours begins now.\u201d"
        };

        static readonly string[] James =
        {
            "Hey \u2014 hey! Stay with me. Don\u2019t you dare close your eyes.",
            "Your suit\u2019s heating core is dead. Out here, that kills you in minutes.",
            "Name\u2019s James Brown. I\u2019ve got you \u2014 you\u2019re not dying out here.",
            "Nobody walks away from a drop like that\u2026 and yet here you are.",
            "\u201c{0}\u201d\u2026 that\u2019s what your suit says. Hold on, {0}. The station\u2019s close \u2014 just breathe."
        };

        [Header("Stage")]
        [SerializeField] Camera view;
        [SerializeField] Atmosphere air;
        [SerializeField] Light moon;
        [SerializeField] Volume fading;
        [SerializeField] SpeciesCatalog catalog;
        [Header("Space")]
        [SerializeField] GameObject space;
        [SerializeField] Transform galaxy, earth;
        [SerializeField] MeshFilter stars;
        [SerializeField] Material spaceSky;
        [Header("Antarctica")]
        [SerializeField] GameObject ice;
        [SerializeField] IceField field;
        [SerializeField] MeshFilter flakes, veils;
        [SerializeField] Transform lantern;
        [SerializeField] Light lanternLight, suitLight;
        [SerializeField] Material polarSky;
        [Header("Sound")]
        [SerializeField] AudioClip[] openingVoices;
        [SerializeField] AudioClip[] jamesVoices;
        [SerializeField] AudioClip wind, heart, snowfall, alarm, plunge, step;
        [Header("Afterwards")]
        [SerializeField] string stationScene = "Station";
        [SerializeField] string worldScene = "Antarctica";

        static readonly int LampId = Shader.PropertyToID("_NVLamp"), LampColourId = Shader.PropertyToID("_NVLampColor"),
            WindId = Shader.PropertyToID("_NVWindOffset"), StormId = Shader.PropertyToID("_NVStorm"),
            TrailId = Shader.PropertyToID("_NVTrail"), MoonId = Shader.PropertyToID("_NVMoon");

        // Our sun in the galaxy's own space: between two arms, six tenths of the way out.
        static readonly Vector3 Sun = new Vector3(-0.330f, 0.0015f, -0.490f);
        static readonly Color Snow = new Color(0.62f, 0.70f, 0.82f);

        /// <summary>One number that glides to its target.</summary>
        class Dial
        {
            public float now;
            float from, to, time, length;
            public Dial(float start) => now = from = to = start;
            public void Set(float value) { now = from = to = value; length = 0f; }
            public void Go(float value, float seconds) { from = now; to = value; time = 0f; length = Mathf.Max(seconds, 0.001f); }
            public void Tick(float dt)
            {
                if (length <= 0f) return;
                time += dt;
                now = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, time / length));
                if (time >= length) length = 0f;
            }
        }

        readonly Dial fade = new Dial(1f), frost = new Dial(0f), lids = new Dial(0f), dim = new Dial(0f), core = new Dial(35.2f),
            storm = new Dial(0f), mist = new Dial(0f), snowOn = new Dial(0f), windLevel = new Dial(0f), lamp = new Dial(0f), sol = new Dial(0f);

        PrologueView ui;
        PrologueActor wanderer, james;
        AudioSource voice, effects, windSource;
        ExpeditionSave save;
        Action<float, float> shot;      // what the camera and actors do: seconds since last frame, seconds into the shot
        Vector3 windOffset, look;
        float shotTime, roll, shake, heartRate, heartVolume, nextBeat, nextAlarm;
        bool alarming, next, skip, trail, lanternOut, preview, stopped;

        // ------------------------------------------------------------ set-up

        void Start()
        {
#if UNITY_EDITOR
            preview = UnityEditor.SessionState.GetBool(Introduction.Preview, false);
            UnityEditor.SessionState.EraseBool(Introduction.Preview);
#endif
            save = preview ? null : SaveSystem.Load();
            Mobile.Fit(GetComponent<UIDocument>(), true);
            ui = new PrologueView(GetComponent<UIDocument>().rootVisualElement);
            ui.Next += () => next = true;
            ui.Skip += () => { skip = stopped = true; ui.FadeColour = Palette.Void; fade.Set(1f); };

            voice = Source(false);
            effects = Source(false);
            windSource = Source(true);
            windSource.clip = wind;
            windSource.Play();

            bool rich = QualitySettings.GetQualityLevel() > 0;
            // Both are drawn far outside their own cubes. Without this Unity would hide them whenever the cube itself is out of shot.
            var everywhere = new Bounds(Vector3.zero, Vector3.one * 100f);
            galaxy.GetComponent<Renderer>().localBounds = everywhere;
            earth.GetComponent<Renderer>().localBounds = everywhere;
            stars.sharedMesh = PrologueMeshes.Stars(PhoneGraphics.Sparing ? 16000 : rich ? 60000 : 26000);
            flakes.sharedMesh = PrologueMeshes.Flakes(PhoneGraphics.Sparing ? 6500 : rich ? 26000 : 11000);
            veils.sharedMesh = PhoneGraphics.Sparing ? PrologueMeshes.Veils(20f, 6f) : PrologueMeshes.Veils(30f, 17f, 9f, 4.5f);

            wanderer = PrologueActor.Cast("Wanderer", save?.look ?? new WandererLook(), catalog, ice.transform);
            // James as he was: his own jacket, face and hair from the human wardrobe.
            james = PrologueActor.Cast("James Brown", JamesLook(catalog), catalog, ice.transform);
            StartCoroutine(Play());
        }

        void OnDisable()
        {
            foreach (int id in new[] { LampId, LampColourId, WindId, StormId, TrailId, MoonId }) Shader.SetGlobalVector(id, Vector4.zero);
        }

        AudioSource Source(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.volume = 0f;
            return source;
        }

        /// <summary>James as the human wardrobe has him. The research station casts him too.</summary>
        public static WandererLook JamesLook(SpeciesCatalog catalog)
        {
            var wardrobe = catalog[Species.Human].maleWardrobe;
            return new WandererLook
            {
                callsign = "JAMES BROWN", species = Species.Human, gender = Gender.Male,
                outfit = Mathf.Max(0, Array.FindIndex(wardrobe.outfits, o => o.name == "James")),
                face = Mathf.Max(0, Array.FindIndex(wardrobe.faces, f => f.name == "James")),
                hairStyle = Mathf.Max(0, Array.FindIndex(wardrobe.hair, h => h.name == "Parted"))
            };
        }

        // ------------------------------------------------------------ the story

        IEnumerator Play()
        {
            if (Cutscenes.Is(Cutscenes.Drop))
            {
                // Out of the black of the menu into the driven snow
                ui.FadeColour = Color.black;
                ui.Hint(true, "Skip");
                AudioDirector.Instance?.FadeMusic(0f, 1.5f);
                windLevel.Go(0.42f, 1.8f);
                yield return Shade(Snow, 1.8f);
            }
            else
            {
                yield return MilkyWay();
                // Whoever skips a scene they watch again has seen enough of it
                if (!Cutscenes.On || !stopped) yield return Before();
            }
            if (!Cutscenes.Is(Cutscenes.Opening) && !(Cutscenes.On && stopped)) yield return Antarctica();
            yield return Leave();
        }

        /// <summary>How the world came to be what it is, in the middle of a black screen. The next key brings the next page, and Esc the ice.</summary>
        IEnumerator Before()
        {
            shot = null;
            fade.Set(1f);
            windLevel.Go(0f, 1.8f);
            AudioDirector.Instance?.FadeMusic(0.5f, 4f);
            yield return Shade(Color.black, 1.8f);
            yield return Wait(0.8f);
            var pages = Introduction.Pages;
            var voices = new AudioClip[pages.Length];
            for (int i = 0; i < voices.Length; i++)
                if ((voices[i] = Resources.Load<AudioClip>($"Introduction/Voice_{i + 1}")) != null) voices[i].LoadAudioData();
            string year = null;
            for (int i = 0; i < pages.Length && !skip; i++)
            {
                var (now, words, from, late) = pages[i];
                bool turns = now != null && now != year, voiced = voices[i] != null, dated = voiced && from > 0f, last = i == pages.Length - 1;
                if (dated) Speak(voices, i);
                if (turns)
                {
                    // The year stands alone for a moment, or for as long as the voice takes to say it
                    ui.Year(year = now);
                    yield return Pause(dated ? from : 1.5f);
                    if (skip) break;
                }
                if (!dated) Speak(voices, i);
                int cut = voiced && late > 0f ? words.IndexOf("\n\n") : -1;
                ui.Page(cut < 0 ? words : words.Insert(cut, "<alpha=#00>"), last);
                if (cut >= 0)
                {
                    next = false;
                    yield return Pause(late, false);
                    ui.Page(words, last);
                }
                yield return Pause(voiced ? (voice.isPlaying ? voices[i].length - voice.time : 0f) + (last ? 1.8f : 0.5f) : Introduction.Reading(words) + (last ? 1.2f : 0f), cut < 0);
                voice.Stop();
                ui.Page(null, last);
                if (last || pages[i + 1].year != null) ui.Year(null);
                yield return Wait(last ? 1.6f : 0.95f);
            }
            voice.Stop();
            ui.Page(null, false);
            ui.Year(null);
            if (skip) { skip = false; yield return Wait(0.7f); }
            if (Cutscenes.On) yield break;
            // The black turns into driven snow
            AudioDirector.Instance?.FadeMusic(0f, 2f);
            windLevel.Go(0.42f, 1.8f);
            yield return Shade(Snow, 1.8f);
            skip = false;
        }

        /// <summary>What lies over the picture takes on another colour. Skipping does not cut it short, or the screen would flash.</summary>
        IEnumerator Shade(Color to, float seconds)
        {
            var from = ui.FadeColour;
            for (float t = 0f; t < seconds; t += Time.deltaTime) { ui.FadeColour = Color.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / seconds)); yield return null; }
            ui.FadeColour = to;
        }

        /// <summary>Waits, unless somebody presses on.</summary>
        /// <param name="whole">False when this is only a part of a page: whoever has pressed on wants to be past all of it.</param>
        IEnumerator Pause(float seconds, bool whole = true)
        {
            if (whole) next = false;
            for (float t = 0f; t < seconds && !skip && !next; t += Time.deltaTime) yield return null;
            if (whole) next = false;
        }

        IEnumerator MilkyWay()
        {
            Enter(space, spaceSky);
            galaxy.gameObject.SetActive(true);
            earth.gameObject.SetActive(false);
            air.density = 0f;
            view.farClipPlane = 9000f;
            AudioDirector.Instance?.FadeMusic(0.85f, 3f);
            ui.Hint(true, "Skip");

            const float lead = 2.6f, gap = 1.15f;
            float flight = lead;
            for (int i = 0; i < 4; i++) flight += Length(openingVoices, i, 4.5f) + gap;
            Film((dt, t) => FlyThroughGalaxy(t / flight, t, (t - flight + gap) / 1.15f));
            fade.Set(1f); fade.Go(0f, 2.6f);
            yield return Wait(lead);
            for (int i = 0; i < 4 && !skip; i++)
            {
                if (i == 3) sol.Go(1f, 1.2f);
                yield return Say(i);
                if (i < 3) { ui.Quote(i, null); yield return Wait(gap); }
            }
            if (!skip)
            {
                PlayOnce(plunge, 0.9f);
                sol.Go(0f, 0.5f);
                yield return Wait(0.55f);
                ui.Quote(3, null);
                ui.FadeColour = new Color(0.80f, 0.90f, 1f);
                fade.Go(1f, 0.55f);
                yield return Wait(0.6f);
            }

            // Earth, turned so that the ice comes round to meet us
            galaxy.gameObject.SetActive(false);
            sol.Set(0f);
            if (!skip)
            {
                earth.gameObject.SetActive(true);
                float approach = Length(openingVoices, 4, 4.8f) + 5.2f;
                Film((dt, t) => FallToEarth(t / approach, t));
                fade.Go(0f, 1.1f);
                yield return Wait(1.5f);
                yield return Say(4);
                yield return Wait(0.4f);
                ui.Quote(4, null);
                AudioDirector.Instance?.FadeMusic(0f, 3.5f);
                windLevel.Go(0.6f, 3.2f);
                yield return Wait(1.6f);
                if (!skip) { PlayOnce(plunge, 0.75f); fade.Go(1f, 1.5f); }
                yield return Wait(1.6f);
            }
            skip = false;
            voice.Stop();
            ui.Quote(0, null);
            AudioDirector.Instance?.FadeMusic(0f, 1f);
        }

        IEnumerator Say(int i)
        {
            ui.Quote(i, Quotes[i]);
            Speak(openingVoices, i);
            next = false;
            float length = Length(openingVoices, i, 4.5f);
            for (float t = 0f; t < length && !skip; t += Time.deltaTime) yield return null;
        }

        /// <param name="dive">Past 0, the last plunge into our own sun.</param>
        void FlyThroughGalaxy(float u, float t, float dive)
        {
            u = Mathf.Clamp01(u);
            galaxy.rotation = Quaternion.Euler(0f, 6f - t * 0.32f, 0f);
            float scale = galaxy.localScale.x;
            var sun = galaxy.TransformPoint(Sun);
            // High above the whole spiral, down across the arms, and in toward one star among them.
            var path = new[]
            {
                new Vector3(0.30f, 1.02f, -1.62f), new Vector3(0.34f, 0.86f, -1.44f), new Vector3(0.10f, 0.40f, -1.22f),
                new Vector3(-0.44f, 0.175f, -1.00f), new Vector3(-0.47f, 0.060f, -0.72f)
            };
            float e = Mathf.SmoothStep(0f, 1f, u) * 0.75f + u * 0.25f;
            var position = Along(path, e) * scale;
            dive = Mathf.Clamp01(dive);
            position = Vector3.Lerp(position, sun + (position - sun).normalized * (scale * 0.006f), dive * dive * dive);
            var target = Vector3.Lerp(new Vector3(0.02f, 0f, 0.02f) * scale, sun, Mathf.SmoothStep(0f, 1f, (u - 0.40f) / 0.55f));
            view.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position, Vector3.up) * Quaternion.Euler(0f, 0f, Mathf.Lerp(-13f, 4f, e)));
            view.fieldOfView = Mathf.Lerp(46f, 52f, e) + 34f * dive * dive;
            ui.Sol(view.WorldToViewportPoint(sun), sol.now);
        }

        void FallToEarth(float u, float t)
        {
            u = Mathf.Clamp01(u);
            float e = u * u * (3f - 2f * u), scale = earth.localScale.x;
            var from = new Vector3(0.62f, -0.55f, -2.75f);
            var to = new Vector3(0.16f, -0.90f, -0.50f);
            var position = Vector3.Slerp(from, to, e * 0.94f + 0.06f * u) * scale;
            position = position.normalized * (Mathf.Lerp(2.95f, 1.42f, 1f - Mathf.Pow(1f - e, 1.6f)) * scale);
            earth.rotation = Quaternion.Euler(0f, 128f - t * 1.1f, 0f);
            var target = Vector3.Lerp(new Vector3(0.16f, -0.10f, 0f), new Vector3(0.05f, -0.97f, -0.12f), Mathf.SmoothStep(0f, 1f, u * 1.15f)) * scale;
            view.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position, Vector3.up));
            view.fieldOfView = Mathf.Lerp(40f, 58f, e);
        }

        IEnumerator Antarctica()
        {
            Enter(ice, polarSky);
            view.farClipPlane = 9000f;
            ui.FadeColour = Snow;
            fade.Set(1f); fade.Go(0f, 2.8f);
            windLevel.Go(0.42f, 1.5f);
            storm.Set(0.10f); mist.Set(0f); snowOn.Set(0.55f);
            james.gameObject.SetActive(false);
            lantern.gameObject.SetActive(false);
            wanderer.gameObject.SetActive(true);
            Place(wanderer, -26f, 0f);
            wanderer.huddle = 0.9f; wanderer.hunch = 13f; wanderer.stepsPerSecond = 1.7f;
            trail = true;

            // The ice under the southern lights, and one small figure on it
            Film((dt, t) =>
            {
                Trudge(dt, 0.95f);
                float e = Mathf.SmoothStep(0f, 1f, t / 9f);
                Aim(Vector3.Lerp(new Vector3(7.5f, 5.2f, -7f), new Vector3(4.9f, 1.75f, -9.4f), e),
                    Vector3.Lerp(new Vector3(-2.5f, 9.5f, -60f), new Vector3(-3.2f, 5.6f, -40f), e), Mathf.Lerp(60f, 50f, e), 0f);
            });
            yield return Wait(1.6f);
            ui.Letterbox(true);
            ui.Place(true);
            yield return Wait(4.2f);
            storm.Go(0.75f, 7f); mist.Go(0.55f, 7f); windLevel.Go(0.85f, 5f);
            yield return Wait(2.2f);
            ui.Place(false);

            // Into the wind
            if (!skip) Place(wanderer, -9.6f, 0f);
            Film((dt, t) =>
            {
                Trudge(dt, 0.95f);
                var p = wanderer.ground;
                wanderer.sway = Mathf.Sin(t * 1.9f) * 3f;
                Aim(new Vector3(1.75f - t * 0.05f, Ground(1.7f, -3.3f) + 1.02f, -3.3f), p + new Vector3(0.25f, 1.28f, 0f), 42f, 0f);
            });
            yield return Wait(1.6f);
            alarming = !skip; ui.Alert(true); core.Set(35.2f); core.Go(33.6f, 8f);
            yield return Wait(3.4f);

            // Close: frost creeps in
            frost.Go(0.55f, 4f); dim.Go(0.35f, 4f); storm.Go(1f, 3f); mist.Go(0.8f, 4f); snowOn.Go(0.8f, 4f);
            heartRate = 1.5f; heartVolume = 0.55f;
            Film((dt, t) =>
            {
                Trudge(dt, 0.55f);
                wanderer.sway = Mathf.Sin(t * 2.3f) * 6f;
                wanderer.hunch = 15f + t * 2.2f;
                wanderer.headPitch = 6f + t * 2f;
                var head = wanderer.Head.position;
                Aim(head + new Vector3(0.62f, -0.10f - t * 0.02f, 1.35f), head + new Vector3(0.03f, 0.05f, 0f), 34f, Mathf.Sin(t * 1.4f) * 2f);
            });
            yield return Wait(4.4f);

            // They sway, drop to their knees, and go down
            core.Go(31.8f, 3f);
            bool down = false, kneeling = false;
            var fellAt = wanderer.ground;
            Film((dt, t) =>
            {
                wanderer.walk = Mathf.MoveTowards(wanderer.walk, 0f, dt * 1.4f);
                wanderer.huddle = Mathf.Lerp(0.9f, 0.1f, t / 1.2f);
                wanderer.sway = Mathf.Sin(t * 5.2f) * 7f * Mathf.Clamp01(1.3f - t);
                wanderer.collapse = t < 0.9f ? 0f : t < 1.55f ? 0.45f * (t - 0.9f) / 0.65f : t < 2.35f ? 0.45f : 0.45f + 0.55f * Mathf.Clamp01((t - 2.35f) / 0.62f);
                if (!kneeling && t > 1.45f) { kneeling = true; PlayOnce(step, 1f); shake = 0.12f; }
                if (!down && wanderer.collapse >= 0.999f)
                {
                    down = true; alarming = false; shake = 0.5f; PlayOnce(snowfall, 1f);
                    lids.Set(0.45f); lids.Go(0f, 0.7f);
                }
                Aim(fellAt + new Vector3(3.5f, 0.62f, 1.5f), fellAt + new Vector3(0f, Mathf.Lerp(1.0f, 0.40f, (t - 1f) / 1.8f), 0.75f), 40f, 0f);
            });
            yield return Wait(5.0f);

            // A light in the storm
            wanderer.walk = 0f; wanderer.collapse = 1f; wanderer.sway = 0f;
            wanderer.Pose(0f);
            var face = new Vector3(wanderer.Head.position.x, Ground(0f, wanderer.Head.position.z) + 0.30f, wanderer.Head.position.z + 0.35f);
            wanderer.gameObject.SetActive(false);
            ui.Alert(false);
            alarming = false;
            dim.Go(0.85f, 1.5f); frost.Go(0.62f, 2f);
            heartRate = 1.1f; heartVolume = 0.75f;
            windLevel.Go(0.6f, 2f);
            james.gameObject.SetActive(true);
            lantern.gameObject.SetActive(true);
            lanternOut = true;
            lamp.Set(1f);
            Place(james, face.z + 17f, 180f, 0.5f);
            james.stepsPerSecond = 1.9f; james.raise = 0.85f; james.hunch = 9f;
            float stop = face.z + 1.42f;
            Film((dt, t) =>
            {
                March(dt, 2.05f, stop);
                Aim(face, face + new Vector3(0.30f, 0.62f + t * 0.05f, 6f), 47f, 13f);
                lids.Set(0.14f + Mathf.Max(0f, Mathf.Sin(t * 1.35f)) * 0.30f);
            });
            yield return Wait(4.6f);

            // He runs the last steps
            wanderer.gameObject.SetActive(true);
            lids.Go(0f, 0.5f); dim.Go(0.35f, 0.9f); frost.Go(0.45f, 1f);
            Film((dt, t) =>
            {
                March(dt, 2.35f, stop);
                float kneel = Mathf.SmoothStep(0f, 1f, (t - 2.7f) / 0.9f);
                james.kneel = kneel; james.hunch = 9f + 15f * kneel; james.headPitch = 12f * kneel;
                james.raise = Mathf.Lerp(0.85f, 0.30f, kneel);
                Aim(new Vector3(face.x - 4.3f, Ground(face.x - 4.3f, face.z) + 0.75f, face.z - 0.7f + t * 0.10f), new Vector3(face.x, face.y + 0.62f, face.z + 1.35f), 44f, 0f);
            });
            yield return Wait(4.2f);

            // James
            wanderer.gameObject.SetActive(false);
            dim.Go(0.30f, 1.2f); frost.Go(0.48f, 1f); windLevel.Go(0.28f, 1.5f); storm.Go(0.8f, 3f);
            look = face + Vector3.forward * 3f;
            Film((dt, t) =>
            {
                March(dt, 2.35f, stop);
                james.kneel = Mathf.MoveTowards(james.kneel, 1f, dt * 1.2f);
                james.raise = 0.30f;
                james.hunch = 24f + Mathf.Sin(t * 0.8f) * 2f;
                james.headPitch = 14f + Mathf.Sin(t * 1.7f) * 2.5f + (voice.isPlaying ? Mathf.Sin(t * 7f) * 1.2f : 0f);
                james.headYaw = Mathf.Sin(t * 0.55f) * 4f;
                look = Vector3.Lerp(look, james.Head.position + new Vector3(0.05f, 0.05f, 0f), Mathf.Min(1f, dt * 2.6f));
                Aim(face + new Vector3(0f, Mathf.Sin(t * 1.1f) * 0.012f, 0f), look, 41f, 11f - Mathf.Min(5f, t * 0.4f));
            });
            string name = string.IsNullOrWhiteSpace(save?.look.callsign) ? "WANDERER" : save.look.callsign.Trim().Replace("<", "").Replace(">", "");
            for (int i = 0; i < James.Length && !skip; i++)
            {
                heartRate = 1f - i * 0.08f; heartVolume = 0.60f - i * 0.05f;
                yield return Line(string.Format(James[i], name), i);
                if (i == James.Length - 1) break;
                lids.Go(i >= 2 ? 0.85f : 0.55f, 0.5f);
                yield return Wait(0.5f);
                lids.Go(i >= 2 ? 0.28f : 0.08f, 0.7f);
                yield return Wait(0.45f);
            }

            // Darkness
            ui.Hush();
            lids.Go(1f, 2.2f); dim.Go(1f, 2f); windLevel.Go(0f, 3.5f); heartRate = 0.55f; heartVolume = 0.4f;
            yield return Wait(2.6f);
            skip = false;
            voice.Stop();
            alarming = false;
            heartRate = 0f;
            foreach (var hide in new Action<bool>[] { ui.Place, ui.Alert, ui.Letterbox }) hide(false);
            ui.FadeColour = Palette.Void;
            fade.Set(1f); lids.Set(0f); frost.Set(0f); windLevel.Go(0f, 0.6f);
            ui.Hint(false);
            if (Cutscenes.On) yield break;
            ui.Chapter(true);
            yield return Wait(4.2f);
            ui.Chapter(false);
            yield return Wait(1.2f);
        }

        /// <summary>Chapter I has begun: keep it in the save, so Continue goes straight past the prologue.</summary>
        IEnumerator Leave()
        {
#if UNITY_EDITOR
            if (preview) { UnityEditor.EditorApplication.ExitPlaymode(); yield break; }
#endif
            if (Cutscenes.On)
            {
                ui.FadeColour = Palette.Void;
                fade.Set(1f);
                windLevel.Go(0f, 0.4f);
                yield return new WaitForSeconds(0.5f);
                yield return SceneManager.LoadSceneAsync(Cutscenes.Menu);
                yield break;
            }
            if (save != null && save.chapter < 1)
            {
                save.chapter = 1;
                save.location = "Research station";
                save.station = new StationProgress();
                SaveSystem.Write(save);
            }
            AudioDirector.Instance?.FadeMusic(0.25f, 2f);
            string scene = Array.Find(new[] { stationScene, worldScene }, Application.CanStreamedLevelBeLoaded) ?? "Expedition";
            yield return SceneManager.LoadSceneAsync(scene);
        }

        // ------------------------------------------------------------ actors and camera

        void Place(PrologueActor actor, float z, float yaw, float x = 0f)
        {
            actor.ground = new Vector3(x, Ground(x, z), z);
            actor.yaw = yaw;
            actor.collapse = actor.kneel = actor.sway = actor.headPitch = actor.headYaw = 0f;
            actor.walk = 1f;
        }

        void Trudge(float dt, float speed)
        {
            wanderer.walk = Mathf.Lerp(0.55f, 1f, speed);
            Move(wanderer, 0f, wanderer.ground.z + speed * dt);
        }

        void March(float dt, float speed, float stop)
        {
            float z = Mathf.Max(stop, james.ground.z - speed * dt);
            james.walk = Mathf.MoveTowards(james.walk, z > stop ? 1f : 0f, dt * 3.5f);
            Move(james, Mathf.Lerp(0.16f, 0.5f, (z - stop) / 6f), z);
        }

        void Move(PrologueActor actor, float x, float z) =>
            actor.ground = new Vector3(x, Mathf.Lerp(actor.ground.y, Ground(x, z), 0.2f), z);

        float Ground(float x, float z) => field.Height(x, z) - 0.05f;

        void Film(Action<float, float> frame) { shot = frame; shotTime = 0f; }

        void Aim(Vector3 from, Vector3 at, float fov, float tilt)
        {
            view.transform.SetPositionAndRotation(from, Quaternion.LookRotation(at - from, Vector3.up) * Quaternion.Euler(0f, 0f, tilt));
            view.fieldOfView = fov;
        }

        static Vector3 Along(IReadOnlyList<Vector3> p, float u)
        {
            float s = Mathf.Clamp01(u) * (p.Count - 1);
            int i = Mathf.Min((int)s, p.Count - 2);
            float t = s - i;
            Vector3 a = p[Mathf.Max(i - 1, 0)], b = p[i], c = p[i + 1], d = p[Mathf.Min(i + 2, p.Count - 1)];
            return 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
        }

        void Enter(GameObject world, Material sky)
        {
            space.SetActive(world == space);
            ice.SetActive(world == ice);
            RenderSettings.skybox = sky;
        }

        // ------------------------------------------------------------ words and sound

        IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds && !skip; t += Time.deltaTime) yield return null;
        }

        IEnumerator Line(string text, int index)
        {
            ui.Speak("JAMES BROWN");
            Speak(jamesVoices, index);
            float length = Length(jamesVoices, index, 0f), rate = length > 0f ? Mathf.Clamp(length * 0.82f / text.Length, 0.012f, 0.05f) : 0.03f;
            float hold = Mathf.Max(length + 0.55f, text.Length * rate + 1.4f);
            james.Body.Speak(voice, text, length > 0f ? length : text.Length * 0.055f);
            next = false;
            bool whole = false;
            for (float t = 0f; t < hold && !skip; t += Time.deltaTime)
            {
                if (next)
                {
                    next = false;
                    if (whole) break;
                    // All the words, while the voice goes on
                    whole = true;
                }
                int shown = whole ? text.Length : (int)(t / rate);
                whole = shown >= text.Length;
                ui.Type(text, shown);
                yield return null;
            }
            voice.Stop();
            james.Body.Hush();
            ui.Hush();
        }

        static float Length(AudioClip[] clips, int i, float fallback) => i < clips.Length && clips[i] != null ? clips[i].length : fallback;

        void Speak(AudioClip[] clips, int i)
        {
            if (i >= clips.Length || clips[i] == null) return;
            voice.clip = clips[i];
            voice.volume = GameSettings.Master;
            voice.Play();
        }

        void PlayOnce(AudioClip clip, float volume)
        {
            if (clip == null) return;
            effects.volume = 1f;
            effects.PlayOneShot(clip, volume * GameSettings.Master * GameSettings.Effects);
        }

        // ------------------------------------------------------------ every frame

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            foreach (var dial in new[] { fade, frost, lids, dim, core, storm, mist, snowOn, windLevel, lamp, sol }) dial.Tick(dt);

            bool onIce = ice.activeSelf;
            if (onIce)
            {
                float gust = 0.78f + 0.30f * Mathf.Sin(Time.time * 0.6f) + 0.14f * Mathf.Sin(Time.time * 1.7f);
                windOffset += new Vector3(-15f, -2.4f, 5f) * ((0.25f + 0.75f * storm.now) * gust * dt);
            }
            shotTime += dt;
            shot?.Invoke(dt, shotTime);

            if (onIce)
            {
                if (wanderer.gameObject.activeSelf) wanderer.Pose(dt);
                if (james.gameObject.activeSelf) james.Pose(dt);
                if (wanderer.Stepped && wanderer.gameObject.activeSelf && wanderer.collapse <= 0f) PlayOnce(step, 0.16f);
                if (james.Stepped && james.gameObject.activeSelf) PlayOnce(step, 0.30f);
                PushWeather();
            }
            if (shake > 0f && !GameSettings.ReducedMotion)
                view.transform.position += new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f) * (shake * 0.10f);
            shake = Mathf.Max(0f, shake - dt * 1.4f);

            if (heartRate > 0f && (nextBeat -= dt) <= 0f) { nextBeat = 1f / heartRate; PlayOnce(heart, heartVolume); }
            if (alarming && (nextAlarm -= dt) <= 0f) { nextAlarm = 1.6f; PlayOnce(alarm, 0.22f); }
            windSource.volume = windLevel.now * GameSettings.Master * GameSettings.Effects;

            ui.Fade = fade.now; ui.Frost = frost.now; ui.Lids = lids.now; ui.Temperature = core.now;
            fading.weight = dim.now;
        }

        void PushWeather()
        {
            air.towardStar = -moon.transform.forward;
            air.density = Mathf.Lerp(0.0011f, 0.105f, Mathf.Pow(mist.now, 1.9f));
            air.seaLevel = Mathf.Lerp(-6f, 0f, mist.now);
            air.heightFalloff = Mathf.Lerp(0.020f, 0.075f, mist.now);
            air.clearDistance = Mathf.Lerp(20f, 1.2f, mist.now);
            var night = Color.Lerp(new Color(0.036f, 0.058f, 0.098f), new Color(0.066f, 0.093f, 0.138f), mist.now);
            float warm = 0f;
            if (lanternOut)
            {
                float flicker = 1f + 0.05f * Mathf.Sin(Time.time * 11f) + 0.04f * Mathf.Sin(Time.time * 23f);
                // He carries it in, then stands it in the snow beside him to have a hand free.
                var stood = new Vector3(james.ground.x - 0.66f, Ground(james.ground.x - 0.66f, james.ground.z - 0.30f) + 0.20f, james.ground.z - 0.30f);
                lantern.position = Vector3.Lerp(james.Palm + new Vector3(0f, -0.17f, 0f), stood, Mathf.SmoothStep(0f, 1f, james.kneel * 1.2f));
                lantern.rotation = Quaternion.Euler(Mathf.Sin(Time.time * 3.1f) * 7f * (1f - james.kneel), 0f, Mathf.Sin(Time.time * 2.3f) * 9f * (1f - james.kneel));
                lanternLight.intensity = 2.1f * lamp.now * flicker;
                Shader.SetGlobalVector(LampId, new Vector4(lantern.position.x, lantern.position.y, lantern.position.z, 13f));
                Shader.SetGlobalVector(LampColourId, new Vector4(1f, 0.56f, 0.24f, 0f) * (1.25f * lamp.now * flicker));
                warm = Mathf.Clamp01(1f - (lantern.position - view.transform.position).magnitude / 9f) * 0.05f;
            }
            else Shader.SetGlobalVector(LampColourId, Vector4.zero);
            // The suit's own collar light. It stutters while the heating core fails, and goes out with it.
            var head = wanderer.Head;
            suitLight.transform.position = head.position + wanderer.transform.forward * 0.80f + wanderer.transform.up * 0.05f;
            float failing = alarming && Mathf.PerlinNoise(Time.time * 9f, 0.5f) > 0.58f ? 0.35f : 1f;
            suitLight.intensity = 0.30f * failing * Mathf.Clamp01(1f - wanderer.collapse * 1.3f);
            air.mist = night + new Color(1f, 0.55f, 0.26f) * warm;
            air.mistTowardStar = air.mist * 1.6f;
            var toward = -moon.transform.forward;
            Shader.SetGlobalVector(MoonId, new Vector4(toward.x, toward.y, toward.z, Mathf.Lerp(0.62f, 0.34f, mist.now)));
            moon.intensity = Mathf.Lerp(1.15f, 0.55f, mist.now);
            Shader.SetGlobalVector(WindId, windOffset);
            Shader.SetGlobalVector(StormId, new Vector4(storm.now, 1f, snowOn.now, 0f));
            Shader.SetGlobalVector(TrailId, new Vector4(-40f, wanderer.ground.z - 0.15f, 0f, trail ? 1f : 0f));
        }
    }
}
