using UnityEngine;
using UnityEngine.UI;

namespace Hackathon.Menu
{
    [RequireComponent(typeof(Button))]
    public sealed class LevelCell : MonoBehaviour
    {
        [SerializeField] Text number;
        [SerializeField] RawImage preview;
        [SerializeField] GameObject padlock, ornament, captionShade, bossRibbon;

        public Button Button => GetComponent<Button>();

        public void Show(int index, LevelCatalog catalog)
        {
            bool open = catalog.CanPlay(index);
            var texture = open ? catalog.Screenshot(index) : null;
            Button.interactable = open;
            number.text = (index + 1).ToString();
            number.color = open ? new Color(1f, .917f, .73f) : new Color(.65f, .73f, .73f);
            padlock.SetActive(!open);
            var prefab = catalog.Prefab(index);
            bossRibbon.SetActive(prefab && prefab.name.EndsWith("_Boss", System.StringComparison.OrdinalIgnoreCase));
            ornament.SetActive(open && !texture);
            captionShade.SetActive(texture != null);
            preview.enabled = texture != null;
            preview.texture = texture;
            if (!texture) return;

            // Centre-crop without squashing the image or requiring a Sprite import.
            var size = preview.rectTransform.rect.size;
            float ratio = size.x * texture.height / (size.y * texture.width);
            float w = Mathf.Min(1f, ratio), h = Mathf.Min(1f, 1f / ratio);
            preview.uvRect = new Rect((1f - w) / 2f, (1f - h) / 2f, w, h);
        }
    }
}
