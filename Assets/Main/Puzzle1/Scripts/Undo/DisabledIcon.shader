Shader "Puzzle1/Disabled Icon"
{
    Properties { [PerRendererData] _MainTex ("Sprite", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            struct V { float4 position : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            V vert(appdata_full v)
            {
                V o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.color = v.color;
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv) * i.color;
                half gray = dot(c.rgb, half3(.2126,.7152,.0722)) * .7 + .035;
                return half4(gray,gray,gray,c.a*.92);
            }
            ENDHLSL
        }
    }
}
