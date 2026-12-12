Shader "Hackathon/Intro/Iris"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Open ("Opening", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float _Open;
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
                float distancePx = length((i.uv - .5) * _ScreenParams.xy);
                float radius = lerp(-2, .5 * length(_ScreenParams.xy) + 2, _Open);
                return half4(0,0,0,i.alpha * smoothstep(-1,1,distancePx - radius));
            }
            ENDHLSL
        }
    }
}
