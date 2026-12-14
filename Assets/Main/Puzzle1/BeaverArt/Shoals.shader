Shader "Hackathon/Beaver/Shoals"
{
 Properties{_Sand("Sand",2D)="white"{} _Stone("Flagstones",2D)="white"{} _Grass("Moss",2D)="white"{} _Wet("Waterline",Float)=0}
 SubShader{Tags{"RenderPipeline"="UniversalPipeline"}
 Pass{
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Sand);TEXTURE2D(_Stone);TEXTURE2D(_Grass);
 CBUFFER_START(UnityPerMaterial)
 float _Wet;
 CBUFFER_END
 struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float2 world:TEXCOORD1;};
 V Vert(float3 p:POSITION,float2 uv:TEXCOORD0){
 V o;float3 w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(w);o.world=w.xz;o.uv=uv;return o;}
 half4 Frag(V i):SV_Target{
 float2 w=i.world;float2 uv=i.uv;
 float3 sand=SAMPLE_TEXTURE2D(_Sand,sampler_LinearRepeat,w*.68).rgb;
 float3 stone=SAMPLE_TEXTURE2D(_Stone,sampler_LinearRepeat,w*.81).rgb;
 float3 moss=SAMPLE_TEXTURE2D(_Grass,sampler_LinearRepeat,w*.71).rgb;
 float patch=.43+.19*sin(w.x*2.7+sin(w.y*4))+.16*cos(w.y*3.1+w.x)+.31*(moss.g-.25);
 float3 c=lerp(sand,stone,smoothstep(.35,.68,patch)*lerp(.83,.37,_Wet));
 c=lerp(c,moss,smoothstep(.56,.82,patch)*.73);
 float2 p=abs(2*uv-1);
 c*=lerp(float3(1,.95,.89),float3(.57,.74,.77),_Wet);
 c*=.81+.16*sin(.96*w.x+1.41*w.y)+.07*sin(8*w.y+w.x*3);
 c*=1-.31*smoothstep(.93,1,max(p.x,p.y));
 // Cool shade with a break in the canopy at the centre.
 float canopy=.57+.13*cos(w.x*1.9+w.y)*sin(w.y*1.55);
 c*=float3(.42,.58,.83)*canopy;
 c+=float3(.02,.012,.005)*smoothstep(.37,.73,patch);
 return half4(c,1);}
 ENDHLSL
 }
 }
}
