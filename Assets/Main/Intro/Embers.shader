Shader "Hackathon/Intro/Embers"
{
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 position:SV_POSITION; half heat:TEXCOORD0; };

            // Each tapered flame has its own phase and a travelling wave from base to tip.
            Varyings Vert(float3 p:POSITION, float3 data:TEXCOORD0)
            {
                Varyings o;
                float h = data.x;
                float phase = data.y;
                float time = _Time.y * 6 + phase;
                float wave = time - h * 5;
                p.y *= 1 + .19 * sin(time) + .09 * cos(1.7 * time + h);
                p.x += h * (.09 * sin(wave) + .045 * sin(wave * 1.7) + .06 * h);
                p.z += h * .072 * cos(wave * .9);
                o.position = TransformObjectToHClip(p);
                o.heat = saturate(1.05 - h * .96 + .1 * sin(wave) + data.z);
                return o;
            }

            half4 Frag(Varyings i):SV_Target
            {
                half3 red = lerp(half3(.66,.009,.023),half3(2,.075,.006),smoothstep(.08,.38,i.heat));
                half3 amber = lerp(red,half3(3,.58,.018),smoothstep(.36,.64,i.heat));
                return half4(lerp(amber,half3(4,2.4,.48),smoothstep(.62,.95,i.heat)),1);
            }
            ENDHLSL
        }
    }
}
