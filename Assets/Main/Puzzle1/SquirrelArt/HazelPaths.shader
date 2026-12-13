Shader "Hackathon/Hazel/Trails"
{
 Properties
 {
  _Stone ("Old sandstone", 2D) = "white" {}
  _Soil ("Cart tracks", 2D) = "white" {}
  _Grass ("Meadow", 2D) = "white" {}
  _Pattern ("Grove index", Float) = 0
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
   float _Pattern;
   CBUFFER_END
   struct V {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float2 xy:TEXCOORD1;half3 vertexLight:TEXCOORD2;};
   V Vert(float3 p:POSITION)
   {
    V o;
    o.world=TransformObjectToWorld(p);
    o.pos=TransformWorldToHClip(o.world);
    o.xy=(p.xy+.5)*5;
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
    float2 q=p-2.5;
    float noise=.065*sin(p.x*7+p.y*5)+.058*sin(p.y*11-p.x*4)+.036*cos(p.x*17+p.y*23)
               +.032*sin(p.y*38-p.x*34)+.024*sin(p.x*62+p.y*47);
    float wear=noise+(grass.g-grass.r)*.43+(stone.r-.52)*.29;
    float verge=min(min(p.x,p.y),min(5-p.x,5-p.y));
    float d=length(q);
    float fork=abs(q.x+.52*sin(q.y*1.6)+.28);
    float bank=abs(q.y-.33*sin(q.x*1.68));
    float slab=min(length(q-float2(.28,.92))-.93,min(fork-.47,abs(q.y+.72+.31*q.x)-.27));
    float clear=min(fork-.79,min(bank-.45,abs(q.y+.7+.31*q.x)-.51));
    if(_Pattern>.5){
     slab=min(abs(d-1.6)-.32,abs(q.x-.2*q.y)-.41);
     clear=min(abs(d-1.56)-.63,min(bank-.49,abs(q.x-.2*q.y)-.66));
    }
    if(_Pattern>1.5){
     slab=min(min(d-.69,abs(d-2.07)-.224),min(abs(q.x),abs(q.y))-.36);
     clear=min(d-2.22,min(abs(q.x),abs(q.y))-.55);
    }
    float paving=1-smoothstep(-.105,.075,slab+wear);
    float road=1-smoothstep(-.14,.11,clear+wear);
    float margin=smoothstep(.03,.38,verge-wear*.61);
    half3 blend=lerp(grass*half3(.81,.88,.93),lerp(sand*half3(1,.84,.75),stone*half3(1,.913,.86),paving),margin*max(road,paving));
    if(_Pattern>1.5){
      float a=atan2(q.y,q.x+.00001);
      float rim=abs(d-1.73-.087*cos(8*a));
      float pin=min(abs(d-.762),abs(d-.674));
      float goldLine=1-smoothstep(.011,.026,min(rim,pin));
      blend=lerp(blend,half3(.97,.49,.136),.73*goldLine);
    }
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

