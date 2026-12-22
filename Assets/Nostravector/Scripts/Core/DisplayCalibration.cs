using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Nostravector
{
    /// <summary>Feeds the Brightness option into the scene's post-processing volume, and tells phones which effects to leave out.</summary>
    [RequireComponent(typeof(Volume))]
    public class DisplayCalibration : MonoBehaviour
    {
        const float Range = 0.9f; // EV either side of neutral
        ColorAdjustments grade;
        float authored;

        void OnEnable()
        {
            if (GetComponent<Volume>().profile.TryGet(out grade)) authored = grade.postExposure.value;
            GameSettings.Changed += Apply;
            Apply();
        }

        void Start() => PhoneGraphics.Lighten(GetComponent<Volume>().profile);

        void OnDisable() => GameSettings.Changed -= Apply;

        void Apply()
        {
            if (grade != null) grade.postExposure.Override(authored + (GameSettings.Brightness - 0.5f) * 2f * Range);
        }
    }
}
