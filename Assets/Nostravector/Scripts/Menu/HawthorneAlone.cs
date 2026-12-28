using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The main menu of Chapter III when everybody has left Thomas Hawthorne, from the rebellion of Silas Brennan until his death. At his height he holds the Earth
    /// and says what he thinks of it (HawthorneMenu.cs); at his lowest there is only him, and he breaks it in half, laughs, and tries to put it together again.
    /// It mirrors the villain's menu (VillainMenu.cs), with its body and its overlay, but in his cyan, and nothing here jumps at anybody: no blackouts, and
    /// no face in the dark. Reduced motion takes out the jolts and the torn picture, and the Earth comes apart slowly.
    /// </summary>
    [DefaultExecutionOrder(1100)]       // after the face has been put on
    public class HawthorneAlone : MonoBehaviour
    {
        [Serializable]
        public class Lines
        {
            public string[] general, orion, broken, mended, shouts, whispers, laughs, crushes;
            public static Lines Load() => JsonUtility.FromJson<Lines>(Resources.Load<TextAsset>("Menu/HawthorneAlone").text);
        }

        const float Tall = 1.9f, Angle = 42f, Away = 1.16f, Eyes = 0.64f, Aim = 0.70f, Aside = 0.34f, Ahead = 60f, Letter = 0.052f, Stay = 3.4f, Falling = MainMenuController.LaunchTime;
        /// <summary>How far apart the halves are, in lengths of an arm, and how far they open towards whoever is watching.</summary>
        const float Wide = 0.27f, Opens = 40f;
        const int Pieces = 18;
        static readonly int Cold = Shader.PropertyToID("_Cold"), Open = Shader.PropertyToID("_Open"), Fear = Shader.PropertyToID("_Fear"), Beat = Shader.PropertyToID("_Beat"), Look = Shader.PropertyToID("_Look"),
            Side = Shader.PropertyToID("_Side"), Heat = Shader.PropertyToID("_Heat"), Crush = Shader.PropertyToID("_Crush"), Axis = Shader.PropertyToID("_Axis"), Colour = Shader.PropertyToID("_Color");
        static readonly string[] Lies = { "ORDER", "KNEEL", "STAY", "COME BACK", "TRAITOR", "DON’T GO", "MINE", "SALUTE" };

        /// <summary>He has nobody left.</summary>
        public static bool Holds(ExpeditionSave save) => save?.station != null && save.chapter == 3 && save.station.HawthorneAlone;

        enum Does { Holds, Squeezes, Broken, Mends }

        WandererStage stage;
        MenuCamera menuCamera;
        Camera view;
        VisualElement screen;
        List<VisualElement> menu;
        VillainOverlay overlay;
        Lines book;

        Ridge ridge;
        Material sky;
        GameObject set;
        PrologueActor him;
        VillainBody madness;
        readonly Transform[] halves = new Transform[2], rocks = new Transform[Pieces];
        readonly Material[] stone = new Material[3];
        readonly Vector4[] flung = new Vector4[Pieces];
        readonly Renderer[] pupils = new Renderer[2];
        MaterialPropertyBlock glint;
        Light key, glow, left, right;
        Volume grade;
        ChromaticAberration fringe;
        LensDistortion bulge;
        Vignette edge;
        AudioSource source;
        AudioClip heart, snap, hiss, whisper, crunch, breathing;

        Vector3 ground;
        Does does;
        float clock, lasts, apart, push, heat, spin, scattered, length;
        Quaternion turned = Quaternion.identity;
        Vector3 axis = Vector3.right;
        bool broke;

        List<string> lines = new List<string>();
        string saying = "", urgent;
        int next;
        float said, pause, beat, beatIn, torn, tearIn = 3f, jolt, wordIn = 4f, breathIn = 5f, lieIn = 8f, lying, falling = -1f;
        MenuItem liar;
        string truth;

        public bool On { get; private set; }
        /// <summary>The player is reading something else. He goes on, but says nothing.</summary>
        public bool Quiet { get => quiet || falling >= 0f; set => quiet = value; }
        bool quiet;

        static bool Gentle => GameSettings.ReducedMotion;

        public static HawthorneAlone Begin(WandererStage stage, MenuCamera menuCamera, VisualElement screen, List<VisualElement> menu)
        {
            var m = new GameObject("Hawthorne, alone").AddComponent<HawthorneAlone>();
            m.stage = stage; m.menuCamera = menuCamera; m.screen = screen; m.menu = menu;
            m.view = menuCamera.GetComponent<Camera>();
            return m;
        }

        /// <summary>From the ridge to him, or back. Any other backdrop has to be off before this one goes on.</summary>
        public void Turn(bool on, ExpeditionSave save)
        {
            if (on)
            {
                if (set == null) Build();
                lines = new List<string>(book.general);
                if (Era.OrionVengeful(save)) lines.AddRange(book.orion);
                lines = VillainLines.Shuffled(lines);
                next = 0; saying = ""; urgent = null; pause = 1.8f;
            }
            if (on == On) return;
            On = on;
            set.SetActive(on);
            grade.enabled = on;
            overlay.Clear();
            overlay.Shown = on;
            screen.EnableInClassList("is-alone", on);
            falling = -1f;
            if (on)
            {
                ridge.Hide(sky, new Color(0.006f, 0.016f, 0.022f), new Color(0.006f, 0.020f, 0.028f), new Color(0.010f, 0.018f, 0.024f), 0.35f);
                // His own march, slowed down and from the far end of an empty hall. CATHARSIS belongs to Chapter IV, and is not to be heard before Chapter IV
                AudioDirector.Instance?.Haunt(Resources.Load<AudioClip>("Menu/Theme_Alone"), 0.72f);
                // Whole again, whoever comes back to it
                Goes(Does.Holds, 5.5f);
                apart = push = heat = scattered = 0f;
                broke = false;
                Frame(0f);
            }
            else
            {
                Truth();
                ridge.Show();
                menuCamera.Held = null;
            }
        }

        /// <summary>The game begins: between the two halves, into what burns there.</summary>
        public void Enter()
        {
            if (!On) return;
            falling = 0f;
            overlay.Say("", "");
            saying = "";
            if (does != Does.Broken) Breaks();
        }

        void OnDestroy()
        {
            Truth();
            if (screen != null) screen.RemoveFromClassList("is-alone");
            overlay?.Remove();
            if (On && menuCamera != null) menuCamera.Held = null;
            if (sky != null) Destroy(sky);
            foreach (var m in stone) if (m != null) Destroy(m);
            if (grade != null && grade.profile != null) Destroy(grade.profile);
        }

        // ------------------------------------------------------------ putting it together

        void Build()
        {
            ridge = new Ridge(stage);
            book = Lines.Load();
            overlay = new VillainOverlay(screen, true);
            sky = new Material(Resources.Load<Material>("Menu/Nightmare"));
            sky.SetFloat(Cold, 1f);
            ground = stage.transform.position + new Vector3(0f, 0f, Ahead);

            set = new GameObject("Hawthorne on his own");
            set.transform.SetParent(transform, false);
            him = HawthorneMenu.Himself(stage.Catalog, set.transform);
            him.pace = 0f;
            him.ground = ground;
            him.yaw = Facing;
            him.Pose(0f);
            madness = VillainBody.Take(him.Body);
            madness.Led = true;
            length = madness.Size / 0.41f;
            madness.Cracked += force => { jolt = Mathf.Max(jolt, force * 0.6f); if (!Quiet) Play(snap, 0.22f + 0.6f * force, Random.Range(0.8f, 1.2f)); };
            madness.Laughed += () =>
            {
                if (Quiet) return;
                overlay.Laugh(VillainLines.Any(book.laughs));
                Tear(0.25f);
                for (int i = 0; i < 2; i++) overlay.Flash(Random.value < 0.5f ? "ha" : "HA", 0.7f);
            };

            for (int i = 0; i < stone.Length; i++)
            {
                stone[i] = new Material(Resources.Load<Material>("Menu/SplitWorld"));
                stone[i].SetFloat(Side, i == 0 ? -1f : i == 1 ? 1f : 2f);
            }
            for (int i = 0; i < 2; i++) halves[i] = Ball(i == 0 ? "The Earth, his left" : "The Earth, his right", PrimitiveType.Sphere, stone[i]);
            for (int i = 0; i < Pieces; i++)
            {
                rocks[i] = Ball("A piece of it", i % 3 == 0 ? PrimitiveType.Cube : PrimitiveType.Sphere, stone[2]);
                // Up or down, towards the front or the back, how fast, and how large
                flung[i] = new Vector4(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(0.5f, 1.4f), Random.Range(0.025f, 0.085f));
            }

            key = VillainMenu.Lamp("Cold light", LightType.Spot, new Color(0.80f, 0.94f, 1f), true, set.transform);
            glow = VillainMenu.Lamp("What is inside", LightType.Point, new Color(1f, 0.42f, 0.12f), false, set.transform);
            left = VillainMenu.Lamp("Left Rim", LightType.Spot, new Color(0.20f, 0.82f, 1f), false, set.transform);
            right = VillainMenu.Lamp("Right Rim", LightType.Spot, new Color(0.20f, 0.82f, 1f), false, set.transform);
            var middle = ground + new Vector3(0f, 1.35f, 0f);
            VillainMenu.Rim(key, ground + new Vector3(-2.3f, 3.0f, -2.6f), middle, 15f);
            VillainMenu.Rim(left, ground + new Vector3(-1.7f, 2.7f, 2.2f), middle, 26f);
            VillainMenu.Rim(right, ground + new Vector3(2.0f, 2.4f, 2.0f), middle, 20f);

            var light_ = Resources.Load<Material>("Menu/EyeGlow");
            glint = new MaterialPropertyBlock();
            for (int i = 0; i < pupils.Length; i++)
            {
                var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(quad.GetComponent<Collider>());
                quad.name = "Eye";
                quad.transform.SetParent(set.transform, false);
                pupils[i] = quad.GetComponent<Renderer>();
                pupils[i].sharedMaterial = light_;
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
            edge.color.Override(new Color(0f, 0.02f, 0.035f));
            edge.smoothness.Override(0.62f);
            var grain = grade.profile.Add<FilmGrain>();
            grain.type.Override(FilmGrainLookup.Medium3);
            grain.intensity.Override(0.34f);
            grain.response.Override(0.55f);

            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            AudioClip Clip(string name) => Resources.Load<AudioClip>("Menu/" + name);
            heart = Clip("Heart"); snap = Clip("Snap"); hiss = Clip("Static"); whisper = Clip("Whisper"); crunch = Clip("Crunch"); breathing = Clip("Breath");

            Transform Ball(string name, PrimitiveType shape, Material skin)
            {
                var o = GameObject.CreatePrimitive(shape);
                Destroy(o.GetComponent<Collider>());
                o.name = name;
                o.transform.SetParent(set.transform, false);
                var r = o.GetComponent<MeshRenderer>();
                r.sharedMaterial = skin;
                r.shadowCastingMode = ShadowCastingMode.Off;
                return o.transform;
            }
        }

        void Play(AudioClip clip, float loud, float pitch = 1f)
        {
            if (clip == null) return;
            source.pitch = pitch;
            source.PlayOneShot(clip, loud * GameSettings.Master * GameSettings.Effects);
        }

        void Tear(float seconds)
        {
            if (Gentle) return;
            torn = Mathf.Max(torn, seconds);
            if (!Quiet) Play(hiss, 0.06f + 0.14f * seconds, Random.Range(0.85f, 1.15f));
        }

        // ------------------------------------------------------------ the Earth, whole and in half

        void Goes(Does what, float seconds) { does = what; clock = 0f; lasts = seconds; }

        /// <summary>What he does to it: he holds it, squeezes it until it breaks, stands there with a half in each hand, and jams them together again.</summary>
        void Handles(float dt)
        {
            clock += dt;
            float wide = 0f;
            switch (does)
            {
                case Does.Holds:
                    // Once it has been broken it does not turn any more, and the scar stays
                    if (!broke) spin += dt * 9f;
                    heat = Mathf.MoveTowards(heat, broke ? 0.45f : 0f, dt * 0.25f);
                    if (clock > lasts && !Quiet) { Marks(); Goes(Does.Squeezes, Gentle ? 1.6f : 1f); if (!Gentle) { madness.Crush(); Play(crunch, 0.45f, 0.75f); } }
                    break;
                case Does.Squeezes:
                    heat = Mathf.MoveTowards(heat, 1f, dt / lasts);
                    jolt = Mathf.Max(jolt, 0.22f * clock / lasts);
                    if (clock > lasts) Breaks();
                    break;
                case Does.Broken:
                    heat = 1f;
                    wide = 1f + 0.05f * Mathf.Sin(Time.unscaledTime * 1.7f);
                    // For those who want less movement it stays like this
                    if (clock > lasts && !Gentle && !Quiet) { Goes(Does.Mends, 0.42f); }
                    break;
                case Does.Mends:
                    wide = 1f - Mathf.Clamp01(clock / lasts) * 1.04f;
                    if (clock <= lasts) break;
                    wide = 0f; apart = push = 0f;
                    jolt = Mathf.Max(jolt, 0.55f);
                    Play(crunch, 0.6f, 1.15f);
                    Tear(0.2f);
                    Says(book.mended);
                    Goes(Does.Holds, Random.Range(7f, 11f));
                    break;
            }
            // It flies apart and swings back a little; on the way together it does as it is told
            if (does == Does.Mends) apart = Mathf.Max(0f, wide);
            else if (Gentle) apart = Mathf.MoveTowards(apart, wide, dt * 0.5f);
            else { push += ((wide - apart) * 190f - push * 15f) * dt; apart = Mathf.Max(0f, apart + push * dt); }
            madness.Apart = apart * Wide * length;
            scattered = does == Does.Broken || does == Does.Mends ? scattered + dt : 0f;
        }

        /// <summary>This is where it is going to break: straight across, from one hand to the other.</summary>
        void Marks()
        {
            if (broke) return;
            turned = Quaternion.Euler(0f, 0f, -23f) * Quaternion.Euler(0f, -spin, 0f);
            axis = Quaternion.Inverse(turned) * him.transform.right;
        }

        void Breaks()
        {
            Marks();
            broke = true;
            Goes(Does.Broken, Random.Range(9f, 13f));
            if (Gentle) { Says(book.broken); return; }
            jolt = 0.8f;
            Play(crunch, 0.9f, 0.85f);
            Play(snap, 0.7f, 0.6f);
            Tear(0.35f);
            if (falling >= 0f) return;
            overlay.Flash(VillainLines.Any(book.crushes), 1.9f);
            madness.Laugh();
            Says(book.broken);
        }

        // ------------------------------------------------------------ every frame

        void Update()
        {
            if (!On) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            bool still = madness.Still, eager = madness.Eager;
            madness.Calm = Gentle;
            madness.Watcher = view.transform.position;
            him.yaw = Facing;
            him.Pose(dt);
            Handles(dt);

            beat = Mathf.Max(0f, beat - dt * 3.2f);
            if (!still && (beatIn -= dt) <= 0f) { beatIn = eager || does == Does.Squeezes ? 0.48f : Random.Range(0.9f, 1f); beat = 1f; if (!Quiet) Play(heart, eager ? 0.42f : 0.28f); }
            torn = Mathf.Max(0f, torn - dt);
            jolt = Mathf.Max(0f, jolt - dt * 1.4f);
            if ((tearIn -= dt) <= 0f) { tearIn = Random.Range(3f, 7f); Tear(Random.Range(0.08f, 0.25f)); }
            if (!Quiet) { Speak(dt, still); Mutters(dt, still); } else overlay.Line = 0f;
            Lie(dt);
            overlay.Tick(dt, Mathf.Clamp01(torn * 3f), 1f);

            fringe.intensity.Override(Gentle ? 0.08f : 0.14f + 0.08f * beat + (torn > 0f ? 0.5f : 0f));
            bulge.intensity.Override(Gentle ? -0.05f : -0.09f - 0.02f * beat + (torn > 0f ? Random.Range(-0.16f, 0.08f) : 0f));
            edge.intensity.Override(0.38f + 0.08f * beat);
            Frame(dt);
        }

        /// <summary>This comes next, whatever he was saying.</summary>
        void Says(string[] those) { if (Quiet) return; urgent = VillainLines.Any(those); saying = ""; pause = 0.7f; overlay.Say("", ""); }

        void Speak(float dt, bool still)
        {
            if (saying.Length == 0)
            {
                if ((pause -= dt) > 0f || lines.Count == 0) return;
                saying = urgent ?? lines[next];
                if (urgent == null) next = (next + 1) % lines.Count;
                urgent = null;
                said = 0f;
                overlay.Say(saying, "THOMAS HAWTHORNE");
                him.Body.Speak(null, saying, saying.Length * Letter);
                return;
            }
            if (!still) said += dt;             // he hangs in the middle of a word
            overlay.Type(Mathf.FloorToInt(said / Letter));
            float over = said - saying.Length * Letter - Stay;
            overlay.Line = 1f - Mathf.Clamp01(over / 0.5f);
            if (over > 0.5f) { saying = ""; pause = Random.Range(0.6f, 1.4f); overlay.Say("", ""); }
        }

        /// <summary>The little things between the lines.</summary>
        void Mutters(float dt, bool still)
        {
            if ((wordIn -= dt) <= 0f)
            {
                wordIn = Random.Range(3f, 6.5f);
                if (!still && !madness.Laughing)
                {
                    if (Random.value < 0.55f || Gentle) { overlay.Flash(VillainLines.Any(book.whispers), 1f, true); Play(whisper, 0.30f, Random.Range(0.8f, 1.1f)); }
                    else overlay.Flash(VillainLines.Any(book.shouts));
                }
            }
            if ((breathIn -= dt) <= 0f) { breathIn = Random.Range(7f, 13f); Play(breathing, 0.28f, Random.Range(0.8f, 1f)); }
        }

        /// <summary>For a moment one of the menu's lines says something else. Never the one that is chosen.</summary>
        void Lie(float dt)
        {
            if (liar != null) { if ((lying -= dt) <= 0f || Quiet) Truth(); return; }
            if (Gentle || Quiet || (lieIn -= dt) > 0f) return;
            lieIn = Random.Range(7f, 14f);
            if (menu.Count == 0 || !(menu[Random.Range(0, menu.Count)] is MenuItem item) || item.focusController?.focusedElement == item) return;
            liar = item;
            truth = item.label;
            item.label = Lies[Random.Range(0, Lies.Length)];
            lying = 0.2f;
        }

        void Truth()
        {
            if (liar != null) liar.label = truth;
            liar = null;
        }

        /// <summary>How far the camera stands to the left of him, so he has the right side of the picture to himself.</summary>
        float Shift => Aside * Mathf.Tan(Angle * 0.5f * Mathf.Deg2Rad) * view.aspect * Away * Tall;
        float Facing => Mathf.Atan2(-Shift, -Away * Tall) * Mathf.Rad2Deg;

        void Frame(float dt)
        {
            float shift = Shift, angle = Angle;
            var eye = ground + new Vector3(-shift, Eyes * Tall, -Away * Tall);
            var look = Quaternion.LookRotation(ground + new Vector3(-shift, Aim * Tall, 0f) - eye);
            if (falling >= 0f)
            {
                falling += dt;
                float k = Mathf.Clamp01(falling / Falling), e = k * k * k;
                eye = Vector3.Lerp(eye, madness.World - (madness.World - eye).normalized * (madness.Size * 0.6f), e);
                look = Quaternion.Slerp(look, Quaternion.LookRotation(madness.World - eye), Mathf.SmoothStep(0f, 1f, k * 1.5f));
                angle = Mathf.Lerp(Angle, 70f, e);
            }
            if (!Gentle)
            {
                float k = jolt * 0.024f + (torn > 0f ? 0.006f : 0f);
                eye += look * new Vector3(Random.Range(-k, k), Random.Range(-k, k), 0f) * Tall * 0.5f;
                look *= Quaternion.Euler(0f, 0f, Random.Range(-k, k) * 60f);
            }
            menuCamera.Held = (eye, look, angle);
        }

        void LateUpdate()
        {
            if (!On) return;
            float squeeze = madness.Squeeze, r = madness.Size * 2f * (1f - 0.10f * squeeze), far = apart * Wide * length;
            Vector3 world = madness.World, over = him.transform.right, up = him.transform.up, ahead = him.transform.forward;
            if (!broke && does != Does.Squeezes) turned = Quaternion.Euler(0f, 0f, -23f) * Quaternion.Euler(0f, -spin, 0f);
            // Each half stays in its hand, and what is inside turns to whoever is watching
            for (int i = 0; i < 2; i++)
            {
                float way = i == 0 ? -1f : 1f, sway = Gentle ? 0f : 3f * apart * Mathf.Sin(Time.unscaledTime * 1.3f + i * 2f);
                halves[i].SetPositionAndRotation(world + over * (way * far), Quaternion.AngleAxis(way * (Opens * Mathf.Min(apart, 1.15f) + sway), up) * Quaternion.AngleAxis(way * -7f * apart, ahead) * turned);
                halves[i].localScale = Vector3.one * r;
                stone[i].SetVector(Axis, axis);
                stone[i].SetFloat(Heat, heat * (does == Does.Squeezes ? 0.8f : 1f));
                stone[i].SetFloat(Crush, Mathf.Max(squeeze, does == Does.Squeezes ? 0.7f * clock / lasts : 0f));
                stone[i].SetFloat(Beat, beat);
            }
            stone[2].SetFloat(Beat, beat);
            for (int i = 0; i < Pieces; i++)
            {
                var f = flung[i];
                bool seen = scattered > 0f;
                if (rocks[i].gameObject.activeSelf != seen) rocks[i].gameObject.SetActive(seen);
                if (!seen) continue;
                // Thrown out of the break, then hanging there; and back in when he closes it
                float out_ = (1f - Mathf.Exp(-scattered * 3.2f * f.z)) * Mathf.Clamp01(apart * 1.4f), t = Time.unscaledTime * 0.5f * f.z + i;
                rocks[i].SetPositionAndRotation(world + (up * (f.x * 1.9f) + ahead * (f.y * 0.8f + 0.2f) + over * (0.55f * Mathf.Sin(i * 2.4f))) * (madness.Size * out_) + up * (0.012f * Mathf.Sin(t * 2f)),
                    Quaternion.Euler(t * 40f, t * 63f + i * 50f, i * 31f));
                rocks[i].localScale = new Vector3(1f, 0.7f + 0.3f * Mathf.Sin(i * 1.7f), 0.8f) * (f.w * r);
            }

            float fire = Mathf.Clamp01(apart) * (0.9f + 0.12f * Mathf.PerlinNoise(Time.unscaledTime * 6f, 0f) + 0.25f * beat);
            glow.transform.position = world + ahead * (madness.Size * 0.35f) + up * (madness.Size * 0.25f);
            glow.intensity = 0.10f * heat + 1.5f * fire;

            // Two points of light where nobody should have any
            int count = him.Body.EyeCount;
            float lit = (madness.Still || madness.Laughing ? 1f : 0.35f) * (0.85f + 0.15f * beat);
            for (int i = 0; i < pupils.Length; i++)
            {
                pupils[i].enabled = i < count;
                if (i >= count) continue;
                var at = him.Body.Eye(i);
                pupils[i].transform.position = at + (view.transform.position - at).normalized * 0.022f;
                pupils[i].transform.localScale = Vector3.one * (0.028f * (0.8f + 0.5f * lit));
                glint.SetColor(Colour, new Color(0.20f, 2.3f, 3.2f) * lit);
                pupils[i].SetPropertyBlock(glint);
            }

            var head = madness.HeadAt - view.transform.position;
            sky.SetFloat(Open, 0.8f);
            sky.SetFloat(Fear, madness.Still ? 0.6f : 0f);
            sky.SetFloat(Beat, beat);
            sky.SetVector(Look, new Vector4(head.x / Mathf.Max(head.z, 0.2f), head.y / Mathf.Max(head.z, 0.2f), head.x / Mathf.Max(head.z, 0.2f), head.y / Mathf.Max(head.z, 0.2f) - 0.05f));
        }
    }
}
