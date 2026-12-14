using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Hackathon.Intro
{
    // Both the level selector and the cutscene use this full-screen overlay.
    [RequireComponent(typeof(Canvas))]
    public sealed class IrisTransition : MonoBehaviour
    {
        const float MenuIrisSeconds = .85f;
        [SerializeField] Image curtain;
        Material iris;
        bool loading;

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

        public static void CloseFromMenu(bool playIntro)
        {
            var prefab = Resources.Load<GameObject>("Iris");
            if (!prefab || !prefab.TryGetComponent(out IrisTransition template) || !template.curtain)
            {
                Debug.LogWarning("Resources/Iris is missing or incomplete. Loading without the iris.");
                SceneManager.LoadSceneAsync(playIntro ? "IntroCutscene" : "GameScene");
                return;
            }

            var overlay = Instantiate(template);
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

        IEnumerator Transition()
        {
            for (float t = 0; t < .14f; t += Mathf.Min(.05f, Time.unscaledDeltaTime))
            {
                curtain.color = new Color(0, 0, 0, t / .14f);
                yield return null;
            }
            curtain.color = Color.black;
            yield return new WaitForSecondsRealtime(.32f);
            yield return LoadGame();
        }

        IEnumerator LoadGame()
        {
            yield return SceneManager.LoadSceneAsync("GameScene");
            // Puzzle1Manager instantiates the level and its camera in Start.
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
            if (iris) Destroy(iris);
        }
    }
}
