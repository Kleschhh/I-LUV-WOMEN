using Hackathon.Effects;
using Hackathon.Intro;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Puzzle1
{
    public sealed class WolfFinale:MonoBehaviour
    {
        public AudioClip[] lines;
        public AudioClip bloom, theme;
        public Transform board, flower, leaves, lanterns, dawn, lightRing;
        public Light moon, heart;
        public Image veil;
        public TMPro.TMP_Text caption;
        public CanvasGroup subtitles;
        public Transform garden,threshold;
        public Button skip;
        BeaverReach reach;
        Transform hero,body;
        Animator animator;
        AudioSource voice;
        static readonly Vector3 Centre=new Vector3(3,-.5f,3);
        static readonly Color Gold=new Color(1,.64f,.21f);
        void Awake(){
            reach=GetComponent<BeaverReach>();hero=reach.hero;body=hero.Find("Main Woman");
            animator=body.GetComponentInChildren<Animator>();
        }
        Transform Bone(string bone)=>body.GetComponentsInChildren<Transform>().First(t=>t.name.EndsWith(":"+bone));
        void Point(string parent,string child,Vector3 dir){
            var a=Bone(parent);var b=Bone(child);
            a.rotation=Quaternion.FromToRotation(b.position-a.position,dir)*a.rotation;
        }
        static IEnumerator Tween(float length,System.Action<float> f){
            for(float t=0;t<length;t+=Time.deltaTime){f(Mathf.SmoothStep(0,1,t/length));yield return null;}f(1);
        }
        void Fade(Color c,float a){c.a=a;veil.color=c;}
        public IEnumerator Fall(Animator a,bool snare){
            var origin=hero.localPosition;var r=body.localRotation;
            var back=-hero.forward;
            yield return Tween(.22f,t=>{
                Fade(snare?Gold:Color.cyan,.68f*(1-t));
                hero.localPosition=origin+back*(.27f*t)+Vector3.up*(.1f*Mathf.Sin(t*Mathf.PI));
                body.localRotation=r*Quaternion.AngleAxis(-18*t,Vector3.right);
            });
            a.enabled=false;
            var bones=body.GetComponentsInChildren<Transform>().ToArray();
            var rest=bones.Select(b=>b.localRotation).ToArray();
            foreach(string side in new[]{"Left","Right"}){
                float s=side=="Left"?-1:1;
                Vector3 sideDir=hero.right*s;
                Point(side+"UpLeg",side+"Leg",hero.forward+sideDir*.33f+Vector3.up*.29f);
                Point(side+"Leg",side+"Foot",hero.forward-Vector3.up*.36f);
                Point(side+"Arm",side+"ForeArm",sideDir*.45f-hero.forward*.48f-Vector3.up);
                Point(side+"ForeArm",side+"Hand",-Vector3.up-hero.forward*.4f);
            }
            var target=bones.Select(b=>b.localRotation).ToArray();
            yield return Tween(.44f,t=>{
                for(int i=1;i<bones.Length;i++)bones[i].localRotation=Quaternion.Slerp(rest[i],target[i],t);
                body.localRotation=r*Quaternion.Euler(-18+26*t,0,6*t);
                hero.localPosition=origin+back*(.27f+.21f*t)-Vector3.up*(.36f*t*t);
            });
            yield return new WaitForSeconds(.85f);
        }
        void Menu(){
            if(!enabled)return;
            enabled=false;Time.timeScale=1;SceneManager.LoadScene("MainMenu");
        }
        void Shot(Vector3 from,Vector3 to,float fov){
            var c=reach.eye;c.fieldOfView=fov;c.transform.localPosition=Centre+from;
            c.transform.LookAt(transform.TransformPoint(Centre+to));
        }
        void Subtitle(int i,string text){
            voice.Stop(); if(i>=0){voice.clip=lines[i];voice.Play();}caption.text=text;subtitles.alpha=0;
        }
        public IEnumerator Begin(Transform beast){
            var hud=reach.hud;foreach(var image in hud.GetComponentsInChildren<RawImage>())if(image.transform.parent==hud.transform)image.enabled=false;hud.counter.SetActive(false);hud.restart.gameObject.SetActive(false);
            voice=Hackathon.GameSettings.CreateSource(gameObject);
            var bed=GetComponentInChildren<ForestSoundscape>();
            bed.music=theme;bed.musicVolume=.22f;bed.birdVolume=0;
            bed.Bind(Puzzle1Manager.@this.GetComponent<ChapterAudio>());
            voice.PlayOneShot(bloom,.63f);
            var skin=beast.GetComponentInChildren<SkinnedMeshRenderer>();
            var props=new MaterialPropertyBlock();
            var view=reach.eye.transform;var oldPos=view.localPosition;var oldRot=view.localRotation;
            var target=beast.localPosition+Vector3.up*.39f;
            var cameraOffset=new Vector3(.72f,1.1f,-1.73f);
            var towards=Quaternion.LookRotation(-cameraOffset);
            var startRotation=beast.localRotation;
            yield return Tween(2.4f,t=>{
                view.localPosition=Vector3.Lerp(oldPos,target+cameraOffset,t);
                view.localRotation=Quaternion.Slerp(oldRot,towards,t);
                beast.localRotation=Quaternion.Slerp(startRotation,Quaternion.Euler(0,157,0),Mathf.Clamp01(3*t));
                props.SetFloat("_Fade",Mathf.Clamp01((t-.43f)*2.34f));skin.SetPropertyBlock(props);
                beast.localScale=Vector3.one*(1+t*.28f);
                Fade(new Color(.01f,.025f,.06f),Mathf.Clamp01((t-.87f)*8));
            });
            garden.gameObject.SetActive(true);beast.gameObject.SetActive(false);board.gameObject.SetActive(false);
            foreach(var x in GetComponent<WolfChapter>().stones.Concat(GetComponent<WolfChapter>().bushes))x.gameObject.SetActive(false);
            hero.localPosition=Centre;hero.Find("Player compass").gameObject.SetActive(false);
            GetComponent<TilePlayer>().enabled=false;hero.localRotation=Quaternion.Euler(0,180,0);
            animator.Play("Base Layer.Idle_4",0,0);animator.Update(0);animator.enabled=false;
            var arms=body.GetComponentsInChildren<Transform>().Where(t=>t.name.EndsWith("Arm")).ToArray();
            var forearms=arms.Where(t=>t.name.EndsWith("ForeArm")).ToArray();
            var initial=arms.Select(t=>t.localRotation).ToArray();
            foreach(string side in new[]{"Left","Right"}){
                float sideX=side=="Left"?1:-1;
                Point(side+"Arm",side+"ForeArm",new Vector3(sideX*.26f,-.89f,-.32f));
                Point(side+"ForeArm",side+"Hand",new Vector3(-sideX*.44f,.45f,-1));
            }
            var pose=arms.Select(t=>t.localRotation).ToArray();
            var handL=Bone("LeftHand");var handR=Bone("RightHand");
            var head=Bone("Head");var headStart=head.localRotation;
            var focus=Centre+new Vector3(0,.62f,-.23f);
            flower.position=focus;var aim=focus-Centre;
            leaves.gameObject.SetActive(true);flower.gameObject.SetActive(true);flower.localScale=Vector3.zero;
            heart.gameObject.SetActive(true);heart.transform.position=focus+Vector3.back*.22f;
            skip.gameObject.SetActive(true);skip.onClick.AddListener(Menu);
            int i=-1;var night=moon.color;
            int choice=NarrationSettings.Selected;
            float b=lines[2+choice].length+1.05f,c=b+lines[choice].length+.55f,d=c+4.4f,e=d+5.25f,cut=0;
            for(float t=0;t<e+8;t+=Time.deltaTime){
                float Ramp(float start,float seconds)=>Mathf.SmoothStep(0,1,(t-start)/seconds);
                int ix=t<b?0:t<c?1:t<d?2:t<e?3:4;
                if(ix!=i){
                    i=ix;
                    cut=t;
                    if(i==0)Subtitle(2+choice,"Интересно, а правда ли он существует?");
                    if(i==1)Subtitle(choice,"Говорят, тот, кто найдёт её, обретёт необыкновенную удачу и сможет исполнить своё самое заветное желание.");
                    if(i==2){Subtitle(-1,"Я искала один цветок… А несла его с собой.");voice.PlayOneShot(bloom,.35f);}
                    if(i==3)Subtitle(-1,"Пусть все, кто заблудился, найдут дорогу домой.");
                    if(i==4){caption.text="";voice.PlayOneShot(bloom,.68f);lanterns.gameObject.SetActive(true);dawn.gameObject.SetActive(true);threshold.gameObject.SetActive(true);}
                }
                subtitles.alpha=i<4?Mathf.Clamp01((t-cut)*6):0;
                float gather=Ramp(b-2,c-b+2),sun=Ramp(e-.3f,4.7f);
                for(int j=0;j<arms.Length;j++)arms[j].localRotation=Quaternion.Slerp(initial[j],pose[j],Ramp(b-2,3));
                float liftHands=Ramp(c-3,4)*(.12f+.016f*Mathf.Sin(2*t));
                body.localPosition=Vector3.up*(.015f+.005f*Mathf.Sin(2.4f*t));
                head.localRotation=headStart*Quaternion.Euler(13*gather-20*sun,4*Mathf.Sin(t*.65f),0);
                foreach(var arm in forearms)arm.rotation=Quaternion.AngleAxis(liftHands*104,Vector3.right)*arm.rotation;
                focus=(handL.position+handR.position)*.5f+new Vector3(0,.033f,-.048f);
                flower.position=focus;heart.transform.position=focus+Vector3.back*.22f;
                if(t>c&&leaves.gameObject.activeSelf)leaves.gameObject.SetActive(false);
                for(int j=0;t<=c&&j<leaves.childCount;j++){
                    var leaf=leaves.GetChild(j);float f=Ramp(1+j*.12f,c-1-j*.12f);
                    float a=j*2.4f+f*5.1f;
                    leaf.position=focus+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(1-f)*(2.3f+j%6*.25f)+Vector3.up*((1-f)*(-.57f+Mathf.Sin(f*3.14f)*(1.2f+.18f*(j%4))));
                    leaf.rotation=Quaternion.Euler(30+30*Mathf.Sin(t+j),-a*57,35);
                    leaf.localScale=Vector3.one*((.14f+.065f*(j%3))*(1-f*f));
                }
                float open=Ramp(c-1.6f,3);
                flower.localScale=Vector3.one*open*.47f*(1+.045f*Mathf.Sin(t*3));
                flower.rotation=Quaternion.Euler(-39,12*t,0);
                heart.intensity=.026f+gather*.048f+open*.083f+sun*.046f;
                if(t<b)Shot(new Vector3(2.3f-.21f*t,2.4f-.18f*t,-3.6f+.17f*t),new Vector3(0,.54f,0),47);
                else if(t<c)Shot(new Vector3(-1.43f+gather*.54f,1.17f,-1.77f+gather*.45f),aim,39);
                else if(t<e)Shot(new Vector3(.67f+.075f*(t-c),1.06f,-1.19f-.062f*(t-c)),aim+Vector3.up*.035f,38);
                else{
                    float lift=Ramp(e,8);
                    Shot(new Vector3(1.34f-lift*1.34f,1.1f+5.9f*lift,-1.84f-3.6f*lift),new Vector3(0,.57f,3.8f*lift),41+lift*11);
                    for(int j=0;j<lanterns.childCount;j++){
                        var lamp=lanterns.GetChild(j);
                        lamp.localScale=Vector3.one*Ramp(e+j*.115f,.7f);
                        lamp.localPosition+=Vector3.up*Time.deltaTime*(.16f+.08f*Mathf.Sin(t+j));
                    }
                    lightRing.localScale=Vector3.one*(.05f+Ramp(e,4)*19);
                    moon.color=Color.Lerp(night,new Color(1,.77f,.53f),sun);moon.intensity=1.46f+1.63f*sun;
                    reach.eye.backgroundColor=Color.Lerp(new Color(.055f,.088f,.148f),new Color(.97f,.61f,.41f),sun);
                    moon.transform.rotation=Quaternion.Euler(46-17*sun,-43-66*sun,0);
                    dawn.localScale=Vector3.one*sun;
                    threshold.localScale=Vector3.one*Ramp(e+2.1f,2.25f);
                }
                Fade(Color.black,Mathf.Max(1-Ramp(0,1),Ramp(e+6.7f,1.3f)));
                yield return null;
            }
            Menu();
        }
    }
}
