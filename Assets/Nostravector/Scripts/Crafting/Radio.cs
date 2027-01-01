using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>One thing a station sends: a recording in Resources/Radio, and what it is called on the air.</summary>
    public class Programme
    {
        public string file, title;
        /// <summary>For a recording that is louder than the others of its station.</summary>
        public float level = 1f;
        /// <summary>The first chapter in which it is on the air, for one that would give something away.</summary>
        public int since;
    }

    public class RadioStation
    {
        /// <summary>What the save remembers it by.</summary>
        public string id;
        public string name;
        /// <summary>Who runs it, for the line above its name. Null for nobody in particular.</summary>
        public string owner;
        /// <summary>The first chapter in which there is such a station at all.</summary>
        public int since;
        /// <summary>One after the other, and then from the beginning.</summary>
        public Programme[] programmes;
        /// <summary>How loud it is beside the others.</summary>
        public float level = 0.85f;
    }

    /// <summary>
    /// The radio of the Nostra, of the rovers and of the Jewel of Archamus. The Nostra's is on from the start, the others' only once somebody has
    /// switched it on. Nothing plays anywhere else. A station goes on sending while nobody listens, so whoever comes back to it is further into the
    /// programme. For another station: put its recordings into Resources/Radio and add it to the list below. The rest finds it there.
    /// </summary>
    public class Radio : MonoBehaviour
    {
        public static readonly RadioStation[] Stations =
        {
            new RadioStation { id = "core", name = "Signals From the Core", owner = "HFOS Radio", programmes = new[] { new Programme { file = "Hawthorne", title = "PM Hawthorne" } } },
            new RadioStation
            {
                id = "adnostra", name = "Ad Nostra Radio", level = 0.95f,
                programmes = new[]
                {
                    new Programme { file = "AdNostra_1", title = "Episode 1: Finding God" },
                    new Programme { file = "MrPolite", title = "MC Irie: Mr. Polite", level = 0.75f },
                    new Programme { file = "AdNostra_2", title = "Episode 2: Hawthorne's Mistress Issues", level = 0.61f },
                    new Programme { file = "LifeAfterDeath", title = "MC Irie: Life After Death", level = 0.67f },
                    new Programme { file = "AdNostra_3", title = "Episode 3: Galactic Meeting Gone Wrong" },
                    new Programme { file = "DariusDiss", title = "MC Irie: Fuck the HFOS", level = 0.72f },
                    new Programme { file = "AdNostra_4", title = "Episode 4: MC Irie\u2019s Mixtape", level = 0.7f, since = 4 }
                }
            },
            new RadioStation { id = "archamus", name = "Archamus Teachings", programmes = new[] { new Programme { file = "Archamus_1", title = "Episode 1: Intro" } } },
            new RadioStation
            {
                id = "mildra", name = "Mildra Drama", level = 0.95f,
                programmes = new[] { new Programme { file = "Apotheosis", title = "Episode 1: The Apotheosis" }, new Programme { file = "MildraDrama_1", title = "Episode 2: The Chompy and the Grek" } }
            },
            // In the user's words: it comes on the air in Chapter III, and stays
            new RadioStation
            {
                id = "imperium", name = "Terra Imperium Radio", owner = "Terra Imperia", level = 0.95f, since = 3,
                programmes = new[]
                {
                    new Programme { file = "TerraImperium_1", title = "Episode 1: Thomas Hawthorne, Love Humans" },
                    new Programme { file = "TerraImperium_2", title = "Episode 2: The Confederation of Timpur" },
                    new Programme { file = "TerraImperium_3", title = "Episode 3: Tigris" },
                    new Programme { file = "TerraImperium_4", title = "Episode 4: Ad Nostra" }
                }
            }
        };

        const float Fade = 0.5f;

        Works works;
        AudioSource voice, dial;
        AudioClip tuning;
        /// <summary>When each station began its first programme.</summary>
        readonly Dictionary<string, double> began = new Dictionary<string, double>();
        RadioStation playing;
        /// <summary>What it sends in the chapter they have reached.</summary>
        Programme[] sends;
        AudioClip[] clips;
        int at;
        bool inside, held, hers;
        float level, started;

        /// <summary>0 to 1: how much of it is left while somebody speaks.</summary>
        public float hush = 1f;
        /// <summary>Time stands still, and the programme with it.</summary>
        public bool still;

        /// <summary>The station it is set to. Null for switched off.</summary>
        public RadioStation Station => Array.Find(Stations, s => s.id == (hers ? works.radio : works.tuned) && s.since <= Era.Chapter(CompanionFile.Kept));
        /// <summary>Somebody sits in the rover and hears it.</summary>
        public bool On => inside && playing != null;
        /// <summary>What is on the air. Null for nothing.</summary>
        public Programme Now => On ? sends[at] : null;

        public static Radio Begin(Works works)
        {
            var r = new GameObject("Radio").AddComponent<Radio>();
            r.works = works;
            r.voice = r.gameObject.AddComponent<AudioSource>();
            r.dial = r.gameObject.AddComponent<AudioSource>();
            r.voice.playOnAwake = r.dial.playOnAwake = false;
            r.voice.volume = 0f;
            r.tuning = Sounds.Tuning();
            return r;
        }

        /// <param name="nostra">They are aboard the Nostra. Her radio keeps a station of its own.</param>
        public void Enter(bool nostra = false) { inside = true; hers = nostra; Tune(); }

        /// <summary>The door closes behind them. What is left fades away in Update.</summary>
        public void Exit() => inside = false;

        /// <summary>The next station. After the last one it is off, and then the first comes again.</summary>
        public void Next()
        {
            int i = Array.IndexOf(Stations, Station) + 1, chapter = Era.Chapter(CompanionFile.Kept);
            while (i < Stations.Length && Stations[i].since > chapter) i++;
            string id = i < Stations.Length ? Stations[i].id : "";
            if (hers) works.radio = id; else works.tuned = id;
            dial.PlayOneShot(tuning, 0.35f * GameSettings.Master * GameSettings.Effects);
            Tune();
        }

        /// <summary>The next programme of the same station. After the last one the first comes again.</summary>
        public void Skip()
        {
            if (!On) return;
            dial.PlayOneShot(tuning, 0.35f * GameSettings.Master * GameSettings.Effects);
            Follow();
        }

        /// <summary>Finds out how far the station has got, and listens in there.</summary>
        void Tune()
        {
            voice.Stop();
            playing = null;
            held = false;
            level = 0f;
            var station = Station;
            if (station == null) return;
            int chapter = Era.Chapter(CompanionFile.Kept);
            sends = Array.FindAll(station.programmes, p => p.since <= chapter);
            clips = Array.ConvertAll(sends, p => Resources.Load<AudioClip>("Radio/" + p.file));
            float all = 0f;
            foreach (var clip in clips) if (clip != null) all += clip.length;
            if (all <= 0f) { Debug.LogWarning($"Nothing to hear on {station.name}: its recordings are not in Resources/Radio."); return; }
            if (!began.TryGetValue(station.id, out double from)) began[station.id] = from = Time.timeAsDouble;
            float into = (float)((Time.timeAsDouble - from) % all);
            playing = station;
            at = 0;
            while (clips[at] == null || into >= clips[at].length && at < clips.Length - 1) { if (clips[at] != null) into -= clips[at].length; at = (at + 1) % clips.Length; }
            Send(into);
        }

        void Send(float into)
        {
            voice.clip = clips[at];
            voice.Play();
            if (into > 0f) voice.time = Mathf.Min(into, clips[at].length - 0.05f);
            started = Time.unscaledTime;
        }

        /// <summary>One programme is over and the next begins.</summary>
        void Follow()
        {
            do at = (at + 1) % clips.Length; while (clips[at] == null);
            double before = 0.0;
            for (int i = 0; i < at; i++) if (clips[i] != null) before += clips[i].length;
            began[playing.id] = Time.timeAsDouble - before;
            Send(0f);
        }

        void Update()
        {
            if (playing == null) return;
            if (still != held)
            {
                held = still;
                if (held) voice.Pause(); else voice.UnPause();
            }
            if (held) return;
            level = Mathf.MoveTowards(level, inside ? hush : 0f, Time.unscaledDeltaTime / Fade);
            if (!inside && level <= 0f) { voice.Stop(); playing = null; return; }
            // A second of patience, for a computer that has nothing to play sound with.
            if (!voice.isPlaying && Time.unscaledTime - started > 1f) Follow();
            voice.volume = level * playing.level * sends[at].level * GameSettings.Master * GameSettings.Music;
        }
    }
}
