Shader "Hackathon/Hazel/Pool"
{
    Properties
    {
        _Bed("Pebbles",2D)="gray"{}
        _Deep("Blue channel", Color)=(.043,.164,.338,1)
        _Shallow("Turquoise shallows", Color)=(.088,.535,.579,1)
        _Foam("Moon on foam", Color)=(.6,.89,.98,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Bed);SAMPLER(sampler_Bed);
            CBUFFER_START(UnityPerMaterial)
                half4 _Deep,_Shallow,_Foam;
            CBUFFER_END
            struct V {float4 pos:SV_POSITION;float2 xy:TEXCOORD0;float2 world:TEXCOORD1;};
            V Vert(float3 p:POSITION)
            {
                V o;float3 w=TransformObjectToWorld(p);
                o.pos=TransformWorldToHClip(w);o.xy=p.xz*2;o.world=w.xz;return o;
            }
            float hash(float2 p)
            {
                float3 p3=frac(p.xyx*float3(.1031,.103,.0973));
                p3+=dot(p3,p3.yzx+33.33);
                return frac((p3.x+p3.y)*p3.z);
            }
            float noise(float2 p)
            {
                float2 i=floor(p),u=frac(p);
                u=u*u*(3-2*u);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),
                  lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);
            }
            half4 Frag(V i):SV_Target
            {
                float t=_Time.y;
                float2 p=i.xy,w=i.world;
                float2 chop=float2(noise(w*float2(6.7,12.6)+float2(.45*t,-.62*t)),
                                   noise(w*float2(4.5,9.3)+float2(-.34*t,.49*t)))-.5;
                float2 q=p+.069*chop+.013*sin(p.yx*19+t*1.6);
                float r=length(q);
                float shore=1-r+.062*(noise(w*4.3)-.5);
                float bay=noise(w*1.9+chop*.39);
                float shallow=smoothstep(.22,.96,r+.69*(bay-.47)+.087*sin(7*q.y));
                float3 bed=SAMPLE_TEXTURE2D(_Bed,sampler_LinearRepeat,w*.66+.071*chop).rgb;
                float3 water=lerp(_Deep.rgb,_Shallow.rgb,shallow);
                water*=.81+bed.g*.57+bay*.29+.25*chop.y;
                // Two counter-moving wave fields break the highlights into short strokes.
                float ripple=noise(w*float2(9,24)+float2(.65*t,.75*t)+chop*1.36);
                float caustic=abs(noise(q*9+chop*.51+float2(.1*t,-.2*t))-.54);
                water+=float3(.034,.12,.099)*shallow*(1-smoothstep(.02,.086,caustic));
                float light=smoothstep(.756,.942,ripple)*smoothstep(.26,.64,bay+.55*chop.x);
                float foam=1-smoothstep(.008,.028,abs(shore-.044-.015*sin(t*2+w.y*11)));
                foam+=.57*(1-smoothstep(.006,.021,abs(shore-.11)))*smoothstep(.29,.64,ripple);
                float petals=0;
                // Small rings emanate from the eight groups of lily pads.
                [unroll] for(int k=0;k<8;k++){
                    float a=.12+k*.773;
                    float2 delta=q-float2(.7176*cos(a),.6993*sin(a));
                    float d=length(delta*float2(.89,1.15));
                    float cycle=frac(.243*t+.43*k);
                    petals+= (1-smoothstep(.005,.017,abs(d-.107-.14*cycle)))
                      *(1-cycle)*smoothstep(.29,.62,ripple+chop.y*.31);
                }
                float reflection=smoothstep(.64,.99,noise(w*float2(3.3,18)+chop+float2(.01,t*.48)));
                float glow=exp(-19*pow(abs(q.x+.12+.145*chop.x),2))*reflection;
                water+=float3(.073,.17,.247)*glow;
                water+=_Foam.rgb*(.82*light+.63*petals+foam*.77);
                return half4(water,1);
            }
            ENDHLSL
        }
    }
}
