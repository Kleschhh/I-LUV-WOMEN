Shader "Hackathon/Firefly"
{
    Properties
    {
        [HDR] _Tint("Glow",Color) = (1.55,1.35,0.28,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
            CBUFFER_END
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR0;
            };
            Varyings Vert(float3 positionOS:POSITION, float2 uv:TEXCOORD0, half4 color:COLOR)
            {
                Varyings o;
                o.positionCS=TransformObjectToHClip(positionOS);
                o.uv=uv*2-1;
                o.color=color;
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float d=dot(i.uv,i.uv);
                float halo=.24*exp(-7*d) + .09*exp(-25*d);
                float core=1-smoothstep(.005,.023,d);
                half3 glow=(_Tint.rgb*(halo+core)+half3(.24,.22,.11)*core)*i.color.rgb;
                return half4(glow*i.color.a*_Tint.a,0);
            }
            ENDHLSL
        }
    }
}
