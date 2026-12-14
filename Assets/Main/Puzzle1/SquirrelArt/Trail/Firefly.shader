Shader "Hackathon/Hazel/Firefly" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+50"}
 Pass {
 Blend One One Cull Off ZWrite Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct v2f {float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
 v2f vert(float3 v:POSITION,float2 uv:TEXCOORD0){v2f o;o.p=TransformObjectToHClip(v);o.uv=uv-.5;return o;}
 half4 frag(v2f i):SV_Target{
 float r=dot(i.uv,i.uv);
 return half4((half3(3.2,2.4,.52)*exp(-410*r)+half3(.44,.26,.026)*exp(-29*r))*smoothstep(.34,1.4,1/max(i.p.w,.0001)),1);
 }
 ENDHLSL
 }
 }
}
