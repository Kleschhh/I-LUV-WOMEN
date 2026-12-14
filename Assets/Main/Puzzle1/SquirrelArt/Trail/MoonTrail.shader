Shader "Hackathon/Hazel/Moon trail" {
 Properties {
  _Grass("Moss",2D)="white"{}
  _Soil("Earth",2D)="white"{}
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_Grass); TEXTURE2D(_Soil);
 struct v2f{float4 pos:SV_POSITION;float3 w:TEXCOORD0;};
 v2f vert(float3 p:POSITION){
 v2f o; o.w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.w);return o;
 }
 half4 frag(v2f i):SV_Target{
 float2 p=i.w.xz;
 half3 g=SAMPLE_TEXTURE2D(_Grass,sampler_LinearRepeat,p*.54).rgb;
 half3 soil=SAMPLE_TEXTURE2D(_Soil,sampler_LinearRepeat,p*.57).rgb;
 float2 q=floor(p*16)*.0625;
 float patches=sin(q.x*4+q.y*2)+sin(q.x*2-q.y*4.6)+sin(q.x*7+q.y*8)*.55;
 float d=abs(p.x-.18*sin(p.y*1.13)-.15*sin(p.y*.54)+.06*patches);
 float moss=smoothstep(.57,1.08,d+.38*(g.g-soil.r)+.16*sin(p.y*2.7));
 half3 earth=soil*half3(.73,.48,.39)+half3(.061,.039,.037);
 half3 lawn=g*half3(.18,.37,.31)+half3(.005,.023,.04);
 half3 base=lerp(earth,lawn,moss);
 float pool=saturate(.38+patches*.14+.25*cos(p.y*2.52+p.x*1.7));
 float shadow=GetMainLight(TransformWorldToShadowCoord(i.w)).shadowAttenuation;
 base*=lerp(half3(.16,.33,.62),half3(.97,.88,.86),pool*(.3+.7*shadow))*lerp(1,.46,smoothstep(1,3,d));
 base+=half3(.28,.11,.015)*exp(-6*dot(p-float2(.29,5.44),p-float2(.29,5.44)));
 return half4(lerp(base,half3(.024,.092,.147),smoothstep(5,16,distance(i.w,_WorldSpaceCameraPos))),1);
 }
 ENDHLSL
 }
 }
}
