using UnityEngine;
using UnityEngine.UI;

namespace Puzzle1
{
    // Lives on the HUD so deactivating the picked berry cannot cut off the chime.
    public sealed class BerryFeedback : MonoBehaviour
    {
        const float Duration = 1.18f;
        Transform hero;
        Camera eye;
        RectTransform canvas, label;
        CanvasGroup group;
        float age, stack;

        internal static void Show(TilePlayer level)
        {
            var hud = level.GetComponentInChildren<ForestInterface>();
            var camera = level.GetComponentInChildren<Camera>();
            if (!hud || !camera) return;

            var host = new GameObject("Blueberry bonus", typeof(RectTransform), typeof(CanvasGroup));
            host.transform.SetParent(hud.transform, false);
            var view = host.AddComponent<BerryFeedback>();
            view.eye = camera;
            view.hero = level.Hero;
            view.canvas = (RectTransform)hud.transform;
            view.label = (RectTransform)host.transform;
            view.label.sizeDelta = new Vector2(148, 42);
            view.group = host.GetComponent<CanvasGroup>();
            view.group.alpha = 0;
            view.group.blocksRaycasts = false;
            view.group.interactable = false;
            foreach (var other in hud.GetComponentsInChildren<BerryFeedback>())
                if (other != view) other.stack += 32;

            var text = host.AddComponent<Text>();
            text.font = hud.moves.font;
            text.fontSize = 27;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            text.color = new Color(1f, .9f, .54f);
            text.text = "+1 ход";
            var outline = host.AddComponent<Outline>();
            outline.effectColor = new Color(.015f, .064f, .13f, .96f);
            outline.effectDistance = new Vector2(1.7f, -1.7f);

            foreach (int side in new[] { -1, 1 })
            {
                var gem = new GameObject("Dew", typeof(RectTransform)).AddComponent<Image>();
                gem.rectTransform.SetParent(view.label, false);
                gem.rectTransform.anchoredPosition = new Vector2(51 * side, 0);
                gem.rectTransform.sizeDelta = Vector2.one * 6;
                gem.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
                gem.raycastTarget = false;
                gem.color = new Color(.44f, .97f, 1f);
                gem.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(0, -1.5f);
            }
            var clip = Resources.Load<AudioClip>("BlueberryChime");
            if (clip) Hackathon.GameSettings.CreateSource(host).PlayOneShot(clip, .47f);
        }

        void LateUpdate()
        {
            age += Time.deltaTime;
            if (!hero || !eye || age >= Duration || Puzzle1Manager.Rewinding)
            {
                Destroy(gameObject);
                return;
            }
            float t = age / Duration;
            float appear = Mathf.SmoothStep(0, 1, t / .15f);
            group.alpha = appear * Mathf.SmoothStep(0, 1, (1 - t) / .32f);
            label.localScale = Vector3.one * (.72f + .28f * appear + .09f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 3)));
            Vector3 screen = eye.WorldToScreenPoint(hero.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, screen, null, out Vector2 pos);
            pos.y += 61 + 42 * (1 - (1 - t) * (1 - t)) + stack;
            Rect bounds = canvas.rect;
            float nearTop = Mathf.SmoothStep(0, 1, (pos.y - bounds.yMax + 115) / 40);
            pos.x += nearTop * (hero.position.x > eye.transform.position.x ? 76 : -76);
            pos.y = Mathf.Min(pos.y, bounds.yMax - 90);
            pos.x = Mathf.Clamp(pos.x, bounds.xMin + 65, bounds.xMax - 65);
            label.localPosition = pos;
        }
    }
}
