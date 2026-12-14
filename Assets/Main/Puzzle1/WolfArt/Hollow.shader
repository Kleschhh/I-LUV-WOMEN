Shader "Wolf/Hollow" {
Properties {
 _Rock("Painted rock",2D)="white"{}
 _Timber("Painted wood",2D)="white"{}
 _Slate("Broken masonry",2D)="white"{}
 _Lichen("Moss",2D)="white"{}
 _Bark("Bark",2D)="white"{}
 _Roof("Ash shingles",2D)="white"{}
  _Tint("Tint",Color)=(1,1,1,1) }
SubShader {
Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
Pass {
Cull Off
HLSLPROGRAM
#pragma editor_sync_compilation
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
#pragma multi_compile_fragment _ _SHADOWS_SOFT
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
struct A {float3 p:POSITION;float3 n:NORMAL;float4 c:COLOR; float2 material:TEXCOORD0;};
struct V {float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR; float kind:TEXCOORD2;};
TEXTURE2D(_Rock);TEXTURE2D(_Timber);TEXTURE2D(_Slate);TEXTURE2D(_Lichen);TEXTURE2D(_Bark);TEXTURE2D(_Roof);
SAMPLER(sampler_Wolf_linear_repeat);
float4 _Tint;
V vert(A i){V o;o.w=TransformObjectToWorld(i.p);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.c=i.c;o.kind=i.material.x;return o;}
float hash(float2 p){float3 a=frac(p.xyx*.1031);a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
float cloud(float2 p){float2 a=floor(p),u=frac(p);u=u*u*(3-2*u);return lerp(lerp(hash(a),hash(a+float2(1,0)),u.x),lerp(hash(a+float2(0,1)),hash(a+1),u.x),u.y);}
half4 frag(V i):SV_Target{
float3 n=normalize(i.n);float3 v=GetWorldSpaceNormalizeViewDir(i.w);
n*=dot(n,v)<0?-1:1;
Light moon=GetMainLight(TransformWorldToShadowCoord(i.w+n*.009));
float2 uv=i.w.xz+i.w.y*float2(.26,1);
float grain=cloud(uv*5)*.24+cloud(uv*28)*.14+cloud(uv*1.6)*.32;
// Select a plane per flat facet. The atlas index is baked on each face.
float2 wall=abs(n.x)>abs(n.z)?i.w.zy:i.w.xy;
float2 st=abs(n.y)>.62?i.w.xz:wall;
float2 brush=st+float2(.037*cloud(st*4),.024*cloud(st*8));
float3 pig;
float lichen=0;
if(i.kind<.5||i.kind>3.5){
    float3 slate=SAMPLE_TEXTURE2D(_Slate,sampler_Wolf_linear_repeat,st*.46).rgb;
    float3 stone=SAMPLE_TEXTURE2D(_Rock,sampler_Wolf_linear_repeat,brush*.69).rgb;
    float tone=dot(stone,float3(.26,.64,.10));
    pig=.7+tone*.8+slate*.47;
    float patch=cloud(st*4.6)+.52*cloud(brush*10)+.14*cloud(brush*23);
    lichen=smoothstep(1.05,1.31,patch)*saturate(.29+.55*n.y-.19*i.w.y);
    float runs=cloud(wall*float2(23,2.4));
    pig*=1-.24*(1-abs(n.y))*smoothstep(.48,.84,runs);
}else if(i.kind<1.5){
    float3 timber=SAMPLE_TEXTURE2D(_Timber,sampler_Wolf_linear_repeat,st*float2(1.8,.72)).rgb;
    pig=.57+1.47*timber;
}else if(i.kind<2.5){
    float3 bark=SAMPLE_TEXTURE2D(_Bark,sampler_Wolf_linear_repeat,st*float2(1.65,.42)).rgb;
    pig=.65+1.5*bark;
}else{
    float3 ash=SAMPLE_TEXTURE2D(_Roof,sampler_Wolf_linear_repeat,st*float2(.43,.64)).rgb;
    pig=.61+1.46*ash;
}
float3 foliage=SAMPLE_TEXTURE2D(_Lichen,sampler_Wolf_linear_repeat,st*1.6).rgb;
float3 c=i.c.rgb*_Tint.rgb;
float stroke=floor(cloud(brush*float2(6.7,18.3))*5)*.043;
float3 paint=lerp(c*pig*(.93+stroke),(.25+foliage)*float3(.091,.20,.153),lichen*.75);
c=lerp(c,paint,i.c.a);
float3 light=float3(.19,.21,.35)+saturate(dot(n,moon.direction))*moon.color*(.4+.3*moon.shadowAttenuation);
float rim=pow(1-saturate(dot(n,v)),3);
float3 lit=c*(.63+grain)*light*lerp(.65,1,saturate(.6+n.y*.5))+rim*float3(.025,.055,.08);
return half4(lerp(lit,c*(1.9+.3*sin(_Time.y*6+i.w.x*15)),1-i.c.a),1);
}
ENDHLSL
}
Pass {
Name "ShadowCaster" Tags {"LightMode"="ShadowCaster"} ColorMask 0 Cull Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float4 vert(float3 p:POSITION):SV_POSITION{return TransformObjectToHClip(p);}
half4 frag():SV_Target{return 0;}
ENDHLSL
}
}
}
