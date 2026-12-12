Shader "Hackathon/Menu/Soft Focus"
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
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
                float2 screen = GetNormalizedScreenSpaceUV(i.position);
                float2 radius = 0.016 * float2(_ScreenParams.y / _ScreenParams.x, 1);
                // Sunflower disk samples over the downscaled URP opaque texture.
                half3 sum = 0;
                [unroll] for (int n=0; n<32; ++n)
                {
                    float angle = n * 2.399963;
                    float2 offset = float2(cos(angle),sin(angle)) * sqrt(n / 32.0);
                    sum += SampleSceneColor(screen + offset * radius);
                }
                half3 color = sum * (0.50 / 32.0) + half3(.003, .010, .016);
                return half4(color, 1-smoothstep(.72,1.0,i.uv.x));
            }
            ENDHLSL
        }
    }
}
