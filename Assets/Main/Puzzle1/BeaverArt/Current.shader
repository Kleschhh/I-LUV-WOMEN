Shader "Hackathon/Beaver/Current"
{
 Properties{
 _Deep("Channel",Color)=(.04,.34,.52,1)
 _Shallow("Shoals",Color)=(.08,.82,.79,1)
 _Flow("Flow",Vector)=(0,-1,0,0)
 _Mode("River / Falls / Foam / Channel / Warning / Still",Float)=0
 _Rate("Flow speed",Float)=.15
 _Seed("River bend",Float)=0
 }
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass{
 Cull Off
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Flow,_Deep,_Shallow;float _Mode,_Rate,_Seed;
 CBUFFER_END
 struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 w:TEXCOORD1;};
 V Vert(float3 p:POSITION,float2 uv:TEXCOORD0){
 V o;o.w=TransformObjectToWorld(p);o.uv=uv;o.pos=TransformWorldToHClip(o.w);return o;}
 float hash(float2 p){float3 p3=frac(p.xyx*float3(.1031,.103,.0973));p3+=dot(p3,p3.yzx+33.33);return frac((p3.x+p3.y)*p3.z);}
 float noise(float2 p){float2 i=floor(p),u=frac(p);u=u*u*(3-2*u);
 return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);}
 half4 Frag(V i):SV_Target{
 float t=_Mode==5?0:_Time.y*_Rate;float2 uv=i.uv;float2 p=uv*2-1;
 float2 w=i.w.xz;
 float edge=max(abs(p.x),abs(p.y));
 if(_Mode==4){clip(edge-.93);return half4(1.58,.15+.062*sin(_Time.y*6),.012,1);}
 float2 f=_Flow.xy;
 float2 q=float2(dot(w,float2(f.y,-f.x)),dot(w,f)-t*.57);
 q+=float2(_Seed+.21*sin(q.y*1.35+_Seed),.13*cos(q.x*1.27)+_Seed*.39);

 if(_Mode==1)q=float2(uv.x*1.7+.047*sin(uv.y*4+_Seed)+_Seed,-uv.y-t*.68);
 float2 chop=float2(noise(q*float2(6.7,12.6)+float2(.45*t,-.62*t)),noise(q*float2(4.5,9.3)+float2(-.34*t,.49*t)))-.5;
 float wave=noise(q*float2(1.75,.79)+chop*.21);
 float rip=noise(q*float2(7,15)+chop*1.5+float2(.3*t,.72*t));
 float3 bed=sqrt(max(0,_Deep.rgb));
 float3 bank=sqrt(max(0,_Shallow.rgb));
 float3 c=lerp(bed,bank,smoothstep(.15,.91,wave)*.46+.085*rip);
 c*=float3(.58,.68,.77);
 c+=float3(.012,.036,.047)*smoothstep(.72,.93,rip);
 float caustic=abs(noise(q*7+chop*.48)-.54);
 c+=float3(.002,.011,.012)*(1-smoothstep(.014,.064,caustic));
 if(_Mode==1){
 float streak=noise(q*float2(9,1.45)+chop*.25);
 c=lerp(bed,bank,.26+.61*smoothstep(.18,.84,streak));
 c+=float3(.075,.19,.2)*smoothstep(.67,.84,streak);
 float silver=smoothstep(.72,.79,noise(q*float2(18,3)+.095*chop));
 c+=float3(.39,.45,.44)*silver;
 float lace=noise(float2(uv.x*21,uv.y*4+t*2));
 c=lerp(c,float3(.27,.57,.65),smoothstep(.68,.95,abs(p.y)+.36*(lace-.46)));
 c*=.81+.17*smoothstep(.0,.21,min(uv.x,1-uv.x));
 }
 if(_Mode==2){
 float r=length(p)+chop.x*.29;clip(.94-r);
 c=lerp(float3(.23,.49,.59),c,smoothstep(.31,.82,r+.41*chop.y));
 c+=.105*(1-smoothstep(.025,.065,abs(frac(2*r-t*.79)-.5)));
 }
 if(_Mode==3||_Mode==5){
    float2 af=float2(dot(w,f),dot(w,float2(f.y,-f.x)));
    float band=noise(af*float2(.7,3.8)-float2(t*.3,0));
    c+=float3(.007,.032,.04)*smoothstep(.5,.8,band);
    c*=1-.18*smoothstep(.86,1,edge);
    c+=float3(.021,.052,.05)*smoothstep(.95,.995,edge)*smoothstep(.39,.8,wave);
 }
 if(_Mode==0)c*=.83+.14*sin(w.x*1.84+w.y+.35*sin(t));
 return half4(c,1);}
 ENDHLSL
 }
 }
}
