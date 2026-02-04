Shader "Hidden/DarkVolumeFullscreen"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "DarkVolumeFullscreen"
            ZWrite Off
            ZTest Always
            Cull Off
            Blend Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            // Source color texture (we'll blit from camera color into this pass)
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float4x4 _VolumeWorldToLocal;  // set from C#
            float _Strength;               // 0..1
            float _Start;                  // local Z start
            float _End;                    // local Z end

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert (Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }

            // float4 Frag (Varyings i) : SV_Target
            // {
            //     float2 uv = i.uv;

            //     Scene color
            //     float4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);

            //     Depth (0..1); if no depth (skybox), do nothing
            //     float rawDepth = SampleSceneDepth(uv);
            //     if (rawDepth >= 0.999999) return col;

            //     Reconstruct world position from depth
            //     float3 worldPos = ComputeWorldSpacePosition(uv, rawDepth, UNITY_MATRIX_I_VP);

            //     Convert to volume local space
            //     float3 lp = mul(_VolumeWorldToLocal, float4(worldPos, 1)).xyz;

            //     Assume the volume object is a UNIT CUBE centered at origin (-0.5..0.5)
            //     We'll check if the pixel is inside that box.
            //     float3 a = abs(lp);
            //     bool inside = (a.x <= 0.5) && (a.y <= 0.5) && (a.z <= 0.5);

            //     if (!inside) return col;

            //     Fade based on local Z inside the volume (fixed, not camera-based)
            //     t=0 => no darkening, t=1 => full darkening
            //     float denom = max(1e-5, (_End - _Start));
            //     float t = saturate((lp.z - _Start) / denom);

            //     Darken factor: 1 at start, (1-Strength) at end
            //     float darkFactor = lerp(1.0, 1.0 - _Strength, t);

            //     col.rgb *= darkFactor;
            //     return col;
            // }

            float4 Frag (Varyings i) : SV_Target
{
    return float4(0,0,0,1); // force black
}
            ENDHLSL
        }
    }
}