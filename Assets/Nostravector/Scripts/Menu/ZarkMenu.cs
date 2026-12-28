using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The main menu of Chapter IV, once the two years are over. Lord Zark stands in the dark with the burning world between his hands, as the
    /// villain's menu has it (VillainMenu.cs), but nothing jumps, laughs or whispers here: he only talks. With him stand
    /// Darius Ancin, Draven, Taravesh, his high priest, and Tajiri Juko; and Orion Mascar, the Grand Imperarch, if his son was killed: as himself if they left him alive, and otherwise what the Catharsis made of him. What is left of Thomas
    /// Hawthorne only joins them much later (Era.HawthorneBack).
    /// The music is CATHARSIS. Built when it is first needed.
    /// </summary>
    [DefaultExecutionOrder(600)]        // before FaceMotion, which follows the head
    public class ZarkMenu : MonoBehaviour
    {
        const string Zark = "LordZark", Orion = "CatharsisOrion";
        /// <summary>Orion Mascar as he is, the Grand Imperarch, if they killed his son and left him alive (Era.OrionReigns).</summary>
        static readonly (string person, string name, float x, float z) Living = ("orion", "Orion Mascar", -1.88f, 0.42f);

        /// <summary>He holds the world for all of Chapter IV after the ambush. Unity puts him together when it opens; until then the ridge is there.</summary>
        public static bool Holds(ExpeditionSave save, SpeciesCatalog catalog) => Era.Skipped(save) && Era.Chapter(save) == 4 && catalog != null && catalog.Person(Zark) != null;

        const float Size = 1.1f, Angle = 42f, Away = 5.2f, Eyes = 2.05f, Aim = 2.12f, Aside = 0.22f, Letter = 0.058f, Stop = 0.18f, Fade = 0.6f, Entering = MainMenuController.LaunchTime;
        const float Ahead = 60f;
        static readonly int Behind = Shader.PropertyToID("_Behind"), Crush = Shader.PropertyToID("_Crush"), Beat = Shader.PropertyToID("_Beat");

        class Servant { public PrologueActor who; public Vector2 spot; public float seed; public readonly List<(Transform bone, Quaternion rest, float side)> spare = new List<(Transform, Quaternion, float)>(); }

        /// <summary>Who they are, and where they stand: to the side of him, and behind him. The first are the last to be left out on a phone.</summary>
        static readonly (string person, string name, float x, float z)[] Court =
        {
            ("DariusAncin", "Darius Ancin", -1.20f, 0f), ("Draven", "Draven", 1.08f, -0.35f), (Orion, "What is left of Orion Mascar", -1.95f, 0.85f),
            ("Taravesh", "Taravesh", 1.72f, 0.40f), ("TajiriJuko", "Tajiri Juko", 2.32f, -0.10f)
        };

        WandererStage stage;
        MenuCamera menuCamera;
        Camera view;
        VisualElement screen, words;
        Label line, signed;

        Ridge ridge;
        ZarkLines book;
        Material sky, earth;
        GameObject set;
        Volume grade;
        PrologueActor him;
        readonly List<Servant> servants = new List<Servant>();
        readonly Queue<(string person, string name, float x, float z)> coming = new Queue<(string, string, float, float)>();
        Servant father, living;
        Transform globe;
        Light key, glow, left, right;

        Vector3 ground, world;
        float length, size, spin, glance, entering = -1f, heart, squeeze;
        bool taken, reigns;

        List<string> lines = new List<string>();
        string saying = "";
        int next, shown;
        float letterIn, stays, pause;
        bool quiet;

        public bool On { get; private set; }
        /// <summary>The player is reading something else. He holds the world, and says nothing.</summary>
        public bool Quiet { get => quiet || entering >= 0f; set => quiet = value; }

        public static ZarkMenu Begin(WandererStage stage, MenuCamera menuCamera, VisualElement screen)
        {
            var m = new GameObject("Zark's Menu").AddComponent<ZarkMenu>();
            m.stage = stage; m.menuCamera = menuCamera; m.screen = screen;
            m.view = menuCamera.GetComponent<Camera>();
            return m;
        }

        /// <summary>From the ridge to him, or back. Any other backdrop has to be off before this one goes on.</summary>
        public void Turn(bool on, ExpeditionSave save)
        {
            if (on)
            {
                if (set == null) Build();
                lines = book.For(save);
                taken = Era.OrionTaken(save);
                if (taken && father == null && !coming.Contains(Court[2])) coming.Enqueue(Court[2]);
                if (father != null) father.who.gameObject.SetActive(taken);
                reigns = Era.OrionReigns(save);
                if (reigns && living == null && !coming.Contains(Living)) coming.Enqueue(Living);
                if (living != null) living.who.gameObject.SetActive(reigns);
                next = 0;
                Silence(2.2f);
            }
            if (on == On) return;
            On = on;
            set.SetActive(on);
            grade.enabled = on;
            words.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            entering = -1f;
            if (on)
            {
                ridge.Hide(sky, new Color(0.060f, 0.022f, 0.022f), new Color(0.050f, 0.014f, 0.013f), new Color(0.050f, 0.011f, 0.006f), 0.35f);
                // CATHARSIS, the theme of the evil and of Chapter IV
                AudioDirector.Instance?.Haunt(Resources.Load<AudioClip>("Menu/Theme_Villain"), 0.72f);
                Frame(0f);
                Stand(0f);
            }
            else
            {
                ridge.Show();
                menuCamera.Held = null;
            }
        }

        /// <summary>The game begins: slowly into the world he holds.</summary>
        public void Enter()
        {
            if (!On) return;
            Silence(0f);
            entering = 0f;
        }

        void OnDestroy()
        {
            words?.RemoveFromHierarchy();
            if (On && menuCamera != null) menuCamera.Held = null;
            if (sky != null) Destroy(sky);
            if (earth != null) Destroy(earth);
            if (grade != null && grade.profile != null) Destroy(grade.profile);
        }

        // ------------------------------------------------------------ putting it together

        void Build()
        {
            ridge = new Ridge(stage);
            book = ZarkLines.Load();
            sky = new Material(Resources.Load<Material>("Menu/QuietSky"));
            sky.SetColor("_Dark", new Color(0.0065f, 0.0009f, 0.0012f, 1f));
            sky.SetColor("_Light", new Color(0.150f, 0.0095f, 0.0060f, 1f));
            sky.SetFloat("_Stars", 0.45f);
            earth = new Material(Resources.Load<Material>("Menu/HeldWorld"));
            ground = stage.transform.position + new Vector3(0f, 0f, Ahead);

            words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList("imperarch");
            words.AddToClassList("imperarch--zark");
            screen.Insert(1, words);            // under the menu
            line = Text("imperarch__line");
            signed = Text("imperarch__name");
            line.Add(signed);

            set = new GameObject("Lord Zark and the Catharsis");
            set.transform.SetParent(transform, false);

            him = PrologueActor.Cast("Lord Zark", stage.Catalog.Person(Zark), set.transform);
            him.transform.localScale = Vector3.one * Size;
            // His arms move; everybody else's hang as they were modelled, with what they hold in them.
            him.Body.LetLimbsPart();
            him.pace = 0f;
            him.ground = ground;
            Vector3 upper = him.Bone("Arm_L").position, fore = him.Bone("Forearm_L").position, hand = him.Bone("Hand_L").position;
            length = (fore - upper).magnitude + (hand - fore).magnitude;
            size = 0.44f * length;

            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(ball.GetComponent<Collider>());
            ball.name = "The World";
            globe = ball.transform;
            globe.SetParent(set.transform, false);
            globe.localScale = Vector3.one * (size * 2f);
            var skin = ball.GetComponent<MeshRenderer>();
            skin.sharedMaterial = earth;
            skin.shadowCastingMode = ShadowCastingMode.Off;

            // Four, which is as many as a phone gives to one body.
            key = VillainMenu.Lamp("Pale light", LightType.Spot, new Color(1f, 0.80f, 0.74f), true, set.transform);
            glow = VillainMenu.Lamp("Firelight", LightType.Point, new Color(1f, 0.30f, 0.09f), false, set.transform);
            left = VillainMenu.Lamp("Left Rim", LightType.Spot, new Color(1f, 0.08f, 0.05f), false, set.transform);
            right = VillainMenu.Lamp("Right Rim", LightType.Spot, new Color(1f, 0.08f, 0.05f), false, set.transform);
            var middle = ground + new Vector3(0.1f, 1.7f, 0.2f);
            VillainMenu.Rim(key, ground + new Vector3(-3.4f, 5.0f, -4.8f), middle, 62f);
            VillainMenu.Rim(left, ground + new Vector3(-3.6f, 3.9f, 3.8f), middle, 58f);
            VillainMenu.Rim(right, ground + new Vector3(4.0f, 3.7f, 3.6f), middle, 58f);
            foreach (var l in new[] { key, left, right }) { l.spotAngle = 84f; l.innerSpotAngle = 46f; }
            glow.range = 9f;

            grade = gameObject.AddComponent<Volume>();
            grade.isGlobal = true;
            grade.priority = 50f;
            grade.profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var edge = grade.profile.Add<Vignette>();
            edge.color.Override(new Color(0.06f, 0f, 0f));
            edge.smoothness.Override(0.6f);
            edge.intensity.Override(0.36f);
            var grain = grade.profile.Add<FilmGrain>();
            grain.type.Override(FilmGrainLookup.Medium3);
            grain.intensity.Override(0.22f);
            grain.response.Override(0.6f);

            int most = PhoneGraphics.Sparing || Mobile.On ? 4 : Court.Length;
            for (int i = 0; i < most; i++) if (Court[i].person != Orion) coming.Enqueue(Court[i]);
        }

        /// <summary>One of them takes their place. A body is a lot of work, so there is only one in a frame.</summary>
        void FallIn()
        {
            if (coming.Count == 0) return;
            var (person, name, x, z) = coming.Dequeue();
            bool alive = person == Living.person;
            var body = alive ? null : stage.Catalog.Person(person);
            if (body == null && !alive) return;
            var file = CompanionFile.Get("orion");
            var who = alive ? PrologueActor.Cast(name, file.Look(stage.Catalog), stage.Catalog, set.transform) : PrologueActor.Cast(name, body, set.transform);
            if (alive) { who.Body.WearCape(false); who.Wield(file.arms); }
            who.pace = 0f;
            who.ground = ground + new Vector3(x, 0f, z);
            var s = new Servant { who = who, spot = new Vector2(x, z), seed = 17.3f * (servants.Count + 1) };
            // Some of them have four arms. Nothing else moves the lower two.
            foreach (string side in new[] { "L", "R" })
                foreach (string bone in new[] { "Arm2_", "Forearm2_" })
                    if (who.Bone(bone + side) is Transform t) s.spare.Add((t, t.localRotation, side == "L" ? -1f : 1f));
            servants.Add(s);
            if (person == Orion) { father = s; who.gameObject.SetActive(taken); }
            if (alive) { living = s; who.gameObject.SetActive(reigns); }
        }

        Label Text(string of)
        {
            var label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList(of);
            words.Add(label);
            return label;
        }

        // ------------------------------------------------------------ his lines

        void Silence(float seconds)
        {
            saying = "";
            pause = seconds;
            line.text = signed.text = "";
            line.style.opacity = signed.style.opacity = 0f;
            him.Body.Hush();
        }

        void Speak(float dt)
        {
            if (saying.Length == 0)
            {
                if ((pause -= dt) > 0f || lines.Count == 0) return;
                saying = lines[next];
                next = (next + 1) % lines.Count;
                shown = 0;
                letterIn = 0f;
                stays = 3.6f + 0.03f * saying.Length;
                signed.text = "\u2014 Lord Zark";
                line.style.opacity = signed.style.opacity = 1f;
                float takes = 0f;
                foreach (char c in saying) takes += After(c);
                him.Body.Speak(null, saying, takes);
            }
            if (shown < saying.Length)
            {
                if ((letterIn -= dt) > 0f) return;
                while (letterIn <= 0f && shown < saying.Length) letterIn += After(saying[shown++]);
                // The rest is there already, unseen, so the lines do not jump.
                line.text = saying.Substring(0, shown) + "<alpha=#00>" + saying.Substring(shown);
                return;
            }
            stays -= dt;
            line.style.opacity = signed.style.opacity = Mathf.Clamp01(1f + stays / Fade);
            if (stays < -Fade) Silence(1.6f);
        }

        static float After(char letter) => letter is '.' or '\u2026' or '?' ? Stop : Letter;

        // ------------------------------------------------------------ every frame

        void Update()
        {
            if (!On) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (!Quiet) Speak(dt);
            else if (saying.Length > 0) Silence(1.6f);
            FallIn();
            Frame(dt);
        }

        void LateUpdate() { if (On) Stand(Mathf.Min(Time.unscaledDeltaTime, 0.05f)); }

        /// <summary>How far the camera stands to the left of him, so the menu has the left side of the picture to itself.</summary>
        float Shift => Aside * Mathf.Tan(Angle * 0.5f * Mathf.Deg2Rad) * view.aspect * Away;

        void Frame(float dt)
        {
            float shift = Shift, drift = GameSettings.ReducedMotion ? 0f : 1f, t = Time.unscaledTime;
            // It is never quite still: a slow breath, and no more.
            var eye = ground + new Vector3(-shift + 0.035f * drift * Mathf.Sin(t * 0.21f), Eyes + 0.025f * drift * Mathf.Sin(t * 0.17f + 1f), -Away);
            var look = Quaternion.LookRotation(ground + new Vector3(-shift, Aim, 0f) - eye);
            if (entering >= 0f)
            {
                entering += dt;
                float k = Mathf.Clamp01(entering / Entering), e = k * k * (3f - 2f * k);
                eye = Vector3.Lerp(eye, world - (world - eye).normalized * (size * 1.7f), k * e);
                look = Quaternion.Slerp(look, Quaternion.LookRotation(world - eye), e);
            }
            menuCamera.Held = (eye, look, Angle);
            sky.SetVector(Behind, new Vector4(shift / Away + 0.02f, 0.04f));
        }

        void Stand(float dt)
        {
            float shift = Shift, t = Time.unscaledTime, calm = GameSettings.ReducedMotion ? 0.4f : 1f;
            float Towards(float x, float z) => Mathf.Atan2(-shift - x, -Away - z) * Mathf.Rad2Deg;
            float Drift(float seed, float speed) => (Mathf.PerlinNoise(t * speed, seed) - 0.5f) * 2f;

            // He looks at whoever is there while he talks, and at the world in between.
            glance = Mathf.MoveTowards(glance, saying.Length > 0 || Quiet ? 0f : 1f, dt / 1.3f);
            him.yaw = Towards(0f, 0f);
            him.headPitch = Mathf.Lerp(3f, 20f, Mathf.SmoothStep(0f, 1f, glance)) + 1.5f * calm * Drift(3f, 0.19f);
            him.headYaw = 4f * calm * Drift(8f, 0.15f);
            him.Pose(dt);
            Hold();

            foreach (var s in servants)
            {
                if (!s.who.gameObject.activeSelf) continue;
                s.who.yaw = Towards(s.spot.x, s.spot.y) * 0.75f;
                s.who.headYaw = 20f * calm * Drift(s.seed, 0.10f);
                s.who.headPitch = 2f + 4f * calm * Drift(s.seed + 5f, 0.12f);
                s.who.Pose(dt);
                for (int i = 0; i < s.spare.Count; i++)
                {
                    var (bone, rest, side) = s.spare[i];
                    bone.localRotation = rest;
                    bone.rotation = Quaternion.AngleAxis(7f * calm * Drift(s.seed + 11f * i, 0.24f), s.who.transform.right) * Quaternion.AngleAxis(side * 4f * calm * Drift(s.seed + 3f * i, 0.20f), s.who.transform.forward) * bone.rotation;
                }
            }

            spin += dt * 4f * calm;
            globe.SetPositionAndRotation(world, Quaternion.Euler(0f, 0f, -23f) * Quaternion.Euler(0f, -spin, 0f));
            glow.transform.position = world + him.transform.forward * (size * 1.55f) + Vector3.up * (size * 0.25f);
            // A slow heart in the fire of it. He presses a little harder while he speaks.
            heart = Mathf.Repeat(heart + dt / 1.9f, 1f);
            float pulse = Mathf.Exp(-heart * 5f) * calm;
            squeeze = Mathf.MoveTowards(squeeze, saying.Length > 0 && shown < saying.Length ? 0.34f : 0.10f, dt * 0.25f);
            earth.SetFloat(Beat, pulse);
            earth.SetFloat(Crush, squeeze);
            glow.intensity = 2.2f + 0.9f * pulse + 1.4f * squeeze;
        }

        /// <summary>The world in front of his chest, and a claw under each side of it.</summary>
        void Hold()
        {
            Vector3 right_ = him.transform.right, up = him.transform.up, fwd = him.transform.forward;
            var middle = (him.Bone("Arm_L").position + him.Bone("Arm_R").position) * 0.5f;
            middle += right_ * Vector3.Dot(him.Bone("Chest").position - middle, right_);
            world = middle - up * (0.60f * length) + fwd * (0.70f * length);
            Grasp("L", -right_);
            Grasp("R", right_);

            void Grasp(string of, Vector3 outward)
            {
                var touch = (outward * 0.90f - up * 0.42f - fwd * 0.02f).normalized;
                var hand = world + touch * (size + 0.04f * length) - fwd * (0.07f * length) - up * (0.02f * length);
                WorldGrip.Bend(him.Bone("Arm_" + of), him.Bone("Forearm_" + of), him.Bone("Hand_" + of), outward, world, hand, outward * 0.8f - up * 0.75f - fwd * 0.25f, 1f);
            }
        }
    }
}
