using UnityEngine;

namespace Puzzle1
{
    // One shared asset for the embedded forest HUD and the scene HUD.
    public sealed class TurnPresentation : ScriptableObject
    {
        public Sprite[] undo, restart;
        public AudioClip hover;
        public Shader grayscale, rewind;
        [Header("VHS")]
        [Range(.15f, 1f)] public float duration = .42f;
        [Range(0, 1)] public float interference = .62f;
        [Range(0, 1)] public float distortion = .52f;
        [Range(0, 1)] public float noise = .45f;
        [Range(0, 1)] public float chromatic = .46f;
        [Range(0, 1)] public float volume = .46f;
    }
}
