Shader "Hackathon/Tutorial/Worn edges"
{
 Properties
 {
  _Stone ("Old sandstone", 2D) = "white" {}
  _Soil ("Cart tracks", 2D) = "white" {}
  _Grass ("Meadow", 2D) = "white" {}
  _Shrine ("Sanctuary", Float) = 0
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+4"}
  Pass
  {
   Name "Trail"
   Tags {"LightMode"="UniversalForwardOnly"}
   Cull Off
   HLSLPROGRAM
   #pragma editor_sync_compilation
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
   #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
   #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   TEXTURE2D(_Stone); SAMPLER(sampler_Stone);
   TEXTURE2D(_Grass); SAMPLER(sampler_Grass);
   TEXTURE2D(_Soil); SAMPLER(sampler_Soil);
   CBUFFER_START(UnityPerMaterial)
   float _Shrine;
   CBUFFER_END
   struct V {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float2 xy:TEXCOORD1;half3 vertexLight:TEXCOORD2;};
   V Vert(float3 p:POSITION)
   {
    V o;
    o.world=TransformObjectToWorld(p);
    o.pos=TransformWorldToHClip(o.world);
    o.xy=(p.xy+.5)*4;
    o.vertexLight=VertexLighting(o.world,half3(0,1,0));
    return o;
   }
   half4 Frag(V i):SV_Target
   {
    float2 p=i.xy;
    half3 grass=SAMPLE_TEXTURE2D(_Grass,sampler_LinearRepeat,p*.92).rgb;
    half3 stone=SAMPLE_TEXTURE2D(_Stone,sampler_LinearRepeat,p*.89).rgb;
    half3 sand=SAMPLE_TEXTURE2D(_Soil,sampler_LinearRepeat,p*.73).rgb;
    // Chipped margins between the broad stone landing, ruts and patches of moss.
    float2 q=p-2;
    float noise=.065*sin(p.x*7+p.y*5)+.058*sin(p.y*11-p.x*4)+.036*cos(p.x*17+p.y*23)
               +.032*sin(p.y*38-p.x*34)+.024*sin(p.x*62+p.y*47);
    float wear=noise+(grass.g-grass.r)*.43+(stone.r-.52)*.29;
    float verge=min(min(p.x,p.y),min(4-p.x,4-p.y));
    float path=abs(q.x+.52*sin(q.y*1.52)+.1);
    float outside=abs(q.y-.29*q.x-.53);
    float width=min(path-.88,outside-.38);
    float plaza=length(q*float2(.85,1.01))-.93;
    float landing=length(p-float2(.77,3.2))-.88;
    float dirt=min(abs(q.y+1.31-.23*sin(q.x*1.43))-.43,width-.12);
    float slab=lerp(min(landing,width+.18+.32*q.x),min(plaza,path-.37),_Shrine);
    float clear=lerp(dirt,min(plaza-.51,min(abs(q.x+.39)-.33,abs(q.y-.38)-.32)),_Shrine);
    float paving=1-smoothstep(-.105,.075,slab+wear);
    float road=1-smoothstep(-.14,.11,clear+wear);
    float margin=smoothstep(.03,.38,verge-wear*.61);
    half3 blend=lerp(grass*half3(.81,.88,.93),lerp(sand*.95,stone,paving),margin*max(road,paving));
    InputData data=(InputData)0;
    data.positionWS=i.world;
    data.positionCS=i.pos;
    data.normalWS=half3(0,1,0);
    data.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.world);
    data.shadowCoord=TransformWorldToShadowCoord(i.world);
    data.bakedGI=SampleSH(data.normalWS);
    data.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.pos);
    data.shadowMask=half4(1,1,1,1);
    data.vertexLighting=i.vertexLight;
    SurfaceData s=(SurfaceData)0;
    half falloff=smoothstep(.02,.52,verge-wear*.56);
    s.albedo=blend*lerp(half3(.45,.65,.77),half3(1,1,1),falloff); s.occlusion=1; s.smoothness=.09; s.alpha=1; s.normalTS=half3(0,0,1);
    return UniversalFragmentPBR(data,s);
   }
   ENDHLSL
  }
 }
}
