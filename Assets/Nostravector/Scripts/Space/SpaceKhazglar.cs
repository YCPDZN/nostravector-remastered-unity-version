using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Khazglar on the throne of the caldera: the curtain of fire that only parts for all three of them, what he has to say, the fight, and how
    /// he comes down from his mountain. Everything he does announces itself: a ring on the ground says where the blow will land.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>The hermit, for as long as he is an opponent.</summary>
        class Khaz
        {
            public enum Does { Sits, Stalks, Slams, High, Leaps, Throws, Waits, Rests, Calls, Kneels }
            public const float Most = 4400f, Slam = 3.4f, Quake = 11f, Drop = 4.4f;
            public const int Level = 15;

            public PrologueActor actor;
            public Vector3 at, from, to;
            public float yaw, pace, up, health = Most, time, next, dizzy, wound;
            public int phase = 1, whom, last = -1;
            public Does does = Does.Sits;
            public bool fights, struck;
            public Vector3 Chest => at + new Vector3(0f, up + 1.5f, 0f);
            public void Set(Does what) { does = what; time = 0f; struck = false; }

            /// <summary>Whoever stands there should not, and which way is out of it.</summary>
            public Vector2? Threatens(Vector3 p)
            {
                (Vector3 mid, float reach) = does switch { Does.Slams => (to, Slam), Does.Leaps => (to, Drop), Does.High when time > 0.5f => (at, 5f), _ => (at, 0f) };
                var off = new Vector2(p.x - mid.x, p.z - mid.z);
                if (reach <= 0f || off.magnitude > reach + 0.4f) return null;
                return off.sqrMagnitude > 0.01f ? off.normalized : Vector2.right;
            }
        }

        Khaz khaz;
        bool Fights => khaz != null && khaz.fights || pont != null && pont.fights;
        /// <summary>They stand and listen, and look at whoever speaks.</summary>
        bool staged;
        Vector3 regards;
        float Stares(Vector3 from) => Direction(Flat(regards) - Flat(from));

        Streak[] curtain;
        Streak where, shockwave, glare;
        float curtained, refused = -99f;
        Vector3 waveAt;
        float waved = 9f, pounds;
        readonly HashSet<int> shaken = new HashSet<int>();
        class Tumbling { public Vector3 at; public float time; public Transform rock; public Streak ring; }
        readonly List<Tumbling> rocks_ = new List<Tumbling>();
        Transform hammer;
        float thrown;
        bool threw;
        readonly HashSet<int> hammered = new HashSet<int>();
        AudioSource voice_;

        // ------------------------------------------------------------ the chamber

        void Throne()
        {
            curtain = new Streak[7];
            for (int i = 0; i < curtain.Length; i++) curtain[i] = Streak.Begin(inside, i % 2 == 0 ? new Color(1f, 0.34f, 0.08f) : new Color(1f, 0.62f, 0.18f), Streak.Kind.Aurora, "Curtain", 12);
            curtained = 1f;
            where = Streak.Begin(inside, new Color(1f, 0.30f, 0.10f), Streak.Kind.Ward, "Where it lands");
            shockwave = Streak.Begin(inside, new Color(1f, 0.52f, 0.16f), Streak.Kind.Wave, "Wave");
            glare = Streak.Begin(inside, new Color(1f, 0.56f, 0.24f), Streak.Kind.Ball, "Glare");
            waved = 9f;
            if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
            if (save.station.khazglar) { cave.shut = false; curtained = 0f; return; }
            cave.shut = true;
            khaz = new Khaz { at = Cavern.Seat, yaw = 180f };
            var look = CompanionFile.Get("khazglar").Look(catalog);
            khaz.actor = PrologueActor.Cast("Khazglar", look, catalog, inside);
            khaz.actor.pace = 0f;
            khaz.actor.Wield("weapon.axe.hermit");
            Sits();
        }

        void Sits()
        {
            khaz.Set(Khaz.Does.Sits);
            khaz.at = Cavern.Seat + new Vector3(0f, 0.32f, 0.95f);
            khaz.yaw = 180f; khaz.up = 0f; khaz.pace = 0f;
            khaz.actor.seated = 1f;
        }

        void Unthrone()
        {
            Unforge();
            khaz = null;
            staged = false;
            curtain = null; where = shockwave = glare = null;
            rocks_.Clear();
            hammer = null;
            voice_?.Stop();
        }

        /// <summary>Everything of his, every frame while they walk about in there.</summary>
        void Fight(float dt)
        {
            if (cave == null) return;
            if (cave.dock) { Moored_(dt); return; }
            if (cave.nest && !cave.throne) { Prowls_brood(dt); return; }
            if (!cave.throne) return;
            Curtains(dt);
            Waves(dt);
            Rocks(dt);
            if (cave.camp) { Raids(dt); return; }
            if (cave.house) { Presides(dt); return; }
            if (cave.hold) { Watches_hold(dt); return; }
            if (cave.nest) { Duos(dt); return; }
            if (cave.pinnacle) { Towers(dt); return; }
            if (cave.deep || cave.aboard) { Lurks(dt); return; }
            if (khaz == null) return;
            if (khaz.fights) Duels(dt);
            else if (khaz.does == Khaz.Does.Sits && !scripted)
            {
                khaz.actor.headPitch = 6f;
                khaz.actor.headYaw = Mathf.Clamp(Mathf.DeltaAngle(khaz.yaw, Direction(Flat(feet) - Flat(khaz.at))), -50f, 50f);
                if (!cave.shut && feet.z > Cavern.HallLong + 6.5f) StartCoroutine(Speaks_());
            }
            Stands_(dt);
        }

        /// <summary>His body where he is.</summary>
        void Stands_(float dt)
        {
            if (lying_.Count > 0) Lies_(dt);
            if (cave != null && cave.camp) Poses_camp(dt);
            if (cave != null && cave.house) Attend_house(dt);
            if (cave != null && cave.hold) Attends_hold(dt);
            if (cave != null && cave.pinnacle) Attends_needle(dt);
            if (corpse != null) corpse.Pose(dt);
            if (ghost_ != null) ghost_.Pose(dt);
            if (cave != null && cave.nest || Tower && pair != null) { if (cave.throne) Stands_pair(dt); return; }
            if (pont != null) { Burns(dt); Stood_(dt); return; }
            if (khaz == null) return;
            var a = khaz.actor;
            a.ground = khaz.at + new Vector3(0f, khaz.up, 0f);
            a.yaw = khaz.yaw;
            a.pace = khaz.pace;
            a.airborne = khaz.does == Khaz.Does.Leaps && khaz.up > 0.05f;
            a.climb = khaz.does == Khaz.Does.Leaps ? (khaz.time < 0.9f ? 3f : -3f) : 0f;
            a.Pose(dt);
        }

        // ------------------------------------------------------------ the gate

        bool Together
        {
            get
            {
                if (!With("orion") || !With("nico")) return false;
                foreach (var a in allies) if (a.who.file.id is "orion" or "nico" && (!a.who.Shown || (a.who.who.at - feet).magnitude > 16f)) return false;
                return true;
            }
        }

        void Curtains(float dt)
        {
            bool near = feet.z > Cavern.Gate.z - 6.5f && feet.z < Cavern.Gate.z;
            if (khaz != null && cave.shut && near && !scripted && khaz.does == Khaz.Does.Sits)
            {
                if (Together) { cave.shut = false; Sound(warp, 0.4f, 0.7f); }
                else if (Time.time - refused > 7f) { refused = Time.time; ui.Notice("THE FIRE WON\u2019T PART", "BRING ORION AND NICO", 4.5f, "Khazglar will only face all three of you"); Sound(beep, 0.3f, 0.5f); }
            }
            curtained = Mathf.MoveTowards(curtained, cave.shut ? 1f : 0f, dt / 0.8f);
            if (curtain == null) return;
            var low = new Vector3[13]; var high = new Vector3[13];
            for (int i = 0; i < curtain.Length; i++)
            {
                float z = Cavern.Gate.z + (i - 3) * 0.24f, t = Time.time * (1.1f + 0.13f * i) + i * 1.7f;
                for (int k = 0; k <= 12; k++)
                {
                    float x = (k / 12f - 0.5f) * 2f * (Cavern.HallWide - 0.2f), sway = 0.22f * Mathf.Sin(t * 1.7f + k * 0.9f), top = (5.2f + 0.9f * Mathf.Sin(t * 2.3f + k * 1.3f + i)) * Mathf.Lerp(0.15f, 1f, curtained);
                    low[k] = inside.TransformPoint(new Vector3(x + sway, 0f, z + sway * 0.6f));
                    high[k] = inside.TransformPoint(new Vector3(x + sway * 1.8f, top, z + sway));
                }
                curtain[i].Edges(low, high, curtained * (0.85f + 0.2f * Mathf.Sin(t * 3f)));
            }
        }

        // ------------------------------------------------------------ what he has to say

        bool Onward_()
        {
            var k = Keyboard.current; var m = Mouse.current; var p = Gamepad.current;
            return k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame) || m != null && m.leftButton.wasPressedThisFrame || p != null && p.buttonSouth.wasPressedThisFrame || Mobile.On && Mobile.Tapped;
        }
        bool Skips_() => (Keyboard.current?.escapeKey.wasPressedThisFrame == true || Gamepad.current?.buttonEast.wasPressedThisFrame == true) && SkipKey.Pressed() || folk.SkipTapped;

        /// <summary>Everybody holds still and breathes. The camera is where a scene wants it.</summary>
        void Holds(float dt)
        {
            going = Vector2.zero;
            walker.pace = 0f; walker.guarding = walker.holding = false;
            facing = Mathf.MoveTowardsAngle(facing, Stares(feet), 260f * dt);
            Lands();
            Poses(0f, dt);
            Mirror();
            party?.Tick(dt, false, false);
            Counts_();
            foreach (var g in guests) g.guest.actor.Pose(dt);
            Waves(dt); Curtains(dt);
            Stands_(dt);
            impacts?.Tick(dt);
            jolted = Mathf.MoveTowards(jolted, 0f, dt * 2.2f);
        }

        void Shoots(Vector3 eye_, Vector3 at, float angle)
        {
            float shake = GameSettings.ReducedMotion ? 0f : jolted * 1.6f;
            view.transform.SetPositionAndRotation(inside.TransformPoint(eye_), Quaternion.LookRotation(inside.TransformPoint(at) - inside.TransformPoint(eye_)) * Quaternion.Euler(Mathf.Sin(Time.time * 71f) * shake, Mathf.Sin(Time.time * 57f) * shake, 0f));
            view.fieldOfView = angle;
            walker.Body.gameObject.SetActive(true);
        }

        /// <summary>What the mountain does with a line.</summary>
        void Rings(Olympus.Does what)
        {
            var at = khaz.at;
            switch (what)
            {
                case Olympus.Does.Lands: Sound(blast, 0.8f, 0.7f); Sound(thud, 1f, 0.5f); jolted = 1.1f; cavern.flash = 1.5f; Ripple(at, 6f); impacts.Break(at + Vector3.up * 0.3f); break;
                case Olympus.Does.Thuds: Sound(thud, 0.8f, 0.55f); jolted = 0.45f; cavern.flash = 0.6f; break;
                case Olympus.Does.Flashes: Sound(thud, 0.8f, 0.5f); Sound(smash, 0.4f, 0.6f); jolted = 0.6f; cavern.flash = 1.1f; break;
                case Olympus.Does.Quakes: Sound(blast, 0.9f, 0.5f); jolted = 1f; cavern.flash = 1.3f; Ripple(at, 11f); break;
                case Olympus.Does.Hushes: break;
                case Olympus.Does.Raises: Sound(swing, 0.7f, 0.6f); cavern.flash = 0.8f; break;
                case Olympus.Does.Slams: Sound(blast, 1f, 0.6f); Sound(thud, 1f, 0.45f); jolted = 1.5f; cavern.flash = 2f; Ripple(at, 14f); impacts.Break(at + Vector3.up * 0.4f); folk.Flare(); break;
            }
        }

        void Ripple(Vector3 at, float wide) { waveAt = at; waved = 0f; pounds = wide; }

        /// <summary>One line, with his voice if there is a recording. True when all of it is to be skipped.</summary>
        IEnumerator Says(Olympus.Line line, System.Action<float, float> film)
        {
            var clip = line.voice > 0 ? Resources.Load<AudioClip>(Olympus.Recording(line.voice)) : null;
            float length = clip != null ? clip.length : line.text.Length * 0.062f + 1.2f, rate = Mathf.Clamp(length * 0.82f / line.text.Length, 0.012f, 0.075f);
            cavern.hush = line.does == Olympus.Does.Hushes && !Fights ? 1f : 0f;
            Rings(line.does);
            if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
            khaz.actor.Body.Speak(voice_, line.text, length);
            folk.Speak("KHAZGLAR");
            yield return null;
            // The first press shows all the words while the voice goes on, and the second goes on to the next line
            bool whole_ = false;
            for (float t = 0f; t < length + 0.55f; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f);
                if (cave == null || khaz == null) yield break;
                if (Skips_()) { skipped_ = true; break; }
                if (Onward_()) { if (whole_ || t >= line.text.Length * rate) break; whole_ = true; }
                folk.Type(line.text, whole_ ? line.text.Length : (int)(t / rate));
                Holds(dt);
                film(t, length);
                yield return null;
            }
            voice_.Stop();
            khaz.actor.Body.Hush();
        }
        bool skipped_, hesSpoken;

        /// <summary>From four sides, one after the other, always a little on the move.</summary>
        System.Action<float, float> Film(int shot, string about)
        {
            Vector3 him = khaz.at, me_ = feet, side = Vector3.Cross(Vector3.up, (him - me_).normalized);
            Comrade_ friend = allies.Find(a => a.who.file.id == about);
            if (friend != null)
                return (t, long_) =>
                {
                    // First whom he means, and then him again
                    var p = friend.who.who.at;
                    var out_ = (khaz.at - p).normalized;
                    if (t < long_ * 0.55f) Shoots(p + out_ * (2.2f - 0.1f * t) + side * 0.7f + new Vector3(0f, 1.62f, 0f), p + new Vector3(0f, 1.5f, 0f), 32f);
                    else Shoots(p - out_ * 1.5f + side * 0.9f + new Vector3(0f, 1.75f, 0f), khaz.at + new Vector3(0f, 1.7f, 0f), 34f);
                };
            return (shot % 4) switch
            {
                0 => (t, _) => Shoots(khaz.at + (me_ - him).normalized * (3.3f - 0.12f * t) + side * 1.5f + new Vector3(0f, 0.7f, 0f), khaz.at + new Vector3(0f, 1.65f, 0f), 42f),
                1 => (t, _) => Shoots(me_ + (me_ - him).normalized * 1.8f + side * (1.2f - 0.05f * t) + new Vector3(0f, 1.95f, 0f), khaz.at + new Vector3(0f, 1.4f, 0f), 40f),
                2 => (t, _) => Shoots(khaz.at + (me_ - him).normalized * 1.75f - side * (0.75f - 0.04f * t) + new Vector3(0f, 1.95f, 0f), khaz.at + new Vector3(0f, 1.82f, 0f), 33f),
                _ => (t, _) => Shoots(khaz.at + (him - me_).normalized * 2.6f + side * (1.9f - 0.08f * t) + new Vector3(0f, 2.5f, 0f), me_ + new Vector3(0f, 1.2f, 0f), 46f)
            };
        }

        /// <summary>Through the curtain. He comes off the throne in one leap, and then he speaks.</summary>
        IEnumerator Speaks_()
        {
            scripted = staged = true;
            skipped_ = false;
            cave.shut = true;
            doing = Doing.Delves;
            ui.Prompt(null);
            ui.Letterbox(true);
            folk.EndDuel();
            party?.Hush(true);
            regards = khaz.at;
            var stand = new Vector3(Mathf.Clamp(feet.x, -3f, 3f), 0f, Mathf.Max(feet.z, Cavern.HallLong + 7f));
            feet = stand;
            // Those with them stand on either side
            int n = 0;
            foreach (var a in allies)
            {
                float s = a.who.file.id == "orion" ? -1f : a.who.file.id == "nico" ? 1f : n % 2 == 0 ? -2f : 2f;
                n++;
                a.down = 0f;
                a.who.who.Put(cave.Inside(stand + new Vector3(s * 2.1f, 0f, -0.7f - Mathf.Abs(s) * 0.3f), 0.4f), 0f);
                a.who.who.actor.Wield(null);
                a.who.pack.Jumped();
            }
            Behind_(stand, Vector3.back);
            walker.Wield(null);
            yield return Lands_(stand + new Vector3(0f, 0f, 6.4f));
            if (khaz == null) yield break;
            folk.Skip(true);
            if (hesSpoken) yield return Says(Olympus.Again, Film(0, ""));
            else
            {
                var lines = Olympus.Speech(save.look.species);
                for (int i = 0; i < lines.Length && !skipped_; i++)
                {
                    if (i == lines.Length - 1) khaz.actor.leftArm.much = khaz.actor.rightArm.much = 0f;
                    var film = Film(i == lines.Length - 1 ? 2 : i, lines[i].about);
                    bool raises = lines[i].does == Olympus.Does.Raises;
                    yield return Says(lines[i], (t, l) =>
                    {
                        if (raises) khaz.actor.rightArm = (new Vector3(-150f, 0f, 14f), new Vector3(-16f, 0f, 0f), Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(t / 0.8f, (l - t) / 0.6f))));
                        film(t, l);
                    });
                    if (khaz == null) yield break;
                }
                hesSpoken = true;
            }
            khaz.actor.leftArm.much = khaz.actor.rightArm.much = 0f;
            cavern.hush = 0f;
            folk.Hush();
            folk.Skip(false);
            Begins();
        }

        /// <summary>He stands up, and lands in front of them.</summary>
        IEnumerator Lands_(Vector3 goal)
        {
            var from = khaz.at;
            for (float t = 0f; t < 1.1f; t += Time.deltaTime)
            {
                khaz.actor.seated = 1f - Mathf.SmoothStep(0f, 1f, t / 0.7f);
                khaz.at = Vector3.Lerp(from, new Vector3(from.x, 0f, from.z - 1.6f), Mathf.SmoothStep(0f, 1f, t / 1f));
                regards = khaz.at;
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(feet + new Vector3(1.4f, 2.0f, -2.6f), khaz.at + new Vector3(0f, 1.8f, 0f), Mathf.Lerp(46f, 24f, Mathf.SmoothStep(0f, 1f, t / 0.9f)));
                yield return null;
                if (khaz == null) yield break;
            }
            khaz.actor.seated = 0f;
            from = khaz.at;
            khaz.Set(Khaz.Does.Leaps);
            khaz.actor.squash = 1f;
            Sound(swing, 0.8f, 0.5f);
            const float Long = 1.05f;
            for (float t = 0f; t < Long; t += Time.deltaTime)
            {
                float u = t / Long;
                khaz.time = t;
                khaz.at = Vector3.Lerp(from, goal, u);
                khaz.up = 7.5f * 4f * u * (1f - u);
                regards = khaz.at;
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(feet + new Vector3(2.4f, 0.8f, -3.4f), khaz.at + new Vector3(0f, khaz.up * 0.8f + 1f, 0f), 58f);
                yield return null;
                if (khaz == null) yield break;
            }
            khaz.at = goal; khaz.up = 0f;
            khaz.Set(Khaz.Does.Waits);
            khaz.actor.squash = 1f;
            regards = khaz.at;
        }

        /// <summary>Now it is a fight.</summary>
        void Begins()
        {
            staged = scripted = false;
            ui.Letterbox(false);
            doing = Doing.Walks;
            placed = false;
            orbit = facing = Direction(Flat(khaz.at) - Flat(feet));
            tilt = 12f;
            vigour = MostVigour;
            khaz.fights = true;
            khaz.phase = 1;
            khaz.next = 4f;
            khaz.Set(Khaz.Does.Stalks);
            unhurt = 0f;
            foreach (var a in allies) a.next = Random.Range(0.5f, 1.6f);
            ui.Notice("THE HERMIT OF OLYMPUS MONS", "KHAZGLAR", 3.5f, "Space to roll out of a ring and through the wave, right mouse button to guard");
        }

        /// <summary>He was too much for them this time. It begins again at the gate, without the speech.</summary>
        void Retries()
        {
            beasts.Remove();
            beasts = new MarsBeasts(cave, inside, impacts, (clip, loud, pitch) => Sound(clip, loud, pitch)) { Bites = Bitten, Fallen = Felled, Prey = Preyed };
            foreach (var r in rocks_) { if (r.rock != null) Destroy(r.rock.gameObject); if (r.ring != null) Destroy(r.ring.gameObject); }
            rocks_.Clear();
            if (hammer != null) Destroy(hammer.gameObject);
            hammer = null; threw = false;
            where.Hide(); glare.Hide();
            khaz.fights = false;
            // He gets his breath back as well, but what they have done to him still counts for something
            khaz.health = Mathf.Min(Khaz.Most, khaz.health + Khaz.Most * 0.4f);
            khaz.actor.Wield("weapon.axe.hermit");
            khaz.actor.Calm();
            khaz.actor.kneel = 0f;
            khaz.actor.leftArm.much = khaz.actor.rightArm.much = 0f;
            Sits();
            cavern.anger = 0f;
            cave.shut = true;
            feet = new Vector3(0f, 0f, 19f);
            facing = orbit = 0f;
        }

        // ------------------------------------------------------------ the fight

        Vector3 Whom(int k) => k <= 0 || k > Friends ? feet : Friend(k - 1).At;

        void Chooses()
        {
            var k = khaz;
            // Mostly the one who came up here to ask him something
            var can = new List<int> { 0, 0, 0 };
            for (int i = 0; i < Friends; i++)
            {
                if (Friend(i).down > 0f || !Friend(i).Shown) continue;
                can.Add(i + 1);
                // However many residents came along, it stays between him and the player
                if (Friend(i).guest != null) can.Add(0);
            }
            k.whom = can[Random.Range(0, can.Count)];
            float far = (Flat(Whom(k.whom)) - Flat(k.at)).magnitude, luck = Random.value;
            var next = far < 4.6f ? luck < 0.62f ? Khaz.Does.Slams : luck < 0.88f ? Khaz.Does.High : Khaz.Does.Leaps
                : far < 10f ? luck < 0.42f ? Khaz.Does.Leaps : luck < 0.70f ? Khaz.Does.Throws : luck < 0.86f ? Khaz.Does.High : Khaz.Does.Stalks
                : luck < 0.60f ? Khaz.Does.Leaps : Khaz.Does.Throws;
            if ((int)next == k.last && next != Khaz.Does.Slams) next = far < 5.5f ? Khaz.Does.Slams : next == Khaz.Does.Leaps ? Khaz.Does.Throws : Khaz.Does.Leaps;
            if (next == Khaz.Does.Slams && far > 5.5f) next = Khaz.Does.Stalks;
            k.last = (int)next;
            k.Set(next);
            k.from = k.at;
            switch (next)
            {
                case Khaz.Does.Stalks: k.next = Random.Range(0.7f, 1.5f); break;
                case Khaz.Does.Slams: k.actor.haste = 1f; k.actor.Attack(k.phase == 3 ? 0.42f : 0.62f); Sound(swing, 0.4f, 0.6f); break;
                case Khaz.Does.High: folk.Word("\u201CKNEEL!\u201D", 1.0f, new Color(1f, 0.62f, 0.28f)); Sound(swing, 0.5f, 0.45f); break;
                case Khaz.Does.Leaps: k.actor.squash = 1f; k.to = cave.Inside(Whom(k.whom), 0.8f); break;
                case Khaz.Does.Throws: k.actor.Attack(0.35f); break;
            }
        }

        void Duels(float dt)
        {
            var k = khaz;
            var a = k.actor;
            float swift = k.phase == 3 ? 1.28f : k.phase == 2 ? 1.12f : 1f;
            k.time += dt;
            k.pace = 0f;
            k.dizzy = Mathf.Max(0f, k.dizzy - dt);
            var goal = Whom(k.whom);
            float towards = Direction(Flat(goal) - Flat(k.at)), far = (Flat(goal) - Flat(k.at)).magnitude;
            void Turn_(float fast) => k.yaw = Mathf.MoveTowardsAngle(k.yaw, towards, fast * dt);
            a.poised = true;
            a.headPitch = a.headYaw = 0f;
            bool ring = false;
            switch (k.does)
            {
                case Khaz.Does.Stalks:
                    Turn_(240f);
                    if (far > 2.6f)
                    {
                        k.pace = (3.1f + 0.8f * (k.phase - 1)) * (far > 9f ? 1.5f : 1f);
                        var way = Ahead(k.yaw);
                        k.at = cave.Inside(k.at + new Vector3(way.x, 0f, way.y) * (k.pace * dt), 0.6f);
                    }
                    if (k.time > k.next || far < 3.2f && k.time > 0.35f) Chooses();
                    break;

                case Khaz.Does.Slams:
                {
                    if (!k.struck && k.time < 0.5f) Turn_(200f);
                    var on_ = Ahead(k.yaw);
                    k.to = k.at + new Vector3(on_.x, 0f, on_.y) * 1.9f;
                    ring = !k.struck;
                    if (ring) Marks_(k.to, Khaz.Slam, k.time / (k.phase == 3 ? 0.75f : 0.95f));
                    // A step into the blow
                    if (!k.struck && far > 2.4f) k.at = cave.Inside(k.at + new Vector3(on_.x, 0f, on_.y) * (2.2f * dt), 0.6f);
                    if (!k.struck && (a.Struck || k.time > 1.9f))
                    {
                        k.struck = true;
                        Booms(k.to, Khaz.Slam, 16f, 1f);
                    }
                    if (k.struck && !a.Attacking) { k.Set(Khaz.Does.Rests); k.next = 0.75f / swift; }
                    break;
                }

                case Khaz.Does.High:
                {
                    float wind = 1.25f / swift, u = Mathf.Clamp01(k.time / wind);
                    if (!k.struck)
                    {
                        Turn_(90f);
                        float up = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(u * 1.6f));
                        a.rightArm = (new Vector3(-158f, 0f, 12f), new Vector3(-22f, 0f, 0f), up); a.leftArm = (new Vector3(-158f, 0f, -12f), new Vector3(-22f, 0f, 0f), up);
                        a.hunch = -10f * up;
                        glare.Around(inside.TransformPoint(k.at + new Vector3(0f, 3.2f, 0f)), 1.6f + 1.2f * u, 1.3f * u);
                        Marks_(k.at, Khaz.Quake, u);
                        ring = true;
                        if (u >= 1f) { k.struck = true; k.time = wind; Sound(blast, 0.9f, 0.6f); jolted = 1.2f; cavern.flash = 1f; Ripple(k.at, Khaz.Quake); shaken.Clear(); impacts.Break(k.at + Vector3.up * 0.3f); glare.Hide(); a.squash = 1f; }
                    }
                    else
                    {
                        float down = Mathf.Clamp01((k.time - wind) / 0.12f), back = Mathf.Clamp01((k.time - wind - 0.7f) / 0.4f);
                        var fall = Vector3.Lerp(new Vector3(-158f, 0f, 12f), new Vector3(-36f, 0f, 4f), down);
                        a.rightArm = (fall, new Vector3(-10f, 0f, 0f), 1f - back); a.leftArm = (new Vector3(fall.x, 0f, -fall.z), new Vector3(-10f, 0f, 0f), 1f - back);
                        a.hunch = Mathf.Lerp(-10f, 26f, down) * (1f - back);
                        if (back >= 1f) { a.hunch = 0f; k.Set(Khaz.Does.Rests); k.next = 1.1f / swift; }
                    }
                    break;
                }

                case Khaz.Does.Leaps:
                {
                    const float Crouch = 0.5f, Air = 0.95f;
                    if (k.time < Crouch) { Turn_(420f); k.to = cave.Inside(goal, 0.8f); k.from = k.at; a.hunch = 20f * Mathf.Clamp01(k.time / 0.3f); if (k.time + dt >= Crouch) Sound(swing, 0.7f, 0.5f); Marks_(k.to, Khaz.Drop, 0.1f); ring = true; break; }
                    a.hunch = 0f;
                    float u = Mathf.Clamp01((k.time - Crouch) / Air);
                    k.at = Vector3.Lerp(k.from, k.to, u);
                    k.up = 4.6f * 4f * u * (1f - u);
                    Marks_(k.to, Khaz.Drop, u); ring = true;
                    if (u < 1f) break;
                    k.up = 0f; a.squash = 1f;
                    Booms(k.to, Khaz.Drop, 20f, 1.2f);
                    ring = false;
                    k.Set(Khaz.Does.Rests); k.next = 1.2f / swift;
                    break;
                }

                case Khaz.Does.Throws:
                    if (!threw && !k.struck) Turn_(300f);
                    if (!k.struck && (a.Struck || k.time > 1.6f)) { k.struck = true; Hurls(); }
                    if (threw) Turn_(120f);
                    if (k.struck && !threw) { k.Set(Khaz.Does.Rests); k.next = 0.8f / swift; }
                    break;

                case Khaz.Does.Calls:
                    Turn_(120f);
                    if (k.time > 1.9f) { a.rightArm.much = 0f; Chooses(); }
                    else a.rightArm = (new Vector3(-160f, 0f, 10f), new Vector3(-12f, 0f, 0f), Mathf.Clamp01(Mathf.Min(k.time / 0.35f, (1.9f - k.time) / 0.4f)));
                    break;

                case Khaz.Does.Rests:
                    // Now is the time to strike
                    if (k.time > k.next) Chooses();
                    break;
            }
            if (!ring) where.Hide();
            Flies(dt);
            // He is broad, and nobody walks through him
            if (k.up < 1f)
            {
                var off = Flat(feet) - Flat(k.at);
                if (off.magnitude < 0.95f) { off = off.sqrMagnitude > 0.001f ? off.normalized * 0.95f : Vector2.down * 0.95f; feet = cave.Inside(k.at + new Vector3(off.x, 0f, off.y), 0.38f); }
            }
            if (k.phase == 3 && (rockfall -= dt) <= 0f)
            {
                rockfall = 4.4f;
                Drops(feet + new Vector3(going.x, 0f, going.y) * 0.5f);
                Drops(cave.Inside(k.at + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * new Vector3(0f, 0f, Random.Range(4f, 14f)), 1f));
            }
        }
        float rockfall;

        /// <summary>A ring on the ground that fills until the blow lands.</summary>
        void Marks_(Vector3 at, float wide, float u) => where.Flat(inside.TransformPoint(new Vector3(at.x, 0.09f, at.z)), wide * 2.3f, Time.time * 24f, 0.35f + 1.1f * Mathf.Clamp01(u) * Mathf.Clamp01(u));

        /// <summary>The hammer, or he himself, comes down there.</summary>
        void Booms(Vector3 at, float reach, float raw, float hard)
        {
            Sound(blast, 0.75f, 0.75f); Sound(thud, 0.9f, 0.6f);
            jolted = Mathf.Max(jolted, 0.8f * hard);
            cavern.flash = Mathf.Max(cavern.flash, 0.7f * hard);
            Ripple(at, reach); shaken.Clear(); for (int i = 0; i <= Friends; i++) shaken.Add(i);
            impacts.Break(at + Vector3.up * 0.25f);
            haunt?.life.Burst(at + Vector3.up * 0.2f, 0.5f, 8);
            if ((Flat(feet) - Flat(at)).magnitude < reach && height < 1.7f) Wounds(raw, at, "ROLLED CLEAR");
            for (int i = 0; i < Friends; i++) if (Friend(i).down <= 0f && !Friend(i).Body.Untouchable && (Flat(Friend(i).At) - Flat(at)).magnitude < reach * 0.8f) Knocks(i, at, true);
        }

        /// <summary>The wave of a blow runs out over the ground. Whoever rolls through it, or is in the air when it passes, feels nothing.</summary>
        void Waves(float dt)
        {
            if (shockwave == null) return;
            waved += dt;
            float long_ = 0.12f + pounds * 0.055f, u = waved / long_;
            if (u >= 1f) { shockwave.Hide(); return; }
            float r = pounds * Mathf.Pow(u, 0.8f);
            shockwave.Flat(inside.TransformPoint(new Vector3(waveAt.x, 0.12f, waveAt.z)), r * 2.2f, 0f, 2.4f * (1f - u * u));
            if (!Fights || pounds < Khaz.Quake) return;
            for (int i = 0; i <= Friends; i++)
            {
                if (shaken.Contains(i) || (Flat(Whom(i)) - Flat(waveAt)).magnitude > r) continue;
                shaken.Add(i);
                if (i == 0)
                {
                    if (height > 0.22f || walker.Untouchable) folk.Word(height > 0.22f ? "OVER IT" : "DODGED", 0.7f, null);
                    else Wounds(13f, waveAt, "DODGED");
                }
                else if (Friend(i - 1).down <= 0f && Random.value < 0.5f) Knocks(i - 1, waveAt, true);
            }
        }

        // ------------------------------------------------------------ the hammer, thrown

        Vector3 hurled, hurls;

        void Hurls()
        {
            var way = Ahead(khaz.yaw);
            hurled = khaz.at + new Vector3(way.x, 0f, way.y) * 0.8f + new Vector3(0f, 1.25f, 0f);
            hurls = new Vector3(way.x, 0f, way.y);
            khaz.actor.Wield(null);
            hammer = new GameObject("Thrown hammer").transform;
            hammer.SetParent(inside, false);
            var pen = new Pen();
            var (grip, matter) = Arms.Of("weapon.axe.hermit");
            Arms.Draw(pen, grip, matter);
            Shown.Under(hammer, pen, "Hammer");
            hammer.localScale = Vector3.one * 1.5f;
            thrown = 0f; threw = true;
            hammered.Clear();
            Sound(swing, 0.9f, 0.55f);
        }

        void Flies(float dt)
        {
            if (!threw || hammer == null) return;
            const float Out = 0.85f, Long = 15.5f;
            thrown += dt;
            bool back = thrown > Out;
            if (back && hammered.Count < 90) { hammered.Clear(); for (int i = 0; i < 100; i++) hammered.Add(1000 + i); }
            var hand = khaz.at + new Vector3(0f, 1.3f, 0f);
            float u = thrown / Out;
            var p = !back ? hurled + hurls * (Long * (1f - (1f - u) * (1f - u))) : Vector3.Lerp(hurled + hurls * Long, hand, Mathf.Pow((thrown - Out) / Out, 1.6f));
            hammer.localPosition = p;
            hammer.localRotation = Quaternion.LookRotation(hurls) * Quaternion.Euler(0f, thrown * 1300f, 90f);
            glare.Around(inside.TransformPoint(p), 1.2f, 0.9f);
            for (int i = 0; i <= Friends; i++)
            {
                if (hammered.Contains(i) || (Flat(Whom(i)) - Flat(p)).magnitude > 1.05f) continue;
                hammered.Add(i);
                if (i == 0) { if (height < 1.3f) Wounds(14f, p, "DODGED"); }
                else if (Friend(i - 1).down <= 0f && !Friend(i - 1).Body.Untouchable) Knocks(i - 1, p, true);
            }
            if (thrown < Out * 2f) return;
            threw = false;
            Destroy(hammer.gameObject);
            hammer = null;
            glare.Hide();
            khaz.actor.Wield("weapon.axe.hermit");
            Sound(thud, 0.5f, 1.2f);
        }

        // ------------------------------------------------------------ the roof comes down

        void Drops(Vector3 at)
        {
            at = cave.Inside(at, 0.8f);
            var ring = Streak.Begin(inside, new Color(1f, 0.44f, 0.16f), Streak.Kind.Ward, "Rock ring");
            var rock = new GameObject("Rock").transform;
            rock.SetParent(inside, false);
            var pen = new Pen().Seed(Random.Range(1, 999));
            // Out in the open it is their own guns
            if (cave.camp) pen.Paint(new Color(0.12f, 0.12f, 0.15f)).Tube(new Vector3(0f, -0.7f, 0f), new Vector3(0f, 0.6f, 0f), 0.30f, 0.34f, 10).Dome(new Vector3(0f, -0.7f, 0f), new Vector3(0.30f, 0.5f, 0.30f), -1f, 0f, 10, 4).Shine(cave.look.vein).Ring(new Vector3(0f, 0.1f, 0f), 0.34f, 0.40f, 0.12f, 12); else
            pen.Paint(cave.look.rock).Boulder(Vector3.zero, new Vector3(1.7f, 1.5f, 1.6f), 0.25f).Shine(cave.look.vein).Crystal(new Vector3(0.2f, 0.4f, 0.3f), new Vector3(0.4f, 1f, 0.3f), 0.18f, 0.7f);
            Shown.Under(rock, pen, "Rock", false);
            rock.localPosition = at + Vector3.up * 22f;
            rocks_.Add(new Tumbling { at = at, rock = rock, ring = ring });
        }

        void Rocks(float dt)
        {
            const float Warns = 0.95f, Falls = 0.45f, Reach = 2.6f;
            for (int i = rocks_.Count - 1; i >= 0; i--)
            {
                var r = rocks_[i];
                r.time += dt;
                float u = Mathf.Clamp01((r.time - Warns) / Falls);
                r.ring.Flat(inside.TransformPoint(new Vector3(r.at.x, 0.10f, r.at.z)), Reach * 2.2f, -Time.time * 30f, 0.4f + 0.9f * Mathf.Clamp01(r.time / (Warns + Falls)));
                r.rock.localPosition = r.at + Vector3.up * Mathf.Lerp(22f, 0.4f, u * u);
                r.rock.localRotation = cave.camp ? Quaternion.Euler(0f, r.time * 300f, 0f) : Quaternion.Euler(r.time * 210f, r.time * 90f, 0f);
                if (u < 1f) continue;
                Sound(smash, 0.7f, 0.7f); Sound(thud, 0.7f, 0.7f);
                jolted = Mathf.Max(jolted, 0.5f);
                impacts.Break(r.at + Vector3.up * 0.4f);
                haunt?.life.Burst(r.at + Vector3.up * 0.4f, 0.6f, 9);
                if ((Flat(feet) - Flat(r.at)).magnitude < Reach && height < 2f) Wounds(14f, r.at, "DODGED");
                for (int k = 0; k < Friends; k++) if (Friend(k).down <= 0f && (Flat(Friend(k).At) - Flat(r.at)).magnitude < Reach * 0.7f) Knocks(k, r.at, true);
                Destroy(r.rock.gameObject); Destroy(r.ring.gameObject);
                rocks_.RemoveAt(i);
            }
        }

        // ------------------------------------------------------------ being hit

        /// <summary>A blow against him.</summary>
        Vector3? StruckHim(Vector3 from, float heading, float further, float sweep, float hurt)
        {
            if (pair != null) return StruckPair(from, heading, further, sweep, hurt);
            if (pont != null) return StruckJames(from, heading, further, sweep, hurt);
            if (khaz == null || !Fights || khaz.does == Khaz.Does.Kneels || khaz.up > 1.6f) return null;
            var gap = Flat(khaz.at) - Flat(from);
            if (gap.magnitude > 2.0f + further || gap.magnitude > 0.8f && Mathf.Abs(Mathf.DeltaAngle(heading, Direction(gap))) > sweep + 14f) return null;
            var k = khaz;
            // While he gets his breath back, or has no hammer, it goes deeper
            if (k.does == Khaz.Does.Rests || threw) hurt *= 1.25f;
            k.health -= hurt;
            k.wound += hurt;
            impacts.Hit(k.Chest, new Vector3(gap.x, 0f, gap.y).normalized, new Color(1f, 0.52f, 0.22f), Mathf.Clamp01(hurt / 70f));
            if (k.wound > Khaz.Most * 0.075f && Time.time > stilled && k.does is Khaz.Does.Stalks or Khaz.Does.Rests) { k.wound = 0f; k.actor.Flinch(0f, 0.8f); k.Set(Khaz.Does.Rests); k.next = 0.8f; }
            if (k.health <= 0f) { k.health = 0f; StartCoroutine(Kneels_()); }
            else if (k.phase == 1 && k.health < Khaz.Most * 0.60f) Turns_(2);
            else if (k.phase == 2 && k.health < Khaz.Most * 0.30f) Turns_(3);
            return k.Chest;
        }

        /// <summary>The next part of the fight.</summary>
        void Turns_(int phase)
        {
            khaz.phase = phase;
            var line = phase == 2 ? Olympus.Hounds : Olympus.Angry;
            Barks(line);
            Rings(line.does);
            khaz.actor.leftArm.much = khaz.actor.rightArm.much = 0f; khaz.actor.hunch = 0f; khaz.up = 0f;
            glare.Hide();
            khaz.Set(Khaz.Does.Calls);
            cavern.anger = phase == 2 ? 0.45f : 1f;
            if (phase == 2) beasts.Wakes("rusthound", Cavern.Centre, 3, 15f);
            else { beasts.Wakes("duststalker", Cavern.Centre, 2, 15f); rockfall = 2.6f; }
        }

        /// <summary>He says something while the fight goes on.</summary>
        void Barks(Olympus.Line line)
        {
            var clip = Resources.Load<AudioClip>(Olympus.Recording(line.voice));
            party?.Hush();
            if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
            khaz.actor.Body.Speak(voice_, line.text, clip != null ? clip.length : 3f);
            ui.Speak("KHAZGLAR", line.text);
        }

        bool Bars_Khazglar()
        {
            if (pont != null) return Bars_James();
            if (!Fights || scripted) return false;
            bool windup = khaz.does is Khaz.Does.Slams or Khaz.Does.High or Khaz.Does.Leaps && !khaz.struck, open = khaz.does == Khaz.Does.Rests || threw;
            folk.Duel("Khazglar", khaz.health / Khaz.Most, 1f, vigour / MostVigour, 1f, khaz.Chest, false, windup, open, view, Khaz.Level, save.growth.Level);
            folk.Hold(Weapon_, Mathf.CeilToInt(vigour), Mathf.RoundToInt(MostVigour));
            folk.Phase(khaz.phase switch { 1 => "", 2 => "THE HOUNDS ARE AWAKE", _ => "THE MOUNTAIN IS ANGRY" });
            calm = 0f;
            return true;
        }

        // ------------------------------------------------------------ enough

        IEnumerator Kneels_()
        {
            scripted = staged = true;
            skipped_ = false;
            khaz.fights = false;
            party?.Hush(true);
            khaz.Set(Khaz.Does.Kneels);
            khaz.up = 0f; khaz.pace = 0f;
            var a = khaz.actor;
            a.Calm(); a.hunch = 0f; a.leftArm.much = a.rightArm.much = 0f;
            where.Hide(); glare.Hide();
            if (hammer != null) Destroy(hammer.gameObject);
            hammer = null; threw = false;
            a.Wield("weapon.axe.hermit");
            foreach (var r in rocks_) { Destroy(r.rock.gameObject); Destroy(r.ring.gameObject); }
            rocks_.Clear();
            beasts.Remove();
            beasts = new MarsBeasts(cave, inside, impacts, (clip, loud, pitch) => Sound(clip, loud, pitch)) { Bites = Bitten, Fallen = Felled, Prey = Preyed };
            folk.EndDuel();
            cavern.anger = 0f; cavern.flash = 1.6f;
            Sound(blast, 0.7f, 0.5f);
            doing = Doing.Delves;
            ui.Prompt(null);
            ui.Letterbox(true);
            ui.Notice("THE HERMIT OF OLYMPUS MONS", "KHAZGLAR KNEELS", 4f);
            regards = khaz.at;
            khaz.yaw = Direction(Flat(feet) - Flat(khaz.at));
            foreach (var m in allies) { m.down = 0f; m.who.who.actor.hunch = 0f; }
            Behind_(feet, (feet - khaz.at).normalized);
            var side = Vector3.Cross(Vector3.up, (khaz.at - feet).normalized);
            for (float t = 0f; t < 3.2f; t += Time.deltaTime)
            {
                a.kneel = Mathf.SmoothStep(0f, 1f, t / 0.9f);
                a.headPitch = 16f * a.kneel;
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(khaz.at + (feet - khaz.at).normalized * 4.2f + side * (2.4f - 0.2f * t) + new Vector3(0f, 1.1f, 0f), khaz.at + new Vector3(0f, 1.0f, 0f), 46f);
                yield return null;
                if (khaz == null) yield break;
            }
            // They come together around him
            var gap = (feet - khaz.at).normalized;
            feet = cave.Inside(khaz.at + gap * 3.4f, 0.4f);
            foreach (var m in allies)
            {
                float s = m.who.file.id == "orion" ? -1f : m.who.file.id == "nico" ? 1f : 1.9f;
                m.who.who.Put(cave.Inside(feet + side * (s * 1.7f) + gap * 0.5f, 0.4f), Direction(Flat(khaz.at) - Flat(feet)));
                m.who.who.actor.Wield(null);
                m.who.pack.Jumped();
            }
            Behind_(feet, gap);
            walker.Wield(null);
            folk.Skip(true);
            for (int i = 0; i < Olympus.Beaten.Length && !skipped_; i++)
            {
                var line = Olympus.Beaten[i];
                var film = Film(line.about == "all" ? 1 : i == 0 ? 0 : 2, line.about);
                bool rises = i == 2;
                yield return Says(line, (t, l) => { if (rises) { a.kneel = 1f - Mathf.SmoothStep(0f, 1f, (t - 0.4f) / 1.2f); a.headPitch = 16f * a.kneel; } film(t, l); });
                if (khaz == null) yield break;
            }
            a.kneel = 0f; a.headPitch = 0f;
            cavern.hush = 0f;
            folk.Hush();
            folk.Skip(false);
            Follows_();
        }

        /// <summary>The hermit comes down from his mountain, and with them.</summary>
        void Follows_()
        {
            var at = khaz.at; float yaw = khaz.yaw;
            Destroy(khaz.actor.gameObject);
            khaz = null;
            save.station.khazglar = true;
            save.station.climbed = Olympus.Floors;
            // Once for all, wherever the story is told over again
            if (!save.growth.told.Contains("khazglar")) { save.growth.told.Add("khazglar"); Teach(1200f); }
            var who = party.Join("khazglar", at, yaw);
            var had = new List<Vector3>();
            foreach (var a in allies) had.Add(a.who.who.at);
            Allies();
            for (int i = 0; i < allies.Count && i < had.Count; i++) allies[i].who.who.Put(had[i], 0f);
            who?.who.Put(at, yaw);
            cave.shut = false;
            cavern.Opens(true);
            staged = scripted = false;
            ui.Letterbox(false);
            doing = Doing.Walks;
            placed = false;
            vigour = MostVigour;
            Sound(ping, 0.5f, 0.6f);
            ui.Notice("THE HERMIT OF OLYMPUS MONS", "KHAZGLAR JOINS YOUR CREW", 7f, "The way down is at the foot of the throne");
            Snapshot();
        }
    }
}
