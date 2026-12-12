Shader "Hackathon/Menu/Golden Thread"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Volume ("Music volume", Range(0,1)) = .52
    }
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
            float _Volume;
            struct Varyings { float4 position:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };

            Varyings Vert(float3 position:POSITION, float2 uv:TEXCOORD0, half4 color:COLOR)
            {
                Varyings o;
                o.position = TransformObjectToHClip(position);
                o.uv = uv;
                o.color = color;
                return o;
            }

            // Signed distances in canvas units. Both RawImages share a 448 x 72 design.
            float speaker(float2 p)
            {
                p.y = abs(p.y);
                float body = max(abs(p.x - 19) - 5, p.y - 9);
                float cone = max(abs(p.x - 6) - 10, p.y + .68*p.x - 18);
                float2 q = p - float2(-1,0);
                float r = length(q);
                float waves = max(q.x + p.y*.83, min(abs(r-11),abs(r-21)) - 1.65);
                float crossMark = max(abs(abs(p.x+17)-p.y)*.707 - 1.9, p.y - 10);
                return min(min(body,cone), _Volume > 0 ? waves : crossMark);
            }

            half4 Frag(Varyings i):SV_Target
            {
                float2 p = i.uv - float2(0,36);
                float aa = max(fwidth(p.y)*.65,.2);
                float hot = i.color.r;
                half3 gold = half3(1,.70,.28);
                half3 cream = half3(1,.84,.50);
                half3 ink = half3(.003,.016,.028);
                float edge;
                half3 color;
                if (p.x < 376)
                {
                    // Handle range is inset 26 units from either end of the slider.
                    float x = 350 - 324*_Volume;
                    float rail = length(float2(max(abs(p.x-188)-162,0),p.y)) - 6.6;
                    float diamond = (abs(p.x-x)+abs(p.y)-17.5)*.707;
                    edge = min(rail,diamond);
                    float fill = smoothstep(x-aa,x+aa,p.x);
                    color = lerp(ink,cream,fill);
                    color = lerp(color,gold,smoothstep(-2-aa,-2+aa,rail));
                    float rim = smoothstep(1.0-aa,1.0+aa,abs(diamond+3.6));
                    half3 thumb = lerp(half3(.45,.17,.025),cream,rim);
                    color = lerp(color,thumb,1-smoothstep(-aa,aa,diamond));
                }
                else
                {
                    edge = speaker(p - float2(412,0));
                    color = cream;
                }
                float core = 1-smoothstep(-aa,aa,edge);
                float glow = exp(-max(0,edge)*.23)*(.49+.35*hot);
                color = lerp(half3(1,.39,.04),color,core);
                return half4(color*(1+.25*hot),max(core,glow)*i.color.a);
            }
            ENDHLSL
        }
    }
}
