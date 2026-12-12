using System.Collections.Generic;
using UnityEngine;

namespace Hackathon.Effects
{
    // One dynamic mesh per patch. Wing geometry and colour are built only on configuration changes.
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class MeadowFlight : MonoBehaviour
    {
        public enum Species { Butterfly, Moth }
        public Species species;
        [Range(1, 24)] public int count = 3;
        public int seed = 43;
        [Min(.01f)] public float wingspan = .17f;
        public Color[] palette = { new Color32(64,186,255,255), new Color32(255,131,55,255), new Color32(156,109,245,255) };
        [Header("Flight area in metres (local X, Z)")]
        public Vector2 radius = new Vector2(.64f,.38f);
        [Min(0)] public float verticalRange = .12f;
        [Min(0)] public float speed = 1;
        [Min(0)] public float beatsPerSecond = 3;
        const float Tau = 2 * Mathf.PI;
        struct Flyer
        {
            public float phase, rate, size, flap, offset;
            public int body, left, right, end;
        }
        Mesh mesh;
        Flyer[] flyers;
        Vector3[] source, vertices;
        bool rebuild = true;

        void OnValidate() => rebuild = true;
        void OnEnable() => Sample(0);
        void Update()
        {
            if (Application.IsPlaying(gameObject)) Sample(Time.time);
            else if (rebuild || !mesh) Sample(0);
        }
        void OnDisable()
        {
            if (!mesh) return;
            var filter = GetComponent<MeshFilter>();
            if (filter && filter.sharedMesh == mesh) filter.sharedMesh = null;
            if (Application.IsPlaying(gameObject)) Destroy(mesh);
            else DestroyImmediate(mesh);
            mesh = null;
        }

        // A slow drift along a bent ellipse, with brief hovering pauses and smaller vertical excursions.
        Vector3 Path(Flyer f, float t)
        {
            float u = f.phase + f.rate * t;
            float a = u + .55f * Mathf.Sin(1.63f * u + f.offset);
            float flutter = species == Species.Moth ? .16f : .07f;
            return new Vector3(
                radius.x * ((1-flutter) * Mathf.Cos(a) + flutter * Mathf.Sin(3.3f*u + f.offset)),
                verticalRange * (.67f * Mathf.Cos(u*2.35f + f.offset) + .33f * Mathf.Sin(5.1f*u)),
                radius.y * (.68f * Mathf.Sin(a) + .32f * Mathf.Sin(2*a + f.offset)));
        }

        public void Sample(float time)
        {
            if (rebuild || !mesh || flyers.Length != count) Build();
            bool moth = species == Species.Moth;
            foreach (var f in flyers)
            {
                float t = time * speed;
                var point = Path(f,t);
                var dir = Path(f,t+.07f) - Path(f,t-.07f);
                float yaw = Mathf.Atan2(dir.x,dir.z) * Mathf.Rad2Deg;
                float pitch = Mathf.Clamp(-dir.y*190,-17,17);
                float bank = 14*Mathf.Sin(t*f.rate*2 + f.phase);
                float beat = time * beatsPerSecond * Tau * f.flap + f.offset + .33f*Mathf.Sin(t*3+f.phase);
                float stroke = Mathf.Sin(beat);
                float angle = moth ? 24 + 32*stroke : 27 + 48*stroke;
                point.y += wingspan * .048f * Mathf.Cos(beat);
                var rotation = Quaternion.Euler(pitch,yaw,bank);
                var scale = Vector3.one * (wingspan * .5f * f.size);
                Pose(f.body,f.left,Matrix4x4.TRS(point,rotation,scale));
                Pose(f.left,f.right,Matrix4x4.TRS(point,rotation*Quaternion.AngleAxis(-angle,Vector3.forward),scale));
                Pose(f.right,f.end,Matrix4x4.TRS(point,rotation*Quaternion.AngleAxis(angle,Vector3.forward),scale));
            }
            mesh.SetVertices(vertices);
            mesh.RecalculateBounds();
        }

        void Pose(int start,int end,Matrix4x4 transformMatrix)
        {
            for (int i=start; i<end; ++i) vertices[i]=transformMatrix.MultiplyPoint3x4(source[i]);
        }

        void Build()
        {
            rebuild = false;
            count = Mathf.Clamp(count,1,24);
            bool moth = species == Species.Moth;
            var random = new System.Random(seed);
            float Rand() => (float)random.NextDouble();
            var points = new List<Vector3>();
            var colors = new List<Color32>();
            var tris = new List<int>();
            bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;
            int Add(Vector3 p, Color col)
            {
                points.Add(p);
                colors.Add(linear ? col.linear : col);
                return points.Count-1;
            }
            void Tri(int a,int b,int c) { tris.Add(a); tris.Add(b); tris.Add(c); }
            void Body(Color ink)
            {
                int nose=Add(new Vector3(0,.01f,.43f),ink);
                int tail=Add(new Vector3(0,0,-.52f),ink);
                for (int j=0;j<6;j++)
                {
                    float a=Tau*j/6;
                    int v=Add(new Vector3(.085f*Mathf.Cos(a),.09f*Mathf.Sin(a),.11f),Color.Lerp(ink,Color.white,.12f));
                    int next=j==5?nose+2:v+1;
                    Tri(nose,v,next); Tri(tail,next,v);
                }
                for(int sign=-1;sign<=1;sign+=2)
                    Tri(Add(new Vector3(0,0,.26f),ink),Add(new Vector3(.04f*sign,.02f,.27f),ink),
                        Add(new Vector3(.18f*sign,.11f,.61f),ink));
            }

            // Rings follow the silhouette, forming an ink edge and lighter painted tip patches.
            void Wing(int side,Vector2[] outline,Vector2 center,Color paint,Color ink,bool front)
            {
                Vector3 At(Vector2 v) => new Vector3(side*v.x,(front ? .025f : -.025f) - .08f*v.x*v.x,v.y);
                int hub = Add(At(center),Color.Lerp(paint,Color.white,front?.26f:.1f));
                int n=outline.Length;
                for (int j=0;j<n;j++)
                {
                    Vector2 tip=outline[j];
                    Color accent=front && (j==3 || j==5) ? new Color(1,.97f,.78f) : paint;
                    int a = Add(At(Vector2.Lerp(center,tip,.61f)),paint);
                    Add(At(Vector2.Lerp(center,tip,.82f)),accent);
                    Add(At(Vector2.Lerp(center,tip,.84f)),ink);
                    Add(At(tip),Color.Lerp(ink,paint,.29f));
                    int b=j==n-1 ? hub+1 : a+4;
                    Tri(hub,a,b);
                    for(int k=0;k<3;k++) { Tri(a+k,b+k,a+k+1); Tri(a+k+1,b+k,b+k+1); }
                }
            }

            Vector2[] fore = { new Vector2(.015f,.22f), new Vector2(.36f,.51f), new Vector2(.71f,.67f),
                new Vector2(.92f,.65f), new Vector2(1,.51f), new Vector2(.94f,.26f),
                new Vector2(.79f,.06f), new Vector2(.57f,-.08f), new Vector2(.02f,-.12f) };
            Vector2[] hind = { new Vector2(.02f,.07f), new Vector2(.68f,.13f), new Vector2(.78f,-.14f),
                new Vector2(.72f,-.36f), new Vector2(.54f,-.49f), new Vector2(.31f,-.5f),
                new Vector2(.15f,-.40f), new Vector2(.02f,-.11f) };
            if (moth) fore = new[]{ new Vector2(.01f,.34f),new Vector2(.29f,.42f),new Vector2(.64f,.38f),
                new Vector2(.91f,.25f),new Vector2(1,.1f),new Vector2(.88f,-.08f),
                new Vector2(.62f,-.22f),new Vector2(.27f,-.25f),new Vector2(.01f,-.14f) };

            flyers = new Flyer[count];
            for(int i=0;i<count;i++)
            {
                var f=new Flyer { phase=Tau*((i+.26f*Rand())/count+seed*.017f), offset=Tau*Rand(),
                    rate=.85f+.46f*Rand(),size=.87f+.22f*Rand(),flap=.91f+.19f*Rand(), body=points.Count };
                Color paint=palette!=null && palette.Length>0 ? palette[i%palette.Length] : Color.white;
                Color ink=moth ? new Color(.56f,.35f,.2f) : Color.Lerp(new Color(.1f,.07f,.22f),paint,.19f);
                Body(ink);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    if(sign<0) f.left=points.Count; else f.right=points.Count;
                    Wing(sign,fore,moth ? new Vector2(.46f,.11f) : new Vector2(.51f,.28f),paint,ink,true);
                    Wing(sign,hind,new Vector2(.38f,-.17f),Color.Lerp(paint,ink,.19f),ink,false);
                }
                f.end=points.Count;
                flyers[i]=f;
            }
            if (!mesh)
            {
                mesh=new Mesh {name="Meadow flight (generated)",hideFlags=HideFlags.HideAndDontSave};
                mesh.MarkDynamic();
            }
            mesh.Clear();
            source=points.ToArray();
            vertices=new Vector3[source.Length];
            mesh.SetVertices(source);
            mesh.SetColors(colors);
            mesh.SetTriangles(tris,0);
            GetComponent<MeshFilter>().sharedMesh=mesh;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.matrix=transform.localToWorldMatrix;
            Gizmos.color=new Color(.4f,1,.8f,.7f);
            Gizmos.DrawWireCube(Vector3.zero,2*new Vector3(radius.x,verticalRange,radius.y));
        }
    }
}
