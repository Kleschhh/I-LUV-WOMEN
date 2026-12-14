using UnityEngine;
using UnityEngine.UI;

namespace Puzzle1
{
    // One small brass key beside a turn control. All faces use the standard canvas material.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TurnKeycap : MaskableGraphic
    {
        Text letter;
        bool available = true;
        static readonly Color Ink = new Color(1f, .89f, .61f);

        internal static TurnKeycap Attach(Button button, string key, Font font)
        {
            var host = new GameObject("Key " + key, typeof(RectTransform), typeof(TurnKeycap));
            host.layer = button.gameObject.layer;
            var cap = host.GetComponent<TurnKeycap>();
            var rect = cap.rectTransform;
            rect.SetParent(button.transform, false);
            float side = ((RectTransform)button.transform).rect.height * .345f;
            rect.sizeDelta = Vector2.one * side;
            rect.anchorMin = rect.anchorMax = new Vector2(0, .5f);
            rect.anchoredPosition = new Vector2(-side * .46f, 0);
            var label = new GameObject("Letter", typeof(RectTransform), typeof(Text));
            label.layer = host.layer;
            cap.letter = label.GetComponent<Text>();
            var text = cap.letter;
            text.rectTransform.SetParent(rect, false);
            text.rectTransform.sizeDelta = rect.sizeDelta;
            text.rectTransform.anchoredPosition = Vector2.up * (key == "Q" ? 2 : 1);
            text.font = font;
            text.fontSize = Mathf.RoundToInt(side * .63f);
            text.color = Ink;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            text.text = key;
            return cap;
        }

        internal void SetAvailable(bool value)
        {
            if (value == available) return;
            available = value;
            letter.color = value ? Ink : new Color(.74f, .77f, .77f);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float unit = rectTransform.rect.width / 36f;
            void Plate(float r, float cut, float y, Color low, Color high)
            {
                int first = mesh.currentVertCount;
                void Corner(float x, float h)
                {
                    Color tint = Color.Lerp(low, high, .5f + h / (2 * r));
                    if (!available) tint = Color.Lerp(new Color(.01f,.025f,.032f), Color.white, tint.grayscale * .78f);
                    mesh.AddVert(new Vector3(x, h + y) * unit, tint, Vector2.zero);
                }
                Corner(-r, r-cut); Corner(-r+cut, r); Corner(r-cut, r); Corner(r, r-cut);
                Corner(r, -r+cut); Corner(r-cut, -r); Corner(-r+cut, -r); Corner(-r, -r+cut);
                for (int i = 1; i < 7; i++) mesh.AddTriangle(first, first + i, first + i + 1);
            }
            Plate(17.5f, 5, -.5f, new Color(.12f,.06f,.025f), new Color(.21f,.13f,.04f));
            Plate(16.5f, 5, .5f, new Color(.66f,.39f,.12f), new Color(1,.87f,.49f));
            Plate(15, 4, .5f, new Color(.016f,.065f,.073f), new Color(.06f,.21f,.19f));
            Plate(12.8f, 3, .5f, new Color(.29f,.22f,.13f), new Color(.52f,.39f,.18f));
            Plate(12, 3, .5f, new Color(.028f,.105f,.105f), new Color(.018f,.063f,.08f));
        }
    }
}
