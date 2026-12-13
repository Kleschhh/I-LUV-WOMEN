Shader "Hackathon/Moonlit Grove"
{
    Properties
    {
        [MainTexture] _BaseMap("Foliage atlas", 2D) = "white" {}
        _Cutoff("Leaf cutout",Range(0,1)) = .39
        _Height("Crown height range",Vector) = (0,1,0,0)
        _Sun("Pool of light",Float) = 1
        _Cull("Cull",Float) = 0
        _BaseColor("Tint",Color)=(1,1,1,1)
        _AlphaClip("Cutout",Float)=1
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _Height;
                float _Cutoff, _Sun;
            CBUFFER_END
            struct V {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float3 world:TEXCOORD1; half light:TEXCOORD2;};
            V Vert(float3 p:POSITION,float2 uv:TEXCOORD0,float3 n:NORMAL)
            {
                V o;
                o.world=TransformObjectToWorld(p);
                o.pos=TransformWorldToHClip(o.world);
                o.uv=uv;
                float3 normal=TransformObjectToWorldNormal(n);
                o.light=saturate(dot(normal,float3(.43,.88,-.2))*.5+.5);
                return o;
            }
            half4 Frag(V i):SV_Target
            {
                half4 c=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);
                clip(c.a-_Cutoff);
                float3 p=i.world;
                float rise=smoothstep(_Height.x,_Height.y,p.y);
                // Break up the pools of moonlight across groups of branches.
                float mottling=sin(p.x*5+p.z*2+p.y*4)*cos(p.z*6-p.x*2)*.14
                              +sin(p.x*11-p.z*7+p.y)*.055;
                half sun=saturate(.015+rise*.765+mottling+.72*(i.light-.71));
                if (_Sun>.6 && _Sun<.8) sun=saturate(sun+.17);
                half3 tint=lerp(half3(.013,.113,.2),half3(.484,.87,.522)*_Sun,sun*sun*(.84+.16*rise));
                half3 leaf=c.rgb*tint*lerp(.46,1.28,smoothstep(.12,.75,c.g))+half3(.0003,.007,.010);
                if(_Sun>1.5){
                    half pollen=smoothstep(.05,.4,c.r-c.g*.56);
                    leaf=lerp(leaf,c.rgb*half3(.93,.89,.24)*(.077+rise*.4+i.light*.38+mottling*.94),pollen);
                }
                else
                {
                    half value=dot(leaf,half3(.26,.64,.1));
                    leaf=lerp(leaf,value.xxx,.278)+half3(.001,.008,.012);
                }
                return half4(leaf,1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
