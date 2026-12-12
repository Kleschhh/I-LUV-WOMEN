Shader "Hackathon/Menu/Contact Shadow"
{
    SubShader
    {
        Tags { "Queue"="Transparent-10" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 position:SV_POSITION; float2 uv:TEXCOORD0; };
            Varyings Vert(float3 position:POSITION, float2 uv:TEXCOORD0)
            {
                Varyings o;
                o.position = TransformObjectToHClip(position);
                o.uv = uv;
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float d = length(i.uv-.5);
                return half4(.001,.002,.006,.84*(1-smoothstep(.06,.5,d)));
            }
            ENDHLSL
        }
    }
}
