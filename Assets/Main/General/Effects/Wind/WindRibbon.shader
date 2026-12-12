Shader "Hackathon/Effects/Wind Ribbon"
{
    Properties
    {
        [HDR] _Tint ("Tint", Color) = (1, 1, 1, 1)
        _Opacity ("Opacity", Range(0, 1)) = 0.95
        _MinPixelWidth ("Minimum width in pixels", Range(0, 3)) = 1.45
        _Core ("Core width", Range(0, 0.9)) = 0.38
        _EdgeSoftness ("Edge softness", Range(0.35, 3)) = 1.15
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _Opacity, _Core, _EdgeSoftness, _MinPixelWidth;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 ribbon : TEXCOORD0;
                float3 tangentWS : TEXCOORD1;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float side : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                float3 center = TransformObjectToWorld(input.positionOS.xyz);
                float3 tangent = SafeNormalize(input.tangentWS);
                float3 edge = cross(tangent,GetWorldSpaceNormalizeViewDir(center));
                if (dot(edge,edge) < 0.00001)
                {
                    float3 fallback = abs(tangent.y) > 0.95 ? float3(1,0,0) : float3(0,1,0);
                    edge = cross(tangent,fallback);
                }
                float3 right = SafeNormalize(edge);
                float4 centerCS = TransformWorldToHClip(center);
                float2 unitPixels = mul((float3x3)GetWorldToViewMatrix(), right).xy
                    * float2(UNITY_MATRIX_P._m00, UNITY_MATRIX_P._m11) * (_ScaledScreenParams.xy * 0.5);
                float pixelsPerUnit = length(unitPixels) / max(abs(centerCS.w), 0.0001);
                float halfPixels = input.ribbon.y * pixelsPerUnit;
                float floorPixels = _MinPixelWidth * 0.5;
                float expanded = max(input.ribbon.y, floorPixels / max(pixelsPerUnit, 0.001));
                expanded = min(expanded, input.ribbon.y + 0.15);
                float coverage = sqrt(saturate(halfPixels / max(max(floorPixels,halfPixels), 0.001)));
                center += right * (input.ribbon.x * expanded);
                output.positionCS = TransformWorldToHClip(center);
                output.side = input.ribbon.x;
                output.color = input.color;
                output.color.a *= coverage;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half border = 1.0h - smoothstep(_Core,1.0h,abs(input.side));
                half opacity = pow(saturate(border),_EdgeSoftness) * input.color.a * _Tint.a * _Opacity;
                #ifndef UNITY_COLORSPACE_GAMMA
                    half3 color = SRGBToLinear(input.color.rgb);
                #else
                    half3 color = input.color.rgb;
                #endif
                return half4(color * _Tint.rgb,opacity);
            }
            ENDHLSL
        }
    }
    Fallback Off
}


