using UnityEngine;

namespace Hackathon.Intro
{
    public static class NarrationSettings
    {
        const string Key = "Intro.Narration";
        public const int Woman = 0;
        public const int Goblin = 1;

        public static int Selected
        {
            get => PlayerPrefs.GetInt(Key, Woman) == Goblin ? Goblin : Woman;
            set
            {
                if (value == Selected) return;
                PlayerPrefs.SetInt(Key, value == Goblin ? Goblin : Woman);
                PlayerPrefs.Save();
            }
        }
    }
}
