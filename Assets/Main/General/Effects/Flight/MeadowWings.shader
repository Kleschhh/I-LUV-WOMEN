Shader "Hackathon/Meadow Wings"
{
    Properties
    {
        _Saturation("Saturation",Range(0,1)) = 0.84
        _Value("Brightness",Range(0,1)) = 0.86
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half _Saturation;
                half _Value;
            CBUFFER_END
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 world : TEXCOORD0;
                half4 color : COLOR0;
                half fog : TEXCOORD1;
            };
            Varyings Vert(float3 positionOS:POSITION, half4 color:COLOR)
            {
                Varyings o;
                o.world = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(o.world);
                o.fog = ComputeFogFactor(o.positionCS.z);
                o.color = color;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                // Both sides of the thin wing transmit part of the skylight.
                float3 normal = normalize(cross(ddy(i.world),ddx(i.world)));
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.world));
                // Mesh particles may have no light probe data in preview scenes.
                half3 sky = max(half3(.082h,.090h,.118h),SampleSH(half3(0,1,0)));
                half facing = .35h + .38h*abs(dot(normal,sun.direction));
                half3 light = min(1.0h, .76h*sky + facing*sun.color*sun.shadowAttenuation*sun.distanceAttenuation);
                half3 paint = lerp(dot(i.color.rgb,half3(.2126,.7152,.0722)),i.color.rgb,_Saturation);
                return half4(MixFog(paint * light * _Value,i.fog),1);
            }
            ENDHLSL
        }
    }
}
