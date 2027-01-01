using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// "Your ship has fallen quiet. Its doors are open." While they were in the hold (SpaceHold.cs) the Catharsis went aboard. From the ramp up to the bridge
    /// the player clears one deck after another, alone, with the rifle that breaks a shell, and their Commander waits on the bridge. Decks that are clear stay
    /// clear. Then the Catharsis speak once more, and Darius Ancin gives his word: from there on the Federation and Nox Imperia are the player's puppets
    /// (Diplomacy.Pledge). The decks, their numbers and the speech are those of the browser game.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>How many there are on the decks before the last, and with the Commander on that one.</summary>
        static readonly int[] Spawned = { 2, 3, 3, 4 };
        const int Bridge_ = 2;

        /// <summary>In which order the decks are cleared: the one with the ramp, and then up to the bridge.</summary>
        List<int> Climb_()
        {
            int first = decks.Find("ramp")?.deck ?? decks.Count;
            var all = new List<int> { first };
            for (int d = decks.Count; d >= 1; d--) if (d != first) all.Add(d);
            return all;
        }
        bool DeckClear(int d) => Climb_().IndexOf(d) < save.station.broodDecks;
        /// <summary>The lift goes to those that are clear, and to the next.</summary>
        bool LiftGoes(int to) => !Overrun || Climb_().IndexOf(to) <= save.station.broodDecks;

        /// <summary>They have come onto a deck of a ship that is not theirs just now.</summary>
        void Overruns()
        {
            brood?.Remove(); brood = null;
            if (alarm_ != null) Destroy(alarm_.gameObject);
            alarm_ = null;
            if (!Overrun) return;
            if (party != null) party.Absent = true;
            hands_.Clear();
            Disbands();
            if (impacts == null) impacts = Impacts.Begin();
            if (vigour <= 0f) vigour = MostVigour;
            var climb = Climb_();
            int step = climb.IndexOf(deck);
            if (save.station.broodDecks >= climb.Count) { StartCoroutine(Retakes()); return; }
            if (step < save.station.broodDecks) return;
            Dims();
            brood = new Brood(inside, catalog, impacts)
            {
                Inside = (p, wide) => decks.Inside(deck, p, Mathf.Min(wide, 0.34f)), Toward = (a, b) => decks.Toward(deck, a, b), Ray = (a, b) => decks.Sees(deck, a + new Vector3(0f, 1.4f, 0f), b + new Vector3(0f, 1.4f, 0f)),
                Mauls = Claws_, Spots = _ => { }, Breaks = Broken_, Sound = (clip, loud, pitch) => Sound(clip, loud, pitch)
            };
            bool last = step == climb.Count - 1;
            int many = last ? Bridge_ + 1 : Spawned[Mathf.Min(step, Spawned.Length - 1)];
            // In the rooms that are furthest away, and never two on one spot
            var spots = decks[deck].rooms.Select(r => r.box.Middle).Concat(decks[deck].places.Select(p => p.at)).Select(p => decks.Inside(deck, new Vector3(p.x, 0f, p.y), 0.5f)).Where(p => (p - feet).magnitude > 5.5f).OrderBy(_ => Random.value).ToList();
            var taken = new List<Vector3>();
            foreach (float apart in new[] { 2.2f, 1.2f, 0f }) foreach (var p in spots) if (taken.Count < many && taken.All(q => (p - q).magnitude > apart)) taken.Add(p);
            while (taken.Count < many) taken.Add(decks.Inside(deck, feet + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * 6f, 0.5f));
            for (int i = 0; i < many; i++)
            {
                bool chief = last && i == many - 1;
                var one = brood.Add(taken[i], Direction(Flat(feet) - Flat(taken[i])), chief ? 26f : 4.6f, chief);
                one.wakes = 1.6f + 0.8f * i;
            }
        }

        void Notices_brood(bool first)
        {
            var climb = Climb_();
            int step = climb.IndexOf(deck);
            if (brood == null) return;
            if (first) ui.Notice(Ship.name.ToUpperInvariant(), "THE CATHARSIS ARE ABOARD", 4.4f, $"Your crew is locked out. Only the carapace rifle hurts them. Clear every deck, up to the bridge  \u00b7  {step + 1} of {climb.Count}");
            else ui.Notice($"DECK {deck}  \u00b7  {step + 1} OF {climb.Count}", step == climb.Count - 1 ? "THEIR COMMANDER IS HERE" : decks[deck].name.ToUpperInvariant(), 3.4f, $"{brood.Left} of them");
            if (step != climb.Count - 1) return;
            ui.Speak("THE CATHARSIS COMMANDER", $"{Gaol.Says[9].theirs}  [{Gaol.Says[9].ours}]", 4.6f);
            var clip = Resources.Load<AudioClip>("Catharsis/Hold_10");
            if (clip == null) return;
            if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
            voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play();
        }

        // ------------------------------------------------------------ every frame

        void Clears_deck(float dt)
        {
            clawed -= dt; unhurt += dt;
            if (vigour > 0f && unhurt > (brood != null && brood.Left > 0 ? 7f : 3f)) vigour = Mathf.MoveTowards(vigour, MostVigour, dt * MostVigour * 0.05f);
            impacts?.Tick(dt);
            if (alarm_ != null)
            {
                bool quiet = brood == null || brood.Left == 0;
                alarm_.transform.localPosition = feet + new Vector3(0f, 2.9f, 0f);
                alarm_.color = quiet ? new Color(0.45f, 0.78f, 1f) : new Color(1f, 0.10f, 0.07f);
                alarm_.intensity = quiet ? 5f : 9f + 6f * Mathf.Sin(Time.time * 6f) * (GameSettings.ReducedMotion ? 0.3f : 1f);
                if (!quiet && (sirens -= dt) <= 0f) { sirens = 2.6f; Sound(siren ??= Sounds.Alarm(), 0.12f); }
            }
            if (brood != null)
            {
                brood.Tick(feet, vigour > 0f && !scripted, false, dt);
                var o = brood.Aimed(feet, orbit, 26f, 50f) ?? brood.Nearest(feet, 14f);
                if (o != null && vigour > 0f) { barred = true; folk.Duel(o.Name, o.health / o.most, 1f, vigour / MostVigour, 1f, o.at + new Vector3(0f, 1.9f * o.size, 0f), false, o.does == Brood.Does.Claws && o.time < 0.3f, o.does == Brood.Does.Reels, view, 0, 0); folk.Hold(Weapon_, Mathf.CeilToInt(vigour), Mathf.RoundToInt(MostVigour)); folk.Rest(Mathf.Max(0, brood.Left - 1)); }
                else if (barred) { barred = false; folk.EndDuel(); }
                if (brood.Left == 0 && brood.all.TrueForAll(b => b.time > 1.2f) && !DeckClear(deck)) Cleared_();
            }
            if (scripted || airborne || Pocketed || vigour <= 0f || ui.SheetOpen) { ui.Prompt(null); return; }
            string offer = null;
            System.Action does = null;
            if ((decks.lift - Flat(feet)).magnitude < 2.2f || (decks.landing - Flat(feet)).magnitude < 1.6f)
            {
                offer = "Take the lift";
                does = () => { if (DeckClear(deck)) LiftSheet(); else ui.Notice("THE LIFT IS LOCKED", "NOT WITH THEM ON THIS DECK", 2.6f, "Clear it first"); };
            }
            else if (moored != Mooring.Space && decks.Find("ramp") is Decks.Place ramp && ramp.deck == deck && (ramp.at - Flat(feet)).magnitude < 1.7f) { offer = "Back out by the ramp"; does = () => StartCoroutine(Unboards(false)); }
            ui.Prompt(offer);
            if (keys_used && does != null) { ui.Prompt(null); does(); }
        }
        /// <summary>The key for whatever is offered was pressed in this frame.</summary>
        bool keys_used;

        void Cleared_()
        {
            int step = Climb_().IndexOf(deck);
            save.station.broodDecks = Mathf.Max(save.station.broodDecks, step + 1);
            folk.EndDuel(); barred = false;
            Snapshot();
            if (save.station.broodDecks >= decks.Count) { StartCoroutine(Retakes()); return; }
            Sound(ping, 0.5f, 0.9f);
            Teach(220f + 60f * step);
            ui.Notice($"DECK {deck}  \u00b7  {decks[deck].name.ToUpperInvariant()}", "CLEAR", 3.4f, "The lift goes on to the next deck");
        }

        /// <summary>They have brought them down. They wake by the lift, and those that are left are where they were.</summary>
        IEnumerator Drops_aboard()
        {
            scripted = true;
            folk.EndDuel(); barred = false;
            walker.Calm();
            for (float t = 0f; t < 1.7f; t += Time.deltaTime) { walker.collapse = Mathf.Clamp01(t / 1.1f); black = Mathf.Clamp01((t - 0.8f) / 0.8f); ui.Black = black; yield return null; if (decks == null) yield break; }
            black = 1f; ui.Black = 1f;
            walker.collapse = 0f;
            vigour = MostVigour;
            Onto_(deck, "lift");
            going = Vector2.zero;
            for (float t = 0f; t < 0.5f; t += Time.deltaTime) { ui.Black = black = 1f; yield return null; if (decks == null) yield break; }
            scripted = false;
            ui.Notice("YOU CAME ROUND BY THE LIFT", "THEY ARE STILL HERE", 3.4f, "The carapace rifle is the only thing that hurts them");
            for (; black > 0f; black = Mathf.MoveTowards(black, 0f, Time.deltaTime / 0.6f)) { ui.Black = black; yield return null; if (decks == null) yield break; }
        }

        // ------------------------------------------------------------ and she is theirs again

        /// <summary>He stands where he came in, while he says it.</summary>
        void Stands_aboard(float dt)
        {
            var to = Flat(feet) - Flat(captiveAt);
            captive.ground = captiveAt; captive.yaw = captiveYaw = Direction(to); captive.pace = 0f;
            captive.Pose(dt);
        }

        IEnumerator Retakes()
        {
            if (retaking) yield break;
            retaking = true;
            // The dust has to settle first
            for (float t = 0f; t < 1.2f; t += Time.deltaTime) yield return null;
            scripted = true;
            skipped_ = false;
            doing = Doing.Delves;
            ui.Prompt(null);
            ui.Letterbox(true);
            brood?.Remove(); brood = null;
            Sound(ping, 0.6f, 0.7f);
            ui.Notice(Ship.name.ToUpperInvariant(), "SHE IS YOURS AGAIN", 4f, "");
            walker.Calm();
            for (float t = 0f; t < 3.2f; t += Time.deltaTime) { Still_(); Watched(t); yield return null; if (decks == null) yield break; }
            yield return Darkly(false);
            if (decks == null) yield break;
            // Every lamp is on again, and somebody comes in from outside
            skipped_ = false;
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.4f)) { ui.Black = black; Still_(); yield return null; }
            if (alarm_ != null) Destroy(alarm_.gameObject);
            alarm_ = null;
            Lit_();
            foreach (var l in rooms.GetComponentsInChildren<Light>()) l.intensity /= 0.28f;
            captive = PrologueActor.Cast("Darius Ancin", CompanionFile.Get("darius").Look(catalog), catalog, inside);
            captiveAt = Vector3.zero;
            float most = -1f;
            for (int i = 0; i < 16; i++)
            {
                var p = decks.Inside(deck, feet + Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward * 2.1f, 0.4f);
                float far = (p - feet).magnitude;
                if (far > most && far < 2.4f && decks.Clear(deck, Flat(feet), Flat(p))) { most = far; captiveAt = p; }
            }
            if (most < 0f) captiveAt = decks.Inside(deck, feet + Vector3.forward * 1.4f, 0.3f);
            facing = Direction(Flat(captiveAt) - Flat(feet));
            walker.Wield(null);
            for (float t = 0f; t < 0.4f; t += Time.deltaTime) { Still_(); Watched(0f); yield return null; }
            for (; black > 0f; black = Mathf.MoveTowards(black, 0f, Time.deltaTime / 0.7f)) { ui.Black = black; Still_(); Speaker_(0f); yield return null; }
            folk.Skip(true);
            foreach (var line in Gaol.Pledges)
            {
                if (skipped_) break;
                yield return Utters("DARIUS ANCIN", line.text, line.at, captive, Speaker_);
                if (decks == null) yield break;
            }
            // Wherever he is: he always listens in
            if (!skipped_ && Faction.Get(Faction.Nox).there(save.station)) yield return Utters("SILAS BRENNAN", Gaol.Silas.text, Gaol.Silas.at, null, Watched);
            if (decks == null) yield break;
            folk.Hush();
            folk.Skip(false);
            save.station.jewelRetaken = true;
            var pledged = diplomacy?.Pledge() ?? new List<string>();
            Told_("jewel.retaken", 3000f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.4f)) { ui.Black = black; yield return null; }
            Destroy(captive.gameObject);
            captive = null;
            if (party != null) party.Absent = false;
            Musters();
            Onto_(deck, "lift");
            Snapshot();
            retaking = false;
            scripted = false;
            ui.Letterbox(false);
            Sound(warp, 0.5f, 0.7f);
            ui.Notice($"PUPPETS OF {diplomacy?.Realm.ToUpperInvariant() ?? "YOURS"}", string.Join("  \u00b7  ", pledged.Select(p => p.ToUpperInvariant())), 7f, "Darius Ancin leads the Federation again, under you. Whenever you declare a war, both of them come.\nTo be continued");
            yield return null;
            doing = Doing.Walks;
            StartCoroutine(Dreams_(16f));
        }
        bool retaking;

        /// <summary>
        /// "The Catharsis Are Here" is the song of their bosses, in the user's words: Tajiri, Taravesh, Draven, those of Xonexi, and the Darius Ancin of New
        /// London; and of residents who are sworn to them and jump on the player. Not of their guards, nor of what was aboard the Nostra. The other bosses
        /// are still to come: they belong in this list.
        /// </summary>
        bool Theirs_()
        {
            bool now = !leaving && (cave != null && cave.tower != CaraxTower.Floors && (cave.house || cave.nest || cave.pinnacle) && Fights || ambush.On && ambush.Side == Cause.Catharsis);
            AudioDirector.Instance?.Catharsis(now);
            return now;
        }

        /// <summary>The camera on the player, somewhere on a deck where there is room for it.</summary>
        void Watched(float t) => Films_deck(feet + new Vector3(0f, 1.45f, 0f), Quaternion.Euler(0f, facing + 24f, 0f) * new Vector3(0f, 0.15f, 2.3f - 0.05f * t));
        void Speaker_(float t) => Films_deck(captiveAt + new Vector3(0f, 1.50f, 0f), Quaternion.Euler(0f, captiveYaw + 26f, 0f) * new Vector3(0f, 0.08f, 1.9f - 0.03f * t));
        void Films_deck(Vector3 at, Vector3 off)
        {
            var eye = Vector3.Lerp(at, at + off, decks.Sees(deck, at, at + off));
            view.transform.SetPositionAndRotation(inside.TransformPoint(eye), Quaternion.LookRotation(inside.TransformPoint(at) - inside.TransformPoint(eye)));
            view.fieldOfView = 42f;
            walker.Body.gameObject.SetActive(true);
        }
    }
}
