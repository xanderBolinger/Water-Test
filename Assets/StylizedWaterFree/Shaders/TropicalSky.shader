Shader "Stylized Water Free/Tropical Sky"
{
    Properties { _Exposure("Exposure",Range(.2,2))=1 }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "HLSL/WaterCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Exposure;
            CBUFFER_END
            struct A{float4 positionOS:POSITION;};
            struct V{float4 positionCS:SV_POSITION;float3 direction:TEXCOORD0;};
            V Vert(A i){V o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.direction=i.positionOS.xyz;return o;}
            half4 Frag(V i):SV_Target{return half4(SWFSky(normalize(i.direction))*_Exposure,1);}
            ENDHLSL
        }
    }
}
