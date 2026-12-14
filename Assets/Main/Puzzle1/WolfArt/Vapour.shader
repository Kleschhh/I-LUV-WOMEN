Shader "Wolf/Vapour" {
Properties { [HDR]_Tint("Light",Color)=(.2,.9,1,1) _Mode("Form",Float)=0 }
SubShader {Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent"}
Pass {Blend SrcAlpha One ZWrite Off Cull Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float4 _Tint;float _Mode;
struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float seed:TEXCOORD1;};
V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
 V o;o.uv=uv;float t=_Time.y;
 float3 origin=TransformObjectToWorld(float3(0,0,0));o.seed=origin.x*11+origin.z*16;
 if(_Mode==1){p.x+=uv.y*(sin(uv.y*7.7-3.1*t+o.seed)*.19+uv.y*.245);p.y+=uv.y*.14*sin(5*t+o.seed);}
 if(_Mode==2){p.x+=.12*sin(.22*t+o.seed);p.y+=.05*cos(t*.32+o.seed);}
 o.p=TransformObjectToHClip(p);return o;}
half4 frag(V i):SV_Target{
 float2 q=i.uv*2-1;float d=length(q);float t=_Time.y;
 float a=pow(saturate(1-d),2.6);
 if(_Mode==1){
 float h=i.uv.y;float l=abs(q.x+.22*sin(h*9-t*3.1+i.seed));
 a=pow(saturate(1-l/(.87-.835*h)),1.29)*(1-h*h)*smoothstep(0,.22,h);
 }else if(_Mode==2){
 float b=sin(q.x*8+t*.6+i.seed)+sin(q.x*4+q.y*6-t*.46);
 a=smoothstep(.02,.84,1-d+.08*b)*(.7+.14*b);
 }else if(_Mode==3)a=saturate(1-abs(d-.82)*18);
 return half4(_Tint.rgb,a*_Tint.a);
}
ENDHLSL
}}}
