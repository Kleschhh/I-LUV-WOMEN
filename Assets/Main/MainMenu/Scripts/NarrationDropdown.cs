using UnityEngine;
using UnityEngine.UI;

namespace Hackathon.Menu
{
    public sealed class NarrationDropdown : Dropdown
    {
        const float Width = 352f;
        const float Height = 64f;
        const float RowHeight = 58f;
        const float ListHeight = RowHeight * 2 + 16f;

        Material fieldFrame, listFrame;
        RectTransform arrow;
        bool expanded;
        int dismissedFrame = -1;

        public static NarrationDropdown Create(Transform panel, Button level)
        {
            var field = Rect("Voice dropdown", panel, Width, Height);
            field.anchorMin = field.anchorMax = field.pivot = Vector2.right;
            field.anchoredPosition = new Vector2(-100f, 40f);
            var dropdown = field.gameObject.AddComponent<NarrationDropdown>();
            dropdown.Build(field, level.GetComponentInChildren<Text>(true), level.GetComponent<Image>().material);
            return dropdown;
        }

        void Build(RectTransform field, Text sample, Material frame)
        {
            // Reuse the level number's typeface, shadow and exact tint.
            Text Label(string labelName, Transform parent, float x, float width)
            {
                var text = Instantiate(sample, parent, false);
                text.name = labelName;
                text.fontSize = 34;
                text.alignment = TextAnchor.MiddleLeft;
                text.rectTransform.sizeDelta = new Vector2(width, Height);
                text.rectTransform.anchoredPosition = new Vector2(x, 0);
                return text;
            }

            var title = Label("Voice label", field, -Width / 2 - 118f, 188f);
            title.text = "Озвучка:";
            title.alignment = TextAnchor.MiddleRight;

            fieldFrame = Frame(field, frame, Height);
            var highlight = Rect("Highlight", field, Width - 12, Height - 10);
            targetGraphic = highlight.gameObject.AddComponent<Image>();
            targetGraphic.raycastTarget = false;
            var tint = colors;
            tint.normalColor = Color.clear;
            tint.highlightedColor = new Color(1f, .75f, .35f, .17f);
            tint.selectedColor = new Color(1f, .75f, .35f, .12f);
            tint.pressedColor = new Color(1f, .75f, .35f, .26f);
            tint.disabledColor = Color.clear;
            colors = tint;
            captionText = Label("Voice caption", field, -16f, Width - 80f);

            arrow = Rect("Chevron", field, 28f, 16f);
            arrow.anchoredPosition = new Vector2(Width / 2 - 31f, 0);
            for (int side = -1; side <= 1; side += 2)
            {
                var stroke = Rect("Stroke", arrow, 17f, 3f);
                stroke.anchoredPosition = new Vector2(side * 6f, 0);
                stroke.localRotation = Quaternion.Euler(0, 0, side * 42f);
                var line = stroke.gameObject.AddComponent<Image>();
                line.raycastTarget = false;
                line.color = sample.color;
            }

            // Open upwards so the list stays inside the framed window.
            template = Rect("Voice options", field, Width, ListHeight);
            template.anchorMin = template.anchorMax = new Vector2(.5f, 1f);
            template.pivot = new Vector2(.5f, 0f);
            template.anchoredPosition = new Vector2(0, 6f);
            listFrame = Frame(template, frame, ListHeight);
            listFrame.SetFloat("_PanelOpacity", 1f);
            var content = Rect("Content", template, Width, RowHeight + 16f);
            var item = Rect("Voice option", content, Width - 16f, RowHeight);
            var toggle = item.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = item.gameObject.AddComponent<Image>();
            toggle.colors = tint;
            itemText = Label("Voice name", item, 12f, Width - 64f);
            var marker = Rect("Selected", item, 10f, 10f);
            marker.localRotation = Quaternion.Euler(0, 0, 45f);
            marker.anchoredPosition = new Vector2(26f - Width / 2, 0);
            toggle.graphic = marker.gameObject.AddComponent<Image>();
            toggle.graphic.color = sample.color;
            template.gameObject.SetActive(false);
            options.Add(new OptionData("Девушка"));
            options.Add(new OptionData("Гоблин (Пучков)"));
            RefreshShownValue();
        }

        static RectTransform Rect(string label, Transform parent, float width, float height)
        {
            var rect = (RectTransform)new GameObject(label, typeof(RectTransform)).transform;
            rect.gameObject.layer = parent.gameObject.layer;
            rect.SetParent(parent, false);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        static Material Frame(RectTransform rect, Material source, float height)
        {
            var frame = new Material(source);
            frame.SetFloat("_Shape", Width / height);
            frame.SetFloat("_Stroke", 1.7f / height);
            rect.gameObject.AddComponent<Image>().material = frame;
            return frame;
        }

        protected override GameObject CreateDropdownList(GameObject source)
        {
            expanded = true;
            arrow.localRotation = Quaternion.Euler(0, 0, 180f);
            return base.CreateDropdownList(source);
        }

        protected override void DestroyBlocker(GameObject blocker)
        {
            expanded = false;
            dismissedFrame = Time.frameCount;
            arrow.localRotation = Quaternion.identity;
            base.DestroyBlocker(blocker);
        }

        public bool ConsumeEscape()
        {
            // EventSystem may already have handled Cancel in the same frame.
            if (!expanded) return dismissedFrame == Time.frameCount;
            Hide();
            return true;
        }

        protected override void OnDestroy()
        {
            if (fieldFrame) Destroy(fieldFrame);
            if (listFrame) Destroy(listFrame);
            base.OnDestroy();
        }
    }
}
