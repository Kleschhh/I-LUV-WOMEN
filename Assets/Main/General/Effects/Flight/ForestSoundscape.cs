using UnityEngine;
using Puzzle1;

namespace Hackathon.Effects
{
    // Local to the level so retrying or leaving it also disposes the voices.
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

        AudioSource tune, breeze, birds, feet, leaves;
        readonly System.Random random = new System.Random();
        Vector3 lastPosition;
        int previousCoins, birdIndex = -1, stepIndex = -1;
        float nextCall, stepTimer, fade;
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
            tune=Voice(); breeze=Voice(); birds=Voice(); feet=Voice(); leaves=Voice();
        }

        void Loop(AudioSource voice, AudioClip clip)
        {
            voice.loop=true;
            voice.clip=clip;
            voice.volume=0;
            if(clip) voice.Play();
        }

        void OnEnable()
        {
            Loop(tune,music);
            Loop(breeze,wind);
            nextCall=Time.time+1.6f;
            fade=stepTimer=0;
            started=false;
        }

        void OnDisable()
        {
            if(tune) tune.Stop();
            if(breeze) breeze.Stop();
            if(birds) birds.Stop();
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
            fade=Mathf.Min(1,fade+Time.unscaledDeltaTime*1.35f);
            tune.volume=musicVolume*fade;
            breeze.volume=windVolume*fade;
            if(Time.time>=nextCall)
            {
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
