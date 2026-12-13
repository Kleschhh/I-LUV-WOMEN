Shader "Hackathon/Objective Glow"
{
    Properties
    {
        [HDR] _Tint("Radiance",Color)=(1,.5,.05,1)
        [Enum(Spark,0,LeafAura,1,Exit,2)] _Shape("Shape",Float)=0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+5" }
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
                half _Shape;
            CBUFFER_END
            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 p : TEXCOORD0;
                half4 color : COLOR0;
            };
            Varyings Vert(float3 positionOS:POSITION,float2 uv:TEXCOORD0,half4 color:COLOR)
            {
                Varyings o;
                o.pos=TransformObjectToHClip(positionOS);
                o.p=uv*2-1;
                o.color=color;
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float2 p=abs(i.p);
                float r2=dot(p,p);
                half3 col;
                if(_Shape<.5)
                {
                    float d=sqrt(p.x)+sqrt(p.y);
                    float star=1-smoothstep(.57,.84,d);
                    float flare=exp(-r2*9)*.26+exp(-r2*34)*.38;
                    col=(_Tint.rgb*(star+flare)+half3(.4,.36,.19)*star)*i.color.rgb*i.color.a;
                }
                else if(_Shape<1.5)
                {
                    float pulse=.91+.09*sin(_Time.y*3);
                    col=_Tint.rgb*exp(-r2*4.8)*pulse;
                }
                else
                {
                    // Interrupted border sits inside the exit tile, with a centered lozenge.
                    float2 q=p-.66;
                    float dist=length(max(q,0))+min(max(q.x,q.y),0)-.12;
                    float edge=abs(dist);
                    float gap=smoothstep(.09,.24,min(p.x,p.y));
                    float corners=(.25+.75*gap)*(.64*exp(-edge*48)+.22*exp(-edge*12));
                    float diamond=abs(p.x+p.y-.37);
                    float glyph=.48*exp(-diamond*36)+.18*exp(-diamond*10)+.67*(1-smoothstep(.07,.14,p.x+p.y));
                    float fade=1-smoothstep(.80,.995,max(p.x,p.y));
                    col=_Tint.rgb*(corners+glyph+.19*exp(-r2*2))*fade*(.9+.1*sin(_Time.y*2.7));
                }
                return half4(col*_Tint.a,0);
            }
            ENDHLSL
        }
    }
}
