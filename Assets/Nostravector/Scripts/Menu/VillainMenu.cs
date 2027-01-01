using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The main menu of a villain. The ridge is for everybody else; they stand in the dark and hold the world, and the dark looks back.
    /// Built when it is first needed. Reduced motion takes the blackouts, the jolts and the shocks out of it.
    /// </summary>
    [DefaultExecutionOrder(1100)]       // after the face has been put on
    public class VillainMenu : MonoBehaviour
    {
        const float Angle = 42f, Away = 1.12f, Eyes = 0.60f, Aim = 0.70f, Aside = 0.36f, Letter = 0.052f, Stay = 3.6f, Falling = MainMenuController.LaunchTime;

        static readonly int Open = Shader.PropertyToID("_Open"), Fear = Shader.PropertyToID("_Fear"), Near = Shader.PropertyToID("_Near"),
            Beat = Shader.PropertyToID("_Beat"), Look = Shader.PropertyToID("_Look"), Crush = Shader.PropertyToID("_Crush"), Colour = Shader.PropertyToID("_Color");
        static readonly string[] Lies = { "OBEY", "NO EXIT", "BEHIND YOU", "HE SEES YOU", "TOO LATE", "KNEEL", "DON’T", "WAKE UP", "IT KNOWS", "STAY" };

        WandererStage stage;
        MenuCamera menuCamera;
        Camera view;
        VillainOverlay overlay;
        VillainLines book;
        VisualElement screen;
        List<VisualElement> menu;

        Ridge ridge;
        Material sky, earth;
        Transform globe;
        Light front, under, left, right;
        readonly Renderer[] pupils = new Renderer[4];
        MaterialPropertyBlock glint;
        Volume grade;
        ChromaticAberration fringe;
        LensDistortion bulge;
        Vignette edge;

        WandererBody body;
        VillainBody villain;
        float stoop;        // how much further back the camera stands for somebody whose head is well ahead of their feet
        AudioSource source;
        AudioClip heart, snap, hiss, whisper, crunch, dread, breathing;

        List<string> lines = new List<string>();
        string who = "", saying = "";
        int next;
        float said, pause;
        float beat, beatIn, torn, tearIn = 2f, jolt, lights = 1f, blink, wordIn = 3f, darkIn = 14f, breathIn = 5f, near, awake, spin, lieIn = 7f, lying;
        float shockIn = 45f, shock = -1f, falling = -1f;
        MenuItem liar;
        string truth;

        public bool On { get; private set; }
        /// <summary>The player is reading something else. The villain waits, and says nothing.</summary>
        public bool Quiet { get => quiet || falling >= 0f; set => quiet = value; }
        bool quiet;

        static bool Gentle => GameSettings.ReducedMotion;

        public static VillainMenu Begin(WandererStage stage, MenuCamera menuCamera, VisualElement screen, List<VisualElement> menu)
        {
            var m = new GameObject("Villain's Menu").AddComponent<VillainMenu>();
            m.stage = stage; m.menuCamera = menuCamera; m.screen = screen; m.menu = menu;
            m.view = menuCamera.GetComponent<Camera>();
            return m;
        }

        /// <summary>From the ridge into the dark, or back.</summary>
        public void Turn(bool on, ExpeditionSave save)
        {
            if (on)
            {
                if (globe == null) Build();
                var look = save?.look ?? new WandererLook();
                lines = book.For(look.species, save?.chapter ?? 0, save != null && save.station.slept);
                who = look.callsign;
                if (Throne(save) is Resident emperor) { lines = VillainLines.Shuffled(save.station.usurper ? System.Array.FindAll(Reigns, l => !l.Contains("Ancin")) : Reigns); who = emperor.look.callsign; }
                next = 0; saying = ""; pause = 1.6f;
            }
            if (on == On) return;
            On = on;
            screen.EnableInClassList("is-nightmare", on);
            overlay?.Clear();
            if (overlay != null) overlay.Shown = on;
            if (globe != null) globe.parent.gameObject.SetActive(on);
            if (grade != null) grade.enabled = on;
            if (on)
            {
                ridge.Hide(sky, new Color(0.016f, 0.005f, 0.006f), new Color(0.024f, 0.006f, 0.005f), new Color(0.040f, 0.009f, 0.004f), 0.12f);
                AudioDirector.Instance?.Haunt(Resources.Load<AudioClip>("Menu/Theme_Villain"), 0.72f);
                Tear(0.5f);
                lights = 0f;
                blink = 0.35f;
                shock = falling = -1f;
            }
            else
            {
                Truth();
                ridge.Show();
                menuCamera.Held = null;
                if (villain != null) villain.Release();
                villain = null;
                body = null;
                if (stage != null) stage.Settle();
            }
        }

        /// <summary>The Emperor of the Terran Empire, for whoever is at war with it and no villain: the world on the main menu is in those hands then.</summary>
        public static Resident Throne(ExpeditionSave save)
        {
            var s = save?.space?.state;
            if (s?.empires == null || s.wars == null || save.chapter < 5 || save.standing?.Side == Alignment.Villain || !s.wars.Exists(w => w.with == Diplomacy.Terran && !w.won)) return null;
            return s.empires.Find(e => e.kind == "terran") is Empire t ? save.residents?.Find(r => r.id == t.ruler) : null;
        }

        static readonly string[] Reigns =
        {
            "New London is mine. Look how small it is from up here.", "Hawthorne held this in his dreams. I hold it in my hands.", "You are at war with the Earth, wanderer. Say that out loud, and listen to yourself.", "Ancin left the lights on when he ran. I thought that was considerate.",
            "One Earth. One people. One throne. It is not a difficult song.", "You could have been a guest at the coronation.", "I was nobody. You walked past me for years.", "They will not ask who was right. They will ask whose flag it is.", "Come to the House. Bring whoever you like. It has six hundred and fifty seats.",
            "Turn round. That light behind you was the last one that did not belong to me."
        };

        /// <summary>The wanderer who is played now is no villain: their own music comes back too.</summary>
        public void Forget() => AudioDirector.Instance?.Unhaunt();

        /// <summary>The game begins: into the world they hold.</summary>
        public void Fall()
        {
            if (!On) return;
            falling = 0f;
            overlay.Say("", "");
            Play(crunch, 0.7f);
            Play(dread, 0.5f);
        }

        void OnDestroy()
        {
            Truth();
            if (screen != null) screen.RemoveFromClassList("is-nightmare");
            overlay?.Remove();
            if (menuCamera != null) menuCamera.Held = null;
            if (sky != null) Destroy(sky);
            if (earth != null) Destroy(earth);
            if (grade != null && grade.profile != null) Destroy(grade.profile);
        }

        // ------------------------------------------------------------ putting it together

        void Build()
        {
            ridge = new Ridge(stage);
            book = VillainLines.Load();
            overlay = new VillainOverlay(screen);
            sky = new Material(Resources.Load<Material>("Menu/Nightmare"));
            earth = new Material(Resources.Load<Material>("Menu/HeldWorld"));

            var set = new GameObject("Nightmare").transform;
            set.SetParent(transform, false);
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(ball.GetComponent<Collider>());
            ball.name = "The World";
            globe = ball.transform;
            globe.SetParent(set, false);
            var skin = ball.GetComponent<MeshRenderer>();
            skin.sharedMaterial = earth;
            skin.shadowCastingMode = ShadowCastingMode.Off;

            // The world lights them from below, and the smoke from behind.
            front = Lamp("Firelight", LightType.Point, new Color(1f, 0.30f, 0.09f), true, set);
            under = Lamp("Embers", LightType.Point, new Color(1f, 0.20f, 0.06f), false, set);
            left = Lamp("Red Rim", LightType.Spot, new Color(1f, 0.10f, 0.07f), false, set);
            right = Lamp("Pale Rim", LightType.Spot, new Color(0.85f, 0.16f, 0.13f), false, set);

            var glow = Resources.Load<Material>("Menu/EyeGlow");
            glint = new MaterialPropertyBlock();
            for (int i = 0; i < pupils.Length; i++)
            {
                var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(quad.GetComponent<Collider>());
                quad.name = "Eye";
                quad.transform.SetParent(set, false);
                pupils[i] = quad.GetComponent<Renderer>();
                pupils[i].sharedMaterial = glow;
                pupils[i].shadowCastingMode = ShadowCastingMode.Off;
                pupils[i].enabled = false;
            }

            grade = gameObject.AddComponent<Volume>();
            grade.isGlobal = true;
            grade.priority = 50f;
            grade.profile = ScriptableObject.CreateInstance<VolumeProfile>();
            fringe = grade.profile.Add<ChromaticAberration>();
            bulge = grade.profile.Add<LensDistortion>();
            edge = grade.profile.Add<Vignette>();
            edge.color.Override(new Color(0.07f, 0f, 0f));
            edge.smoothness.Override(0.62f);
            var grain = grade.profile.Add<FilmGrain>();
            grain.type.Override(FilmGrainLookup.Medium3);
            grain.intensity.Override(0.42f);
            grain.response.Override(0.55f);

            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            AudioClip Clip(string name) => Resources.Load<AudioClip>("Menu/" + name);
            heart = Clip("Heart"); snap = Clip("Snap"); hiss = Clip("Static"); whisper = Clip("Whisper"); crunch = Clip("Crunch"); dread = Clip("Dread"); breathing = Clip("Breath");
        }

        public static Light Lamp(string name, LightType type, Color colour, bool shadows, Transform set)
        {
            var l = new GameObject(name).AddComponent<Light>();
            l.transform.SetParent(set, false);
            l.type = type;
            l.color = colour;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            if (type == LightType.Spot) { l.spotAngle = 60f; l.innerSpotAngle = 30f; }
            return l;
        }

        void Play(AudioClip clip, float loud, float pitch = 1f)
        {
            if (clip == null) return;
            source.pitch = pitch;
            source.PlayOneShot(clip, loud * GameSettings.Master * GameSettings.Effects);
        }

        void Take()
        {
            if (body == stage.Body && villain != null || stage.Body == null) return;
            body = stage.Body;
            villain = VillainBody.Take(body);
            stoop = villain == null ? 0f : 1.5f * Mathf.Max(0f, Vector3.Dot(villain.HeadAt - body.transform.position, body.transform.forward) - 0.35f);
            if (villain == null) return;
            villain.Cracked += force => { jolt = Mathf.Max(jolt, force); if (!Quiet) Play(snap, 0.35f + force, Random.Range(0.8f, 1.2f)); if (Random.value < 0.6f) Tear(0.15f); };
            villain.Laughed += () =>
            {
                if (Quiet) return;
                overlay.Laugh(VillainLines.Any(book.laughs));
                jolt = Mathf.Max(jolt, 0.3f);
                Tear(0.3f);
                for (int i = 0; i < 3; i++) overlay.Flash(Random.value < 0.5f ? "ha" : "HA", 0.7f);
            };
            villain.Crushed += () =>
            {
                jolt = Mathf.Max(jolt, 0.45f);
                Tear(0.15f);
                if (Quiet) return;
                Play(crunch, 0.8f);
                overlay.Flash(VillainLines.Any(book.crushes), 1.9f);
            };
        }

        void Tear(float seconds)
        {
            if (Gentle) return;
            torn = Mathf.Max(torn, seconds);
            if (!Quiet && hiss != null) Play(hiss, 0.10f + 0.2f * seconds, Random.Range(0.85f, 1.15f));
        }

        // ------------------------------------------------------------ every frame

        void Update()
        {
            if (!On) return;
            Take();
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            bool still = villain != null && villain.Still, eager = villain != null && villain.Eager;

            // When they stop dead, so does the heart.
            beat = Mathf.Max(0f, beat - dt * 3.2f);
            if (!still && (beatIn -= dt) <= 0f) { beatIn = eager ? 0.46f : Random.Range(0.86f, 0.96f); beat = 1f; Play(heart, eager ? 0.55f : 0.38f); }
            torn = Mathf.Max(0f, torn - dt);
            jolt = Mathf.Max(0f, jolt - dt * 1.4f);
            if ((tearIn -= dt) <= 0f)
            {
                tearIn = Random.Range(1.6f, 4.8f);
                Tear(Random.Range(0.12f, 0.4f));
                // Every time the lights go out, the people stand somewhere else.
                if (!Gentle && Random.value < 0.15f) { blink = Mathf.Max(blink, 0.07f); near = Random.value < 0.4f ? 0f : Random.Range(0.3f, 1f); }
            }
            blink = Mathf.Max(0f, blink - dt);

            Shock(dt);
            if (!Quiet) { Speak(dt, still); Haunt(dt, still); } else overlay.Line = 0f;
            Lie(dt);

            awake = Mathf.MoveTowards(awake, still || shock >= 0f || falling >= 0f ? 1f : 0f, dt * (still ? 9f : 0.7f));
            lights = blink > 0f ? 0f : 1f;
            overlay.Tick(dt, Mathf.Clamp01(torn * 3f), lights);

            fringe.intensity.Override(Gentle ? 0.12f : 0.22f + 0.10f * beat + (torn > 0f ? 0.7f : 0f));
            bulge.intensity.Override(Gentle ? -0.08f : -0.13f - 0.03f * beat + (torn > 0f ? Random.Range(-0.28f, 0.14f) : 0f));
            edge.intensity.Override(0.40f + 0.10f * beat + (eager ? 0.05f : 0f));
            Frame(dt);
        }

        void Speak(float dt, bool still)
        {
            if (shock >= 0f) return;
            if (saying.Length == 0)
            {
                if ((pause -= dt) > 0f || lines.Count == 0) return;
                saying = lines[next];
                next = (next + 1) % lines.Count;
                said = 0f;
                overlay.Say(saying, who);
                if (body != null) body.Speak(null, saying, saying.Length * Letter);
                return;
            }
            if (!still) said += dt;             // they hang in the middle of a word
            overlay.Type(Mathf.FloorToInt(said / Letter));
            float over = said - saying.Length * Letter - Stay;
            overlay.Line = 1f - Mathf.Clamp01(over / 0.5f);
            if (over > 0.5f) { saying = ""; pause = Random.Range(0.5f, 1.3f); overlay.Say("", ""); }
        }

        /// <summary>The little things between the lines.</summary>
        void Haunt(float dt, bool still)
        {
            if ((wordIn -= dt) <= 0f)
            {
                wordIn = Random.Range(2.2f, 5f);
                if (!still && shock < 0f && (villain == null || !villain.Laughing))
                {
                    if (Random.value < 0.35f || Gentle) { overlay.Flash(VillainLines.Any(book.whispers), 1f, true); Play(whisper, 0.45f, Random.Range(0.8f, 1.1f)); }
                    else overlay.Flash(VillainLines.Any(book.shouts));
                }
            }
            if ((breathIn -= dt) <= 0f) { breathIn = Random.Range(6f, 12f); Play(breathing, 0.35f, Random.Range(0.7f, 0.9f)); }
            if (!Gentle && (darkIn -= dt) <= 0f) { darkIn = Random.Range(16f, 30f); if (shock < 0f) { overlay.InTheDark(VillainLines.Any(book.dark)); near = Mathf.Min(1f, near + 0.35f); Play(snap, 0.7f, 0.6f); } }
        }

        /// <summary>The lights go out, and when they come back on somebody is very close.</summary>
        void Shock(float dt)
        {
            if (shock < 0f)
            {
                if (Gentle || Quiet || falling >= 0f || villain == null) return;
                if ((shockIn -= dt) > 0f) return;
                shock = 0f;
                blink = 0.40f;
                saying = "";
                pause = 2f;
                overlay.Say("", "");
                return;
            }
            float before = shock;
            shock += dt;
            if (villain != null) villain.Face = shock > 0.30f && shock < 1.55f;
            if (before < 0.40f && shock >= 0.40f) { Play(dread, 0.75f); jolt = 0.5f; near = 1f; }
            if (before < 1.45f && shock >= 1.45f) blink = 0.30f;
            if (shock > 1.75f) { shock = -1f; near = 0f; shockIn = Random.Range(60f, 110f); }
        }

        /// <summary>For a moment one of the menu's lines says something else. Never the one that is chosen.</summary>
        void Lie(float dt)
        {
            if (liar != null) { if ((lying -= dt) <= 0f || Quiet) Truth(); return; }
            if (Gentle || Quiet || (lieIn -= dt) > 0f) return;
            lieIn = Random.Range(5f, 11f);
            if (menu.Count == 0 || menu[Random.Range(0, menu.Count)] is not MenuItem item || item.focusController?.focusedElement == item) return;
            liar = item;
            truth = item.label;
            item.label = Lies[Random.Range(0, Lies.Length)];
            lying = 0.18f;
        }

        void Truth()
        {
            if (liar != null) liar.label = truth;
            liar = null;
        }

        void Frame(float dt)
        {
            float tall = stage.Height, wide = Mathf.Tan(Angle * 0.5f * Mathf.Deg2Rad) * view.aspect, far = Away * tall + stoop, shift = Aside * wide * far;
            var ground = stage.transform.position;
            var eye = ground + new Vector3(-shift, Eyes * tall, -far);
            var look = Quaternion.LookRotation(ground + new Vector3(-shift, Aim * tall, 0f) - eye);
            float angle = Angle;
            stage.Snap(Mathf.Atan2(-shift, -far) * Mathf.Rad2Deg);

            if (villain != null)
            {
                villain.Calm = Gentle;
                villain.Watcher = eye;
                if (shock > 0.40f && shock < 1.60f)
                {
                    // Eye to eye, and still coming.
                    var head = villain.HeadAt;
                    var towards = stage.transform.forward;
                    eye = head + towards * (tall * Mathf.Lerp(0.40f, 0.33f, (shock - 0.40f) / 1.1f)) - Vector3.up * (0.02f * tall);
                    look = Quaternion.LookRotation(head - eye) * Quaternion.Euler(0f, 0f, 5f);
                    angle = 48f;
                }
                if (falling >= 0f)
                {
                    falling += dt;
                    float k = Mathf.Clamp01(falling / Falling), e = k * k * k;
                    eye = Vector3.Lerp(eye, villain.World - (villain.World - eye).normalized * (villain.Size * 0.9f), e);
                    look = Quaternion.Slerp(look, Quaternion.LookRotation(villain.World - eye), Mathf.SmoothStep(0f, 1f, k * 1.5f)) * Quaternion.Euler(0f, 0f, 70f * e);
                    angle = Mathf.Lerp(Angle, 78f, e);
                }
            }
            if (!Gentle)
            {
                float k = jolt * 0.035f + (torn > 0f ? 0.012f : 0f);
                eye += look * new Vector3(Random.Range(-k, k), Random.Range(-k, k), 0f) * tall * 0.5f;
                look *= Quaternion.Euler(0f, 0f, Random.Range(-k, k) * 70f);
            }
            menuCamera.Held = (eye, look, angle);
        }

        void LateUpdate()
        {
            if (!On) return;
            float tall = stage.Height, size = tall / 1.85f * (tall / 1.85f), dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), squeeze = 0f;
            var ground = stage.transform.position;
            if (villain != null)
            {
                squeeze = villain.Squeeze;
                spin += dt * (villain.Still ? 0f : squeeze > 0f ? 130f : 20f);
                float r = villain.Size * 2f;
                globe.position = villain.World;
                globe.localScale = new Vector3(1f - 0.26f * squeeze, 1f - 0.40f * squeeze, 1f - 0.26f * squeeze) * r;
                globe.rotation = Quaternion.Euler(0f, 0f, -23f) * Quaternion.Euler(0f, spin, 0f);
                float fire = 0.9f + 0.1f * Mathf.PerlinNoise(Time.unscaledTime * 6f, 0f) + 0.25f * beat + 1.6f * squeeze;
                front.transform.position = villain.World + stage.transform.forward * (villain.Size * 1.25f) + Vector3.up * (villain.Size * 0.2f);
                under.transform.position = villain.World + Vector3.up * (villain.Size * 0.6f);
                front.intensity = 0.62f * size * fire;
                under.intensity = 0.34f * size * fire;
            }
            globe.gameObject.SetActive(villain != null);
            var middle = ground + new Vector3(0f, 0.72f * tall, 0f);
            Rim(left, ground + new Vector3(-1.6f, 2.6f, 2.2f) * (tall / 1.85f), middle, 18f * size);
            Rim(right, ground + new Vector3(1.9f, 2.3f, 1.9f) * (tall / 1.85f), middle, 11f * size);

            // Two points of light where nobody should have any.
            int count = body != null ? body.EyeCount : 0;
            float lit = (villain != null && (villain.Still || villain.Laughing || shock >= 0f) ? 1f : 0.45f) * (0.85f + 0.15f * beat);
            for (int i = 0; i < pupils.Length; i++)
            {
                pupils[i].enabled = i < count;
                if (i >= count) continue;
                var at = body.Eye(i);
                pupils[i].transform.position = at + (view.transform.position - at).normalized * 0.022f;
                pupils[i].transform.localScale = Vector3.one * (0.030f * tall / 1.85f * (0.8f + 0.5f * lit));
                glint.SetColor(Colour, new Color(3.4f, 0.34f, 0.10f) * lit);
                pupils[i].SetPropertyBlock(glint);
            }

            var pointer = Pointer();
            var head = villain != null ? villain.HeadAt : middle;
            var seen = head - view.transform.position;
            sky.SetFloat(Open, 1f);
            sky.SetFloat(Fear, awake);
            sky.SetFloat(Near, Gentle ? 0f : near);
            sky.SetFloat(Beat, beat);
            sky.SetVector(Look, new Vector4(pointer.x, pointer.y, seen.x / Mathf.Max(seen.z, 0.2f), seen.y / Mathf.Max(seen.z, 0.2f) - 0.05f));
            earth.SetFloat(Crush, Mathf.Max(squeeze, falling >= 0f ? Mathf.Clamp01(falling / Falling) : 0f));
            earth.SetFloat(Beat, beat);
        }

        public static void Rim(Light lamp, Vector3 from, Vector3 at, float power)
        {
            lamp.transform.SetPositionAndRotation(from, Quaternion.LookRotation(at - from));
            lamp.intensity = power;
            lamp.range = (at - from).magnitude * 4f;
        }

        /// <summary>What the eyes follow, on the picture ahead.</summary>
        Vector2 Pointer()
        {
            var mouse = UnityEngine.InputSystem.Pointer.current;
            if (mouse == null || !Application.isFocused) return new Vector2(-0.35f, 0f);
            var p = mouse.position.ReadValue();
            float high = Mathf.Tan(Angle * 0.5f * Mathf.Deg2Rad);
            return new Vector2((Mathf.Clamp01(p.x / Screen.width) * 2f - 1f) * high * view.aspect, (Mathf.Clamp01(p.y / Screen.height) * 2f - 1f) * high);
        }
    }
}
