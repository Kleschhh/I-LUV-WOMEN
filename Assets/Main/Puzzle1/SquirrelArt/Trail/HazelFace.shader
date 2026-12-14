Shader "Hackathon/Hazel/Expressions"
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
            #pragma fragment ExpressionColor
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #define _NORMALMAP 1
            #define _METALLICSPECGLOSSMAP 1
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

            float4x4 _ToHead;
            // x = smile, y = startle, z = squint, w = determination.
            float4 _Mood;
            Varyings Express(Attributes input)
            {
                float3 p = mul(_ToHead,float4(TransformObjectToWorld(input.positionOS.xyz),1)).xyz;
                float x = abs(p.x);
                float brow = smoothstep(.123,.14,p.y)*(1-smoothstep(.162,.181,p.y))
                           * smoothstep(.004,.023,x)*(1-smoothstep(.068,.086,x));
                float lips = (1-smoothstep(.034,.059,x))*(1-smoothstep(.012,.036,abs(p.y-.027)));
                float edge = smoothstep(.006,.036,x);
                float eye = (1-smoothstep(.012,.029,abs(p.y-.105)))*smoothstep(.007,.028,x)*(1-smoothstep(.063,.082,x));
                float dy = brow*(.018*_Mood.y - .012*_Mood.z + .005*_Mood.x
                          + _Mood.w*lerp(-.016,.008,smoothstep(.018,.062,x)));
                dy += lips*(.012*edge*_Mood.x - .014*_Mood.y*(1-smoothstep(.019,.032,p.y)) - .005*edge*_Mood.w);
                dy += eye*(p.y-.105)*(.22*_Mood.y-.68*_Mood.z);
                float dx = -p.x*lips*.19*_Mood.y;
                float3 delta = (_ToHead[0].xyz*dx + _ToHead[1].xyz*dy)/max(.001,dot(_ToHead[1].xyz,_ToHead[1].xyz));
                input.positionOS.xyz += TransformWorldToObjectDir(delta,false)*smoothstep(.063,.099,-p.z);
                return LitPassVertex(input);
            }

            void ExpressionColor(Varyings input, out half4 result : SV_Target0)
            {
                LitPassFragment(input, result);
                #if defined(REQUIRES_WORLD_SPACE_POS_INTERPOLATOR)
                float3 p = mul(_ToHead,float4(input.positionWS,1)).xyz;
                float2 mouth = (p.xy-float2(0,.010)) / float2(.016,.002+.008*_Mood.y);
                half opening = (1-smoothstep(.72,1.08,dot(mouth,mouth))) * _Mood.y
                             * smoothstep(.082,.107,-p.z);
                result.rgb=lerp(result.rgb,half3(.083,.012,.018),opening);
                #endif
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
