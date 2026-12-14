using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Cell = UnityEngine.Vector2Int;

namespace Puzzle1
{
    [DefaultExecutionOrder(110)]
    public sealed class RabbitChase : MonoBehaviour
    {
        public WarrenRabbit[] actors;
        public Camera boardCamera;
        public Transform carrot, preview, raspberry, cursor, selection;
        public ForestInterface hud;
        public Text status, hint;
        public AudioClip plant, landing, dew;
        public readonly RabbitRules rules=new RabbitRules();
        public int Stock { get; private set; }=7;
        public bool Ready { get; private set; }
        public string Result { get; private set; }
        readonly Dictionary<Cell,Transform> roots=new Dictionary<Cell,Transform>();
        readonly Dictionary<Cell,Transform> bushes=new Dictionary<Cell,Transform>();
        TileMap map;
        AudioSource sounds;
        Cell? pending;
        bool extra, lost;
        int animations;
        internal bool Animating => animations > 0;
        TilePlayer player;
        IEnumerator Animate(IEnumerator action)
        {
            animations++;
            try { yield return action; }
            finally { animations--; }
        }

        // Planting is the optional first part of a slide. A cancelled preview costs no turn.
        internal void Capture(TurnSnapshot snapshot)
        {
            var planting = pending;
            int stock = Stock + (planting.HasValue ? 1 : 0);
            bool bonus = extra;
            rules.Capture(snapshot, planting);
            foreach (var actor in actors) actor.Capture(snapshot);
            snapshot.Track(preview);
            snapshot.Track(raspberry);
            snapshot.OnRestore(() => {
                if (planting is Cell p) map.map[p.x,p.y] &= ~TileType.wall;
                pending = null;
                Stock = stock;
                extra = bonus;
                selection.gameObject.SetActive(false);
                cursor.gameObject.SetActive(false);
                hintUntil = 0;
                foreach (var root in roots.Values.Concat(bushes.Values))
                {
                    root.gameObject.SetActive(false);
                    Destroy(root.gameObject);
                }
                roots.Clear();
                bushes.Clear();
                foreach (var cell in rules.grass)
                {
                    var bush = bushes[cell] = NewCarrot(cell);
                    var stem = bush.GetChild(0);
                    var crown = stem.Find("Crown");
                    stem.localPosition = Vector3.up * (-crown.localPosition.y - .077f);
                    stem.localRotation = Quaternion.identity;
                    crown.localScale *= 1.25f;
                    stem.Find("CarrotRoot").gameObject.SetActive(false);
                    bush.gameObject.SetActive(!rules.walls.ContainsKey(cell));
                }
                foreach (var cell in rules.walls.Keys) roots[cell] = NewCarrot(cell);
            });
        }

        Transform NewCarrot(Cell cell)
        {
            var item = Instantiate(carrot, transform, false);
            item.name = "Морковь " + cell;
            item.localPosition = Pos(cell);
            item.gameObject.SetActive(true);
            return item;
        }
        float hintUntil;
        const float Floor=-.5f;
        Vector3 Pos(Cell p)=>new Vector3(p.x,Floor,p.y);

        IEnumerator Start()
        {
            player=GetComponent<TilePlayer>();
            map=GetComponent<TileMap>();
            sounds=Hackathon.GameSettings.CreateSource(gameObject);
            Puzzle1Manager.DisablePlayer();
            foreach(var o in new[]{carrot,preview,raspberry,cursor,selection}) o.gameObject.SetActive(false);
            for(int i=0;i<actors.Length;i++) actors[i].transform.localPosition=Pos(rules.rabbits[i]);
            Prompt("Поймай трёх зайцев\nСпасай малину",0);
            yield return new WaitForSeconds(.53f);
            yield return Respond();
        }

        void Play(AudioClip clip,float volume,float pitch=1)
        {
            sounds.pitch=pitch;
            if(clip) sounds.PlayOneShot(clip,volume);
        }

        void Prompt(string text,float hold)
        {
            hint.text=text;
            hintUntil=Time.time+hold;
        }

        void LateUpdate()
        {
            if(Result!=null)
            {
                if(hud.dialog.activeSelf)
                {
                    status.transform.parent.gameObject.SetActive(false);
                    hint.transform.parent.gameObject.SetActive(false);
                    hud.title.text=Result;
                    hud.caption.text=lost?"Поймано зайцев  "+TilePlayer.Coins+" / 3":"Спасено ягод малины  "+rules.saved;
                    hud.actionLabel.text=lost?"Ещё раз":"Сыграть снова";
                }
                return;
            }
            status.text="Морковь  "+Stock+"     Зайцы  "+TilePlayer.Coins+" / 3";
            if(Ready && Time.time>=hintUntil)
            {
                if(pending.HasValue) hint.text="Повторный клик — отмена\nWASD — движение";
                else if(rules.ripe) hint.text="Спаси малину!\nНаграда — ещё один ход";
                else if(rules.fruit.HasValue) hint.text="Через ход созреет малина\nВстань на метку";
                else if(extra) hint.text="Малина спасена!\nХоди ещё раз";
                else hint.text=Stock>0?"Клик — посадить морковь\nWASD — движение":"Морковь закончилась\nWASD — движение";
            }
        }

