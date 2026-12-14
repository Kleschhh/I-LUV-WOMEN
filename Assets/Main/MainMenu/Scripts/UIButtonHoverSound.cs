using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hackathon.Menu
{
    [RequireComponent(typeof(AudioSource), typeof(Button))]
    public sealed class UIButtonHoverSound : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] private AudioClip hoverSound;
        [SerializeField, Range(0, 1)] private float volume = .4f;

        public void SetClip(AudioClip clip) => hoverSound = clip;

        private AudioSource audioSource;
        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
            // RequireComponent does not repair previously saved instances.
            if (!TryGetComponent(out audioSource))
                audioSource = GameSettings.CreateSource(gameObject);
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!hoverSound || !button || !button.IsInteractable())
                return;

            audioSource.PlayOneShot(hoverSound, volume);
        }
    }
}
