using UnityEngine;

namespace Hackathon.Intro
{
    [RequireComponent(typeof(Light))]
    public sealed class Firelight : MonoBehaviour
    {
        Light flame;
        float brightness;

        void Awake()
        {
            flame = GetComponent<Light>();
            brightness = flame.intensity;
        }

        void Update()
        {
            float t = Time.unscaledTime;
            flame.intensity = brightness * (1f + .06f * Mathf.Sin(6 * t)
                + .035f * Mathf.Sin(10.2f * t) + .13f * (Mathf.PerlinNoise(t * 3, 0) - .5f));
        }
    }
}
