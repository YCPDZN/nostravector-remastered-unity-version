using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    public enum Cue { Hover, Confirm, Back, Adjust, Launch }

    /// <summary>
    /// Music and interface sound. Survives scene loads so the score never cuts: a scene with the same music lets it play on,
    /// and one with other music fades over to its own. The main menu has the theme and the research station a song of its own;
    /// the open world and the prologue have the four Antarctica tracks, which take turns with a silence between them, as in the browser game.
    /// Every source multiplies through the Master / Music / Effects options.
    /// </summary>
    public class AudioDirector : MonoBehaviour
    {
        public static AudioDirector Instance { get; private set; }

        [SerializeField] AudioClip music;
        [SerializeField, Tooltip("These take turns with the music above, shuffled, with a pause between them. Leave it empty and the one above plays on and on.")] AudioClip[] others = {};
        [SerializeField] AudioClip hover, confirm, back, adjust, launch;
        [SerializeField, Range(0, 1)] float musicLevel = 0.82f;

        AudioSource musicSource, effectSource;
        float fade, fadeTarget = 1f, fadeSpeed = 0.35f;
        const float Handover = 0.8f;
        /// <summary>Seconds of silence between two tracks.</summary>
        static readonly Vector2 Silence = new Vector2(9f, 25f);
        AudioClip[] tracks, next, before;
        /// <summary>Songs that have only just joined the others. One of them comes first.</summary>
        AudioClip[] fresh;
        readonly List<AudioClip> waiting = new List<AudioClip>();
        float quiet;
        float nextLevel, levelBefore, held = 1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Instance = null;

        void Awake()
        {
            if (Instance != null) { Instance.before = null; Instance.Fighting = false; Instance.Change(Tracks, musicLevel); Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.volume = 0f;
            effectSource = gameObject.AddComponent<AudioSource>();
            effectSource.playOnAwake = false;
            tracks = Tracks;
            PlayNext();
        }

        AudioClip[] Tracks => others.Prepend(music).Where(c => c != null).ToArray();

        /// <summary>The next one of the shuffled tracks. All of them have their turn before one comes again, and never twice running.</summary>
        void PlayNext()
        {
            if (tracks.Length == 0) return;
            if (waiting.Count == 0)
            {
                waiting.AddRange(tracks.OrderBy(_ => Random.value));
                if (fresh != null) { int first = waiting.FindIndex(c => fresh.Contains(c)); if (first > 0) { waiting.Insert(0, waiting[first]); waiting.RemoveAt(first + 1); } fresh = null; }
                if (waiting.Count > 1 && waiting[0] == musicSource.clip) { waiting.Add(waiting[0]); waiting.RemoveAt(0); }
            }
            musicSource.clip = waiting[0];
            waiting.RemoveAt(0);
            musicSource.loop = tracks.Length == 1;
            quiet = Random.Range(Silence.x, Silence.y);
            musicSource.Play();
        }

        /// <summary>Lets the music that is playing go quiet, then begins this. FadeMusic still says how loud it gets.</summary>
        void Change(AudioClip[] those, float level)
        {
            next = those.Length == 0 || those.SequenceEqual(tracks) ? null : those;
            nextLevel = level;
        }

        /// <summary>Songs that take turns with those of the scene from now on. If they do already, nothing is interrupted.</summary>
        public void Join(AudioClip[] more)
        {
            more = more.Where(c => c != null).ToArray();
            if (more.Length == 0) return;
            AudioClip[] With(AudioClip[] those) => those.Union(more).ToArray();
            if (Fighting) { after = With(after); return; }
            if (before != null) { before = With(before); return; }
            var all = With(next ?? tracks);
            if (all.SequenceEqual(tracks)) { next = null; return; }
            fresh = more;
            Change(all, next != null ? nextLevel : musicLevel);
        }

        /// <summary>Other music for as long as it takes. Unhaunt brings back what the scene plays.</summary>
        public void Haunt(AudioClip theme, float level) { if (theme != null) Haunt(new[] { theme }, level); }

        /// <summary>The same with several that take turns.</summary>
        public void Haunt(AudioClip[] themes, float level)
        {
            if (themes.Length == 0) return;
            if (Fighting) { if (before == null) (before, levelBefore) = (after, levelAfter); (after, levelAfter) = (themes, level); return; }
            if (before == null) (before, levelBefore) = next != null ? (next, nextLevel) : (tracks, musicLevel);
            Change(themes, level);
        }

        /// <summary>How loud the scene's own music is.</summary>
        public float Level => before != null ? levelBefore : next != null ? nextLevel : musicLevel;

        public void Unhaunt()
        {
            if (before == null) return;
            if (Fighting) (after, levelAfter) = (before, levelBefore); else Change(before, levelBefore);
            before = null;
        }

        /// <summary>The song of a fight is on. It is as loud as it is, whatever the scene around it does with its own music.</summary>
        public bool Fighting { get; private set; }
        AudioClip[] after;
        float levelAfter;

        /// <summary>"The Catharsis Are Here", for as long as somebody fights one of their bosses, or residents who are sworn to them. Said every frame.</summary>
        public void Catharsis(bool here)
        {
            if (here == Fighting) return;
            if (!here) { Fighting = false; Change(after, levelAfter); return; }
            var theme = Resources.Load<AudioClip>("Music/Catharsis");
            if (theme == null) return;
            (after, levelAfter) = next != null ? (next, nextLevel) : (tracks, musicLevel);
            Change(new[] { theme }, 0.8f);
            Fighting = true;
        }

        public void FadeMusic(float target, float seconds)
        {
            fadeTarget = target;
            fadeSpeed = 1f / Mathf.Max(seconds, 0.01f);
        }

        public void Play(Cue cue)
        {
            var clip = cue switch
            {
                Cue.Hover => hover,
                Cue.Confirm => confirm,
                Cue.Back => back,
                Cue.Adjust => adjust,
                _ => launch
            };
            if (clip == null) return;
            effectSource.pitch = cue is Cue.Hover or Cue.Adjust ? Random.Range(0.96f, 1.04f) : 1f;
            effectSource.PlayOneShot(clip, GameSettings.Master * GameSettings.Effects);
        }

        void Update()
        {
            fade = Mathf.MoveTowards(fade, Fighting ? 0.75f : fadeTarget, (Fighting ? Mathf.Max(fadeSpeed, 1.4f) : fadeSpeed) * Time.unscaledDeltaTime);
            // The first frame of a scene is a long one. It should not swallow the fade.
            held = Mathf.MoveTowards(held, next != null ? 0f : 1f, Mathf.Min(Time.unscaledDeltaTime, 0.05f) / Handover);
            if (next != null && held <= 0f)
            {
                musicSource.Stop();
                musicSource.clip = null;
                tracks = next;
                waiting.Clear();
                musicLevel = nextLevel;
                next = null;
                fade = 0f;
                held = 1f;
                musicSource.volume = 0f;
                PlayNext();
            }
            else if (next == null && tracks.Length > 1 && !musicSource.isPlaying && (quiet -= Mathf.Min(Time.unscaledDeltaTime, 0.05f)) <= 0f) PlayNext();
            float gain = GameSettings.Master * GameSettings.Music;
            musicSource.volume = fade * fade * held * musicLevel * gain * gain;
        }
    }
}
