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
    /// P: the Nostraphone. It is held up on the right while the world goes on beside it. This half has the phone itself, its home screen
    /// and the messages; NostraTube is in PhoneTube.cs the journal in PhoneJournal.cs and the star map in PhoneStars.cs. It only shows things. Who can be
    /// written to and what they answer is up to the director, in Frontier/Calls.cs.
    /// </summary>
    public partial class PhoneView
    {
        enum Page { Home, People, Chat, Pages, Entry, Album, Photo, Finder, Stars, Income, Tube, Watch, Channel, Other, Create, Record }

        class Stop
        {
            public Page page;
            public string id;
            public Film film;
            public JournalPage entry;
            public Vector2 scrolled;
        }

        /// <summary>Seconds between two looks at the clock, for everything that changes on its own.</summary>
        const float Often = 0.3f;
        const int Listed = 60, Longest = 140;
        static readonly string[] ToMates = { "Follow me", "Go and dig", "Go exploring", "Wait at the base", "Build a house", "Take a walk", "How are you?", "Tell me a joke", "Seen my video?" };
        static readonly string[] ToPeople = { "Hello!", "Help me with my house!", "What are you up to?", "Where are you?", "Tell me a joke", "Seen my video?", "Who are your friends?", "You\u2019re the best", "Let\u2019s meet up" };
        static readonly string[] ToNetwork = { "HELP", "STOP", "Who is this?" };

        // ------------------------------------------------------------ what it asks of the world

        readonly Handset phone;
        readonly Tube tube;
        readonly Action closed;
        /// <summary>Everybody the player can write to.</summary>
        public Func<List<Contact>> People = () => new List<Contact>();
        public Action<Contact, string> Send;
        /// <summary>Who stands near enough to be in a video.</summary>
        public Func<List<string>> Cast = () => new List<string>();
        /// <summary>Where a video would be filmed: in words, and for whether anybody has filmed there yet.</summary>
        public Func<(string place, string spot)> Spot = () => (Residents.Antarctica, "");
        public Action<Clip> Posted;
        /// <summary>A sound in a video.</summary>
        public Action<string> Sounded;
        /// <summary>Something is worth writing down.</summary>
        public Action Changed;

        // ------------------------------------------------------------ the phone

        readonly VisualElement cover = new VisualElement(), device = Box("phone"), head = Box("phone__head"), page = Box("phone__page"), foot = Box("phone__foot"), banner = Box("phone__banner"), chip = Box("ringing");
        readonly Label clock = Line("phone__clock"), chipText = Line("ringing__text");
        readonly List<Stop> trail = new List<Stop>();
        ScrollView scroll;
        /// <summary>What the page that is open does every so often, and in every frame.</summary>
        Action refresh;
        Action<float> frame;
        float since, bannerFor;
        int changedAt = -10, turnedAt = -10;
        bool touched;

        public bool Open { get; private set; }
        /// <summary>The press that opened or closed it must not count twice.</summary>
        public bool JustChanged => Time.frameCount - changedAt < 3;
        /// <summary>The keyboard is for a message.</summary>
        public bool Writing => Open && cover.focusController?.focusedElement is VisualElement e && (e is TextField || e.GetFirstAncestorOfType<TextField>() != null);
        /// <summary>A video plays, or one is being made.</summary>
        public bool Loud => Open && trail.Count > 0 && (Here.page == Page.Watch && playing || Here.page == Page.Record);
        /// <summary>Whose messages are on the screen.</summary>
        public string Reading => Open && Here.page == Page.Chat ? Here.id : null;
        Stop Here => trail[trail.Count - 1];
        static DateTime Now => DateTime.UtcNow;

        public PhoneView(VisualElement root, Handset phone, Tube tube, Action closed)
        {
            this.phone = phone; this.tube = tube; this.closed = closed;
            // The style sheets may sit on the screen beside this rather than on the root above it.
            foreach (var other in root.Children())
                for (int i = 0; i < other.styleSheets.count; i++)
                {
                    if (!cover.styleSheets.Contains(other.styleSheets[i])) cover.styleSheets.Add(other.styleSheets[i]);
                    if (!chip.styleSheets.Contains(other.styleSheets[i])) chip.styleSheets.Add(other.styleSheets[i]);
                }
            chip.Add(new Glyph("phone", "ringing__glyph"));
            chip.Add(chipText);
            var p = Line("hints__key", Keymap.Cap("P"));
            p.userData = "P";
            chip.Add(p);
            root.Add(chip);

            cover.AddToClassList("phone-cover");
            cover.focusable = true;
            cover.Add(device);
            device.pickingMode = PickingMode.Position;
            var glass = Box("phone__glass");
            device.Add(glass);
            var status = Box("phone__status");
            status.Add(clock);
            status.Add(Line("phone__carrier", "Nostracom"));
            status.Add(new Glyph("mast", "phone__sign"));
            status.Add(new Glyph("battery", "phone__sign"));
            glass.Add(status);
            glass.Add(head);
            glass.Add(page);
            glass.Add(foot);
            var bar = new PhoneKey("phone__bar", GoHome, "bar");
            bar.Add(Box("phone__pill"));
            glass.Add(bar);
            glass.Add(banner);
            cover.style.display = DisplayStyle.None;
            root.Add(cover);

            // Beside the phone is the world. Pressing on it puts the phone away.
            cover.RegisterCallback<ClickEvent>(e => { if (e.target == cover && !JustChanged) Close(); });
            cover.RegisterCallback<PointerDownEvent>(_ => touched = true, TrickleDown.TrickleDown);
            cover.RegisterCallback<NavigationMoveEvent>(e =>
            {
                e.StopPropagation();
                cover.focusController.IgnoreEvent(e);
                if (Writing && !Pushed) return;     // W, A, S and D are letters now
                touched = false;
                Step(e.direction);
            }, TrickleDown.TrickleDown);
            cover.RegisterCallback<NavigationSubmitEvent>(e => { if (Writing) { e.StopPropagation(); cover.focusController.IgnoreEvent(e); } }, TrickleDown.TrickleDown);
            cover.RegisterCallback<NavigationCancelEvent>(e => { e.StopPropagation(); Back(); }, TrickleDown.TrickleDown);
        }

        public void Show()
        {
            if (Open) return;
            Open = true;
            touched = false;
            changedAt = Time.frameCount;
            cover.style.display = DisplayStyle.Flex;
            Around(false);
            trail.Clear();
            banner.EnableInClassList("is-on", false);
            Go(new Stop { page = Page.Home });
            cover.schedule.Execute(() => device.EnableInClassList("is-up", Open)).StartingIn(20);
        }

        public void Close()
        {
            if (!Open) return;
            Leave();
            Open = false;
            changedAt = Time.frameCount;
            (cover.focusController?.focusedElement as VisualElement)?.Blur();
            cover.style.display = DisplayStyle.None;
            device.EnableInClassList("is-up", false);
            page.Clear();
            refresh = null;
            frame = null;
            // Whoever stood in the studio goes home, and the pictures go back into the album.
            FilmStage.Strike();
            Album.Close();
            Around(true);
            Changed?.Invoke();
            closed();
        }

        /// <summary>One step back: out of the line that is being written, to the page before, or into the pocket.</summary>
        public void Back()
        {
            if (!Open || JustChanged || Time.frameCount == turnedAt) return;
            turnedAt = Time.frameCount;
            if (Writing) { (cover.focusController.focusedElement as VisualElement)?.Blur(); FocusSoon(null); return; }
            if (trail.Count < 2) { Close(); return; }
            Leave();
            trail.RemoveAt(trail.Count - 1);
            Build();
        }

        void GoHome()
        {
            if (Here.page == Page.Home) { if (!JustChanged) Close(); return; }
            Leave();
            trail.Clear();
            Go(new Stop { page = Page.Home });
        }

        void Go(Stop to)
        {
            if (trail.Count > 0) Leave();
            trail.Add(to);
            Build();
        }

        /// <summary>Another page in the place of this one, for the tabs at the bottom.</summary>
        void Instead(Stop to)
        {
            Leave();
            trail.RemoveAt(trail.Count - 1);
            trail.Add(to);
            Build();
        }

        void Leave()
        {
            turnedAt = Time.frameCount;
            if (scroll != null) Here.scrolled = scroll.scrollOffset;
            playing = false;
            if (Here.page == Page.Finder) Finder.Shut();
            if (Here.page == Page.Entry) Tidy();
            hanging.Clear();
        }

        void Build()
        {
            head.Clear();
            page.Clear();
            foot.Clear();
            scroll = null;
            refresh = null;
            frame = null;
            since = 0f;
            head.style.display = Here.page == Page.Home ? DisplayStyle.None : DisplayStyle.Flex;
            device.EnableInClassList("phone--tube", Here.page >= Page.Tube);
            switch (Here.page)
            {
                case Page.Home: Home(); break;
                case Page.People: Contacts(); break;
                case Page.Chat: Chat(); break;
                case Page.Tube: Feed(); break;
                case Page.Watch: Watch(); break;
                case Page.Channel: Mine(); break;
                case Page.Other: Theirs(); break;
                case Page.Pages: Pages(); break;
                case Page.Entry: Entry(); break;
                case Page.Album: Pictures(); break;
                case Page.Photo: OnePhoto(); break;
                case Page.Finder: TakePicture(); break;
                case Page.Stars: Stars(); break;
                case Page.Income: Benefits(); break;
                case Page.Create: Create(); break;
                case Page.Record: Record(); break;
            }
            foot.style.display = foot.childCount > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            refresh?.Invoke();
            if (scroll != null && Here.page != Page.Chat) { var to = Here.scrolled; var view = scroll; view.schedule.Execute(() => view.scrollOffset = to).StartingIn(20); }
            FocusSoon(null);
        }

        // An element that was built a moment ago can only take the focus after the next layout. A finger and a mouse need no mark on a key,
        // but something has to have the focus, or nobody hears the key that goes back.
        void FocusSoon(string key)
        {
            if (Mobile.On || touched) { if (!Writing) cover.Focus(); return; }
            cover.schedule.Execute(() =>
            {
                if (!Open || Writing) return;
                var keys = Keys();
                (keys.Find(k => key != null && k is PhoneKey p && p.key == key) ?? keys.Find(First) ?? keys.FirstOrDefault())?.Focus();
            }).StartingIn(20);
        }

        /// <summary>Everything else on the screen steps aside while the phone is up, except the world.</summary>
        void Around(bool on)
        {
            foreach (var other in cover.parent.Children())
                if (other != cover) other.style.opacity = on ? new StyleFloat(StyleKeyword.Null) : 0f;
        }

        // ------------------------------------------------------------ keyboard and gamepad

        /// <summary>Everything on the page that can be chosen, the lines to write in as well.</summary>
        List<VisualElement> Keys() => device.Query<VisualElement>().Where(e => (e is PhoneKey k && k.focusable && !k.Dead || e is TextField) && e.worldBound.width > 1f && e.worldBound.height > 1f).ToList();
        static bool First(VisualElement e) => e is PhoneKey k && k.first;
        /// <summary>A gamepad has no letters, so it always means the way.</summary>
        static bool Pushed => Gamepad.current != null && (Gamepad.current.dpad.ReadValue().sqrMagnitude > 0.1f || Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.1f);

        /// <summary>To the nearest key that lies that way.</summary>
        void Step(NavigationMoveEvent.Direction direction)
        {
            var way = direction switch
            {
                NavigationMoveEvent.Direction.Up => new Vector2(0f, -1f), NavigationMoveEvent.Direction.Down => new Vector2(0f, 1f),
                NavigationMoveEvent.Direction.Left => new Vector2(-1f, 0f), NavigationMoveEvent.Direction.Right => new Vector2(1f, 0f), _ => Vector2.zero
            };
            var keys = Keys();
            if (keys.Count == 0) return;
            var from = cover.focusController.focusedElement as VisualElement;
            if (from != null && !(from is TextField)) from = (VisualElement)from.GetFirstAncestorOfType<TextField>() ?? from;
            if (from == null || !keys.Contains(from)) { (keys.Find(First) ?? keys[0]).Focus(); return; }
            if (way == Vector2.zero)
            {
                int step = direction == NavigationMoveEvent.Direction.Previous ? -1 : direction == NavigationMoveEvent.Direction.Next ? 1 : 0;
                Reach(keys[(keys.IndexOf(from) + step + keys.Count) % keys.Count]);
                return;
            }
            VisualElement best = null;
            float least = float.MaxValue;
            var a = from.worldBound;
            foreach (var k in keys)
            {
                if (k == from) continue;
                var b = k.worldBound;
                bool upright = way.x == 0f;
                float along = upright ? (b.center.y - a.center.y) * way.y : (b.center.x - a.center.x) * way.x;
                if (along < 4f) continue;
                // A key that is as wide as the page lies straight below everything.
                float aside = upright ? Mathf.Max(0f, Mathf.Max(b.xMin - a.center.x, a.center.x - b.xMax)) : Mathf.Max(0f, Mathf.Max(b.yMin - a.center.y, a.center.y - b.yMax));
                if (!upright && aside > 30f) continue;
                float far = along + aside * 2.5f;
                if (far < least) { least = far; best = k; }
            }
            if (best != null) Reach(best);
        }

        void Reach(VisualElement key)
        {
            key.Focus();
            if (scroll != null && scroll.contentContainer.Contains(key)) scroll.ScrollTo(key);
        }

        // ------------------------------------------------------------ every frame

        /// <param name="quiet">Nothing else has the screen, so the phone in the pocket may show that somebody wrote.</param>
        public void Tick(float dt, bool quiet)
        {
            since -= dt;
            bool look = since <= 0f;
            if (look) since = Often;
            if (!Open)
            {
                if (!look && chip.ClassListContains("is-on") == false) return;
                int unread = quiet && !Mobile.On ? Unread : 0;
                chip.EnableInClassList("is-on", unread > 0);
                if (unread > 0) chipText.text = unread == 1 ? "1 new message" : $"{unread} new messages";
                return;
            }
            if (look)
            {
                clock.text = DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture);
                refresh?.Invoke();
            }
            if (bannerFor > 0f && (bannerFor -= dt) <= 0f) banner.EnableInClassList("is-on", false);
            frame?.Invoke(dt);
            // Clicking beside the keys drops the focus, and so does building the page anew.
            if (!JustChanged && cover.panel != null && cover.focusController.focusedElement == null && Time.frameCount - turnedAt > 4) FocusSoon(null);
        }

        public int Unread { get { long now = Now.Ticks; int count = 0; foreach (var t in phone.threads) count += t.Unread(now); return count; } }

        /// <summary>Something arrived while the player looks at another page.</summary>
        public void Drop(string who, string words, Color colour, string glyph, string thread = null)
        {
            if (!Open || Here.page == Page.Record) return;
            banner.Clear();
            var key = new PhoneKey("banner", () =>
            {
                banner.EnableInClassList("is-on", false);
                bannerFor = 0f;
                if (thread != null) Go(new Stop { page = Page.Chat, id = thread });
            }) { focusable = false };
            key.Add(new Avatar(who, colour, "avatar--small", glyph));
            var text = Box("banner__text");
            text.Add(Line("banner__who", who));
            text.Add(Line("banner__words", words));
            key.Add(text);
            banner.Add(key);
            banner.EnableInClassList("is-on", true);
            bannerFor = 4.5f;
        }

        // ------------------------------------------------------------ the home screen

        void Home()
        {
            var big = Line("home__clock");
            var day = Line("home__day");
            page.Add(big);
            page.Add(day);
            var apps = Box("home__apps");
            page.Add(apps);
            var (_, messages) = App(apps, "bubble", "Messages", "app--messages", () => Go(new Stop { page = Page.People }), true);
            var (_, videos) = App(apps, "tube", "NostraTube", "app--tube", () => Go(new Stop { page = Page.Tube }));
            App(apps, "camera", "Camera", "app--camera", () => Go(new Stop { page = Page.Create }));
            App(apps, "book", "Journal", "app--journal", () => Go(new Stop { page = Page.Pages }));
            App(apps, "spiral", "Star map", "app--stars", () => Go(new Stop { page = Page.Stars }));
            var income = IncomeKey();
            // On a small screen four cards are more than fit, so there they scroll.
            VisualElement news = Mobile.On ? Scroll("home__news") : Box("home__news");
            if (!Mobile.On) page.Add(news);
            string before = null;
            refresh = () =>
            {
                income();
                var now = DateTime.Now;
                big.text = now.ToString("HH:mm", CultureInfo.InvariantCulture);
                day.text = now.ToString("dddd d MMMM", CultureInfo.InvariantCulture);
                int unread = Unread, comments = tube.News(Now);
                Badge(messages, unread);
                Badge(videos, comments);
                long ticks = Now.Ticks;
                var waiting = phone.threads.Where(t => t.Unread(ticks) > 0).OrderByDescending(t => t.Latest(ticks).at).Take(3).ToList();
                string state = string.Join("|", waiting.Select(t => $"{t.id}{t.Latest(ticks).at}")) + comments;
                if (state == before) return;
                before = state;
                news.Clear();
                var people = waiting.Count > 0 ? People() : null;
                foreach (var t in waiting)
                {
                    var who = people.Find(c => c.id == t.id);
                    if (who == null) continue;
                    string id = t.id;
                    news.Add(Card(Face(who, "avatar--small"), who.name, t.Latest(ticks).words, () => Go(new Stop { page = Page.Chat, id = id }), "news." + id));
                }
                if (comments > 0) news.Add(Card(new Avatar("", Tint, "avatar--small", "tube"), "NostraTube", comments == 1 ? "Somebody has left a comment. Brace yourself." : $"{comments} new comments on your videos. Brace yourself.", () => { Go(new Stop { page = Page.Tube }); Instead(new Stop { page = Page.Channel }); }, "news.tube"));
                if (news.childCount == 0) news.Add(Line("home__calm", "Nothing new. Enjoy it while it lasts."));
            };
        }

        static (PhoneKey, Label) App(VisualElement parent, string glyph, string name, string style, Action chosen, bool first = false)
        {
            var app = new PhoneKey("app", chosen, "app." + name) { first = first };
            var tile = Box("app__tile");
            tile.AddToClassList(style);
            tile.Add(new Glyph(glyph, "app__glyph"));
            var badge = Line("badge");
            tile.Add(badge);
            app.Add(tile);
            app.Add(Line("app__name", name));
            parent.Add(app);
            return (app, badge);
        }

        static void Badge(Label badge, int count)
        {
            badge.text = count > 99 ? "99" : count.ToString();
            badge.EnableInClassList("is-on", count > 0);
        }

        static PhoneKey Card(VisualElement picture, string title, string words, Action chosen, string key)
        {
            var card = new PhoneKey("card", chosen, key);
            card.Add(picture);
            var text = Box("card__text");
            text.Add(Line("card__title", title));
            text.Add(Line("card__words", words));
            card.Add(text);
            return card;
        }

        // ------------------------------------------------------------ messages

        static VisualElement Face(Contact who, string style = "") => new Avatar(who.name, who.colour, style, who.kind == Contact.Kind.Service ? Sign(who.id) : null);
        /// <summary>What a service has in the place of a face.</summary>
        public static string Sign(string id) => id == Nostravector.Income.Id ? "coin" : "mast";

        void Contacts()
        {
            Title("Messages");
            string wanted = "";
            var search = Field("phone__search", 24, "Search");
            page.Add(search);
            var list = Scroll();
            string before = null;
            void Fill()
            {
                long now = Now.Ticks;
                var all = People();
                search.style.display = all.Count > 9 ? DisplayStyle.Flex : DisplayStyle.None;
                var found = all.Where(c => wanted.Length == 0 || c.name.IndexOf(wanted, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                var threads = phone.threads.Where(t => t.texts.Count > 0).ToDictionary(t => t.id);
                string state = wanted + "|" + string.Join("|", found.Select(c => c.id + c.about + (threads.TryGetValue(c.id, out var t) ? $"{t.Latest(now)?.at}.{t.Unread(now)}.{Typing(t, now)}" : "")));
                if (state == before) return;
                before = state;
                string held = Held;
                list.Clear();
                bool first = true;
                foreach (var kind in new[] { Contact.Kind.Companion, Contact.Kind.Friend, Contact.Kind.Resident, Contact.Kind.Service })
                {
                    var those = found.Where(c => c.kind == kind).OrderByDescending(c => threads.TryGetValue(c.id, out var t) ? t.Latest(now)?.at ?? 0 : 0).ToList();
                    if (those.Count == 0) continue;
                    list.Add(Line("phone__group", kind switch { Contact.Kind.Companion => "COMPANIONS", Contact.Kind.Friend => "FRIENDS", Contact.Kind.Resident => "RESIDENTS", _ => "NETWORK" }));
                    foreach (var c in those.Take(Listed)) { var row = Row(c, threads.TryGetValue(c.id, out var t) ? t : null, now); row.first = first; first = false; list.Add(row); }
                    if (those.Count > Listed) list.Add(Line("phone__note", $"And {those.Count - Listed} more. Search for them by name."));
                }
                if (wanted.Length > 0 && found.Count == 0) list.Add(Line("phone__note", "Nobody by that name has a phone."));
                else if (wanted.Length == 0 && !all.Exists(c => c.kind == Contact.Kind.Friend)) list.Add(Line("phone__note", "Anybody you talk to in a town or on the road may give you their number. Ask them."));
                if (held != null) FocusSoon(held);
            }
            search.RegisterValueChangedCallback(e => { wanted = e.newValue.Trim(); Fill(); });
            refresh = Fill;
        }

        PhoneKey Row(Contact c, Thread thread, long now)
        {
            var row = new PhoneKey("someone", () => Go(new Stop { page = Page.Chat, id = c.id }), "person." + c.id);
            row.Add(Face(c));
            var text = Box("someone__text");
            var top = Box("someone__top");
            top.Add(Line("someone__name", c.name));
            var last = thread?.Latest(now);
            if (last != null) top.Add(Line("someone__when", When(last.at)));
            text.Add(top);
            int unread = thread?.Unread(now) ?? 0;
            text.Add(Line("someone__words", thread != null && Typing(thread, now) ? "is typing\u2026" : last != null ? (last.mine ? "You: " : "") + last.words : c.about));
            row.Add(text);
            var badge = Line("badge");
            Badge(badge, unread);
            row.Add(badge);
            row.EnableInClassList("is-new", unread > 0);
            return row;
        }

        static string When(long at)
        {
            var then = new DateTime(at, DateTimeKind.Utc).ToLocalTime();
            var days = (DateTime.Now.Date - then.Date).TotalDays;
            return days < 1 ? then.ToString("HH:mm", CultureInfo.InvariantCulture) : days < 7 ? then.ToString("ddd", CultureInfo.InvariantCulture) : then.ToString("d MMM", CultureInfo.InvariantCulture);
        }

        /// <summary>Their next message is only seconds away.</summary>
        static bool Typing(Thread t, long now) => t.texts.Exists(m => !m.mine && m.at > now && m.at - now < 6 * TimeSpan.TicksPerSecond);

        void Chat()
        {
            var stop = Here;
            Contact Who() => People().Find(c => c.id == stop.id);
            var who = Who();
            if (who == null) { Title("Messages"); page.Add(Line("phone__note", "This number is no longer in use.")); return; }
            var thread = phone.With(who.id);
            var about = Title(who.name, who.about, Face(who, "avatar--small"));
            var list = Scroll("chat");
            // A phone has room for one row, which slides.
            VisualElement chips = Mobile.On ? new ScrollView(ScrollViewMode.Horizontal) { focusable = false, verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden } : Box("picks--all");
            chips.AddToClassList("picks");
            page.Add(chips);
            var options = who.kind == Contact.Kind.Companion ? ToMates : who.kind == Contact.Kind.Service ? ToNetwork : ToPeople;
            var line = Box("write");
            page.Add(line);
            var field = Field("write__field", Longest, "Message");
            line.Add(field);
            var send = Round("send", "write__send", null, "send");
            line.Add(send);
            var gone = Line("phone__note phone__note--gone", $"{who.name} cannot be reached any more.");
            page.Add(gone);
            void Living(bool alive)
            {
                chips.style.display = line.style.display = alive ? DisplayStyle.Flex : DisplayStyle.None;
                gone.style.display = alive ? DisplayStyle.None : DisplayStyle.Flex;
            }
            void Say(string words)
            {
                words = words.Trim();
                if (words.Length == 0) return;
                var now = Who();
                if (now == null || now.gone) return;
                thread.Add(true, words, Now.Ticks);
                AudioDirector.Instance?.Play(Cue.Adjust);
                Send?.Invoke(now, words);
                refresh();
            }
            foreach (string o in options) chips.Add(Chip(o, () => Say(o)));
            ((PhoneKey)chips[0]).first = true;
            void Written() { string words = field.value; field.SetValueWithoutNotify(""); Say(words); if (!Mobile.On) field.Focus(); }
            send.Chosen = Written;
            OnEnter(field, Written);

            string before = null;
            refresh = () =>
            {
                var now = Now.Ticks;
                var c = Who() ?? who;
                about.text = c.about;
                Living(!c.gone);
                bool typing = !c.gone && Typing(thread, now);
                var said = thread.texts.Where(t => t.at <= now).OrderBy(t => t.at).ToList();
                string state = $"{said.Count}.{(said.Count > 0 ? said[said.Count - 1].at : 0)}.{typing}";
                if (state == before) return;
                before = state;
                thread.readAt = now;
                list.Clear();
                if (said.Count == 0) list.Add(Line("phone__note", who.kind == Contact.Kind.Companion ? $"Text {who.name} to chat, or tell them what to do." : $"Say hello to {who.name}."));
                long last = 0;
                for (int i = 0; i < said.Count; i++)
                {
                    var t = said[i];
                    if (t.at - last > 15 * TimeSpan.TicksPerMinute) list.Add(Line("chat__when", Stamp(t.at)));
                    last = t.at;
                    var bubble = Line("bubble", t.words);
                    bubble.AddToClassList(t.mine ? "bubble--mine" : "bubble--theirs");
                    // More than one line: with a width of its own it is as tall as its words, and the last line stays inside
                    if (t.words.Length > 36) bubble.AddToClassList("bubble--long");
                    // Two in a row stand closer together.
                    if (i > 0 && said[i - 1].mine == t.mine) bubble.AddToClassList("bubble--more");
                    list.Add(bubble);
                }
                if (typing) { var dots = Line("bubble", "\u2026"); dots.AddToClassList("bubble--theirs"); dots.AddToClassList("bubble--typing"); list.Add(dots); }
                ToEnd();
            };
        }

        static string Stamp(long at)
        {
            var then = new DateTime(at, DateTimeKind.Utc).ToLocalTime();
            return then.Date == DateTime.Now.Date ? "Today " + then.ToString("HH:mm", CultureInfo.InvariantCulture) : then.ToString("ddd d MMM HH:mm", CultureInfo.InvariantCulture);
        }

        void ToEnd()
        {
            var view = scroll;
            view.schedule.Execute(() => view.scrollOffset = new Vector2(0f, Mathf.Max(0f, view.contentContainer.layout.height - view.contentViewport.layout.height))).StartingIn(20);
        }

        // ------------------------------------------------------------ pieces

        /// <summary>The name of the key that has the focus, if it is one of those that are built anew.</summary>
        string Held => (cover.focusController?.focusedElement as PhoneKey)?.key;

        /// <returns>The line under the title.</returns>
        Label Title(string text, string under = null, VisualElement picture = null)
        {
            head.Add(Round("back", "phone__back", Back, "back"));
            if (picture != null) head.Add(picture);
            var names = Box("phone__names");
            names.Add(Line("phone__title", text));
            var small = Line("phone__under", under ?? "");
            small.style.display = under != null ? DisplayStyle.Flex : DisplayStyle.None;
            names.Add(small);
            head.Add(names);
            return small;
        }

        ScrollView Scroll(string style = "")
        {
            scroll = new ScrollView(ScrollViewMode.Vertical) { focusable = false, mouseWheelScrollSize = 36f };
            scroll.AddToClassList("phone__scroll");
            if (style.Length > 0) scroll.AddToClassList(style);
            scroll.verticalScrollerVisibility = scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            page.Add(scroll);
            return scroll;
        }

        static PhoneKey Round(string glyph, string style, Action chosen, string key)
        {
            var round = new PhoneKey("round " + style, chosen, key);
            round.Add(new Glyph(glyph));
            return round;
        }

        static PhoneKey Chip(string text, Action chosen, string key = null)
        {
            var chip = new PhoneKey("chip-key", chosen, key ?? "chip." + text);
            chip.Add(Line("chip-key__text", text));
            return chip;
        }

        TextField Field(string style, int most, string hint)
        {
            var field = new TextField { maxLength = most };
            field.AddToClassList("words");
            field.AddToClassList(style);
            field.textEdition.placeholder = hint;
            field.textEdition.hidePlaceholderOnFocus = true;
            // The arrows that a single line has no use for lead out of it.
            field.RegisterCallback<KeyDownEvent>(e =>
            {
                if (e.keyCode != KeyCode.UpArrow && e.keyCode != KeyCode.DownArrow) return;
                e.StopPropagation();
                touched = false;
                Step(e.keyCode == KeyCode.UpArrow ? NavigationMoveEvent.Direction.Up : NavigationMoveEvent.Direction.Down);
            }, TrickleDown.TrickleDown);
            return field;
        }

        static void OnEnter(TextField field, Action done) =>
            field.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) { e.StopPropagation(); done(); } }, TrickleDown.TrickleDown);

        static VisualElement Box(string style)
        {
            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.AddToClassList(style);
            return box;
        }

        /// <summary>People write what they like, so nothing in it is markup.</summary>
        static Label Line(string style, string text = "")
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore, enableRichText = false };
            foreach (string s in style.Split(' ')) label.AddToClassList(s);
            return label;
        }
    }
}
