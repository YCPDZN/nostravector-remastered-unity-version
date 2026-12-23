using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The picture of a video: a little cartoon that runs in a circle for as long as it is watched. The scenes themselves are in
    /// FilmScenes.cs. Standing still it is the thumbnail.
    /// </summary>
    public class FilmReel : VisualElement
    {
        Film film;
        float time;
        bool runs;

        /// <summary>Something in the picture made a noise.</summary>
        public event Action<string> Sounded;

        public FilmReel()
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("reel");
            generateVisualContent += Draw;
        }

        /// <param name="run">False for a thumbnail.</param>
        public void Show(Film film, bool run)
        {
            this.film = film;
            runs = run;
            time = run ? 0f : FilmScenes.Of(film.scene).best;
            MarkDirtyRepaint();
        }

        public void Tick(float dt)
        {
            if (film == null || !runs) return;
            var (_, loop, cue, sound) = FilmScenes.Of(film.scene);
            float before = Mathf.Repeat(time, loop);
            time += dt;
            float now = Mathf.Repeat(time, loop);
            if (sound != null && (now >= before ? before < cue && now >= cue : cue <= now || cue > before)) Sounded?.Invoke(sound);
            MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext context)
        {
            float wide = contentRect.width;
            if (film == null || float.IsNaN(wide) || wide < 4f) return;
            new FilmScenes(context.painter2D, wide / FilmScenes.Wide, film.suit, film.second, film.land).Draw(film.scene, time);
        }
    }
}
