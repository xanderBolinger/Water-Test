Shader "Stylized Water Free/Water"
{
    Properties
    {
        _ShallowColor("Shallow In-scattering", Color) = (0.035,0.72,0.81,1)
        _DeepColor("Deep Water", Color) = (0.006,0.23,0.45,1)
        _Absorption("RGB Absorption per Metre", Vector) = (1.7,0.38,0.28,0)
        _DepthDistance("Color Transition Depth (m)", Range(0.5,15)) = 5
        _Clarity("Absorption Multiplier", Range(0.1,3)) = 1
        [Normal] _NormalA("Normal Layer A", 2D) = "bump" {}
        [Normal] _NormalB("Normal Layer B", 2D) = "bump" {}
        _NormalScale("Normal World Tiling A/B", Vector) = (0.16,0.31,0,0)
        _NormalSpeedA("Normal Scroll A", Vector) = (0.012,0.008,0,0)
        _NormalSpeedB("Normal Scroll B", Vector) = (-0.007,0.014,0,0)
        _NormalStrength("Normal Strength", Range(0,2)) = 0.3
        _NormalFadeStart("Distant Detail Fade Start (m)", Float) = 30
        _NormalFadeEnd("Distant Detail Fade End (m)", Float) = 120
        _WaveAmplitude("Wave Height (m)", Range(0,0.3)) = 0.045
        _WaveLength("Wave Length (m)", Range(0.5,15)) = 6
        _WaveSpeed("Wave Phase Speed", Range(0,3)) = 0.7
        _WaveDirection("Wave Direction XZ", Vector) = (0.8,0.6,0,0)
        _Roughness("Surface Roughness", Range(0.08,0.7)) = 0.22
        _SunStrength("Sun Highlight Strength", Range(0,2)) = 0.28
        _FoamWidth("Foam Depth Width (m)", Range(0.02,1)) = 0.3
        _FoamStrength("Foam Strength", Range(0,1)) = 0.85
        _FoamScale("Foam Detail Scale", Range(0.5,8)) = 2.2
        _FoamSpeed("Foam Movement", Range(0,1)) = 0.16
        _FoamVariation("Foam Width Variation", Range(0,0.6)) = 0.25
        _RefractionStrength("Refraction Screen Offset", Range(0,0.03)) = 0.009
        _ReflectionStrength("Sky Reflection Strength", Range(0,1)) = 0.75
        [ToggleUI] _UseDepth("Use Camera Depth When Available", Float) = 1
        [ToggleUI] _UseOpaque("Use Camera Color When Available", Float) = 1
        _FallbackDepth("Fallback Depth (m)", Range(0.1,20)) = 3
        [Enum(Off,0,Depth,1,Normals,2,Transmission,3,Foam,4,Refraction,5)] _DebugView("Diagnostic View", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Name "WaterForward"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "HLSL/WaterCommon.hlsl"
            TEXTURE2D(_NormalA); SAMPLER(sampler_NormalA);
            TEXTURE2D(_NormalB); SAMPLER(sampler_NormalB);
            float4 _SWF_CameraTextures;
            CBUFFER_START(UnityPerMaterial)
                float4 _ShallowColor, _DeepColor, _Absorption;
                float4 _NormalScale, _NormalSpeedA, _NormalSpeedB, _WaveDirection;
                float _DepthDistance,_Clarity,_NormalStrength,_WaveAmplitude,_WaveLength,_WaveSpeed;
                float _Roughness,_SunStrength,_ReflectionStrength,_UseDepth,_UseOpaque,_FallbackDepth,_DebugView;
                float _FoamWidth,_FoamStrength,_FoamScale,_FoamSpeed;
                float _RefractionStrength;
                float _NormalFadeStart,_NormalFadeEnd,_FoamVariation;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; };
            struct Varyings { float4 positionCS:SV_POSITION; float3 positionWS:TEXCOORD0; float2 slope:TEXCOORD1; float fog:TEXCOORD2; };
            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS=TransformObjectToWorld(input.positionOS.xyz);
                float height;
                SWFWave(o.positionWS.xz,_WaveAmplitude,_WaveLength,_WaveSpeed,_WaveDirection.xy,height,o.slope);
                o.positionWS.y+=height;
                o.positionCS=TransformWorldToHClip(o.positionWS);
                o.fog=ComputeFogFactor(o.positionCS.z);
                return o;
            }
            float3 BottomPosition(float2 uv)
            {
                float raw=SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                    raw=lerp(UNITY_NEAR_CLIP_VALUE,1,raw);
                #endif
                return ComputeWorldSpacePosition(uv,raw,UNITY_MATRIX_I_VP);
            }
            half4 Frag(Varyings i):SV_Target
            {
                float2 screenUV=GetNormalizedScreenSpaceUV(i.positionCS);
                float2 uvA=i.positionWS.xz*_NormalScale.x+_Time.y*_NormalSpeedA.xy;
                float2 rotated=float2(i.positionWS.x*.8-i.positionWS.z*.6,i.positionWS.x*.6+i.positionWS.z*.8);
                float2 uvB=rotated*_NormalScale.y+_Time.y*_NormalSpeedB.xy;
                float3 a=UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalA,sampler_NormalA,uvA),1);
                float3 b=UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalB,sampler_NormalB,uvB),1);
                b.xy=float2(b.x*.8+b.y*.6,-b.x*.6+b.y*.8);
                float2 normalSlope=(a.xy+b.xy*.65)*_NormalStrength-i.slope;
                // Keep nearby detail; soften repeated wave slopes toward the horizon.
                float distanceFade=smoothstep(_NormalFadeStart,max(_NormalFadeStart+1,_NormalFadeEnd),
                    distance(i.positionWS.xz,_WorldSpaceCameraPos.xz));
                normalSlope*=lerp(1,.12,distanceFade);
                float3 n=normalize(float3(normalSlope.x,1,normalSlope.y));
                float3 v=GetWorldSpaceNormalizeViewDir(i.positionWS);
                bool hasDepth=_UseDepth>.5 && _SWF_CameraTextures.x>.5;
                bool hasColor=_UseOpaque>.5 && _SWF_CameraTextures.y>.5;
                float3 bottom=hasDepth?BottomPosition(screenUV):i.positionWS-float3(0,_FallbackDepth,0);
                float depth=clamp(i.positionWS.y-bottom.y,0,40);
                float depthT=1-exp(-depth/max(_DepthDistance,.1));
                float3 scatter=lerp(_ShallowColor.rgb,_DeepColor.rgb,depthT);
                float eyeGap=abs(TransformWorldToView(bottom).z-TransformWorldToView(i.positionWS).z);
                float opticalDepth=lerp(depth,min(eyeGap,depth*4),.12)*_Clarity;
                float3 transmission=exp(-max(_Absorption.rgb,.001)*opticalDepth);
                float2 refractedUV=screenUV;
                if(hasColor && hasDepth && _RefractionStrength>0)
                {
                    float2 viewNormal=mul((float3x3)UNITY_MATRIX_V,n-float3(0,1,0)).xy;
                    float2 offset=viewNormal*_RefractionStrength*smoothstep(.12,.8,depth);
                    float2 candidateUV=clamp(screenUV+offset,.001,.999);
                    float3 candidateBottom=BottomPosition(candidateUV);
                    float candidateDepth=i.positionWS.y-candidateBottom.y;
                    float candidateEye=-TransformWorldToView(candidateBottom).z;
                    float surfaceEye=-TransformWorldToView(i.positionWS).z;
                    // Reject foreground silhouettes and sudden depth discontinuities.
                    if(candidateEye>surfaceEye+.04 && candidateDepth>.04
                        && abs(candidateDepth-depth)<max(.35,depth*.3))
                        refractedUV=candidateUV;
                }
                float3 background=hasColor?SampleSceneColor(refractedUV):float3(0,0,0);
                float3 color=hasColor ? background*transmission+scatter*(1-transmission) : scatter;
                float alpha=hasColor?1:saturate(1-exp(-opticalDepth*.45));
                Light sun=GetMainLight();
                float nl=saturate(dot(n,sun.direction)), nv=saturate(dot(n,v));
                float fresnel=.02+.98*pow(1-nv,5);
                color=lerp(color,SWFSky(reflect(-v,n)),fresnel*_ReflectionStrength);
                float3 h=SafeNormalize(v+sun.direction);
                float nh=saturate(dot(n,h)), vh=saturate(dot(v,h));
                float variance=max(dot(ddx(n),ddx(n)),dot(ddy(n),ddy(n)));
                float rough=clamp(_Roughness+sqrt(variance)*.6,.08,.8);
                float a2=pow(rough,4);
                float denom=nh*nh*(a2-1)+1;
                float distribution=a2/max(3.14159265*denom*denom,.00001);
                float k=(rough+1)*(rough+1)/8;
                float geometry=nv/(nv*(1-k)+k)*nl/(nl*(1-k)+k);
                float f=.02+.98*pow(1-vh,5);
                float spec=distribution*geometry*f/max(4*nv*nl,.001);
                color+=sun.color*min(spec,3)*nl*_SunStrength;
                float foam=0;
                if(hasDepth && depth<_FoamWidth*1.5)
                {
                    float2 foamUV=i.positionWS.xz*_FoamScale;
                    float noise=SWFNoise(foamUV+_Time.y*_FoamSpeed*float2(.7,.3))*.65
                        +SWFNoise(foamUV*2.13-_Time.y*_FoamSpeed*float2(.4,.6))*.35;
                    // Low-frequency advected breakup avoids a synchronized travelling stripe.
                    float shoreNoise=SWFNoise(i.positionWS.xz*.37+_Time.y*_FoamSpeed*float2(.13,-.19));
                    float width=_FoamWidth*(1+_FoamVariation*(shoreNoise*2-1));
                    float edge=1-smoothstep(0,max(width,.01),depth);
                    float lace=smoothstep(.33,.65,noise);
                    foam=saturate(edge*(.16+.84*lace))*_FoamStrength;
                    color=lerp(color,float3(.92,.97,.98),foam);
                    alpha=max(alpha,foam);
                }
                if(_DebugView>.5&&_DebugView<1.5)return float4(lerp(float3(1,.85,.25),float3(.02,.12,.8),saturate(depth/8)),1);
                if(_DebugView>1.5&&_DebugView<2.5)return float4(n*.5+.5,1);
                if(_DebugView>2.5&&_DebugView<3.5)return float4(transmission,1);
                if(_DebugView>3.5&&_DebugView<4.5)return float4(foam.xxx,1);
                if(_DebugView>4.5)return float4(abs(refractedUV-screenUV)*500,0,1);
                return half4(MixFog(color,i.fog),alpha);
            }
            ENDHLSL
        }
    }
    CustomEditor "StylizedWaterFree.Editor.WaterMaterialInspector"
    Fallback Off
}
