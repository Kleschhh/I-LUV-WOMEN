Shader "Hackathon/Menu/Firefly"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off Cull Off Blend SrcAlpha One
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 position:SV_POSITION; float2 uv:TEXCOORD0; half alpha:COLOR; };
            Varyings Vert(float3 position:POSITION, float2 uv:TEXCOORD0, half4 color:COLOR)
            {
                Varyings o;
                o.position = TransformObjectToHClip(position);
                o.uv = uv;
                o.alpha = color.a;
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float radius = length(i.uv-.5);
                half spark = 1-smoothstep(.03,.065,radius);
                half glow = exp(-radius*9)*saturate(2-4*radius);
                return half4(half3(1,.48,.07)*glow + half3(1,.86,.27)*spark,i.alpha);
            }
            ENDHLSL
        }
    }
}
