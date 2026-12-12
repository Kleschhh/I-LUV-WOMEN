using UnityEngine;

namespace Hackathon.Effects
{
    [DisallowMultipleComponent]
    public sealed class FernHover : MonoBehaviour
    {
        [Min(0)] public float lift = .055f;
        [Min(.1f)] public float period = 2.45f;
        public float degreesPerSecond = 34;
        [Range(0,1)] public float phase;
        Vector3 origin;
        Quaternion rest;

        void Awake() => RememberPose();
        public void RememberPose()
        {
            origin = transform.localPosition;
            rest = transform.localRotation;
        }
        void Update() => Sample(Time.time);
        public void Sample(float time)
        {
            float wave = (time / Mathf.Max(.1f,period) + phase)*2*Mathf.PI;
            transform.localPosition = origin + Vector3.up*(lift*Mathf.Sin(wave));
            transform.localRotation = Quaternion.Euler(0,time*degreesPerSecond,0) * rest *
                Quaternion.Euler(5*Mathf.Cos(wave),0,3*Mathf.Sin(wave));
        }
    }
}
