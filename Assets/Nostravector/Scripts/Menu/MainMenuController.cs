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
        [SerializeField] string prologueScene = "Prologue", stationScene = "Station", worldScene = "Antarctica";

        static bool introPlayed;

        VisualElement screen, mainView, settingsPanel, creatorPanel, creditsView, filesPanel, pagePanel, peoplePanel, personPanel, mindPanel, importPanel, slotsPanel, cutsPanel, dialog, fader, wordmark, division, hints;
        VectorEmblem emblem;
        SelectionMarker marker;
        Label detail, dialogTitle, dialogText;
        MenuItem continueItem, wandererItem, filesItem, cutsItem, saveItem, loadItem, deleteItem, dialogYes, dialogNo;
        SettingsView settings;
        CreatorView creator;
        NostrapediaView files;
        WanderersView people;
        ImportView imports;
        SlotsView slots;
        CutscenesView cuts;
        VillainMenu nightmare;
        HawthorneMenu imperarch;
        ZarkMenu zark;
        HawthorneAlone alone;
        EndingMenu ending;
        RegretMenu regret;
        RidgeCrew crew;

        readonly List<VisualElement> mainLines = new List<VisualElement>();
        readonly List<VisualElement> creditLines = new List<VisualElement>();
        readonly List<VisualElement> dialogLines = new List<VisualElement>();
        readonly Dictionary<VisualElement, FieldShape> formations = new Dictionary<VisualElement, FieldShape>();
        List<VisualElement> lines, linesBehindDialog;
        VisualElement view, selected, mainMemory, beforeDialog;
        Action dialogAction;
        ExpeditionSave save;
        bool locked = true, silent;
        enum Draft { NewGame, NewWanderer, Existing }
        Draft draft;
        VisualElement beforeCreator;
        float markerY = float.NaN, markerVelocity, pulse;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => introPlayed = false;

        void OnEnable()
        {
            Mobile.Fit(GetComponent<UIDocument>());
            var root = GetComponent<UIDocument>().rootVisualElement;
            screen = root.Q("screen");
            mainView = root.Q("main");
            settingsPanel = root.Q("settingsView");
            creditsView = root.Q("creditsView");
            creatorPanel = root.Q("creatorView");
            filesPanel = root.Q("nostrapediaView");
            pagePanel = root.Q("fileView");
            peoplePanel = root.Q("wanderersView");
            personPanel = root.Q("personView");
            mindPanel = root.Q("mindView");
            slotsPanel = root.Q("slotsView");
            cutsPanel = root.Q("cutscenesView");
            importPanel = root.Q("importView");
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

            // Back from a scene that was watched again: until here nothing could be saved
            string watched = Cutscenes.Over();
            save = SaveSystem.Load();
            Dress();
            GameSettings.Changed += Dress;
            continueItem = Line(root, "continue", FieldShape.Route, Launch);
            Line(root, "newGame", FieldShape.Gate, () => OpenCreator(Draft.NewGame));
            saveItem = Line(root, "saveGame", FieldShape.Lattice, () => OpenSlots(SlotMode.Save));
            loadItem = Line(root, "loadGame", FieldShape.Route, () => OpenSlots(SlotMode.Load));
            deleteItem = Line(root, "deleteSave", FieldShape.Adrift, () => OpenSlots(SlotMode.Delete));
            wandererItem = Line(root, "wanderer", FieldShape.Ring, () => OpenPeople(null, Cue.Confirm));
            filesItem = Line(root, "nostrapedia", FieldShape.Chart, OpenFiles);
            cutsItem = Line(root, "cutscenes", FieldShape.Gate, () => { cuts.Begin(save); Show(cutsPanel, MenuShot.Settings, Cue.Confirm); });
            Line(root, "settings", FieldShape.Lattice, () => Show(settingsPanel, MenuShot.Settings, Cue.Confirm));
            Line(root, "credits", FieldShape.Chart, () => Show(creditsView, MenuShot.Credits, Cue.Confirm));
            // Nobody quits an app on a phone; they leave it.
            var quit = Line(root, "quit", FieldShape.Adrift, () => Ask("Quit to desktop?", "", "Quit", "Stay", Quit));
            if (Mobile.On) quit.style.display = DisplayStyle.None;

            if (nostrapedia != null)
            {
                files = new NostrapediaView(filesPanel, pagePanel, nostrapedia, stage, () => menuCamera.SubjectHeight = stage.Height, OpenPage, Back);
                foreach (var line in files.Everything()) Watch(line);
            }
            RefreshMainLines();

            slots = new SlotsView(slotsPanel, () => save, _ => LoadGame(), Back) { Busy = () => locked, Kept = KeepWanderer };
            foreach (var line in slots.Lines) Watch(line);

            cuts = new CutscenesView(cutsPanel, Rewatch, Watch, Back);

            settings = new SettingsView(settingsPanel, Back);
            settings.Reach(5);
            foreach (var line in settings.All) Watch(line);
            settings.Told = text => { if (view == settingsPanel) detail.text = text; };
            settings.Reach(Era.Chapter(save));

            creator = new CreatorView(creatorPanel, stage, OnDraftChanged, ConfirmCreator, Back);
            foreach (var line in creator.Everything()) Watch(line);
            people = new WanderersView(peoplePanel, personPanel, mindPanel, stage, () => menuCamera.SubjectHeight = stage.Height, Watch)
            {
                Created = () => OpenCreator(Draft.NewWanderer),
                Imports = OpenImports,
                Opened = _ => OpenPerson(Cue.Confirm),
                Edited = _ => OpenCreator(Draft.Existing),
                Played = PlayAs,
                Sending = _ => { if (locked) return; people.OpenMind(); Show(mindPanel, MenuShot.File, Cue.Confirm); },
                Sent = AskToSend,
                Minded = person => { if (locked) return; if (person is Resident r) Nature.Kept(save, r); SaveSystem.Write(save); OpenPerson(Cue.Confirm); },
                Back = Back
            };
            imports = new ImportView(importPanel, stage, () => menuCamera.SubjectHeight = stage.Height, Watch, Back) { Changed = () => { SaveSystem.Write(save); }, Refreshed = () => { if (selected != null) Tell(selected); } };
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

            foreach (var panel in new[] { settingsPanel, creatorPanel, creditsView, filesPanel, pagePanel, peoplePanel, personPanel, mindPanel, importPanel, slotsPanel, cutsPanel })
            {
                panel.AddToClassList("is-away");
                panel.AddToClassList("is-gone");
            }
            dialog.AddToClassList("is-gone");
            nightmare = VillainMenu.Begin(stage, menuCamera, screen, mainLines);
            imperarch = HawthorneMenu.Begin(stage, menuCamera, screen);
            zark = ZarkMenu.Begin(stage, menuCamera, screen);
            alone = HawthorneAlone.Begin(stage, menuCamera, screen, mainLines);
            ending = EndingMenu.Begin(stage, menuCamera);
            regret = RegretMenu.Begin(stage, menuCamera);
            crew = RidgeCrew.Begin(stage, menuCamera);
            view = mainView;
            lines = mainLines;
            if (watched != null && save != null)
            {
                // To the list, where they came from
                cuts.Begin(save, watched);
                foreach (string style in new[] { "is-away", "is-gone" }) { mainView.AddToClassList(style); cutsPanel.RemoveFromClassList(style); }
                screen.AddToClassList("is-inside");
                view = cutsPanel;
                lines = cuts.Lines;
                mainMemory = cutsItem;
            }

            wordmark.AddToClassList("is-dark");
            division.AddToClassList("is-dark");
            hints.AddToClassList("is-dark");
            emblem.Progress = 0f;
            foreach (var line in mainLines) line.AddToClassList("is-waiting");
            StartCoroutine(Reveal());
        }

        /// <summary>A phone may close the game for good any time after it leaves the screen.</summary>
        void OnApplicationPause(bool away) { if (away) GameSettings.Save(); }

        /// <summary>Editing the UXML in Play mode switches the menu off and on again with new elements, so nothing may hold on to the old ones.</summary>
        void OnDisable()
        {
            StopAllCoroutines();
            GameSettings.Changed -= Dress;
            if (nightmare != null)
            {
                // While the scene is being left, the light already belongs to the next one.
                if (gameObject.scene.isLoaded) nightmare.Turn(false, save);
                Destroy(nightmare.gameObject);
            }
            if (imperarch != null)
            {
                if (gameObject.scene.isLoaded) imperarch.Turn(false, save);
                Destroy(imperarch.gameObject);
            }
            if (zark != null)
            {
                if (gameObject.scene.isLoaded) zark.Turn(false, save);
                Destroy(zark.gameObject);
            }
            if (alone != null)
            {
                if (gameObject.scene.isLoaded) alone.Turn(false, save);
                Destroy(alone.gameObject);
            }
            if (ending != null)
            {
                if (gameObject.scene.isLoaded) ending.Turn(false, save);
                Destroy(ending.gameObject);
            }
            if (regret != null)
            {
                if (gameObject.scene.isLoaded) regret.Turn(false, save);
                Destroy(regret.gameObject);
            }
            if (crew != null) Destroy(crew.gameObject);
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

        /// <summary>Continue, Wanderers and Cutscenes only make sense once somebody has set out.</summary>
        void RefreshMainLines()
        {
            bool saved = save != null;
            continueItem.style.display = wandererItem.style.display = cutsItem.style.display = saved ? DisplayStyle.Flex : DisplayStyle.None;
            saveItem.style.display = saved ? DisplayStyle.Flex : DisplayStyle.None;
            loadItem.style.display = deleteItem.style.display = SaveSystem.AnySlot ? DisplayStyle.Flex : DisplayStyle.None;
            if (saved) continueItem.detail = $"{save.look.callsign}, {save.look.species}. {save.difficulty} difficulty. Expedition {save.expedition:00}, {save.location}. Saved {save.SavedAt:d MMMM, HH:mm}.";
            if (saved) wandererItem.detail = WanderersView.Summary(save);
            filesItem.style.display = files != null ? DisplayStyle.Flex : DisplayStyle.None;
            if (files != null) filesItem.detail = NostrapediaView.Summary(nostrapedia, save ?? SaveSystem.Last());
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
            var behind = Behind;
            menuCamera.Cut(full && behind == Backdrop.Ridge ? MenuShot.Arrival : MenuShot.Main);
            field.Reveal = 0f;
            yield return null;
            yield return null;
            menuCamera.SubjectHeight = stage.Height;
            Stand(behind);
            if (behind == Backdrop.Ridge && full) menuCamera.Move(MenuShot.Main);
            if (view == cutsPanel) menuCamera.Cut(MenuShot.Settings);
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
                if (view == mainView) yield return Wait(0.07f);
            }
            hints.RemoveFromClassList("is-dark");
            locked = false;
            Select(view == cutsPanel ? cuts.Current : mainLines[0], true);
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
            if (view == peoplePanel && lines != dialogLines && !locked)
            {
                // Not under a finger: the line would slip away before the finger lifts.
                if (!Mobile.Touching) people.Reveal(line);
                if (line is PersonItem somebody && somebody.Person != people.Current) people.Preview(somebody.Person);
            }
            if (view == importPanel && lines != dialogLines && !locked) imports.Look(line);
            if (view == cutsPanel && lines != dialogLines && !Mobile.Touching) cuts.Reveal(line);
            Tell(line);
        }

        /// <summary>What the line under everything says about the one that is selected.</summary>
        void Tell(VisualElement line)
        {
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
            if (locked || KeyRow.Listening) return;
            if ((selected == creator.Callsign || selected == people.Words) && TypingLetters()) return;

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
            var next = lines[(index + step + lines.Count) % lines.Count];
            Select(next);
            // A gamepad on a phone has to bring the rest of a long view along.
            if (Mobile.On) next.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(next);
        }

        // WASD also means "navigate", which must not happen halfway through a name.
        static bool TypingLetters()
        {
            var keys = UnityEngine.InputSystem.Keyboard.current;
            return keys != null && (keys.wKey.isPressed || keys.aKey.isPressed || keys.sKey.isPressed || keys.dKey.isPressed);
        }

        /// <summary>Views with somebody on show, who can be turned round.</summary>
        bool OnShow => view == creatorPanel || view == filesPanel || view == pagePanel || view == peoplePanel || view == personPanel || view == mindPanel || view == importPanel;

        void StartTurning(PointerDownEvent e)
        {
            if (OnShow && !locked && e.target == screen && lines != dialogLines) screen.CapturePointer(e.pointerId);
        }

        void OnCancel(NavigationCancelEvent e)
        {
            e.StopPropagation();
            if (locked || KeyRow.Listening) return;
            if (lines == dialogLines) CloseDialog(Cue.Back);
            else if (view != mainView) Back();
        }

        void Update()
        {
            if (screen?.panel == null) return;
            float dt = Time.unscaledDeltaTime;

            nightmare.Quiet = imperarch.Quiet = zark.Quiet = alone.Quiet = view != mainView || lines == dialogLines;

            var pad = UnityEngine.InputSystem.Gamepad.current;
            if (OnShow && !locked && pad != null) stage.Turn(-pad.rightStick.x.ReadValue() * 150f * dt);

            // A text field keeps quiet on a phone, or the keyboard would come back as soon as it is put away.
            if (!locked && selected != null && screen.focusController.focusedElement == null && !(Mobile.On && selected is TextField)) Select(selected, true);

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
            stage.FrontView = next != mainView && next != creditsView && next != cutsPanel && (next != slotsPanel || slots.Keeping);
            StartCoroutine(Swap(next));
            // Looking at the wanderer, or at other people, is for the ridge.
            var behind = Behind;
            var wanted = !stage.FrontView || next == settingsPanel ? behind : Backdrop.Ridge;
            bool cut = wanted != Backdrop.Ridge || nightmare.On || imperarch.On || zark.On || alone.On || ending.On || regret.On;
            Stand(wanted);
            // The evil and the Catharsis have the same music. Whoever has lost everybody has his own
            if (behind is not (Backdrop.Villain or Backdrop.Zark or Backdrop.Alone or Backdrop.Regret)) nightmare.Forget();
            if (cut) menuCamera.Cut(shot); else menuCamera.Move(shot);
        }

        /// <summary>What is behind the main menu: the ridge, Thomas Hawthorne in Chapter III, at his height and then at his lowest, Orion Mascar after him, Darius Ancin in Chapter IV after the ambush, or, in any chapter, the dark of somebody who has turned to evil.</summary>
        enum Backdrop { Ridge, Hawthorne, Alone, Zark, Villain, Ending, Regret }

        Backdrop Behind
        {
            get
            {
#if UNITY_EDITOR
                if (UnityEditor.SessionState.GetBool(VillainPreview, false)) return Backdrop.Villain;
                if (UnityEditor.SessionState.GetBool(HawthornePreview, false)) return Backdrop.Hawthorne;
                if (UnityEditor.SessionState.GetBool(AlonePreview, false)) return Backdrop.Alone;
                if (UnityEditor.SessionState.GetBool(Era.Preview, false) && ZarkMenu.Holds(save, stage.Catalog)) return Backdrop.Zark;
                switch (UnityEditor.SessionState.GetString(EndingMenu.Preview, "")) { case "ridge": return Backdrop.Ridge; case "villain": return Backdrop.Villain; case "regret": return Backdrop.Regret; }
#endif
                // Once Chapter IV is over: on the bad road there is nobody left, a villain holds the burning world, and everybody else stands on the ridge with their crew (RidgeCrew.cs)
                if (EndingMenu.Of(save).Length > 0) return Backdrop.Ending;
                if (save?.standing != null && save.standing.Side == Alignment.Villain) return Backdrop.Villain;
                if (VillainMenu.Throne(save) != null) return Backdrop.Villain;
                if (RegretMenu.Holds(save)) return Backdrop.Regret;
                if (save != null && save.chapter >= 5) return Backdrop.Ridge;
                if (ZarkMenu.Holds(save, stage.Catalog)) return Backdrop.Zark;
                if (HawthorneAlone.Holds(save)) return Backdrop.Alone;
                return HawthorneMenu.Holds(save) ? Backdrop.Hawthorne : Backdrop.Ridge;
            }
        }

        /// <summary>One goes before the other comes: each puts the ridge away, and brings back what it found.</summary>
        void Stand(Backdrop wanted)
        {
            if (wanted != Backdrop.Villain) nightmare.Turn(false, save);
            if (wanted != Backdrop.Hawthorne) imperarch.Turn(false, save);
            if (wanted != Backdrop.Zark) zark.Turn(false, save);
            if (wanted != Backdrop.Alone) alone.Turn(false, save);
            if (wanted != Backdrop.Ending) ending.Turn(false, save);
            if (wanted != Backdrop.Regret) regret.Turn(false, save);
            crew.Turn(Crewed && Behind == Backdrop.Ridge && wanted == Backdrop.Ridge, save);
            if (wanted == Backdrop.Villain) nightmare.Turn(true, save);
            if (wanted == Backdrop.Hawthorne) imperarch.Turn(true, save);
            if (wanted == Backdrop.Zark) zark.Turn(true, save);
            if (wanted == Backdrop.Alone) alone.Turn(true, save);
            if (wanted == Backdrop.Ending) ending.Turn(true, save);
            if (wanted == Backdrop.Regret) regret.Turn(true, save);
        }

        /// <summary>In Chapter V the wanderer is not alone on the ridge.</summary>
        bool Crewed
        {
            get
            {
#if UNITY_EDITOR
                if (UnityEditor.SessionState.GetString(EndingMenu.Preview, "") == "ridge") return true;
#endif
                return RidgeCrew.Holds(save);
            }
        }

        /// <summary>The colours of the age this game is in (Core/Era.cs).</summary>
        void Dress()
        {
            Era.Dress(GetComponent<UIDocument>().rootVisualElement, save);
            settings?.Reach(Era.Chapter(save));
        }

        /// <summary>Tools > Nostravector > Preview the villain's menu.</summary>
        public const string VillainPreview = "Nostravector.VillainPreview";
        /// <summary>Tools > Nostravector > Preview Hawthorne's menu.</summary>
        public const string HawthornePreview = "Nostravector.HawthornePreview", AlonePreview = "Nostravector.HawthorneAlonePreview";

        IEnumerator Swap(VisualElement next)
        {
            locked = true;
            view.AddToClassList("is-away");
            yield return Wait(0.32f);
            view.AddToClassList("is-gone");
            bool fromPage = view == pagePanel;
            view = next;
            screen.EnableInClassList("is-inside", view != mainView);
            view.RemoveFromClassList("is-gone");
            detail.EnableInClassList("detail--low", view == settingsPanel || OnShow);
            yield return null;
            yield return null;
            view.RemoveFromClassList("is-away");
            lines = view == settingsPanel ? settings.Lines : view == creatorPanel ? creator.Lines : view == creditsView ? creditLines
                : view == filesPanel ? files.Lines : view == pagePanel ? files.PageLines
                : view == peoplePanel ? people.ListLines : view == personPanel ? people.PageLines : view == mindPanel ? people.MindLines : view == importPanel ? imports.Lines : view == slotsPanel ? slots.Lines : view == cutsPanel ? cuts.Lines : mainLines;
            markerY = float.NaN;
            markerVelocity = 0f;
            pulse = 0f;
            Select(view == mainView && mainMemory != null ? mainMemory : fromPage ? files.Current : view == peoplePanel ? people.CurrentLine : FirstLine(), true);
            if (view == peoplePanel) people.Reveal(people.CurrentLine);
            locked = false;
        }

        /// <summary>On a phone a text field waits to be tapped: selecting it brings up the keyboard, over everything else.</summary>
        VisualElement FirstLine() => Mobile.On ? lines.Find(l => l is not TextField) : lines[0];

        void Back()
        {
            if (locked) return;
            GameSettings.Save();
            if (view == pagePanel) { Show(filesPanel, MenuShot.File, Cue.Back); return; }
            if (view == mindPanel || (view == creatorPanel && beforeCreator == personPanel)) { people.Preview(people.Current); OpenPerson(Cue.Back); return; }
            if (view == personPanel || view == importPanel || (view == creatorPanel && beforeCreator == peoplePanel)) { OpenPeople(people.Current, Cue.Back); return; }
            if (view == creatorPanel || view == filesPanel || view == peoplePanel) ShowSavedWanderer();
            if (view == slotsPanel && slots.Keeping) { Show(creatorPanel, MenuShot.Create, Cue.Back); return; }
            if (view == slotsPanel)
            {
                RefreshMainLines();
                if (!mainLines.Contains(mainMemory)) mainMemory = null;
            }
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

        void OpenCreator(Draft kind)
        {
            if (locked) return;
            draft = kind;
            beforeCreator = view;
            if (kind == Draft.Existing)
            {
                var person = people.Current;
                creator.Begin(person.look, save.difficulty, true, person.id == save.id, person is Resident);
            }
            else creator.Begin(new WandererLook(), Difficulty.Normal, false, kind == Draft.NewGame);
            stage.Face(-22f);
            creatorPanel.Q(className: "creator__lore").RemoveFromClassList("is-dark");
            Show(creatorPanel, MenuShot.Create, Cue.Confirm);
        }

        void OpenPeople(Person show, Cue cue)
        {
            if (locked) return;
            people.Begin(save, show);
            stage.Face(-22f);
            Show(peoplePanel, MenuShot.File, cue);
        }

        void OpenImports()
        {
            if (locked) return;
            imports.Begin(save);
            stage.Face(-22f);
            Show(importPanel, MenuShot.File, Cue.Confirm);
        }

        void OpenPerson(Cue cue)
        {
            if (locked) return;
            people.OpenPage();
            Show(personPanel, MenuShot.File, cue);
        }

        void PlayAs(Person person)
        {
            if (locked) return;
            save.Play((Wanderer)person);
            SaveSystem.Write(save);
            ReturnToRidge();
        }

        void AskToSend(Person person)
        {
            if (locked) return;
            string name = Speech.Name(person.look.callsign);
            Ask($"Send {name} into the world?", $"{name} lives on by themselves from now on. You can meet them, but you can never play them again.", $"Send {name}", "Not yet", () =>
            {
                var (alignment, words) = people.Mind;
                var resident = save.Send((Wanderer)person, alignment, words);
                if (resident == null) return;
                SaveSystem.Write(save);
                RefreshMainLines();
                OpenPeople(resident, Cue.Launch);
            });
        }

        /// <summary>Back to the main lines, with whoever is being played now standing there.</summary>
        void ReturnToRidge()
        {
            ShowSavedWanderer();
            RefreshMainLines();
            mainMemory = continueItem;
            Show(mainView, MenuShot.Main, Cue.Confirm);
        }

        void OpenSlots(SlotMode mode)
        {
            if (locked) return;
            slots.Begin(mode);
            Show(slotsPanel, MenuShot.Settings, Cue.Confirm);
        }

        /// <summary>A slot has become the current game: straight into it, as in the browser game.</summary>
        void LoadGame()
        {
            if (locked) return;
            save = SaveSystem.Load();
            ShowSavedWanderer();
            RefreshMainLines();
            Launch();
        }

        void OpenFiles()
        {
            files.Begin(save ?? SaveSystem.Last());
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
            // A game that is in one of the slots as it is now cannot be lost.
            if (draft != Draft.NewGame || save == null || !SaveSystem.HasUnslotted(save)) { KeepWanderer(); return; }
            string old = $"{save.look.callsign}'s game";
            int slot = SaveSystem.EmptySlot;
            if (slot >= 0)
            {
                Ask("Start a new game?", $"{old} is kept in slot {slot + 1}. Load game on the main menu brings you back to it.", "Start new game", "Not yet", () =>
                {
                    if (SaveSystem.SaveToSlot(slot, save)) KeepWanderer();
                    else Ask($"{old} could not be saved", "Nothing has changed. Is the disk full?", "Try again", "Back", ConfirmCreator);
                });
                return;
            }
            Ask("Your three slots are full", $"{old}, saved {save.SavedAt:d MMMM, HH:mm}, has gone on since it was last in a slot. Choose a slot to keep it in before the new one begins.", "Choose a slot", "Back", () =>
            {
                slots.Begin(SlotMode.Keep);
                Show(slotsPanel, MenuShot.Settings, Cue.Confirm);
            });
        }

        void KeepWanderer()
        {
            if (draft == Draft.Existing)
            {
                var person = people.Current;
                var look = creator.Finish();
                person.look = look;
                save.Keep(person.id, look);
                save.difficulty = creator.Difficulty;
                SaveSystem.Write(save);
                RefreshMainLines();
                people.Preview(person);
                OpenPerson(Cue.Confirm);
                return;
            }
            if (draft == Draft.NewWanderer) save.Play(new Wanderer { id = Person.NewId(), look = creator.Finish() });
            else { save = new ExpeditionSave { look = creator.Finish(), difficulty = creator.Difficulty }; SaveSystem.Inherits(save); }
            SaveSystem.Write(save);
            ReturnToRidge();
        }

        void ShowSavedWanderer()
        {
            Dress();
            // Whoever holds the world behind the menu stands there instead
            if (VillainMenu.Throne(save) is Resident emperor) stage.Show(emperor.look); else stage.Show(save?.look ?? new WandererLook(), Morals.Dusk(save?.standing?.at ?? 0f));
            stage.FaceHorizon();
            menuCamera.SubjectHeight = stage.Height;
        }

        /// <summary>Seconds from CONTINUE to black. The next scene is loaded meanwhile.</summary>
        public const float LaunchTime = 3.4f;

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
            foreach (var element in new[] { view, detail, hints, wordmark, division }) element.AddToClassList("is-leaving");
            if (nightmare.On) nightmare.Fall(); else if (imperarch.On) imperarch.Enter(); else if (zark.On) zark.Enter(); else if (alone.On) alone.Enter(); else if (ending.On) ending.Enter(); else if (regret.On) regret.Enter(); else menuCamera.Move(MenuShot.Launch);

            // It is fetched while the camera flies, so nobody waits afterwards for what could have been done before
            string next = Next();
            var fetched = SceneManager.LoadSceneAsync(next);
            fetched.allowSceneActivation = false;
            const float seconds = LaunchTime;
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
            fetched.allowSceneActivation = true;
            yield return fetched;
        }

        /// <summary>Where their story goes on.</summary>
        string Next()
        {
            // A new wanderer has not reached Chapter I yet, so their story starts with the prologue.
            bool begin = (save == null || save.chapter < 1) && Application.CanStreamedLevelBeLoaded(prologueScene);
            // Then the research station, until they have gone out through its hatch.
            bool inside = !begin && save != null && !save.station.left && Application.CanStreamedLevelBeLoaded(stationScene);
            // Or among the stars, if that is where they are.
            if (!begin && !inside && SaveSystem.InSpace(save) && Application.CanStreamedLevelBeLoaded(SpaceDirector.Here)) return SpaceDirector.Here;
            return begin ? prologueScene : inside ? stationScene : Application.CanStreamedLevelBeLoaded(worldScene) ? worldScene : expeditionScene;
        }

        /// <summary>A scene of the story, as it was. It comes back to the list.</summary>
        void Rewatch(Cutscenes.Cut cut)
        {
            if (locked || !Application.CanStreamedLevelBeLoaded(cut.scene)) return;
            StartCoroutine(RewatchRoutine(cut));
        }

        IEnumerator RewatchRoutine(Cutscenes.Cut cut)
        {
            locked = true;
            GameSettings.Save();
            AudioDirector.Instance?.Play(Cue.Confirm);
            AudioDirector.Instance?.FadeMusic(0f, 0.9f);
            pulse = 1f;
            foreach (var element in new[] { view, detail, hints }) element.AddToClassList("is-leaving");
            yield return Fade(1f, 0.9f);
            Cutscenes.Begin(cut);
            yield return SceneManager.LoadSceneAsync(cut.scene);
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
