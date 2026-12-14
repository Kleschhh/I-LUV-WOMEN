Shader "Hackathon/Menu/Level Lock"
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
                float2 p = (i.uv - .5) * 80;
                p.x = abs(p.x);
                float shackle = abs(length(float2(p.x,max(0,p.y-13)))-14)-2.9;
                shackle = max(shackle,2-p.y);
                float2 q = abs(p+float2(0,11));
                float plate = max(max(q.x-23,q.y-17),(q.x+q.y-35)*.707);
                float key = min(length(p+float2(0,8))-4.5,max(p.x-2.2,abs(p.y+14)-5));
                float dist = min(shackle,max(plate,-key));
                float aa = max(.01,.65*fwidth(p.y));
                half3 brass = lerp(half3(.33,.24,.135),half3(.87,.70,.40),i.uv.y);
                brass *= 1-.52*(1-smoothstep(.35,1.7,abs(plate+3.5)));
                return half4(brass,1-smoothstep(-aa,aa,dist));
            }
            ENDHLSL
        }
    }
}
