#if UNITY_EDITOR || REHEARSAL
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Tools > Nostravector > Watch Carax ore. The wanderer of the save walks up to a piece of Carax ore on Carax and breaks it, by the rules of the game, and then whoever watches can play on. Nothing of it is saved.</summary>
    public partial class SpaceDirector
    {
        public const string Footage = "Nostravector.Footage";

        /// <summary>Tools > Nostravector > Watch a storm: beside the ship on a world that has one, and it is on its way. Nothing of it is saved.</summary>
        public const string StormAt = "Nostravector.StormAt";
        static readonly Dictionary<string, (string system, Vector3 way)> StormSpots = new Dictionary<string, (string, Vector3)>
        {
            ["mars"] = ("sol", new Vector3(-0.52048f, 0.73327f, 0.43752f)), ["venus"] = ("sol", new Vector3(0.86640f, 0.49925f, -0.01007f)), ["titan"] = ("sol", new Vector3(-0.77930f, 0.22746f, -0.58391f)),
            ["carax"] = ("sgra", new Vector3(0.84001f, 0.52846f, -0.12294f)), ["steca"] = ("steca", new Vector3(0.58868f, 0.67105f, -0.45072f)), ["thalassa"] = ("thalassa", new Vector3(0.85356f, 0.47931f, 0.20421f)),
            ["vey"] = ("cinder", new Vector3(0.78981f, 0.58698f, 0.17791f)), ["nadir"] = ("nadir", new Vector3(-0.20126f, 0.44383f, 0.87322f)), ["siren"] = ("halcyon", new Vector3(0.45953f, 0.62319f, -0.63283f))
        };

        void Weather(string world)
        {
            if (!StormSpots.TryGetValue(world, out var spot)) return;
            Application.runInBackground = true;
            space.system = spot.system;
            space.docked = false;
            var way = spot.way.normalized;
            space.ground = new Grounded { world = world, x = way.x, y = way.y, z = way.z };
            save.belongings.heat = Belongings.FullHeat;
            StartCoroutine(Brews());
        }
        IEnumerator Brews()
        {
            while (storm == null) yield return null;
            storm.left = storm.kind.warns + 2f;
        }

        bool films;
        Keys acted;
        Func<(Vector3 eye, Vector3 at, float lens)> shot;

        /// <summary>Before they arrive.</summary>
        void Cast()
        {
            films = true;
            Application.runInBackground = true;
            var ore = new Vector3(0.785175f, 0.578955f, -0.219798f).normalized;
            var aside = Vector3.Cross(ore, Vector3.up).normalized;
            var way = (ore + aside * (30f / 4500f)).normalized;
            space.system = "sgra";
            space.docked = false;
            space.dug.Clear();
            space.ground = new Grounded { world = "carax", x = way.x, y = way.y, z = way.z };
            // Alone, so that nobody stands in the picture
            save.station.company.Clear();
            save.guild = new Guild();
            save.residents = new List<Resident>();
            save.outlands = new List<Outland>();
            if (save.belongings.Pick < 4) save.belongings.Add("pick.lunar", 1);
            StartCoroutine(Film());
        }

        IEnumerator Film()
        {
            while (doing != Doing.Ashore || on == null || !on.land.Ready) yield return null;
            OreField.Node ore = null;
            for (float t = 0f; t < 40f && ore == null; t += Time.unscaledDeltaTime)
            {
                metAt = Time.time + 1e6f;
                ore = haunt?.ore.Near.Where(n => n.lode.item == "carax" && n.shown != null).OrderBy(n => (n.at - feet).sqrMagnitude).FirstOrDefault();
                yield return null;
            }
            if (ore == null) { Debug.LogError("There is no Carax ore here to film"); yield break; }

            // From the side the light falls on, where it is level
            var sun = Flat(-key.transform.forward).normalized;
            Vector3 From(float turn, float far) { var w = Quaternion.Euler(0f, turn, 0f) * new Vector3(sun.x, 0f, sun.y); var p = ore.at + w * far; return new Vector3(p.x, haunt.world.Height(p.x, p.z), p.z); }
            float best = float.MaxValue, side = 0f;
            for (int i = -4; i <= 4; i++)
            {
                float bad = Mathf.Abs(i) * 0.15f;
                for (float far = 2f; far <= 8f; far += 1f) bad += Mathf.Abs(From(i * 20f, far).y - ore.at.y) * 0.3f + (Clear(From(i * 20f, far), true) - From(i * 20f, far)).magnitude * 3f;
                if (bad < best) { best = bad; side = i * 20f; }
            }
            feet = From(side, 7f);
            facing = orbit = Direction(Flat(ore.at - feet));
            tilt = 9f;
            placed = false;
            Vector3 middle = ore.at + new Vector3(0f, 0.6f, 0f), was = middle;
            Vector3 Mid() => was = ore.shown != null ? ore.at + new Vector3(0f, 0.6f, 0f) : was;
            Vector3 Above(Vector3 p) => new Vector3(p.x, Mathf.Max(p.y, haunt.world.Height(p.x, p.z) + 0.35f), p.z);
            Vector3 Beside(float turn, float far, float high) => Above(Mid() + Quaternion.Euler(0f, turn, 0f) * new Vector3(sun.x, 0f, sun.y) * far + new Vector3(0f, high, 0f));
            for (float t = 0f; t < 3f || black > 0f; t += Time.deltaTime) yield return null;

            var hud = GetComponent<UnityEngine.UIElements.UIDocument>().rootVisualElement;

            // What it looks like: all around it, and close
            hud.style.opacity = 0f;
            walker.gameObject.SetActive(false);
            float since = Time.time;
            shot = () =>
            {
                float t = Mathf.Clamp01((Time.time - since) / 7f);
                return (Beside(side - 70f + 200f * Mathf.SmoothStep(0f, 1f, t), Mathf.Lerp(3.6f, 2.5f, t), Mathf.Lerp(1.1f, 0.5f, t)), Mid(), 42f);
            };
            while (Time.time - since < 7f) yield return null;

            // Up to it, as one sees it in the game
            walker.gameObject.SetActive(true);
            hud.style.opacity = 1f;
            shot = null;
            placed = false;
            for (float t = 0f; t < 0.8f; t += Time.deltaTime) yield return null;
            for (float t = 0f; t < 8f && Flat(ore.at - feet).magnitude > 1.55f; t += Time.deltaTime) { orbit = Direction(Flat(ore.at - feet)); acted.move = new Vector2(0f, 1f); yield return null; }
            acted.move = Vector2.zero;
            for (float t = 0f; t < 0.4f; t += Time.deltaTime) yield return null;

            // From the side for the first blows, and then over their shoulder until it breaks
            float struck = 0f;
            since = Time.time;
            for (float t = 0f; t < 40f && ore.shown != null; t += Time.deltaTime)
            {
                bool close = Time.time - since < 3.4f;
                shot = close ? () => (Beside(side + 62f, 3.7f, 0.75f), Vector3.Lerp(Mid(), feet + new Vector3(0f, 1.1f, 0f), 0.4f), 46f) : null;
                hud.style.opacity = close ? 0f : 1f;
                orbit = Direction(Flat(ore.at - feet)) - (close ? 0f : 24f);
                facing = Direction(Flat(ore.at - feet));
                if ((struck -= Time.deltaTime) <= 0f) { struck = 0.95f; acted.fired = true; }
                yield return null;
            }
            shot = null;
            for (float t = 0f; t < 3.5f; t += Time.deltaTime) yield return null;
            films = false;
            metAt = Time.time;
            ui.Gain("Your turn: look for more of it");
        }

        /// <summary>Whoever plays it does nothing meanwhile.</summary>
        Keys Acts() { var k = acted; acted.fired = false; return k; }

        /// <summary>After the camera of the game has had its say.</summary>
        void Frames()
        {
            if (!films) return;
            if (shot == null) { if (lens > 0f) { view.fieldOfView = lens; lens = 0f; } return; }
            if (lens == 0f) lens = view.fieldOfView;
            // Whoever travels along is not to walk through the picture
            if (party != null) foreach (var c in party.Imported) if (c.Shown) c.who.actor.Body.gameObject.SetActive(false);
            var (eye_, at, wide) = shot();
            view.transform.SetPositionAndRotation(eye_, Quaternion.LookRotation(at - eye_));
            view.fieldOfView = wide;
        }
        float lens;
    }
}
#endif
