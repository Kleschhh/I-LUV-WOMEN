using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle1
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class MovesCounter : MonoBehaviour
    {
        [SerializeField] Sprite[] digits;
        readonly List<Image> images = new();

        void OnEnable()
        {
            TilePlayer.MovesChanged += Show;
            Show(TilePlayer.Moves);
        }

        void OnDisable()
        {
            TilePlayer.MovesChanged -= Show;
        }

        void Show(int moves)
        {
            string number = moves.ToString();
            while (images.Count < number.Length)
            {
                var digit = new GameObject("Digit", typeof(Image)).GetComponent<Image>();
                digit.transform.SetParent(transform, false);
                digit.gameObject.layer = gameObject.layer;
                digit.raycastTarget = false;
                digit.preserveAspect = true;
                images.Add(digit);
            }

            Rect area = ((RectTransform)transform).rect;
            float spacing = Mathf.Min(area.height * .95f, area.width / number.Length);
            for (int i = 0; i < images.Count; i++)
            {
                Image image = images[i];
                image.enabled = i < number.Length;
                if (!image.enabled) continue;

                image.sprite = digits[number[i] - '0'];
                image.rectTransform.sizeDelta = new Vector2(spacing, area.height);
                float x = (i - (number.Length - 1) * .5f) * spacing;
                image.rectTransform.anchoredPosition = new Vector2(x, 0f);
            }
        }
    }
}
