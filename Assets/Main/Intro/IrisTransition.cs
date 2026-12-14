using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Hackathon.Intro
{
    // Shared by the level selector, intro and in-scene level changes.
    [RequireComponent(typeof(Canvas))]
    public sealed class IrisTransition : MonoBehaviour
    {
        const float MenuIrisSeconds = .85f;
        [SerializeField] Image curtain;
        Material iris;
        bool loading;
        static IrisTransition enteringGame;
        public static bool EnteringGame => enteringGame != null;

        void Awake()
        {
            // Cover the very first frame after scene activation.
            iris = new Material(curtain.material);
            curtain.material = iris;
            ShowCurtain(0f);
        }

#if UNITY_EDITOR
        static IEnumerator WaitForShaders()
        {
            // The queue is editor-wide, so unrelated imports must not block playback.
            float deadline = Time.realtimeSinceStartup + 20f;
            yield return null;
            yield return null;
            while (UnityEditor.ShaderUtil.anythingCompiling && Time.realtimeSinceStartup < deadline)
                yield return null;
        }
#endif

        // On a fresh editor import URP can draw cyan placeholders for several frames.
        // Keep the camera rendering underneath a stock UI image while variants compile.
        public IEnumerator RevealIntro()
        {
#if UNITY_EDITOR
            curtain.material = null;
            yield return WaitForShaders();
            curtain.material = iris;
#endif
            yield return AnimateIris(0f, 1f, MenuIrisSeconds);
            curtain.enabled = false;
        }

        static IrisTransition CreateOverlay()
        {
            var prefab = Resources.Load<GameObject>("Iris");
            if (!prefab || !prefab.TryGetComponent(out IrisTransition template) || !template.curtain)
            {
                Debug.LogWarning("Resources/Iris is missing or incomplete. Loading without the iris.");
                return null;
            }
            return Instantiate(template);
        }

        public static void ChangeLevel(System.Action swap)
        {
            if (EnteringGame) return;
            var overlay = CreateOverlay();
            if (!overlay)
            {
                swap();
                return;
            }
            enteringGame = overlay;
            overlay.StartCoroutine(overlay.Transition(swap));
        }

        public static void CloseFromMenu(bool playIntro)
        {
            var overlay = CreateOverlay();
            if (!overlay)
            {
                SceneManager.LoadSceneAsync(playIntro ? "IntroCutscene" : "GameScene");
                return;
            }
            overlay.ShowCurtain(1f);
            overlay.StartCoroutine(overlay.LeaveMenu(playIntro));
        }

        IEnumerator LeaveMenu(bool playIntro)
        {
            yield return AnimateIris(1f, 0f, MenuIrisSeconds);
            // Render a fully black frame before loading. The menu owns the curtain
            // until activation, so a slow load simply extends the black interval.
            yield return null;
            if (!playIntro)
            {
                DontDestroyOnLoad(gameObject);
                yield return LoadGame();
                yield break;
            }
            var intro = SceneManager.LoadSceneAsync("IntroCutscene");
            intro.allowSceneActivation = false;
            yield return new WaitForSecondsRealtime(.35f);
            intro.allowSceneActivation = true;
        }

        public void Begin()
        {
            if (loading) return;
            loading = true;
            DontDestroyOnLoad(gameObject);
            ShowCurtain(0f);
            StartCoroutine(Transition());
        }

        void ShowCurtain(float opening)
        {
            iris.SetFloat("_Open", opening);
            curtain.color = Color.black;
            curtain.enabled = true;
        }

        IEnumerator Transition(System.Action swap = null)
        {
            for (float t = 0; t < .14f; t += Mathf.Min(.05f, Time.unscaledDeltaTime))
            {
                curtain.color = new Color(0, 0, 0, t / .14f);
                yield return null;
            }
            curtain.color = Color.black;
            yield return new WaitForSecondsRealtime(.32f);
            if (swap == null)
            {
                yield return LoadGame();
                yield break;
            }
            // Keep GameScene, its audio and the campaign manager alive.
            swap();
            yield return RevealGame();
        }

        IEnumerator LoadGame()
        {
            enteringGame = this;
            yield return SceneManager.LoadSceneAsync("GameScene");
            yield return RevealGame();
        }

        IEnumerator RevealGame()
        {
            // Let the new level and camera run Start under the curtain.
            yield return null;
#if UNITY_EDITOR
            yield return WaitForShaders();
#endif
            yield return AnimateIris(0f, 1f, 1.15f);
            Destroy(gameObject);
        }

        IEnumerator AnimateIris(float from, float to, float duration)
        {
            for (float t = 0; t < duration; t += Mathf.Min(.05f, Time.unscaledDeltaTime))
            {
                iris.SetFloat("_Open", Mathf.SmoothStep(from, to, t / duration));
                yield return null;
            }
            iris.SetFloat("_Open", to);
        }

        void OnDestroy()
        {
            if (enteringGame == this) enteringGame = null;
            if (iris) Destroy(iris);
        }
    }
}
