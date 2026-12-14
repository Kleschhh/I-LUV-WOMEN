using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Cell = UnityEngine.Vector2Int;

namespace Puzzle1
{
    // One instance per chase. Coordinates use the same (column, Z) system as TilePlayer.
    public sealed class RabbitRules
    {
        public static readonly Cell[] Directions = {Cell.up, Cell.right, Cell.down, Cell.left};
        public readonly Cell[] rabbits = {new Cell(5,5),new Cell(1,5),new Cell(3,1)};
        public readonly bool[] caught = new bool[3];
        public readonly Dictionary<Cell,int> walls = new Dictionary<Cell,int>();
        public readonly HashSet<Cell> grass = new HashSet<Cell>();
        public Cell player = new Cell(3,3);
        public Cell? fruit;
        public bool ripe;
        public int round = -1, slides, saved, nextFruit = 3;
        PuzzleRandom random;
        internal void Capture(TurnSnapshot snapshot, Cell? pending)
        {
            var animals = (Cell[])rabbits.Clone();
            var taken = (bool[])caught.Clone();
            var obstacles = new Dictionary<Cell, int>(walls);
            if (pending.HasValue) obstacles.Remove(pending.Value);
            var patches = new HashSet<Cell>(grass);
            var position = player;
            var berry = fruit;
            var ready = ripe;
            var seed = random;
            int step = round, count = slides, rescued = saved, next = nextFruit;
            snapshot.OnRestore(() => {
                animals.CopyTo(rabbits, 0);
                taken.CopyTo(caught, 0);
                walls.Clear();
                foreach (var pair in obstacles) walls.Add(pair.Key, pair.Value);
                grass.Clear();
                grass.UnionWith(patches);
                player = position;
                fruit = berry;
                ripe = ready;
                round = step;
                slides = count;
                saved = rescued;
                nextFruit = next;
                random = seed;
            });
        }

        public bool Free(Cell p) => p.x>=0 && p.y>=0 && p.x<7 && p.y<7 && !walls.ContainsKey(p);
        public bool Occupied(Cell p, int except=-1)
        {
            for(int i=0;i<3;i++)
                if(i!=except && !caught[i] && rabbits[i]==p) return true;
            return false;
        }
        public bool CanPlace(Cell p) => Free(p) && player!=p && !Occupied(p) && p!=fruit &&
            Directions.Any(d=>player+d!=p && Free(player+d));
        public static int Distance(Cell p,Cell q) => Mathf.Abs(p.x-q.x)+Mathf.Abs(p.y-q.y);
        public static bool Tired(int i,int turn) => turn>0 && turn%3==(i+1)%3;

        IEnumerable<Cell> Ray(Cell p, Cell dir, bool predict=false)
        {
            for(p+=dir;Free(p);p+=dir)
            {
                yield return p;
                if(grass.Contains(p)) yield break;
            }
            // On the next slide the expiring carrot is already a stop tile.
            if(predict && walls.TryGetValue(p,out int end) && end<=slides) yield return p;
        }

        public void Preview()
        {
            if(fruit.HasValue || slides<nextFruit-1) return;
            var options=new List<(Cell pos,int rank)>();
            foreach(var d in Directions)
            {
                var path=Ray(player,d).ToList();
                if(path.Count==0) continue;
                var end=path[path.Count-1];
                var candidates=new List<Cell>{end};
                foreach(var dir in Directions) candidates.AddRange(Ray(end,dir));
                foreach(var q in candidates)
                {
                    if(q==player || Occupied(q)) continue;
                    int gap=8;
                    for(int i=0;i<3;i++)
                        if(!caught[i]&&!path.Contains(rabbits[i])) gap=Mathf.Min(gap,Distance(q,rabbits[i]));
                    if(gap<4 && q!=end) continue;
                    options.Add((q,(q==end?10:0)+Mathf.Abs(gap-4)));
                }
            }
            if(options.Count==0){ nextFruit++; return; }
            int best=options.Min(o=>o.rank);
            var choices=options.Where(o=>o.rank<=best+1).ToArray();
            fruit=choices[random.Range(0,choices.Length)].pos;
        }

        IEnumerable<Cell> Options(Cell from,int id)
        {
            foreach(var d in Directions)
            {
                var q=from+d;
                if(q==player) q+=d;
                if(Free(q)&&!Occupied(q,id)) yield return q;
            }
        }

        public List<Cell> Plan(int id)
        {
            int steps=Tired(id,round)?1:2;
            Cell start=rabbits[id];
            var path=new List<Cell>();
            if(!fruit.HasValue)
            {
                var p=start;
                for(int j=0;j<steps;j++)
                {
                    var choices=Options(p,id).ToList();
                    if(choices.Count==0) break;
                    int Score(Cell q)=>Distance(q,player)+(q.x!=player.x&&q.y!=player.y?2:0);
                    int best=choices.Max(Score);
                    choices.RemoveAll(q=>Score(q)!=best);
                    p=choices[random.Range(0,choices.Count)];
                    path.Add(p);
                }
                return path;
            }
            // Compare short paths using actual detour distances, including leaps over the heroine.
            var danger=new HashSet<Cell>();
            foreach(var d in Directions) danger.UnionWith(Ray(player,d,true));
            var target=fruit.Value;
            var queue=new Queue<Cell>();
            queue.Enqueue(target);
            var costs=new Dictionary<Cell,int>{{target,0}};
            while(queue.Count>0)
            {
                var p=queue.Dequeue();
                foreach(var q in Options(p,id))
                {
                    if(costs.ContainsKey(q)) continue;
                    costs[q]=costs[p]+1;
                    queue.Enqueue(q);
                }
            }
            int minimum=int.MaxValue;
            var plans=new List<List<Cell>>();
            void Visit(Cell p,int exposure)
            {
                var exits=Options(p,id).ToList();
                int cover=exits.Count(q=>!danger.Contains(q));
                if(!costs.TryGetValue(p,out var gap)) gap=50+Distance(p,target);
                int price=(danger.Contains(p)?10000:0)+12*gap+3*exposure-2*cover+path.Count;
                if(price<minimum){ minimum=price; plans.Clear(); }
                if(price==minimum) plans.Add(new List<Cell>(path));
                if(path.Count>=steps || p==target&&ripe) return;
                foreach(var q in exits)
                {
                    if(q==start||path.Contains(q)) continue;
                    path.Add(q);
                    Visit(q,exposure+(danger.Contains(q)?1:0));
                    path.RemoveAt(path.Count-1);
                }
            }
            Visit(start,0);
            return plans[random.Range(0,plans.Count)];
        }
    }
}
