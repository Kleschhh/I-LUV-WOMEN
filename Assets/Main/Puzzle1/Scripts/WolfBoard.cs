using System;
using System.Collections.Generic;
using UnityEngine;

namespace Puzzle1
{
    // Rows read north to south, matching the design sheets. World +Z is north.
    public static class WolfBoard
    {
        public class Map
        {
            public readonly string cells;
            public readonly int n, moves;
            public Map(int limit, params string[] rows) { n=rows.Length; moves=limit; cells=string.Concat(rows); }
            public Vector2Int Cell(int i) => new Vector2Int(i%n,n-1-i/n);
            public int Index(Vector2Int p) => (n-1-p.y)*n+p.x;
        }
        public static readonly Map[] Maps = {
            new Map(5, "f.w##", "o..gw", ".....", "...f#", "..pe#"),
            new Map(2, ".+.w##", "w....w", "#..f..", "~o....", "#..p+.", "#weg.."),
            new Map(7, "#..o.e", "w.f.g#", "#.##.#", ".p..gw", ".#+#f.", "f.g.o#"),
            new Map(15, "w...g~w", "~.pg...", ".gogg..", "#ffw+##", "#+.~.#f", "...#...", "..foe.."),
            new Map(13, "##g.#..", ".W.....", "..x..xg", "...#g..", "....x..", "#...gp#", "....g#.")
        };
        public static readonly Vector2Int[] Dirs={Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
        public sealed class Arena
        {
            public readonly char[] cells;
            public readonly int player, wolf;
            public readonly int[] bits=new int[49];
            readonly int[,] next=new int[49,4];
            public Arena(char[] layout)
            {
                cells=layout;
                player=Array.IndexOf(cells,'p'); wolf=Array.IndexOf(cells,'W');
                int bit=1;
                for(int i=0;i<49;i++){
                    if(cells[i]=='x'){bits[i]=bit;bit<<=1;}
                    for(int d=0;d<4;d++){
                        var p=Maps[4].Cell(i)+Dirs[d];
                        int j=Maps[4].Index(p);
                        next[i,d]=p.x<0||p.y<0||p.x>6||p.y>6||cells[j]=='#' ? -1 : j;
                    }
                }
            }
            public int Slide(int a,int d,int other,int mask,List<int> path=null)
            {
                if(d<0)return a;
                while(next[a,d]>=0){
                    a=next[a,d]; path?.Add(a);
                    if(a==other||cells[a]=='g'||(mask&bits[a])!=0)break;
                }
                return a;
            }
            struct Node {
                public int p,w,d,m;
                public string route;
            }
            public string Solve()
            {
                var visited=new HashSet<int>();
                var q=new Queue<Node>();
                q.Enqueue(new Node{p=player,w=wolf,d=-1,m=7,route=""});
                while(q.Count>0){
                    var a=q.Dequeue();
                    for(int d=0;d<4;d++){
                        int p=Slide(a.p,d,a.w,a.m);
                        if(p==a.p||p==a.w||(a.m&bits[p])!=0)continue;
                        int w=Slide(a.w,a.d,p,a.m);
                        if(w==p)continue;
                        int mask=a.m&~bits[w];
                        if(mask==0)return a.route+"URDL"[d];
                        if(a.route.Length+1>=Maps[4].moves||!visited.Add(((p*49+w)*4+d)*8+mask))continue;
                        q.Enqueue(new Node{p=p,w=w,d=d,m=mask,route=a.route+"URDL"[d]});
                    }
                }
                return null;
            }
        }
        public static Arena Generate(System.Random random,int previous)
        {
            for(int attempt=0;attempt<80;attempt++){
                var a=new string('.',49).ToCharArray();
                var free=new List<int>(49);
                for(int j=0;j<49;j++)free.Add(j);
                int Put(char c){
                    int j=random.Next(free.Count),i=free[j]; free.RemoveAt(j); a[i]=c;return i;
                }
                int p=Put('p'),w=Put('W');
                if(p==previous||Math.Abs(p/7-w/7)+Math.Abs(p%7-w%7)<4)continue;
                foreach(char c in "#######gggggxxx")Put(c);
                var arena=new Arena(a);
                if(arena.Solve()?.Length>=9)return arena;
            }
            var backup=Maps[4].cells.ToCharArray();
            if(backup[40]=='p'&&previous==40)for(int r=0;r<7;r++)Array.Reverse(backup,r*7,7);
            return new Arena(backup);
        }
    }
}
