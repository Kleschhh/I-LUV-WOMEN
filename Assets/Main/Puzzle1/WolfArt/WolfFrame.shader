Shader "Wolf/Forest frame" {
Properties { [PerRendererData] _MainTex("Artwork",2D)="white"{} }
SubShader {
 Tags { "Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True" "RenderPipeline"="UniversalPipeline" }
 Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half4 tint:COLOR;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0,half4 color:COLOR){
 V o;o.pos=TransformObjectToHClip(p);o.uv=uv;o.tint=color;return o;}
 half4 frag(V i):SV_Target{
 float2 dim=1/max(fwidth(i.uv),.00001);
 float2 p=(i.uv-.5)*dim;
 float r=min(23,dim.y*.43);
 float2 d=abs(p)-.5*dim+r+2;
 float edge=length(max(d,0))+min(max(d.x,d.y),0)-r;
 float brass=1-smoothstep(.35,1.35,abs(edge));
 float stroke=1-smoothstep(.05,.95,abs(edge+4.4));
 float light=.54+.34*cos(10*i.uv.x-2*i.uv.y)+.11*sin(p.x*.13+p.y*.23);
 half3 gold=lerp(half3(.34,.143,.025),half3(1,.79,.34),light);
 half3 green=lerp(half3(.002,.012,.018),half3(.008,.04,.038),saturate(1-length(i.uv-.5)*1.62));
 return half4(lerp(green,gold,brass+.52*stroke),.96*(1-smoothstep(.1,1.25,edge)))*i.tint;
 }
 ENDHLSL
 }
}
}

