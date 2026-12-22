using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Pushes star direction, mist and detail level to every NOSTRAVECTOR shader,
    /// in the editor as well as in play mode.
    /// </summary>
    [ExecuteAlways]
    public class Atmosphere : MonoBehaviour
    {
        [Tooltip("Direction toward the star where it clears the planet's limb. Mist glows around it.")]
        public Vector3 towardStar = Vector3.forward;
        [ColorUsage(false, true)] public Color mist = new Color(0.024f, 0.034f, 0.058f);
        [ColorUsage(false, true)] public Color mistTowardStar = new Color(0.34f, 0.35f, 0.42f);
        public float density = 0.0036f;
        public float seaLevel = -11f;
        public float heightFalloff = 0.055f;
        public float clearDistance = 9f;

        static readonly int SunDir = Shader.PropertyToID("_NVSunDir");
        static readonly int FogColor = Shader.PropertyToID("_NVFogColor");
        static readonly int FogSun = Shader.PropertyToID("_NVFogSun");
        static readonly int FogParams = Shader.PropertyToID("_NVFogParams");
        static readonly int Detail = Shader.PropertyToID("_NVDetail");

        void OnEnable()
        {
            NoiseMap.Push();
            Push();
        }

        void OnValidate() => Push();
        void LateUpdate() => Push();

        void Push()
        {
            Shader.SetGlobalVector(SunDir, towardStar.normalized);
            Shader.SetGlobalColor(FogColor, mist);
            Shader.SetGlobalColor(FogSun, mistTowardStar);
            Shader.SetGlobalVector(FogParams, new Vector4(density, seaLevel, heightFalloff, clearDistance));

            float tier = QualitySettings.names.Length > 1
                ? QualitySettings.GetQualityLevel() / (QualitySettings.names.Length - 1f) : 1f;
            Shader.SetGlobalVector(Detail, new Vector4(Mathf.Lerp(12f, 26f, tier), Mathf.Lerp(0.45f, 1f, tier), 0, 0));
        }
    }
}
