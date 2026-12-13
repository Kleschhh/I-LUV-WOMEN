Shader "Hackathon/Forest Interface"
{
    Properties
    {
        [PerRendererData] _MainTex("Artwork",2D)="white"{}
        _Style("Element",Float)=0
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float _Style;
            CBUFFER_END
            struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half4 tint:COLOR;};
            V Vert(float3 p:POSITION,float2 uv:TEXCOORD0,half4 color:COLOR)
            {
                V o;o.pos=TransformObjectToHClip(p);o.uv=uv;o.tint=color;return o;
            }
            float box(float2 p,float2 b,float radius)
            {
                float2 d=abs(p)-b+radius;
                return min(max(d.x,d.y),0)+length(max(d,0))-radius;
            }
            half4 Frag(V i):SV_Target
            {
                float2 uv=float2(i.uv.x,1-i.uv.y);
                half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
                float2 d=abs(uv-.5)*2;
                float2 px=i.pos.xy/_ScreenParams.xy;
                float aspect=_ScreenParams.x/_ScreenParams.y;
                float side=abs(px.x-.5)*aspect;
                float margin=smoothstep(.415,.59,side);
                if(_Style<.5)
                {
                    float edge=pow(pow(d.x,3.8)+pow(d.y,3.8),1./3.8);
                    float v=smoothstep(.61,1.04,edge);
                    float corners=smoothstep(.82,1.13,edge);
                    float amount=saturate(v*.91+corners*.12);
                    float mask=max(margin,smoothstep(.79,.995,d.y));
                    amount=max(amount,.98*smoothstep(.57,.98,d.y)*step(.5,1.-uv.y));
                    float shade = max(amount*mask,(1-smoothstep(.058,.198,uv.y))*.99);
                    float outside=smoothstep(.53,1.075,side);
                    shade=max(shade,.87*outside);
                    shade=max(shade,.975*smoothstep(.435,.785,side)*(1-smoothstep(.185,.451,uv.y)));
                    c=half4(.0005,.014,.021,shade);
                }
                else if(_Style<1.5)
                {
                    // Mask the old copy area so the live counter is the only text.
                    float2 p=uv*float2(432,102);
                    float field=box(p-float2(241,65),float2(100,15),6);
                    c.rgb=lerp(c.rgb,half3(.0045,.020,.019),1-smoothstep(-1.,1.,field));
                    float panel=1-smoothstep(0.,6.,box(p-float2(216,65),float2(139,25),24));
                    float stroke=smoothstep(.018,.096,c.r*1.6+c.g*.28);
                    c.a=max(panel,stroke)*(1-smoothstep(.91,1.,uv.y));
                }
                else if(_Style<2.5)
                {
                    c.a=(1-smoothstep(.57,1.,uv.x))*smoothstep(.0,.175,uv.y)*margin;
                }
                else if(_Style<3.5)
                {
                    float radius=length(uv*float2(280,202)-float2(159,96));
                    c.rgb=lerp(half3(.0006,.013,.017),c.rgb,smoothstep(49.,72.,radius));
                    c.a=smoothstep(.0,.27,uv.x)*smoothstep(.0,.19,uv.y)*margin;
                }
                else if(_Style<4.5)
                {
                    c.a=1-smoothstep(.91,1.,length(d));
                }
                else if(_Style<5.5)
                {
                    c.a=smoothstep(.025,.13,c.r*1.5+c.g*.35)*smoothstep(.085,.225,uv.x)*(1-smoothstep(.775,.915,uv.x));
                }
                else if(_Style<7.5)
                {
                    bool card=_Style<6.5;
                    float2 sz=card?float2(440,230):float2(224,52);
                    float2 p=(uv-.5)*sz;
                    float a=box(p,sz*.5-3,card?34.:23.);
                    float inner=abs(a+5);
                    float trim=(1-smoothstep(.38,1.48,abs(a)))+.48*(1-smoothstep(.0,1.05,inner));
                    half3 brass=lerp(half3(.33,.145,.024),half3(.98,.77,.295),.55+.45*cos(uv.x*13+uv.y*4));
                    half3 wash=card?half3(.003,.018,.021):half3(.009,.058,.042);
                    wash+=half3(.007,.027,.014)*saturate(1-length(d))*(1-uv.y);
                    c=half4(lerp(wash,brass,saturate(trim)),1-smoothstep(.6,1.65,a));
                }
                else if(_Style<8.5)
                {
                    c.a=(1-smoothstep(.48,1.,uv.y))*(1-smoothstep(.78,1.,uv.x));
                }
                else if(_Style<9.5)
                {
                    c.a=(1-smoothstep(.48,1.,uv.y))*smoothstep(.0,.22,uv.x);
                }
                else if(_Style<10.5)
                {
                    c.a=(1-smoothstep(.32,1.,uv.x))*smoothstep(0.,.19,uv.y)*(1-smoothstep(.76,1.,uv.y))*margin;
                }
                else if(_Style<11.5)
                {
                    c.a=smoothstep(.0,.68,uv.x)*smoothstep(0.,.19,uv.y)*(1-smoothstep(.76,1.,uv.y))*margin;
                }
                else
                {
                    c.a=smoothstep(.025,.13,c.r*1.5+c.g*.35)*smoothstep(0.,.1,uv.x)*(1-smoothstep(.9,1.,uv.x));
                }
                return c*i.tint;
            }
            ENDHLSL
        }
    }
}
