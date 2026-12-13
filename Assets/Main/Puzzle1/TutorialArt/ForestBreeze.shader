Shader "Hackathon/Tutorial/Forest breeze"
{
    Properties
    {
        [MainTexture] _BaseMap("Leaves", 2D) = "white" {}
        _Cutoff("Cutout", Range(0,1)) = .39
        _Height("Crown height range", Vector) = (0,1,0,0)
        _Sun("Pool of light", Float) = 1
        _Autumn("Autumn amber", Range(0,1)) = 0
        _Bend("Sway in metres, inverse height, free movement, hanging", Vector) = (.025,3,0,1)
        [Toggle(_GROVE)] _Grove("Painted moonlight",Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _Height, _Bend;
            float _Cutoff, _Sun, _Grove, _Autumn;
        CBUFFER_END
        struct Attributes {
            float3 positionOS:POSITION;
            float3 normalOS:NORMAL;
            float2 uv:TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };
        struct V {
            float4 pos:SV_POSITION;
            float2 uv:TEXCOORD0;
            float3 world:TEXCOORD1;
            half3 normal:TEXCOORD2;
            half3 vertexLight:TEXCOORD3;
            half light:TEXCOORD4;
        };
        // One travelling wave per meadow, with smaller, faster ripples at the tips.
        // Plant bases stay fixed. Tree crowns have a small free travel above the trunk.
        float3 Sway(float3 p)
        {
            float height=(p.y-GetObjectToWorldMatrix()._m13)*_Bend.w;
            float weight=lerp(_Bend.z,1,saturate(height*_Bend.y));
            float phase=dot(p.xz,float2(-1.43,.57))+p.y*.81;
            float t=_Time.y;
            float breeze=sin(phase+t*1.41);
            float flutter=sin(phase*3.13+p.z*1.37+t*2.83);
            float offset=weight*_Bend.x;
            p.xz+=float2(.75*breeze+.25*flutter,.32*breeze-.28*flutter)*offset;
            p.y-=.11*offset*breeze*breeze;
            return p;
        }
        V Vert(Attributes input)
        {
            UNITY_SETUP_INSTANCE_ID(input);
            V o=(V)0;
            o.world=Sway(TransformObjectToWorld(input.positionOS));
            o.pos=TransformWorldToHClip(o.world);
            o.uv=input.uv;
            o.normal=TransformObjectToWorldNormal(input.normalOS);
            o.light=saturate(dot(o.normal,float3(.43,.88,-.2))*.5+.5);
            #if defined(_ADDITIONAL_LIGHTS_VERTEX)
                o.vertexLight=VertexLighting(o.world,o.normal);
            #endif
            return o;
        }
        half4 Leaves(V i)
        {
            half4 c=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);
            clip(c.a-_Cutoff);
            return c;
        }
        half4 Depth(V i):SV_Target { Leaves(i); return 0; }
        ENDHLSL
        Pass
        {
            Name "Foliage"
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma editor_sync_compilation
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma shader_feature_local_fragment _GROVE
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            half4 Frag(V i):SV_Target
            {
                half4 c=Leaves(i);
                #if defined(_GROVE)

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
                // Keep the cool shade under the lit copper and amber crowns.
                if (_Autumn > 0) {
                    half value = dot(c.rgb,half3(.24,.65,.11));
                    half glow = saturate(sun*.78 + .19*rise + mottling*.42);
                    half3 hue = lerp(half3(.095,.028,.05),lerp(half3(1.37,.21,.038),half3(1.8,.87,.15),saturate(.38+2*mottling+value*.64)),glow*glow);
                    leaf = lerp(leaf,hue*(.14+value)*_Sun+half3(.006,.009,.021),_Autumn);
                }
                return half4(leaf,1);
                #else
                InputData d=(InputData)0;
                d.positionWS=i.world;
                d.positionCS=i.pos;
                d.normalWS=NormalizeNormalPerPixel(i.normal);
                d.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.world);
                d.shadowCoord=TransformWorldToShadowCoord(i.world);
                d.bakedGI=SampleSH(d.normalWS);
                d.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.pos);
                d.shadowMask=half4(1,1,1,1);
                d.vertexLighting=i.vertexLight;
                SurfaceData s=(SurfaceData)0;
                s.albedo=c.rgb;s.occlusion=1;s.smoothness=.08;s.alpha=1;s.normalTS=half3(0,0,1);
                return UniversalFragmentPBR(d,s);
                #endif
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags {"LightMode"="ShadowCaster"}
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex Cast
            #pragma fragment Depth
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 _LightDirection, _LightPosition;
            V Cast(Attributes a)
            {
                V o=Vert(a);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    float3 l=normalize(_LightPosition-o.world);
                #else
                    float3 l=_LightDirection;
                #endif
                o.pos=ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.world,o.normal,l)));
                return o;
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags {"LightMode"="DepthOnly"}
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Depth
            #pragma multi_compile_instancing
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags {"LightMode"="DepthNormalsOnly"}
            ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Normals
            #pragma multi_compile_instancing
            half4 Normals(V i):SV_Target { Leaves(i);return half4(NormalizeNormalPerPixel(i.normal),0); }
            ENDHLSL
        }
    }
}
