Shader "Hackathon/Hazel/DeepGrove" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50"}
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha Cull Off ZWrite Off ZTest LEqual
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
 float4 vert(float3 v:POSITION):SV_POSITION{
    // Reject the foreground on the camera depth buffer even if the depth copy is downscaled.
    float4 plane=mul(UNITY_MATRIX_P,float4(0,0,-3.15,1));
    return float4(2*v.xy*plane.w,plane.zw);
 }
 half4 frag(float4 p:SV_POSITION):SV_Target{
    float2 uv=GetNormalizedScreenSpaceUV(p);
    float d=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
    float k=smoothstep(3.1,13,d);
    return half4(lerp(half3(.012,.036,.094),half3(.037,.135,.19),k)*(.62+.52*uv.y),.035+.75*k);
 }
 ENDHLSL
 }
 }
}
