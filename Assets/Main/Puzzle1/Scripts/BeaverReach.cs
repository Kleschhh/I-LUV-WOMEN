using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

namespace Puzzle1
{
    [DefaultExecutionOrder(120)]
    public sealed class BeaverReach:MonoBehaviour
    {
        public bool boss;
        public Transform hero,king,raft,broken,dam;
        public Transform[] pieces,shrubs,rocks,pads,tiles,gates,spills,alerts;
        public Transform[] dryStage=System.Array.Empty<Transform>();
        public Camera eye;
        public ForestInterface hud;
        public Text hint;
        public AudioClip river,slide,crack,groan,chuckle,anger,alarm,rush,plop,bubbles;
        public Material spray,wood,dust;
        public Material upstream, westward, ripple;
        public Renderer[] floodBeds;
        // A pad is spent on contact but supports its rider until she actually leaves.
        Transform occupiedPad;
        int padGeneration;
        readonly HashSet<Transform> sinking = new();
        internal bool Sinking => sinking.Count != 0;

        internal void Capture(TurnSnapshot snapshot)
        {
            var available = new Dictionary<Vector2Int, Transform>(lilies);
            var held = occupiedPad;
            foreach (var pad in pads)
            {
                // A pad already sinking when a new slide starts is irreversibly spent.
                if (sinking.Contains(pad))
                    snapshot.OnRestore(() => pad.gameObject.SetActive(false));
                else snapshot.Track(pad);
            }
            snapshot.OnRestore(() => {
                padGeneration++;
                occupiedPad = null;
                lilies.Clear();
                foreach (var pair in available) lilies.Add(pair.Key, pair.Value);
                if (held) StandOn(held);
            });
            if (!boss) return;

            var saved = board.Copy();
            string text = hint.text;
            float remaining = tipUntil - Time.time;
            var materials = floodBeds.Select(r => r ? r.sharedMaterial : null).ToArray();
            snapshot.TrackAll(pieces);
            snapshot.TrackAll(shrubs);
            snapshot.TrackAll(tiles);
            snapshot.TrackAll(gates);
            snapshot.TrackAll(spills);
            snapshot.TrackAll(alerts);
            snapshot.OnRestore(() => {
                board = saved;
                shake = gesture = rage = 0;
                for (int i = 0; i < materials.Length; i++)
                    if (floodBeds[i]) floodBeds[i].sharedMaterial = materials[i];
                Tip(text, remaining);
            });
        }
        public DamBoard board;
        public string solution;
        public bool ended, drowning;
        bool stuck;
        AudioSource sound;
        TilePlayer pc;
        readonly Dictionary<Vector2Int,Transform> lilies=new Dictionary<Vector2Int,Transform>();
        Vector3 home;
        float shake,gesture,rage,fear,swim,tipUntil;
        bool finale, resolving;
        Transform left,right,body;
        Quaternion l0,r0;
        Vector3 Pos(int p,float y=-.5f)=>new Vector3(p%10,y,5-p/10);
        Vector2Int Cell(int p)=>new Vector2Int(p%10,5-p/10);
        void Play(AudioClip clip,float volume=.55f){if(clip)sound.PlayOneShot(clip,volume*.68f);}
        static IEnumerator Animate(float seconds,System.Action<float> draw){
            for(float t=0;t<seconds;t+=Time.deltaTime){draw(t/seconds);yield return null;}draw(1);
        }
        // GameScene's bright wind streaks cross the board. Keep only the leaf breeze here.
        // Old and new level instances may coexist until the end of the frame.
        static int activeReaches;
        static Hackathon.Effects.WindRibbonEmitter suspendedWind;
        void OnEnable(){
            if(++activeReaches!=1)return;
            var wind=FindFirstObjectByType<Hackathon.Effects.WindRibbonEmitter>();
            if(wind && wind.isActiveAndEnabled && wind.gameObject.scene==gameObject.scene){
                suspendedWind=wind;
                wind.enabled=false;
            }
        }
        void OnDisable(){
            if(--activeReaches!=0)return;
            if(suspendedWind)suspendedWind.enabled=true;
            suspendedWind=null;
        }
        void Start(){
            pc=GetComponent<TilePlayer>();
            sound=Hackathon.GameSettings.CreateSource(gameObject);
            var ambience=Hackathon.GameSettings.CreateSource(gameObject);
            ambience.clip=river;ambience.loop=true;ambience.volume=.077f;ambience.Play();
            if(boss)eye.transform.localPosition=new Vector3(2.5f,10.17f,-2.83f);
            else eye.transform.localPosition+=new Vector3(0,.64f,-.21f);
            home=eye.transform.localPosition;
            body=hero.Find("Main Woman");
            if(!boss){
                foreach(var pad in pads)lilies.Add(new Vector2Int(Mathf.RoundToInt(pad.localPosition.x),Mathf.RoundToInt(pad.localPosition.z)),pad);
                return;
            }
            board=DamBoard.Generate(System.Guid.NewGuid().GetHashCode(),out solution);
            pc.playerPos=Cell(board.player);hero.localPosition=Pos(board.player);
            for(int j=0;j<3;j++){
                pieces[j].localPosition=Pos(board.piece[j]);
                shrubs[j].localPosition=Pos(board.stops[j],-.565f);
            }
            for(int j=0;j<2;j++)rocks[j].localPosition=Pos(board.walls[j]);
            foreach(var t in pads.Concat(alerts).Concat(spills))t.gameObject.SetActive(false);
            Pose();Tip("Сбей три фигуры!\nРазгон от двух клеток",3);
        }
        Transform Bone(Transform root,string key)=>root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name.EndsWith(":"+key));
        readonly Dictionary<Transform,Quaternion> rest=new Dictionary<Transform,Quaternion>();
        Transform head,spine,armA,armB,foreA,foreB,handA,handB;
        static void Aim(Transform parent,Transform child,Vector3 direction){
            parent.rotation=Quaternion.FromToRotation(child.position-parent.position,direction)*parent.rotation;
        }
        void Pose(){
            handA=Bone(king,"LeftHand");handB=Bone(king,"RightHand");
            head=Bone(king,"Head");spine=Bone(king,"Spine");
            armA=Bone(king,"LeftArm");armB=Bone(king,"RightArm");
            foreA=Bone(king,"LeftForeArm");foreB=Bone(king,"RightForeArm");
            foreach(var b in new[]{head,spine,armA,armB,foreA,foreB})rest[b]=b.localRotation;
            foreach(string side in new[]{"Left","Right"}){
                var hip=Bone(king,side+"UpLeg");var knee=Bone(king,side+"Leg");
                Aim(hip,knee,new Vector3(side=="Left"?.35f:-.35f,.11f,-1));
                Aim(knee,Bone(king,side+"Foot"),new Vector3(0,-.8f,-.64f));
            }
        }
        void Tip(string label,float seconds){hint.text=label;tipUntil=Time.time+seconds;}
        void LateUpdate(){
            if (Puzzle1Manager.Rewinding) return;
            float time=Time.time;
            if(ended){
                if(drowning){hud.title.text="Течение унесло тебя";hud.caption.text="Попробуй другой путь по кувшинкам.";}
                else if(stuck){hud.title.text="Путь закрыт";hud.caption.text="Попробуй другой маршрут.";}
                else if(finale){hud.title.text="Плотина рухнула!";hud.caption.text="Бобра унесло вниз по реке.";}
                if(hint)hint.transform.parent.gameObject.SetActive(false);
            }
            if(drowning){
                if(left)left.localRotation=l0*Quaternion.Euler(0,40*Mathf.Sin(18*swim),65*Mathf.Sin(12*swim));
                if(right)right.localRotation=r0*Quaternion.Euler(0,-54*Mathf.Cos(18*swim),-68*Mathf.Cos(12*swim));
            }
            if(!boss||board==null)return;
            shake=Mathf.Max(0,shake-Time.deltaTime*.24f);
            if(!finale)eye.transform.localPosition=home+new Vector3(Mathf.Sin(95*time),Mathf.Cos(73*time),0)*shake;
            hud.moves.text="Подпорки:  "+board.piece.Count(q=>q<0)+" / 3";
            if(time>tipUntil)hint.text=board.warning<0?"Разгон для удара\nот двух клеток":"Через ход затопит "+(board.warning%2==0?"ряд ":"столбец ")+(DamBoard.Channels[board.warning]%10+1)+"!\nУйди с линии";
            foreach(var a in alerts)if(a.gameObject.activeSelf)a.localScale=Vector3.one*(1+.024f*Mathf.Sin(time*9));
            if(!finale&&!resolving)for(int i=0;i<4;i++){
                if(i!=board.warning)continue;
                for(int k=0;k<6;k++){
                    var t=tiles[DamBoard.Source(i)+k*DamBoard.Flow(i)];
                    var pos=t.localPosition;pos.x=.014f*Mathf.Sin(time*49+k);t.localPosition=pos;
                }
            }
            foreach(var pair in rest)pair.Key.localRotation=pair.Value;
            gesture=Mathf.Max(0,gesture-Time.deltaTime);rage=Mathf.Max(0,rage-Time.deltaTime);
            float point=Mathf.Sin(gesture*Mathf.PI),mad=Mathf.Sin(rage*Mathf.PI),idle=Mathf.Sin(time*2.7f);
            spine.Rotate(Vector3.right,-3+3*idle+mad*(16+6*Mathf.Sin(31*time))-fear*23,Space.World);
            head.Rotate(Vector3.up,15*Mathf.Sin(time*1.35f)+mad*13*Mathf.Sin(time*34),Space.World);
            head.Rotate(Vector3.right,19+5*Mathf.Cos(time*2.3f)-point*8,Space.World);
            bool east=board.warning==0||board.warning==2;
            void Arm(Transform arm,Transform fore,float side,bool active){
                float lift=active?point:0;
                float restY=-.69f+.18f*idle;
                Vector3 v=new Vector3(side*.64f,restY+mad*(.76f+.55f*Mathf.Cos(27*time)), -.65f);
                Vector3 pointAt=new Vector3(east?1:-.19f,-.32f,east?-.66f:-1);
                var reach=Vector3.Lerp(v,pointAt,lift);
                Aim(arm,fore,Vector3.Lerp(reach,new Vector3(side,.95f,-.2f),fear));
                var wrist=new Vector3(-side*.28f,.15f*idle+.17f*Mathf.Sin(time*1.35f+side)+mad,-1);
                Aim(fore,side>0?handA:handB,Vector3.Lerp(Vector3.Lerp(wrist,pointAt,lift),Vector3.up,fear));
            }
            Arm(armA,foreA,1,east);Arm(armB,foreB,-1,!east);
        }
        public bool Cross(Vector2Int p){
            if(!lilies.TryGetValue(p,out var leaf))return false;
            lilies.Remove(p);StandOn(leaf);return true;
        }
        void StandOn(Transform leaf){
            occupiedPad=leaf;
            StartCoroutine(ReleaseWhenClear(leaf));
        }
        IEnumerator ReleaseWhenClear(Transform leaf){
            int generation = padGeneration;
            Vector3 at=leaf.localPosition;
            while(!finale){
                if (generation != padGeneration) yield break;
                if (Puzzle1Manager.Rewinding) { yield return null; continue; }
                var delta=hero.localPosition-at;
                if(delta.x*delta.x+delta.z*delta.z>.19f)break;
                yield return null;
            }
            if(occupiedPad==leaf)occupiedPad=null;
            if(!finale){
                sinking.Add(leaf);
                yield return Sink(leaf);
                sinking.Remove(leaf);
            }
        }
        IEnumerator Ring(Vector3 center,float size){
            if(!ripple)yield break;
            var obj=GameObject.CreatePrimitive(PrimitiveType.Quad);
            obj.name="Ripples";Destroy(obj.GetComponent<Collider>());
            obj.GetComponent<MeshRenderer>().sharedMaterial=ripple;
            var t=obj.transform;t.SetParent(transform,false);
            t.localPosition=new Vector3(center.x,-.533f,center.z);
            t.localRotation=Quaternion.Euler(90,0,0);
            yield return Animate(.77f,u=>{
                t.localScale=Vector3.one*size*(.35f+.72f*Mathf.Sin(1.43f*u));
                t.localPosition=new Vector3(center.x,-.533f-u*u*u*.06f,center.z);
            });
            Destroy(obj);
        }
        IEnumerator Sink(Transform leaf){
            var origin=leaf.localPosition;Play(plop,.34f);Burst(origin,spray,9,.78f);StartCoroutine(Ring(origin,.98f));
            yield return Animate(.33f,t=>{leaf.localPosition=origin-Vector3.up*(t*t*.51f);leaf.localRotation=Quaternion.Euler(0,0,t*28);});
            leaf.gameObject.SetActive(false);leaf.localRotation=Quaternion.identity;
        }
        void Burst(Vector3 at,Material mat,int count,float scale=1){StartCoroutine(Scatter(at,mat,count,scale));}
        IEnumerator Scatter(Vector3 at,Material mat,int count,float scale){
            var parts=new Transform[count];var speeds=new Vector3[count];
            for(int i=0;i<count;i++){
                var a=GameObject.CreatePrimitive(mat==wood?PrimitiveType.Cube:PrimitiveType.Sphere);
                Destroy(a.GetComponent<Collider>());a.GetComponent<Renderer>().sharedMaterial=mat;
                var t=parts[i]=a.transform;t.SetParent(transform,false);
                var v=Random.insideUnitCircle*2; speeds[i]=new Vector3(v.x,Random.Range(.9f,3.8f),v.y)*scale;
            }
            yield return Animate(.69f,t=>{
                for(int i=0;i<count;i++){
                    var v=parts[i];v.localPosition=at+t*.69f*speeds[i]-Vector3.up*(3*t*t);
                    v.localScale=new Vector3(.057f,mat==wood?.23f:.084f,.064f)*scale*(1-t*t);
                    v.localRotation=Quaternion.Euler(i*31,360*t,i+500*t);
                }
            });
            foreach(var t in parts)Destroy(t.gameObject);
        }
        public IEnumerator Drown(){
            Puzzle1Manager.DisablePlayer();drowning=true;
            var a=body.GetComponentInChildren<Animator>();if(a)a.enabled=false;
            left=Bone(body,"LeftArm");right=Bone(body,"RightArm");
            if(left)l0=left.localRotation;if(right)r0=right.localRotation;
            hero.Find("Player compass").gameObject.SetActive(false);
            var p=hero.localPosition;var rot=body.localRotation;Play(plop);Burst(p,spray,23,1.13f);StartCoroutine(Ring(p,1.14f));
            if(boss)Play(chuckle);
            yield return Animate(.36f,t=>{swim=t*.36f;hero.localPosition=p-Vector3.up*t*t*.39f;body.localRotation=rot*Quaternion.Euler(t*35,0,14*t);});
            Play(bubbles);Burst(p,spray,12,.84f);StartCoroutine(Ring(p,1));
            yield return Animate(1.34f,t=>{swim=.36f+t*1.34f;hero.localPosition=p-Vector3.up*(.39f+.079f*Mathf.Sin(t*17)+Mathf.Pow(t,4)*1.25f);body.localRotation=rot*Quaternion.Euler(35*(1-t),0,17*Mathf.Cos(t*11));});
            hero.gameObject.SetActive(false);ended=true;Puzzle1Manager.@this.Retry();
        }

