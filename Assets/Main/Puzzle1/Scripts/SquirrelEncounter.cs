using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Puzzle1
{
    // One instance per arena. The existing TilePlayer owns every slide and move deduction.
    [DefaultExecutionOrder(120)]
    public sealed class SquirrelEncounter : MonoBehaviour
    {
        public SquirrelDance squirrel;
        public Transform[] cups;
        public Transform fern;
        public GameObject finish, returnMark;
        public Text prompt;
        public AudioClip knock, swoosh;
        public AudioClip[] laughs;
        [Range(0,1)] public float laughVolume=.176f;
        AudioSource voice;
        public Camera arenaCamera;
        public Vector3 framing;
        public int[] swaps = {5,8,11};
        public float[] cadence = {.72f,.62f,.54f};
        public enum Phase { Waiting, Mixing, Choosing, Returning, Reveal, Exit, Lost, Won }
        public Phase State { get; private set; }
        public int Round { get; private set; }
        public Vector2Int Target { get; private set; }
        static readonly Vector2Int Center = new Vector2Int(2,2);
        static readonly Vector2Int Exit = new Vector2Int(2,0);
        // Browser coordinates are (row, column), Unity uses (column, 4-row).
        static readonly Vector2Int[,] Places = {
            {new Vector2Int(0,3),new Vector2Int(4,3),new Vector2Int(1,4)},
            {new Vector2Int(0,1),new Vector2Int(4,1),new Vector2Int(1,0)},
            {new Vector2Int(3,4),new Vector2Int(3,0),new Vector2Int(4,3)}
        };
        readonly Vector3[] home = new Vector3[3];
        readonly int[] slot = {0,1,2};
        AudioSource sound;
        Vector3 leafSize;
        Quaternion leafRest;
        int marked;
        PuzzleRandom random;

        internal void Capture(TurnSnapshot snapshot)
        {
            var phase = State;
            var target = Target;
            int round = Round, markedCup = marked;
            var order = (int[])slot.Clone();
            var seed = random;
            var text = prompt.text;
            snapshot.TrackAll(cups);
            snapshot.Track(fern);
            snapshot.Track(finish.transform);
            snapshot.Track(returnMark.transform);
            snapshot.OnRestore(() => {
                State = phase;
                Target = target;
                Round = round;
                marked = markedCup;
                order.CopyTo(slot, 0);
                random = seed;
                prompt.text = text;
            });
        }
        Quaternion boardAngle;
        float boardFov;

        // Keep the stage in frame while the camera cranes up and back to the board.
        void Frame(float t)
        {
            var close=Quaternion.Euler(32f,0,0);
            var focus=new Vector3(2,.385f,5.91f);
            var from=focus-close*Vector3.forward*5.34f;
            arenaCamera.transform.localPosition=Vector3.Lerp(from,framing,t);
            arenaCamera.transform.localRotation=Quaternion.Slerp(close,boardAngle,t);
            arenaCamera.fieldOfView=Mathf.Lerp(34,boardFov,t);
        }

        void Start()
        {
            boardAngle=arenaCamera.transform.localRotation;
            boardFov=arenaCamera.fieldOfView;
            Frame(0);
            sound=Hackathon.GameSettings.CreateSource(gameObject);
            sound.spatialBlend=0;
            voice=Hackathon.GameSettings.CreateSource(gameObject);
            voice.spatialBlend=0;
            leafSize=fern.localScale;
            leafRest=fern.localRotation;
            for(int i=0;i<3;i++) home[i]=cups[i].localPosition;
            Puzzle1Manager.DisablePlayer();
            Prepare();
            prompt.text="Нажми WASD\nи следи за листом";
        }

        void Prepare()
        {
            marked=Round==0?1:random.Range(0,3);
            TilePlayer.Moves=4;
            for(int i=0;i<3;i++)
            {
                slot[i]=i;
                ResetCup(i,home[i],1);
            }
            fern.gameObject.SetActive(true);
            fern.localRotation=leafRest;
            fern.localScale=leafSize;
            fern.localPosition=home[marked]+new Vector3(0,.2f,-.681f);
        }

        void Update()
        {
            if(PauseMenuController.BlocksInput || State!=Phase.Waiting) return;
            var k=Keyboard.current;
            if(k!=null && (k.wKey.wasPressedThisFrame||k.aKey.wasPressedThisFrame||
                k.sKey.wasPressedThisFrame||k.dKey.wasPressedThisFrame)) Begin();
        }

        public void Begin()
        {
            if(State==Phase.Waiting) StartCoroutine(Shuffle());
        }

        void ResetCup(int i,Vector3 position,float scale,float bank=0)
        {
            var c=cups[i];
            c.gameObject.SetActive(true);
            c.localPosition=position;
            c.localRotation=Quaternion.Euler(0,0,bank);
            c.localScale=Vector3.one*scale;
        }

        static float Ease(float t) => t*t*(3-2*t);
        static IEnumerator Animate(float duration,System.Action<float> apply)
        {
            for(float t=0;t<duration;t+=Time.deltaTime)
            {
                apply(t/duration);
                yield return null;
            }
            apply(1);
        }

        void Cue(AudioClip clip,float volume,float pitch)
        {
            sound.pitch=pitch;
            sound.PlayOneShot(clip,volume);
        }

        // The middle and third cups advance one place while the end cup sweeps
        // downstage. Update the logical order only after all three reach the pads.
        IEnumerator Carousel(int direction)
        {
            Cue(swoosh,.153f,1.08f);
            squirrel.Flourish(direction);
            int wrap=direction>0?2:0;
            yield return Animate(.81f,t=>{
                float u=Ease(t), wave=Mathf.Sin(Mathf.PI*t);
                for(int j=0;j<3;j++)
                {
                    int dest=(j+direction+3)%3;
                    var p=Vector3.Lerp(home[j],home[dest],u);
                    p.z+=wave*(j==wrap?-.646f:.266f);
                    p.y+=wave*(j==wrap?.042f:.153f);
                    ResetCup(slot[j],p,1,direction*wave*(j==wrap?-13:6));
                }
            });
            if(direction>0) (slot[0],slot[1],slot[2])=(slot[2],slot[0],slot[1]);
            else (slot[0],slot[1],slot[2])=(slot[1],slot[2],slot[0]);
            Cue(knock,.145f,1.23f);
        }

        // A false exchange starts along the usual arcs and recoils before crossing.
        IEnumerator Feint(int a)
        {
            int b=a+1,other=2-2*a;
            squirrel.Flourish(a==0?-1:1);
            Cue(swoosh,.12f,1.34f);
            yield return Animate(.51f,t=>{
                float u=Mathf.Sin(t*Mathf.PI);u*=u;
                var d=new Vector3(.302f,0,-.353f)*u;
                ResetCup(slot[a],home[a]+d,1,-11*u);
                ResetCup(slot[b],home[b]-d+Vector3.up*(.088f*u),1,11*u);
                ResetCup(slot[other],home[other]+Vector3.up*(.213f*u),1,-7*u);
            });
        }

        IEnumerator Shuffle()
        {
            State=Phase.Mixing;
            Puzzle1Manager.DisablePlayer();
            if(Round>0)
            {
                TilePlayer.Moves=4;
                yield return Animate(.96f,t=>Frame(1-Ease(t)));
                Prepare();
                yield return Animate(.42f,t=>{
                    for(int i=0;i<3;i++) ResetCup(i,home[i],Ease(t));
                    fern.localScale=leafSize*Ease(t);
                });
            }
            prompt.text="Раунд "+(Round+1)+" из 3\nЗапомни кубок";
            Vector3 start=fern.localPosition, under=home[marked];
            yield return Animate(1.14f,t=>{
                float u=Ease(t);
                ResetCup(marked,under+Vector3.up*(.48f*Ease(Mathf.Clamp01(t*2.39f))),1);
                fern.localPosition=Vector3.Lerp(start,under+Vector3.up*.072f,u)+Vector3.up*(.20f*Mathf.Sin(t*Mathf.PI));
                fern.localRotation=Quaternion.Euler(0,150*u,12*Mathf.Sin(t*6.28f))*leafRest;
                fern.localScale=leafSize*(1-.59f*u);
            });
            yield return Animate(.44f,t=>{
                float drop=Ease(Mathf.Clamp01(t*1.35f));
                float bounce=Mathf.Max(0,Mathf.Sin((t-.74f)*12f))*(t>.74f?.037f:0);
                ResetCup(marked,under+Vector3.up*(.48f*(1-drop)+bounce),1);
                if(t>.55f) fern.gameObject.SetActive(false);
            });
            Cue(knock,.24f,1);
            yield return new WaitForSeconds(.25f);
            squirrel.dancing=true;
            if(laughs!=null && laughs.Length>Round && laughs[Round])
            {
                voice.PlayOneShot(laughs[Round],laughVolume);
                squirrel.Giggle(laughs[Round].length);
            }
            prompt.text="Раунд "+(Round+1)+" из 3\nСледи за кубком";
            int previous=-1;
            for(int n=0;n<swaps[Round];n++)
            {
                if(Round==2)
                {
                    if(n==1||n==6) yield return Feint(n==1?0:1);
                    if(n==3||n==7||n==9)
                    {
                        yield return Carousel(n==7?-1:1);
                        previous=-1;
                        continue;
                    }
                }
                int a=random.Range(0,3), b=(a+1+random.Range(0,2))%3;
                if(n==0||previous==a+b){a=System.Array.IndexOf(slot,marked);b=(a+1+random.Range(0,2))%3;}
                if(Round==2&&a+b==2)b=1;
                previous=a+b;
                if(a>b) (a,b)=(b,a);
                int x=slot[a],y=slot[b];
                Cue(swoosh,.10f,1+.07f*Round);
                // Opposite lanes keep the two rims separate, also during outer swaps.
                yield return Animate(cadence[Round],t=>{
                    float u=Ease(t),arc=Mathf.Sin(Mathf.PI*t);
                    var offset=new Vector3(0,.023f,-.555f)*arc;
                    ResetCup(x,Vector3.Lerp(home[a],home[b],u)+offset,1,-7*Mathf.Sin(t*6.283f));
                    ResetCup(y,Vector3.Lerp(home[b],home[a],u)-offset+Vector3.up*.115f*arc,1,7*Mathf.Sin(t*6.283f));
                });
                (slot[a],slot[b])=(y,x);
                Cue(knock,.105f,1.05f+.06f*(n%3));
            }
            yield return new WaitForSeconds(.36f);
            yield return Animate(1.09f,t=>Frame(Ease(t)));
            Cue(swoosh,.16f,.74f);
            yield return Animate(1.34f,t=>{
                for(int j=0;j<3;j++)
                {
                    float q=Mathf.Clamp01((t-.094f*j)/.81f),u=Ease(q);
                    float lift=Mathf.Sin(q*Mathf.PI);
                    var cell=Places[Round,j];
                    var p=Vector3.Lerp(home[j],new Vector3(cell.x,-.457f,cell.y),u);
                    p.y+=lift*(.72f+j*.14f);
                    // Fan the diagonal flights out so they cross at different times.
                    p.x+=lift*(j-1)*.52f;
                    ResetCup(slot[j],p,1+.08f*lift,Mathf.Sin(q*6.283f)*9);
                }
            });
            Cue(knock,.25f,.85f);
            Target=Places[Round,System.Array.IndexOf(slot,marked)];
            squirrel.dancing=false;
            State=Phase.Choosing;
            prompt.text="Раунд "+(Round+1)+" из 3\nНайди лист";
            Puzzle1Manager.EnablePlayer();
        }

        public bool StopsAt(Vector2Int p)
        {
            if(State==Phase.Returning) return p==Center;
            if(State==Phase.Exit) return p==Exit;
            if(State!=Phase.Choosing) return false;
            for(int i=0;i<3;i++) if(Places[Round,i]==p) return true;
            return false;
        }

        public void EndSlide(Vector2Int p)
        {
            if(StopsAt(p))
            {
                Puzzle1Manager.DisablePlayer();
                GetComponent<TilePlayer>().BeginResponse();
                if(State==Phase.Choosing)
                {
                    StartCoroutine(Uncover(p));
                    return;
                }
                if(State==Phase.Returning)
                {
                    StartCoroutine(NextRound());
                    return;
                }
                if(State==Phase.Exit)
                {
                    State=Phase.Won;
                    prompt.transform.parent.gameObject.SetActive(false);
                    Puzzle1Manager.@this.Finish();
                    return;
                }
            }
            if(TilePlayer.Moves==0) StartCoroutine(Fail("Ходы закончились"));
        }

        IEnumerator Uncover(Vector2Int p)
        {
            State=Phase.Reveal;
            bool correct=p==Target;
            Vector3 pos=new Vector3(Target.x,-.34f,Target.y);
            fern.localPosition=pos;
            fern.localScale=leafSize*.4f;
            fern.gameObject.SetActive(true);
            if(correct) TilePlayer.Coins++;
            Cue(swoosh,.13f,1.15f);
            yield return Animate(.73f,t=>{
                float u=Ease(t);
                for(int j=0;j<3;j++)
                {
                    var v=Places[Round,j];
                    ResetCup(slot[j],new Vector3(v.x+u*(j-1)*.28f,-.457f+u*1.18f,v.y+.44f*u),1-u,26*u);
                }
                fern.localPosition=pos+Vector3.up*(.88f*u);
                fern.localRotation=Quaternion.Euler(0,160*u,0)*leafRest;
                fern.localScale=leafSize*(.4f+.77f*Mathf.Sin(2.44f*t));
            });
            foreach(var cup in cups) cup.gameObject.SetActive(false);
            if(!correct){yield return Fail("Пустой кубок");yield break;}
            fern.gameObject.SetActive(false);
            if(TilePlayer.Moves==0){yield return Fail("Ходы закончились");yield break;}
            returnMark.SetActive(true);
            State=Phase.Returning;
            prompt.text="Листья  "+TilePlayer.Coins+" / 3\nВернись в центр";
            Puzzle1Manager.EnablePlayer();
        }

        IEnumerator Fail(string reason)
        {
            State=Phase.Lost;
            Puzzle1Manager.DisablePlayer();
            prompt.text=reason+"\nНачнём сначала";
            Cue(knock,.3f,.62f);
            yield return new WaitForSeconds(1.15f);
            Puzzle1Manager.@this.StartLevel();
        }

        IEnumerator NextRound()
        {
            State=Phase.Reveal;
            Round++;
            yield return new WaitForSeconds(.48f);
            returnMark.SetActive(false);
            if(Round<3){yield return Shuffle();yield break;}
            prompt.text="Три листа собраны\nВыход открыт";
            finish.SetActive(true);
            Cue(swoosh,.18f,.85f);
            TilePlayer.Moves=4;
            State=Phase.Exit;
            Puzzle1Manager.EnablePlayer();
        }
    }
}






