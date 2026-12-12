using UnityEngine;

namespace Hackathon.Menu
{
    [RequireComponent(typeof(Camera))]
    public sealed class MenuFraming : MonoBehaviour
    {
        [SerializeField] Transform village;
        [SerializeField] RectTransform column;
        Camera view;
        float lastAspect;

        void Awake()
        {
            view = GetComponent<Camera>();
            LateUpdate();
        }

        void LateUpdate()
        {
            float aspect = view.aspect;
            if (Mathf.Approximately(aspect, lastAspect)) return;
            lastAspect = aspect;

            // Keep the heroine at 65% of the width as the window changes size.
            float halfHeight = Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad * .5f);
            Vector3 position = transform.position;
            position.x = .30f * position.z * halfHeight * aspect;
            transform.position = position;
            if (village)
            {
                float height = 2.002f * village.localPosition.z * halfHeight;
                village.localScale = new Vector3(height * aspect, height, 1f);
            }
            column.localScale = Vector3.one * Mathf.Clamp(aspect / (16f / 9f), 1f, 1.12f);
        }
    }
}

