Shader "Stylized Water Free/Underwater Receiver"
{
    Properties
    {
        [MainColor] _BaseColor("Surface Color",Color)=(1,1,1,1)
        [MainTexture] _BaseMap("Surface Texture",2D)="white"{}
        _TextureScale("World Texture Scale",Float)=.25
        _CausticMap("Caustic Pattern (linear)",2D)="black"{}
        _CausticScale("Caustic World Scale",Float)=.15
        _CausticSpeed("Caustic Movement",Range(0,.1))=.018
        _CausticStrength("Caustic Strength",Range(0,4))=.85
        _CausticDepth("Caustic Depth Fade (m)",Range(1,15))=6
        _WaterLevel("Water Level (world Y)",Float)=0
        [ToggleUI] _CausticsOnly("Diagnostic Caustics Only",Float)=0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../HLSL/WaterCommon.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            float _TextureScale,_CausticScale,_CausticSpeed,_CausticStrength,_CausticDepth,_WaterLevel,_CausticsOnly;
        CBUFFER_END
        TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
        TEXTURE2D(_CausticMap);SAMPLER(sampler_CausticMap);
        struct A{float4 positionOS:POSITION;float3 normalOS:NORMAL;};
        struct V{float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;float3 normalWS:TEXCOORD1;float fog:TEXCOORD2;};
        V ReceiverVert(A i)
        {
            V o;o.positionWS=TransformObjectToWorld(i.positionOS.xyz);o.normalWS=TransformObjectToWorldNormal(i.normalOS);
            o.positionCS=TransformWorldToHClip(o.positionWS);o.fog=ComputeFogFactor(o.positionCS.z);return o;
        }
        ENDHLSL
        Pass
        {
            Name "ReceiverForward"
            Tags {"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ReceiverVert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            half4 Frag(V i):SV_Target
            {
                float3 n=normalize(i.normalWS);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float waterDepth=_WaterLevel-i.positionWS.y;
                // Keep dry-land shadows, but diffuse their contrast on submerged sand.
                // Sharp refracted foliage silhouettes otherwise read as moving ghosts.
                float underwater=smoothstep(0,.2,waterDepth);
                float shadow=lerp(sun.shadowAttenuation,1,underwater*.96);
                float3 base=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.positionWS.xz*_TextureScale).rgb*_BaseColor.rgb;
                float3 ambient=lerp(float3(.32,.39,.43),float3(.50,.59,.65),n.y*.5+.5);
                float3 color=base*(ambient+sun.color*saturate(dot(n,sun.direction))*shadow*.75);
                float2 uv=i.positionWS.xz*_CausticScale;
                float2 drift=_Time.y*_CausticSpeed*float2(.8,.36);
                float2 warp=(float2(SWFNoise(uv*11+_Time.y*.09),SWFNoise(uv*11+39.1-_Time.y*.07))-.5)*.09;
                float c1=SAMPLE_TEXTURE2D(_CausticMap,sampler_CausticMap,uv+drift+warp).r;
                float2 second=float2(uv.x*.8-uv.y*.6,uv.x*.6+uv.y*.8)*1.19-drift*.73+7.31;
                float c2=SAMPLE_TEXTURE2D(_CausticMap,sampler_CausticMap,second-warp).r;
                float visibility=smoothstep(.01,.16,waterDepth)*exp(-max(waterDepth,0)/max(_CausticDepth,.1));
                visibility*=saturate(n.y*.8+.2)*shadow;
                float caustic=pow(saturate(c1),1.25)*(.45+.55*c2)*visibility*_CausticStrength;
                color+=base*float3(.65,1,.9)*caustic;
                if(_CausticsOnly>.5)return half4(caustic.xxx,1);
                return half4(MixFog(color,i.fog),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags {"LightMode"="DepthOnly"}
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex ReceiverVert
            #pragma fragment DepthFrag
            half4 DepthFrag(V i):SV_Target{return 0;}
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags {"LightMode"="ShadowCaster"}
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 _LightDirection,_LightPosition;
            float4 ShadowVert(A i):SV_POSITION
            {
                float3 pos=TransformObjectToWorld(i.positionOS.xyz),n=TransformObjectToWorldNormal(i.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 lightDir=normalize(_LightPosition-pos);
                #else
                    float3 lightDir=_LightDirection;
                #endif
                float4 clip=TransformWorldToHClip(ApplyShadowBias(pos,n,lightDir));
                #if UNITY_REVERSED_Z
                    clip.z=min(clip.z,UNITY_NEAR_CLIP_VALUE);
                #else
                    clip.z=max(clip.z,UNITY_NEAR_CLIP_VALUE);
                #endif
                return clip;
            }
            half4 ShadowFrag():SV_Target{return 0;}
            ENDHLSL
        }
    }
    CustomEditor "StylizedWaterFree.Editor.CausticMaterialInspector"
    Fallback Off
}
