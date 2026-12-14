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
        float clock, reveal;
        int previousStep;
        Transform[] rig;
        Quaternion[] rest;
        Transform hips;
        Light rim;
        bool leaving, paused;
        public float Elapsed => clock;

        const float StepLength = .305f, ChaseStart = 13.65f, ChaseEnd = ChaseStart + 2f;
        public MeshRenderer[] ground;
        SkinnedMeshRenderer face;
        MaterialPropertyBlock mood, shade;
        static readonly int ToHead = Shader.PropertyToID("_ToHead"), Mood = Shader.PropertyToID("_Mood");
        static readonly int Walker = Shader.PropertyToID("_Walker"), AnimalPos = Shader.PropertyToID("_Animal"),
            Fern = Shader.PropertyToID("_Fern"), ConePos = Shader.PropertyToID("_Cone");

        // Each leg stays planted for just over half a cycle. Distance drives both feet and sound.
        sealed class Limb
        {
            readonly Transform thigh, shin, foot, arm, elbow, hand;
            readonly int side;
            public Limb(Animator rig,bool left)
            {
                Transform Pick(HumanBodyBones l,HumanBodyBones r)=>rig.GetBoneTransform(left?l:r);
                thigh=Pick(HumanBodyBones.LeftUpperLeg,HumanBodyBones.RightUpperLeg);
                shin=Pick(HumanBodyBones.LeftLowerLeg,HumanBodyBones.RightLowerLeg);
                foot=Pick(HumanBodyBones.LeftFoot,HumanBodyBones.RightFoot);
                arm=Pick(HumanBodyBones.LeftUpperArm,HumanBodyBones.RightUpperArm);
                elbow=Pick(HumanBodyBones.LeftLowerArm,HumanBodyBones.RightLowerArm);
                hand=Pick(HumanBodyBones.LeftHand,HumanBodyBones.RightHand);
                side=left?-1:1;
            }
            static void Aim(Transform joint, Transform child, Vector3 dir, float weight)
            {
                var swing=Quaternion.FromToRotation(child.position-joint.position,dir);
                joint.rotation=Quaternion.Slerp(Quaternion.identity,swing,weight)*joint.rotation;
            }
            public void Step(float steps, float weight, bool brisk)
            {
                float phase=Mathf.Repeat(steps+(side>0?1:0),2);
                float swing=U(phase,1.08f,2);
                float lift=Mathf.Sin(Mathf.PI*swing);
                float stride=StepLength*(.54f+2*Mathf.SmoothStep(0,1,swing)-phase);
                var target=thigh.position+V(side*.012f,0,stride);
                target.y=.057f+(brisk?.066f:.081f)*lift*lift;
                // Solve the knee in a forward-facing plane. Keep the sole level in stance.
                var ankle=foot.rotation;
                float a=Vector3.Distance(thigh.position,shin.position), b=Vector3.Distance(shin.position,foot.position);
                var delta=target-thigh.position;
                float d=Mathf.Clamp(delta.magnitude,Mathf.Abs(a-b)+.001f,a+b-.0005f);
                float along=(a*a-b*b+d*d)/(2*d);
                var bend=Vector3.ProjectOnPlane(V(side*.08f,0,1),delta).normalized;
                var knee=delta.normalized*along+bend*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
                Aim(thigh,shin,knee,weight);
                Aim(shin,foot,target-shin.position,weight);
                foot.rotation=Quaternion.Slerp(foot.rotation,Quaternion.AngleAxis(lift*(26-32*swing),Vector3.right)*ankle,weight);
                float sway=-Mathf.Cos(phase*Mathf.PI);
                Aim(arm,elbow,V(side*.31f,-1,(brisk?.68f:.46f)*sway),weight);
                Aim(elbow,hand,V(side*.2f,-.86f+.27f*sway,(brisk?.86f:.38f)+.6f*sway),weight);
            }
            public void React(float flinch,float surprise,float ready)
            {
                float w=Mathf.Clamp01(flinch+surprise+ready);
                if(w<=0)return;
                Aim(arm,elbow,V(side*(.3f+.63f*flinch),-1,.35f*surprise-.5f*ready*side),w);
                Aim(elbow,hand,V(-side*.28f,.8f*flinch+.62f*surprise-.29f*ready,.88f),w);
            }
        }
        Limb leftLeg,rightLeg;

        void Act(float steps,float weight,float duck,bool brisk)
        {
            float surprise=Ease(3.89f,4.22f)*(1-Ease(4.87f,5.3f));
            float theft=Ease(11.9f,12.25f)*(1-Ease(13.25f,13.58f));
            float ready=Ease(13.08f,13.61f)*(1-Ease(13.68f,13.95f));
            if(weight>0){
                leftLeg.Step(steps,weight,brisk);
                rightLeg.Step(steps,weight,brisk);
            }
            leftLeg.React(duck,.86f*surprise+.6f*theft,ready);
            rightLeg.React(duck,.42f*surprise+.86f*theft,ready);
            float blink=Ease(3.71f,3.8f)*(1-Ease(3.96f,4.14f));
            float smile=1-Ease(3.62f,3.77f)+.52f*Ease(5,5.6f)*(1-Ease(11.65f,12));
            mood.SetMatrix(ToHead,head.worldToLocalMatrix);
            mood.SetVector(Mood,new Vector4(smile,surprise+theft,blink,Ease(13.12f,13.58f)));
            face.SetPropertyBlock(mood);
        }

        public void Play(System.Action onEnd)
        {
            mood=new MaterialPropertyBlock();
            shade=new MaterialPropertyBlock();
            next = onEnd;
            ribbon = FindAnyObjectByType<WindRibbonEmitter>();
            if (ribbon && ribbon.enabled) ribbon.enabled = false;
            else ribbon = null;
            foreach (var t in squirrel.GetComponentsInChildren<Transform>()) bones[t.name] = t;
            jaw = bones["jaw_02"];
            cone.localScale = Vector3.one * .72f;
            head = girl.GetBoneTransform(HumanBodyBones.Head);
            chest = girl.GetBoneTransform(HumanBodyBones.Chest);
            girl.applyRootMotion = false;
            girl.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            // Use one neutral pose as a reference. From here the rig is driven entirely by distance and cues.
            girl.Play("Base Layer.Idle_4", 0, .1f);
            girl.Update(0);
            hips=girl.GetBoneTransform(HumanBodyBones.Hips);
            rig=girl.GetComponentsInChildren<Transform>();
            rest=new Quaternion[rig.Length];
            for(int i=0;i<rig.Length;i++) rest[i]=rig[i].localRotation;
            girl.enabled=false;
            leftLeg=new Limb(girl,true);
            rightLeg=new Limb(girl,false);
            face=girl.GetComponentInChildren<SkinnedMeshRenderer>();
            key.color=new Color(1,.79f,.58f);
            key.range=2.7f;
            rim=new GameObject("Canopy rim").AddComponent<Light>();
            rim.transform.SetParent(transform,false);
            rim.type=LightType.Point;
            rim.color=new Color(1,.58f,.26f);
            rim.range=2.6f;
            rim.intensity=1.56f;
            effects = GameSettings.CreateSource(gameObject);
            music = GameSettings.CreateSource(gameObject, true);
            bed = GameSettings.CreateSource(gameObject);
            music.clip = score; bed.clip = crickets;
            music.volume = bed.volume = 0;
            music.loop = bed.loop = true;
            music.Play(); bed.Play();
            skip.onClick.AddListener(Leave);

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
            if (IrisTransition.EnteringGame)
            {
                reveal=Mathf.Min(1,reveal+Time.deltaTime/.98f);
                music.volume=.25f*reveal;
                bed.volume=.25f*reveal;
                return;
            }
            if (Keyboard.current?.spaceKey.wasPressedThisFrame == true) { Leave(); return; }
            float old = clock;
            clock += Mathf.Min(.06f,Time.deltaTime);
            music.volume = Mathf.Lerp(.25f*reveal,.54f,Ease(0,1));
            bed.volume = Mathf.Lerp(.25f*reveal,.32f,Ease(0,.7f));
            void Cue(float at, AudioClip sound, float gain)
            {
                if (old < at && clock >= at) effects.PlayOneShot(sound,gain);
            }
            int step=Mathf.FloorToInt(Distance(clock)/StepLength);
            if(step>previousStep && steps.Length>0)
            {
                effects.PlayOneShot(steps[step%steps.Length],clock<4?.17f:.28f);
                previousStep=step;
            }
            Cue(3.18f,sweep,.075f); Cue(3.72f,tap,.38f); Cue(4.18f,tap,.13f);
            Cue(5.41f,laugh,.12f); Cue(6.11f,sweep,.12f); Cue(7.23f,sweep,.11f);
            Cue(8.47f,sweep,.15f); Cue(9.26f,steps[1],.4f);
            Cue(10.03f,chime,.21f); Cue(12.06f,tap,.16f); Cue(12.49f,laugh,.18f);
            Cue(13.13f,sweep,.24f);
            if (clock >= ChaseEnd) Leave();
        }

        void LateUpdate()
        {
            if (next != null && !paused && !leaving && Time.deltaTime > 0) Pose();
        }

        // Smooth acceleration from rest, a quiet stop under the branch and six quicker strides.
        static float Distance(float t)
        {
            float u=Mathf.Clamp01(t/3.46f);
            float walk=u<.2f ? 3.125f*u*u : u>.8f ? 1-3.125f*(1-u)*(1-u) : (u-.1f)*1.25f;
            float chase=Mathf.Max(0,t-ChaseStart);
            return 8*StepLength*walk+1.04f*(chase<.32f?chase*chase/.64f:chase-.16f);
        }

        void Pose()
        {
            float t=clock;
            for(int i=0;i<rig.Length;i++) rig[i].localRotation=rest[i];
            float distance=Distance(t), z=distance-8*StepLength;
            bool brisk=t>=ChaseStart;
            float weight=brisk?Ease(ChaseStart,ChaseStart+.27f):Ease(0,.36f)*(1-Ease(3.1f,3.46f));
            float steps=distance/StepLength;
            float beat=Mathf.Repeat(steps,1);
            float rise=Mathf.Pow(Mathf.Sin(Mathf.PI*beat),2);
            float sway=Mathf.Sin(Mathf.PI*(steps-.05f))*weight;
            float duck=Ease(3.72f,3.88f)*(1-Ease(3.94f,4.46f));
            float look=Ease(4.06f,4.85f)*(1-Ease(8.54f,9.42f));
            float tilt=look*(-45+24*Ease(5.72f,7.88f))+duck*27+9*Ease(13.13f,13.58f)*(1-Ease(13.64f,13.96f))+9*Ease(9,10)*(1-Ease(13,13.7f));
            float turn=look*(-17+31*Ease(6,7)-24*Ease(7.2f,8.35f));
            girl.transform.SetPositionAndRotation(V(.056f*Mathf.Sin(z*1.6f)-.02f*sway,.019f+(.039f*rise-.038f)*weight-.009f*duck+.003f*Mathf.Sin(3*t),z),
                Quaternion.Euler(0,180+turn*.45f+5*Mathf.Sin(z*1.3f),0));
            float twist=Mathf.Cos(Mathf.PI*steps)*weight;
            hips.rotation=Quaternion.Euler(0,7*twist,-3*sway)*hips.rotation;
            if (chest) chest.rotation=Quaternion.Euler(tilt*.35f+(brisk?9:3)*weight,-13*twist,duck*6+6*sway)*chest.rotation;
            head.rotation=Quaternion.Euler(tilt*.65f,turn*.55f+6*twist,duck*8-4*look-2*sway)*head.rotation;
            Act(steps,weight,duck,brisk);
            key.transform.position=girl.transform.position+V(.61f,1.36f,.91f);
            key.intensity=1.38f+.25f*Mathf.Cos(z*2.7f)-.15f*look;
            rim.transform.position=girl.transform.position+V(-.49f,1.31f,-.71f);
            float fall=U(t,3.02f,3.71f),bounce=U(t,3.756f,4.18f),roll=U(t,4.18f,4.64f);
            cone.position=V(-.09f*(1-fall)+.45f*bounce+.18f*roll,
                .957f+2.19f*(1-fall*fall)-.896f*bounce*bounce+.19f*Arc(bounce)+.05f*Arc(roll),
                .015f+.23f*bounce+.08f*roll);
            cone.rotation=Quaternion.Euler(430*fall+290*bounce+90*roll,30,18+55*bounce);
            Animal(t);
            shade.SetVector(Walker,girl.transform.position);
            shade.SetVector(AnimalPos,squirrel.position);
            shade.SetVector(Fern,leaf.position);
            shade.SetVector(ConePos,cone.position);
            foreach(var tile in ground) tile.SetPropertyBlock(shade,0);
            Frame(t);
            for (int i=0;i<motes.Length;i++)
            {
                var m=motes[i];
                float u=t*(.65f+.13f*(i%6))+i*3.79f;
                float size=(.145f+.16f*Mathf.Pow(.5f+.5f*Mathf.Sin(u*1.8f),3));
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
            p+=V(.29f*Mathf.Sin(dash*3),.062f*scamp*(1-Mathf.Cos(cycle)),1.34f*dash*Ease(13.07f,13.62f));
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
            glint.transform.position=leaf.position+Vector3.up*.19f+V(-.14f,.22f,-.41f)*Ease(12.32f,13.3f);
            glint.intensity=.24f+.46f*Ease(13,13.7f)+.055f*Mathf.Sin(t*4)+.47f*Ease(11.92f,12.1f)*(1-Ease(12.1f,12.6f));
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
                float k=.16f*Mathf.SmoothStep(0,1,reveal)+.84f*Ease(0,3);
                Shot(V(-1.22f+.73f*k,.53f+.19f*k,h.z+2.43f-.57f*k),V(0,.47f,h.z),37);
            }else if(t<5.13f){
                float k=Ease(3.57f,4.94f);
                Shot(V(.51f-.29f*k,1.04f+.23f*k,h.z+1.24f-.44f*k),V(0,.976f-.163f*k,h.z),44-18*k);
            }else if(t<8.39f){
                float k=Ease(5.13f,8.39f);
                Shot(V(-.18f+.13f*k,2.1f+.36f*k,s.z-1.88f),s+V(0,-.013f,.04f),34);
            }else if(t<9.91f){
                Shot(V(1.29f,.6f,3.19f),Vector3.Lerp(s,V(-.43f,.27f,4.32f),Ease(9.07f,9.77f)),41);
            }else if(t<12.29f){
                float k=Ease(9.91f,12.29f);
                Shot(V(.83f,.49f,6.28f-.25f*k),V(.19f-.08f*k,.19f,5.24f),36);
            }else if(t<13.06f){
                Shot(V(.68f,.53f,3.8f),s+V(0,.05f,0),35+10*Ease(12.75f,13.64f));
            }else if(t<ChaseStart+.24f){
                Shot(V(-.27f,.85f,h.z+.83f),V(0,.796f,h.z),29+6*Ease(13.51f,13.89f));
            }else{
                float k=Ease(ChaseStart+.24f,ChaseEnd);
                Shot(V(-1.06f+.43f*k,.64f+.4f*k,h.z-1.79f-.44f*k),h+V(.12f,.405f,1.18f),38);
            }
        }
    }
}
