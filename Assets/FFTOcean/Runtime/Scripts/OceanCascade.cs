using UnityEngine;

namespace FFTOcean
{
    public class OceanCascade
    {
        private readonly int size;

        private RenderTexture noiseK;
        private RenderTexture noiseMinusK;
        private RenderTexture h0Tex;
        private RenderTexture h0MinusKTex;
        private RenderTexture htTex;
        private RenderTexture dxSpectrumTex;
        private RenderTexture dzSpectrumTex;

        public RenderTexture HeightTexture { get; private set; }
        public RenderTexture DisplacementXTexture { get; private set; }
        public RenderTexture DisplacementZTexture { get; private set; }
        public RenderTexture JacobianTexture { get; private set; }
        public RenderTexture SlopeTexture { get; private set; }

        public float PatchLength { get; set; }
        public float MinWaveNumber { get; set; }
        public float MaxWaveNumber { get; set; }

        public OceanCascade(OceanComputePipeline pipeline, int size, uint seed)
        {
            this.size = size;

            noiseK = pipeline.GenerateGaussianNoise(size, seed);
            noiseMinusK = pipeline.GenerateGaussianNoise(size, seed + 1);

            h0Tex = CreateBuffer(RenderTextureFormat.RGFloat);
            h0MinusKTex = CreateBuffer(RenderTextureFormat.RGFloat);
            htTex = CreateBuffer(RenderTextureFormat.RGFloat);
            dxSpectrumTex = CreateBuffer(RenderTextureFormat.RGFloat);
            dzSpectrumTex = CreateBuffer(RenderTextureFormat.RGFloat);

            HeightTexture = CreateSampledBuffer(RenderTextureFormat.RFloat, false);
            DisplacementXTexture = CreateSampledBuffer(RenderTextureFormat.RFloat, false);
            DisplacementZTexture = CreateSampledBuffer(RenderTextureFormat.RFloat, false);
            JacobianTexture = CreateBuffer(RenderTextureFormat.RFloat);
            SlopeTexture = CreateSampledBuffer(RenderTextureFormat.RGHalf, true);
        }

        public void GenerateSpectrum(OceanComputePipeline pipeline, Vector2 wind, float amplitude, float gravity)
        {
            pipeline.GeneratePhillipsSpectrum(noiseK, noiseMinusK, size, PatchLength, wind, amplitude, gravity,
                MinWaveNumber, MaxWaveNumber, h0Tex, h0MinusKTex);
        }

        public void Simulate(
            OceanComputePipeline pipeline, float time, float gravity, float lambda, float heightScale,
            Texture2D butterflyTex, RenderTexture bufferA, RenderTexture bufferB)
        {
            pipeline.EvolveSpectrum(h0Tex, h0MinusKTex, size, PatchLength, time, gravity, htTex, dxSpectrumTex, dzSpectrumTex);

            pipeline.InverseFFT(htTex, butterflyTex, size, bufferA, bufferB, HeightTexture);
            pipeline.InverseFFT(dxSpectrumTex, butterflyTex, size, bufferA, bufferB, DisplacementXTexture);
            pipeline.InverseFFT(dzSpectrumTex, butterflyTex, size, bufferA, bufferB, DisplacementZTexture);

            pipeline.ComputeDerivatives(HeightTexture, DisplacementXTexture, DisplacementZTexture, size,
                PatchLength / size, lambda, heightScale, JacobianTexture, SlopeTexture);

            SlopeTexture.GenerateMips();
        }

        public void Release()
        {
            Release(ref noiseK);
            Release(ref noiseMinusK);
            Release(ref h0Tex);
            Release(ref h0MinusKTex);
            Release(ref htTex);
            Release(ref dxSpectrumTex);
            Release(ref dzSpectrumTex);

            RenderTexture texture = HeightTexture;
            Release(ref texture);
            texture = DisplacementXTexture;
            Release(ref texture);
            texture = DisplacementZTexture;
            Release(ref texture);
            texture = JacobianTexture;
            Release(ref texture);
            texture = SlopeTexture;
            Release(ref texture);

            HeightTexture = null;
            DisplacementXTexture = null;
            DisplacementZTexture = null;
            JacobianTexture = null;
            SlopeTexture = null;
        }

        private RenderTexture CreateBuffer(RenderTextureFormat format)
        {
            var texture = new RenderTexture(size, size, 0, format)
            {
                enableRandomWrite = true
            };
            texture.Create();
            return texture;
        }

        private RenderTexture CreateSampledBuffer(RenderTextureFormat format, bool mipmapped)
        {
            var texture = new RenderTexture(size, size, 0, format)
            {
                enableRandomWrite = true,
                useMipMap = mipmapped,
                autoGenerateMips = false,
                filterMode = mipmapped ? FilterMode.Trilinear : FilterMode.Bilinear,
                anisoLevel = mipmapped ? 8 : 1,
                wrapMode = TextureWrapMode.Repeat
            };
            texture.Create();
            return texture;
        }

        private static void Release(ref RenderTexture texture)
        {
            if (texture != null)
            {
                texture.Release();
                Object.Destroy(texture);
                texture = null;
            }
        }
    }
}
