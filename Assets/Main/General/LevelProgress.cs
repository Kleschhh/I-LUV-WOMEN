using UnityEngine;

namespace Hackathon
{
    public static class LevelProgress
    {
        const string Key = "Progress.UnlockedLevels";
        public static int UnlockedCount => Mathf.Clamp(PlayerPrefs.GetInt(Key, 1), 1, LevelCatalog.Count);

        // A selection survives the intro, but not a fresh play session or a scene reload.
        static int selected;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSelection() => selected = 0;

        public static bool TrySelect(LevelCatalog catalog, int index)
        {
            if (!catalog || !catalog.CanPlay(index)) return false;
            selected = index;
            return true;
        }

        public static int TakeSelection()
        {
            int index = selected;
            selected = 0;
            return index;
        }

        public static void Complete(int index)
        {
            // Replaying older levels or finishing the last level cannot move the frontier.
            int unlocked = UnlockedCount;
            if (index != unlocked - 1 || unlocked == LevelCatalog.Count) return;
            PlayerPrefs.SetInt(Key, unlocked + 1);
            PlayerPrefs.Save();
        }
    }
}
