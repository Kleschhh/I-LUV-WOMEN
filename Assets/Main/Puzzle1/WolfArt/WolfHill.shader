Shader "Wolf/Distant heath" {
Properties { _Moss("Heather",2D)="white"{} }
SubShader {
 Tags {"Queue"="Transparent-90" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Back
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Moss);SAMPLER(sampler_Moss);
 struct V{float4 pos:SV_POSITION;float3 w:TEXCOORD0;};
 V vert(float3 p:POSITION){V o;o.w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.w);return o;}
 half4 frag(V i):SV_Target{
 float2 q=i.w.xz-float2(3,3);
 half3 fern=SAMPLE_TEXTURE2D(_Moss,sampler_Moss,q*.63).rgb;
 half3 turf=half3(.006,.017,.024)+fern*half3(.04,.065,.09);
 float h=length(q*float2(.89,1))+.15*sin(q.x*4)+.3*sin(q.y*1.6)+fern.g*.46;
 float edge=smoothstep(5.1,10.6,h);
 return half4(lerp(turf,half3(.01,.08,.134),edge),1-edge);
 }
 ENDHLSL
 }
}
}
