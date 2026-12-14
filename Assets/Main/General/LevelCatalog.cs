using UnityEngine;

namespace Hackathon
{
    // One ordered list for both the menu and the gameplay scene. Indices start at zero.
    public sealed class LevelCatalog : ScriptableObject
    {
        public const int Count = 20;

        [System.Serializable]
        struct Entry
        {
            public GameObject prefab;
            public Texture2D screenshot;
        }

        [SerializeField] Entry[] levels = new Entry[Count];

        bool HasEntry(int index) => index >= 0 && index < Count && levels != null && index < levels.Length;
        public GameObject Prefab(int index) => HasEntry(index) ? levels[index].prefab : null;
        public Texture2D Screenshot(int index) => HasEntry(index) ? levels[index].screenshot : null;
        public bool CanPlay(int index) => index >= 0 && index < LevelProgress.UnlockedCount && Prefab(index);
    }
}
