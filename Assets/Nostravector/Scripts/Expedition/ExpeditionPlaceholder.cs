using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Stands in for gameplay so the menu has somewhere to go. Replace with the real level.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class ExpeditionPlaceholder : MonoBehaviour
    {
        [SerializeField] string menuScene = "MainMenu";
        VisualElement screen, fader;
        bool leaving;

        void OnEnable()
        {
            Mobile.Fit(GetComponent<UIDocument>());
            var root = GetComponent<UIDocument>().rootVisualElement;
            screen = root.Q("screen");
            fader = root.Q("fader");
            screen.RegisterCallback<NavigationCancelEvent>(_ => { if (!leaving) StartCoroutine(Leave()); });
            if (Mobile.On)
            {
                root.Q<Label>(className: "placeholder__text").text = "Gameplay starts in this scene. Tap for the main menu.";
                screen.RegisterCallback<PointerDownEvent>(_ => { if (!leaving) StartCoroutine(Leave()); });
            }
            screen.schedule.Execute(() => screen.Focus());
            StartCoroutine(Fade(1f, 0f, 1.6f));
        }

        IEnumerator Leave()
        {
            leaving = true;
            AudioDirector.Instance?.Play(Cue.Back);
            yield return Fade(0f, 1f, 0.5f);
            yield return SceneManager.LoadSceneAsync(menuScene);
        }

        IEnumerator Fade(float from, float to, float seconds)
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / seconds)
            {
                fader.style.opacity = Mathf.SmoothStep(from, to, t);
                yield return null;
            }
            fader.style.opacity = to;
        }
    }
}
