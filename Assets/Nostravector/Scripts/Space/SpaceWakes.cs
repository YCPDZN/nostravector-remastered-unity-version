using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV, two years on. The wanderer wakes on a bier in the gardens of Archiostal, and Am-Grek tells them what they have missed. While
    /// they walk, everything turns red, and a voice without a name speaks to them. By the lake Archamus waits: he shows them the galaxy as it
    /// is now, and gives them his ship. Words and recordings are from the browser game. It all happens where they can walk about afterwards.
    /// </summary>
    public partial class SpaceDirector
    {
        bool Awake4 => save.chapter == 4 && save.station.timeSkip;
        bool ToWake => Awake4 && !save.station.woken;
        bool ToArchamus => Awake4 && save.station.woken && !save.station.jewelGiven;

        /// <summary>What there is to do after the two years, or null.</summary>
        string Awake_ => !Awake4 ? null : Far_ ? Xonexi_ : ToWake ? "" : ToArchamus ? "Find Archamus in the gardens of Archiostal" : ToJosiah;

        /// <summary>He stands at his father's grave on Earth, and Ferry/Graveside.cs has the rest of it.</summary>
        bool WithJosiah => Awake4 && save.station.JosiahWaits;
        string ToJosiah => !save.station.JosiahWaits ? ToPlan
            : InSol("earth") == null ? "Jump to Sol: Josiah Williams II is in New London, on Earth"
            : $"{(save.station.josiahMet ? "Bring Josiah Williams II back into the light" : "Find Josiah Williams II")}  \u00b7  land in New London, on Earth";

        /// <summary>A scene that has the camera and everybody in it, every frame.</summary>
        Action<float> films_;
        /// <summary>How dark it is, for as long as a scene wants to say so itself.</summary>
        float? shade_;

        // ------------------------------------------------------------ what is said

        static readonly string[] AmGrekSays =
        {
            "Easy. Your heart has not beaten in a long time. It is still remembering how.",
            "You are on Archiostal, above Malana. The last free sky the Grek have left.",
            "Archamus carried you here himself, two years ago. He told no one why, and no one dared to ask.",
            "I am Am-Grek, High Hierarch of the Grek Empire. What is left of it.",
            "While you slept, the Catharsis broke its chains. I put those chains on them. I watched them break.",
            "Carax burned. My capital, my people, my throne. They took our worlds one by one, and they did not stop.",
            "Only Malana still stands. Only this glass, and the stubbornness of old roots.",
            "I watched you on Mercury, wanderer. I saw you hunt the Grand Imperarch to his last door. I know what you are.",
            "So rise. The galaxy has gone on without you long enough.",
            "Whatever is coming for us\u2026 it is coming for you first."
        };
        static readonly string[] NamelessSays =
        {
            "There you are.", "Two years, wanderer. I counted every one of them.", "You died in the dust, and something picked you up. It should have left you there.", "Look up. Every star beyond that glass is mine now.",
            "Carax was the first to burn. It will not be the last.", "The Grek hide behind glass and call it a sanctuary. Glass breaks.", "While you slept, your friends scattered like ash on the wind.",
            "You do not know my name. You will. Everyone does, at the end.", "Go on. Walk. Fight. Gather whoever is left. It changes nothing.", "Close your eyes, wanderer. I will be waiting there."
        };
        static readonly string[] MeetSays =
        {
            "So. The light I caught has opened its eyes.", "Do not thank me. I did not save you. I only refused to let you finish dying.", "You heard it, didn\u2019t you. The voice without a name. It has waited at the edge of your sleep for two years.",
            "Names are doors, wanderer. Speak his too soon, and he will walk through.", "Before your stars had names, there were two of us who watched the dark. One of us began to love it.",
            "The Grek built a faith around me, and I let them. A garden needs a gardener. It does not need the truth.", "The Catharsis is not the fire. It is only the smoke. Look for what is burning.",
            "Your friends are scattered, not lost. A scattered thing can be gathered.", "I told you that you would owe me a light. I have not yet decided what it will cost.", "Go. Find who is left. When you are ready, I will already know."
        };
        static readonly string[] GalaxySays =
        {
            "Before you go. Look.", "This is your galaxy, as the stars remember it. A hundred billion lights, and every one of them a story somebody is still telling.", "Here is Sol, where you were born. And here, a short jump away, Archiostal, where you slept.",
            "And here, at the heart, around the black sun your people call Sagittarius A*, is Catharsis space.", "Two years ago it was a ring of Grek worlds. Now every one of them answers to the Catharsis.",
            "While you slept, ships went in. Grek warships. Chompy raiders. Freighters whose captains were paid too well to ask why.", "None of them came back.",
            "No wreckage drifts out of the core. No distress calls. No bodies. Whatever goes in is simply\u2026 kept.", "The Grek sent their finest fleet last spring. I watched its lights go out one by one, like candles in a closing hand.",
            "You will want to go in after them. Of course you will. You were made that way.", "Then hear me first. The Catharsis wear a carapace, grown from something older than your sun.",
            "Your rifles will not touch it. Your rounds will break on that shell like rain on glass.", "I have watched brave soldiers empty every charge they carried into one of them, and leave it only curious.",
            "So you will not find them by force, and you will not find them by searching. The core is wide, and they do not wish to be found.", "But there is a man on Earth who knows where they are.",
            "His name is Josiah Williams II. He dreams of things no mortal should be able to know.", "Two years ago, while Terra Imperia held Earth, they came for his father. They killed him.",
            "Josiah has not truly woken since. He fell into a darkness of his own, deeper than your sleep, and far lonelier.", "Do not go to him as a soldier with questions. He has had enough of soldiers. Go to him as someone who has also lost two years.",
            "Earth is waiting, wanderer. Find Josiah Williams II. Bring him back into the light, and he will show you where the dark is hiding."
        };
        static readonly string[] GiftSays =
        {
            "One more thing. You will not reach Earth in that coffin of a pod.", "The Grek built a ship for me, long ago, when they still believed I would need to flee. I never did. She has waited beneath Archiostal ever since.",
            "They called her the Jewel of Archamus. Nothing the Grek have made flies faster, holds harder, or strikes with more fire.",
            "Her hyperdrive will carry you past the edge of any chart you own. Her hull has turned aside fleets. Her guns were made for the things your rifles cannot touch.",
            "She is yours, wanderer. Bring her back to me with a light in her, and we will call the debt half paid.", "And there is room aboard her for more than soldiers. Bring your animals, if you keep any. The garden would be glad of something living in it.",
            "Walk the streets of any city on Earth and you will find cats and dogs waiting for someone to take them in. Tame as many as you wish. They will walk her decks while you are away."
        };
        /// <summary>What the galaxy over his hand shows with each of those twenty.</summary>
        static readonly string[] Focus = { "gal", "gal", "home", "cath", "grow", "ships", "lost", "lost", "lost", "cath", "shell", "shell", "shell", "cath", "sol", "sol", "sol", "sol", "sol", "earth" };

        IEnumerable<(string, string)> Numbered(string[] lines, string name) { for (int i = 0; i < lines.Length; i++) yield return (lines[i], $"Archiostal/{name}_{i + 1}"); }

        /// <summary>Am-Grek knows what became of Croxian Mascar, if they killed him.</summary>
        IEnumerable<(string, string)> AmGreks()
        {
            var s = save.station;
            bool son = s.chosenBadly.Contains(Fate.Croxian), both = son && s.chosenWell.Contains(Fate.Orion);
            for (int i = 0; i < AmGrekSays.Length; i++)
                yield return i == 7 && son ? both ? ("I know what you did to the Mascars, wanderer. The son, and then the father. I know what you are.", "Archiostal/AmGrek_8_Both")
                    : ("I know what you did to Croxian Mascar, wanderer. So does his father. Orion Mascar has waited two years for you, on Earth.", "Archiostal/AmGrek_8_Son") : (AmGrekSays[i], $"Archiostal/AmGrek_{i + 1}");
        }

        // ------------------------------------------------------------ waking

        class Waking
        {
            public PrologueActor lord;
            public Transform bier;
            public List<PrologueActor> wardens = new List<PrologueActor>();
            /// <summary>Which line it is, from 1, and for how long it has been that one. 0 is the dark before the first, 11 what comes after the last.</summary>
            public int line;
            public float since, turned, came;
            public bool stands;
        }
        Waking waking;
        static Vector3 FromBier(float x, float y, float z) => Sanctum.Bier + new Vector3(x, y, z);
        static readonly Vector3[] WardenAt = { new Vector3(-3.2f, 0f, -1.6f), new Vector3(3.2f, 0f, -1.6f), new Vector3(-3.2f, 0f, 1.9f), new Vector3(3.2f, 0f, 1.9f) };

        PrologueActor Warden_(int i)
        {
            var look = Stranger.Made("archiostal.warden." + i, Species.Grek, false, words.Words, catalog, 0).look;
            look.plate = Items.Hex(0x2A3A24); look.edge = Items.Hex(0xB08A40);
            var a = PrologueActor.Cast("Warden", look, catalog, inside);
            a.pace = 0f; a.ground = Sanctum.Bier + WardenAt[i]; a.yaw = WardenAt[i].x < 0f ? 90f : -90f;
            a.Wield("weapon.spear.iron");
            return a;
        }

        /// <summary>Those round the bier, once they have woken: Am-Grek, and the wardens who say nothing.</summary>
        void Hierarchs(PrologueActor lord = null, List<PrologueActor> wardens = null)
        {
            Sanctum.Lay(inside);
            if (lord == null) { var look = Of_(Species.Grek, "AmGrek") ?? RaceLook("amgrek", Species.Grek, 0x2E5A3A, 0xD8A63A, 3); lord = PrologueActor.Cast("Am-Grek", look, catalog, inside); lord.pace = 0f; }
            if (Slain_("amgrek")) Destroy(lord.gameObject);
            else hosts.Add(new Host { id = "amgrek", name = "AM-GREK", actor = lord, at = FromBier(0f, 0f, -2.9f), turn = 0f, yaw = lord.yaw, says = AmGrekAgain });
            for (int i = 0; i < WardenAt.Length; i++) { var a = wardens != null && i < wardens.Count ? wardens[i] : Warden_(i); hosts.Add(new Host { id = "warden." + i, name = "WARDEN", actor = a, at = a.ground, turn = a.yaw, yaw = a.yaw, minds = false }); }
            // And by the lake the one who carried them here
            if (Slain_("archamus")) return;
            var god = PrologueActor.Cast("Archamus", Of_(Species.Grek, "Archamus") ?? RaceLook("archamus", Species.Grek, 0xE6DCC0, 0xFFD88A, 3), catalog, inside);
            god.pace = 0f; god.ground = Sanctum.Bench; god.yaw = 120f;
            hosts.Add(new Host { id = "archamus", name = "ARCHAMUS", actor = god, at = Sanctum.Bench, turn = 120f, yaw = 120f, says = Prime });
        }
        int graven;
        IEnumerable<(string, string)> AmGrekAgain()
        {
            if (ToArchamus && graven++ % 2 == 0) { yield return ("He is by the water, near the docks, where he always sits. He has asked for no one in two years. This morning he asked for you.", null); yield break; }
            yield return graven % 2 == 0 ? (AmGrekSays[6], "Archiostal/AmGrek_7") : (AmGrekSays[9], "Archiostal/AmGrek_10");
        }

        IEnumerator Wakes()
        {
            shade_ = black = 1f;
            ui.Black = 1f;
            // Until there is somebody to wake
            while (walker == null || inside == null || doing != Doing.Walks) yield return null;
            Attends(true);
            foreach (var h in hosts.ToList()) if (h.id is "amgrek" || h.id.StartsWith("warden.")) { Destroy(h.actor.gameObject); hosts.Remove(h); }
            Sanctum.Lay(inside);
            var w = waking = new Waking();
            w.lord = PrologueActor.Cast("Am-Grek", Of_(Species.Grek, "AmGrek") ?? RaceLook("amgrek", Species.Grek, 0x2E5A3A, 0xD8A63A, 3), catalog, inside);
            w.lord.pace = 0f;
            for (int i = 0; i < WardenAt.Length; i++) w.wardens.Add(Warden_(i));
            feet = Within(FromBier(1.5f, 0f, -0.6f), 0.3f);
            facing = orbit = Direction(Flat(FromBier(0f, 0f, -2.9f) - feet));
            walker.Wield(null);
            films_ = Films_waking;
            // The heart starts again, in the dark
            var heart = Sounds.Heart(); var gasp = Sounds.Gasp(false);
            float beat = 0f;
            bool gasped = false;
            for (float t = 0f; t < 5.6f && !skipped_; t += Time.deltaTime)
            {
                if (Skips_()) skipped_ = true;
                if ((beat += Time.deltaTime) > Mathf.Lerp(1.5f, 0.75f, t / 5.5f)) { beat = 0f; Sound(heart, 0.55f + 0.08f * t); }
                if (t > 4.6f && !gasped) { gasped = true; Sound(gasp, 0.9f); }
                yield return null;
            }
            w.line = 1; w.since = 0f;
            StartCoroutine(Shades(0f, 2.4f));
            AudioDirector.Instance?.Haunt(Resources.Load<AudioClip>("Nightmare/Laniakea"), 0.42f);
            for (float t = 0f; t < 4.6f && !skipped_; t += Time.deltaTime) { if (Skips_()) skipped_ = true; yield return null; }
            int n = 0;
            foreach (var (text, recording) in AmGreks())
            {
                if (skipped_) break;
                n++;
                if (n > 1) { w.line = n; w.since = 0f; }
                if (n == 9)
                {
                    // In the black they get to their feet
                    yield return Shades(1f, 0.35f);
                    w.stands = true;
                    yield return new WaitForSeconds(0.45f);
                    StartCoroutine(Shades(0f, 0.6f));
                }
                yield return Speaks_("AM-GREK", w.lord, text, recording);
                if (n == 4) { Sound(thud, 0.6f); yield return new WaitForSeconds(0.14f); Sound(thud, 0.6f, 0.94f); }
                for (float t = 0f; t < 0.5f && !skipped_; t += Time.deltaTime) yield return null;
            }
            folk.Hush();
            w.line = 11; w.since = 0f;
            w.stands = true;
            for (float t = 0f; t < 5.4f && !skipped_; t += Time.deltaTime) { if (Skips_()) skipped_ = true; if (t > 3.6f && shade_ == 0f) StartCoroutine(Shades(1f, 1.6f)); yield return null; }
            yield return Shades(1f, 0.3f);
            // And here they are
            films_ = null;
            waking = null;
            walker.supine = 0f;
            Armoury.Dress(walker, save.look, catalog, save.belongings);
            walker.pace = 0f;
            Hierarchs(w.lord, w.wardens);
            save.station.woken = true;
            Attends(false);
            facing = orbit = 0f;
            AudioDirector.Instance?.Unhaunt();
            Snapshot();
            yield return Shades(0f, 1.4f);
            shade_ = null;
            ui.Notice("ARCHIOSTAL", "THE LAST GARDEN", 5f, "2127 AD  \u00b7  over Malana. Archamus is by the lake, near the docks");
            StartCoroutine(Nameless(6.5f));
        }

        /// <summary>Wherever the pod came down, he has carried them here.</summary>
        void Lies()
        {
            space.system = Archiostal.Under;
            space.docked = true; space.port = ""; space.aboard = 0;
            space.ground = new Grounded();
            Through = null;
            // Whoever was with them is scattered over the galaxy
            foreach (var c in save.party) if (!save.station.parted.Exists(p => p.id == c.id)) save.station.parted.Add(c);
            save.party.Clear();
        }

        /// <summary>To that much dark, in so many seconds.</summary>
        IEnumerator Shades(float to, float seconds)
        {
            float from = shade_ ?? black;
            for (float t = 0f; t < seconds; t += Time.deltaTime) { shade_ = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / seconds)); yield return null; }
            shade_ = to;
        }

        /// <summary>One line in a scene of its own, with its recording. Esc is for all of them.</summary>
        IEnumerator Speaks_(string name, PrologueActor who, string text, string recording)
        {
            var clip = recording != null ? Resources.Load<AudioClip>(recording) : null;
            float length = clip != null ? clip.length : text.Length * 0.058f + 1.3f, rate = Mathf.Clamp(length * 0.82f / text.Length, 0.012f, 0.075f);
            if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
            if (who != null) who.Body.Speak(voice_, text, length);
            folk.Speak(name);
            heardFor = 0f;
            yield return null;
            // The first press shows all the words while the voice goes on, and the second goes on to the next line
            bool whole_ = false;
            for (float t = 0f; t < length + 0.4f; t += Time.deltaTime)
            {
                if (!attends) break;
                if (Skips_()) { skipped_ = true; break; }
                if (Onward_()) { if (whole_ || t >= text.Length * rate) break; whole_ = true; }
                folk.Type(text, whole_ ? text.Length : (int)(t / rate));
                heardFor = t;
                yield return null;
            }
            voice_.Stop();
            if (who != null) who.Body.Hush();
        }

        void Films_waking(float dt)
        {
            var w = waking;
            if (w == null) return;
            w.since += dt;
            float t = w.since;
            // He looks up through the glass; at his second line he turns, and comes to them
            if (w.line >= 2) { if (w.turned < 1f) w.turned = Mathf.Min(1f, w.turned + dt / 1.6f); else w.came = Mathf.Min(1f, w.came + dt / 6.4f); }
            if (w.line >= 4) w.turned = w.came = 1f;
            var lord = w.lord;
            float along = Mathf.SmoothStep(0f, 1f, w.came);
            lord.ground = FromBier(0f, 0f, Mathf.Lerp(-12f, -2.9f, along));
            lord.walk = w.came > 0.02f && w.came < 0.97f ? 0.62f : 0f; lord.pace = -1f; lord.stepsPerSecond = 1.25f;
            lord.yaw = w.stands ? Mathf.MoveTowardsAngle(lord.yaw, 33f, 90f * dt) : Mathf.Lerp(180f, 360f, Mathf.SmoothStep(0f, 1f, w.turned));
            float had = lord.walk;
            lord.pace = 0f; lord.walk = had;
            lord.headPitch = w.line < 2 ? -16f : w.stands ? 0f : 13f * along;
            lord.Pose(dt);
            foreach (var g in w.wardens) { g.headYaw = 0f; g.Pose(dt); }
            if (!w.stands)
            {
                walker.supine = 1f; walker.ground = FromBier(0f, 0.92f, 0.95f); walker.yaw = 0f; walker.headPitch = 0f;
                walker.Pose(0f);
            }
            else { walker.supine = 0f; walker.ground = feet; walker.yaw = Direction(Flat(lord.ground - feet)); walker.headPitch = 0f; walker.Pose(0f); }
            // Nobody sees their own head with their own eyes
            bool eyes = w.line <= 1 && t < 5.4f;
            if (walker.Body.gameObject.activeSelf == eyes) walker.Body.gameObject.SetActive(!eyes);

            Vector3 face = lord.Head.position + new Vector3(0f, 0.04f, 0f), me_ = w.stands ? walker.Head.position : FromBier(0f, 1.05f, -0.75f);
            (Vector3 a, Vector3 b, float long_, Vector3 to, float wide) = w.line switch
            {
                <= 1 when eyes => (FromBier(0f, 1.16f, -0.8f), FromBier(0f, 1.2f, -0.86f), 6f, FromBier(Mathf.Sin(t * 0.4f) * 0.8f, 30f, -9f), 56f),
                <= 1 => (FromBier(6.9f, 2.5f, 5.2f), FromBier(6.0f, 2.2f, 4.0f), 7f, FromBier(-0.6f, 1.1f, -4.6f), 46f),
                2 => (FromBier(1.9f, 1.75f, 2.4f), FromBier(1.6f, 1.6f, 1.9f), 8f, FromBier(0f, 1.35f, -7f), 46f),
                3 => (FromBier(0.95f, 1.28f, -0.35f), FromBier(0.7f, 1.3f, -0.8f), 8f, face, 44f),
                4 => (FromBier(1.8f, 0.72f, -0.5f), FromBier(1.6f, 0.8f, -0.7f), 7f, face - new Vector3(0f, 0.1f, 0f), 42f),
                5 => (FromBier(6.2f, 2.6f, -0.6f), FromBier(5.2f, 2.3f, -0.8f), 9f, FromBier(0f, 1.2f, -1.7f), 46f),
                6 => (FromBier(-1.7f, 1.95f, -0.9f), FromBier(-1.35f, 1.95f, -1.15f), 11f, face, 38f),
                7 => (FromBier(-1.6f, 3.2f, -5.4f), FromBier(-1.3f, 3.0f, -4.9f), 8f, me_, 46f),
                8 => (FromBier(1.15f, 1.7f, -1.0f), FromBier(0.95f, 1.75f, -1.25f), 10f, face, 34f),
                9 => (FromBier(3.9f, 2.1f, 0.2f), FromBier(3.6f, 2.05f, -0.1f), 6f, Vector3.Lerp(face, me_, 0.45f), 46f),
                10 => (FromBier(1.55f, 1.7f, -1.35f), FromBier(1.35f, 1.75f, -1.5f), 6f, face, 34f),
                _ => (FromBier(3.6f, 1.7f, 3.4f), FromBier(3.0f, 21f, 9f), 6f, FromBier(0f, Mathf.Lerp(1.4f, 44f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.8f) / 4f))), -14f), 52f)
            };
            float k = Mathf.Clamp01(t / long_);
            if (w.line >= 11) k *= k;
            var from = Vector3.Lerp(a, b, Mathf.SmoothStep(0f, 1f, k)) + new Vector3(Mathf.Sin(Time.time * 1.3f), Mathf.Sin(Time.time * 1.9f + 1f), 0f) * 0.012f;
            view.transform.SetPositionAndRotation(from, Quaternion.LookRotation(to - from, eyes ? Vector3.back : Vector3.up));
            view.fieldOfView = wide;
        }

        // ------------------------------------------------------------ the red, and the voice

        bool heardIt;
        /// <summary>While they walk, and only while nobody else is speaking to them. The save keeps how far he has come.</summary>
        IEnumerator Nameless(float after)
        {
            if (heardIt || !Awake4 || save.station.nameless > NamelessSays.Length) yield break;
            heardIt = true;
            bool Calm() => !attends && talkingTo == null && !bout.On && !pause.Open && !ui.SheetOpen && !ui.MapOpen && !ui.PlanOpen && race == null && !dozes && black < 0.3f && doing is Doing.Walks or Doing.Ashore or Doing.Flies;
            IEnumerator Till(float seconds) { for (float t = 0f; t < seconds; t += Calm() ? Time.deltaTime : 0f) yield return null; }
            yield return Till(after);
            if (leaving) yield break;
            if (save.station.nameless == 0)
            {
                // Everything that is written bleeds red
                var root = GetComponent<UIDocument>().rootVisualElement;
                var flash = new VisualElement { pickingMode = PickingMode.Ignore };
                flash.style.position = Position.Absolute; flash.style.left = flash.style.top = flash.style.right = flash.style.bottom = 0f;
                root.Add(flash);
                Sound(thud, 1f, 0.45f);
                shake = 0.6f; jolted = Mathf.Max(jolted, 0.6f);
                Era.Held = false;
                Era.Dress(root, save);
                save.station.nameless = 1;
                ui.Notice("????", "SOMETHING HAS FOUND YOU", 4.2f);
                bool second = false;
                for (float t = 0f; t < 2.6f; t += Time.deltaTime)
                {
                    if (t > 0.42f && !second) { second = true; Sound(thud, 0.9f, 0.4f); }
                    flash.style.backgroundColor = new Color(0.55f, 0f, 0f, 0.75f * Mathf.Pow(1f - t / 2.6f, 1.6f));
                    yield return null;
                }
                flash.RemoveFromHierarchy();
                Snapshot();
                yield return Till(2.2f);
            }
            if (whisper == null) { whisper = gameObject.AddComponent<AudioSource>(); whisper.playOnAwake = false; }
            for (int i = save.station.nameless - 1; i < NamelessSays.Length; i++)
            {
                yield return Till(0.2f);
                if (leaving) yield break;
                var clip = Resources.Load<AudioClip>($"Archiostal/Nameless_{i + 1}");
                float length = clip != null ? clip.length : 1.6f + NamelessSays[i].Length * 0.06f;
                if (clip != null) { whisper.clip = clip; whisper.volume = GameSettings.Master; whisper.Play(); }
                ui.Speak("????", NamelessSays[i], length + 0.5f);
                for (float t = 0f; t < length + 0.5f; t += Time.deltaTime) yield return null;
                save.station.nameless = i + 2;
                yield return Till(i == NamelessSays.Length - 1 ? 0f : Random.Range(2.4f, 4.6f));
            }
            Snapshot();
        }
        AudioSource whisper;

        // ------------------------------------------------------------ Archamus

        IEnumerable<(string, string)> Prime()
        {
            var s = save.station;
            if (!s.archMet) return Numbered(MeetSays, "Meet");
            if (!s.archShown) return Shows_();
            if (!s.jewelGiven) return Numbered(GiftSays, "Gift");
            return new[] { (GalaxySays[19], "Archiostal/Galaxy_20") };
        }
        static readonly Dictionary<Species, (string system, string says)> Homes_ = new Dictionary<Species, (string, string)>
        {
            [Species.Human] = ("sol", null), [Species.Erisian] = ("sol", "Here is Eris, at the frozen edge of Sol, where you were born. And here, a short jump away, Archiostal, where you slept."),
            [Species.Chompy] = ("steca", "Here is Aridaxx, where you were born, the heart of the Chompy Empire. And here, a long way from it, Archiostal, where you slept."),
            [Species.Grek] = ("malana", "Here is Malana, where you were born. And here, circling above it, Archiostal, where you slept. You never truly left home."),
            [Species.Oilkoumene] = ("tamez", "Here is Tamez Prime, where you were born. And here, a long way from it, Archiostal, where you slept."),
            [Species.Taredesiban] = ("g471", "Here is Timpur Prime, out at the far edge of the galaxy, where you were born. And here, a long way from it, Archiostal, where you slept."),
            // These four are not in the browser game
            [Species.Hamadalian] = ("sol", "Here is Mars, in the light of Sol, where you were born. It still had seas when your people came to it. And here, a short jump away, Archiostal, where you slept."),
            [Species.Grob] = ("steca", "Here is Steca, where you were born, and where your people were broken. And here, a long way from it, Archiostal, where you slept."),
            [Species.Conqrix] = ("steca", "Here is Steca, where you were born, with its blue plains and its red rivers. It was yours before it was anybody\u2019s empire. And here, a long way from it, Archiostal, where you slept."),
            // Their world is on no chart
            [Species.Minotaurus] = (null, "Mintropolis, where you were born, is on no chart, not even mine. But here is Sol, which took you in. And here, a short jump away, Archiostal, where you slept.")
        };
        IEnumerable<(string, string)> Shows_()
        {
            for (int i = 0; i < GalaxySays.Length; i++)
            {
                if (i != 2) { yield return (GalaxySays[i], $"Archiostal/Galaxy_{i + 1}"); continue; }
                // He names the world they come from
                var kind = save.look.species;
                if (!Homes_.TryGetValue(kind, out var home)) yield return ("Here, among all of these, is Archiostal, where you slept.", null);
                else yield return home.says == null ? (GalaxySays[2], "Archiostal/Galaxy_3") : (home.says, "Archiostal/Galaxy_3_" + kind);
            }
        }

        /// <summary>He talks, he shows them the galaxy, and he gives them his ship: three times something is over, and each time it is kept.</summary>
        IEnumerator Audience_(Host h)
        {
            var s = save.station;
            if (!s.archMet)
            {
                yield return Hears(h);
                s.archMet = true;
                Teach(150f);
                Snapshot();
            }
            if (!s.archShown)
            {
                h.actor.raise = 0f;
                holo = Hologram.Begin(inside, save.look.species is var kind && Homes_.TryGetValue(kind, out var home) ? home.system : null);
                Sound(warp, 0.3f, 1.6f);
                yield return Hears(h);
                holo.Ends(); holo = null;
                h.actor.raise = 0f;
                s.archShown = true;
                Snapshot();
            }
            if (!s.jewelGiven)
            {
                yield return Hears(h);
                s.jewelGiven = true;
                hangar.Loses(Decks.Pod, Decks.Jewel);
                space.cells += 100;
                Park();
                Sound(ping, 0.6f, 0.8f); Sound(warp, 0.4f, 1.2f);
                ui.Notice("ARCHAMUS\u2019 GIFT", "THE JEWEL OF ARCHAMUS", 5f, "She stands where the pod stood. The fastest and hardest ship in the galaxy");
                folk.Gain("+100 warp cells, in the Jewel\u2019s hold", true);
                Snapshot();
                for (float t = 0f; t < 6.5f; t += Time.deltaTime) yield return null;
                if (!attends) ui.Notice("NEW OBJECTIVE", "FIND JOSIAH WILLIAMS II", 5f, "In New London, on Earth");
                yield break;
            }
            yield return Hears(h);
        }

        Hologram holo;

        /// <summary>The camera while the galaxy turns over his hand.</summary>
        void Films_galaxy(Host h, Vector3 face, Vector3 me_, Vector3 dir, Vector3 side)
        {
            float t = heardFor;
            bool tall = h.actor.Body.Height > 2.6f;
            var hub = h.at + dir * (tall ? 2.0f : 1.5f) + new Vector3(0f, tall ? 1.78f : 1.62f, 0f);
            h.actor.raise = Mathf.MoveTowards(h.actor.raise, 1f, Time.deltaTime * 1.4f);
            holo.At(hub, Focus[Mathf.Clamp(heardFrom, 0, Focus.Length - 1)], Time.deltaTime);
            var (from, to, wide) = (heardFrom % 4) switch
            {
                0 => (hub + dir * 2.3f + side * (0.5f - 0.03f * t) + new Vector3(0f, 0.75f, 0f), hub + new Vector3(0f, 0.05f, 0f), 46f),
                1 => (hub + side * 2.7f + dir * (0.2f + 0.04f * t) + new Vector3(0f, 0.95f, 0f), hub, 44f),
                2 => (hub + dir * 1.2f - side * 1.5f + new Vector3(0f, 0.5f - 0.01f * t, 0f), Vector3.Lerp(hub, face, 0.6f), 44f),
                _ => (hub + dir * 0.6f - side * 0.3f + new Vector3(0f, 2.3f - 0.04f * t, 0f), hub, 48f)
            };
            view.transform.SetPositionAndRotation(from, Quaternion.LookRotation(to - from));
            view.fieldOfView = wide;
            walker.Body.gameObject.SetActive(heardFrom % 4 != 0);
        }

        /// <summary>The way to him, while he waits.</summary>
        void AwakeMarks()
        {
            if (!ToArchamus || hosts.Find(h => h.id == "archamus") is not Host god) return;
            float far = Flat(god.at - feet).magnitude;
            if (far > 6f) ui.Mark(view, god.Face + new Vector3(0f, 0.8f, 0f), "ARCHAMUS", Metres(far), Gold);
        }
    }

    /// <summary>The Milky Way as it is now, small enough for a hand: every star of the map, the worlds of the Catharsis in red, and what went in and did not come back.</summary>
    public class Hologram
    {
        const float Wide = 0.92f;
        Transform root, disc, red, ships;
        readonly List<(Transform t, float way, float off)> fleet = new List<(Transform, float, float)>();
        readonly Dictionary<string, Transform> marks = new Dictionary<string, Transform>();
        Vector2 middle;
        float zoom = 0.05f, turned, clock, since, redness;
        string focus = "";
        Vector2 sol, home;

        public static Hologram Begin(Transform parent, string from)
        {
            var h = new Hologram { root = new GameObject("The galaxy").transform };
            h.root.SetParent(parent, false);
            h.disc = new GameObject("Disc").transform;
            h.disc.SetParent(h.root, false);
            Transform Part(string name, Transform under, Pen pen) { var o = new GameObject(name).transform; o.SetParent(under, false); Shown.Under(o, pen, name, false); return o; }
            Color blue = new Color(0.30f, 0.66f, 0.92f), faint = new Color(0.08f, 0.24f, 0.38f), gold = new Color(1f, 0.82f, 0.45f), blood = new Color(0.72f, 0f, 0.03f);
            Pen stars = new Pen().Seed(5), lost = new Pen().Seed(6);
            // Dust along the arms
            for (int i = 0; i < 1500; i++)
            {
                float r = Mathf.Sqrt(stars.Next(0.004f, 1f)), a = r * 5.2f + (i % 4) * 1.5708f + (stars.Next() - 0.5f) * (0.5f + 0.5f * (1f - r)), s = stars.Next(0.004f, 0.009f);
                stars.Shine(faint).Box(Mathf.Cos(a) * r * Wide, (stars.Next() - 0.5f) * 0.07f * (1.2f - r), Mathf.Sin(a) * r * Wide, s, s, s);
            }
            foreach (var s in Galaxy.Systems)
            {
                bool theirs = s.Native(4).StartsWith("The Catharsis");
                var at = new Vector3(s.x * Wide, (stars.Next() - 0.5f) * 0.05f, s.y * Wide);
                stars.Shine(blue).Dome(at, Vector3.one * 0.0065f, -1f, 1f, 5, 3);
                if (theirs) lost.Shine(blood).Dome(at, Vector3.one * 0.014f, -1f, 1f, 7, 4);
            }
            stars.Shine(new Color(0.75f, 0.9f, 1f)).Dome(Vector3.zero, new Vector3(0.05f, 0.03f, 0.05f), -1f, 1f, 14, 7);
            Part("Stars", h.disc, stars);
            // How far their hand reaches
            for (int i = 0; i < 64; i++) { float a = i / 64f * 6.2832f, b = (i + 0.6f) / 64f * 6.2832f, r = 0.27f * Wide; lost.Shine(blood).Tube(new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), new Vector3(Mathf.Cos(b) * r, 0f, Mathf.Sin(b) * r), 0.003f, 0.003f, 4, false); }
            h.red = Part("Catharsis", h.disc, lost);
            Transform Mark(string system, Color colour)
            {
                var s = Galaxy.Get(system);
                var p = new Pen();
                p.Shine(colour).Dome(Vector3.zero, Vector3.one * 0.016f, -1f, 1f, 10, 6).Tube(Vector3.zero, new Vector3(0f, 0.16f, 0f), 0.0025f, 0.0025f, 4, false).Ring(new Vector3(0f, 0.17f, 0f), 0.014f, 0.019f, 0.003f, 16);
                var o = Part(system, h.disc, p);
                o.localPosition = new Vector3(s.x * Wide, 0f, s.y * Wide);
                return h.marks[system] = o;
            }
            Mark("sol", gold); Mark("malana", new Color(0.55f, 1f, 0.75f));
            h.sol = Galaxy.Get("sol").At; h.home = h.sol;
            if (from != null && Galaxy.Get(from) is StarSystem f) { h.home = f.At; if (!h.marks.ContainsKey(from)) Mark(from, gold); }
            h.ships = new GameObject("Ships").transform;
            h.ships.SetParent(h.disc, false);
            for (int i = 0; i < 16; i++) { var p = new Pen(); p.Shine(i % 3 == 0 ? new Color(0.7f, 0.5f, 1f) : i % 3 == 1 ? new Color(0.6f, 1f, 0.6f) : gold).Box(0f, 0f, 0f, 0.008f, 0.006f, 0.02f); h.fleet.Add((Part("Ship", h.ships, p), i * 2.39996f, i * 0.31f)); }
            h.Update();
            return h;
        }

        public void At(Vector3 hub, string on, float dt)
        {
            if (on != focus) { focus = on; since = 0f; }
            since += dt; clock += dt; turned += dt * 3.4f;
            Vector2 to = focus is "sol" or "earth" ? sol : focus == "home" ? (home + Galaxy.Get("malana").At) * 0.5f : Vector2.zero;
            float near = focus switch { "sol" => 1.9f, "earth" => 2.3f, "cath" => 1.7f, "grow" => 1.55f, "ships" => 1.15f, "lost" => 1.35f, "shell" => 2.2f, "home" => 1.15f, _ => 1f };
            float k = 1f - Mathf.Exp(-dt * 1.9f);
            middle = Vector2.Lerp(middle, to, k); zoom = Mathf.Lerp(zoom, near, k);
            redness = Mathf.MoveTowards(redness, focus is "gal" or "home" ? 0f : 1f, dt * 0.7f);
            root.localPosition = hub;
            Update();
        }
        void Update()
        {
            root.localRotation = Quaternion.Euler(0f, turned, 0f);
            disc.localScale = Vector3.one * zoom;
            disc.localPosition = new Vector3(-middle.x, 0f, -middle.y) * (Wide * zoom);
            float beat = focus == "grow" ? 0.55f + 0.45f * Mathf.Clamp01(since / 4f) : 1f + 0.03f * Mathf.Sin(clock * 3f);
            red.gameObject.SetActive(redness > 0.02f);
            red.localScale = Vector3.one * Mathf.Max(0.02f, redness * beat);
            // They go in from the rim, and are not seen again
            bool out_ = focus is "ships" or "lost";
            ships.gameObject.SetActive(out_);
            if (out_)
                foreach (var (t, way, off) in fleet)
                {
                    float u = Mathf.Repeat(clock * 0.12f + off, 1f), r = Mathf.Lerp(0.95f, 0.16f, u) * Wide, a = way + u * 1.1f;
                    t.localPosition = new Vector3(Mathf.Cos(a) * r, 0.02f, Mathf.Sin(a) * r);
                    t.localRotation = Quaternion.LookRotation(new Vector3(-Mathf.Cos(a), 0f, -Mathf.Sin(a)));
                    t.localScale = Vector3.one * (u > 0.82f ? Mathf.Max(0f, (1f - u) / 0.18f) : 1f);
                }
            foreach (var m in marks) { bool on = m.Key == "sol" ? focus is "home" or "sol" or "earth" : focus == "home"; m.Value.gameObject.SetActive(on); if (on) m.Value.localScale = Vector3.one * (1f + 0.12f * Mathf.Sin(clock * 4f)); }
        }
        public void Ends() { if (root != null) UnityEngine.Object.Destroy(root.gameObject); }
    }
}
