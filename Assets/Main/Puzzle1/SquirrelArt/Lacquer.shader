Shader "Hackathon/Hazel/Painted wood"
{
 Properties
 {
  _Tint("Lacquer",Color)=(1,1,1,1)
  _Stone ("Old sandstone", 2D) = "white" {}
  _Soil ("Cart tracks", 2D) = "white" {}
  _Grass ("Meadow", 2D) = "white" {}
  _Glow ("Illumination", Float) = 0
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
   float _Glow; half4 _Tint;
   CBUFFER_END
   struct V {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float2 xy:TEXCOORD1;half3 vertexLight:TEXCOORD2;half3 n:TEXCOORD3;};
   V Vert(float3 p:POSITION,float2 uv:TEXCOORD0,float3 n:NORMAL)
   {
    V o;
    o.world=TransformObjectToWorld(p);
    o.pos=TransformWorldToHClip(o.world);
    o.xy=uv;o.n=TransformObjectToWorldNormal(n);
    o.vertexLight=VertexLighting(o.world,half3(0,1,0));
    return o;
   }
   half4 Frag(V i):SV_Target
   {
    float2 p=i.xy;
    float stroke = sin(62*p.x+2*sin(p.y*8)+.73*sin(23*p.y+sin(p.x*19)));
    float grain = smoothstep(.33,.6,stroke)*.062 + smoothstep(.9,1,stroke)*.055;
    float bristle = floor(4*sin(19*p.x+2*sin(p.y*3)+cos(p.x*7)))*.019;
    half3 blend = _Tint.rgb*(.97+grain+bristle+.064*cos(p.y*27+p.x*8));
    InputData data=(InputData)0;
    data.positionWS=i.world;
    data.positionCS=i.pos;
    data.normalWS=normalize(i.n);
    data.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.world);
    data.shadowCoord=TransformWorldToShadowCoord(i.world);
    data.bakedGI=SampleSH(data.normalWS);
    data.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.pos);
    data.shadowMask=half4(1,1,1,1);
    data.vertexLighting=i.vertexLight;
    SurfaceData s=(SurfaceData)0;
    s.albedo=blend; s.occlusion=1; s.smoothness=.16; s.normalTS=half3(0,0,1);
    s.emission=blend*(_Glow+.088*saturate(i.n.y+.36));
    return UniversalFragmentPBR(data,s);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}