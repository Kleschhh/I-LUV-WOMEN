using System.Collections.Generic;
using UnityEngine;

namespace Hackathon.Menu
{
    // Tone down daylight materials without changing the village prefabs or window lights.
    public sealed class VillageNight : MonoBehaviour
    {
        [SerializeField] Color tint = new Color(.57f, .62f, .73f);

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int Smoothness = Shader.PropertyToID("_Smoothness");

        // Share scene-local variants so URP can keep these renderers in the SRP Batcher.
        readonly Dictionary<(Material source, Color color, bool plant), Material> variants = new();
        readonly List<Material> slots = new();

        void Awake()
        {
            Apply(this, tint, false);
        }

        internal void TintPlants(MeadowWind group, Color color)
        {
            Apply(group, color, true);
        }

        void Apply(Component group, Color color, bool plant)
        {
            foreach (var mesh in group.GetComponentsInChildren<MeshRenderer>())
            {
                if (!plant && mesh.GetComponentInParent<MeadowWind>()) continue;

                mesh.GetSharedMaterials(slots);
                for (int i = 0; i < slots.Count; i++)
                {
                    var source = slots[i];
                    if (!source || !source.HasProperty(BaseColor)) continue;
                    if (!plant && !source.HasProperty(Smoothness)) continue;

                    var key = (source, color, plant);
                    if (!variants.TryGetValue(key, out var night))
                    {
                        night = new Material(source);
                        night.SetColor(BaseColor, plant ? color : source.GetColor(BaseColor) * color);
                        if (!plant) night.SetFloat(Smoothness, .08f);
                        variants.Add(key, night);
                    }
                    slots[i] = night;
                }
                mesh.SetSharedMaterials(slots);
            }
            slots.Clear();
        }

        void OnDestroy()
        {
            foreach (var material in variants.Values) Destroy(material);
        }
    }
}
