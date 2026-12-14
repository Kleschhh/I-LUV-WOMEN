Shader "Puzzle1/Tape Rewind"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off ZWrite Off ZTest Always
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            float4 _Controls;
            float _Progress;

            float Hash(float2 p)
            {
                float3 v = frac(p.xyx * float3(.1031,.11369,.13787));
                v += dot(v, v.yzx + 19.19);
                return frac((v.x + v.y) * v.z);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                float t = _Progress;
                float gain = saturate(min(t,1-t)*7);
                float frame = floor(t*30);
                float band = abs(frac(uv.y*2.4 + t*3.1)-.5);
                float roll = 1 - smoothstep(.01,.115,band);
                float tear = Hash(float2(floor(uv.y*35), frame));
                float row = Hash(float2(floor(uv.y*360), frame));
                float jitter = Hash(float2(frame, 7))-.5;
                float distortion = gain * _Controls.y;
                uv.y += jitter * distortion * .008;
                uv.x += distortion * (jitter*.009 + (row-.5)*(.003+.02*roll)
                    + step(.84,tear)*(tear-.92)*.55 + .024*roll);
                float2 shift = float2(gain * _Controls.w * (.004 + roll*.005), 0);
                half4 c = SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv);
                c.r = SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv+shift).r;
                c.b = SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv-shift).b;
                float grain = Hash(floor(uv * float2(670,480)) + frame*43) - .5;
                float stripe = sin(uv.y*1450 + 2*frame);
                c.rgb *= 1 + gain * _Controls.x * (.14*stripe-.28*roll);
                c.rgb += gain * (_Controls.z * grain * (.088 + .26*roll)
                    + _Controls.x * (.062*roll + step(.971,row)*.084));
                return max(c,0);
            }
            ENDHLSL
        }
    }
}
