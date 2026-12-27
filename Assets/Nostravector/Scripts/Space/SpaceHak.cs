using System;
using System.Collections;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The way from Charon to the Emperor in Chapter III: Hawthorne has James Brown taken out of the sea, the wanderer goes down to him in Antarctica
    /// (SpaceJames.cs), tells Charon and Kizna of it, and is called to Karribassa by Hak Chompjak V.
    /// </summary>
    public partial class SpaceDirector
    {
        static readonly Color Royal = new Color(0.56f, 0.92f, 0.62f);

        bool ToFilm => real && save.station.charonMet && !save.station.jamesRisen && Application.CanStreamedLevelBeLoaded(NightmareDirector.Here) && NightmareFile.Named(NightmareDirector.Rise) != null;
        bool ToJames => save.station.jamesRisen && !save.station.jamesBeaten;
        bool ToReturn => save.station.jamesBeaten && !save.station.charonBack;
        bool ToCall => save.station.charonBack && !save.station.hakCalled;
        bool ToHak => save.station.hakCalled && !save.station.hakMet;
        /// <summary>The Emperor has been met, and Hawthorne's flagship lies over Mercury (SpaceCygnus.cs).</summary>
        bool ToCygnus => save.station.hakMet && !save.station.cygnusTaken;
        /// <summary>They are at Charon's side of the story, before James or after him.</summary>
        bool ToMoon => ToCharon || ToReturn || ToRobots;
        Heavens.Body Janira => heavens.system.id == "janira" ? heavens.bodies.Find(b => b.world.id == Karribassa.World) : null;

        /// <summary>What to do next, once Charon and Kizna have been met. Null for nothing.</summary>
        string Onwards
        {
            get
            {
                if (ToJames) return InSol("earth") == null ? "Go back to Sol: James Brown is waiting in Antarctica" : "Fly to the Earth, and set down at the research station";
                if (ToReturn) return Moon == null ? "Go back to Sol, and tell Charon and Kizna" : on == Moon ? "Talk to Charon and Kizna, beside your ship" : "Go back to Charon, and tell them what happened";
                if (ToHak) return Janira == null ? "Jump to Janira Proxima: Hak Chompjak is waiting" : on != null && on == Janira ? CityNear < 260f ? "Meet Hak Chompjak on the bridge" : "Fly to Karribassa" : "Land in Karribassa, on Janira Prime";
                if (Besieged is string next_) return next_;
                if (ToCygnus) return InSol(Cygnus.World) == null ? "Go back to Sol: the Cygnus Terra Imperius lies over Mercury" : "Fly to Mercury, and board the Cygnus Terra Imperius";
                return null;
            }
        }

        /// <summary>Nothing else is going on, and the news can be told.</summary>
        IEnumerator Quiet_(float wait)
        {
            for (float t = 0f; t < wait; t += Time.deltaTime) yield return null;
            while (!(doing is Doing.Flies or Doing.Walks or Doing.Ashore) || bout.On || attends || talkingTo != null || ui.SheetOpen || ui.MapOpen || pause.Open || Pocketed || foes.Count > 0 || cave != null || voice_ != null && voice_.isPlaying) yield return null;
        }

        /// <summary>James Brown is beaten, and Terra Imperia's war of vassalisation has worked on Eris.</summary>
        bool ToCoup => save.station.jamesBeaten && !save.station.erisFallen;

        /// <summary>
        /// A while after they have spoken to the robots it is told what Hawthorne does in the meantime, and after James Brown what Alexia
        /// Erisconos does. Afterwards they are where they were.
        /// </summary>
        IEnumerator Meanwhile(float after, string film = NightmareDirector.Rise)
        {
            bool Due() => film == NightmareDirector.Rise ? ToFilm : ToCoup;
            if (!Due()) yield break;
            yield return Quiet_(after);
            if (leaving || !Due()) yield break;
            Snapshot();
            leaving = true;
            party?.Hush(true);
            ui.Prompt(null);
            AudioDirector.Instance?.FadeMusic(0f, 1.2f);
            Sound(thud, 0.9f, 0.5f);
            NightmareDirector.Showing = film;
            yield return To(NightmareDirector.Here);
        }

        /// <summary>The scene has begun: whatever is still to be told is told now.</summary>
        void Resumes_()
        {
            if (ToFilm) StartCoroutine(Meanwhile(6f));
            else if (ToCoup) StartCoroutine(Meanwhile(8f, NightmareDirector.Coup));
            else if (save.station.erisFallen && !save.station.erisTold) StartCoroutine(Mourns());
            else if (ToCall) StartCoroutine(Transmits(7f));
            else if (ToGrief) StartCoroutine(Grieves(6f));
            else if (grieved && save.station.orionGone) StartCoroutine(Gone_());
            else if (ToBack && save.station.hakBack && save.station.karrVision) StartCoroutine(Awakes());
            else if (ToStart) StartCoroutine(Before_siege(5f));
            else if (ToJames || ToReturn || ToHak || ToCygnus || ToBack || ToBase) StartCoroutine(Reminds(4.5f));
            else Wages();
        }

        /// <summary>What it means that Eris has fallen, and who did not live to see it.</summary>
        IEnumerator Mourns()
        {
            yield return Quiet_(2.5f);
            if (leaving) yield break;
            save.station.erisTold = true;
            Sound(thud, 0.8f, 0.5f);
            ui.Notice("THE WAR OF VASSALISATION", "ERIS FALLS", 5.5f, "Alexia Erisconos has overthrown Vishara. The Erisian Empire is a puppet of Terra Imperia now");
            Snapshot();
            if (save.station.erisMourned)
            {
                yield return Quiet_(6f);
                Sound(thud, 0.9f, 0.5f);
                ui.Notice("NYREXIA ERISCONOS", "IS DEAD", 5f, "");
            }
            yield return Quiet_(6f);
            if (!leaving) Resumes_();
        }

        IEnumerator Reminds(float after)
        {
            yield return Quiet_(after);
            if (ToJames)
            {
                ui.Notice("MAIN QUEST", "DEFEAT JAMES BROWN", 6f, "He holds the research station in Antarctica. The Earth is marked in gold");
                Sound(ping, 0.4f, 0.8f);
            }
            else if (ToReturn) ui.Notice("MAIN QUEST", "RETURN TO CHARON AND KIZNA", 5.5f, "They will have heard the station go quiet. Charon is marked in gold");
            else if (ToHak) ui.Notice("MAIN QUEST", "MEET HAK CHOMPJAK IN KARRIBASSA", 5.5f, "On Janira Prime. Janira Proxima is a short jump from Sol");
            else if (ToBack) { ui.Notice("MAIN QUEST", "RETURN TO HAK CHOMPJAK IN KARRIBASSA", 6f, "On Janira Prime. Janira Proxima is a short jump from Sol"); Sound(ping, 0.4f, 0.8f); }
            else if (ToBase) { ui.Notice("MAIN QUEST", "END THE BLOCKADE OF JANIRA PRIME", 6f, "Terra Imperia\u2019s base lies a kilometre south of Karribassa"); Sound(ping, 0.4f, 0.8f); if (save.station.siegeWave) StartCoroutine(Worries(9f)); }
            else if (ToRobots || Next_ != null) Orders_();
            else if (ToCygnus) { ui.Notice("MAIN QUEST", "TAKE THE CYGNUS TERRA IMPERIUS", 6f, "Hawthorne\u2019s flagship lies over Mercury, in Sol. It is marked in gold"); Sound(ping, 0.4f, 0.8f); }
        }

        // ------------------------------------------------------------ back to Charon

        /// <summary>What they have heard of it, depending on what the wanderer did.</summary>
        IEnumerator Returns()
        {
            bool spared = save.station.jamesSpared;
            var lines = spared ? new[] { Erisconos.Spared[0], Erisconos.Spared[1], Erisconos.Both[0], Erisconos.Both[1] } : new[] { Erisconos.Killed[0], Erisconos.Killed[1], Erisconos.Both[0], Erisconos.Both[1] };
            Attends(true);
            speaks = Who_("charon");
            Faces(speaks);
            for (int i = 0; i < lines.Length; i++) yield return Utters(lines[i], new[] { 1, 0, 2, 1 }[i]);
            Attends(false);
            save.station.charonBack = true;
            Told_("charonBack", 250f);
            Sound(ping, 0.5f, 0.7f);
            ui.Notice("MAIN QUEST COMPLETE", "YOU SPOKE TO CHARON AND KIZNA", 5f, "They will find you, when the alignment comes");
            Snapshot();
            StartCoroutine(Transmits(8f));
        }

        // ------------------------------------------------------------ the Emperor calls

        IEnumerator Transmits(float after)
        {
            yield return Quiet_(after);
            if (!ToCall || leaving) yield break;
            if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
            Sound(beep, 0.6f, 0.8f);
            ui.Notice("INCOMING TRANSMISSION", "HAK CHOMPJAK V", 4.4f, "Emperor of the Chompy Empire");
            for (float t = 0f; t < 2.6f; t += Time.deltaTime) yield return null;
            foreach (var line in Karribassa.Call)
            {
                if (leaving) yield break;
                party?.Hush();
                var clip = Resources.Load<AudioClip>(line.recording);
                float length = clip != null ? clip.length : line.text.Length * 0.062f + 1.2f;
                if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
                ui.Speak("HAK CHOMPJAK V", line.text);
                for (float t = 0f; t < length + 0.45f; t += Time.deltaTime) yield return null;
            }
            save.station.hakCalled = true;
            Snapshot();
            Sound(Sounds.Alarm(), 0.35f, 0.8f);
            ui.Notice("TERRA IMPERIA", "THE EARTH HAS FALLEN", 5.5f, "Hawthorne\u2019s fleets are over every city. Darius Ancin has fled to Mars");
            yield return Quiet_(6.5f);
            ui.Notice("MAIN QUEST", "MEET HAK CHOMPJAK IN KARRIBASSA", 6f, "On Janira Prime. Janira Proxima is a short jump from Sol");
            Sound(ping, 0.4f, 0.8f);
        }

        // ------------------------------------------------------------ Karribassa

        Transform city;
        Streak herald;

        double3 CityAt(Heavens.Body b) => b.at + (double3)(float3)Karribassa.Way * (double)(b.radius + Karribassa.Level);
        float CityNear => city != null && walker != null ? (city.TransformPoint(new Vector3(0f, 0f, Karribassa.Bridge)) - feet).magnitude : 99999f;
        bool OverCity(Heavens.Body near) => near != null && near == Janira && math.length(CityAt(near) - here) < 1300.0;

        /// <summary>Every frame, once it is known where the middle of the scene is.</summary>
        void Capital()
        {
            var b = inside == null ? Janira : null;
            float far = b == null ? 1e9f : (float)math.length(CityAt(b) - here);
            if (city != null && far > 3100f) { Destroy(city.gameObject); city = null; herald = null; }
            if (city == null && far < 2500f)
            {
                city = Karribassa.Build(transform, b.radius);
                city.localRotation = Facing(Karribassa.Way, 0f);
                herald = Streak.Begin(city, Gold, Streak.Kind.Stripe, "Beacon");
            }
            if (city == null) return;
            city.localPosition = (Vector3)(float3)(CityAt(b) - here);
            if (ToAudience && far > 260f) herald.Between(city.TransformPoint(new Vector3(0f, 0f, Karribassa.Pad)), city.TransformPoint(new Vector3(0f, 420f, Karribassa.Pad)), Mathf.Max(1.6f, far * 0.012f), 0.5f + 0.12f * Mathf.Sin(Time.time * 1.6f)); else herald.Hide();
        }

        /// <summary>Who is about there. One in a frame. True when somebody was put there just now.</summary>
        bool Citizens()
        {
            if (city == null || (city.position - feet).sqrMagnitude > 230f * 230f) return false;
            if (save.station.hakCalled && !(ToBase && !save.station.siegeDecided) && Puts("hak", city, new Vector3(0f, 0f, Karribassa.Bridge + 0.6f), 0f, true, Of_(Species.Chompy, "HakChompjak"))) return true;
            for (int i = save.station.hakCalled ? 0 : 2; i < Karribassa.People.Length; i++)
            {
                var (at, turn) = Karribassa.People[i];
                bool guard = i < 2;
                string id = (guard ? "guard" : "folk") + i;
                if (Who_(id) != null) continue;
                return Puts(id, city, new Vector3(at.x, 0f, at.y), turn, !guard, Populace.Somebody("The Chompy Empire", "janira.karribassa." + i, i * 4, words, catalog).look, guard ? "weapon.spear.iron" : null);
            }
            return false;
        }

        IEnumerator Emperor()
        {
            if (ToBack) { yield return Returned(); yield break; }
            bool fresh = !save.station.hakMet;
            var lines = fresh ? Karribassa.Meeting : Karribassa.Again;
            Attends(true);
            speaks = Who_("hak");
            Faces(speaks);
            for (int i = 0; i < lines.Length; i++) yield return Utters(lines[i], fresh ? new[] { 0, 1, 2, 1, 3, 1 }[i] : 1 - i);
            Attends(false);
            if (!fresh) yield break;
            save.station.hakMet = true;
            Told_("hakMet", 300f);
            Sound(ping, 0.5f, 0.7f);
            ui.Notice("MAIN QUEST COMPLETE", "YOU MET HAK CHOMPJAK IN KARRIBASSA", 6f, "Take back what Hawthorne steals, world by world");
            Snapshot();
            StartCoroutine(Reminds(8f));
        }

        // ------------------------------------------------------------ down to the Earth

        /// <summary>Since Hawthorne has the station there are two places to set down.</summary>
        void Lands_where()
        {
            var p = new SheetPage { title = "THE EARTH", sub = "Where to?", foot = "Esc to stay in space" };
            p.rows.Add(new SheetRow { label = "The research station, Antarctica", side = ToJames ? "James Brown" : "", title = "ANTARCTICA", about = ToJames ? "James\u2019s old station flies the banners of Terra Imperia, and he is waiting in it." : "Where it all began. There is room for a ship beside the station.", chosen = () => { ui.CloseSheet(); StartCoroutine(Land(true)); } });
            p.rows.Add(new SheetRow { label = "New London", title = "NEW LONDON", about = "The square in front of Parliament.", chosen = () => { ui.CloseSheet(); StartCoroutine(Land(false)); } });
            ui.Open(p);
        }
    }
}
