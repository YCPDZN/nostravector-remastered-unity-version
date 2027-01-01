using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The spot on the ridge where the player's wanderer stands. Shows the saved character on load
    /// and whatever the creator is editing, and lends the spot to the people in the Nostrapedia.
    /// </summary>
    public class WandererStage : MonoBehaviour, ILookStage
    {
        [SerializeField] SpeciesCatalog catalog;
        [SerializeField] WandererBody current;
        [SerializeField] float horizonYaw = 8f;
        [SerializeField] Light star, rim;
        [SerializeField, Tooltip("Star and rim intensity while the camera looks at the wanderer's face.")] Vector2 portraitLight = new Vector2(1.8f, 24f);

        WandererBody source;
        float yaw, targetYaw, velocity, starLevel, rimLevel, soft;

        /// <summary>Set while the camera is on the lit side. The star is staged for a backlit silhouette and would burn a face out.</summary>
        public bool FrontView { get; set; }

        public SpeciesCatalog Catalog => catalog;
        public WandererBody Body => current;
        public float Height => current != null ? current.Height : 1.85f;

        void Awake()
        {
            yaw = targetYaw = horizonYaw;
            if (star != null) starLevel = star.intensity;
            if (rim != null) rimLevel = rim.intensity;
            var save = SaveSystem.Load();
            Show(save?.look ?? new WandererLook(), Morals.Dusk(save?.standing?.at ?? 0f));
        }

        /// <param name="dusk">How dark their deeds have made their clothes, 0 to 1.</param>
        public void Show(WandererLook look, float dusk = 0f)
        {
            var entry = catalog[look.species];
            Stand(catalog.BodyFor(look));
            current.WearCape(true);
            current.Apply(look, entry);
            current.Darken(dusk);
        }

        /// <summary>Somebody from another game, dressed as they are there.</summary>
        public void ShowGuest(WandererLook look, float dusk = 0f)
        {
            Show(look, dusk);
            current.WearCape(false);
        }

        /// <summary>Somebody from the Nostrapedia takes the spot, as a black outline while their file is classified.</summary>
        public void ShowFigure(WandererBody figure, bool redacted, float dusk = 0f)
        {
            Stand(figure);
            current.Darken(dusk);
            current.Redact(redacted);
        }

        void Stand(WandererBody wanted)
        {
            if (source == wanted) return;
            if (current != null) Destroy(current.gameObject);
            current = Instantiate(wanted, transform);
            current.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            source = wanted;
        }

        public void FaceHorizon() => Face(horizonYaw);

        public void Face(float degrees) => targetYaw = yaw + Mathf.DeltaAngle(yaw, degrees);

        public void Turn(float degrees) => targetYaw += degrees;

        /// <summary>At once, for a cut.</summary>
        public void Snap(float degrees) { targetYaw = degrees; Settle(); }

        /// <summary>Stands as they were told to, without turning there first.</summary>
        public void Settle()
        {
            yaw = targetYaw;
            velocity = 0f;
            transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        }

        void Update()
        {
            yaw = Mathf.SmoothDamp(yaw, targetYaw, ref velocity, 0.28f, Mathf.Infinity, Mathf.Max(Time.unscaledDeltaTime, 1e-4f));
            transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

            soft = Mathf.MoveTowards(soft, FrontView ? 1f : 0f, Time.unscaledDeltaTime / 1.3f);
            float blend = Mathf.SmoothStep(0f, 1f, soft);
            if (star != null) star.intensity = Mathf.Lerp(starLevel, portraitLight.x, blend);
            if (rim != null) rim.intensity = Mathf.Lerp(rimLevel, portraitLight.y, blend);
        }
    }
}
