Shader "Hackathon/Intro/Expression"
{
    Properties
    {
        _BaseMap ("Albedo", 2D) = "white" {}
        _BaseColor ("Tint", Color) = (1,1,1,1)
        _BumpMap ("Normal", 2D) = "bump" {}
        _BumpScale ("Normal strength", Float) = 1
        _MetallicGlossMap ("Metallic", 2D) = "white" {}
        _Smoothness ("Smoothness", Range(0,1)) = 1
        [HideInInspector] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex Express
            #pragma fragment LitPassFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #define _NORMALMAP 1
            #define _METALLICSPECGLOSSMAP 1
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

            float4x4 _ToHead;
            float _Resolve;

            Varyings Express(Attributes input)
            {
                // In the Mixamo head frame the face looks along negative Z.
                float3 p = mul(_ToHead, float4(TransformObjectToWorld(input.positionOS.xyz),1)).xyz;
                float x = abs(p.x);
                float brow = smoothstep(.124,.143,p.y) * (1-smoothstep(.168,.181,p.y))
                           * smoothstep(.009,.027,x) * (1-smoothstep(.069,.085,x));
                float2 corner = (p.xy - float2(.032,.026)) / float2(.026,.019);
                float lift = brow * (p.x > 0 ? .013 : -.009 * saturate(1.7 - 18*x))
                           + .008 * saturate(1-dot(corner,corner));
                float3 up = _ToHead[1].xyz;
                input.positionOS.xyz += TransformWorldToObjectDir(up,false) *
                    (lift * _Resolve * smoothstep(.07,.105,-p.z));
                return LitPassVertex(input);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
