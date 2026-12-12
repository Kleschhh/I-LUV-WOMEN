using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Hackathon.Intro
{
    // A separate overlay survives scene activation, including frames without a camera.
    [RequireComponent(typeof(Canvas))]
    public sealed class IrisTransition : MonoBehaviour
    {
        [SerializeField] Image curtain;
        Material iris;
        bool loading;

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
        public IEnumerator Prepare()
        {
#if UNITY_EDITOR
            var original = curtain.material;
            curtain.material = null;
            curtain.color = Color.black;
            curtain.enabled = true;
            yield return WaitForShaders();
            curtain.enabled = false;
            curtain.material = original;
#endif
            yield break;
        }

        public void Begin()
        {
            if (loading) return;
            loading = true;
            DontDestroyOnLoad(gameObject);
            iris = new Material(curtain.material);
            curtain.material = iris;
            curtain.enabled = true;
            StartCoroutine(Transition());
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
            yield return SceneManager.LoadSceneAsync("Puzzle1");
            // Puzzle1Manager instantiates the level and its camera in Start.
            yield return null;
#if UNITY_EDITOR
            yield return WaitForShaders();
#endif
            for (float t = 0; t < 1.15f; t += Mathf.Min(.05f, Time.unscaledDeltaTime))
            {
                iris.SetFloat("_Open", Mathf.SmoothStep(0, 1, t / 1.15f));
                yield return null;
            }
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (iris) Destroy(iris);
        }
    }
}
