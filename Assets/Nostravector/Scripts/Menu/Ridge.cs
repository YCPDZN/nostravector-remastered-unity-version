using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Everything of the main menu's scene but the spot where the wanderer stands. A menu with a backdrop of its own puts it away, and
    /// brings it back exactly as it was. Only what is there when it is made belongs to it, so another backdrop has to be off by then.
    /// </summary>
    public class Ridge
    {
        readonly List<Renderer> shapes = new List<Renderer>();
        readonly List<Behaviour> lamps = new List<Behaviour>();
        Material sky;
        Color above, around, below;
        float mirrored;
        bool away;

        public Ridge(WandererStage stage)
        {
            foreach (var root in stage.gameObject.scene.GetRootGameObjects())
            {
                if (root == stage.gameObject) continue;
                foreach (var r in root.GetComponentsInChildren<Renderer>()) if (r.enabled) shapes.Add(r);
                foreach (var l in root.GetComponentsInChildren<Light>()) if (l.enabled) lamps.Add(l);
                foreach (var p in root.GetComponentsInChildren<ReflectionProbe>()) if (p.enabled) lamps.Add(p);
            }
        }

        /// <param name="mirror">How strongly armour mirrors the sky, as a share of what it does on the ridge.</param>
        public void Hide(Material instead, Color fromAbove, Color fromAround, Color fromBelow, float mirror)
        {
            if (away) return;
            away = true;
            Enable(false);
            sky = RenderSettings.skybox;
            (above, around, below, mirrored) = (RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor, RenderSettings.reflectionIntensity);
            RenderSettings.skybox = instead;
            (RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor, RenderSettings.reflectionIntensity) = (fromAbove, fromAround, fromBelow, mirrored * mirror);
        }

        public void Show()
        {
            if (!away) return;
            away = false;
            Enable(true);
            RenderSettings.skybox = sky;
            (RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor, RenderSettings.reflectionIntensity) = (above, around, below, mirrored);
        }

        void Enable(bool on)
        {
            foreach (var s in shapes) if (s != null) s.enabled = on;
            foreach (var l in lamps) if (l != null) l.enabled = on;
        }
    }
}
