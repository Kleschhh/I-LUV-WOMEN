Shader "Hackathon/Skybox/Maritime Daylight"
{
    Properties
    {
        [NoScaleOffset] _Clouds ("Cloud panorama", 2D) = "black" {}
        _HorizonColor ("Horizon", Color) = (0.44, 0.91, 0.95, 1)
        _LowSkyColor ("Low sky", Color) = (0.010, 0.61, 0.83, 1)
        _MidSkyColor ("Mid sky", Color) = (0.022, 0.29, 0.71, 1)
        _ZenithColor ("Zenith", Color) = (0.045, 0.16, 0.55, 1)
        _BelowColor ("Below the horizon", Color) = (0.10, 0.28, 0.43, 1)
        _SunGlowColor ("Sun glow", Color) = (0.78, 0.91, 1.0, 1)
        _SunAzimuth ("Sun azimuth", Range(-180, 180)) = -35
        _SunAltitude ("Sun altitude", Range(0, 90)) = 47
        _SunGlow ("Sun glow strength", Range(0, 0.6)) = 0.17
        _Haze ("Cloud haze at horizon", Range(0, 1)) = 0.37
        _CloudTint ("Cloud tint", Color) = (0.983, 0.994, 1, 1)
        _CloudOpacity ("Cloud opacity", Range(0, 1)) = 1
        _CloudExposure ("Cloud exposure (EV)", Range(-2, 2)) = 0
        _CloudRotation ("Cloud rotation", Range(0, 360)) = 0
        _Exposure ("Sky exposure (EV)", Range(-2, 2)) = 0
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            sampler2D _Clouds;
            float4 _HorizonColor, _LowSkyColor, _MidSkyColor, _ZenithColor, _BelowColor, _SunGlowColor, _CloudTint;
            float _SunAzimuth, _SunAltitude, _SunGlow, _Haze, _CloudOpacity, _CloudExposure;
            float _CloudRotation, _Exposure;

            struct Input
            {
                float4 vertex : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 direction : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Input input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.position = UnityObjectToClipPos(input.vertex);
                output.direction = input.vertex.xyz;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float3 direction = normalize(input.direction);
                float altitude = asin(clamp(direction.y, -1.0, 1.0));
                float above = altitude * (2.0 / UNITY_PI);

                float3 sky = lerp(_HorizonColor.rgb, _LowSkyColor.rgb, smoothstep(-0.01, 0.16, above));
                sky = lerp(sky, _MidSkyColor.rgb, smoothstep(0.077, 0.315, above));
                sky = lerp(sky, _ZenithColor.rgb, smoothstep(0.24, 0.68, above));
                sky = lerp(sky, _BelowColor.rgb, smoothstep(0.0, 0.34, -above));

                float sA, cA, sH, cH;
                sincos(radians(_SunAzimuth), sA, cA);
                sincos(radians(_SunAltitude), sH, cH);
                float sun = saturate(dot(direction, float3(sA * cH, sH, cA * cH)));
                float halo = pow(sun, 8.0) * 0.78 + pow(sun, 45.0) * 0.22;
                sky = lerp(sky, _SunGlowColor.rgb, halo * _SunGlow * smoothstep(0.01, 0.32, above));

                float longitude = atan2(direction.x, direction.z);
                float2 uv = float2(0.5 + longitude / (2.0 * UNITY_PI) - _CloudRotation / 360.0,
                                   0.5 + altitude / UNITY_PI);
                float2 dx = ddx(uv);
                float2 dy = ddy(uv);
                // Across the panorama seam the direction is continuous, while atan2 jumps.
                dx.x -= round(dx.x);
                dy.x -= round(dy.x);
                float4 cloud = tex2Dgrad(_Clouds, uv, dx, dy);
                float horizonHaze = _Haze * (1.0 - smoothstep(-0.008, 0.14, above));
                cloud.rgb *= _CloudTint.rgb * exp2(_CloudExposure);
                cloud.rgb = lerp(cloud.rgb, _HorizonColor.rgb, horizonHaze);
                sky = lerp(sky, cloud.rgb, cloud.a * _CloudOpacity);
                return float4(sky * exp2(_Exposure), 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}

