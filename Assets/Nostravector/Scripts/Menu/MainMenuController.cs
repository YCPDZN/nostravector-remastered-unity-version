using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// Runs the title screen: reveal, navigation, the views, confirmations and launch.
    /// Pointer, keyboard and gamepad all drive the same selection.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] MenuCamera menuCamera;
        [SerializeField] VectorField field;
        [SerializeField] WandererStage stage;
        [SerializeField] TextAsset creditsText;
        [SerializeField] Nostrapedia nostrapedia;
        [SerializeField] string expeditionScene = "Expedition";
        [SerializeField] string prologueScene = "Prologue";

        static bool introPlayed;

        VisualElement screen, mainView, settingsPanel, creatorPanel, creditsView, filesPanel, pagePanel, dialog, fader, wordmark, division, hints;
        VectorEmblem emblem;
        SelectionMarker marker;
        Label detail, dialogTitle, dialogText;
        MenuItem continueItem, wandererItem, filesItem, dialogYes, dialogNo;
        SettingsView settings;
        CreatorView creator;
        NostrapediaView files;

        readonly List<VisualElement> mainLines = new List<VisualElement>();
        readonly List<VisualElement> creditLines = new List<VisualElement>();
        readonly List<VisualElement> dialogLines = new List<VisualElement>();
        readonly Dictionary<VisualElement, FieldShape> formations = new Dictionary<VisualElement, FieldShape>();
        List<VisualElement> lines, linesBehindDialog;
        VisualElement view, selected, mainMemory, beforeDialog;
        Action dialogAction;
        ExpeditionSave save;
        bool locked = true, silent, editing;
        float markerY = float.NaN, markerVelocity, pulse;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => introPlayed = false;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            screen = root.Q("screen");
            mainView = root.Q("main");
            settingsPanel = root.Q("settingsView");
            creditsView = root.Q("creditsView");
            creatorPanel = root.Q("creatorView");
            filesPanel = root.Q("nostrapediaView");
            pagePanel = root.Q("fileView");
            dialog = root.Q("dialog");
            fader = root.Q("fader");
            wordmark = root.Q("wordmark");
            division = root.Q("division");
            hints = root.Q("hints");
            emblem = root.Q<VectorEmblem>("emblem");
            marker = root.Q<SelectionMarker>("marker");
            detail = root.Q<Label>("detail");
            dialogTitle = root.Q<Label>("dialogTitle");
            dialogText = root.Q<Label>("dialogText");
            root.Q<Label>("version").text = $"v{Application.version}";

            save = SaveSystem.Load();
            continueItem = Line(root, "continue", FieldShape.Route, Launch);
            Line(root, "newGame", FieldShape.Gate, () => OpenCreator(false));
            wandererItem = Line(root, "wanderer", FieldShape.Ring, () => OpenCreator(true));
            filesItem = Line(root, "nostrapedia", FieldShape.Chart, OpenFiles);
            Line(root, "settings", FieldShape.Lattice, () => Show(settingsPanel, MenuShot.Settings, Cue.Confirm));
            Line(root, "credits", FieldShape.Chart, () => Show(creditsView, MenuShot.Credits, Cue.Confirm));
            Line(root, "quit", FieldShape.Adrift, () => Ask("Quit to desktop?", "", "Quit", "Stay", Quit));

            if (nostrapedia != null)
            {
                files = new NostrapediaView(filesPanel, pagePanel, nostrapedia, stage, () => menuCamera.SubjectHeight = stage.Height, OpenPage, Back);
                foreach (var line in files.Everything()) Watch(line);
            }
            RefreshMainLines();

            settings = new SettingsView(settingsPanel, Back);
            foreach (var line in settings.Lines) Watch(line);

            creator = new CreatorView(creatorPanel, stage, OnDraftChanged, ConfirmCreator, Back);
            foreach (var line in creator.Everything()) Watch(line);
            screen.RegisterCallback<PointerDownEvent>(StartTurning);
            screen.RegisterCallback<PointerMoveEvent>(e => { if (screen.HasPointerCapture(e.pointerId)) stage.Turn(-e.deltaPosition.x * 0.35f); });
            screen.RegisterCallback<PointerUpEvent>(e => { if (screen.HasPointerCapture(e.pointerId)) screen.ReleasePointer(e.pointerId); });

            FillCredits(root.Q("creditsBody"));
            var creditsBack = root.Q<MenuItem>("creditsBack");
            creditsBack.Chosen += Back;
            creditLines.Add(creditsBack);
            Watch(creditsBack);

            dialogYes = root.Q<MenuItem>("dialogYes");
            dialogNo = root.Q<MenuItem>("dialogNo");
            dialogYes.Chosen += () => { var action = dialogAction; CloseDialog(Cue.Confirm); action?.Invoke(); };
            dialogNo.Chosen += () => CloseDialog(Cue.Back);
            dialogLines.Add(dialogYes);
            dialogLines.Add(dialogNo);
            Watch(dialogYes);
            Watch(dialogNo);

            screen.RegisterCallback<NavigationMoveEvent>(OnMove, TrickleDown.TrickleDown);
            screen.RegisterCallback<NavigationCancelEvent>(OnCancel, TrickleDown.TrickleDown);

            foreach (var panel in new[] { settingsPanel, creatorPanel, creditsView, filesPanel, pagePanel })
            {
                panel.AddToClassList("is-away");
                panel.AddToClassList("is-gone");
            }
            dialog.AddToClassList("is-gone");
            view = mainView;
            lines = mainLines;

            wordmark.AddToClassList("is-dark");
            division.AddToClassList("is-dark");
            hints.AddToClassList("is-dark");
            emblem.Progress = 0f;
            foreach (var line in mainLines) line.AddToClassList("is-waiting");
            StartCoroutine(Reveal());
        }

        /// <summary>Editing the UXML in Play mode switches the menu off and on again with new elements, so nothing may hold on to the old ones.</summary>
        void OnDisable()
        {
            StopAllCoroutines();
            mainLines.Clear();
            creditLines.Clear();
            dialogLines.Clear();
            formations.Clear();
            selected = mainMemory = beforeDialog = null;
            dialogAction = null;
            locked = true;
            pulse = 0f;
            markerY = float.NaN;
        }

        MenuItem Line(VisualElement root, string id, FieldShape shape, Action chosen)
        {
            var item = root.Q<MenuItem>(id);
            item.Chosen += () => { if (!locked) { pulse = 1f; chosen(); } };
            mainLines.Add(item);
            formations[item] = shape;
            Watch(item);
            return item;
        }

        /// <summary>Continue and Wanderer only make sense once somebody has set out.</summary>
        void RefreshMainLines()
        {
            bool saved = save != null;
            continueItem.style.display = wandererItem.style.display = saved ? DisplayStyle.Flex : DisplayStyle.None;
            if (saved) continueItem.detail = $"{save.look.callsign}, {save.look.species}. {save.difficulty} difficulty. Expedition {save.expedition:00}, {save.location}. Saved {save.SavedAt:d MMMM, HH:mm}.";
            filesItem.style.display = files != null ? DisplayStyle.Flex : DisplayStyle.None;
            if (files != null) filesItem.detail = NostrapediaView.Summary(nostrapedia, save?.chapter ?? 0);
            mainLines.Clear();
            foreach (var child in mainView.Children())
                if (child.style.display != DisplayStyle.None) mainLines.Add(child);
            menuCamera.SubjectHeight = stage.Height;
        }

        void Watch(VisualElement line) => line.RegisterCallback<FocusInEvent>(_ => OnSelected(line));

        void FillCredits(VisualElement body)
        {
            if (creditsText == null) return;
            foreach (string raw in creditsText.text.Split('\n'))
            {
                string line = raw.Trim();
                int split = line.IndexOf(':');
                if (line.Length == 0 || line[0] == '#' || split < 0) continue;
                var role = new Label(line.Substring(0, split).Trim());
                var name = new Label(line.Substring(split + 1).Trim());
                role.AddToClassList("credits__role");
                name.AddToClassList("credits__name");
                body.Add(role);
                body.Add(name);
            }
        }

        // ---------------------------------------------------------------- reveal

        IEnumerator Reveal()
        {
            bool full = !introPlayed && !GameSettings.ReducedMotion;
            introPlayed = true;
            AudioDirector.Instance?.FadeMusic(1f, full ? 5f : 2f);
            menuCamera.Cut(full ? MenuShot.Arrival : MenuShot.Main);
            field.Reveal = 0f;
            yield return null;
            yield return null;
            menuCamera.SubjectHeight = stage.Height;
            if (full) menuCamera.Move(MenuShot.Main);
            StartCoroutine(Fade(0f, full ? 2.6f : 0.9f));

            float seconds = full ? 2.4f : 0.7f;
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / seconds)
            {
                field.Reveal = t * t;
                emblem.Progress = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.15f, 1f, t));
                if (t > 0.6f) wordmark.RemoveFromClassList("is-dark");
                yield return null;
            }
            field.Reveal = 1f;
            emblem.Progress = 1f;
            wordmark.RemoveFromClassList("is-dark");
            division.RemoveFromClassList("is-dark");
            yield return Wait(full ? 0.35f : 0.05f);
            foreach (var line in mainLines)
            {
                line.RemoveFromClassList("is-waiting");
                yield return Wait(0.07f);
            }
            hints.RemoveFromClassList("is-dark");
            locked = false;
            Select(mainLines[0], true);
        }

        static IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime) yield return null;
        }

        IEnumerator Fade(float to, float seconds)
        {
            float from = fader.resolvedStyle.opacity;
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / seconds)
            {
                fader.style.opacity = Mathf.SmoothStep(from, to, t);
                yield return null;
            }
            fader.style.opacity = to;
        }

        // ---------------------------------------------------------------- selection

        void Select(VisualElement line, bool quiet = false)
        {
            silent = quiet;
            line.Focus();
            silent = false;
        }

        void OnSelected(VisualElement line)
        {
            if (line == selected) return;
            selected = line;
            pulse = 0f;
            if (!silent && !locked) AudioDirector.Instance?.Play(Cue.Hover);
            if (formations.TryGetValue(line, out var shape))
            {
                mainMemory = line;
                field.Form(shape);
            }
            if (view == creatorPanel && lines != dialogLines && !locked)
            {
                var shot = creator.WantsPortrait(line) ? MenuShot.Portrait : MenuShot.Create;
                if (menuCamera.Current != shot) menuCamera.Move(shot);
                creatorPanel.Q(className: "creator__lore").EnableInClassList("is-dark", shot == MenuShot.Portrait);
            }
            if (view == filesPanel && lines != dialogLines && !locked && line is FileItem file && file != files.Current) files.Preview(file);
            detail.text = line switch
            {
                MenuItem when dialogLines.Contains(line) => "",
                MenuItem item => item.detail,
                SettingRow row => row.Detail,
                _ => ""
            };
        }

        void OnMove(NavigationMoveEvent e)
        {
            e.StopPropagation();
            screen.focusController.IgnoreEvent(e);
            if (locked) return;
            if (selected == creator.Callsign && TypingLetters()) return;

            int vertical = e.direction == NavigationMoveEvent.Direction.Down ? 1 : e.direction == NavigationMoveEvent.Direction.Up ? -1 : 0;
            int horizontal = e.direction == NavigationMoveEvent.Direction.Right ? 1 : e.direction == NavigationMoveEvent.Direction.Left ? -1 : 0;
            if (e.direction == NavigationMoveEvent.Direction.Next) vertical = 1;
            if (e.direction == NavigationMoveEvent.Direction.Previous) vertical = -1;

            if (view == pagePanel && lines != dialogLines)
            {
                if (vertical != 0) files.Scroll(vertical);
                if (horizontal != 0)
                {
                    files.Turn(horizontal);
                    AudioDirector.Instance?.Play(Cue.Adjust);
                }
                return;
            }
            if (horizontal != 0 && selected is SettingRow row) { row.Step(horizontal); return; }
            int step = lines == dialogLines ? vertical + horizontal : vertical;
            if (step == 0) return;
            int index = Mathf.Max(lines.IndexOf(selected), 0);
            Select(lines[(index + step + lines.Count) % lines.Count]);
        }

        // WASD also means "navigate", which must not happen halfway through a name.
        static bool TypingLetters()
        {
            var keys = UnityEngine.InputSystem.Keyboard.current;
            return keys != null && (keys.wKey.isPressed || keys.aKey.isPressed || keys.sKey.isPressed || keys.dKey.isPressed);
        }

        /// <summary>Views with somebody on show, who can be turned round.</summary>
        bool OnShow => view == creatorPanel || view == filesPanel || view == pagePanel;

        void StartTurning(PointerDownEvent e)
        {
            if (OnShow && !locked && e.target == screen && lines != dialogLines) screen.CapturePointer(e.pointerId);
        }

        void OnCancel(NavigationCancelEvent e)
        {
            e.StopPropagation();
            if (locked) return;
            if (lines == dialogLines) CloseDialog(Cue.Back);
            else if (view != mainView) Back();
        }

        void Update()
        {
            if (screen?.panel == null) return;
            float dt = Time.unscaledDeltaTime;

            var pad = UnityEngine.InputSystem.Gamepad.current;
            if (OnShow && !locked && pad != null) stage.Turn(-pad.rightStick.x.ReadValue() * 150f * dt);

            if (!locked && selected != null && screen.focusController.focusedElement == null) Select(selected, true);

            bool show = selected != null && lines != dialogLines && !float.IsNaN(selected.worldBound.y);
            marker.Presence = Mathf.MoveTowards(marker.Presence, show && !screen.ClassListContains("is-leaving") ? 1f : 0f, dt * 5f);
            marker.Fill = Mathf.MoveTowards(marker.Fill, pulse, dt * (pulse > marker.Fill ? 8f : 5f));
            if (!show) return;
            float target = screen.WorldToLocal(selected.worldBound.center).y - marker.resolvedStyle.height * 0.5f;
            markerY = float.IsNaN(markerY) ? target : Mathf.SmoothDamp(markerY, target, ref markerVelocity, 0.07f, Mathf.Infinity, Mathf.Max(dt, 1e-4f));
            if (!float.IsNaN(markerY)) marker.style.translate = new Translate(0f, markerY);
        }

        // ---------------------------------------------------------------- views

        void Show(VisualElement next, MenuShot shot, Cue cue)
        {
            AudioDirector.Instance?.Play(cue);
            stage.FrontView = next != mainView && next != creditsView;
            StartCoroutine(Swap(next));
            menuCamera.Move(shot);
        }

        IEnumerator Swap(VisualElement next)
        {
            locked = true;
            view.AddToClassList("is-away");
            yield return Wait(0.32f);
            view.AddToClassList("is-gone");
            bool fromPage = view == pagePanel;
            view = next;
            view.RemoveFromClassList("is-gone");
            detail.EnableInClassList("detail--low", view == settingsPanel || OnShow);
            yield return null;
            yield return null;
            view.RemoveFromClassList("is-away");
            lines = view == settingsPanel ? settings.Lines : view == creatorPanel ? creator.Lines : view == creditsView ? creditLines
                : view == filesPanel ? files.Lines : view == pagePanel ? files.PageLines : mainLines;
            markerY = float.NaN;
            markerVelocity = 0f;
            pulse = 0f;
            Select(view == mainView && mainMemory != null ? mainMemory : fromPage ? files.Current : lines[0], true);
            locked = false;
        }

        void Back()
        {
            if (locked) return;
            GameSettings.Save();
            if (view == pagePanel) { Show(filesPanel, MenuShot.File, Cue.Back); return; }
            if (view == creatorPanel || view == filesPanel) ShowSavedWanderer();
            Show(mainView, MenuShot.Main, Cue.Back);
        }

        void Ask(string title, string text, string yes, string no, Action confirmed)
        {
            AudioDirector.Instance?.Play(Cue.Confirm);
            dialogTitle.text = title;
            dialogText.text = text;
            dialogText.style.display = text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            dialogTitle.style.marginBottom = text.Length > 0 ? 0 : 36;
            dialogYes.label = yes;
            dialogNo.label = no;
            dialogAction = confirmed;
            beforeDialog = selected;
            linesBehindDialog = lines;
            lines = dialogLines;
            view.AddToClassList("is-covered");
            dialog.RemoveFromClassList("is-gone");
            dialog.schedule.Execute(() => dialog.AddToClassList("is-open"));
            Select(dialogNo, true);
        }

        void CloseDialog(Cue cue)
        {
            AudioDirector.Instance?.Play(cue);
            dialogAction = null;
            dialog.RemoveFromClassList("is-open");
            dialog.schedule.Execute(() => { if (lines != dialogLines) dialog.AddToClassList("is-gone"); }).StartingIn(260);
            view.RemoveFromClassList("is-covered");
            lines = linesBehindDialog;
            Select(beforeDialog, true);
        }

        // ---------------------------------------------------------------- leaving

        void OpenCreator(bool edit)
        {
            editing = edit;
            creator.Begin(edit ? save.look : new WandererLook(), edit ? save.difficulty : Difficulty.Normal, edit);
            stage.Face(-22f);
            creatorPanel.Q(className: "creator__lore").RemoveFromClassList("is-dark");
            Show(creatorPanel, MenuShot.Create, Cue.Confirm);
        }

        void OpenFiles()
        {
            files.Begin(save?.chapter ?? 0);
            stage.Face(-22f);
            Show(filesPanel, MenuShot.File, Cue.Confirm);
        }

        void OpenPage()
        {
            if (!locked) Show(pagePanel, MenuShot.File, Cue.Confirm);
        }

        void OnDraftChanged()
        {
            menuCamera.SubjectHeight = stage.Height;
            if (view == creatorPanel && selected is SettingRow row) detail.text = row.Detail;
        }

        void ConfirmCreator()
        {
            if (locked) return;
            if (editing || save == null) { KeepWanderer(); return; }
            Ask("Start a new game?", $"It replaces {save.look.callsign}'s game, saved {save.SavedAt:d MMMM, HH:mm}.",
                "Start new game", "Keep the current one", KeepWanderer);
        }

        void KeepWanderer()
        {
            if (editing) save.look = creator.Finish();
            else save = new ExpeditionSave { look = creator.Finish() };
            save.difficulty = creator.Difficulty;
            SaveSystem.Write(save);
            ShowSavedWanderer();
            RefreshMainLines();
            mainMemory = continueItem;
            Show(mainView, MenuShot.Main, Cue.Confirm);
        }

        void ShowSavedWanderer()
        {
            stage.Show(save?.look ?? new WandererLook());
            stage.FaceHorizon();
            menuCamera.SubjectHeight = stage.Height;
        }

        void Launch()
        {
            if (locked) return;
            StartCoroutine(LaunchRoutine());
        }

        IEnumerator LaunchRoutine()
        {
            locked = true;
            GameSettings.Save();
            var audio = AudioDirector.Instance;
            audio?.Play(Cue.Confirm);
            audio?.Play(Cue.Launch);
            audio?.FadeMusic(0.25f, 4f);
            pulse = 1f;
            field.Form(FieldShape.Gate);
            foreach (var element in new[] { mainView, detail, hints, wordmark, division }) element.AddToClassList("is-leaving");
            menuCamera.Move(MenuShot.Launch);

            const float seconds = 5.6f;
            bool fading = false;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float k = t / seconds;
                emblem.Progress = 1f - Mathf.Clamp01(k * 2.5f);
                marker.Presence = Mathf.Min(marker.Presence, 1f - Mathf.Clamp01(k * 4f));
                field.Speed = 1f + 14f * k * k;
                field.Burst = 0.55f * k * k * k * k;
                if (!fading && k > 0.66f) { fading = true; StartCoroutine(Fade(1f, seconds * 0.30f)); }
                yield return null;
            }
            fader.style.opacity = 1f;
            // A new wanderer has not reached Chapter I yet, so their story starts with the prologue.
            bool begin = (save == null || save.chapter < 1) && Application.CanStreamedLevelBeLoaded(prologueScene);
            yield return SceneManager.LoadSceneAsync(begin ? prologueScene : expeditionScene);
        }

        void Quit()
        {
            GameSettings.Save();
            StartCoroutine(QuitRoutine());
        }

        IEnumerator QuitRoutine()
        {
            locked = true;
            AudioDirector.Instance?.FadeMusic(0f, 0.8f);
            yield return Fade(1f, 0.8f);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
