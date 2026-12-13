Shader "Hackathon/Tutorial/Guiding star"
{
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent"}
        ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
        HLSLINCLUDE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V {float4 pos:SV_POSITION;float2 xy:TEXCOORD0;float side:TEXCOORD1;};
            V Vert(float3 p:POSITION)
            {
                V o;o.pos=TransformObjectToHClip(p);o.xy=2*p.xy;
                o.side=TransformObjectToWorldDir(p,false).z;
                return o;
            }
            half4 Frag(V i):SV_Target
            {
                float2 p=abs(i.xy);
                float r=length(p);
                float beat=.5+.5*sin(_Time.y*2.32);
                float aa=max(fwidth(r),.001);
                float arc=abs(r-.725);
                float2 q=float2(min(p.x,p.y),max(p.x,p.y));
                float gem=q.x*1.33+abs(q.y-.775);
                float crown=1-smoothstep(.112,.112+aa,gem);
                float ring=(1-smoothstep(.013,.013+aa,arc))*smoothstep(.067,.126,q.x);
                float rim=.55*(1-smoothstep(0,aa,abs(r-.655)))*smoothstep(.14,.28,q.x);
                float glow=(1-smoothstep(0,.154,arc))*(.2+.12*beat);
                half3 gold=lerp(half3(1.34,.545,.052),half3(2.15,1.44,.52),beat*.48+crown*.5);
                return half4(gold,saturate(glow+ring+rim+crown));
            }
            half4 Behind(V i):SV_Target
            {
                half4 c=Frag(i);
                // Reveal the near arc in tall grass without painting across the hero's head.
                c.a*=.67*(1-smoothstep(.03,.17,i.side));
                return c;
            }
        ENDHLSL
        Pass
        {
            ZTest LEqual
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }
        Pass
        {
            ZTest Greater
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Behind
            ENDHLSL
        }
    }
}