        public IEnumerator Turn(Vector2Int dir,Animator animator,float speed){
            if(board==null||ended||TilePlayer.locked)yield break;
            int delta=dir.x-dir.y*10;
            var next=board.Slide(delta,out int hit,out bool lost);
            if(next==null){
                pc.Look(dir);
                Tip("Нужны две клетки\nдля разгона",1.25f);
                if(animator)animator.CrossFadeInFixedTime("Base Layer.Angry_Stomp",.06f,0,.28f);
                yield break;
            }
            pc.SaveTurn();
            pc.Look(dir);
            if(animator)animator.CrossFadeInFixedTime("Base Layer.Running",.08f,0,0);
            for(int q=board.player+delta;;q+=delta){
                pc.playerPos=Cell(q);var dest=Pos(q);
                while(hero.localPosition!=dest){
                    hero.localPosition=Vector3.MoveTowards(hero.localPosition,dest,speed*Time.deltaTime);yield return null;
                }
                for(int j=0;j<4;j++)if(board.lily[j]==q){StandOn(pads[j]);break;}
                if(q==next.player)break;
            }
            if(lost&&board.Wet(next.player)&&!board.lily.Contains(next.player)){yield return Drown();yield break;}
            if(animator)animator.CrossFadeInFixedTime("Base Layer.Idle_4",.13f,0,0);
            pc.BeginResponse();
            resolving=true;
            foreach(var a in alerts)a.gameObject.SetActive(false);
            if(hit>=0){
                var pos=pieces[hit].localPosition+Vector3.up*.29f;
                pieces[hit].gameObject.SetActive(false);Play(crack);Play(anger,.38f);
                shake=.035f;rage=1;Burst(pos,wood,18);Burst(pos,dust,9,.72f);
                if(next.Won){board=next;yield return Ending();yield break;}
            }
            for(int j=0;j<3;j++)if(next.piece[j]>=0&&next.piece[j]!=board.piece[j]){
                Play(slide);
                var a=pieces[j].localPosition;var b=Pos(next.piece[j]);
                yield return Animate(.39f,t=>pieces[j].localPosition=Vector3.Lerp(a,b,Mathf.SmoothStep(0,1,t))+Vector3.up*((j==0?.48f:.043f)*Mathf.Sin(Mathf.PI*t)));
            }
            // Crossings follow the newest active current, including when a channel drains.
            if(floodBeds!=null)for(int q=0;q<floodBeds.Length;q++)if(floodBeds[q]&&next.Wet(q)){
                int latest=0;
                for(int j=0;j<4;j++)if(DamBoard.In(q,j)&&next.until[j]>latest){
                    latest=next.until[j];floodBeds[q].sharedMaterial=j%2==0?westward:upstream;
                }
            }
            int channel=board.warning;
            if(channel>=0){Play(rush,.48f);Burst(Pos(DamBoard.Source(channel)),spray,13);}
            for(int j=0;j<4;j++)if(j==channel){
                spills[j].gameObject.SetActive(true);pads[j].gameObject.SetActive(true);
            }
            yield return Animate(channel>=0?.86f:.47f,t=>{
                for(int j=0;j<4;j++){
                    bool open=next.until[j]>next.turn,was=board.until[j]>board.turn;
                    float gate=Mathf.SmoothStep(was?1:0,open?1:0,Mathf.Min(1,t*2));
                    gates[j].localPosition=Vector3.up*gate*.68f;
                    spills[j].localScale=new Vector3(1,gate,gate);
                    var leaf=pads[j];
                    if(occupiedPad==leaf)continue;
                    if(j==channel){
                        float u=Mathf.SmoothStep(0,1,t);
                        leaf.localPosition=Pos(next.lily[j],-.63f)+Vector3.up*(.08f*u+.16f*Mathf.Sin(t*Mathf.PI));
                        leaf.localScale=Vector3.one*(.83f*u);
                    }else if(next.lily[j]>=0){
                        leaf.localPosition=Vector3.Lerp(Pos(board.lily[j],-.55f),Pos(next.lily[j],-.55f),Mathf.SmoothStep(0,1,t));
                    }else if(board.lily[j]>=0&&leaf.gameObject.activeSelf)leaf.localScale=Vector3.one*(.84f*(1-t));
                }
                for(int q=0;q<56;q++)if(tiles[q]){
                    float offset=channel<0?0:Mathf.Abs(q-DamBoard.Source(channel))/(float)Mathf.Abs(DamBoard.Flow(channel))*.105f;
                    float f=DamBoard.In(q,channel)?Mathf.Clamp01((t-offset)*2.12f):t;
                    tiles[q].localPosition=Vector3.down*Mathf.SmoothStep(board.Wet(q)?.94f:0,next.Wet(q)?.94f:0,f);
                }
                for(int j=0;j<3;j++)shrubs[j].localPosition=Pos(next.stops[j],-.565f)+tiles[next.stops[j]].localPosition;
            });
            board=next;
            for(int j=0;j<4;j++){
                spills[j].gameObject.SetActive(board.until[j]>board.turn);
                if(pads[j]!=occupiedPad)pads[j].gameObject.SetActive(board.lily[j]>=0);
            }
            if(lost){yield return Drown();yield break;}
            resolving=false;
            if(board.warning>=0){
                Play(groan,.33f);gesture=1;
                if(board.turn%4==1)Play(chuckle,.36f);
                for(int j=0;j<6;j++){
                    int q=DamBoard.Source(board.warning)+j*DamBoard.Flow(board.warning);
                    alerts[j].localPosition=Pos(q,-.451f);alerts[j].gameObject.SetActive(true);
                }
                tipUntil=0;
            }
            if(!DamBoard.Directions.Any(d=>!board.Block(board.player+d))){
                ended=stuck=true;Puzzle1Manager.@this.Retry();
            }
        }
        IEnumerator Ending(){
            Puzzle1Manager.@this.BeginCutscene();
            finale=true;Puzzle1Manager.DisablePlayer();
            hint.transform.parent.gameObject.SetActive(false);hud.counter.SetActive(false);hud.restart.gameObject.SetActive(false);Play(alarm);
            var origin=king.localPosition;
            var cam=eye.transform;var old=cam.localRotation;
            var close=origin+new Vector3(0,2.65f,-4.28f);
            yield return Animate(.95f,t=>{
                float u=Mathf.SmoothStep(0,1,t);fear=u;
                if(t>.68f)hero.gameObject.SetActive(false);
                cam.localPosition=Vector3.Lerp(home,close,u);
                cam.localRotation=Quaternion.Slerp(old,Quaternion.LookRotation(origin+Vector3.up*.54f-close),u);
            });
            Play(crack);Play(rush);Burst(origin,wood,20,1.3f);
            broken.gameObject.SetActive(true);
            foreach(var leaf in pads)leaf.gameObject.SetActive(false);
            foreach(var spill in spills)spill.gameObject.SetActive(false);
            foreach(var prop in rocks)prop.gameObject.SetActive(false);
            foreach(var prop in shrubs)prop.gameObject.SetActive(false);
            foreach(var gate in gates)gate.parent.gameObject.SetActive(false);
            foreach(var section in dryStage)section.gameObject.SetActive(false);
            raft.gameObject.SetActive(true);var landing=raft.localPosition;
            var breach=dam.localPosition;
            yield return Animate(.82f,t=>{
                dam.localPosition=breach-Vector3.up*(t*t*4.25f);
                for(int q=0;q<tiles.Length;q++)if(tiles[q]){
                    float wave=Mathf.Clamp01((t-(q/10)*.104f)*3.2f);
                    tiles[q].localPosition=Vector3.down*Mathf.Max(-tiles[q].localPosition.y,wave*1.14f);
                }
                king.localPosition=Vector3.Lerp(origin,landing+Vector3.up*.21f,t)+Vector3.up*Mathf.Sin(t*Mathf.PI);
                king.localRotation=Quaternion.Euler(0,180+360*t,22*Mathf.Sin(t*6));
            });
            dam.gameObject.SetActive(false);
            Play(plop);Burst(landing,spray,25);Play(alarm,.45f);
            var delta=king.localPosition-landing;
            int wake=0;
            var tracking=cam.localPosition;
            yield return Animate(2.85f,t=>{
                var drift=new Vector3(.38f*Mathf.Sin(6*t),.069f*Mathf.Sin(19*t),-7.5f*t*t);
                raft.localPosition=landing+drift;
                raft.localRotation=Quaternion.Euler(0,17*Mathf.Sin(8*t),6*Mathf.Sin(19*t));
                king.localPosition=raft.localPosition+delta;
                king.localRotation=Quaternion.Euler(5,180+20*Mathf.Sin(t*8),13*Mathf.Sin(13*t));
                if(t*15>wake){wake++;Burst(raft.localPosition+Vector3.up*.29f+Vector3.right*(wake%2==0?.64f:-.64f),spray,6,.68f);}
                cam.localPosition=tracking+new Vector3(1.42f*Mathf.Sin(t*3),t*1.16f,-6.41f*t*t);
                cam.LookAt(landing+new Vector3(0,.71f,-6.27f*t*t));
            });
            ended=true;Puzzle1Manager.@this.Finish();
        }
    }
}
