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
    /// The first place to walk around in: the ice by a lantern, where the residents of this world spend their time.
    /// Moves the player, the camera and the weather, and runs conversations. Chapter I can grow from here.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class FrontierDirector : MonoBehaviour
    {
        const float Bounds = 30f, WalkSpeed = 1.9f, RunSpeed = 4.2f, TalkDistance = 2.9f;
        const string Here = "Antarctica";

        [SerializeField] Camera view;
        [SerializeField] Atmosphere air;
        [SerializeField] Light moon, lanternLight, suitLight;
        [SerializeField] SpeciesCatalog catalog;
        [SerializeField] IceField field;
        [SerializeField] MeshFilter flakes, veils;
        [SerializeField] Transform lantern;
        [SerializeField] AudioClip wind, step;
        [SerializeField] string menuScene = "MainMenu";

        static readonly int LampId = Shader.PropertyToID("_NVLamp"), LampColourId = Shader.PropertyToID("_NVLampColor"),
            WindId = Shader.PropertyToID("_NVWindOffset"), StormId = Shader.PropertyToID("_NVStorm"),
            TrailId = Shader.PropertyToID("_NVTrail"), MoonId = Shader.PropertyToID("_NVMoon");

        FrontierView ui;
        PauseMenu pause;
        ResidentCrowd crowd;
        PrologueActor player;
        AudioSource effects, windSource;
        ExpeditionSave save;
        Speech speech;
        ResidentAgent talkingTo;
        Vector3 windOffset, eye;
        Vector2 at = new Vector2(1.6f, -6.5f);
        float heading, pace, orbit = -14f, tilt = 9f, fade = 1f;
        bool leaving, placed, real;

        void Start()
        {
            save = SaveSystem.Load();
            real = save != null;
            save ??= new ExpeditionSave();
            if (save.place.scene == Here)
            {
                at = new Vector2(save.place.x, save.place.z);
                heading = save.place.heading;
                orbit = save.place.orbit;
            }
            speech = new Speech(Resources.Load<TextAsset>("ResidentLines").text, save.look.callsign, Residents.Antarctica);
            bool rich = QualitySettings.GetQualityLevel() > 0;
            flakes.sharedMesh = PrologueMeshes.Flakes(rich ? 26000 : 11000);
            veils.sharedMesh = PrologueMeshes.Veils(30f, 17f, 9f, 4.5f);

            player = PrologueActor.Cast("Wanderer", save.look, catalog, transform);
            player.ground = Stand(at);
            player.hunch = 3f;
            crowd = new GameObject("Residents").AddComponent<ResidentCrowd>();
            crowd.Player = at;
            crowd.Begin(save.residents, catalog, Ground, speech, rich ? 6 : 3);

            var root = GetComponent<UIDocument>().rootVisualElement;
            ui = new FrontierView(root, save.residents.Count);
            pause = new PauseMenu(root, Snapshot, ui.Refocus, () => { if (!leaving) StartCoroutine(Leave()); });
            ui.Cancelled += () => { if (talkingTo != null) StopTalking(); else if (!leaving && !pause.JustChanged) pause.Show(); };
            ui.Dragged += delta => { orbit += delta.x * 0.22f; tilt = Mathf.Clamp(tilt + delta.y * 0.12f, -6f, 48f); };
            crowd.Said += (agent, text) => ui.Log(agent, text);

            effects = Source(false);
            windSource = Source(true);
            windSource.clip = wind;
            windSource.Play();
            lantern.position = Stand(Vector2.zero) + new Vector3(0f, 0.12f, 0f);
            AudioDirector.Instance?.FadeMusic(0.35f, 3f);
        }

        /// <summary>For the save slots: the game with the wanderer standing where they stand now.</summary>
        ExpeditionSave Snapshot()
        {
            if (!real) return null;
            save.place = new Place { scene = Here, x = at.x, z = at.y, heading = heading, orbit = orbit };
            SaveSystem.Write(save);
            return save;
        }

        void OnDisable()
        {
            Time.timeScale = 1f;
            foreach (int id in new[] { LampId, LampColourId, WindId, StormId, TrailId, MoonId }) Shader.SetGlobalVector(id, Vector4.zero);
        }

        AudioSource Source(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            return source;
        }

        float Ground(float x, float z) => field.Height(x, z) - 0.05f;
        Vector3 Stand(Vector2 p) => new Vector3(p.x, Ground(p.x, p.y), p.y);

        // ------------------------------------------------------------ talking

        void StartTalking(ResidentAgent who)
        {
            talkingTo = who;
            crowd.Attend(who);
            Offer(speech.Say("toPlayer", who.who, who.mind));
        }

        void Offer(string line)
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            ui.Talk(talkingTo, line,
                ("What are you up to?", () => Offer(speech.Say("doing", r, mind))),
                ("Tell me about yourself.", () => Offer(speech.Introduce(r, mind))),
                ("What is this place like?", () => Offer(speech.About(UnityEngine.Random.value < 0.6f ? "place.antarctica" : "place.any", r, mind))),
                ("Goodbye.", StopTalking));
        }

        void StopTalking()
        {
            var who = talkingTo;
            talkingTo = null;
            ui.StopTalking();
            crowd.Dismiss(speech.Say("farewell", who.who, who.mind));
        }

        // ------------------------------------------------------------ every frame

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (!leaving) fade = Mathf.MoveTowards(fade, 0f, dt / 1.6f);

            var (move, run, turn, talk) = talkingTo == null && !leaving && !pause.Open && !pause.JustChanged ? ReadControls() : default;
            orbit += turn.x * 140f * dt;
            tilt = Mathf.Clamp(tilt - turn.y * 80f * dt, -6f, 48f);
            Walk(move, run, dt);

            crowd.Player = at;
            crowd.Tick(dt, DateTime.UtcNow);
            pause.Tick();
            var near = talkingTo == null ? crowd.Nearest(TalkDistance) : null;
            ui.Prompt(near);
            if (talk && near != null) StartTalking(near);

            Look(dt);
            // Nobody is seen from the inside when the camera backs into them.
            foreach (var a in crowd.Around)
            {
                var way = a.actor.ground - eye;
                a.actor.gameObject.SetActive(a == talkingTo || way.x * way.x + way.z * way.z > 0.8f);
            }
            PushWeather(dt);
            windSource.volume = 0.16f * GameSettings.Master * GameSettings.Effects;
            ui.Tick(dt, fade, crowd.Around, talkingTo, view);
        }

        static (Vector2 move, bool run, Vector2 turn, bool talk) ReadControls()
        {
            Vector2 move = Vector2.zero, turn = Vector2.zero;
            bool run = false, talk = false;
            var keys = Keyboard.current;
            if (keys != null)
            {
                move.x = (keys.dKey.isPressed || keys.rightArrowKey.isPressed ? 1f : 0f) - (keys.aKey.isPressed || keys.leftArrowKey.isPressed ? 1f : 0f);
                move.y = (keys.wKey.isPressed || keys.upArrowKey.isPressed ? 1f : 0f) - (keys.sKey.isPressed || keys.downArrowKey.isPressed ? 1f : 0f);
                run = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed;
                talk = keys.eKey.wasPressedThisFrame;
            }
            var pad = Gamepad.current;
            if (pad != null)
            {
                move += pad.leftStick.ReadValue();
                turn = pad.rightStick.ReadValue();
                run |= pad.leftStick.ReadValue().magnitude > 0.92f;
                talk |= pad.buttonSouth.wasPressedThisFrame;
            }
            return (Vector2.ClampMagnitude(move, 1f), run, turn, talk);
        }

        void Walk(Vector2 move, bool run, float dt)
        {
            float wanted = move.magnitude * (run ? RunSpeed : WalkSpeed);
            pace = Mathf.MoveTowards(pace, wanted, dt * 9f);
            if (wanted > 0.05f)
            {
                float goal = orbit + Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg;
                heading = Mathf.MoveTowardsAngle(heading, goal, 420f * dt);
            }
            else if (talkingTo != null)
            {
                var way = talkingTo.at - at;
                heading = Mathf.MoveTowardsAngle(heading, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 240f * dt);
            }
            float a = heading * Mathf.Deg2Rad;
            at = Vector2.ClampMagnitude(at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (pace * dt), Bounds);

            var stand = Stand(at);
            player.ground = new Vector3(stand.x, Mathf.Lerp(player.ground.y, stand.y, Mathf.Min(1f, dt * 14f)), stand.z);
            player.yaw = heading;
            player.walk = Mathf.Clamp01(pace / WalkSpeed);
            player.stepsPerSecond = Mathf.Lerp(1.9f, 3.1f, Mathf.InverseLerp(WalkSpeed, RunSpeed, pace));
            player.hunch = Mathf.MoveTowards(player.hunch, pace > 2.4f ? 11f : 3f, dt * 26f);
            player.Pose(dt);
            if (player.Stepped) effects.PlayOneShot(step, 0.16f * GameSettings.Master * GameSettings.Effects);
        }

        void Look(float dt)
        {
            Vector3 focus = player.ground + new Vector3(0f, 1.38f, 0f), wanted;
            float distance = 4.6f;
            if (talkingTo != null)
            {
                // Over the player's shoulder, with the face of whoever is speaking in the light.
                var them = talkingTo.actor.ground + new Vector3(0f, 1.42f, 0f);
                var line = (them - focus).normalized;
                var side = Vector3.Cross(Vector3.up, line);
                focus = Vector3.Lerp(focus, them, 0.75f);
                wanted = player.ground + new Vector3(0f, 1.72f, 0f) - line * 1.55f + side * 0.85f;
            }
            else wanted = focus - Quaternion.Euler(tilt, orbit, 0f) * new Vector3(0f, 0f, distance);
            wanted.y = Mathf.Max(wanted.y, Ground(wanted.x, wanted.z) + 0.35f);

            float blend = placed ? 1f - Mathf.Exp(-dt * (talkingTo != null ? 4f : 11f)) : 1f;
            eye = Vector3.Lerp(eye, wanted, blend);
            var towards = Quaternion.LookRotation(focus - eye, Vector3.up);
            view.transform.SetPositionAndRotation(eye, placed ? Quaternion.Slerp(view.transform.rotation, towards, blend) : towards);
            view.fieldOfView = Mathf.Lerp(view.fieldOfView, talkingTo != null ? 36f : 48f, placed ? blend * 0.5f : 1f);
            placed = true;
        }

        void PushWeather(float dt)
        {
            // A calm night: the storm that brought them here has blown itself out.
            windOffset += new Vector3(-3.2f, -0.9f, 1.1f) * dt;
            var toward = -moon.transform.forward;
            air.towardStar = toward;
            air.density = 0.0016f;
            air.seaLevel = -6f;
            air.heightFalloff = 0.02f;
            air.clearDistance = 20f;
            air.mist = new Color(0.036f, 0.058f, 0.098f);
            air.mistTowardStar = air.mist * 1.6f;
            float flicker = 1f + 0.05f * Mathf.Sin(Time.time * 11f) + 0.04f * Mathf.Sin(Time.time * 23f);
            lanternLight.intensity = 3.2f * flicker;
            suitLight.transform.position = player.ground + new Vector3(0f, 1.75f, 0f) + Quaternion.Euler(0f, heading, 0f) * new Vector3(0f, 0f, 0.8f);
            Shader.SetGlobalVector(LampId, new Vector4(lantern.position.x, lantern.position.y + 0.25f, lantern.position.z, 13f));
            Shader.SetGlobalVector(LampColourId, new Vector4(1f, 0.56f, 0.24f, 0f) * (1.15f * flicker));
            Shader.SetGlobalVector(MoonId, new Vector4(toward.x, toward.y, toward.z, 0.62f));
            Shader.SetGlobalVector(WindId, windOffset);
            Shader.SetGlobalVector(StormId, new Vector4(0.10f, 1f, 0.12f, 0f));
        }

        IEnumerator Leave()
        {
            leaving = true;
            Snapshot();
            AudioDirector.Instance?.Play(Cue.Back);
            for (; fade < 1f; fade = Mathf.MoveTowards(fade, 1f, Time.unscaledDeltaTime / 0.5f)) yield return null;
            yield return SceneManager.LoadSceneAsync(menuScene);
        }
    }
}
