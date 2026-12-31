using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The main menu of Chapter IV, once the two years are over. Darius Ancin, who planned all of it, stands in the dark with the burning world between his hands,
    /// as the villain's menu has it (VillainMenu.cs), but nothing jumps, laughs or whispers here: he only talks. He is on his
    /// own, or with Orion Mascar, if his son was killed: as himself, the Grand Imperarch, if they left him alive, and otherwise what the Catharsis made of him.
    /// Once they know that this Ancin was a fake, Lord Zark holds the world (Era.ZarkBack), and with him stand Draven, Taravesh, his high priest, and Tajiri Juko.
    /// What is left of Thomas Hawthorne takes his place there once they have seen him in Zark's nightmare (Era.HawthorneBack),
    /// and from then on Orion Mascar does as well, if his son was killed: what the Catharsis made of him, or himself, if they left him alive.
    /// What is left of his son Croxian is there whenever his father is, whichever of the two his father has become (Era.CroxianTaken). The music is CATHARSIS. Built when it is first needed.
    /// </summary>
    [DefaultExecutionOrder(600)]        // before FaceMotion, which follows the head
    public class ZarkMenu : MonoBehaviour
    {
        const string Orion = "CatharsisOrion", Alive = "orion", Fallen = "CatharsisHawthorne", Son = "CatharsisCroxian";

        /// <summary>Whoever holds the world: how he is framed, how he holds it, and who stands where around him. The first are the last to be left out on a phone.</summary>
        class Throne
        {
            public string person, name, book;
            /// <summary>His scale, and what the lamps were set for, as a part of what they are for Lord Zark, who is twice as tall as a man.</summary>
            public float size = 1f, lamps = 1f, bright = 1f;
            /// <summary>The camera: how far away, how high, what it looks at, and how much of the picture is left to the menu.</summary>
            public float away, eyes, aim, aside;
            /// <summary>The world, in lengths of his arm: its radius, how far below his shoulders and how far ahead of them.</summary>
            public float ball, under, ahead;
            /// <summary>His hands: how far off its surface, and how far behind its middle.</summary>
            public float gap, back;
            public (string person, string name, float x, float z)[] court;
        }

        const float Empty = -1.20f;
        static readonly Throne Zark = new Throne
        {
            person = "LordZark", name = "Lord Zark", book = "Zark", size = 1.1f, away = 5.2f, eyes = 2.05f, aim = 2.12f, aside = 0.22f, ball = 0.44f, under = 0.60f, ahead = 0.70f, gap = 0.04f, back = 0.07f,
            court = new[]
            {
                // At his other hand, where Taravesh stands until then
                (Fallen, "What is left of Thomas Hawthorne", Empty, 0f), ("Draven", "Draven", 1.08f, -0.35f), ("Taravesh", "Taravesh", 1.72f, 0.40f), ("TajiriJuko", "Tajiri Juko", 2.32f, -0.10f),
                // Behind Hawthorne, and a man of flesh and blood in front of him, or nobody would see him
                (Orion, "What is left of Orion Mascar", -1.95f, 0.85f), (Alive, "Orion Mascar", -1.95f, -0.45f),
                // At his father's side, on the outside, because of the blades
                (Son, "What is left of Croxian Mascar", -2.50f, 1.05f)
            }
        };
        static readonly Throne Ancin = new Throne
        {
            person = "DariusAncin", name = "Darius Ancin", book = "Ancin", lamps = 0.52f, bright = 1.25f, away = 2.95f, eyes = 1.32f, aim = 1.39f, aside = 0.31f, ball = 0.40f, under = 0.50f, ahead = 0.68f, gap = 0.05f, back = 0.06f,
            court = new[]
            {
                // He is so large that he looks over his shoulder
                (Orion, "What is left of Orion Mascar", 0.62f, 1.35f), (Alive, "Orion Mascar", 0.88f, 0.78f),
                // Over the other shoulder
                (Son, "What is left of Croxian Mascar", -0.78f, 1.75f)
            }
        };
        static Throne Now(ExpeditionSave save) => Era.ZarkBack(save) ? Zark : Ancin;

        /// <summary>For all of Chapter IV after the ambush. Unity puts him together when it opens; until then the ridge is there.</summary>
        public static bool Holds(ExpeditionSave save, SpeciesCatalog catalog) => Era.Skipped(save) && Era.Chapter(save) == 4 && catalog != null && catalog.Person(Now(save).person) != null;

        const float Angle = 42f, Letter = 0.058f, Stop = 0.18f, Fade = 0.6f, Entering = MainMenuController.LaunchTime;
        const float Ahead = 60f;
        static readonly int Behind = Shader.PropertyToID("_Behind"), Crush = Shader.PropertyToID("_Crush"), Beat = Shader.PropertyToID("_Beat");

        class Servant { public PrologueActor who; public Vector2 spot; public float seed; public readonly List<(Transform bone, Quaternion rest, float side)> spare = new List<(Transform, Quaternion, float)>(); }

        Throne his;
        WandererStage stage;
        MenuCamera menuCamera;
        Camera view;
        VisualElement screen, words, box;
        Label line, signed;

        Ridge ridge;
        ZarkLines book;
        Material sky, earth;
        GameObject set;
        Volume grade;
        PrologueActor him;
        readonly List<Servant> servants = new List<Servant>();
        readonly Queue<(string person, string name, float x, float z)> coming = new Queue<(string, string, float, float)>();
        Servant father, living, son;
        Transform globe;
        Light key, glow, left, right;

        Vector3 ground, world;
        float length, size, spin, glance, entering = -1f, heart, squeeze;
        bool taken, reigns, fallen, lost;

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
                // Another game, or the same one after the House of Commons: somebody else holds the world
                if (set != null && (his != Now(save) || fallen != Era.HawthorneBack(save))) { Turn(false, null); Clears(); }
                fallen = Era.HawthorneBack(save);
                bool orion = fallen || Now(save) != Zark;
                taken = orion && Era.OrionTaken(save);
                reigns = orion && Era.OrionReigns(save);
                lost = orion && Era.CroxianTaken(save);
                if (set == null) Build(Now(save));
                lines = book.For(save);
                if (taken && father == null) Calls(Orion);
                if (father != null) father.who.gameObject.SetActive(taken);
                if (reigns && living == null) Calls(Alive);
                if (living != null) living.who.gameObject.SetActive(reigns);
                if (lost && son == null) Calls(Son);
                if (son != null) son.who.gameObject.SetActive(lost);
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
            if (On && menuCamera != null) menuCamera.Held = null;
            Clears();
        }

        /// <summary>Everything that was put together for whoever held the world.</summary>
        void Clears()
        {
            words?.RemoveFromHierarchy();
            if (set != null) Destroy(set);
            set = null; him = null; father = living = son = null;
            servants.Clear(); coming.Clear();
            saying = "";
            if (sky != null) Destroy(sky);
            if (earth != null) Destroy(earth);
            if (grade != null) { if (grade.profile != null) Destroy(grade.profile); Destroy(grade); }
            grade = null; sky = earth = null;
        }

        // ------------------------------------------------------------ putting it together

        /// <summary>One of the two Orions, or his son, who is only wanted now.</summary>
        void Calls(string person) { var one = System.Array.Find(his.court, c => c.person == person); if (one.person != null && !coming.Contains(one)) coming.Enqueue(one); }

        void Build(Throne whose)
        {
            his = whose;
            ridge = new Ridge(stage);
            book = ZarkLines.Load(his.book);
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
            // The words and the name under each other in a box: a label that holds another one is not given any room for its own words
            box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.AddToClassList("imperarch__box");
            words.Add(box);
            line = Text("imperarch__line");
            signed = Text("imperarch__name");

            set = new GameObject(his.name + " and the Catharsis");
            set.transform.SetParent(transform, false);

            him = PrologueActor.Cast(his.name, stage.Catalog.Person(his.person), set.transform);
            him.transform.localScale = Vector3.one * his.size;
            // His arms move; everybody else's hang as they were modelled, with what they hold in them.
            him.Body.LetLimbsPart();
            him.pace = 0f;
            him.ground = ground;
            Vector3 upper = him.Bone("Arm_L").position, fore = him.Bone("Forearm_L").position, hand = him.Bone("Hand_L").position;
            length = (fore - upper).magnitude + (hand - fore).magnitude;
            size = his.ball * length;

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
            float k = his.lamps, power = k * k * his.bright;
            var middle = ground + new Vector3(0.1f, 1.7f, 0.2f) * k;
            VillainMenu.Rim(key, ground + new Vector3(-3.4f, 5.0f, -4.8f) * k, middle, 62f * power);
            VillainMenu.Rim(left, ground + new Vector3(-3.6f, 3.9f, 3.8f) * k, middle, 58f * power);
            VillainMenu.Rim(right, ground + new Vector3(4.0f, 3.7f, 3.6f) * k, middle, 58f * power);
            foreach (var l in new[] { key, left, right }) { l.spotAngle = 84f; l.innerSpotAngle = 46f; }
            glow.range = 9f * k;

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

            int most = PhoneGraphics.Sparing || Mobile.On ? 3 - (taken || reigns ? 1 : 0) - (lost ? 1 : 0) : his.court.Length;
            foreach (var one in his.court) if (one.person != Orion && one.person != Alive && one.person != Son && (one.person != Fallen || fallen) && coming.Count < most) coming.Enqueue(one);
        }

        /// <summary>One of them takes their place. A body is a lot of work, so there is only one in a frame.</summary>
        void FallIn()
        {
            if (coming.Count == 0) return;
            var (person, name, x, z) = coming.Dequeue();
            if (person == "Taravesh" && !fallen) (x, z) = (Empty, 0f);
            bool alive = person == Alive;
            var body = alive ? null : stage.Catalog.Person(person);
            if (body == null && !alive) return;
            var file = CompanionFile.Get(Alive);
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
            if (person == Son) { son = s; who.gameObject.SetActive(lost); }
        }

        Label Text(string of)
        {
            var label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList(of);
            box.Add(label);
            return label;
        }

        // ------------------------------------------------------------ his lines

        void Silence(float seconds)
        {
            saying = "";
            pause = seconds;
            line.text = signed.text = "";
            box.style.opacity = 0f;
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
                signed.text = "\u2014 " + his.name;
                box.style.opacity = 1f;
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
            box.style.opacity = Mathf.Clamp01(1f + stays / Fade);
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
        float Shift => his.aside * Mathf.Tan(Angle * 0.5f * Mathf.Deg2Rad) * view.aspect * his.away;

        void Frame(float dt)
        {
            float shift = Shift, drift = GameSettings.ReducedMotion ? 0f : 1f, t = Time.unscaledTime;
            // It is never quite still: a slow breath, and no more.
            var eye = ground + new Vector3(-shift + 0.035f * drift * his.lamps * Mathf.Sin(t * 0.21f), his.eyes + 0.025f * drift * his.lamps * Mathf.Sin(t * 0.17f + 1f), -his.away);
            var look = Quaternion.LookRotation(ground + new Vector3(-shift, his.aim, 0f) - eye);
            if (entering >= 0f)
            {
                entering += dt;
                float k = Mathf.Clamp01(entering / Entering), e = k * k * (3f - 2f * k);
                eye = Vector3.Lerp(eye, world - (world - eye).normalized * (size * 1.7f), k * e);
                look = Quaternion.Slerp(look, Quaternion.LookRotation(world - eye), e);
            }
            menuCamera.Held = (eye, look, Angle);
            sky.SetVector(Behind, new Vector4(shift / his.away + 0.02f, 0.04f));
        }

        void Stand(float dt)
        {
            float shift = Shift, t = Time.unscaledTime, calm = GameSettings.ReducedMotion ? 0.4f : 1f;
            float Towards(float x, float z) => Mathf.Atan2(-shift - x, -his.away - z) * Mathf.Rad2Deg;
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
            glow.intensity = (2.2f + 0.9f * pulse + 1.4f * squeeze) * his.lamps * his.lamps;
        }

        /// <summary>The world in front of his chest, and a claw under each side of it.</summary>
        void Hold()
        {
            Vector3 right_ = him.transform.right, up = him.transform.up, fwd = him.transform.forward;
            var middle = (him.Bone("Arm_L").position + him.Bone("Arm_R").position) * 0.5f;
            middle += right_ * Vector3.Dot(him.Bone("Chest").position - middle, right_);
            world = middle - up * (his.under * length) + fwd * (his.ahead * length);
            Grasp("L", -right_);
            Grasp("R", right_);

            void Grasp(string of, Vector3 outward)
            {
                var touch = (outward * 0.90f - up * 0.42f - fwd * 0.02f).normalized;
                var hand = world + touch * (size + his.gap * length) - fwd * (his.back * length) - up * (0.02f * length);
                WorldGrip.Bend(him.Bone("Arm_" + of), him.Bone("Forearm_" + of), him.Bone("Hand_" + of), outward, world, hand, outward * 0.8f - up * 0.75f - fwd * 0.25f, 1f);
            }
        }
    }
}
