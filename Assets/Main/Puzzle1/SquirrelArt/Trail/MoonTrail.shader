Shader "Hackathon/Hazel/Moon trail" {
 Properties {
  _Path("Grass and earth",2D)="white"{}
  _Verge("Grass only",2D)="white"{}
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_Path); TEXTURE2D(_Verge);
 float4 _Walker, _Animal, _Fern, _Cone;
 struct v2f{float4 pos:SV_POSITION;float3 w:TEXCOORD0;float2 uv:TEXCOORD1;};
 v2f vert(float3 p:POSITION,float2 uv:TEXCOORD0){
 v2f o; o.w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.w);o.uv=uv;return o;
 }
 float pool(float2 d,float2 r){d/=r;return exp(-dot(d,d));}
 half4 frag(v2f i):SV_Target{
 float2 p=i.w.xz;
 half3 road=SAMPLE_TEXTURE2D(_Path,sampler_LinearClamp,i.uv).rgb;
 half3 grass=SAMPLE_TEXTURE2D(_Verge,sampler_LinearClamp,i.uv).rgb;
 half3 paint=lerp(road,grass,smoothstep(1.34,1.59,abs(p.x)));
 float2 q=p+grass.rg*.32;
 float gaps=.5+.20*sin(q.x*4+q.y*2)+.18*sin(q.x*2-q.y*4.6)+.14*sin(q.x*7+q.y*8);
 float shadow=GetMainLight(TransformWorldToShadowCoord(i.w)).shadowAttenuation;
 float light=smoothstep(.27,.82,gaps)*(.32+.68*shadow);
 half3 base=paint*lerp(half3(.09,.15,.29),half3(.53,.54,.66),light);
 base*=lerp(1,.32,smoothstep(.7,3.8,abs(p.x)));
 base+=paint*half3(.42,.17,.035)*pool(p-_Walker.xz,float2(.72,.79));
 base+=half3(.32,.13,.017)*pool(p-_Fern.xz,float2(.37,.37))*saturate(1-_Fern.y);
 base*=1-.64*pool(p-_Walker.xz,float2(.20,.15));
 base*=1-.64*pool(p-_Animal.xz,float2(.17,.18))*saturate(1.4-2*_Animal.y);
 base*=1-.57*pool(p-_Cone.xz,float2(.08,.08))*saturate(1.3-5*_Cone.y);
 return half4(lerp(base,half3(.024,.092,.147),smoothstep(4,14,distance(i.w,_WorldSpaceCameraPos))),1);
 }
 ENDHLSL
 }
 }
}
