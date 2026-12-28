using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// How far a wanderer has come with Orion Mascar, if they killed his son. He waits at his house outside Ad-Nostra and fights them there on foot
    /// and then in the Mascar Frame. Beaten twice he goes to orbit, and from then on takes one system after another, though never the one they are in.
    /// The numbers are the browser game's. Kept in the save.
    /// </summary>
    [Serializable]
    public class Vengeance
    {
        /// <summary>1 on foot, 2 in the Mascar Frame, 3 in space.</summary>
        public int phase = 1;
        /// <summary>They have been told that he is waiting; he is dead.</summary>
        public bool told, dead;
        /// <summary>How often he has brought them down outside Ad-Nostra. The town counts along (Combat/Defenders.cs).</summary>
        public int falls;
        /// <summary>In space: the system he is in, and nothing once there is none left to take.</summary>
        public string system = "";
        public List<string> fallen = new List<string>();
        /// <summary>Seconds until that one falls, and what is left of him; below zero if nobody has hit him there.</summary>
        public float next = Each, hull = -1f;

        /// <summary>Seconds he takes for a system.</summary>
        public const float Each = 75f;

        public bool InSpace => phase >= 3 && !dead;

        /// <summary>He has been beaten in the Frame. From this moment on he is in orbit, whatever becomes of the scene.</summary>
        public void Lifts()
        {
            phase = 3;
            system = "sol";
            fallen.Clear();
            next = Each;
            hull = -1f;
        }

        /// <summary>He goes on with it while they play. Nothing happens to the system they are in themselves.</summary>
        /// <returns>The system that has just fallen, or null.</returns>
        public StarSystem Conquers(float dt, string here)
        {
            if (!InSpace || system.Length == 0 || system == here || (next -= dt) > 0f) return null;
            var taken = Galaxy.Get(system);
            if (!fallen.Contains(system)) fallen.Add(system);
            StarSystem best = null;
            float least = float.PositiveInfinity;
            foreach (var s in Galaxy.Systems)
            {
                if (fallen.Contains(s.id)) continue;
                float far = (s.At - taken.At).sqrMagnitude;
                if (far < least) { least = far; best = s; }
            }
            system = best?.id ?? "";
            next = Each;
            hull = -1f;
            return taken;
        }

        /// <summary>"3 of 420 systems fallen".</summary>
        public string Tally => $"{fallen.Count} of {Galaxy.Systems.Length} systems fallen";
    }

    /// <summary>What Orion Mascar says while he fights them, word for word as in the browser game, with the recordings that were made for it.</summary>
    public class Taunts
    {
        public const string Him = "ORION MASCAR";
        /// <summary>His levels in the three phases, once the two years are over.</summary>
        public static readonly int[] Level = { 0, 40, 45, 60 };
        static readonly int[] Above = { 0, 2, 5, 8 };
        /// <summary>His level for this wanderer. In Chapter III he is a step above them in each phase, though never beyond what he is later.</summary>
        public static int LevelFor(ExpeditionSave save, int phase) => Era.Skipped(save) ? Level[phase] : Math.Min(Level[phase], Math.Max(10, save.growth.Level + Above[phase]));

        public static readonly string[][] Lines =
        {
            Array.Empty<string>(),
            new[]
            {
                "HA! HAHAHA! Look at you, fighting for another tomorrow! MY BOY DOESN\u2019T GET A TOMORROW! WHY SHOULD YOU?!",
                "Run, little hero! LEFT! RIGHT! AGAIN! Ha! Look at those legs go! KEEP DODGING! I CAN DO THIS ALL DAY!",
                "Croxian? ... No. No, that isn\u2019t him. STOP LOOKING AT ME WITH HIS EYES! STOP IT!",
                "Mercy? MERCY?! I buried that word with my son! HAHAHA! ASK ME SOMETHING FUNNIER!",
                "Call your crew! CALL EVERY SHIP YOU HAVE! Tell them Orion Mascar wants an audience! THEY CAN WATCH YOU FAIL!",
                "That hurt! That actually HURT! HA! AGAIN! Give me another reason! I WANT TO BE ANGRIER!",
                "Listen to that gunfire! Almost sounds like applause, doesn\u2019t it? LOUDER! YOU HAVEN\u2019T SEEN THE ENDING!",
                "HOLD STILL! No\u2014KEEP RUNNING! HAHAHA! I haven\u2019t decided which part I enjoy more!",
                "A thousand worlds won\u2019t bring him back. I KNOW THAT! I KNOW! ... I\u2019LL TAKE THEM ANYWAY!",
                "I was your FRIEND! I trusted you with my life! And now\u2014ha\u2014now I can\u2019t even say your name WITHOUT LAUGHING!"
            },
            new[]
            {
                "HA! You thought that was ME giving up? That was me getting into the DRIVER\u2019S SEAT!",
                "Look at these hands! I could pick up your little ship and SHAKE THE HERO OUT OF IT!",
                "Croxian would have loved this machine. ... DON\u2019T YOU DARE SAY HIS NAME!",
                "UP HERE! HAHAHA! You keep the dirt! I\u2019LL TAKE THE WHOLE SKY!",
                "Warning lights? WARNING LIGHTS?! Stop blinking and GIVE ME MORE POWER!",
                "You broke my armour. Congratulations! I BROUGHT A BUILDING TO WEAR!",
                "Hear that engine? That\u2019s the sound of me having a WONDERFUL IDEA!",
                "Left claw! Right claw! Oh, I can never choose! LET\u2019S USE BOTH!",
                "I can see you down there! Such a little thing to have RUINED MY ENTIRE LIFE!",
                "No, no, NO! Don\u2019t fall over yet! I HAVEN\u2019T FINISHED SHOWING YOU WHAT IT DOES!",
                "They told me this frame needed two pilots. HA! I\u2019M ANGRY ENOUGH FOR BOTH!",
                "Landing gear? I don\u2019t need landing gear! I HAVE YOUR PRECIOUS GROUND TO BREAK!",
                "Every dent has your name on it! I\u2019m going to need a BIGGER MACHINE!",
                "Croxian, watch this! ... Watch\u2014 ... WHY ARE YOU STILL STANDING?!",
                "If this frame comes apart, I\u2019ll crawl out of it! IF I CAN STILL MOVE, I CAN STILL FIND YOU!"
            },
            new[]
            {
                "What is it you want from me? MY SON IS DEAD! MY BODY IS BROKEN! WHY ARE YOU STILL HERE?!",
                "LOOK AT ME! You couldn\u2019t leave one grieving man alone! NOW YOU GET TO FIGHT HIM IN THE SKY!",
                "Sol wasn\u2019t big enough to bury this! HAHAHA! LET\u2019S SEE HOW MUCH THE REST OF THE GALAXY CAN HOLD!",
                "Keep your borders! Draw them again! I\u2019LL BE THROUGH THEM BEFORE THE INK IS DRY!",
                "They called this chassis unsalvageable! HA! SO AM I! AND YET HERE WE BOTH ARE!",
                "Croxian, look! Every world below us! I could give you\u2014 ... WHY ARE YOU MAKING ME DO THIS?!",
                "You brought a spaceship to kill one man?! HAHAHA! I\u2019M FLATTERED!",
                "Tell your governors to look up! Tell your admirals to count their ships! TELL THEM I\u2019M COMING!",
                "KEEP FIRING! I CAN STILL HEAR YOU! I CAN STILL SEE YOU! YOU HAVEN\u2019T TAKEN ENOUGH FROM ME YET!",
                "I\u2019ll drag this wreck through every star you hide behind! THERE IS NO FAR ENOUGH!",
                "Croxian? CROXIAN! Answer me! I KNOW THE RADIO WORKS! I TORE OUT EVERYTHING ELSE!",
                "Stop looking at me like that! I AM PERFECTLY CALM! THESE ARE CALM HANDS ON THE TRIGGERS!",
                "I saved your seat, son. Nobody sits there. NOBODY! I WILL TEAR OUT EVERY SEAT IN THIS GALAXY!",
                "HA! Another alarm! Turn it off! TURN THEM ALL OFF! I WANT TO HEAR MYSELF THINK!",
                "You call this madness? I CALL IT FINALLY LISTENING TO THE ONLY VOICE THAT MATTERS! MINE!",
                "I counted the stars for him once. Now I count the worlds that will scream your name!",
                "No, no, no! You do not get to leave! I HAVEN\u2019T FINISHED EXPLAINING WHAT YOU TOOK!",
                "The cockpit is empty? THEN WHO KEEPS TELLING ME TO GO FASTER?!",
                "I can still fix this! More power, more steel, one more world! SOMETHING HAS TO BE ENOUGH!",
                "Don\u2019t say his name! SAY HIS NAME! WHY WON\u2019T ANY OF YOU SAY HIS NAME?!",
                "Look at those little lights below us. They still have tomorrow. HOW DARE THEY!",
                "I heard you laughing through the hull! Don\u2019t deny it! EVEN THE STARS ARE LAUGHING!",
                "I AM NOT RUNNING OUT OF PLACES TO HIDE! I AM RUNNING OUT OF PLACES TO PUT MY RAGE!",
                "Croxian would have loved this view. He would have\u2014 SHUT UP! SHUT UP AND KEEP THE ENGINES BURNING!",
                "Every warning on this dashboard is red. GOOD! AT LAST, SOMETHING AGREES WITH ME!",
                "You want the man I used to be? GO AND DIG HIM OUT OF THAT GRAVE YOU MADE!",
                "Let the reactor split! Let the bolts come loose! I ONLY NEED THIS WRECK TO HOLD TOGETHER LONGER THAN YOU!",
                "I rehearsed what I would say when I found you. HAHAHA! I FORGOT EVERY WORD EXCEPT YOUR NAME!",
                "There is no throne waiting for me! No parade! JUST YOU, ME, AND ALL THIS ROOM TO BREAK!",
                "WHY DOES IT STILL HURT?! I MADE MYSELF BIGGER THAN WORLDS! WHY IS THERE STILL ROOM FOR IT TO HURT?!"
            }
        };
        public static readonly string Last = "Croxian...? I can\u2019t hear the engines anymore. ... Is it quiet where you are?";
        static readonly string[] Files = { "", "First_", "Second_", "Third_" };

        public static AudioClip Voice(int phase, int line) => Resources.Load<AudioClip>("Mascar/" + Files[phase] + (line + 1));
        public static AudioClip LastVoice => Resources.Load<AudioClip>("Mascar/Last");
        /// <summary>His song on the Earth, and the one in orbit.</summary>
        public static AudioClip Song => Resources.Load<AudioClip>("Nightmare/VengefulMascar");
        public static AudioClip SongInOrbit => Resources.Load<AudioClip>("Mascar/HaveIHeardThisBefore");
        /// <summary>What he shouts to the galaxy when a system has fallen.</summary>
        static readonly int[] Broadcasts = { 2, 3, 7, 9, 15, 20 };

        /// <summary>Somebody says this now: the words, the recording or null, and how long it takes.</summary>
        public Action<string, AudioClip, float> Says;

        readonly List<int>[] left = new List<int>[4];
        float until, next;
        bool Talks => Time.time < until;

        /// <summary>What he has not said yet, in its order; and once he has said it all, anything, in any order.</summary>
        List<int> Queue(int phase)
        {
            var q = left[phase];
            if (q != null && q.Count > 0) return q;
            bool first = q == null;
            q = left[phase] = new List<int>();
            for (int i = 0; i < Lines[phase].Length; i++) q.Insert(first ? i : Random.Range(0, i + 1), i);
            return q;
        }

        /// <summary>A line for this moment: not while he is still talking, and only one he has not said yet.</summary>
        /// <param name="force">Whatever he is saying, and however often he has said it.</param>
        public bool Cue(int phase, int line, bool force = false)
        {
            if (!force && (Talks || !Queue(phase).Contains(line))) return false;
            Speak(Lines[phase][line], Voice(phase, line));
            Queue(phase).Remove(line);
            return true;
        }

        public void Dies() => Speak(Last, LastVoice);

        public void Broadcast()
        {
            foreach (int line in Broadcasts) if (Queue(3).Contains(line)) { Cue(3, line); return; }
        }

        /// <summary>Every frame of a fight: six to ten seconds after one line comes the next.</summary>
        public void Tick(int phase)
        {
            if (!Talks && Time.time >= next) Cue(phase, Queue(phase)[0]);
        }

        /// <summary>He says nothing of his own accord for so long.</summary>
        public void Waits(float seconds) => next = Mathf.Max(next, Time.time + seconds);
        public void Stops() { until = 0f; Waits(3f); }

        void Speak(string text, AudioClip voice)
        {
            float length = voice != null ? voice.length + 0.3f : Mathf.Clamp(0.9f + text.Length * 0.05f, 2.6f, 6f);
            until = Time.time + length;
            next = until + Random.Range(6f, 10f);
            Says?.Invoke(text, voice, length);
        }
    }
}
