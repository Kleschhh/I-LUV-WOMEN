Shader "Wolf/Spirit" {
Properties {_BaseMap("Fur",2D)="white"{} _Fade("Release",Range(0,1))=0}
SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
Pass {
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);float _Fade;
struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 n:TEXCOORD1;float3 w:TEXCOORD2;};
V vert(float3 p:POSITION,float2 uv:TEXCOORD0,float3 n:NORMAL){V o;o.w=TransformObjectToWorld(p);o.n=TransformObjectToWorldNormal(n);o.uv=uv;o.p=TransformWorldToHClip(o.w);return o;}
half4 frag(V i):SV_Target{
float3 c=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb;
float edge=pow(1-saturate(dot(normalize(i.n),GetWorldSpaceNormalizeViewDir(i.w))),2.3);
float fire=sin(i.w.x*18+_Time.y*5)+sin(i.w.z*25-_Time.y*3);
float v=i.w.y+.72+.09*fire-_Fade*1.95;clip(v);
return half4(c*1.3+float3(.027,.31,.52)*(.28+edge*2+smoothstep(.15,0,v)*4+.08*fire),1);
}
ENDHLSL
}}}
