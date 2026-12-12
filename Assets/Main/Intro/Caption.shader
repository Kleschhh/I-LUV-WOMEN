Shader "Hackathon/Intro/Caption"
{
    Properties { [PerRendererData] _MainTex ("Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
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
                float2 p = abs(i.uv - float2(.5,.086)) * float2(_ScreenParams.x / _ScreenParams.y, .34);
                float ruleDistance = max(p.y - .0008, max(.014-p.x, p.x-.16));
                float ornament = min(abs(p.x+p.y-.008)-.00085,p.x+p.y-.003);
                float d = min(ruleDistance,ornament);
                half trim = (1 - smoothstep(-.0006,.0006,d)) * saturate(1.25 - p.x*7);
                half shade = .94 * (1-smoothstep(.35,1,i.uv.y));
                return half4(lerp(half3(.001,.004,.012),half3(.98,.56,.14),trim), shade*i.alpha);
            }
            ENDHLSL
        }
    }
}
