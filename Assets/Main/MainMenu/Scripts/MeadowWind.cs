using UnityEngine;

namespace Hackathon.Menu
{
    public sealed class MeadowWind : MonoBehaviour
    {
        [SerializeField, Range(0, 15)] float degrees = 6f;
        [SerializeField, Min(0)] float speed = 1.8f;

        struct Plant
        {
            public Transform root;
            public Quaternion rest;
            public float phase;
        }

        Plant[] plants;

        [SerializeField] Color nightTint = new Color(.55f, .45f, .235f);
        [SerializeField] VillageNight menuLighting;

        void OnEnable()
        {
            if (menuLighting) return;

            // Keep the shared daytime materials unchanged outside this scene.
            var tint = new MaterialPropertyBlock();
            tint.SetColor("_BaseColor", nightTint);
            foreach (var mesh in GetComponentsInChildren<MeshRenderer>())
                mesh.SetPropertyBlock(tint);
        }

        void Awake()
        {
            if (menuLighting) menuLighting.TintPlants(this, nightTint);

            plants = new Plant[transform.childCount];
            for (int i = 0; i < plants.Length; i++)
            {
                Transform root = transform.GetChild(i);
                Vector3 p = root.position;
                plants[i] = new Plant { root = root, rest = root.localRotation, phase = p.x * 2f + p.z * 1.3f };
            }
        }

        void Update()
        {
            float t = Time.unscaledTime * speed;
            foreach (var plant in plants)
            {
                float wave = Mathf.Sin(t - plant.phase) + .28f * Mathf.Sin(2.4f * t - plant.phase);
                float bend = degrees * (.35f + .65f * wave);
                plant.root.localRotation = Quaternion.AngleAxis(bend, Vector3.back) * plant.rest;
            }
        }
    }
}