        public Cell? PointToCell(Vector2 point)
        {
            var ray=boardCamera.ScreenPointToRay(point);
            var ground=new Plane(transform.up,transform.TransformPoint(Vector3.up*Floor));
            if(!ground.Raycast(ray,out float distance)) return null;
            var v=transform.InverseTransformPoint(ray.GetPoint(distance));
            var cell=new Cell(Mathf.RoundToInt(v.x),Mathf.RoundToInt(v.z));
            if(pending.HasValue)
            {
                // Both the crown and the soil at its base are valid undo targets.
                var top=boardCamera.WorldToScreenPoint(transform.TransformPoint(Pos(pending.Value)+new Vector3(.2f,1.1f,.31f)));
                var low=boardCamera.WorldToScreenPoint(transform.TransformPoint(Pos(pending.Value)));
                if(Vector2.Distance(point,top)<Vector2.Distance(low,boardCamera.WorldToScreenPoint(transform.TransformPoint(Pos(pending.Value)+Vector3.right)))*.32f)
                    return pending;
            }
            return map.InBounds(cell)?cell:null;
        }

        void Update()
        {
            if(PauseMenuController.BlocksInput || !Ready||TilePlayer.locked||Mouse.current==null) return;
            var mouse=Mouse.current;
            Vector2 point=mouse.position.ReadValue();
            var cell=PointToCell(point);
            bool overUI=TurnButtons.Contains(hud.restart, point);
            bool can=!overUI && cell.HasValue && !pending.HasValue && Stock>0 && rules.CanPlace(cell.Value);
            cursor.gameObject.SetActive(can);
            if(can) cursor.localPosition=Pos(cell.Value)+Vector3.up*.053f;
            if(!overUI && cell.HasValue && mouse.leftButton.wasPressedThisFrame) Place(cell.Value);
        }

        public bool Place(Cell cell)
        {
            if(PauseMenuController.BlocksInput || !Ready || TilePlayer.locked) return false;
            if(pending==cell)
            {
                Stock++;
                var removed=roots[cell];
                roots.Remove(cell);
                map.map[cell.x,cell.y]&=~TileType.wall;
                rules.walls.Remove(cell);
                pending=null;
                selection.gameObject.SetActive(false);
                if(bushes.TryGetValue(cell,out var prior)) prior.gameObject.SetActive(true);
                StartCoroutine(Animate(Withdraw(removed)));
                Play(plant,.18f,1.43f);
                return true;
            }
            if(pending.HasValue){ Prompt("Одна морковь за ход\nСначала отмени посадку",1.3f); return false; }
            if(Stock<=0||!rules.CanPlace(cell)) return false;
            pending=cell;
            Stock--;
            var item=NewCarrot(cell);
            if(bushes.TryGetValue(cell,out var old)) old.gameObject.SetActive(false);
            roots[cell]=item;
            rules.walls[cell]=rules.slides+3;
            map.map[cell.x,cell.y]|=TileType.wall;
            cursor.gameObject.SetActive(false);
            selection.localPosition=Pos(cell)+Vector3.up*.065f;
            selection.gameObject.SetActive(true);
            StartCoroutine(Animate(Plant(item)));
            Play(plant,.31f);
            return true;
        }

        IEnumerator Plant(Transform root)
        {
            var stem=root.GetChild(0);
            var scale=stem.localScale;
            var rest=stem.localRotation;
            for(float t=0;t<1;t+=Time.deltaTime/.35f)
            {
                if(!root || !root.gameObject.activeSelf || root.name=="Withdraw") yield break;
                float u=1-Mathf.Pow(1-t,3);
                stem.localPosition=Vector3.up*(.64f*(1-u)-.076f*Mathf.Sin(t*Mathf.PI));
                stem.localScale=scale*(.29f+.71f*u+.074f*Mathf.Sin(t*Mathf.PI));
                stem.localRotation=rest*Quaternion.Euler(0,0,(1-u)*16);
                yield return null;
            }
            if(!stem) yield break;
            stem.localPosition=Vector3.zero;
            stem.localRotation=rest;
            stem.localScale=scale;
        }

        IEnumerator Withdraw(Transform root)
        {
            root.name="Withdraw";
            for(float t=0;t<1;t+=Time.deltaTime/.19f)
            {
                root.localScale=Vector3.one*(1-t*t);
                root.localPosition+=Vector3.up*(Time.deltaTime*1.8f);
                yield return null;
            }
            Destroy(root.gameObject);
        }

