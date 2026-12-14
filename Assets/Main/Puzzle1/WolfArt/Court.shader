Shader "Wolf/Old Court"
{
 Properties {
  _Stone("Flagstone",2D)="white"{}
  _Moss("Lichen",2D)="white"{}
  _Slate("Slabs",2D)="white"{}
  _Center("Court centre",Float)=3
  _Shift("Stone grain",Float)=0
  _Seal("Lunar seal",Float)=0
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_Stone); SAMPLER(sampler_Court_linear_repeat);
 TEXTURE2D(_Moss); TEXTURE2D(_Slate);
 CBUFFER_START(UnityPerMaterial)
 float _Center,_Shift,_Seal;
 CBUFFER_END
 struct V {float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float4 tint:COLOR;};
 V vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0,float4 tint:COLOR){
  V o;o.w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.w);
  o.n=TransformObjectToWorldNormal(n);o.uv=uv;o.tint=tint;return o;
 }
 float hash(float2 p){float3 a=frac(p.xyx*.1031);a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
 float grain(float2 p){
  float2 a=floor(p),u=frac(p);u=u*u*(3-2*u);
  return lerp(lerp(hash(a),hash(a+float2(1,0)),u.x),lerp(hash(a+float2(0,1)),hash(a+1),u.x),u.y);
 }
 float band(float d,float w){float aa=max(.002,fwidth(d)*.62);return 1-smoothstep(w-aa,w+aa,abs(d));}
 half4 frag(V i):SV_Target {
  float2 q=i.w.xz-_Center;
  float2 p=i.w.xz+_Shift;
  float2 cell=abs(i.uv-.5);
  float seam=.5-max(cell.x,cell.y);
  float2 rim=_Center+.5-abs(q);
  float boundary=min(rim.x,rim.y);
  float2 brush=p+float2(.061*grain(p*4),.042*grain(p*6));
  float a=grain(brush*float2(2.4,4.8));
  float b=grain(brush*float2(10,18));
  float c=grain(p*36);
  float3 rock=SAMPLE_TEXTURE2D(_Stone,sampler_Court_linear_repeat,brush*.69).rgb;
  float3 slate=SAMPLE_TEXTURE2D(_Slate,sampler_Court_linear_repeat,p*.38).rgb;
  float3 lichen=SAMPLE_TEXTURE2D(_Moss,sampler_Court_linear_repeat,p*.92).rgb;
  float3 color=i.tint.rgb*(.66+.36*rock+.36*slate+.041*floor(5*a)+.14*b+.065*c);
  float growth=.47*grain(p*1.35)+.31*a+.21*b+.11*c;
  float moss=smoothstep(.71,.845,growth+.21*(1-smoothstep(.0,.16,seam))+.12*(1-smoothstep(.13,1.3,boundary)));
  color=lerp(color,float3(.031,.122,.105)*(.67+lichen+float3(.26,.06,.02)*a),moss*.87);
  color*=.76+.24*smoothstep(.005,.042,seam);
  // Worn brass inlay follows the outer coping. Three small diamonds meet at each corner.
  float2 joinery=abs(rim-.23);
  float corner=joinery.x+joinery.y;
  float stripe=band(boundary-.114,.011)+.56*band(boundary-.164,.005);
  float trim=max(stripe,band(corner-.108,.014)+1-smoothstep(.04,.053,corner));
  float2 along=max(abs(q.x),abs(q.y))==abs(q.x)?float2(rim.x,q.y):float2(rim.y,q.x);
  float pin=abs(along.x-.139)+abs(along.y);
  trim=max(trim,band(pin-.063,.017));
  if(_Seal>.5){
   float radius=length(q);
   float2 rosette=abs(q);
   float2 cornerRay=abs(float2(q.x+q.y,q.y-q.x))*.7071;
   float rays=min(max(rosette.x,rosette.y)*.21+min(rosette.x,rosette.y),
                  max(cornerRay.x,cornerRay.y)*.29+min(cornerRay.x,cornerRay.y));
   float emblem=max(band(radius-1.28,.013),band(radius-1.235,.006));
   emblem=max(emblem,band(rays-.217,.006)+band(radius-.41,.009));
   trim=max(trim,emblem*.79);
  }
  float gold=saturate(trim)*(.55+.4*b)*(1-.84*moss)*saturate(i.n.y);
  color=lerp(color,float3(.55,.32,.094),gold);
  Light moon=GetMainLight(TransformWorldToShadowCoord(i.w+float3(0,.012,0)));
  float3 lighting=float3(.30,.33,.41)+moon.color*saturate(dot(normalize(i.n),moon.direction))*(.29+.38*moon.shadowAttenuation);
  float3 lit=color*lighting+gold*float3(.078,.039,.006);
  return half4(lit,1);
 }
 ENDHLSL
 }
 UsePass "Wolf/Hollow/ShadowCaster"
 }
}
