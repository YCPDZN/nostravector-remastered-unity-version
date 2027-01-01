using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>The pack on somebody's back. It unfolds when it is needed and folds away a moment after landing. People with wings have no pack, only the sound of them.</summary>
    public class Jetpack : MonoBehaviour
    {
        PrologueActor who;
        Transform pack;
        readonly Transform[] flames = new Transform[2];
        Light glow;
        AudioSource sound;
        TrailRenderer streak;
        float open, burn, idle = 9f, size = 1f;
        bool winged;

        static GameObject Part(string name) { foreach (var f in Resources.Load<GameObject>("Planet/Gear").GetComponentsInChildren<MeshFilter>(true)) if (f.name == name) return f.gameObject; return null; }

        /// <summary>One piece of gear from Gear.fbx, in metres, wearing the given material.</summary>
        public static Transform Gear(string name, Transform parent, string material)
        {
            var part = Instantiate(Part(name), parent);
            part.name = name;
            var view = part.GetComponent<MeshRenderer>();
            view.sharedMaterial = Resources.Load<Material>("Planet/" + material);
            if (material != "Gear") view.shadowCastingMode = ShadowCastingMode.Off;
            return part.transform;
        }

        /// <summary>How far the backs of people from the story are from their spine, and how big a pack suits them.</summary>
        static readonly (string person, float back, float size)[] Backs =
        {
            ("Nico", 0.165f, 0.86f), ("Tigris", 0.155f, 0.86f), ("Charon", 0.31f, 1.2f), ("Kizna", 0.26f, 1.1f), ("Khazglar", 0.37f, 1.2f), ("Nyrexia", 0.0f, 0.95f), ("Sevirrus", 0.22f, 1.05f), ("Tyrotaronus", 0.225f, 1.5f), ("CatharsisSpawn", 0.34f, 1.35f)
        };

        public static Jetpack Wear(PrologueActor who, WandererLook look)
        {
            if (look.Made) return Wear(who, Species.Human, who.Thickness + 0.07f, 0.9f);
            // A soldier's pack is modelled onto the armour. The flames come out from under it.
            if (who.Body != null && who.Body.Packed) return Wear(who, look.species, 0.33f, 1.05f);
            var known = System.Array.Find(Backs, b => b.person == look.person);
            return known.person != null ? Wear(who, look.species, known.back, known.size) : Wear(who, look.species);
        }

        public static Jetpack Wear(PrologueActor who, Species species)
        {
            // How far each kind of back is from the spine.
            float back = species == Species.Grek ? 0.255f : species == Species.Hamadalian || species == Species.Grob ? 0.235f : species == Species.Conqrix ? 0.44f : species == Species.Erisian || species == Species.Oilkoumene ? 0.175f : 0.225f;
            return Wear(who, species, back, species == Species.Oilkoumene ? 1.2f : species == Species.Conqrix ? 1.35f : species == Species.Human ? 0.94f : 1.05f);
        }

        static Jetpack Wear(PrologueActor who, Species species, float back, float size)
        {
            var j = who.gameObject.AddComponent<Jetpack>();
            j.who = who;
            j.size = size;
            j.pack = new GameObject("Jetpack").transform;
            j.pack.SetPositionAndRotation(who.Back.position + who.transform.rotation * new Vector3(0f, 0.20f * j.size, -back), who.transform.rotation);
            // Somebody whose back is level carries it on top, and it pushes them ahead
            if (who.Level > 0.5f) j.pack.SetPositionAndRotation(who.Back.position + who.transform.rotation * new Vector3(0f, back, 0f), who.transform.rotation * Quaternion.Euler(90f, 0f, 0f));
            j.winged = who.Winged || who.Flaps;
            // The Conqrix carry a furnace on their backs already.
            if (!j.winged && species != Species.Conqrix && !(who.Body != null && who.Body.Packed))
            {
                Gear("Pack", j.pack, "Gear");
                Gear("Pack_Light", j.pack, "GearLight");
            }
            for (int s = 0; s < 2; s++)
            {
                j.flames[s] = new GameObject("Flame").transform;
                j.flames[s].SetParent(j.pack, false);
                j.flames[s].localPosition = new Vector3(s == 0 ? -0.165f : 0.165f, -0.215f, -0.085f);
                if (!j.winged) Gear("Flame", j.flames[s], "Flame");
            }
            j.pack.SetParent(who.Back, true);
            j.glow = new GameObject("Glow").AddComponent<Light>();
            j.glow.transform.SetParent(j.pack, false);
            j.glow.transform.localPosition = new Vector3(0f, -0.65f, -0.3f);
            j.glow.type = LightType.Point;
            j.glow.color = new Color(0.45f, 0.75f, 1f);
            j.glow.range = 7f;
            j.sound = who.gameObject.AddComponent<AudioSource>();
            j.sound.clip = Sounds.Jet();
            j.sound.loop = true;
            j.sound.playOnAwake = false;
            j.sound.volume = 0f;

            j.streak = new GameObject("Streak").AddComponent<TrailRenderer>();
            j.streak.transform.SetParent(who.transform.parent, false);
            j.streak.sharedMaterial = Resources.Load<Material>("Planet/Streak");
            j.streak.time = 0.17f;
            j.streak.minVertexDistance = 0.03f;
            j.streak.widthCurve = new AnimationCurve(new Keyframe(0f, 0.26f), new Keyframe(1f, 0.02f));
            j.streak.startColor = Color.white;
            j.streak.endColor = new Color(1f, 1f, 1f, 0f);
            j.streak.shadowCastingMode = ShadowCastingMode.Off;
            j.streak.emitting = false;
            j.Fold(0f);
            return j;
        }

        void Fold(float amount)
        {
            pack.gameObject.SetActive(amount > 0.01f);
            // It pops a little past its size before it settles.
            float s = amount * (1f + 0.35f * Mathf.Sin(amount * Mathf.PI)) * size;
            var over = pack.parent.lossyScale;
            pack.localScale = new Vector3(s / over.x, s / over.y, s / over.z);
        }

        /// <summary>After the body has been posed.</summary>
        public void Tick(float dt)
        {
            burn = Mathf.MoveTowards(burn, who.thrust, dt * (who.thrust > burn ? 9f : 4f));
            idle = who.airborne && who.thrust > 0f ? 0f : who.airborne ? Mathf.Min(idle, 0.5f) : idle + dt;
            open = Mathf.MoveTowards(open, idle < 0.9f ? 1f : 0f, dt / 0.16f);
            Fold(open);
            foreach (var f in flames)
            {
                f.gameObject.SetActive(burn > 0.02f);
                f.localScale = new Vector3(0.8f + 0.3f * burn, burn * (1.05f + 0.22f * Mathf.Sin(Time.time * 47f)), 0.8f + 0.3f * burn);
            }
            glow.intensity = burn * (5f + Mathf.Sin(Time.time * 39f));
            glow.enabled = burn > 0.02f && !winged;
            // Wings are the same rush of air, slower, and only on the way down.
            sound.volume = (winged ? 0.05f * burn + 0.42f * who.Wingbeat : burn * 0.30f) * GameSettings.Master * GameSettings.Effects;
            sound.pitch = (winged ? 0.42f + 0.16f * who.Wingbeat : 0.86f + 0.22f * burn) + who.pace * 0.004f;
            if (burn > 0f && !sound.isPlaying) sound.Play();
            if (burn <= 0f && sound.isPlaying) sound.Stop();
            streak.transform.position = who.Fist;
            // A blade leaves a trail of its own (Wielding.cs); this one is for fists.
            streak.emitting = who.Attacking && who.Grip == Grip.None;
            var wake = who.Wake;
            streak.startColor = wake;
            streak.endColor = new Color(wake.r, wake.g, wake.b, 0f);
        }

        /// <summary>The scene was laid against another place: the streak must not stretch across it.</summary>
        public void Jumped() { streak.Clear(); who.Untraced(); }

        void OnDestroy() { if (streak != null) Destroy(streak.gameObject); }
    }
}
