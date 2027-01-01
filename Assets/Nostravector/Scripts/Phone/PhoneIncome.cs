using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>The button for the universal basic income on the home screen of the phone, and the page behind it: a form, and then what has come of it. The rules are in Income.cs.</summary>
    public partial class PhoneView
    {
        /// <summary>Whose phone it is. Without a save there is no such button.</summary>
        public ExpeditionSave Whose;
        /// <summary>Somebody has applied, or wants no more of it. The office writes back.</summary>
        public Action<string> Claimed = _ => { };
        const string Asks = "Apply for universal basic income";
        string job = Income.Jobs[0], owns = Income.Owned[1];

        /// <summary>On the home screen, below the apps.</summary>
        /// <returns>What keeps the words on it up to date.</returns>
        Action IncomeKey()
        {
            if (Whose == null) return () => { };
            var key = new PhoneKey("wide wide--income", () => Go(new Stop { page = Page.Income }), "income");
            key.Add(new Glyph("coin", "wide__glyph"));
            var text = Line("wide__text");
            key.Add(text);
            page.Add(key);
            return () =>
            {
                var c = Income.Of(Whose);
                key.EnableInClassList("wide--calm", c.stage != Claim.Stage.None);
                text.text = c.stage == Claim.Stage.None ? Asks : c.stage == Claim.Stage.Sent ? "Your application is being read" : Income.Barred(Whose) ? "Basic income: stopped by a war" : $"Basic income: next in {Income.Minutes(c.left)}";
            };
        }

        void Benefits()
        {
            var c = Income.Of(Whose);
            Title("Basic income", Income.Payer(Whose));
            var list = Scroll();
            var stage = c.stage;
            Label Fact(string label) { list.Add(Line("phone__group", label)); var value = Line("income__value"); list.Add(value); return value; }
            PhoneKey Wide(string text, Action chosen, string style)
            {
                var key = new PhoneKey("wide " + style, chosen, "income.go");
                key.Add(Line("wide__text", text));
                page.Add(key);
                return key;
            }

            if (stage == Claim.Stage.None)
            {
                list.Add(Line("phone__note phone__note--left", $"{Income.Sum:N0} credits every {Income.Every / 60f:0} minutes that you play, for everybody. Nobody is turned down. There is still a form."));
                Fact("WHO APPLIES").text = Speech.Name(Whose.look.callsign);
                var choices = new List<(PhoneKey key, Func<bool> on)>();
                void Again() { foreach (var (key, on) in choices) key.EnableInClassList("is-chosen", on()); }
                void Picks(string label, string[] what, Func<string> now, Action<string> set)
                {
                    list.Add(Line("phone__group", label));
                    var picks = Box("picks picks--under");
                    list.Add(picks);
                    foreach (string w in what)
                    {
                        string one = w;
                        var chip = Chip(one, () => { set(one); Again(); });
                        picks.Add(chip);
                        choices.Add((chip, () => now() == one));
                    }
                }
                Picks("WHAT DO YOU DO?", Income.Jobs, () => job, w => job = w);
                Picks("WHAT DO YOU OWN?", Income.Owned, () => owns, w => owns = w);
                Again();
                Wide(Asks, () => { string back = Income.Apply(Whose, job, owns); if (back == null) return; Claimed(back); Build(); }, "wide--income wide--foot").first = true;
                return;
            }

            Fact("APPLICATION").text = Income.Number(c);
            var status = Fact("STATUS");
            var next = Fact(stage == Claim.Stage.Sent ? "DECISION" : "NEXT PAYMENT");
            var total = stage == Claim.Stage.Paid ? Fact("PAID SO FAR") : null;
            var purse = stage == Claim.Stage.Paid ? Fact("YOUR CREDITS") : null;
            string also = Income.Also(Whose);
            if (stage == Claim.Stage.Paid && also != null) Fact("ALSO CLAIMING").text = also;
            if (Chapter() < 3) list.Add(Line("phone__note phone__note--left", "There is nothing here that costs credits. They wait for you until you have a ship."));
            if (stage == Claim.Stage.Paid) Wide("Stop the payments", () => { Claimed(Income.Stop(Whose)); Build(); }, "wide--calm wide--foot");
            refresh = () =>
            {
                if (c.stage != stage || Income.Also(Whose) != also) { Build(); return; }
                bool barred = Income.Barred(Whose);
                status.text = stage == Claim.Stage.Sent ? "Somebody is reading it" : barred ? "Stopped, because you are at war with them" : Income.Own(Whose) ? "Approved. You are paying it yourself" : "Approved";
                next.text = barred && stage == Claim.Stage.Paid ? "When the war is over" : $"In {Income.Minutes(c.left)}";
                if (total != null) total.text = $"{c.total:N0} credits";
                if (purse != null) purse.text = $"{(Whose.space?.credits ?? 0):N0} credits";
            };
        }
    }
}
