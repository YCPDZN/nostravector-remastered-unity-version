using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Now and then it rains on Earth, where it is neither freezing nor a desert. It does nobody any harm (Space/Storm.cs has the rules of it).</summary>
    public partial class FrontierDirector
    {
        static StarWorld Home => home ??= Galaxy.Sol.worlds.First(w => w.id == "earth");
        static StarWorld home;
        Storm rain;
        StormShow rainShow;
        /// <summary>How much of it this place and this moment allow, 0 to 1.</summary>
        float rainy;

        /// <param name="covered">There is a roof over their head.</param>
        void Rains(float dt, bool covered)
        {
            rain ??= Storm.Of(Home);
            if (rain == null) return;
            bool held = pause.Open || leaving || jumping, told = tale.Storm > 0f || escape.Mine || escape.Quiet || escape.Urgent;
            bool may = !told && sky.Warmth > 2f && soil.snow < 0.3f && soil.dry < 0.62f && soil.sand < 0.6f;
            rainy = Mathf.MoveTowards(rainy, may ? 1f : 0f, dt / 10f);
            if (may && !held && rain.Tick(dt))
            {
                if (rain.phase == Storm.Phase.Blows) ui.Gain("It starts to rain");
                else if (rain.phase == Storm.Phase.Calm) ui.Gain("The rain has passed");
            }
            float much = rain.Strength / rain.power * rainy;
            sky.Rain = much;
            if (much <= 0f && rainShow == null) return;
            rainShow ??= StormShow.Begin(transform);
            bool roofed = covered || tale.Sheltered;
            var p = player.at;
            var roof = roofed || camp.Driving ? new Vector4(p.x, p.y, p.z, camp.Driving ? 2.2f : 4.5f) : Vector4.zero;
            rainShow.Tick(rain, Home, much * 0.6f, Mathf.Lerp(0.06f, 1f, sky.Day), roof, roofed || camp.Driving, 0f, held ? 0f : dt);
        }
    }
}
