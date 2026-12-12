
using UnityEngine;
using UnityEngine.EventSystems;

namespace Hackathon.Menu
{
    public class UIButtonHoverSound : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] private AudioClip hoverSound;
        [SerializeField] private float volume = 1f;

        private AudioSource audioSource;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();

            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (hoverSound == null)
                return;

            audioSource.PlayOneShot(hoverSound, volume);
        }
    }
}