        IEnumerator Sink(Cell p)
        {
            var root=roots[p];
            var stem=root.GetChild(0);
            var crown=stem.Find("Crown");
            var end=-crown.localPosition.y-.077f;
            var tilt=stem.localRotation;
            var initial=crown.localScale;
            Play(plant,.34f,.78f);
            for(float t=0;t<1;t+=Time.deltaTime/.58f)
            {
                float h=end*Mathf.SmoothStep(0,1,t)+.091f*Mathf.Sin(t*2*Mathf.PI);
                stem.localPosition=Vector3.up*h;
                float bend=Mathf.SmoothStep(0,1,t);
                stem.localRotation=Quaternion.Slerp(tilt,Quaternion.identity,bend)*Quaternion.Euler(0,0,Mathf.Sin(t*4*Mathf.PI)*3.3f*(1-t));
                crown.localScale=initial*(1+.25f*bend);
                yield return null;
            }
            stem.localPosition=Vector3.up*end;
            crown.localScale=initial*1.25f;
            stem.localRotation=Quaternion.identity;
            // Keep the original crown, with its original material and transform, throughout.
            stem.Find("CarrotRoot").gameObject.SetActive(false);
            if(bushes.TryGetValue(p,out var prior)) Destroy(prior.gameObject);
            bushes[p]=root;
            roots.Remove(p);
            rules.walls.Remove(p);
            rules.grass.Add(p);
            map.map[p.x,p.y]=(map.map[p.x,p.y]&~TileType.wall)|TileType.grass;
        }

        public void BeginSlide()
        {
            Ready=false;
            pending=null;
            extra=false;
            rules.slides++;
            selection.gameObject.SetActive(false);
            cursor.gameObject.SetActive(false);
            Puzzle1Manager.DisablePlayer();
        }

        public bool Visit(Cell p)
        {
            rules.player=p;
            for(int i=0;i<3;i++)
            {
                if(rules.caught[i]||rules.rabbits[i]!=p) continue;
                rules.caught[i]=true;
                TilePlayer.Coins++;
                StartCoroutine(Animate(actors[i].Catch(Pos(p)+Vector3.up*.55f)));
            }
            if(rules.ripe && rules.fruit==p) Rescue();
            return TilePlayer.Coins==3;
        }

        void Rescue()
        {
            rules.saved++;
            TilePlayer.Moves++;
            rules.ripe=false;
            rules.fruit=null;
            rules.nextFruit=Mathf.Max(rules.nextFruit+3,rules.slides+2);
            raspberry.gameObject.SetActive(false);
            preview.gameObject.SetActive(false);
            extra=true;
            Play(dew,.27f);
        }

        public IEnumerator EndSlide()
        {
            if(TilePlayer.Coins==3)
            {
                yield return new WaitForSeconds(.47f);
                Finish(true,"Все зайцы пойманы!");
                yield break;
            }
            if(TilePlayer.Moves==0 && (rules.ripe||rules.player!=rules.fruit))
            {
                Finish(false,"Ходы закончились");
                yield break;
            }
            if(extra) yield return Settle();
            else yield return Respond();
        }

        IEnumerator Respond()
        {
            player.BeginResponse();
            rules.round++;
            for(int i=0;i<3;i++)
            {
                if(rules.caught[i]) continue;
                Prompt("Ход зайцев\n"+actors[i].name,0);
                actors[i].tired=false;
                foreach(var q in rules.Plan(i))
                {
                    rules.rabbits[i]=q;
                    yield return actors[i].Hop(Pos(q));
                    player.Waypoint(actors[i].transform);
                    Play(landing,.081f,1+.11f*i);
                    if(rules.ripe && rules.fruit==q)
                    {
                        Finish(false,"Заяц съел малину");
                        yield break;
                    }
                }
            }
            yield return Settle();
        }

        IEnumerator Settle()
        {
            foreach(var p in roots.Keys.ToArray())
                if(rules.walls[p]<=rules.slides) yield return Sink(p);
            if(rules.fruit.HasValue && !rules.ripe)
            {
                rules.ripe=true;
                preview.gameObject.SetActive(false);
                if(rules.player==rules.fruit) Rescue();
                else if(rules.Occupied(rules.fruit.Value)){ Finish(false,"Заяц съел малину"); yield break; }
                else
                {
                    raspberry.localPosition=Pos(rules.fruit.Value);
                    raspberry.gameObject.SetActive(true);
                    Play(dew,.135f,.82f);
                    for(float t=0;t<1;t+=Time.deltaTime/.32f)
                    {
                        raspberry.localScale=Vector3.one*(Mathf.SmoothStep(0,1,t)+.19f*Mathf.Sin(t*Mathf.PI));
                        yield return null;
                    }
                    raspberry.localScale=Vector3.one;
                }
            }
            rules.Preview();
            if(rules.fruit.HasValue && !rules.ripe)
            {
                preview.localPosition=Pos(rules.fruit.Value);
                preview.gameObject.SetActive(true);
            }
            if(!RabbitRules.Directions.Any(d=>rules.Free(rules.player+d))){ Finish(false,"Нет пути"); yield break; }
            for(int i=0;i<3;i++) actors[i].tired=RabbitRules.Tired(i,rules.round+1);
            // A catch can outlast an extra slide with no rabbit response.
            while (Animating) yield return null;
            Ready=true;
            Puzzle1Manager.EnablePlayer();
        }

        void Finish(bool win,string text)
        {
            lost=!win;
            Ready=false;
            Result=text;
            if(win) Puzzle1Manager.@this.Finish();
            else Puzzle1Manager.@this.Retry();
        }
    }
}
