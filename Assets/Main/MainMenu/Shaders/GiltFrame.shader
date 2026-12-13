Shader "Hackathon/Menu/Gilt Frame"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Shape ("Width / height", Float) = 4
        _Button ("Button decoration", Float) = 1
        _PanelOpacity ("Panel opacity", Range(0,1)) = .993
        _Stroke ("Line width", Float) = .012
    }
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
            float _Shape, _Button, _Stroke, _PanelOpacity;
            struct Varyings { float4 position:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
            Varyings Vert(float3 position:POSITION, float2 uv:TEXCOORD0, half4 color:COLOR)
            {
                Varyings o;
                o.position = TransformObjectToHClip(position);
                o.uv = uv;
                o.color = color;
                return o;
            }

            half4 Frag(Varyings i):SV_Target
            {
                float2 p = abs(i.uv - .5) * float2(_Shape,1);
                float2 d = p - (float2(_Shape,1)*.5 - (_Button > .5 ? .115 : .017));
                float boundary = _Button > .5 ? max(d.y, (d.x + p.y*.69)*.824)
                                          : max(max(d.x,d.y), (d.x+d.y+.05)*.707);
                float aa = max(fwidth(boundary),.0001);
                float edge = abs(boundary);
                if (_Button > .5)
                {
                    float2 q = abs(float2(d.x+.255,p.y));
                    float diamond = abs(abs(q.x-.082)+q.y-.042);
                    diamond = min(diamond, abs(abs(q.y-.082)+q.x-.042));
                    edge = min(edge,diamond);
                }
                float rim = 1-smoothstep(_Stroke*.5-aa*.5,_Stroke*.5+aa*.5,edge);
                float hot = _Button * i.color.r;
                float gleam = exp(-edge*32) * hot;
                float fill = (1-smoothstep(-aa,aa,boundary)) * (_Button > .5 ? .74 : _PanelOpacity);
                half3 navy = lerp(half3(.002,.012,.024),half3(.009,.042,.063),i.uv.y);
                half3 gold = half3(1,.58,.17) + .28*hot;
                half3 color = lerp(navy,half3(.18,.085,.026),hot*.72);
                color = lerp(color,gold,saturate(rim+.52*gleam));
                return half4(color, max(fill,max(rim,.72*gleam))*i.color.a);
            }
            ENDHLSL
        }
    }
}
