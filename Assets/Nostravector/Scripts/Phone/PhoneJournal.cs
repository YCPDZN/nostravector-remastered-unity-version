using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The journal on the phone: pages with a title, a place, a day and as many words and pictures as the player likes, the album, and the
    /// camera that fills it. Everything is kept while it is written.
    /// </summary>
    public partial class PhoneView
    {
        const int MostPages = 300, MostPhotos = 300, MostWords = 6000;
        static readonly string[] Blank =
        {
            "What happened today?", "Write it down before the snow covers it.", "Dear journal\u2026", "Start anywhere. Nobody else reads this."
        };

        Journal Diary => phone.journal ??= new Journal();

        /// <summary>The camera, which belongs to the world. Null where there is nothing to photograph.</summary>
        public Viewfinder Finder;

        static string Day(long at) => new DateTime(at, DateTimeKind.Utc).ToLocalTime().ToString("dddd d MMMM yyyy", CultureInfo.InvariantCulture);

        /// <summary>A picture that keeps its shape, however wide the page is.</summary>
        static VisualElement Print(string file, string style)
        {
            var box = Frame(style);
            Hang(box, Album.Get(file));
            return box;
        }

        /// <summary>The same in small, for a page full of them. They are hung up a few at a time, so that the page opens at once.</summary>
        VisualElement Small(string file, string style)
        {
            var box = Frame(style);
            hanging.Enqueue((box, file));
            frame = _ => { for (int i = 0; i < 4 && hanging.Count > 0; i++) { var (into, which) = hanging.Dequeue(); Hang(into, Album.Get(which, true)); } };
            return box;
        }
        readonly Queue<(VisualElement box, string file)> hanging = new Queue<(VisualElement, string)>();

        static void Hang(VisualElement box, Texture2D picture)
        {
            if (picture != null) box.style.backgroundImage = Background.FromTexture2D(picture);
            else box.Add(Line("print__gone", "This picture is lost."));
        }

        static VisualElement Frame(string style)
        {
            var box = Box("print");
            box.AddToClassList(style);
            box.RegisterCallback<GeometryChangedEvent>(e => { if (Mathf.Abs(e.newRect.width * 0.5625f - e.newRect.height) > 0.6f) box.style.height = e.newRect.width * 0.5625f; });
            return box;
        }

        // ------------------------------------------------------------ all of its pages

        void Pages()
        {
            Title("Journal", Diary.pages.Count == 0 ? "Empty, for now" : Diary.pages.Count == 1 ? "1 page" : $"{Diary.pages.Count} pages");
            var list = Scroll();
            var begin = new PhoneKey("wide wide--ink", () => Go(new Stop { page = Page.Entry, entry = Begin() }), "new") { first = true };
            begin.Add(new Glyph("pen")); begin.Add(Line("wide__text", "Write a new page"));
            list.Add(begin);
            var ways = Box("picks picks--under");
            if (Finder != null) ways.Add(Chip("Take a picture", () => Go(new Stop { page = Page.Finder }), "finder"));
            ways.Add(Chip(Diary.photos.Count == 0 ? "Album" : $"Album ({Diary.photos.Count})", () => Go(new Stop { page = Page.Album }), "album"));
            list.Add(ways);
            foreach (var p in Diary.pages.OrderByDescending(p => p.at))
            {
                var entry = p;
                var card = new PhoneKey("leaf", () => Go(new Stop { page = Page.Entry, entry = entry }), "page." + p.id);
                if (p.pictures.Count > 0) card.Add(Small(p.pictures[0], "print--leaf"));
                card.Add(Line("leaf__day", $"{Day(p.at)}  \u00b7  {p.place}"));
                card.Add(Line("leaf__title", p.title.Trim().Length > 0 ? p.title : "Untitled"));
                string words = p.words.Trim().Replace('\n', ' ');
                if (words.Length > 0) card.Add(Line("leaf__words", words.Length > 150 ? words.Substring(0, 148).TrimEnd() + "\u2026" : words));
                if (p.pictures.Count > 1) card.Add(Line("leaf__more", $"{p.pictures.Count} pictures"));
                list.Add(card);
            }
            if (Diary.pages.Count == 0) list.Add(Line("phone__note", "Somewhere to put what happened, and what it looked like. The place and the day are written down for you."));
        }

        /// <summary>A page that is left empty is thrown away again.</summary>
        JournalPage Begin(string picture = null)
        {
            var p = new JournalPage { id = Person.NewId(), at = Now.Ticks, place = Tube.Opened(Spot().place) };
            if (picture != null) p.pictures.Add(picture);
            Diary.pages.Add(p);
            if (Diary.pages.Count > MostPages) Diary.pages.Remove(Diary.pages.OrderBy(o => o.at).First());
            return p;
        }

        void Tidy() => Diary.pages.RemoveAll(p => p.Empty);

        // ------------------------------------------------------------ one page

        void Entry()
        {
            var p = Here.entry;
            // A page that was still empty when its first picture was fetched has been thrown away in the meantime.
            if (!Diary.pages.Contains(p)) Diary.pages.Add(p);
            Title("Journal", $"{Day(p.at)}  \u00b7  {p.place}");
            var list = Scroll();
            var title = Field("words--wide", 60, "Title");
            title.SetValueWithoutNotify(p.title);
            title.RegisterValueChangedCallback(e => p.title = e.newValue);
            list.Add(title);
            var words = new TextField { maxLength = MostWords, multiline = true };
            words.AddToClassList("words"); words.AddToClassList("words--page");
            words.textEdition.placeholder = Blank[(int)(Residents.Hash(p.id) * Blank.Length) % Blank.Length];
            words.SetValueWithoutNotify(p.words);
            words.RegisterValueChangedCallback(e => p.words = e.newValue);
            list.Add(words);

            var ways = Box("picks picks--under picks--idea");
            if (Finder != null) { var take = Chip("Take a picture", () => Go(new Stop { page = Page.Finder, entry = p }), "finder"); take.first = true; ways.Add(take); }
            if (Diary.photos.Count > 0) ways.Add(Chip("Add one from the album", () => Go(new Stop { page = Page.Album, entry = p }), "album"));
            bool sure = false;
            var away = Chip("Tear it out", null, "delete");
            away.Chosen = () =>
            {
                if (!sure) { sure = true; ((Label)away[0]).text = "Really tear it out?"; return; }
                Diary.pages.Remove(p);
                Changed?.Invoke();
                Back();
            };
            ways.Add(away);
            list.Add(ways);
            foreach (string f in p.pictures)
            {
                string file = f;
                var key = new PhoneKey("photo", () => Go(new Stop { page = Page.Photo, id = file, entry = p }), "photo." + file);
                key.Add(Print(file, "print--page"));
                list.Add(key);
            }
        }

        // ------------------------------------------------------------ pictures

        /// <summary>All pictures, the newest first. With a page in hand the one that is chosen goes into it.</summary>
        void Pictures()
        {
            var into = Here.entry;
            Title(into != null ? "Choose a picture" : "Album", Diary.photos.Count == 1 ? "1 picture" : $"{Diary.photos.Count} pictures");
            var list = Scroll();
            var grid = Box("grid");
            list.Add(grid);
            bool first = true;
            foreach (var o in Diary.photos.OrderByDescending(o => o.at))
            {
                string file = o.file;
                var key = new PhoneKey("grid__cell", () =>
                {
                    if (into == null) { Go(new Stop { page = Page.Photo, id = file }); return; }
                    if (!into.pictures.Contains(file)) into.pictures.Add(file);
                    AudioDirector.Instance?.Play(Cue.Confirm);
                    Back();
                }, "photo." + file) { first = first };
                first = false;
                key.Add(Small(file, "print--cell"));
                grid.Add(key);
            }
            if (Diary.photos.Count > 0) return;
            list.Add(Line("phone__note", "No pictures yet. Go somewhere nice and take one."));
            if (Finder == null) return;
            var take = new PhoneKey("wide wide--ink", () => Instead(new Stop { page = Page.Finder }), "finder") { first = true };
            take.Add(new Glyph("lens")); take.Add(Line("wide__text", "Take a picture"));
            list.Add(take);
        }

        /// <summary>A single picture, from the album or on a page.</summary>
        void OnePhoto()
        {
            string file = Here.id;
            var p = Here.entry;
            var known = Diary.photos.Find(o => o.file == file);
            Title(known?.place ?? "Picture", known != null ? Day(known.at) : null);
            var list = Scroll();
            list.Add(Print(file, "print--page"));
            var ways = Box("picks picks--under picks--idea");
            list.Add(ways);
            if (p != null)
            {
                var off = Chip("Take it off this page", () => { p.pictures.Remove(file); Back(); }, "off");
                off.first = true;
                ways.Add(off);
                return;
            }
            var write = Chip("Write about it", () => Instead(new Stop { page = Page.Entry, entry = Begin(file) }), "write");
            write.first = true;
            ways.Add(write);
            bool sure = false;
            var away = Chip("Delete", null, "delete");
            away.Chosen = () =>
            {
                int on = Diary.pages.Count(o => o.pictures.Contains(file));
                if (!sure) { sure = true; ((Label)away[0]).text = on == 0 ? "Really delete it?" : on == 1 ? "It is on a page. Delete it there as well?" : $"It is on {on} pages. Delete it there as well?"; return; }
                Diary.photos.RemoveAll(o => o.file == file);
                foreach (var o in Diary.pages) o.pictures.Remove(file);
                Tidy();
                Changed?.Invoke();
                Back();
            };
            ways.Add(away);
        }

        // ------------------------------------------------------------ the camera

        void TakePicture()
        {
            var into = Here.entry;
            Title("Camera", into != null ? "For your journal" : null);
            Finder.Turned = false;
            Finder.Open();
            var glass = Frame("print--finder");
            glass.style.backgroundImage = Background.FromRenderTexture(Finder.Picture);
            var flash = Box("print__flash");
            glass.Add(flash);
            page.Add(glass);
            var ways = Box("picks picks--under picks--camera");
            page.Add(ways);
            var out_ = Chip("What you see", null, "out"); var self = Chip("Selfie", null, "self");
            void Turn(bool round) { Finder.Turned = round; out_.EnableInClassList("is-chosen", !round); self.EnableInClassList("is-chosen", round); }
            out_.Chosen = () => Turn(false); self.Chosen = () => Turn(true);
            ways.Add(out_); ways.Add(self);
            Turn(false);
            var press = new PhoneKey("shutter", null, "shutter") { first = true };
            press.Add(Box("shutter__ring"));
            page.Add(press);
            var said = Line("phone__note", "Walk somewhere, turn round, and open this again. It sees what you see.");
            page.Add(said);
            var after = Box("picks picks--under picks--camera");
            page.Add(after);
            float glow = 0f;
            frame = dt => { glow = Mathf.MoveTowards(glow, 0f, dt * 2.6f); flash.style.opacity = glow; };
            press.Chosen = () =>
            {
                string file = Finder.Take();
                if (file == null) { said.text = "There is no room for another picture on this device."; return; }
                glow = GameSettings.ReducedMotion ? 0.35f : 1f;
                AudioDirector.Instance?.Play(Cue.Confirm);
                Diary.photos.Add(new Photo { file = file, place = Tube.Opened(Spot().place), at = Now.Ticks });
                if (Diary.photos.Count > MostPhotos) Forget();
                Changed?.Invoke();
                if (into != null) { into.pictures.Add(file); Back(); return; }
                said.text = "Kept in your album.";
                after.Clear();
                after.Add(Chip("Write about it", () => Instead(new Stop { page = Page.Entry, entry = Begin(file) }), "write"));
                after.Add(Chip("Look at it", () => Instead(new Stop { page = Page.Photo, id = file }), "look"));
            };
        }

        /// <summary>The album is full. The oldest picture that is on no page makes room, and if there is none nothing does.</summary>
        void Forget()
        {
            var old = Diary.photos.OrderBy(o => o.at).FirstOrDefault(o => !Diary.pages.Exists(p => p.pictures.Contains(o.file)));
            if (old != null) Diary.photos.Remove(old);
        }
    }
}
