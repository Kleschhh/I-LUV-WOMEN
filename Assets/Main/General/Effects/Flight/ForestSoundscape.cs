using UnityEngine;
using Puzzle1;

namespace Hackathon.Effects
{
    // The level schedules calls and owns short player sounds. ChapterAudio owns the sustained mix.
    [DisallowMultipleComponent]
    public sealed class ForestSoundscape : MonoBehaviour
    {
        public Transform player;
        public AudioClip music, wind, pickup;
        public AudioClip[] calls, steps;
        [Range(0,1)] public float musicVolume = .26f;
        [Range(0,1)] public float windVolume = .14f;
        [Range(0,1)] public float birdVolume = .097f;
        [Range(0,1)] public float stepVolume = .43f;
        [Range(0,1)] public float pickupVolume = .32f;
        [Min(.05f)] public float stepInterval = .29f;
        public Vector2 birdsInterval = new Vector2(4.5f,10f);

        AudioSource feet, leaves;
        ChapterAudio audioBed;
        readonly System.Random random = new System.Random();
        Vector3 lastPosition;
        int previousCoins, birdIndex = -1, stepIndex = -1;
        float nextCall, stepTimer;
        bool started;

        AudioSource Voice()
        {
            var a=gameObject.AddComponent<AudioSource>();
            a.playOnAwake=false;
            a.spatialBlend=0;
            a.dopplerLevel=0;
            return a;
        }

        void Awake()
        {
            feet=Voice(); leaves=Voice();
        }

        public void Bind(ChapterAudio bed)
        {
            audioBed=bed;
            bed.Enter(this);
        }

        void Start()
        {
            // Support standalone prefab previews without a puzzle manager.
            if(!audioBed) Bind(gameObject.AddComponent<ChapterAudio>());
        }

        void OnEnable()
        {
            nextCall=Time.time+1.6f;
            stepTimer=0;
            started=false;
        }

        void OnDisable()
        {
            if(feet) feet.Stop();
            if(leaves) leaves.Stop();
        }

        float Range(float min,float max) => Mathf.Lerp(min,max,(float)random.NextDouble());

        void Variant(AudioSource voice, AudioClip[] clips, ref int index, float volume)
        {
            if(clips==null || clips.Length==0) return;
            index=(index+1+random.Next(Mathf.Max(1,clips.Length-1)))%clips.Length;
            voice.pitch=Range(.92f,1.08f);
            if(clips[index]) voice.PlayOneShot(clips[index],volume);
        }

        void LateUpdate()
        {
            if(Time.time>=nextCall)
            {
                var birds=audioBed.Birds;
                birds.panStereo=Range(-.55f,.55f);
                Variant(birds,calls,ref birdIndex,birdVolume*Range(.66f,1));
                nextCall=Time.time+Range(birdsInterval.x,birdsInterval.y);
            }

            // Start() positions the player and resets the counter. Ignore that initial teleport.
            if(!started)
            {
                started=true;
                previousCoins=TilePlayer.Coins;
                if(player) lastPosition=player.localPosition;
                return;
            }
            if(TilePlayer.Coins>previousCoins && pickup)
            {
                leaves.pitch=1+.045f*Mathf.Clamp(TilePlayer.Coins-1,0,3);
                leaves.PlayOneShot(pickup,pickupVolume);
            }
            previousCoins=TilePlayer.Coins;
            if(!player) return;
            Vector3 delta=player.localPosition-lastPosition;
            lastPosition=player.localPosition;
            delta.y=0;
            stepTimer-=Time.deltaTime;
            if(delta.sqrMagnitude>.0000001f && stepTimer<=0)
            {
                Variant(feet,steps,ref stepIndex,stepVolume*Range(.85f,1));
                stepTimer=stepInterval;
            }
        }
    }
}
