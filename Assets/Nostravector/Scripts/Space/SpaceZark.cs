using System;
using System.Collections;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV, after the Catharsis are off the ship: the first quiet minute aboard, and it takes the player where they stand. Hands to the head, down on their
    /// knees, and then it is no ship any more but the throne room of Carax (NightmareZark.cs). They come to on the same spot. As in the browser game.
    /// </summary>
    public partial class SpaceDirector
    {
        bool ToDream => Awake4 && save.station.jewelRetaken && !save.station.zarkDream && decks != null && !sealed_;
        /// <summary>They have had it, and lie on the deck.</summary>
        bool Dreamt => save.station.zarkDream && decks != null && !save.growth.told.Contains("zark.dream");
        bool dreaming_;

        IEnumerator Dreams_(float after)
        {
            if (dreaming_ || !ToDream) yield break;
            dreaming_ = true;
            yield return Quiet_(after);
            while (ToDream && (doing != Doing.Walks || dozes || scripted || airborne)) yield return null;
            dreaming_ = false;
            if (!ToDream || leaving) yield break;
            dreaming_ = scripted = true;
            doing = Doing.Delves;
            talkingTo = null;
            ui.Prompt(null);
            ui.Letterbox(true);
            party?.Hush(true);
            AudioDirector.Instance?.FadeMusic(0f, 1.6f);
            var heart = Sounds.Heart(); var gasp = Sounds.Gasp(false);
            walker.Wield(null);
            walker.Calm();
            float beat = 1f;
            int gasps = 0;
            for (float t = 0f; t < 4.6f; t += Time.deltaTime)
            {
                float k = Mathf.Clamp01(t / 3f), down = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 2.1f) / 0.45f)), shakes = GameSettings.ReducedMotion ? 0f : Mathf.Sin(t * 31f) * 1.6f * k;
                Grasps_head(Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.7f)), 10f + 16f * k + shakes, 0.45f * down);
                Still_();
                Films_deck(feet + new Vector3(0f, 1.50f - 0.62f * down, 0f), Quaternion.Euler(0f, facing + 16f, 0f) * new Vector3(0f, 0.10f, 2.1f - 0.75f * Mathf.Clamp01(t / 4f)));
                if ((beat += Time.deltaTime) > Mathf.Lerp(0.85f, 0.42f, k)) { beat = 0f; Sound(heart, 0.6f + 0.4f * k); jolted = Mathf.Max(jolted, 0.25f); }
                if (gasps == 0 && t > 0.1f || gasps == 1 && t > 1.2f) { gasps++; Sound(gasp, 0.8f); }
                if (gasps == 2 && down >= 1f) { gasps++; Sound(thud, 0.9f, 0.7f); jolted = 0.7f; }
                black = Mathf.Clamp01((t - 3.5f) / 1f);
                ui.Black = black;
                yield return null;
                if (decks == null) yield break;
            }
            black = 1f; ui.Black = 1f;
            Grasps_head(0f, 0f, 0f);
            scripted = false;
            doing = Doing.Walks;
            if (Filmed(NightmareDirector.Zark))
            {
#if UNITY_EDITOR
                if (!real)
                {
                    // Somebody who only looks sees the film, and is back in the menu then
                    UnityEditor.SessionState.SetInt(NightmareDirector.Preview, (int)save.look.species);
                    UnityEditor.SessionState.SetString(NightmareDirector.PreviewFrom, "");
                    UnityEditor.SessionState.SetString(NightmareDirector.PreviewFilm, NightmareDirector.Zark);
                    UnityEditor.SessionState.SetBool(NightmareDirector.PreviewFallen, Era.OrionTaken(save));
                    yield return To(NightmareDirector.Here);
                    yield break;
                }
#endif
                Snapshot();
                leaving = true;
                NightmareDirector.Showing = NightmareDirector.Zark;
                yield return To(NightmareDirector.Here, true);
                yield break;
            }
            save.station.zarkDream = true;
            save.station.Meets("zark");
            yield return Comes_to();
        }

        /// <summary>They come to where they fell.</summary>
        IEnumerator Comes_to()
        {
            scripted = true;
            doing = Doing.Delves;
            Told_("zark.dream", 2000f);
            ui.Prompt(null);
            ui.Letterbox(true);
            AudioDirector.Instance?.FadeMusic(0.15f, 0.2f);
            var heart = Sounds.Heart();
            float beat = 0f;
            Sound(Sounds.Gasp(false), 1f);
            for (float t = 0f; t < 4.4f; t += Time.deltaTime)
            {
                float up = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 2.2f) / 1.5f));
                Grasps_head(1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.9f) / 1.1f)), 24f * (1f - up), 0.45f * (1f - up));
                Still_();
                Films_deck(feet + new Vector3(0f, 0.90f + 0.55f * up, 0f), Quaternion.Euler(0f, facing - 20f, 0f) * new Vector3(0f, 0.25f, 1.5f + 0.2f * t));
                if ((beat += Time.deltaTime) > Mathf.Lerp(0.55f, 1.2f, t / 4f)) { beat = 0f; Sound(heart, 0.8f - 0.14f * t); }
                black = Mathf.Clamp01(1f - t / 0.8f);
                ui.Black = black;
                yield return null;
                if (decks == null) yield break;
            }
            Grasps_head(0f, 0f, 0f);
            black = 0f; ui.Black = 0f;
            ui.Letterbox(false);
            dreaming_ = scripted = false;
            AudioDirector.Instance?.FadeMusic(0.72f, 3f);
            Snapshot();
            doing = Doing.Walks;
            Sound(thud, 0.7f, 0.6f);
            ui.Notice("LORD ZARK", "HE WAITS FOR YOU ON CARAX", 6f, "");
            StartCoroutine(Summons_(8f));
            StartCoroutine(Learns_(11f));
        }

        /// <summary>Both hands to the head, bent over it, and how far down they are.</summary>
        void Grasps_head(float much, float bent, float down)
        {
            walker.leftArm = (new Vector3(-68f, 3f, 3f), new Vector3(-104f, 42f, 0f), much);
            walker.rightArm = (new Vector3(-68f, -3f, -3f), new Vector3(-104f, -42f, 0f), much);
            walker.hunch = bent;
            walker.headPitch = bent * 0.7f;
            walker.collapse = down;
        }
    }
}
