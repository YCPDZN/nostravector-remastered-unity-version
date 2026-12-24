using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// NostraTube on the phone: the front page, a video with everything people write under it, the player's own channel, and the camera.
    /// Everybody else's channel has a page as well, and the leaders of the galaxy stand at the very top. What there is to watch and who says what about it is in Tube.cs.
    /// </summary>
    public partial class PhoneView
    {
        static readonly Color Tint = Items.Hex(0xFF5A4F);
        /// <summary>What is filmed: three moments, and the player says when.</summary>
        static readonly string[] Takes = { "TAKE 1  \u00b7  THE ENTRANCE", "TAKE 2  \u00b7  THE FUNNY BIT", "TAKE 3  \u00b7  THE ENDING" };
        static readonly string[] Cutting = { "Cutting out the bit where you sneezed\u2026", "Adding a sound effect\u2026", "Adding the same sound effect again\u2026", "Uploading over one bar of signal\u2026" };

        /// <summary>The picture of a video in a frame that keeps its shape.</summary>
        static FilmReel Reel(VisualElement parent, string style)
        {
            var box = Box("film");
            box.AddToClassList(style);
            var reel = new FilmReel();
            box.Add(reel);
            box.RegisterCallback<GeometryChangedEvent>(e => { if (Mathf.Abs(e.newRect.width * 0.5625f - e.newRect.height) > 0.6f) box.style.height = e.newRect.width * 0.5625f; });
            parent.Add(box);
            return reel;
        }

        /// <summary>The leaders are known by their face, and everybody else by a letter.</summary>
        Avatar Known(string channel, Color colour, string size) => new Avatar(channel, colour, size, null, tube.LeaderOf(channel) is Leader l ? Resources.Load<Texture2D>("Stars/" + l.id + ".face") : null);

        static string Clock(float seconds) => $"{(int)seconds / 60}:{(int)seconds % 60:00}";
        static string Tally(double views, DateTime at) => $"{Tube.Count(views, "view", "views")}  \u00b7  {Tube.Ago(at, Now)}";
        static double Seen(Film f) => f.clip != null ? Tube.Views(f.clip, Now) : f.views;

        /// <summary>The three tabs below NostraTube.</summary>
        void Tabs(Page now)
        {
            void Tab(string glyph, string text, Page to, string style = "")
            {
                var tab = new PhoneKey("tab " + style, () => { if (Here.page != to) Instead(new Stop { page = to }); }, "tab." + text);
                tab.EnableInClassList("is-chosen", now == to);
                tab.Add(new Glyph(glyph));
                tab.Add(Line("tab__text", text));
                if (to == Page.Channel) { var badge = Line("badge"); Badge(badge, now == to ? 0 : tube.News(Now)); tab.Add(badge); }
                foot.Add(tab);
            }
            Tab("house", "Home", Page.Tube);
            Tab("camera", "Create", Page.Create, "tab--make");
            Tab("person", "You", Page.Channel);
        }

        // ------------------------------------------------------------ the front page

        void Feed()
        {
            head.Add(Round("back", "phone__back", Back, "back"));
            head.Add(new Glyph("tube", "tube__sign"));
            head.Add(Line("tube__name", "NostraTube"));
            var list = Scroll();
            // The page stays as it is while it is open, so nothing slips away from under a finger.
            var films = tube.Page(Now);
            var last = tube.Own.clips.LastOrDefault();
            if (last != null && (Now - new DateTime(last.at, DateTimeKind.Utc)).TotalMinutes < 30) films.Insert(0, tube.Of(last));
            Leaders(list);
            bool first = true;
            foreach (var f in films) { var card = FilmCard(f); card.first = first; first = false; list.Add(card); }
            list.Add(Line("phone__note", "You have reached the end of NostraTube. Go outside. It\u2019s right there."));
            Tabs(Page.Tube);
        }

        /// <summary>One row with everybody who rules something. It slides sideways.</summary>
        void Leaders(VisualElement list)
        {
            list.Add(Line("phone__group", "THE LEADERS"));
            var row = new ScrollView(ScrollViewMode.Horizontal) { focusable = false, verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden, mouseWheelScrollSize = 0f };
            row.AddToClassList("leaders");
            foreach (var l in tube.Leaders)
            {
                string channel = l.channel;
                var key = new PhoneKey("leader", () => Go(new Stop { page = Page.Other, id = channel }), "leader." + l.id);
                key.RegisterCallback<FocusInEvent>(_ => row.ScrollTo(key));
                key.Add(Known(channel, l.colour, "avatar--leader"));
                key.Add(Line("leader__name", channel));
                key.EnableInClassList("is-followed", tube.Follows(channel));
                row.Add(key);
            }
            list.Add(row);
        }

        PhoneKey FilmCard(Film f)
        {
            var card = new PhoneKey("video", () => Go(new Stop { page = Page.Watch, film = f }), "video." + f.id);
            var reel = Reel(card, "film--card");
            reel.Show(f, false);
            reel.parent.Add(Line("film__length", Clock(f.Length)));
            var under = Box("video__under");
            under.Add(Known(f.channel, f.suit, "avatar--small"));
            var text = Box("video__text");
            text.Add(Line("video__title", f.title));
            text.Add(Line("video__about", $"{f.channel}  \u00b7  {Tally(Seen(f), f.at)}"));
            under.Add(text);
            card.Add(under);
            return card;
        }

        // ------------------------------------------------------------ a video

        bool playing;

        void Watch()
        {
            var f = Here.film;
            bool own = f.clip != null;
            Title(own ? "Your video" : f.channel);
            var screen = new PhoneKey("screen-key", null, "screen") { first = true };
            page.Add(screen);
            var reel = Reel(screen, "film--big");
            reel.Show(f, true);
            reel.Sounded += s => Sounded?.Invoke(s);
            var caption = Line("film__caption");
            reel.parent.Add(caption);
            var pause = Box("film__pause");
            pause.Add(new Glyph("play"));
            reel.parent.Add(pause);
            var track = Box("film__track");
            var done = Box("film__done");
            track.Add(done);
            reel.parent.Add(track);
            var end = Box("film__end");
            reel.parent.Add(end);
            float length = f.Length, at = 0f;
            playing = true;
            void Again() { at = 0f; playing = true; end.Clear(); end.EnableInClassList("is-on", false); reel.Show(f, true); FocusSoon("screen"); }
            void Over()
            {
                playing = false;
                end.EnableInClassList("is-on", true);
                bool held = Held == "screen";
                var again = new PhoneKey("after", Again, "again"); again.Add(new Glyph("again")); again.Add(Line("after__text", "Again")); end.Add(again);
                var next = Next(f);
                if (next != null)
                {
                    var on = new PhoneKey("after", () => Instead(new Stop { page = Page.Watch, film = next }), "next");
                    on.Add(new Glyph("next")); on.Add(Line("after__text", "Next")); end.Add(on);
                }
                if (held) FocusSoon("again");
            }
            screen.Chosen = () => { if (at >= length) Again(); else playing = !playing; };
            frame = dt =>
            {
                pause.EnableInClassList("is-on", !playing && at < length);
                if (!playing) return;
                reel.Tick(dt);
                at += dt;
                float t = at;
                int i = 0;
                while (i < f.captions.Length - 1 && t > Film.Stay(f.captions[i])) t -= Film.Stay(f.captions[i++]);
                if (f.captions.Length > 0 && caption.text != f.captions[i]) caption.text = f.captions[i];
                done.style.width = Length.Percent(Mathf.Clamp01(at / length) * 100f);
                if (at >= length) Over();
            };

            var list = Scroll();
            list.Add(Line("watch__title", f.title));
            var tally = Line("watch__tally");
            list.Add(tally);

            var bar = Box("watch__bar");
            list.Add(bar);
            if (!own)
            {
                if (tube.On(f.channel, Now).Count > 0)
                {
                    var whose = new PhoneKey("whose", () => Go(new Stop { page = Page.Other, id = f.channel }), "channel");
                    whose.Add(Known(f.channel, f.suit, "avatar--small"));
                    whose.Add(Line("watch__channel", f.channel));
                    bar.Add(whose);
                }
                else
                {
                    bar.Add(Known(f.channel, f.suit, "avatar--small"));
                    bar.Add(Line("watch__channel", f.channel));
                }
                bar.Add(Follow(f.channel));
            }
            else
            {
                bar.Add(new Avatar(tube.Name, tube.Suit, "avatar--small"));
                bar.Add(Line("watch__channel", Tube.Opened(f.clip.place) + (f.clip.with.Length > 0 ? $"  \u00b7  with {f.clip.with}" : "")));
                bool sure = false;
                var away = Chip("Delete", null, "delete");
                away.Chosen = () =>
                {
                    if (!sure) { sure = true; ((Label)away[0]).text = "Really delete it?"; return; }
                    tube.Remove(f.clip);
                    Changed?.Invoke();
                    Back();
                };
                bar.Add(away);
            }

            var votes = Box("watch__votes");
            list.Add(votes);
            var (up, ups) = Vote(votes, "up"); var (down, downs) = Vote(votes, "down");
            void Count()
            {
                tally.text = Tally(Seen(f), f.at) + (own && f.clip.viral && Tube.Views(f.clip, Now) > 200 ? "  \u00b7  IT\u2019S GOING VIRAL" : "");
                bool liked = tube.Liked(f), disliked = tube.Disliked(f);
                ups.text = Tube.Short((own ? Tube.Likes(f.clip, Now) : Math.Floor(f.views * 0.061)) + (liked ? 1 : 0));
                downs.text = Tube.Short((own ? Tube.Dislikes(f.clip, Now) : Math.Floor(f.views * 0.008)) + (disliked ? 1 : 0));
                up.EnableInClassList("is-chosen", liked); down.EnableInClassList("is-chosen", disliked);
            }
            up.Chosen = () => { tube.Vote(f, true); AudioDirector.Instance?.Play(Cue.Adjust); Count(); };
            down.Chosen = () => { tube.Vote(f, false); AudioDirector.Instance?.Play(Cue.Adjust); Count(); };

            var title = Line("watch__heading");
            list.Add(title);
            var line = Box("write write--under");
            var field = Field("write__field", 120, "Add a comment");
            var send = Round("send", "write__send", null, "send");
            line.Add(field); line.Add(send);
            var remarks = Box("remarks");
            string before = null;
            void Write(string words)
            {
                words = words.Trim();
                if (words.Length == 0) return;
                tube.Write(f, words, Now);
                AudioDirector.Instance?.Play(Cue.Adjust);
                refresh();
            }
            if (!own)
            {
                list.Add(line);
                void Written() { string words = field.value; field.SetValueWithoutNotify(""); Write(words); }
                send.Chosen = Written;
                OnEnter(field, Written);
                var quick = Box("picks picks--under");
                quick.Add(Chip("Say something nice", () => Write(tube.Quick("nice"))));
                quick.Add(Chip("Be first", () => Write(tube.Quick("first"))));
                quick.Add(Chip("Troll them", () => Write(tube.Quick("rude"))));
                list.Add(quick);
            }
            list.Add(remarks);
            refresh = () =>
            {
                Count();
                var now = Now;
                if (own)
                {
                    var under = tube.Under(f.clip, now);
                    if (f.clip.seen < under.Count) f.clip.seen = under.Count;
                    string state = under.Count + "|" + string.Join("|", f.clip.answers.Select(a => a.index + (a.at <= now.Ticks ? "+" : "-")));
                    if (state == before) return;
                    before = state;
                    string held = Held;
                    title.text = under.Count == 0 ? "No comments yet. This is the good part." : under.Count == 1 ? "1 COMMENT" : $"{under.Count} COMMENTS";
                    remarks.Clear();
                    foreach (var r in Enumerable.Reverse(under)) remarks.Add(Remark(f.clip, r, now));
                    if (held != null) FocusSoon(held);
                    return;
                }
                var mine = tube.Written(f).OrderByDescending(r => r.at).ToList();
                string s = string.Join("|", mine.Select(r => r.at + (r.at <= now.Ticks ? "+" : "-")));
                if (s == before) return;
                before = s;
                title.text = $"{Tube.Short(f.remarks.Length + mine.Count + Math.Floor(f.views * 0.0021))} COMMENTS";
                remarks.Clear();
                foreach (var r in mine)
                {
                    var (box, text) = Comment(tube.Name, tube.Suit, r.words, "you");
                    if (r.at <= now.Ticks) text.Add(Nested(r.who, r.back));
                    remarks.Add(box);
                }
                foreach (var r in f.remarks) remarks.Add(Comment(r.who, tube.LeaderOf(r.who)?.colour ?? FaceOf(r.who), r.words, tube.LeaderOf(r.who) != null ? "leader" : r.kind).box);
            };
        }

        /// <summary>The key that subscribes to somebody, or stops it.</summary>
        PhoneKey Follow(string channel, Action after = null)
        {
            var follow = Chip("", null, "follow");
            void Say() { bool on = tube.Follows(channel); ((Label)follow[0]).text = on ? "Subscribed" : "Subscribe"; follow.EnableInClassList("is-chosen", on); }
            follow.AddToClassList("chip-key--loud");
            follow.Chosen = () => { tube.Follow(channel); AudioDirector.Instance?.Play(Cue.Confirm); Say(); after?.Invoke(); };
            Say();
            return follow;
        }

        /// <summary>What to watch after this one: with a leader there is always more of them.</summary>
        Film Next(Film f)
        {
            var films = f.star.Length > 0 ? tube.On(f.channel, Now) : tube.Page(Now);
            return films[(films.FindIndex(o => o.id == f.id) + 1) % films.Count];
        }

        static (PhoneKey, Label) Vote(VisualElement parent, string glyph)
        {
            var key = new PhoneKey("vote", null, glyph);
            key.Add(new Glyph(glyph));
            var count = Line("vote__count");
            key.Add(count);
            parent.Add(key);
            return (key, count);
        }

        // ------------------------------------------------------------ comments

        static Color FaceOf(string who) => Color.HSVToRGB(Residents.Hash(who + "|face"), 0.45f, 0.85f);

        static string Tag(string kind) => kind switch { "leader" => "VERIFIED", "troll" => "TROLL", "hater" => "HATER", "bot" => "BOT", "nigel" => "TOP HATER", "you" => "YOU", _ => "" };

        (VisualElement box, VisualElement text) Comment(string who, Color colour, string words, string kind)
        {
            var box = Box("remark");
            box.Add(Known(who, colour, "avatar--tiny"));
            var text = Box("remark__text");
            var top = Box("remark__top");
            top.Add(Line("remark__who", who));
            string tag = Tag(kind);
            if (tag.Length > 0) { var label = Line("remark__tag", tag); label.AddToClassList("remark__tag--" + kind); top.Add(label); }
            text.Add(top);
            text.Add(Line("remark__words", words));
            box.Add(text);
            return (box, text);
        }

        static VisualElement Nested(string who, string words)
        {
            var box = Box("remark__nested");
            box.Add(Line("remark__who", who));
            box.Add(Line("remark__words", words));
            return box;
        }

        /// <summary>One comment under the player's own video, with what can be answered to it.</summary>
        VisualElement Remark(Clip clip, Remark r, DateTime now)
        {
            if (r.answer?.how == Reply.Hide) return Line("remark__hidden", $"You have hidden what {r.who} thinks.");
            var (box, text) = Comment(r.who, FaceOf(r.who), r.words, r.kind);
            if (r.answer != null)
            {
                text.Add(Nested(tube.Name, r.answer.said));
                if (r.answer.back.Length > 0 && r.answer.at <= now.Ticks) text.Add(Nested(r.who, r.answer.back));
                return box;
            }
            var row = Box("remark__answers");
            foreach (var how in Tube.Options(r.kind))
                row.Add(Chip(how switch { Reply.Kind => "Be kind", Reply.Clap => "Clap back", Reply.Thanks => "Thank them", _ => "Hide" }, () =>
                {
                    tube.Respond(clip, r, how, Now);
                    AudioDirector.Instance?.Play(how == Reply.Hide ? Cue.Back : Cue.Confirm);
                    Changed?.Invoke();
                    refresh();
                }, $"answer.{r.index}.{how}"));
            text.Add(row);
            return box;
        }

        // ------------------------------------------------------------ somebody else's channel

        void Theirs()
        {
            string channel = Here.id;
            var leader = tube.LeaderOf(channel);
            var films = tube.On(channel, Now);
            Title(channel);
            var list = Scroll();
            var top = Box("channel");
            top.Add(Known(channel, leader?.colour ?? (films.Count > 0 ? films[0].suit : FaceOf(channel)), "avatar--big"));
            var text = Box("channel__text");
            text.Add(Line("channel__name", channel));
            var fans = Line("channel__fans");
            text.Add(fans);
            text.Add(Line("channel__views", $"{Tube.Count(films.Sum(f => f.views), "view", "views")} in all"));
            top.Add(text);
            list.Add(top);
            void Count() => fans.text = Tube.Count(tube.Followers(channel), "subscriber", "subscribers");
            Count();
            if (leader != null) list.Add(Line("phone__note phone__note--left", leader.about));
            var bar = Box("watch__bar");
            bar.Add(Follow(channel, () => { Count(); Changed?.Invoke(); }));
            list.Add(bar);
            list.Add(Line("phone__group", films.Count == 1 ? "1 VIDEO" : $"{films.Count} VIDEOS"));
            bool first = true;
            foreach (var f in films) { var card = FilmCard(f); card.first = first; first = false; list.Add(card); }
        }

        // ------------------------------------------------------------ the player's channel

        void Mine()
        {
            Title("Your channel");
            var list = Scroll();
            var top = Box("channel");
            top.Add(new Avatar(tube.Name, tube.Suit, "avatar--big"));
            var text = Box("channel__text");
            text.Add(Line("channel__name", tube.Name));
            var subscribers = Line("channel__fans"); var views = Line("channel__views");
            text.Add(subscribers); text.Add(views);
            top.Add(text);
            list.Add(top);

            var prizes = Box("prizes");
            for (int i = 0; i < Tube.Awards.Length; i++)
            {
                var prize = Box("prize");
                prize.EnableInClassList("is-on", i < tube.Own.awards);
                prize.AddToClassList("prize--" + (i + 1));
                prize.Add(new Glyph("penguin", "prize__bird"));
                prize.Add(Line("prize__name", Tube.Short(Tube.Awards[i].subscribers)));
                prizes.Add(prize);
            }
            list.Add(prizes);
            var track = Box("prizes__track"); var gone = Box("prizes__done"); track.Add(gone);
            list.Add(track);
            var goal = Line("prizes__goal");
            list.Add(goal);

            var make = new PhoneKey("wide", () => Instead(new Stop { page = Page.Create }), "make") { first = true };
            make.Add(new Glyph("camera")); make.Add(Line("wide__text", tube.Own.clips.Count == 0 ? "Make your first video" : "Make a video"));
            list.Add(make);

            var rows = new List<(Clip clip, Label numbers, Label votes, Label badge)>();
            foreach (var c in Enumerable.Reverse(tube.Own.clips))
            {
                var row = new PhoneKey("clip", () => Go(new Stop { page = Page.Watch, film = tube.Of(c) }), "clip." + c.id);
                Reel(row, "film--small").Show(tube.Of(c), false);
                var about = Box("clip__text");
                about.Add(Line("clip__title", c.title));
                var numbers = Line("clip__numbers");
                about.Add(numbers);
                var votes = Line("clip__numbers");
                about.Add(votes);
                row.Add(about);
                var badge = Line("badge");
                row.Add(badge);
                list.Add(row);
                rows.Add((c, numbers, votes, badge));
            }
            if (rows.Count == 0) list.Add(Line("phone__note", "Your channel is empty. So were the great ones, once. Fans, trolls and haters will find you as soon as there is something to look at."));
            Tabs(Page.Channel);
            refresh = () =>
            {
                var now = Now;
                int fans = tube.Subscribers(now);
                subscribers.text = Tube.Count(fans, "subscriber", "subscribers");
                views.text = $"{Tube.Count(tube.Watched(now), "view", "views")} in all";
                int next = tube.Own.awards;
                bool all = next >= Tube.Awards.Length;
                int from = next > 0 ? Tube.Awards[next - 1].subscribers : 0;
                gone.style.width = Length.Percent(all ? 100f : Mathf.Clamp01((fans - from) / (float)(Tube.Awards[next].subscribers - from)) * 100f);
                goal.text = all ? "You have every penguin there is." : $"{Tube.Awards[next].name} at {Tube.Awards[next].subscribers.ToString("N0", CultureInfo.InvariantCulture)} subscribers";
                foreach (var (c, numbers, votes, badge) in rows)
                {
                    numbers.text = Tally(Tube.Views(c, now), new DateTime(c.at, DateTimeKind.Utc));
                    votes.text = $"{Tube.Short(Tube.Likes(c, now))} liked it, {Tube.Short(Tube.Dislikes(c, now))} did not";
                    Badge(badge, Math.Max(0, Tube.Comments(c, now) - c.seen));
                }
            };
        }

        // ------------------------------------------------------------ a new video

        FilmKind about;
        string with = "", named = "";
        bool bait, ownWords;

        void Create()
        {
            Title("New video");
            var list = Scroll();
            about ??= tube.Kinds[0];
            var near = Cast();
            if (!near.Contains(with)) with = "";
            string place = Spot().place;
            void Idea() { named = tube.Idea(about, bait, with.Length > 0 ? with : "my camera", place, named); ownWords = false; }
            if (named.Length == 0) Idea();

            var reel = Reel(list, "film--create");
            list.Add(Line("phone__group", "TITLE"));
            var field = Field("words--wide", 80, "Give it a title"); list.Add(field);
            field.RegisterValueChangedCallback(e => { named = e.newValue; ownWords = named.Trim().Length > 0; });
            var ideas = Box("picks picks--under picks--idea"); list.Add(ideas);
            list.Add(Line("phone__group", "WHAT"));
            var kinds = Box("picks picks--under"); list.Add(kinds);
            var note = Line("phone__note phone__note--left"); list.Add(note);
            list.Add(Line("phone__group", "WHO"));
            var people = Box("picks picks--under"); list.Add(people);
            list.Add(Line("phone__group", "HOW"));
            var ways = Box("picks picks--under"); list.Add(ways);
            var warning = Line("phone__note phone__note--left"); list.Add(warning);

            var choices = new List<(PhoneKey key, Func<bool> on)>();
            void Choice(VisualElement parent, string text, Func<bool> on, Action set, bool first = false)
            {
                var chip = Chip(text, () => { set(); if (!ownWords) Idea(); Again(); });
                chip.first = first;
                parent.Add(chip);
                choices.Add((chip, on));
            }
            foreach (var k in tube.Kinds) Choice(kinds, k.name, () => about == k, () => about = k, k == about);
            Choice(people, "Just me", () => with.Length == 0, () => with = "");
            foreach (string n in near.Take(5)) Choice(people, "With " + n, () => with == n, () => with = n);
            Choice(ways, "Honest", () => !bait, () => bait = false);
            Choice(ways, "Clickbait", () => bait, () => bait = true);
            ideas.Add(Chip("Another idea", () => { Idea(); Again(); }));

            var start = new PhoneKey("wide wide--record", null, "record");
            start.Add(Box("record__dot"));
            var say = Line("wide__text", "Record"); start.Add(say);
            page.Add(start);
            start.Chosen = () => { if (named.Trim().Length == 0) Idea(); Instead(new Stop { page = Page.Record }); };

            void Again()
            {
                foreach (var (key, on) in choices) key.EnableInClassList("is-chosen", on());
                note.text = about.about;
                warning.text = bait ? "More people click on it. More of them are angry about it." : "Fewer views, and people who come back.";
                field.SetValueWithoutNotify(named);
                reel.Show(Picture(place), false);
            }
            Again();
            Tabs(Page.Create);
            refresh = () =>
            {
                double minutes = tube.Charging(Now);
                start.Dead = minutes > 0;
                say.text = minutes > 0 ? $"The camera is charging  {Clock((float)Math.Ceiling(minutes * 60.0))}" : "Record";
            };
        }

        /// <summary>What the camera sees.</summary>
        Film Picture(string place) => tube.Shooting(about, with, place, with.Length > 0 ? FaceOf(with) : Palette.Signal);

        /// <summary>
        /// Comedy is timing: a mark runs to and fro, and the closer it is to the middle of the bright part when the player calls, the
        /// better the take. Three takes make a video.
        /// </summary>
        void Record()
        {
            var (place, spot) = Spot();
            Title("Recording");
            var stage = Box("record"); page.Add(stage);
            var reel = Reel(stage, "film--big");
            reel.Show(Picture(place), true);
            reel.Sounded += s => Sounded?.Invoke(s);
            var light = Box("record__light"); light.Add(Box("record__dot")); light.Add(Line("record__rec", "REC")); reel.parent.Add(light);
            var time = Line("record__time"); reel.parent.Add(time);
            stage.Add(Line("record__title", named));
            var take = Line("record__take"); stage.Add(take);
            var track = Box("record__track"); stage.Add(track);
            var good = Box("record__good"); track.Add(good);
            var best = Box("record__best"); good.Add(best);
            var mark = Box("record__mark"); track.Add(mark);
            var verdict = Line("record__verdict", "Press when the mark is in the bright part."); stage.Add(verdict);
            var marks = Box("record__marks"); stage.Add(marks);
            var stars = new List<VisualElement>();
            foreach (string _ in Takes) { var s = Box("record__star"); marks.Add(s); stars.Add(s); }
            var key = new PhoneKey("wide wide--record", null, "action") { first = true };
            var word = Line("wide__text", "ACTION!"); key.Add(word);
            page.Add(key);

            int shot = 0, line = -1;
            float run = 0f, phase = 0f, middle = 0.5f, half = 0.17f, sum = 0f, rest = 0f, cut = 0f;
            bool posted = false;
            void Set()
            {
                take.text = Takes[shot];
                middle = UnityEngine.Random.Range(0.3f, 0.7f);
                half = 0.17f - shot * 0.03f;
                phase = UnityEngine.Random.value;
                good.style.left = Length.Percent((middle - half) * 100f);
                good.style.width = Length.Percent(half * 200f);
                key.Dead = false;
            }
            float At() => Mathf.PingPong(phase, 1f);
            void Action()
            {
                if (rest > 0f || shot >= Takes.Length) return;
                float off = Mathf.Abs(At() - middle) / half, worth = off < 0.34f ? 1f : off < 1f ? 0.72f : off < 1.8f ? 0.38f : 0.08f;
                sum += worth;
                verdict.text = worth >= 1f ? "PERFECT! Nobody will believe that was real." : worth > 0.7f ? "Good one!" : worth > 0.3f ? "Close enough. It\u2019ll look better with music." : "CUT! The camera was pointing at your boots.";
                verdict.EnableInClassList("is-good", worth > 0.7f);
                stars[shot].AddToClassList(worth >= 1f ? "is-best" : worth > 0.7f ? "is-good" : worth > 0.3f ? "is-fair" : "is-bad");
                AudioDirector.Instance?.Play(worth > 0.7f ? Cue.Confirm : Cue.Back);
                rest = 1.1f;
                key.Dead = true;
                shot++;
            }
            key.Chosen = Action;
            Set();
            frame = dt =>
            {
                reel.Tick(dt);
                run += dt;
                time.text = Clock(run);
                light.style.opacity = Mathf.Repeat(run, 1f) < 0.6f ? 1f : 0.25f;
                if (shot < Takes.Length && rest <= 0f)
                {
                    phase += dt * (0.62f + shot * 0.2f) * (GameSettings.ReducedMotion ? 0.6f : 1f);
                    mark.style.left = Length.Percent(At() * 100f);
                    if (Keyboard.current?.spaceKey.wasPressedThisFrame == true) Action();       // what anybody presses first
                    return;
                }
                if (rest > 0f)
                {
                    rest -= dt;
                    if (rest <= 0f && shot < Takes.Length) { Set(); FocusSoon("action"); }
                    if (rest > 0f || shot < Takes.Length) return;
                    key.style.display = DisplayStyle.None;
                    best.style.display = mark.style.display = DisplayStyle.None;
                    good.style.left = 0f;
                    take.text = "THAT\u2019S A WRAP";
                }
                // Cutting it together and putting it up.
                cut += dt;
                int now = Mathf.Min((int)(cut / 0.75f), Cutting.Length - 1);
                if (now != line) { line = now; verdict.text = Cutting[line]; verdict.EnableInClassList("is-good", false); }
                good.style.width = Length.Percent(Mathf.Clamp01(cut / (Cutting.Length * 0.75f)) * 100f);
                if (cut < Cutting.Length * 0.75f || posted) return;
                posted = true;
                var clip = tube.Post(about, named.Trim(), bait, with, place, spot, sum / Takes.Length, Now);
                named = "";
                ownWords = false;
                Posted?.Invoke(clip);
                Changed?.Invoke();
                Instead(new Stop { page = Page.Channel });
                Go(new Stop { page = Page.Watch, film = tube.Of(clip) });
            };
        }
    }
}
