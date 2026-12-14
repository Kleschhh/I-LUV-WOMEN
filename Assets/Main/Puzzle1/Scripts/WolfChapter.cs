using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle1
{
    [DefaultExecutionOrder(155)]
    public sealed class WolfChapter : MonoBehaviour
    {
        public int number;
        public Transform[] wolves, stones, bushes, snares;
        public Transform arrow;
        public AnimationClip animal;
        public AudioClip howl, clang, recoil, echo, cry, wisp;
        public Text hint;
        public WolfBoard.Arena arena {get; private set;}
        static int previous=-1;
        WolfBoard.Map map;
        TileMap grid;
        TilePlayer pc;
        BeaverReach reach;
        AudioSource sounds;
        int last=-1,mask=7,wolf,turn=-1;
        int caught;
        public bool FreeTurn=>turn>=0;
        bool boss=>number==20;
        Transform hero=>reach.hero;
        readonly Dictionary<Vector2Int,Transform> guards=new Dictionary<Vector2Int,Transform>();
        readonly Dictionary<int,Transform> traps=new Dictionary<int,Transform>();
        
        readonly string[] names={"вверх","вправо","вниз","влево"};
        Transform[] heads,necks;
        float[] times;
        bool running,finished,frozen;
        string loss;
        float until;
        static readonly int Run=Animator.StringToHash("Base Layer.Running"),Idle=Animator.StringToHash("Base Layer.Idle_4");
        Vector3 Pos(Vector2Int p)=>new Vector3(p.x,-.5f,p.y);
        void Play(AudioClip clip,float volume=.65f){if(clip)sounds.PlayOneShot(clip,volume);}
        void Start(){
            reach=GetComponent<BeaverReach>(); pc=GetComponent<TilePlayer>();grid=GetComponent<TileMap>();
            map=WolfBoard.Maps[number-16];
            sounds=Hackathon.GameSettings.CreateSource(gameObject);
            heads=wolves.Select(x=>x.GetComponentsInChildren<Transform>().First(t=>t.name=="head")).ToArray();
            necks=wolves.Select(x=>x.GetComponentsInChildren<Transform>().First(t=>t.name=="neck2")).ToArray();
            times=new float[wolves.Length];
            if(boss){
                arena=WolfBoard.Generate(new System.Random(System.Guid.NewGuid().GetHashCode()),previous);
                previous=arena.player; wolf=arena.wolf;
                int a=0,b=0,c=0;
                for(int i=0;i<49;i++){
                    var p=map.Cell(i);var v=Pos(p);
                    switch(arena.cells[i]){
                        case '#': stones[a++].localPosition=v;break;
                        case 'g': bushes[b++].localPosition=v-Vector3.up*.09f;break;
                        case 'x': traps[i]=snares[c++];traps[i].localPosition=v;break;
                    }
                }
                pc.playerPos=map.Cell(previous); hero.localPosition=Pos(pc.playerPos);
                wolves[0].localPosition=Pos(map.Cell(wolf)); Face(wolves[0],hero.localPosition);
                Forecast();
            }else{
                foreach(var t in wolves)guards.Add(new Vector2Int(Mathf.RoundToInt(t.localPosition.x),Mathf.RoundToInt(t.localPosition.z)),t);
                Tip(number==16?"Вой волка • поверни на 90° бесплатно":number==17?"Соедини повороты в цепочку":"Кувшинка выдержит один проход",4);
            }
        }
        internal void Capture(TurnSnapshot snapshot)
        {
            int direction = last, trapsLeft = mask, animalCell = wolf, free = turn, hits = caught;
            string text = hint.text;
            float remaining = until - Time.time;
            var howls = System.Array.ConvertAll(times, t => t - Time.time);
            snapshot.TrackAll(wolves);
            snapshot.TrackAll(snares);
            snapshot.Track(arrow);
            snapshot.OnRestore(() => {
                last = direction;
                mask = trapsLeft;
                wolf = animalCell;
                turn = free;
                caught = hits;
                for (int i = 0; i < times.Length; i++) times[i] = Time.time + howls[i];
                Tip(text, remaining);
            });
        }

        void Tip(string s,float duration=9999){hint.text=s;until=Time.time+duration;}
        void Forecast(){
            Tip("Капканы  "+caught+" / 3    •    "+(last<0?"Волк ждёт первого хода":"Волк пойдёт "+names[last]));
            arrow.gameObject.SetActive(last>=0);
            if(last>=0)arrow.rotation=Quaternion.Euler(0,90*last,0);
        }
        static void Face(Transform t,Vector3 target){
            Vector3 v=target-t.localPosition;v.y=0;
            if(v.sqrMagnitude>.001f)t.localRotation=Quaternion.LookRotation(v);
        }
        void LateUpdate(){
            if(!pc)return;
            hint.transform.parent.gameObject.SetActive(!finished&&!reach.ended&&Time.time<until);
            if(loss!=null&&reach.hud.dialog.activeSelf){
                reach.hud.title.text=loss;reach.hud.caption.text="Попробуй изменить свой путь.";
            }
            if(frozen)return;
            for(int j=0;j<wolves.Length;j++){
                Transform t=wolves[j];if(!t.gameObject.activeSelf)continue;
                Transform model=t.GetChild(0);
                float now=Time.time;
                animal.SampleAnimation(model.gameObject,boss?(running?now%animal.length:0):((now+j*1.14f)%animal.length));
                float a=Mathf.Clamp01((times[j]-now)/1.08f);
                float k=Mathf.SmoothStep(0,1,Mathf.Min(a*2.7f,(1-a)*5));
                var axis=t.right;
                necks[j].rotation=Quaternion.AngleAxis(-22*k,axis)*necks[j].rotation;
                heads[j].rotation=Quaternion.AngleAxis(-28*k+2*Mathf.Sin(3*now+j),axis)*heads[j].rotation;
                if(boss)model.localPosition=new Vector3(0,.39f+.035f*Mathf.Sin(now*4),0);
            }
        }
        public IEnumerator Move(Vector2Int d,Animator animator,float speed){
            int dir=System.Array.IndexOf(WolfBoard.Dirs,d);
            if(dir<0||finished||TilePlayer.locked)yield break;
            if(boss){yield return Chase(dir,animator,speed);yield break;}
            bool first = true;
            while(true){
                d=WolfBoard.Dirs[dir];
                if(FreeTurn&&dir%2==turn%2)yield break;
                var next=pc.playerPos+d;
                if(!Open(next))yield break;
                if(first){pc.SaveTurn();first=false;}
                else pc.Waypoint(hero);
                if(!FreeTurn)TilePlayer.Moves--;
                turn=-1; until=0; pc.Look(d);
                if(!guards.ContainsKey(next))animator.CrossFadeInFixedTime(Run,.08f);
                while(Open(next)&&!guards.ContainsKey(next)){
                    yield return Travel(hero,Pos(next),speed);
                    pc.playerPos=next;
                    TileType tile=grid.map[next.x,next.y];
                    if((tile&TileType.collectable)!=0){
                        if(grid.tileObjects[next.x,next.y].GetComponent<Berry>())Play(wisp);
                        grid.CollectCoin(next.x,next.y);
                    }
                    if((tile&TileType.water)!=0&&!reach.Cross(next)){
                        finished=true;yield return reach.Drown();yield break;
                    }
                    next+=d;
                    if((tile&TileType.grass)!=0)break;
                }
                animator.CrossFadeInFixedTime(Idle,.14f);
                if(guards.TryGetValue(next,out var guard)){
                    Face(guard,hero.localPosition);
                    times[System.Array.IndexOf(wolves,guard)]=Time.time+1.08f;
                    Play(howl,.5f);
                    int left=(dir+3)%4,right=(dir+1)%4;
                    bool l=Open(pc.playerPos+WolfBoard.Dirs[left]),r=Open(pc.playerPos+WolfBoard.Dirs[right]);
                    if(l||r){
                        turn=dir;
                        Tip("Бесплатно: "+(l?names[left]:"")+(l&&r?" или ":"")+(r?names[right]:""));
                        if(l&&r)yield break;
                        yield return new WaitForSeconds(.32f);dir=l?left:right;continue;
                    }
                }
                if(TilePlayer.Coins>=pc.targetCoins&&map.cells[map.Index(pc.playerPos)]=='e'){
                    finished=true;Puzzle1Manager.@this.Finish();
                }else if(TilePlayer.Moves==0){finished=true;Puzzle1Manager.@this.Retry();}
                yield break;
            }
        }
        bool Open(Vector2Int p)=>grid.InBounds(p)&&(grid.map[p.x,p.y]&TileType.wall)==0;
        static IEnumerator Travel(Transform t,Vector3 end,float speed){
            while(t.localPosition!=end){t.localPosition=Vector3.MoveTowards(t.localPosition,end,speed*Time.deltaTime);yield return null;}
        }
        IEnumerator Chase(int dir,Animator animator,float speed){
            int start=map.Index(pc.playerPos);
            int p=arena.Slide(start,dir,wolf,mask);
            if(start==p)yield break;
            pc.SaveTurn();
            TilePlayer.Moves--;pc.Look(WolfBoard.Dirs[dir]);animator.CrossFadeInFixedTime(Run,.08f);
            yield return Travel(hero,Pos(map.Cell(p)),speed+1);
            pc.playerPos=map.Cell(p);animator.CrossFadeInFixedTime(Idle,.13f);
            if((arena.bits[p]&mask)!=0){yield return Lose(animator,traps[p]);yield break;}
            if(p==wolf){yield return Lose(animator,null);yield break;}
            var beast=wolves[0];
            int dest=arena.Slide(wolf,last,p,mask);
            if(dest!=wolf){
                pc.BeginResponse();
                arrow.gameObject.SetActive(false);running=true;Play(echo,.52f);
                Face(beast,Pos(map.Cell(dest)));
                yield return Travel(beast,Pos(map.Cell(dest)),5.9f);
                wolf=dest;running=false;
                if(wolf==p){yield return Lose(animator,null);yield break;}
                if((arena.bits[wolf]&mask)!=0){
                    mask&=~arena.bits[wolf];caught++;
                    times[0]=Time.time+1.08f; Play(cry,.47f);yield return Snap(traps[wolf]);
                    if(mask==0){
                        finished=true;TilePlayer.locked=true;frozen=true;
                        yield return GetComponent<WolfFinale>().Begin(beast);yield break;
                    }
                }
            }
            if(TilePlayer.Moves==0){finished=true;Puzzle1Manager.@this.Retry();yield break;}
            last=dir;Forecast();
        }
        IEnumerator Snap(Transform trap){
            Play(clang);var original=trap.localScale;
            for(float t=0;t<1;t+=Time.deltaTime*2.1f){
                trap.localScale=Vector3.Scale(original,new Vector3(1-.65f*Mathf.Min(1,t*5),1+1.5f*Mathf.Sin(t*3.14f),1))*(1-t*t);
                yield return null;
            }
            trap.gameObject.SetActive(false);
        }
        IEnumerator Lose(Animator anim,Transform trap){
            finished=true;TilePlayer.locked=true;
            loss=trap?"Ты попала в капкан":"Волк настиг тебя";
            if(trap)StartCoroutine(Snap(trap));else Play(cry);
            Play(recoil);arrow.gameObject.SetActive(false);
            yield return GetComponent<WolfFinale>().Fall(anim,trap);
            Puzzle1Manager.@this.Retry();
        }
    }
}
