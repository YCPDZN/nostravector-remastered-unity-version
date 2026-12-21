using UnityEngine;

namespace Nostravector
{
    public enum Cue { Hover, Confirm, Back, Adjust, Launch }

    /// <summary>
    /// Music and interface sound. Survives scene loads so the score never cuts.
    /// Every source multiplies through the Master / Music / Effects options.
    /// </summary>
    public class AudioDirector : MonoBehaviour
    {
        public static AudioDirector Instance { get; private set; }

        [SerializeField] AudioClip music;
        [SerializeField] AudioClip hover, confirm, back, adjust, launch;
        [SerializeField, Range(0, 1)] float musicLevel = 0.62f;

        AudioSource musicSource, effectSource;
        float fade, fadeTarget = 1f, fadeSpeed = 0.35f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Instance = null;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.clip = music;
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = 0f;
            effectSource = gameObject.AddComponent<AudioSource>();
            effectSource.playOnAwake = false;
            if (music != null) musicSource.Play();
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
            fade = Mathf.MoveTowards(fade, fadeTarget, fadeSpeed * Time.unscaledDeltaTime);
            float gain = GameSettings.Master * GameSettings.Music;
            musicSource.volume = fade * fade * musicLevel * gain * gain;
        }
    }
}
