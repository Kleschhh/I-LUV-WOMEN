Shader "Hackathon/Menu/Boss Ribbon"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest [unity_GUIZTestMode] Cull Off Blend SrcAlpha OneMinusSrcAlpha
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
                // A gold-edged swallowtail pinned against the right side of the card.
                float2 p = (i.uv - float2(0, .5)) * float2(90, 30);
                float aa = max(.45, .55 * fwidth(p.y));
                float edge = min(14 - abs(p.y), p.x - 8 + .5 * abs(p.y));
                float trim = 1 - smoothstep(1.35 - aa, 1.35 + aa, edge);
                half3 gold = lerp(half3(.62,.27,.045), half3(1,.83,.33), i.uv.y);
                half3 velvet = lerp(half3(.105,.005,.015), half3(.39,.024,.038), i.uv.y);
                float x = abs(p.x - 22);
                float top = max(7.5 - 1.55*x, 1.05*x - 4.5);
                float crown = min(min(8 + .21*p.y - x, top - p.y), p.y + 3.5);
                float band = min(7 - x, 1 - abs(p.y + 6));
                float emblem = smoothstep(-aa, aa, max(crown, band));
                return half4(lerp(velvet, gold, max(trim, emblem)), smoothstep(-aa, aa, edge));
            }
            ENDHLSL
        }
    }
}
