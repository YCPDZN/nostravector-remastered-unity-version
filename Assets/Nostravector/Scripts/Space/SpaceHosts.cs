using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Those of the story who are in the gardens of Archiostal: Archamus, who does not want company yet; Apolinothanatus, the Vector of Light,
    /// among the trees; and in Chapter III Taravesh, who still wears white and still keeps the light in the Spire.
    /// </summary>
    public partial class SpaceDirector
    {
        class Host
        {
            public string id, name;
            public PrologueActor actor;
            /// <summary>For one without a body that moves: he hovers, with three lights round him.</summary>
            public Transform shape;
            public readonly List<Transform> lights = new List<Transform>();
            public Vector3 at;
            public float turn, yaw;
            /// <summary>He turns to whoever comes near. Archamus does not.</summary>
            public bool minds = true;
            public float tall;
            public Func<IEnumerable<(string text, string recording)>> says;
            public Vector3 Face => actor != null ? actor.Head.position + new Vector3(0f, 0.08f, 0f) : at + new Vector3(0f, tall, 0f);
        }
        readonly List<Host> hosts = new List<Host>();
        Host hosting;
        float heardFor; int heardFrom;

        /// <summary>Whether something was said already. The save remembers it.</summary>
        bool Once(string what) { if (space.told.Contains(what)) return false; space.told.Add(what); return true; }

        void Hosts()
        {
            hosts.Clear(); hosting = null;
            int chapter = save.chapter;
            bool woken = chapter == 4 && save.station.timeSkip;
            float y = SpaceStation.Terrace;
            Host Person(string id, string name, Species species, string body, Vector3 at, float turn)
            {
                var look = Of_(species, body);
                if (look == null) return null;
                var a = PrologueActor.Cast(id, look, catalog, inside);
                a.pace = 0f; a.ground = at; a.yaw = turn;
                var h = new Host { id = id, name = name, actor = a, at = at, turn = turn, yaw = turn };
                hosts.Add(h);
                return h;
            }
            if (chapter == 3 && Person("archamus", "ARCHAMUS", Species.Grek, "Archamus", Sanctum.Bench, 120f) is Host god)
            {
                // With his back to the walk
                god.minds = false;
                god.says = () => new[] { ("I didn\u2019t come to Archiostal looking for company, and I certainly didn\u2019t ask for yours. Whatever you want, find someone else. Go away.", "Archiostal/Archamus_1") };
            }
            if (chapter == 3 && Person("taravesh", "TARAVESH", Species.Grek, "Taravesh", new Vector3(-7.6f, y, -284.6f), 20f) is Host priest)
            {
                // The robe he wore before he turned
                var white = Resources.Load<Texture2D>("Cast/TaraveshWhite");
                if (white != null) foreach (var r in priest.actor.GetComponentsInChildren<Renderer>(true)) if (r.sharedMaterial != null && r.sharedMaterial.HasProperty("_BaseMap")) { var m = new Material(r.sharedMaterial) { name = "Taravesh in white" }; m.SetTexture("_BaseMap", white); r.sharedMaterial = m; }
                priest.says = Warden;
            }
            if (chapter == 4 && save.station.woken)
                Hierarchs();
            Informs();
            if (chapter == 3 || woken || chapter == 5)
            {
                var root = new GameObject("Apolinothanatus").transform;
                root.SetParent(inside, false);
                Shapes.Make("Apolinothanatus", root);
                var h = new Host { id = "apolinothanatus", name = "APOLINOTHANATUS", shape = root, at = Sanctum.Glade, turn = 70f, yaw = 70f, tall = 2.42f, says = () => OfLight(chapter) };
                var pen = new Pen();
                for (int i = 0; i < 40; i++) { float a = i / 40f * 6.2832f, b = (i + 1) / 40f * 6.2832f; pen.Shine(Items.Hex(0xFFE9B0)).Tube(new Vector3(Mathf.Cos(a) * 0.46f, 2.62f + 0.14f * Mathf.Sin(a), -0.24f + 0.10f * Mathf.Sin(a)), new Vector3(Mathf.Cos(b) * 0.46f, 2.62f + 0.14f * Mathf.Sin(b), -0.24f + 0.10f * Mathf.Sin(b)), 0.022f, 0.022f, 6, false); }
                Shown.Under(root, pen, "Halo", false);
                for (int i = 0; i < 3; i++)
                {
                    var l = new GameObject("Light").transform;
                    l.SetParent(inside, false);
                    pen = new Pen();
                    pen.Shine(Items.Hex(i == 1 ? 0xCFE6FF : 0xFFE9B0)).Dome(Vector3.zero, Vector3.one * 0.11f, -1f, 1f, 12, 7);
                    Shown.Under(l, pen, "Light", false);
                    h.lights.Add(l);
                }
                hosts.Add(h);
            }
        }

        void Hosted(float dt)
        {
            foreach (var h in hosts)
            {
                var to = Flat(feet - h.at);
                float far = to.magnitude, at = Direction(to);
                bool sees = far < 13f && (h.minds || hosting == h);
                h.yaw = Mathf.MoveTowardsAngle(h.yaw, sees && h.minds ? at : h.turn, 120f * dt);
                if (h.actor != null)
                {
                    h.actor.yaw = h.yaw; h.actor.ground = h.at;
                    h.actor.headYaw = Mathf.MoveTowards(h.actor.headYaw, sees ? Mathf.Clamp(Mathf.DeltaAngle(h.yaw, at), -52f, 52f) : 0f, 110f * dt);
                    bool near = far < 120f && Precincts.Level(feet) == Precincts.Level(h.at);
                    if (h.actor.gameObject.activeSelf != near) h.actor.gameObject.SetActive(near);
                    if (near) h.actor.Pose(dt);
                    continue;
                }
                h.shape.localPosition = h.at + new Vector3(0f, 0.16f + 0.07f * Mathf.Sin(Time.time * 1.1f), 0f);
                h.shape.localRotation = Quaternion.Euler(0f, h.yaw, 0f);
                bool on_ = Precincts.Level(feet) == 1;
                if (h.shape.gameObject.activeSelf != on_) h.shape.gameObject.SetActive(on_);
                for (int i = 0; i < h.lights.Count; i++)
                {
                    float a = Time.time * (0.42f + 0.11f * i) + i * 2.1f;
                    if (h.lights[i].gameObject.activeSelf != on_) h.lights[i].gameObject.SetActive(on_);
                    h.lights[i].localPosition = h.at + new Vector3(Mathf.Cos(a) * (1.5f + 0.4f * i), 1.7f + 0.55f * Mathf.Sin(a * 1.3f + i), Mathf.Sin(a) * (1.5f + 0.4f * i));
                }
            }
        }

        void Offers_hosts(Action<Vector3, float, string, Action> can)
        {
            foreach (var h in hosts) if (h.says != null && Precincts.Level(h.at) == Precincts.Level(feet)) { var one = h; can(h.at, h.actor != null && h.actor.Body.Height > 2.6f ? 5.2f : 4.4f, $"Talk to {(h.id == "apolinothanatus" && !space.told.Contains("apol.met") ? "the light among the trees" : h.id == "amgrek" ? "Am-Grek" : h.name.Substring(0, 1) + h.name.Substring(1).ToLowerInvariant())}", () => StartCoroutine(one.id == "archamus" && save.chapter == 4 ? Audience_(one) : Hears(one))); }
        }

        /// <summary>What they say, line after line, with a recording where there is one.</summary>
        IEnumerator Hears(Host h)
        {
            Attends(true);
            hosting = h;
            var way = Flat(feet - h.at);
            way = way.sqrMagnitude > 0.01f ? way.normalized : Vector2.up;
            // From further away where somebody is as tall as Archamus
            feet = Within(h.at + new Vector3(way.x, 0f, way.y) * (h.actor != null && h.actor.Body.Height > 2.6f ? 3.7f : 2.7f), 0.4f);
            facing = Direction(-way);
            heardFrom = 0;
            foreach (var (text, recording) in new List<(string, string)>(h.says()))
            {
                if (skipped_ || !attends) break;
                yield return Speaks_(h.name, h.actor, text, recording);
                heardFrom++;
            }
            hosting = null;
            if (attends) Attends(false);
            if (h.id == Informant_) Informed();
            Snapshot();
        }

        /// <summary>The camera, while one of them speaks: over the shoulder, close, and both of them, in turn.</summary>
        void Films_host()
        {
            var h = hosting;
            Vector3 face = h.Face, me_ = feet + new Vector3(0f, 1.62f, 0f), dir = me_ - face;
            dir.y = 0f; dir.Normalize();
            var side = Vector3.Cross(Vector3.up, dir);
            if (holo != null) { Films_galaxy(h, face, me_, dir, side); return; }
            float t = heardFor;
            var (from, to, wide) = (heardFrom % 3) switch
            {
                0 => (me_ + dir * (1.8f - 0.04f * t) - side * 1.0f + new Vector3(0f, 0.32f, 0f), face - new Vector3(0f, 0.15f, 0f), 40f),
                1 => (face + dir * (2.0f - 0.03f * t) - side * 0.7f, face, 34f),
                _ => (feet + dir * (2.0f - 0.05f * t) - side * 2.6f + new Vector3(0f, 1.3f, 0f), h.at + new Vector3(0f, 1.5f, 0f), 50f)
            };
            if (Precincts.Level(h.at) == 2) from = Precincts.Seen(from); else from.y = Mathf.Max(from.y, Sanctum.Floor(from.x, from.z) + 0.5f);
            view.transform.SetPositionAndRotation(from, Quaternion.LookRotation(to - from));
            view.fieldOfView = wide;
            walker.Body.gameObject.SetActive(true);
        }

        // ------------------------------------------------------------ Taravesh, Warden of the Spire

        /// <summary>
        /// He turns while they come and go, and nobody but the player sees it: what he says goes on from one visit to the next, and at the end there are only short things left.
        /// On Xonexi he remembers that they have met (SpaceDuo.cs). The recordings are Archiostal/Taravesh_1 and so on, in this order.
        /// </summary>
        static readonly string[][] WardenSays =
        {
            new[]
            {
                "Welcome to the house of the Prime Good. Mind the third step. Everybody trips on it, bishops too.",
                "I am Taravesh, Warden of the Spire. I keep his light. It has not gone out in nine hundred years, and it will not go out on my watch.",
                "Nineteen years of that watch are mine. In the evenings I hold my hand in the flame. Look. Not a mark.",
                "It does not hurt, you see. It ought to hurt. That is what bothers me.",
                "Forgive me. One gets strange up here, with only a lamp to talk to."
            },
            new[]
            {
                "You have seen him, on his bench? He sent you away. He sends everybody away.",
                "Nineteen years I have lit his lamp, and he has never once asked my name.",
                "You have known it since the first day. Is that not funny? I thought about that all night."
            },
            new[]
            {
                "At night I go up alone. One hears a good deal up there when it is quiet. More than he would like, perhaps.",
                "Somebody answers me, lately. It is not the lamp. He is very patient. He asks how I am.",
                "Do not tell the others. They would only send me to bed."
            },
            new[]
            {
                "White is hard to keep clean, traveller. One washes it, and washes it.",
                "I cut my hand on the lamp glass last week, and it bled on the robe. I stood there and looked at it for an hour.",
                "It hurt. It hurt so clearly. You are looking at me as if I had said something wrong."
            },
            new[]
            {
                "I know every prayer to him by heart. Yesterday I said one of them backwards, by mistake. The lamp went out.",
                "Only for a moment! I lit it again before anybody saw. You will not say anything, will you?",
                "If I am not here the next time you come, somebody else will light it. They always find somebody."
            },
            new[] { "The light is burning. You may tell them so, if anybody asks." }, new[] { "Mind the third step." }, new[] { "It is quiet tonight. Is it not? No. Not quite quiet." }
        };
        /// <summary>So many visits have something new in them. The rest comes round again and again.</summary>
        const int WardenTalks = 5;
        IEnumerable<(string, string)> Warden()
        {
            int visit = 0;
            // Whoever met him before there was more of it has heard the first of them
            while (visit < WardenTalks && space.told.Contains(visit == 0 ? "taravesh.met" : "taravesh." + visit)) visit++;
            if (visit < WardenTalks) space.told.Add(visit == 0 ? "taravesh.met" : "taravesh." + visit);
            else visit = WardenTalks + wardened++ % (WardenSays.Length - WardenTalks);
            int first = 1;
            for (int i = 0; i < visit; i++) first += WardenSays[i].Length;
            for (int i = 0; i < WardenSays[visit].Length; i++) yield return (WardenSays[visit][i], $"Archiostal/Taravesh_{first + i}");
        }
        int wardened;

        // ------------------------------------------------------------ Apolinothanatus, the Vector of Light

        int shone;
        IEnumerable<(string, string)> OfLight(int chapter)
        {
            bool met = space.told.Contains("apol.met"), vile = Morals.Dusk(save.standing?.at ?? 0f) > 0.5f;
            string part = "apol.c" + chapter;
            string[] first = chapter switch
            {
                3 => new[] { "If you\u2019ve met my uncle in the gardens, forgive him. Archamus isn\u2019t ready to speak to you yet. He will be.", vile ? "There\u2019s something heavy about you. I know it when I see it. I carried it for longer than your stars have burned." : null, "Until then, Archiostal is safe ground. Rest if you need to. No one is turned away from the light." },
                4 => new[] { "Two years. You slept through the worst of it, and I\u2019m glad. Someone should have.", "My father\u2019s red is in every sky now but this one. He knows I\u2019m here, and he hasn\u2019t come. I think that\u2019s as close as he gets to love.", "Archamus found you, and Archamus kept you. Listen to him. He\u2019s been waiting for you longer than you\u2019d believe.", vile ? "You have a little of my father\u2019s look about you now. Be careful. He\u2019ll want you, and he never gives anything back." : null, "When you go back out there, remember there\u2019s still one light on. I\u2019ll keep it on until you come home." },
                _ => new[] { "You broke the Catharsis. I watched the red go out of the sky from the top of the canopy, and I wept a little.", "And now you\u2019re hunting my father.", "I won\u2019t stop you, and I won\u2019t help you find him. I betrayed him once. That\u2019s all he\u2019ll ever get from me.", vile ? "I know what you are. Whatever you want from him, it isn\u2019t justice. I\u2019ll keep the light on anyway. Even for you." : null, "But if you find him, tell him the light is still on. Tell him it\u2019s on for him too." }
            };
            string[] more = chapter switch
            {
                3 => new[] { "Walk the canopy at night. If you see a light moving through it, that\u2019s me. Wave.", "The Grek grieve quietly. I try to make sure it doesn\u2019t last.", "My uncle says almost nothing to anyone. He\u2019s listening. He always is.", "I don\u2019t talk about the years before I turned. I\u2019m sorry. That isn\u2019t a door I open." },
                4 => new[] { "The Catharsis call me a traitor too. It\u2019s the one thing my family agrees on.", "Lord Zark isn\u2019t a monster to me. He\u2019s my father. That\u2019s why I left.", "The Grek who reached Archiostal are all that\u2019s left of a great many worlds. I walk among them every night.", "Don\u2019t let the red get into you. It works slowly. I should know." },
                _ => new[] { "Archiostal is quiet now. The Grek are planting again.", "My brothers are scattered. Some of them will come here one day, asking. I\u2019ll let them in.", "Lord Zark has hidden before. For centuries, once. Don\u2019t mistake his silence for an ending.", "Thank you. For the sky. I don\u2019t say it often enough." }
            };
            if (!Once(part)) { yield return (more[shone++ % more.Length], null); yield break; }
            if (!met)
            {
                Once("apol.met");
                yield return ("You found me. Most people only see a light in the trees and decide they imagined it.", null);
                yield return (save.look.species == Species.Oilkoumene ? "One of the Oilkoumene, this far from Cyrannus. Then you know my name already, and what my brothers say about me. I am Apolinothanatus, and I chose my uncle." : "I am Apolinothanatus. The Grek call me the Vector of Light. Once I was called the Vector of Despair, and I earned it.", null);
            }
            foreach (string s in first) if (s != null) yield return (s, null);
        }
    }
}
