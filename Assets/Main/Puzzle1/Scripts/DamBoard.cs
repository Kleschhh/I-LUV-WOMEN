using System;
using System.Collections.Generic;
using System.Linq;
namespace Puzzle1
{
    // Decimal row/column coordinates mirror the prototype, row zero at the far bank.
    public sealed class DamBoard
    {
        public static readonly int[] Directions={-10,1,10,-1};
        static readonly int[][] Steps={new[]{21,19,-21,-19,12,8,-12,-8},new[]{11,9,-11,-9},Directions};
        public static readonly int[] Channels={2,12,3,14};
        public int player, turn, warning=-1, last=-1, seed;
        public int[] piece, stops, walls;
        public int[] until=new int[4], lily={-1,-1,-1,-1};
        public static bool Inside(int p)=>p>=0&&p<56&&p%10<6;
        public static bool In(int p,int i)=>p>=0&&i>=0&&(Channels[i]<10?p/10==Channels[i]:p%10==Channels[i]-10);
        public static int Source(int i)=>Channels[i]<10?Channels[i]*10+5:40+Channels[i];
        public static int Flow(int i)=>Channels[i]<10?-1:-10;
        public bool Wet(int p){for(int i=0;i<4;i++)if(until[i]>turn&&In(p,i))return true;return false;}
        public bool Won=>piece.All(p=>p<0);
        public bool Block(int p)=>!Inside(p)||Array.IndexOf(walls,p)>=0||Array.IndexOf(piece,p)>=0;
        public int Hit(int p)=>Array.IndexOf(piece,p);
        public int Intent(out int target,out int stride)
        {
            // Fixed per-turn choices let the solver test exactly the game the player will get.
            var rng=new Random(unchecked(seed+turn*7919));
            int chosen=-1,available=0;target=stride=0;
            for(int j=0;j<3;j++){
                if(piece[j]<0)continue;
                int count=0,to=0,d=0;
                foreach(int dir in Steps[j]){
                    for(int q=piece[j]+dir;!Block(q)&&q!=player&&!Wet(q);q+=dir){
                        if(!In(q,warning)&&rng.Next(++count)==0){to=q;d=dir;}
                        if(j==0)break;
                    }
                }
                if(count>0&&rng.Next(++available)==0){chosen=j;target=to;stride=d;}
            }
            return chosen;
        }
        internal DamBoard Copy()
        {
            var copy = (DamBoard)MemberwiseClone();
            copy.piece = (int[])piece.Clone();
            copy.stops = (int[])stops.Clone();
            copy.walls = (int[])walls.Clone();
            copy.until = (int[])until.Clone();
            copy.lily = (int[])lily.Clone();
            return copy;
        }

        public DamBoard Slide(int dir,out int hit,out bool drowned)
        {
            hit=-1;drowned=false;
            if(Block(player+dir))return null;
            var next=(DamBoard)MemberwiseClone();
            next.piece=(int[])piece.Clone();next.lily=(int[])lily.Clone();next.until=(int[])until.Clone();
            int moves=0;
            while(!Block(next.player+dir)){
                next.player+=dir;moves++;
                if(Wet(next.player)&&!lily.Contains(next.player)){drowned=true;return next;}
                for(int i=0;i<4;i++)if(next.lily[i]==next.player)next.lily[i]=-1;
                if(stops.Contains(next.player))break;
                if(moves>=2&&(hit=Hit(next.player+dir))>=0){next.piece[hit]=-1;break;}
            }
            next.turn++;
            if(next.Won)return next;
            int moving=Intent(out int end,out int step);
            if(moving>=0&&moving!=hit){
                bool blocked=false;
                for(int q=piece[moving]+step;q!=end+step;q+=step)if(q==next.player)blocked=true;
                if(!blocked)next.piece[moving]=end;
            }
            for(int i=0;i<4;i++){
                int q=next.lily[i]+Flow(i);
                next.lily[i]=until[i]>next.turn&&Inside(q)&&q!=next.player?q:-1;
            }
            if(warning>=0){
                next.until[warning]=next.turn+4;next.lily[warning]=Source(warning);
                next.last=warning;
                if(In(next.player,warning)){drowned=true;return next;}
            }
            next.warning=-1;
            for(int k=0;k<4;k++){
                int i=(turn+k)%4;
                if(i==next.last||next.until[i]>next.turn||next.piece.Any(q=>In(q,i)))continue;
                next.warning=i;break;
            }
            return next;
        }
        public string Solve(int budget=2400){
            var queue=new Queue<(DamBoard board,string path)>();
            queue.Enqueue((this,""));
            var seen=new HashSet<string>();
            while(queue.Count>0&&budget-->0){
                var (state,path)=queue.Dequeue();
                for(int k=0;k<4;k++){
                    var n=state.Slide(Directions[k],out _,out bool lost);
                    if(n==null||lost)continue;
                    string route=path+"wdsa"[k];
                    if(n.Won)return route;
                    if(route.Length>=24)continue;
                    var signature=n.player+":"+n.turn+":"+n.warning+":"+n.last+":"+string.Join(",",n.piece)+":"+string.Join(",",n.lily)+":"+string.Join(",",n.until);
                    if(seen.Add(signature))queue.Enqueue((n,route));
                }
            }
            return null;
        }
        public static DamBoard Generate(int seed,out string route){
            var rand=new Random(seed);
            for(int attempt=0;;attempt++){
                var d=new DamBoard{seed=rand.Next()};
                var cells=Enumerable.Range(0,56).Where(Inside).OrderBy(_=>rand.Next()).ToList();
                d.player=cells[0];cells.RemoveAt(0);
                d.piece=cells.Where(x=>x/10!=d.player/10&&x%10!=d.player%10).Take(3).ToArray();
                cells.RemoveAll(x=>d.piece.Contains(x));
                d.stops=cells.Take(3).ToArray();
                d.walls=cells.Skip(3).Where(x=>!Enumerable.Range(0,4).Any(i=>In(x,i))&&Math.Abs(d.player/10-x/10)+Math.Abs(d.player%10-x%10)>1).Take(2).ToArray();
                route=d.Solve(850);
                if(route!=null&&(route.Length>=6||attempt>=8))return d;
            }
        }
    }
}
