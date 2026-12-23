Shader "Custom/Tessellation"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _Tessellation ("Tessellation", Float) = 1  
        _MaxTesselationDistance ("Tesselation Distance", Float) = 20 
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex dummyVert
            #pragma fragment frag
            #pragma hull hull
            #pragma domain domain

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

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

            struct TessellationFactors {
                float edge[3] : SV_TessFactor;
                float inside : SV_InsideTessFactor;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
                float _Tessellation;
                float _MaxTesselationDistance;
            CBUFFER_END
            
            [domain("tri")]
            [patchconstantfunc("patchConstantFunction")]
            [partitioning("fractional_odd")]
            [outputtopology("triangle_cw")]
            [outputcontrolpoints(3)]
            Attributes hull(InputPatch<Attributes, 3> patch, uint id : SV_OutputControlPointID) {
                    return patch[id];
            } 


            TessellationFactors CalcTriEdgesTessFactors(float3 vertexTessFactors) {
                TessellationFactors f;
                f.edge[0] = 0.5 * (vertexTessFactors.y + vertexTessFactors.z);
                f.edge[1] = 0.5 * (vertexTessFactors.x + vertexTessFactors.z);
                f.edge[2] = 0.5 * (vertexTessFactors.x + vertexTessFactors.y);
                f.inside = (vertexTessFactors.x + vertexTessFactors.y + vertexTessFactors.z) / 3;
                return f; 
            }

            float CalcDistanceTessFactor(float3 worldPosition) {
                const float minDist = 2; 
                float dist = distance(worldPosition, _WorldSpaceCameraPos);
                float factor = clamp(1 - (dist - minDist) / (_MaxTesselationDistance - minDist), 0.01, 1);
                
                return clamp(factor * _Tessellation, 0, _Tessellation);
            }

            TessellationFactors DistanceBasedTess(Attributes vertex0, Attributes vertex1, Attributes vertex2) {
                float3 vertexTessFactors;
                float3 positionWS0 = TransformObjectToWorld(vertex0.positionOS);
                float3 positionWS1 = TransformObjectToWorld(vertex1.positionOS);
                float3 positionWS2 = TransformObjectToWorld(vertex2.positionOS);

                vertexTessFactors.x = CalcDistanceTessFactor(positionWS0);
                vertexTessFactors.y = CalcDistanceTessFactor(positionWS1);
                vertexTessFactors.z = CalcDistanceTessFactor(positionWS2);

                return CalcTriEdgesTessFactors(vertexTessFactors);
            }

            TessellationFactors patchConstantFunction(InputPatch<Attributes, 3> patch) {
                
                return DistanceBasedTess(patch[0], patch[1], patch[2]);
            }

            Attributes dummyVert(Attributes IN) {
                return IN;    
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            #define INTERPOLATE(fieldName) data.fieldName = \
                patch[0].fieldName * barycentricCoordinates.x + \
                patch[1].fieldName * barycentricCoordinates.y + \
                patch[2].fieldName * barycentricCoordinates.z; 

            [domain("tri")]
            Varyings domain(TessellationFactors factors, OutputPatch<Attributes, 3> patch, float3 barycentricCoordinates : SV_DomainLocation) {
                Attributes data; 
                INTERPOLATE(positionOS);
                INTERPOLATE(uv);

                return vert(data);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                return color;
            }
            ENDHLSL
        }
    }
}
