Shader "Stylized Water Free/Island Environment"
{
    Properties
    {
        [MainColor] _BaseColor("Color Tint",Color)=(1,1,1,1)
        _Translucency("Leaf Backlighting",Range(0,1))=0
        _WindStrength("Leaf Sway",Range(0,.2))=0
        _CausticMap("Caustic Pattern",2D)="black"{}
        _CausticStrength("Underwater Caustics",Range(0,2))=0
        _WaterLevel("Water Level",Float)=0
        _RockDetail("Rock Strata",Range(0,1))=0
    }
    SubShader
    {
        Tags {"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline"}
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "HLSL/WaterCommon.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            float _Translucency,_WindStrength,_CausticStrength,_WaterLevel,_RockDetail;
        CBUFFER_END
        TEXTURE2D(_CausticMap);SAMPLER(sampler_CausticMap);
        struct A{float4 positionOS:POSITION;float3 normalOS:NORMAL;float4 color:COLOR;};
        struct V{float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;float3 normalWS:TEXCOORD1;float4 color:COLOR;float fog:TEXCOORD2;};
        float3 WorldPosition(A i)
        {
            float3 p=TransformObjectToWorld(i.positionOS.xyz);
            float wind=sin(_Time.y*.9+p.x*.42+p.z*.27)+.4*sin(_Time.y*1.8+p.z*.7);
            p.xz+=float2(1,.35)*wind*_WindStrength*i.color.a;
            return p;
        }
        V Vert(A i){V o;o.positionWS=WorldPosition(i);o.positionCS=TransformWorldToHClip(o.positionWS);o.normalWS=TransformObjectToWorldNormal(i.normalOS);o.color=i.color;o.fog=ComputeFogFactor(o.positionCS.z);return o;}
        ENDHLSL
        Pass
        {
            Name "IslandForward" Tags {"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            half4 Frag(V i,FRONT_FACE_TYPE front:FRONT_FACE_SEMANTIC):SV_Target
            {
                float3 n=normalize(i.normalWS)*IS_FRONT_VFACE(front,1,-1);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float wrap=saturate((dot(n,sun.direction)+.22)/1.22);
                float back=saturate(dot(-n,sun.direction))*_Translucency*.55;
                float3 ambient=lerp(float3(.45,.52,.54),float3(.63,.72,.76),n.y*.5+.5);
                float3 base=i.color.rgb*_BaseColor.rgb;
                if(_RockDetail>.01)
                {
                    float broad=SWFNoise(i.positionWS.xz*.7+i.positionWS.y*.25);
                    float grain=SWFNoise(i.positionWS.xz*3.1+i.positionWS.y);
                    base*=lerp(1,.89+broad*.16+grain*.04,_RockDetail);
                }
                float depth=_WaterLevel-i.positionWS.y;
                // Match submerged sand lighting without changing dry rock/foliage shadows.
                float shadow=lerp(sun.shadowAttenuation,1,smoothstep(0,.2,depth)*.96);
                float3 color=base*(ambient+sun.color*(wrap*.70+back)*lerp(.25,1,shadow));
                if(_CausticStrength>.001)
                {
                    float2 uv=i.positionWS.xz*.115;
                    float2 warp=(float2(SWFNoise(uv*11+_Time.y*.07),SWFNoise(uv*11+39.1-_Time.y*.05))-.5)*.09;
                    float c=SAMPLE_TEXTURE2D(_CausticMap,sampler_CausticMap,uv+warp+_Time.y*.009*float2(.8,.36)).r;
                    float mask=smoothstep(.02,.2,depth)*exp(-max(depth,0)/7)*saturate(n.y*.8+.2)*shadow;
                    color+=base*float3(.65,1,.9)*pow(saturate(c),1.4)*mask*_CausticStrength;
                }
                return half4(MixFog(color,i.fog),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags {"LightMode"="DepthOnly"}
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragDepth
            half4 FragDepth(V i):SV_Target{return 0;}
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags {"LightMode"="ShadowCaster"}
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment FragShadow
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 _LightDirection,_LightPosition;
            float4 ShadowVert(A i):SV_POSITION
            {
                float3 p=WorldPosition(i),n=TransformObjectToWorldNormal(i.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 d=normalize(_LightPosition-p);
                #else
                float3 d=_LightDirection;
                #endif
                float4 clip=TransformWorldToHClip(ApplyShadowBias(p,n,d));
                #if UNITY_REVERSED_Z
                clip.z=min(clip.z,UNITY_NEAR_CLIP_VALUE);
                #else
                clip.z=max(clip.z,UNITY_NEAR_CLIP_VALUE);
                #endif
                return clip;
            }
            half4 FragShadow():SV_Target{return 0;}
            ENDHLSL
        }
    }
}
