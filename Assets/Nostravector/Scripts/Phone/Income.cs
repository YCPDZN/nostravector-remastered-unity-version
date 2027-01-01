using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>An application for the universal basic income, and what has come of it. Kept in the phone.</summary>
    [Serializable]
    public class Claim
    {
        public enum Stage { None, Sent, Paid }
        public Stage stage;
        /// <summary>Seconds of play until somebody decides, or until the next payment.</summary>
        public float left;
        public int number, payments, total;
        /// <summary>What they wrote into the form.</summary>
        public string job = "", owns = "";
        /// <summary>They have been told that nothing comes while they are at war with whoever pays.</summary>
        public bool stopped;
        /// <summary>The letters they have had of the hundred. None comes twice before all of them have come.</summary>
        public List<int> heard = new List<int>();
        /// <summary>Darius Ancin claims it as well: how many letters there have been about it while he was President, and in exile, and how many payments ago the last one was.</summary>
        public int president, exile, since;
        /// <summary>He has lost Earth, as far as the office knows, and the seconds until it hears of anything else.</summary>
        public bool ousted;
        public float rumour;
    }

    /// <summary>
    /// The benefits system: one button on the phone, a short form, a decision, and then money for as long as anybody wants it. It is universal, so everybody gets it, in every chapter. Whoever
    /// governs Earth pays: the Federation, the Terran Empire, or in the end the player. Nobody is paid by a state they are at war with.
    /// </summary>
    public static class Income
    {
        public const string Id = "benefits";
        public const int Sum = 1000;
        /// <summary>Seconds of play from one payment to the next, and until the form has been read.</summary>
        public const float Every = 600f, Reading = 90f;

        public static readonly string[] Jobs = { "Wanderer", "Between jobs", "Saving the galaxy", "Scientist", "It is complicated" };
        public static readonly string[] Owned = { "Nothing", "One spacesuit", "A starship", "A planet", "I would rather not say" };

        public static Claim Of(ExpeditionSave save) => save.phone.income ??= new Claim();
        public static string Number(Claim c) => $"UBI-{c.number:00000}";

        // ------------------------------------------------------------ who pays

        static string Ruler(ExpeditionSave save)
        {
            var s = save.space?.state;
            if (s?.empires != null && s.empires.Exists(e => e.kind == "terran")) return Diplomacy.Terran;
            return s?.treaties != null && s.treaties.Exists(t => t.with == "sol" && t.terms is Terms.Destroyed or Terms.Subjugated or Terms.Crushed) ? "" : "sol";
        }
        /// <summary>The player holds Earth, and pays it to themselves.</summary>
        public static bool Own(ExpeditionSave save) => Ruler(save).Length == 0;
        public static string Payer(ExpeditionSave save) => Ruler(save) switch { "" => Diplomacy.Named(save), "sol" => "Human Federation of Sol", _ => "The Terran Empire" };
        /// <summary>The same inside a sentence.</summary>
        static string They(ExpeditionSave save) { string by = Payer(save); return by.StartsWith("The ", StringComparison.Ordinal) ? "the " + by.Substring(4) : Ruler(save) == "sol" ? "the " + by : by; }
        public static bool Barred(ExpeditionSave save) { string by = Ruler(save); return by.Length > 0 && save.space?.state?.wars != null && save.space.state.wars.Exists(w => w.with == by && !w.won); }

        public static Contact Office(ExpeditionSave save) => new Contact { kind = Contact.Kind.Service, id = Id, name = "Basic Income Office", about = Payer(save), colour = Palette.Ember };
        /// <summary>They are in the list of people once there is something to write about.</summary>
        public static bool Known(ExpeditionSave save) => Of(save).stage != Claim.Stage.None || save.phone.threads.Exists(t => t.id == Id && t.texts.Count > 0);

        // ------------------------------------------------------------ the form

        /// <returns>What the office writes back at once.</returns>
        public static string Apply(ExpeditionSave save, string job, string owns)
        {
            var c = Of(save);
            if (c.stage != Claim.Stage.None) return null;
            c.stage = Claim.Stage.Sent;
            c.left = Reading;
            c.job = job; c.owns = owns;
            c.stopped = false;
            if (c.number == 0) c.number = UnityEngine.Random.Range(10000, 99999);
            return $"Thank you for your application for universal basic income. Your number is {Number(c)}. You are number 1 in the queue. A decision takes up to two minutes.";
        }

        public static string Stop(ExpeditionSave save)
        {
            var c = Of(save);
            if (c.stage == Claim.Stage.None) return "There is nothing to stop. You do not receive a basic income. You could, though.";
            c.stage = Claim.Stage.None;
            return "We have stopped your payments. Nobody has ever asked us to do that before. You can apply again at any time.";
        }

        static string Approved(ExpeditionSave save, Claim c)
        {
            string job = c.job switch
            {
                "Between jobs" => "You wrote that you are between jobs. So is everybody, if you wait long enough.", "Saving the galaxy" => "Under occupation you wrote \u201csaving the galaxy\u201d. We have filed you under self-employed.",
                "Scientist" => "You wrote that you are a scientist. We are sorry to hear that.", "It is complicated" => "Under occupation you wrote that it is complicated. We did not ask any further.", _ => "You wrote that you are a wanderer. We have put down \u201cno fixed address\u201d."
            };
            string owns = c.owns switch
            {
                "Nothing" => "You own nothing, which made the form very short.", "A starship" => "You own a starship. That does not matter: it is universal.", "A planet" => "You own a planet. We have read that line three times. It is still universal.",
                "I would rather not say" => "You would rather not say what you own. Neither would we.", _ => "You own one spacesuit. Please keep it clean."
            };
            string first = c.payments == 0 ? "The first payment is on its way." : "You have had it before, so the next payment comes at the usual time.";
            return $"Your application {Number(c)} is APPROVED. {job} {owns} From now on you get {Sum:N0} credits every {Every / 60f:0} minutes. {first}{(Own(save) ? " You govern Earth, so you are paying this yourself. Thank you, and you are welcome." : "")}";
        }

        // ------------------------------------------------------------ a letter with every payment

        [Serializable] class Letter { public string text = "", need = ""; public int from, to; }
        [Serializable] class Himself { public string[] president = new string[0], exile = new string[0], back = new string[0]; }
        [Serializable] class Book { public Letter[] letters = new Letter[0], president = new Letter[0], exile = new Letter[0], back = new Letter[0]; public Himself darius = new Himself(); }
        static Book book;
        static Book Lines => book ??= JsonUtility.FromJson<Book>(Resources.Load<TextAsset>("IncomeLines").text);
        public static int Letters => Lines.letters.Length;

        static int Worlds(ExpeditionSave save) => save.space?.state?.worlds?.Count ?? 0;
        static bool Fits(ExpeditionSave save, Letter l) => save.chapter >= l.from && (l.to == 0 || save.chapter <= l.to) && l.need switch
        {
            "slept" => save.station?.timeSkip == true, "worlds" => Worlds(save) > 1, "own" => Own(save), "peers" => save.station?.usurper != true, _ => true
        };
        static string Filled(ExpeditionSave save, string text)
        {
            var c = Of(save);
            return text.Replace("{name}", Speech.Name(save.look.callsign)).Replace("{job}", c.job).Replace("{owns}", c.owns).Replace("{total}", c.total.ToString("N0")).Replace("{number}", Number(c)).Replace("{worlds}", $"{Worlds(save)} worlds");
        }

        static string Next(ExpeditionSave save, Claim c)
        {
            var left = new List<int>();
            for (int go = 0; go < 2 && left.Count == 0; go++)
            {
                if (go == 1) c.heard.Clear();
                for (int i = 0; i < Lines.letters.Length; i++) if (!c.heard.Contains(i) && Fits(save, Lines.letters[i])) left.Add(i);
            }
            int which = left[UnityEngine.Random.Range(0, left.Count)];
            c.heard.Add(which);
            return Filled(save, Lines.letters[which].text);
        }

        // ------------------------------------------------------------ and Darius Ancin

        /// <summary>He is alive, and it is really him: not before Chapter III, and not in Chapter IV, when somebody else wears his face.</summary>
        static bool Lives(ExpeditionSave save) => save.chapter is 3 or >= 5 && save.station?.usurper != true && save.station?.slain?.Contains("darius") != true;
        static bool Ousted(ExpeditionSave save) => Ruler(save) == Diplomacy.Terran;
        /// <summary>For the page on the phone: who else gets it. Null while he does not.</summary>
        public static string Also(ExpeditionSave save) { var c = Of(save); return !Lives(save) || c.president + c.exile == 0 ? null : c.ousted ? "Darius Ancin, President in exile" : "Darius Ancin, President"; }

        static string Said(string[] lines, int which) => which < lines.Length && lines[which].Length > 0 ? lines[which] : null;
        /// <summary>The next thing that the office has to say about him, and what he says himself.</summary>
        static string Gossip(Claim c, out string himself)
        {
            himself = null;
            var about = c.ousted ? Lines.exile : Lines.president;
            int at = c.ousted ? c.exile : c.president;
            if (at >= about.Length) return null;
            himself = Said(c.ousted ? Lines.darius.exile : Lines.darius.president, at);
            if (c.ousted) c.exile++; else c.president++;
            c.since = 0;
            return about[at].text;
        }

        /// <summary>Somebody wrote to the office.</summary>
        public static string Reply(ExpeditionSave save, string words)
        {
            string said = words.Trim();
            if (said.Equals("stop", StringComparison.OrdinalIgnoreCase)) return Stop(save);
            var c = Of(save);
            if (said.IndexOf("who", StringComparison.OrdinalIgnoreCase) >= 0) return $"This is the Basic Income Office of {They(save)}. We give money to people. It is a good job.";
            return c.stage switch
            {
                Claim.Stage.Sent => $"Your application {Number(c)} is being read. Please do not write to us while we are reading it.",
                Claim.Stage.Paid when Barred(save) => "You are at war with us. Your payments go on once that is over.",
                Claim.Stage.Paid => $"Your next payment comes in {Minutes(c.left)}. So far you have had {c.total:N0} credits. Write STOP if that is too much for you.",
                _ => "You do not receive a basic income. Open your phone and press \u201cApply for universal basic income\u201d."
            };
        }
        public static string Minutes(float seconds) => seconds < 60f ? "less than a minute" : $"{Mathf.CeilToInt(seconds / 60f)} minutes";

        // ------------------------------------------------------------ every frame

        /// <summary>The clock of the office. It only runs while somebody plays.</summary>
        /// <param name="letter">What they write, or null.</param>
        /// <returns>The credits that have just come in, 0 for none.</returns>
        /// <param name="ancin">What Darius Ancin writes about his own, or null. Only those who have his number hear of it.</param>
        public static int Tick(ExpeditionSave save, float dt, out string letter, out string ancin)
        {
            letter = ancin = null;
            var c = Of(save);
            if (c.stage == Claim.Stage.None) return 0;
            if (c.stage == Claim.Stage.Paid && Barred(save) != c.stopped)
            {
                c.stopped = !c.stopped;
                letter = c.stopped ? $"You are at war with {They(save)}. We have stopped your payments for as long as that lasts. It is nothing personal. It is a form." : "The war is over, and your payments go on. We have kept your form.";
            }
            // What has become of him gets about quickly
            if (c.stage == Claim.Stage.Paid && letter == null && Lives(save) && Ousted(save) != c.ousted)
            {
                if ((c.rumour += dt) > 45f)
                {
                    c.rumour = 0f;
                    c.ousted = !c.ousted;
                    if (c.ousted) letter = Gossip(c, out ancin);
                    else if (c.exile > 0) { letter = Lines.back[0].text; ancin = Said(Lines.darius.back, 0); }
                }
            }
            else c.rumour = 0f;
            if (c.stopped || (c.left -= dt) > 0f) return 0;
            if (c.stage == Claim.Stage.Sent)
            {
                c.stage = Claim.Stage.Paid;
                letter = Approved(save, c);
                c.left = Every;
                // Whoever stops and applies again does not get more out of it
                return c.payments == 0 ? Pays(save, c) : 0;
            }
            c.left = Every;
            int came = Pays(save, c);
            if (letter == null && ++c.since >= 3 && Lives(save)) letter = Gossip(c, out ancin);
            letter ??= Next(save, c);
            return came;
        }

        static int Pays(ExpeditionSave save, Claim c)
        {
            (save.space ??= new SpaceSave()).credits += Sum;
            c.payments++;
            c.total += Sum;
            return Sum;
        }
    }
}
