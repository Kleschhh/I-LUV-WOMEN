Shader "Hackathon/Hazel/DeepGrove" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50"}
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha Cull Off ZWrite Off ZTest Always
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
 float4 vert(float3 v:POSITION):SV_POSITION{return float4(2*v.xy,0,1);}
 half4 frag(float4 p:SV_POSITION):SV_Target{
 float2 uv=GetNormalizedScreenSpaceUV(p);
 float d=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
 float k=smoothstep(2.4,12,d);
 return half4(lerp(half3(.006,.022,.059),half3(.025,.114,.19),k)*(.62+.52*uv.y),.08+.45*smoothstep(1.7,5.5,d)+.44*k);
 }
 ENDHLSL
 }
 }
}
