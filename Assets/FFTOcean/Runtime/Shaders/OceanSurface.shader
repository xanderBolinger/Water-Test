Shader "FFT Ocean/Ocean Surface"
{
    Properties
    {
        [Header(Water Colour)]
        _DeepColor("Deep Water", Color) = (0.0, 0.05, 0.1, 1)
        _ScatterColor("Scatter", Color) = (0.0, 0.35, 0.4, 1)
        _ScatterStrength("Scatter Strength", Range(0, 4)) = 1
        _AmbientStrength("Ambient Strength", Range(0, 2)) = 0.6

        [Header(Reflection)]
        _ReflectionStrength("Reflection Strength", Range(0, 2)) = 1
        _ReflectionTint("Reflection Tint", Color) = (1, 1, 1, 1)
        _FresnelPower("Fresnel Power", Range(1, 8)) = 5
        _Roughness("Roughness", Range(0, 1)) = 0.05
        _DetailNormalStrength("Detail Normal Strength", Range(0, 2)) = 1
        _MicroNormalStrength("Micro Normal Strength", Range(0, 2)) = 1

        [Header(Sun Glint)]
        _SpecularColor("Glint Colour", Color) = (1.0, 0.95, 0.85, 1)
        _Shininess("Glint Sharpness", Range(20, 4000)) = 900
        _SpecularIntensity("Glint Intensity", Range(0, 20)) = 6
        _SunGlow("Sun Glow", Range(0, 2)) = 0.35

        [Header(Foam)]
        _FoamColor("Foam Colour", Color) = (1, 1, 1, 1)
        _FoamCutoff("Foam Cutoff", Range(0, 0.6)) = 0.3
        _FoamNoiseScale("Foam Bubble Scale", Range(0.01, 1)) = 0.36
        _FoamSoftness("Foam Edge Softness", Range(0.01, 0.5)) = 0.18
        _FoamResidue("Foam Residue", Range(0, 1)) = 0.45
        _ContactFoamDistance("Contact Foam Width", Range(0, 10)) = 3
        _ContactFoamStrength("Contact Foam Strength", Range(0, 1)) = 1

        [Header(Simulation)]
        _DisplacementScale("Displacement Scale", Float) = 20
        _Choppiness("Choppiness", Range(0, 2)) = 0.8
        _DetailTiling("Detail Tiling", Float) = 7
        _DetailEnabled("Detail Enabled", Float) = 1
        _MicroTiling("Micro Tiling", Float) = 42
        _MicroEnabled("Micro Enabled", Float) = 1

        [HideInInspector] _HeightTex("Height", 2D) = "black" {}
        [HideInInspector] _DxTex("Displacement X", 2D) = "black" {}
        [HideInInspector] _DzTex("Displacement Z", 2D) = "black" {}
        [HideInInspector] _SlopeTex("Slope", 2D) = "black" {}
        [HideInInspector] _DetailHeightTex("Detail Height", 2D) = "black" {}
        [HideInInspector] _DetailDxTex("Detail Displacement X", 2D) = "black" {}
        [HideInInspector] _DetailDzTex("Detail Displacement Z", 2D) = "black" {}
        [HideInInspector] _DetailSlopeTex("Detail Slope", 2D) = "black" {}
        [HideInInspector] _MicroSlopeTex("Micro Slope", 2D) = "black" {}
        [HideInInspector] _FoamTex("Foam", 2D) = "black" {}
        [HideInInspector] _InteractionTex("Interaction Foam", 2D) = "black" {}
        [HideInInspector] _OceanOrigin("Ocean Origin", Vector) = (0, 0, 0, 0)
        [HideInInspector] _PatchSize("Patch Size", Float) = 400
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE2D(_HeightTex);
            SAMPLER(sampler_HeightTex);
            TEXTURE2D(_DxTex);
            TEXTURE2D(_DzTex);
            TEXTURE2D(_SlopeTex);
            SAMPLER(sampler_SlopeTex);
            TEXTURE2D(_DetailHeightTex);
            TEXTURE2D(_DetailDxTex);
            TEXTURE2D(_DetailDzTex);
            TEXTURE2D(_DetailSlopeTex);
            SAMPLER(sampler_DetailSlopeTex);
            TEXTURE2D(_MicroSlopeTex);
            SAMPLER(sampler_MicroSlopeTex);
            TEXTURE2D(_FoamTex);
            SAMPLER(sampler_FoamTex);
            TEXTURE2D(_InteractionTex);
            SAMPLER(sampler_InteractionTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _DeepColor;
                float4 _ScatterColor;
                float4 _ReflectionTint;
                float4 _SpecularColor;
                float4 _FoamColor;
                float _ScatterStrength;
                float _AmbientStrength;
                float _ReflectionStrength;
                float _FresnelPower;
                float _Roughness;
                float _DetailNormalStrength;
                float _MicroNormalStrength;
                float _MicroTiling;
                float _MicroEnabled;
                float _Shininess;
                float _SpecularIntensity;
                float _SunGlow;
                float _FoamCutoff;
                float4 _OceanOrigin;
                float _PatchSize;
                float _FoamNoiseScale;
                float _FoamSoftness;
                float _FoamResidue;
                float _ContactFoamDistance;
                float _ContactFoamStrength;
                float _DisplacementScale;
                float _Choppiness;
                float _DetailTiling;
                float _DetailEnabled;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float2 weight : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
                float4 screenPos : TEXCOORD2;
                float2 waveHeightAndFog : TEXCOORD3;
            };

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 345.45));
                p += dot(p, p + 34.345);
                return frac(p.x * p.y);
            }

            float ValueNoise(float2 p)
            {
                float2 cell = floor(p);
                float2 local = frac(p);
                local = local * local * (3.0 - 2.0 * local);

                float a = Hash21(cell);
                float b = Hash21(cell + float2(1, 0));
                float c = Hash21(cell + float2(0, 1));
                float d = Hash21(cell + float2(1, 1));

                return lerp(lerp(a, b, local.x), lerp(c, d, local.x), local.y);
            }

            float FoamDissolve(float strength, float bubbles, float softness)
            {
                float cut = lerp(1.0 + softness, -softness, saturate(strength));
                return smoothstep(cut - softness, cut + softness, bubbles);
            }

            float3 SampleDisplacement(TEXTURE2D_PARAM(heightTex, heightSampler), TEXTURE2D(dxTex), TEXTURE2D(dzTex), float2 uv, float lod)
            {
                float height = SAMPLE_TEXTURE2D_LOD(heightTex, heightSampler, uv, lod).r;
                float dx = SAMPLE_TEXTURE2D_LOD(dxTex, heightSampler, uv, lod).r;
                float dz = SAMPLE_TEXTURE2D_LOD(dzTex, heightSampler, uv, lod).r;
                return float3(dx * _Choppiness, height, dz * _Choppiness);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;

                float weight = input.weight.x;
                float3 displacement = SampleDisplacement(TEXTURE2D_ARGS(_HeightTex, sampler_HeightTex), _DxTex, _DzTex, input.uv, 0);
                displacement += SampleDisplacement(TEXTURE2D_ARGS(_DetailHeightTex, sampler_HeightTex), _DetailDxTex, _DetailDzTex, input.uv * _DetailTiling, 0) * _DetailEnabled;
                displacement *= _DisplacementScale * weight;

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz + displacement);

                output.positionWS = positionWS;
                output.positionHCS = TransformWorldToHClip(positionWS);
                output.screenPos = ComputeScreenPos(output.positionHCS);
                output.uv = input.uv;
                output.waveHeightAndFog = float2(displacement.y, ComputeFogFactor(output.positionHCS.z));
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 slope = SAMPLE_TEXTURE2D(_SlopeTex, sampler_SlopeTex, input.uv).xy;
                slope += SAMPLE_TEXTURE2D(_DetailSlopeTex, sampler_DetailSlopeTex, input.uv * _DetailTiling).xy * (_DetailNormalStrength * _DetailEnabled);
                slope += SAMPLE_TEXTURE2D(_MicroSlopeTex, sampler_MicroSlopeTex, input.uv * _MicroTiling).xy * (_MicroNormalStrength * _MicroEnabled);

                float3 normalOS = normalize(float3(-slope.x, 1.0, -slope.y));
                float3 normalWS = normalize(TransformObjectToWorldNormal(normalOS));

                Light mainLight = GetMainLight();
                float3 viewDir = normalize(_WorldSpaceCameraPos - input.positionWS);
                float3 lightDir = mainLight.direction;
                float3 halfDir = normalize(lightDir + viewDir);

                float nDotV = saturate(dot(normalWS, viewDir));
                float nDotL = saturate(dot(normalWS, lightDir));
                float nDotH = saturate(dot(normalWS, halfDir));

                float fresnel = 0.02 + 0.98 * pow(1.0 - nDotV, _FresnelPower);

                float3 reflectDir = reflect(-viewDir, normalWS);
                reflectDir.y = max(reflectDir.y, 0.03);
                reflectDir = normalize(reflectDir);
                float3 reflection = GlossyEnvironmentReflection(reflectDir, _Roughness, 1.0) * _ReflectionTint.rgb * _ReflectionStrength;

                float3 ambient = SampleSH(normalWS) * _AmbientStrength;
                float3 body = _DeepColor.rgb * (ambient + mainLight.color * (0.2 + 0.3 * nDotL));

                float crest = saturate(input.waveHeightAndFog.x / max(_DisplacementScale * 0.08, 0.001) + 0.5);
                float backLight = pow(saturate(dot(viewDir, -lightDir) * 0.5 + 0.5), 4.0);
                float3 scatter = _ScatterColor.rgb * mainLight.color * _ScatterStrength * (0.15 + backLight * crest * crest) * (1.0 - nDotV * 0.5);

                float3 water = lerp(body + scatter, reflection, fresnel);

                float sharp = pow(nDotH, _Shininess);
                float broad = pow(nDotH, _Shininess * 0.04) * _SunGlow * 0.05;
                float3 specular = (sharp + broad) * _SpecularIntensity * _SpecularColor.rgb * mainLight.color * nDotL;

                float2 noiseCoord = input.positionWS.xz * _FoamNoiseScale;
                float footprint = max(fwidth(noiseCoord.x), fwidth(noiseCoord.y));
                float weight1 = 0.55 * saturate(1.0 - footprint * 1.5);
                float weight2 = 0.30 * saturate(1.0 - footprint * 4.65);
                float weight3 = 0.15 * saturate(1.0 - footprint * 13.05);
                float weightSum = weight1 + weight2 + weight3;

                float bubbles = 0.5;
                if (weightSum > 1e-4)
                {
                    bubbles = (ValueNoise(noiseCoord) * weight1
                             + ValueNoise(noiseCoord * 3.1 + 17.3) * weight2
                             + ValueNoise(noiseCoord * 8.7 + 5.1) * weight3) / weightSum;
                }

                float foamRaw = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, input.uv).r;
                float2 interactionUV = (input.positionWS.xz - _OceanOrigin.xz) / max(_PatchSize, 1e-3) + 0.5;
                float2 edgeDistance = min(interactionUV, 1.0 - interactionUV);
                float interactionMask = saturate(min(edgeDistance.x, edgeDistance.y) * 20.0);
                float interaction = SAMPLE_TEXTURE2D(_InteractionTex, sampler_InteractionTex, saturate(interactionUV)).r * interactionMask;
                foamRaw = max(foamRaw, interaction * (0.6 + 0.8 * bubbles));
                float foamStrength = smoothstep(_FoamCutoff, _FoamCutoff + 0.35, foamRaw);
                float waveFoam = max(FoamDissolve(foamStrength, bubbles, _FoamSoftness), foamStrength * _FoamResidue);

                float2 screenUV = input.screenPos.xy / max(input.screenPos.w, 1e-5);
                float sceneDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
                float depthDelta = sceneDepth - input.screenPos.w;

                float contact = (1.0 - saturate(depthDelta / max(_ContactFoamDistance, 1e-3))) * _ContactFoamStrength;
                float contactCore = 1.0 - saturate(depthDelta / max(_ContactFoamDistance * 0.2, 1e-3));
                float contactFoam = max(FoamDissolve(contact, bubbles, _FoamSoftness), contactCore * _ContactFoamStrength);

                float2 laceCoord = noiseCoord * 5.3 + 3.7;
                float laceFootprint = max(fwidth(laceCoord.x), fwidth(laceCoord.y));
                float laceWeight = saturate(1.0 - laceFootprint * 1.5);
                float2 rotatedLace = float2(laceCoord.x * 0.8 - laceCoord.y * 0.6, laceCoord.x * 0.6 + laceCoord.y * 0.8);
                float lace = ValueNoise(laceCoord) * 0.5 + ValueNoise(rotatedLace * 2.3 + 11.1) * 0.5;
                lace = lerp(0.65, smoothstep(0.15, 0.85, lace), laceWeight);

                float foamMask = saturate(max(waveFoam, contactFoam)) * lerp(0.55, 1.0, lace);
                float3 skyLight = max(SampleSH(float3(0, 1, 0)), 0.05);
                float3 sunLight = lerp(Luminance(mainLight.color).xxx, mainLight.color, 0.35);
                float3 foamLit = _FoamColor.rgb * (sunLight * (0.3 + 0.4 * nDotL) + skyLight * 0.9);

                float3 color = lerp(water + specular, foamLit, foamMask);
                color = MixFog(color, input.waveHeightAndFog.y);

                return half4(color, 1);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
