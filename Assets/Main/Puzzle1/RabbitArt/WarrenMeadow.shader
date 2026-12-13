Shader "Hackathon/Warren/Meadow"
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
    o.xy=(p.xy+.5)*(_Pattern>2.5?7:5);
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
    float size=(_Pattern>2.5?7:5);
    float2 q=p-.5*size;
    float noise=.065*sin(p.x*7+p.y*5)+.058*sin(p.y*11-p.x*4)+.036*cos(p.x*17+p.y*23)
               +.032*sin(p.y*38-p.x*34)+.024*sin(p.x*62+p.y*47);
    float wear=noise+(grass.g-grass.r)*.43+(stone.r-.52)*.29;
    float verge=min(min(p.x,p.y),min(size-p.x,size-p.y));
    float d=length(q);
    float curve=abs(q.x+.52*sin(q.y*1.6)+.28);
    float bend=abs(q.y-.33*sin(q.x*1.68));
    float path=min(curve-.47,abs(q.y-.83+.22*q.x)-.27);
    float paved=length(q+float2(.35,-.84))-.81;
    if(_Pattern>.5){
     path=min(abs(abs(q.x)-1.21)-.32,abs(q.y-.12)-.39);
     paved=min(abs(q.x+.16*q.y)-.36,abs(q.y+.86)-.23);
    }
    if(_Pattern>1.5){
     path=min(abs(d-1.48)-.32,abs(q.x-.4*q.y)-.3);
     paved=min(abs(d-.931)-.226,abs(q.x+.07)-.37);
    }
    if(_Pattern>2.5){
     path=abs(d-2.55)-.29;
     paved=min(d-.72,abs(d-2.5)-.14);
    }
    float paving=1-smoothstep(-.105,.075,paved+wear);
    float road=1-smoothstep(-.14,.11,path+wear);
    float margin=smoothstep(.03,.38,verge-wear*.61);
    half3 blend=lerp(grass*half3(.94,1.04,1.17),lerp(sand*half3(.93,.88,.84),stone*half3(1,.992,1),paving),margin*max(road,paving)*.86);
    float2 cell=abs(frac(p)-.5);
    float corner=smoothstep(.827,.965,cell.x+cell.y);
    float grid=smoothstep(.471,.495,max(cell.x,cell.y));
    float2 f=abs(q);
    float rim=abs(max(f.x,f.y)-size*.5+.068);
    float boundary=1-smoothstep(.012,.029,rim);
    blend*=1-.14*grid;
    blend+=half3(.76,.52,.163)*(.4*boundary+corner*(_Pattern>2.5?.92:.32));
    if(_Pattern>2.5){
      float a=atan2(q.y,q.x+.00001);
      float scallop=abs(d-2.49-.094*cos(12*a));
      float pin=min(abs(d-.779),abs(d-.709));
      float thread=1-smoothstep(.01,.025,min(scallop,pin));
      blend=lerp(blend,half3(.81,.58,.177),.7*thread);
      blend+=half3(.115,.19,.15)*grid*smoothstep(.244,.5,min(cell.x,cell.y));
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


