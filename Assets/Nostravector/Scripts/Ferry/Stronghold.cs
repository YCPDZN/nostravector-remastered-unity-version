using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Chapter III, back on the ice: the research station belongs to Terra Imperia, and James Brown, whom Hawthorne took out of the sea, waits in it.
    /// The ship sets down beside it, he speaks through the door, and whoever goes in is told what that will mean. Inside is StationStorm.cs,
    /// and the fight is in SpaceJames.cs. Words and recordings are from the browser game.
    /// </summary>
    public partial class Escape
    {
        const string Pontifex = "JAMES BROWN  \u00b7  BEHIND THE DOOR";
        static readonly string[] Through =
        {
            "I can hear you out there. I\u2019d know those footsteps anywhere. I listened to them walk away down that pier while the water filled my lungs.",
            "Do you know what the cold does? It takes your fingers. Then your voice. Then you can\u2019t even scream. I screamed for you anyway. Every second, until I couldn\u2019t.",
            "Hawthorne cut me open and put a furnace where my heart used to be. It burns every time I think of you. So come in. Come in and let me show you what you made."
        };
        const string Refused = "Run, then. You\u2019re good at that.";
        const string Consequence = "Once you face James Brown, the story will head in a direction where your actions will have consequences.", Forsaken = " Nyrexia\u2019s quest will fail if you proceed. She will not wait for you on Eris.";

        /// <summary>He is in there, and nobody has been down to him yet.</summary>
        bool Storms => Told.fled && Told.jamesRisen && !Told.jamesBeaten;
        /// <summary>By the station, with a ship of their own.</summary>
        bool South => Told.fled && planet.AtHome;

        /// <summary>In front of the steps, and the door itself. The station stands as in FrontierDirector.cs.</summary>
        Vector3 Doorstep => On(new Vector3(1.6f, 0f, -14.9f));
        Vector3 Door_ => new Vector3(1.6f, planet.HomeHeight(1.6f, -17f) + 1.5f, -17.2f);

        Vector3? berthSouth;
        float turnSouth;

        /// <summary>The most level place near the station with nothing on it.</summary>
        Vector3 BerthSouth
        {
            get
            {
                if (berthSouth.HasValue) return berthSouth.Value;
                var hut = new Vector3(5f, 0f, -22f);
                var best = new Vector3(40f, 0f, -10f);
                float least = float.MaxValue;
                for (int r = 0; r < 5; r++)
                    for (int i = 0; i < 24; i++)
                    {
                        float a = i * 15f * Mathf.Deg2Rad, far = 34f + r * 9f;
                        var p = hut + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * far;
                        float h = planet.Height(p.x, p.z);
                        p.y = h;
                        if (h < Planet.SeaLevel(p.x, p.z) + 0.5f || new Vector2(p.x, p.z).magnitude < 24f) continue;
                        float rough = r * 0.35f + (p - new Vector3(1.6f, h, -14f)).magnitude * 0.01f;
                        for (int k = 0; k < 8; k++)
                        {
                            float b = k * Mathf.PI * 0.25f;
                            var q = p + new Vector3(Mathf.Sin(b), 0f, Mathf.Cos(b)) * 9f;
                            q.y = planet.Height(q.x, q.z);
                            rough += Mathf.Abs(q.y - h);
                            if (town.Built(q)) rough += 40f;
                        }
                        if (town.Built(p)) rough += 40f;
                        if (rough < least) { least = rough; best = p; }
                    }
                berthSouth = best;
                turnSouth = Look(best, hut) + 60f;
                return best;
            }
        }

        // ------------------------------------------------------------ what it looks like now

        Transform hold;
        Light glare_, sweep_;
        Transform[] pennants;

        void Seizes(float dt)
        {
            bool on = South && Storms;
            if (!on) { if (hold != null) { Destroy(hold.gameObject); hold = null; } return; }
            if (hold == null) Occupy();
            float t = Time.time, calm = GameSettings.ReducedMotion ? 0.3f : 1f;
            glare_.intensity = 26f * (0.82f + 0.18f * Mathf.Sin(t * 2.1f));
            sweep_.transform.rotation = Quaternion.Euler(12f, t * 80f * calm, 0f);
            for (int i = 0; i < pennants.Length; i++) pennants[i].localRotation = Quaternion.Euler(-5f + (6f * Mathf.Sin(t * 1.9f + i * 1.7f) + 3f * Mathf.Sin(t * 4.3f + i)) * calm, 0f, 2f * Mathf.Sin(t * 1.3f + i * 2f) * calm);
        }

        /// <summary>Banners at the door, barricades in the snow, and red light over all of it.</summary>
        void Occupy()
        {
            hold = new GameObject("Terra Imperia\u2019s station").transform;
            hold.SetParent(transform, false);
            Color dark = Items.Hex(0x1B1D22), steel = Items.Hex(0x3B4048), red = new Color(1f, 0.14f, 0.11f);
            Vector3 G(float x, float z) => new Vector3(x, planet.HomeHeight(x, z), z);
            var pen = new Pen().Seed(41);
            var posts = new[] { G(-1.9f, -15.2f), G(5.3f, -15.4f) };
            foreach (var p in posts)
            {
                pen.At(p);
                pen.Paint(dark).Tube(new Vector3(0f, -0.4f, 0f), new Vector3(0f, 5.0f, 0f), 0.09f, 0.07f, 8).Box(0f, 0.1f, 0f, 0.7f, 0.4f, 0.7f, 0.8f).Tube(new Vector3(-0.95f, 4.55f, 0.12f), new Vector3(0.95f, 4.55f, 0.12f), 0.045f, 0.045f, 6);
                pen.Shine(red).Box(0f, 5.08f, 0f, 0.12f, 0.12f, 0.12f);
            }
            // Barricades, set so that one has to walk round them
            foreach (var (x, z, turn) in new[] { (-3.4f, -9.6f, 14f), (1.1f, -7.6f, -6f), (6.2f, -9.2f, -18f), (-7.6f, -13.2f, 48f), (10.4f, -12.6f, -52f) })
            {
                pen.At(G(x, z), turn);
                pen.Paint(steel).Box(0f, 0.55f, 0f, 2.5f, 0.9f, 0.16f, 0.96f).Paint(dark).Box(0f, 0.98f, 0f, 2.55f, 0.10f, 0.22f);
                foreach (float s in new[] { -1f, 1f }) pen.Paint(dark).Tube(new Vector3(s * 0.95f, -0.2f, -0.65f), new Vector3(s * 0.95f, 0.9f, 0f), 0.06f, 0.06f, 6);
                pen.Shine(red).Box(0f, 0.62f, 0.09f, 0.9f, 0.07f, 0.02f);
            }
            // Crates, and floodlights that nobody has switched off
            foreach (var (x, z, turn) in new[] { (-4.6f, -13.6f, 20f), (-5.5f, -12.7f, -8f), (8.1f, -13.8f, 33f) }) { pen.At(G(x, z), turn); pen.Paint(dark).Box(0f, 0.38f, 0f, 1.1f, 0.8f, 0.8f, 0.97f).Shine(red).Box(0f, 0.5f, 0.405f, 0.4f, 0.04f, 0.02f); }
            pen.At(Vector3.zero);
            Shown.Under(hold, pen, "Works");
            pennants = new Transform[posts.Length];
            for (int i = 0; i < posts.Length; i++)
            {
                pennants[i] = new GameObject("Banner").transform;
                pennants[i].SetParent(hold, false);
                pennants[i].localPosition = posts[i] + new Vector3(0f, 4.52f, 0.14f);
                pennants[i].localScale = Vector3.one * 0.50f;
                var cloth = new Pen().Seed(5 + i);
                NightmareSets.DrawImperial(cloth);
                Shown.Under(pennants[i], cloth, "Banner");
            }
            glare_ = VillainMenu.Lamp("Over the door", LightType.Point, red, false, hold);
            glare_.transform.localPosition = Door_ + new Vector3(0f, 1.6f, 1.6f); glare_.range = 15f;
            sweep_ = VillainMenu.Lamp("Alarm", LightType.Spot, red, false, hold);
            sweep_.transform.localPosition = new Vector3(8.4f, planet.HomeHeight(8.4f, -22f) + 7.4f, -22f); sweep_.spotAngle = 46f; sweep_.innerSpotAngle = 12f; sweep_.range = 60f; sweep_.intensity = 520f;
        }

        // ------------------------------------------------------------ the way there

        /// <summary>They have come down from space, or out of the station again.</summary>
        void SouthTick(float dt)
        {
            Seizes(dt);
            if (!South || !planet.Ready || playing != null) return;
            if (save.space != null && save.space.landed)
            {
                save.space.landed = false;
                player.Put(Ramp, Look(Ramp, Doorstep));
                Face?.Invoke(player.heading);
                ui.Notice("THE EARTH", Storms ? "THE RESEARCH STATION" : "ANTARCTICA", 5f);
                Changed?.Invoke();
            }
        }

        string SouthOffer => !South || !Storms || playing != null ? null : Near(Doorstep, 2.6f) ? "Go to the door" : null;

        /// <summary>He speaks through it, and then they are told what it means to go in.</summary>
        IEnumerator AtHisDoor()
        {
            Mine = Quiet = party.Absent = true;
            skipped = false;
            if (camp.Building) camp.ToggleBuilding();
            Sheathe();
            Film(true);
            var w = player.actor;
            Fresh(w);
            var mine = Doorstep;
            var door = Door_;
            float to = Look(mine, door);
            sound(thud, 0.5f);
            void Frame(int n, float t)
            {
                Pose(mine, to);
                w.headPitch = -6f;
                Vector3 head = w.Head.position;
                if (n == 0) Shot = (mine + new Vector3(1.9f, 1.15f, 3.6f - 0.12f * t), Vector3.Lerp(head, door, 0.5f), 44f);
                else if (n == 1) Shot = (new Vector3(mine.x - 0.9f, head.y + 0.15f, mine.z - 1.3f + 0.02f * t), head, 34f);
                else Shot = (new Vector3(mine.x + 0.55f, head.y + 0.05f, mine.z + 1.5f - 0.06f * t), door + new Vector3(0f, 0.2f, 0f), 40f);
                Mind();
            }
            bool first = !Told.jamesHeard;
            for (int i = first ? 0 : 2; i < Through.Length && !skipped; i++) { int n = i; yield return Line(Pontifex, Through[i], "/James/Jam_" + (i + 1), t => Frame(n, t)); }
            Told.jamesHeard = true;
            Changed?.Invoke();
            ui.Hush();
            ui.Skip(false);
            bool? goes = null;
            bool leaves = !Told.nyrexia && !Told.chosenBadly.Contains(Fate.Nyrexia);
            ui.Ask("Warning", new Color(1f, 0.32f, 0.26f), "The research station  \u00b7  Terra Imperia", Consequence + (leaves ? Forsaken : ""),
                (leaves ? "Proceed. Face James Brown, and leave Nyrexia behind." : "Proceed. Face James Brown.", () => goes = true), ("Turn back.", () => goes = false));
            for (float t = 0f; goes == null; t += Time.deltaTime) { Frame(2, Mathf.Min(t, 6f)); yield return null; }
            ui.StopTalking();
            // The press that chose is over
            yield return null;
            skipped = false;
            if (goes != true)
            {
                yield return Line(Pontifex, Refused, "/James/Jam_9", t => Frame(1, t));
                Ends(On(mine + new Vector3(0f, 0f, 1.6f)), to + 180f);
                yield break;
            }
            if (leaves && Fate.Choose(Told, Fate.Nyrexia, false)) StationDirector.Failed = true;
            sound(Sounds.Motor(), 0.5f);
            yield return For(1.3f, t => { Frame(2, 6f + t * 9f); Dark(Part(t, 0.2f, 1.1f)); });
            Dark(1f);
            Release();
            player.Put(On(mine + new Vector3(0f, 0f, 1.2f)), 0f);
            Changed?.Invoke();
            StationDirector.Stormed = true;
            yield return SceneManager.LoadSceneAsync("Station");
        }
    }
}
