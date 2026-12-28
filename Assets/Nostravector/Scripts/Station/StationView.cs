using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Everything flat in the research station: objectives, prompts, subtitles, eyelids and the fade.</summary>
    public class StationView
    {
        readonly VisualElement screen, fader, lidTop, lidBottom, tasks, prompt, speech, more, notice, skip, keys, drift;
        readonly Label promptText, who, line, noticeSmall, noticeBig;
        /// <summary>A dream is a film of the story, and has their words (FilmWords.cs).</summary>
        readonly FilmWords film;
        bool dreams;
        float noticeUntil;

        public StationView(VisualElement root)
        {
            screen = root.Q("screen"); fader = root.Q("fader"); lidTop = root.Q("lidTop"); lidBottom = root.Q("lidBottom"); tasks = root.Q("tasks");
            prompt = root.Q("prompt"); promptText = root.Q<Label>("promptText");
            speech = root.Q("speech"); who = root.Q<Label>("who"); line = root.Q<Label>("line"); more = root.Q("more");
            notice = root.Q("notice"); noticeSmall = root.Q<Label>("noticeSmall"); noticeBig = root.Q<Label>("noticeBig");
            skip = root.Q("skip"); keys = root.Q("keys"); drift = root.Q("drift");
            film = FilmWords.Begin(screen, "skip");
            FilmWords.Capitals(drift);
        }

        public float Fade { set { fader.style.opacity = value; } }

        /// <summary>0 wide awake, 1 eyes closed.</summary>
        public float Lids
        {
            set
            {
                lidTop.style.translate = new Translate(0f, Length.Percent(-106f + 106f * value));
                lidBottom.style.translate = new Translate(0f, Length.Percent(106f - 106f * value));
            }
        }

        /// <summary>The walking screen: objectives and keys. Off while a scene plays.</summary>
        public void Walking(bool on) { Show(tasks, on); Show(keys, on); if (!on) Prompt(null); }
        /// <summary>"You drift into a dreamless sleep", alone on the black.</summary>
        public void Drift(bool on) => Show(drift, on);
        public void Skip(bool on) => Show(skip, on);
        public bool SkipTapped => skip.ClassListContains("is-on") && Mobile.TappedOn(skip);

        public void Tasks(params (string text, bool done)[] list)
        {
            tasks.Clear();
            foreach (var (text, done) in list)
            {
                var row = new VisualElement { pickingMode = PickingMode.Ignore };
                row.AddToClassList("task");
                row.EnableInClassList("task--done", done);
                var mark = new VisualElement { pickingMode = PickingMode.Ignore };
                mark.AddToClassList("task__mark");
                row.Add(mark);
                var label = new Label(text) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("task__text");
                row.Add(label);
                tasks.Add(row);
            }
        }

        public void Prompt(string text)
        {
            Show(prompt, text != null);
            if (text != null) promptText.text = text;
        }

        public void Speak(string name, bool dreaming = false)
        {
            dreams = dreaming;
            if (dreaming) { Show(speech, false); film.Speak(name); return; }
            film.Hush();
            who.text = name;
            who.style.color = Hues.Of(name);
            line.text = "";
            Show(more, false);
            Show(speech, true);
        }

        public void Hush() { film.Hush(); Show(speech, false); }

        /// <summary>The rest of the line stays in place, invisible, so words never jump to the next row while it types.</summary>
        public void Type(string text, int shown)
        {
            if (dreams) { film.Type(text, shown); return; }
            line.text = shown >= text.Length ? text : text.Substring(0, shown) + "<alpha=#00>" + text.Substring(shown);
            Show(more, shown >= text.Length);
        }

        public void Notice(string small, string big, float seconds)
        {
            noticeSmall.text = small;
            noticeBig.text = big;
            noticeUntil = Time.time + seconds;
            Show(notice, true);
        }

        public void Tick() { if (noticeUntil > 0f && Time.time > noticeUntil) { noticeUntil = 0f; Show(notice, false); } }

        static void Show(VisualElement element, bool on) => element.EnableInClassList("is-on", on);
    }
}
