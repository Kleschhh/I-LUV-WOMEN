using Hackathon;
using Hackathon.Menu;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle1
{
    // Attach to the actual restart button, including on levels with their own Canvas.
    public sealed class TurnButtons : MonoBehaviour
    {
        Button restart, undo;
        TurnKeycap restartKey, undoKey;
        Material gray;
        Puzzle1Manager manager;

        public static void Bind(Button button, Puzzle1Manager owner, TurnPresentation art)
        {
            if (button.TryGetComponent<TurnButtons>(out var existing))
            {
                existing.Refresh();
                return;
            }
            var pair = button.gameObject.AddComponent<TurnButtons>();
            pair.Setup(button, owner, art);
        }

        void Setup(Button button, Puzzle1Manager owner, TurnPresentation art)
        {
            manager = owner;
            restart = button;
            var rect = (RectTransform)button.transform;
            // Keep the original bottom-right inset. The old rectangular HUD uses a different scale.
            float size = rect.rect.height;
            if (button.targetGraphic is Image)
            {
                size = Mathf.Clamp(size * 1.4f, 96, 142);
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1, 0);
                rect.anchoredPosition = new Vector2(-25, 21);
                rect.sizeDelta = Vector2.one * size;
            }
            var go = new GameObject("Undo", typeof(RectTransform), typeof(Image), typeof(Button));
            go.layer = gameObject.layer;
            var above = (RectTransform)go.transform;
            above.SetParent(rect.parent, false);
            above.SetSiblingIndex(rect.GetSiblingIndex() + 1);
            above.anchorMin = rect.anchorMin;
            above.anchorMax = rect.anchorMax;
            above.pivot = rect.pivot;
            above.sizeDelta = rect.sizeDelta;
            above.anchoredPosition = rect.anchoredPosition + Vector2.up * (size * 1.055f);
            undo = go.GetComponent<Button>();
            undo.onClick.AddListener(manager.Undo);
            gray = new Material(art.grayscale);
            Style(restart, art.restart, art.hover);
            Style(undo, art.undo, art.hover);
            var hud = button.GetComponentInParent<ForestInterface>();
            var font = hud && hud.moves ? hud.moves.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            restartKey = TurnKeycap.Attach(restart, "R", font);
            undoKey = TurnKeycap.Attach(undo, "Q", font);
            Refresh();
        }

        static void Style(Button button, Sprite[] states, AudioClip hover)
        {
            if (!button.TryGetComponent<Image>(out var icon))
            {
                // Older forest prefabs use a RawImage with a custom material.
                button.GetComponent<RawImage>().enabled = false;
                icon = new GameObject("Icon", typeof(Image)).GetComponent<Image>();
                icon.gameObject.layer = button.gameObject.layer;
                var r = icon.rectTransform;
                r.SetParent(button.transform, false);
                r.anchorMin = Vector2.zero;
                r.anchorMax = Vector2.one;
                r.sizeDelta = Vector2.zero;
                r.anchoredPosition = Vector2.zero;
            }
            // The standalone text-only test scene labels its old rectangular restart.
            foreach (var label in button.GetComponentsInChildren<TMPro.TMP_Text>()) label.enabled = false;
            icon.sprite = states[0];
            icon.preserveAspect = true;
            icon.raycastTarget = true;
            button.targetGraphic = icon;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState {
                highlightedSprite = states[1], pressedSprite = states[2], disabledSprite = states[0]
            };
            GameSettings.CreateSource(button.gameObject);
            button.gameObject.AddComponent<UIButtonHoverSound>().SetClip(hover);
        }

        internal static bool Contains(Button button, Vector2 point)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)button.transform, point)) return true;
            return button.TryGetComponent<TurnButtons>(out var pair) && pair.undo &&
                (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)pair.undo.transform, point) ||
                 RectTransformUtility.RectangleContainsScreenPoint(pair.restartKey.rectTransform, point) ||
                 RectTransformUtility.RectangleContainsScreenPoint(pair.undoKey.rectTransform, point));
        }

        void OnEnable()
        {
            if (undo) { undo.gameObject.SetActive(true); Refresh(); }
        }

        void OnDisable()
        {
            if (undo) undo.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (gray) Destroy(gray);
        }

        void LateUpdate() => Refresh();

        internal void Refresh()
        {
            if (!manager || !undo) return;
            restart.interactable = !Puzzle1Manager.Rewinding && !PauseMenuController.BlocksInput;
            bool available = manager.CanUndo;
            undo.interactable = available;
            restartKey.SetAvailable(restart.interactable);
            undoKey.SetAvailable(available);
            undo.image.material = available ? null : gray;
        }
    }
}
