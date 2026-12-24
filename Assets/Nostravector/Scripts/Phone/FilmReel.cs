using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The picture of a video. Some are shot on a set with real people, in FilmStage.cs. The others are little cartoons that run in a
    /// circle for as long as they are watched, in FilmScenes.cs. Standing still it is the thumbnail.
    /// </summary>
    public class FilmReel : VisualElement
    {
        Film film;
        float time;
        bool runs, staged, rolling;

        /// <summary>Something in the picture made a noise.</summary>
        public event Action<string> Sounded;

        public FilmReel()
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("reel");
            generateVisualContent += Draw;
            RegisterCallback<DetachFromPanelEvent>(_ => { if (staged && runs) FilmStage.Get()?.Leave(this); });
        }

        /// <param name="run">False for a thumbnail.</param>
        public void Show(Film film, bool run)
        {
            this.film = film;
            runs = run;
            staged = FilmActing.Knows(film.scene);
            rolling = false;
            time = run || staged ? 0f : FilmScenes.Of(film.scene).best;
            // Until everybody stands on the set the still is on the screen.
            Paint(staged ? FilmStage.Still(film) : null);
            if (staged && run) FilmStage.Get()?.Show(this, film);
            MarkDirtyRepaint();
        }

        void Paint(Texture picture) => style.backgroundImage = picture is RenderTexture r ? Background.FromRenderTexture(r) : picture is Texture2D t ? Background.FromTexture2D(t) : new StyleBackground(StyleKeyword.None);

        public void Tick(float dt)
        {
            if (film == null || !runs) return;
            if (staged) { Roll(dt); return; }
            var (_, loop, cue, sound) = FilmScenes.Of(film.scene);
            float before = Mathf.Repeat(time, loop);
            time += dt;
            float now = Mathf.Repeat(time, loop);
            if (sound != null && (now >= before ? before < cue && now >= cue : cue <= now || cue > before)) Sounded?.Invoke(sound);
            MarkDirtyRepaint();
        }

        void Roll(float dt)
        {
            float before = time, length = film.Length;
            // While something is filmed it goes round. A finished film stops at its end, and the page sees to that.
            time = film.clip == null && film.star.Length == 0 && film.maker == "you" ? Mathf.Repeat(time + dt, length) : Mathf.Min(time + dt, length - 0.01f);
            var stage = FilmStage.Get();
            if (stage == null) return;
            stage.At(this, time);
            if (!rolling && stage.Ready) { rolling = true; Paint(stage.Picture); }
            string sound = FilmActing.Sound(film, before, time);
            if (sound != null) Sounded?.Invoke(sound);
        }

        void Draw(MeshGenerationContext context)
        {
            float wide = contentRect.width;
            if (film == null || staged || float.IsNaN(wide) || wide < 4f) return;
            new FilmScenes(context.painter2D, wide / FilmScenes.Wide, film.suit, film.second, film.land).Draw(film.scene, time);
        }
    }
}
