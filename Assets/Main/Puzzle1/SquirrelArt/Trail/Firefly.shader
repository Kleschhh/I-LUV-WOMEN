Shader "Hackathon/Hazel/Firefly" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+50"}
 Pass {
 Blend One One Cull Off ZWrite Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct v2f {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float depth:TEXCOORD1;};
 v2f vert(float3 v:POSITION,float2 uv:TEXCOORD0){v2f o;o.p=TransformObjectToHClip(v);o.uv=uv-.5;o.depth=o.p.w;return o;}
 half4 frag(v2f i):SV_Target{
 float r=dot(i.uv,i.uv);
 return half4((half3(5.2,3.8,.72)*exp(-310*r)+half3(.58,.39,.036)*exp(-29*r))*smoothstep(.52,1.26,i.depth)*(1-smoothstep(7,12,i.depth)),1);
 }
 ENDHLSL
 }
 }
}
