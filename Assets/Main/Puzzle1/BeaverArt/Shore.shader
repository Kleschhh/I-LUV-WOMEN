Shader "Hackathon/Beaver/Shore"
{
 Properties{
 _Color("Glints",Color)=(.16,.43,.48,1)
 _Profile("0 ripple 1 post 2 timber 3 mirror 4 reeds",Float)=1
 }
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-35"}
 Pass{
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _Color;float _Profile;
 CBUFFER_END
 struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 w:TEXCOORD1;};
 V Vert(float3 p:POSITION,float2 uv:TEXCOORD0){
 V o;o.w=TransformObjectToWorld(p);o.uv=uv;o.pos=TransformWorldToHClip(o.w);return o;}
 float Stroke(float dist,float width){
 float aa=max(.009,fwidth(dist)*.7);
 return 1-smoothstep(width,width+aa,abs(dist));}
 half4 Frag(V i):SV_Target{
 float2 p=i.uv*2-1;
 float2 w=i.w.xz;
 float t=_Time.y;
 float s=sin(14*w.x+6*w.y-.92*t)+.47*sin(w.y*27-w.x*9+.73*t);
 float h=sin(w.y*16+w.x*18+t*.72)+.32*sin(w.x*37-t*1.3);
 if(_Profile==3){
 float fade=saturate(1-length(p));
 float band=smoothstep(.35,.8,sin(55*p.y+s+.67*t));
 return half4(_Color.rgb,.51*fade*fade*(.41+band));}
 float d=length(p);
 if(_Profile==0){
 float opacity=smoothstep(-.579,-.541,i.w.y);
 return half4(_Color.rgb,(Stroke(d-.84-.018*s,.024)+.62*Stroke(d-.58-.026*h,.014))*opacity*.72);}
 if(_Profile==2)d=length(float2(max(0,abs(p.x)-.51)*2.65,p.y));
 float r=d+.042*s+.022*h;
 float shade=.73*(1-smoothstep(.23,.59,r));
 float broken=smoothstep(-.61,.3,h);
 float inner=Stroke(r-.442,.023)*(.32+.45*broken);
 float wave=frac(t*.27+sin(w.x*2.7+w.y)*.112);
 float arc=Stroke(r-.64-wave*.22,.013)*broken*sin(3.14159*wave);
 float foam=(inner+.38*arc)*(_Profile==4?.71:1);
 return half4(lerp(float3(.003,.018,.033),_Color.rgb,saturate(foam*1.21)),saturate(shade+foam));
 }
 ENDHLSL
 }
 }
}
