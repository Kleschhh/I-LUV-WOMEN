using UnityEngine;

namespace Hackathon.Menu
{
    // Tone down daylight materials without changing the village prefabs or window lights.
    public sealed class VillageNight : MonoBehaviour
    {
        [SerializeField] Color tint = new Color(.57f, .62f, .73f);

        void Awake()
        {
            int baseColor = Shader.PropertyToID("_BaseColor");
            int smoothness = Shader.PropertyToID("_Smoothness");
            var properties = new MaterialPropertyBlock();
            foreach (var mesh in GetComponentsInChildren<MeshRenderer>())
            {
                if (mesh.GetComponentInParent<MeadowWind>()) continue;

                var materials = mesh.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    var mat = materials[i];
                    if (!mat.HasProperty(smoothness) || !mat.HasProperty(baseColor)) continue;

                    properties.SetColor(baseColor, mat.GetColor(baseColor) * tint);
                    properties.SetFloat(smoothness, .08f);
                    mesh.SetPropertyBlock(properties, i);
                }
            }
        }
    }
}
