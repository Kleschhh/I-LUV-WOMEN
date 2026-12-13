Shader "Hackathon/Warren/Moonlight"
{
 Properties
 {
  [MainTexture] _BaseMap("Coat",2D)="white" {}
  _Tint("Rim",Color)=(.18,.56,1,1)
  _Berry("Wax bloom",Float)=0
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
  Pass
  {
   Tags {"LightMode"="UniversalForwardOnly"}
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
   CBUFFER_START(UnityPerMaterial)
   float4 _Tint;
   float _Berry;
   CBUFFER_END
   struct V {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float2 xy:TEXCOORD1;float3 norm:TEXCOORD2;};
   V Vert(float3 p:POSITION,float2 uv:TEXCOORD0,float3 n:NORMAL)
   {
    V o;
    o.world=TransformObjectToWorld(p);
    o.pos=TransformWorldToHClip(o.world);
    o.xy=uv;
    o.norm=TransformObjectToWorldNormal(n);
    return o;
   }
   half4 Frag(V i):SV_Target
   {
    float3 N=normalize(i.norm);
    float3 eye=GetWorldSpaceNormalizeViewDir(i.world);
    half3 tex=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.xy).rgb;
    float rim=pow(1-saturate(dot(N,eye)),2.2);
    float3 key=normalize(float3(-.72,.91,.36));
    float nd=.5+.5*dot(key,N);
    float light=.48+.68*nd+.146*smoothstep(.57,.615,nd);
    float highlight=pow(saturate(dot(normalize(key+eye),N)),24);
    float mask=saturate(max(tex.r,max(tex.g,tex.b))*5);
    float3 body=lerp(tex,sqrt(tex)*.79,.65)*light;
    float3 color=body*(.79+.41*_Tint.rgb)+_Tint.rgb*(.106+.052*nd)*mask;
    color+=rim*(.17+.59*nd)*(_Tint.rgb+.124)+highlight*.078;
    if(_Berry>.5){
     float bloom=pow(saturate(dot(eye,N)),2);
     color=tex*float3(2.1,3.8,1.66)*light+float3(.032,.118,.41)*nd*mask;
     color+=float3(.032,.36,.91)*(rim+.12*bloom)+float3(.46,.79,1.1)*highlight;
    }
    return half4(color,1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
