using Hackathon;
using Hackathon.Effects;
using Hackathon.Intro;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Puzzle1
{
    // One continuous strip of forest. All shots and contact points share the same world coordinates.
    public sealed class HazelTrail : MonoBehaviour
    {
        public Camera lens;
        public Animator girl;
        public Transform squirrel, cone, leaf;
        public Transform[] motes;
        public Light key, glint;
        public Button skip;
        public AudioClip score, crickets, tap, sweep, laugh, chime;
        public AudioClip[] steps;
        readonly Dictionary<string,Transform> bones = new();
        Transform head, chest, jaw;
        AudioSource effects, bed, music;
        WindRibbonEmitter ribbon;
        System.Action next;
        float clock, foot, nextFoot;
        bool leaving, moving, paused;
        public float Elapsed => clock;

        public void Play(System.Action onEnd)
        {
            next = onEnd;
            ribbon = FindFirstObjectByType<WindRibbonEmitter>();
            if (ribbon && ribbon.enabled) ribbon.enabled = false;
            else ribbon = null;
            foreach (var t in squirrel.GetComponentsInChildren<Transform>()) bones[t.name] = t;
            jaw = bones["jaw_02"];
            head = girl.GetBoneTransform(HumanBodyBones.Head);
            chest = girl.GetBoneTransform(HumanBodyBones.Chest);
            girl.applyRootMotion = false;
            girl.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            girl.Play("Base Layer.Running", 0, .1f);
            moving = true;
            effects = GameSettings.CreateSource(gameObject);
            music = GameSettings.CreateSource(gameObject, true);
            bed = GameSettings.CreateSource(gameObject);
            music.clip = score; bed.clip = crickets;
            music.volume = bed.volume = 0;
            music.loop = bed.loop = true;
            music.Play(); bed.Play();
            skip.onClick.AddListener(Leave);
            nextFoot = .28f;
            Pose();
        }

        void OnDisable()
        {
            if (ribbon) ribbon.enabled = true;
        }

        void Leave()
        {
            if (leaving || PauseMenuController.BlocksInput || next == null) return;
            leaving = true;
            skip.gameObject.SetActive(false);
            IrisTransition.ChangeLevel(next);
        }

        static float U(float t, float a, float b) => Mathf.InverseLerp(a,b,t);
        float Ease(float a, float b) => Mathf.SmoothStep(0,1,U(clock,a,b));
        static float Arc(float u) => 4*u*(1-u);
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);

        void Update()
        {
            if (next == null) return;
            if (paused != (Time.timeScale == 0))
            {
                paused = !paused;
                foreach (var source in new[]{music,bed,effects})
                    if (paused) source.Pause(); else source.UnPause();
            }
            if (paused) return;
            if (leaving)
            {
                music.volume = Mathf.MoveTowards(music.volume,0,Time.deltaTime);
                bed.volume = Mathf.MoveTowards(bed.volume,0,Time.deltaTime);
                return;
            }
            if (IrisTransition.EnteringGame) return;
            if (Keyboard.current?.spaceKey.wasPressedThisFrame == true) { Leave(); return; }
            float old = clock;
            clock += Mathf.Min(.06f,Time.deltaTime);
            music.volume = .54f * Ease(0,1);
            bed.volume = .32f * Ease(0,.7f);
            bool run = clock < 3.46f || clock >= 13.65f;
            if (moving != run)
            {
                moving = run;
                girl.CrossFadeInFixedTime(run ? "Base Layer.Running" : "Base Layer.Idle_4", .18f);
                if (run) nextFoot = clock + .14f;
            }
            girl.speed = clock < 3.46f ? .71f : moving ? 1.09f : .76f;
            void Cue(float at, AudioClip sound, float gain)
            {
                if (old < at && clock >= at) effects.PlayOneShot(sound,gain);
            }
            if (run && clock >= nextFoot)
            {
                effects.PlayOneShot(steps[(int)foot++ % steps.Length],clock<4?.19f:.32f);
                nextFoot += clock<4?.446f:.29f;
            }
            Cue(3.18f,sweep,.075f); Cue(3.72f,tap,.38f); Cue(4.18f,tap,.13f);
            Cue(5.41f,laugh,.12f); Cue(6.11f,sweep,.12f); Cue(7.23f,sweep,.11f);
            Cue(8.47f,sweep,.15f); Cue(9.26f,steps[1],.4f);
            Cue(10.03f,chime,.21f); Cue(12.06f,tap,.16f); Cue(12.49f,laugh,.18f);
            Cue(13.13f,sweep,.24f);
            if (clock >= 17.45f) Leave();
        }

        void LateUpdate()
        {
            if (next != null && !paused && Time.deltaTime > 0) Pose();
        }

        void Pose()
        {
            float t=clock;
            float walk=Mathf.Min(t,3.46f), chase=Mathf.Max(0,t-13.65f);
            float z=(walk-3.46f)*1.12f+chase*chase*2.7f-Mathf.Pow(Mathf.Max(0,chase-.61f),2)*2.7f;
            float hop=Mathf.Pow(Mathf.Max(0,Mathf.Sin(walk*7.04f)),2)*(1-Ease(3.1f,3.46f));
            float duck=Ease(3.72f,3.88f)*(1-Ease(3.94f,4.46f));
            float look=Ease(4.06f,4.85f)*(1-Ease(8.54f,9.42f));
            float tilt=look*(-41+24*Ease(5.72f,7.88f))+duck*27+9*Ease(9,10)*(1-Ease(13,13.7f));
            float turn=look*(-17+31*Ease(6,7)-24*Ease(7.2f,8.35f));
            girl.transform.SetPositionAndRotation(V(.085f*Mathf.Sin(z*1.6f),.019f+.073f*hop-.065f*duck,z),
                Quaternion.Euler(0,180+turn*.45f+5*Mathf.Sin(z*1.3f),0));
            if (chest) chest.rotation=Quaternion.Euler(tilt*.35f,0,duck*6)*chest.rotation;
            head.rotation=Quaternion.Euler(tilt*.65f,turn*.55f,duck*8-4*look)*head.rotation;
            key.transform.position=girl.transform.position+V(.58f,1.3f,1.1f);
            float fall=U(t,3.02f,3.72f),bounce=U(t,3.72f,4.18f),roll=U(t,4.18f,4.64f);
            cone.position=V(-.09f*(1-fall)+.45f*bounce+.18f*roll,
                .99f+2.19f*(1-fall*fall)-.92f*bounce*bounce+.19f*Arc(bounce)+.05f*Arc(roll),
                .015f+.23f*bounce+.08f*roll);
            cone.rotation=Quaternion.Euler(430*fall+290*bounce+90*roll,30,18+55*bounce);
            Animal(t);
            Frame(t);
            for (int i=0;i<motes.Length;i++)
            {
                var m=motes[i];
                float u=t*(.65f+.13f*(i%6))+i*3.79f;
                float size=(.108f+.125f*Mathf.Pow(.5f+.5f*Mathf.Sin(u*1.8f),3));
                m.localScale=Vector3.one*size;
                m.position=V((i%2==0?1:-1)*(.68f+((i*37)%29)*.105f)+.21f*Mathf.Sin(u),
                    .14f+((i*23)%41)*.055f+.14f*Mathf.Cos(1.34f*u),-6+(i*19%109)*.193f+.27f*Mathf.Sin(u*.57f));
                m.rotation=lens.transform.rotation;
            }
        }

        void Animal(float t)
        {
            var a=V(-.64f,2.38f,.76f); var b=V(.74f,2.13f,2.07f);
            var c=V(-.83f,1.76f,3.65f); var d=V(-.57f,0,4.3f); var end=V(.08f,0,5.02f);
            float hop=0, pitch=0;
            Vector3 Jump(Vector3 from,Vector3 to,float start,float stop,float height)
            {
                float u=U(t,start,stop);
                hop=Arc(u);
                pitch=(u-.5f)*72*hop;
                return Vector3.Lerp(from,to,u)+Vector3.up*(height*hop);
            }
            Vector3 p=t<7.2f?Jump(a,b,6.03f,6.88f,.59f):
                t<8.43f?Jump(b,c,7.2f,8.06f,.54f):
                t<10.82f?Jump(c,d,8.43f,9.26f,.43f):Vector3.Lerp(d,end,Ease(10.82f,11.86f));
            float dash=Mathf.Max(0,t-13.07f);
            float scamp=Ease(10.78f,11.03f)*(1-Ease(11.62f,11.93f))+Ease(13.07f,13.38f);
            float cycle=t*18, step=Mathf.Sin(cycle)*scamp;
            float grab=Ease(11.67f,12.05f)*(1-Ease(12.06f,12.52f));
            p+=V(.29f*Mathf.Sin(dash*3),.062f*scamp*(1-Mathf.Cos(cycle)),2.51f*dash*Ease(13.07f,13.62f));
            float yaw=156-110*Ease(5.6f,6.04f)-91*Ease(6.89f,7.19f)+62*Ease(8.08f,8.44f)
                    +51*Ease(9.32f,9.78f)-37*Ease(10.8f,11.86f)+116*Ease(12.18f,12.63f)-147*Ease(12.73f,13.16f);
            squirrel.SetPositionAndRotation(p+Vector3.up*.235f,Quaternion.Euler(pitch+step*8,yaw,0));
            void Bone(string name,float x,float y=0,float z=0)=>bones[name].localRotation=Quaternion.Euler(x,y,z);
            Bone("spine2",-13+30*grab+6*step-15*Ease(12.1f,12.6f)*(1-Ease(12.72f,13.07f)));
            Bone("head",-5+grab*17+5*Mathf.Sin(t*6),9*Mathf.Sin(t*3),7*Mathf.Sin(t*4));
            Bone("tail_01",11-17*hop+step*14,22*Mathf.Sin(t*4)); Bone("tail1",8*Mathf.Sin(t*6),0,11*Mathf.Cos(t*3));
            Bone("tail2",12*Mathf.Cos(t*5),9*Mathf.Sin(t*4));
            for(int i=0;i<2;i++){
                string side=i==0?".L":".R";
                float stride=step*28+hop*34;
                Bone("clavicle"+side,10-stride); Bone("frontLwr"+side,-12-14*hop);
                Bone("rearUpr"+side,stride); Bone("rearLwr"+side,-stride*.56f);
                Bone("ear"+side+"_01",6*Mathf.Sin(t*12+i));
            }
            float taken=Ease(11.93f,12.11f);
            leaf.position=Vector3.Lerp(V(.29f,.07f,5.44f),jaw.position+squirrel.forward*.116f-Vector3.up*.034f,taken);
            leaf.rotation=Quaternion.Slerp(Quaternion.Euler(-9,33,7),squirrel.rotation*Quaternion.Euler(9,53,9*Mathf.Sin(10*t)),taken);
            leaf.localScale=Vector3.one*Mathf.Lerp(.48f,.34f,taken);
            glint.transform.position=leaf.position+Vector3.up*.19f;
            glint.intensity=.27f+.055f*Mathf.Sin(t*4)+.47f*Ease(11.92f,12.1f)*(1-Ease(12.1f,12.6f));
        }

        void Frame(float t)
        {
            Vector3 h=girl.transform.position, s=squirrel.position;
            void Shot(Vector3 from,Vector3 target,float fov)
            {
                lens.transform.SetPositionAndRotation(from,Quaternion.LookRotation(target-from));
                lens.fieldOfView=fov;
            }
            if(t<2.78f){
                float k=Ease(0,3);
                Shot(V(-.95f+.56f*k,.66f+.18f*k,h.z+2.65f-.66f*k),V(0,.54f,h.z),39);
            }else if(t<5.13f){
                float k=Ease(3.05f,4.96f);
                Shot(V(.8f+.38f*k,1.04f-.36f*k,1.41f-k*.63f),V(0,1.02f-.2f*k,h.z),43-9*k);
            }else if(t<8.39f){
                float k=Ease(5.13f,8.39f);
                Shot(V(-.18f+.13f*k,1.88f+.5f*k,s.z-1.78f),s+V(0,-.013f,.04f),34);
            }else if(t<9.91f){
                Shot(V(1.29f,.6f,3.19f),Vector3.Lerp(s,V(-.43f,.27f,4.32f),Ease(9.07f,9.77f)),41);
            }else if(t<12.29f){
                float k=Ease(9.91f,12.29f);
                Shot(V(.83f,.49f,6.28f-.25f*k),V(.19f-.08f*k,.19f,5.24f),36);
            }else if(t<13.64f){
                Shot(V(.68f,.53f,3.8f),s+V(0,.05f,0),35+10*Ease(12.75f,13.64f));
            }else if(t<14.62f){
                Shot(V(-.62f,.7f,h.z+1.31f),V(0,.72f,h.z),34);
            }else{
                float k=Ease(14.62f,17.55f);
                Shot(V(-.65f+.85f*k,.89f+.75f*k,h.z-1.94f-1.22f*k),h+V(0,.53f,1.16f),44);
            }
        }
    }
}
