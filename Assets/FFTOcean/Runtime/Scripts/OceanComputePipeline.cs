using UnityEngine;

namespace FFTOcean
{
    public class OceanComputePipeline
    {
        private const int ThreadGroupSize = 8;

        private static readonly int SizeID = Shader.PropertyToID("_Size");
        private static readonly int SeedID = Shader.PropertyToID("_Seed");
        private static readonly int NoiseTextureID = Shader.PropertyToID("_NoiseTexture");

        private static readonly int NoiseTextureReadID = Shader.PropertyToID("_NoiseTextureRead");
        private static readonly int NoiseTextureReadConjID = Shader.PropertyToID("_NoiseTextureReadConj");
        private static readonly int H0TextureID = Shader.PropertyToID("_H0Texture");
        private static readonly int H0MinusKTextureID = Shader.PropertyToID("_H0MinusKTexture");
        private static readonly int PatchLengthID = Shader.PropertyToID("_PatchLength");
        private static readonly int WindDirID = Shader.PropertyToID("_WindDir");
        private static readonly int WindSpeedID = Shader.PropertyToID("_WindSpeed");
        private static readonly int GravityID = Shader.PropertyToID("_Gravity");
        private static readonly int AmplitudeID = Shader.PropertyToID("_Amplitude");
        private static readonly int KMinID = Shader.PropertyToID("_KMin");
        private static readonly int KMaxID = Shader.PropertyToID("_KMax");

        private static readonly int H0ReadID = Shader.PropertyToID("_H0Read");
        private static readonly int H0MinusKReadID = Shader.PropertyToID("_H0MinusKRead");
        private static readonly int HtTextureID = Shader.PropertyToID("_HtTexture");
        private static readonly int DxTextureID = Shader.PropertyToID("_DxTexture");
        private static readonly int DzTextureID = Shader.PropertyToID("_DzTexture");
        private static readonly int SimulationTimeID = Shader.PropertyToID("_SimulationTime");

        private static readonly int ButterflyTextureID = Shader.PropertyToID("_ButterflyTexture");
        private static readonly int StageID = Shader.PropertyToID("_Stage");
        private static readonly int HorizontalID = Shader.PropertyToID("_Horizontal");
        private static readonly int InputTextureID = Shader.PropertyToID("_InputTexture");
        private static readonly int OutputTextureID = Shader.PropertyToID("_OutputTexture");
        private static readonly int HeightSourceID = Shader.PropertyToID("_HeightSource");
        private static readonly int HeightTextureID = Shader.PropertyToID("_HeightTexture");

        private static readonly int HeightTexID = Shader.PropertyToID("_HeightTex");
        private static readonly int DxTexID = Shader.PropertyToID("_DxTex");
        private static readonly int DzTexID = Shader.PropertyToID("_DzTex");
        private static readonly int JacobianTextureID = Shader.PropertyToID("_JacobianTexture");
        private static readonly int TexelWorldSizeID = Shader.PropertyToID("_TexelWorldSize");
        private static readonly int LambdaID = Shader.PropertyToID("_Lambda");
        private static readonly int HeightScaleID = Shader.PropertyToID("_HeightScale");
        private static readonly int SlopeTextureID = Shader.PropertyToID("_SlopeTexture");

        private static readonly int JacobianTextureReadID = Shader.PropertyToID("_JacobianTexture_Read");
        private static readonly int FoamTextureID = Shader.PropertyToID("_FoamTexture");
        private static readonly int FoamThresholdID = Shader.PropertyToID("_FoamThreshold");
        private static readonly int FoamGrowRateID = Shader.PropertyToID("_FoamGrowRate");
        private static readonly int FoamDecayRateID = Shader.PropertyToID("_FoamDecayRate");
        private static readonly int DeltaTimeID = Shader.PropertyToID("_DeltaTime");

        private static readonly int InteractionTextureID = Shader.PropertyToID("_InteractionTexture");
        private static readonly int FoamEmittersID = Shader.PropertyToID("_FoamEmitters");
        private static readonly int FoamEmitterCountID = Shader.PropertyToID("_FoamEmitterCount");
        private static readonly int OceanOriginID = Shader.PropertyToID("_OceanOrigin");
        private static readonly int OceanWorldSizeID = Shader.PropertyToID("_OceanWorldSize");

        private readonly ComputeShader spectrumShader;
        private readonly ComputeShader fftShader;
        private readonly ComputeShader foamShader;

        private readonly int gaussianNoiseKernel;
        private readonly int phillipsSpectrumKernel;
        private readonly int timeEvolveKernel;
        private readonly int butterflyKernel;
        private readonly int finalizeKernel;
        private readonly int derivativesKernel;
        private readonly int accumulateFoamKernel;
        private readonly int injectFoamKernel;
        private readonly int clearFoamKernel;

        public OceanComputePipeline(ComputeShader spectrumShader, ComputeShader fftShader, ComputeShader foamShader)
        {
            this.spectrumShader = spectrumShader;
            this.fftShader = fftShader;
            this.foamShader = foamShader;

            gaussianNoiseKernel = spectrumShader.FindKernel("CSGaussianNoise");
            phillipsSpectrumKernel = spectrumShader.FindKernel("CSPhillipsSpectrum");
            timeEvolveKernel = spectrumShader.FindKernel("CSTimeEvolve");
            butterflyKernel = fftShader.FindKernel("CSButterfly");
            finalizeKernel = fftShader.FindKernel("CSFinalize");
            derivativesKernel = foamShader.FindKernel("CSDerivatives");
            accumulateFoamKernel = foamShader.FindKernel("CSAccumulateFoam");
            injectFoamKernel = foamShader.FindKernel("CSInjectFoam");
            clearFoamKernel = foamShader.FindKernel("CSClearFoam");
        }

        private static int ThreadGroups(int size)
        {
            return Mathf.CeilToInt(size / (float)ThreadGroupSize);
        }

        private static int StageCount(int size)
        {
            return Mathf.RoundToInt(Mathf.Log(size, 2));
        }

        public RenderTexture GenerateGaussianNoise(int size, uint seed)
        {
            var texture = new RenderTexture(size, size, 0, RenderTextureFormat.RGFloat)
            {
                enableRandomWrite = true
            };
            texture.Create();

            spectrumShader.SetTexture(gaussianNoiseKernel, NoiseTextureID, texture);
            spectrumShader.SetInt(SizeID, size);
            spectrumShader.SetInt(SeedID, (int)seed);

            int groups = ThreadGroups(size);
            spectrumShader.Dispatch(gaussianNoiseKernel, groups, groups, 1);
            return texture;
        }

        public void GeneratePhillipsSpectrum(
            RenderTexture noiseK, RenderTexture noiseMinusK,
            int size, float patchLength, Vector2 wind, float amplitude, float gravity, float kMin, float kMax,
            RenderTexture h0Tex, RenderTexture h0MinusKTex)
        {
            spectrumShader.SetTexture(phillipsSpectrumKernel, NoiseTextureReadID, noiseK);
            spectrumShader.SetTexture(phillipsSpectrumKernel, NoiseTextureReadConjID, noiseMinusK);
            spectrumShader.SetTexture(phillipsSpectrumKernel, H0TextureID, h0Tex);
            spectrumShader.SetTexture(phillipsSpectrumKernel, H0MinusKTextureID, h0MinusKTex);
            spectrumShader.SetInt(SizeID, size);
            spectrumShader.SetFloat(PatchLengthID, patchLength);
            spectrumShader.SetVector(WindDirID, wind.sqrMagnitude > 0f ? wind.normalized : Vector2.right);
            spectrumShader.SetFloat(WindSpeedID, wind.magnitude);
            spectrumShader.SetFloat(GravityID, gravity);
            spectrumShader.SetFloat(AmplitudeID, amplitude);
            spectrumShader.SetFloat(KMinID, kMin);
            spectrumShader.SetFloat(KMaxID, kMax);

            int groups = ThreadGroups(size);
            spectrumShader.Dispatch(phillipsSpectrumKernel, groups, groups, 1);
        }

        public void EvolveSpectrum(
            RenderTexture h0Tex, RenderTexture h0MinusKTex,
            int size, float patchLength, float time, float gravity,
            RenderTexture htTex, RenderTexture dxSpectrumTex, RenderTexture dzSpectrumTex)
        {
            spectrumShader.SetTexture(timeEvolveKernel, H0ReadID, h0Tex);
            spectrumShader.SetTexture(timeEvolveKernel, H0MinusKReadID, h0MinusKTex);
            spectrumShader.SetTexture(timeEvolveKernel, HtTextureID, htTex);
            spectrumShader.SetTexture(timeEvolveKernel, DxTextureID, dxSpectrumTex);
            spectrumShader.SetTexture(timeEvolveKernel, DzTextureID, dzSpectrumTex);
            spectrumShader.SetInt(SizeID, size);
            spectrumShader.SetFloat(PatchLengthID, patchLength);
            spectrumShader.SetFloat(SimulationTimeID, time);
            spectrumShader.SetFloat(GravityID, gravity);

            int groups = ThreadGroups(size);
            spectrumShader.Dispatch(timeEvolveKernel, groups, groups, 1);
        }

        public static Texture2D BuildButterflyTexture(int size)
        {
            int stageCount = StageCount(size);

            int[] bitReversed = new int[size];
            for (int i = 0; i < size; i++)
            {
                int reversed = 0;
                int value = i;
                for (int bit = 0; bit < stageCount; bit++)
                {
                    reversed = (reversed << 1) | (value & 1);
                    value >>= 1;
                }

                bitReversed[i] = reversed;
            }

            Color[] data = new Color[size * stageCount];

            for (int stage = 0; stage < stageCount; stage++)
            {
                int blockSize = 1 << (stage + 1);
                int halfBlock = blockSize / 2;

                for (int index = 0; index < size; index++)
                {
                    int blockStart = (index / blockSize) * blockSize;
                    int positionInBlock = index % blockSize;
                    bool isTop = positionInBlock < halfBlock;
                    int pair = isTop ? positionInBlock : positionInBlock - halfBlock;

                    int rawIndexA = blockStart + pair;
                    int rawIndexB = rawIndexA + halfBlock;

                    int indexA = stage == 0 ? bitReversed[rawIndexA] : rawIndexA;
                    int indexB = stage == 0 ? bitReversed[rawIndexB] : rawIndexB;

                    float angle = 2f * Mathf.PI * pair / blockSize;
                    float twiddleReal = Mathf.Cos(angle);
                    float twiddleImaginary = Mathf.Sin(angle);
                    if (!isTop)
                    {
                        twiddleReal = -twiddleReal;
                        twiddleImaginary = -twiddleImaginary;
                    }

                    data[stage * size + index] = new Color(twiddleReal, twiddleImaginary, indexA, indexB);
                }
            }

            var texture = new Texture2D(size, stageCount, TextureFormat.RGBAFloat, false, true)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels(data);
            texture.Apply(false, true);
            return texture;
        }

        public RenderTexture InverseFFT(
            RenderTexture spectrum, Texture2D butterflyTex, int size,
            RenderTexture bufferA, RenderTexture bufferB, RenderTexture output)
        {
            int stageCount = StageCount(size);
            int groups = ThreadGroups(size);

            Graphics.CopyTexture(spectrum, bufferA);
            RenderTexture source = bufferA;
            RenderTexture destination = bufferB;

            fftShader.SetTexture(butterflyKernel, ButterflyTextureID, butterflyTex);
            fftShader.SetInt(SizeID, size);

            for (int pass = 0; pass < 2; pass++)
            {
                fftShader.SetInt(HorizontalID, pass == 0 ? 1 : 0);

                for (int stage = 0; stage < stageCount; stage++)
                {
                    fftShader.SetInt(StageID, stage);
                    fftShader.SetTexture(butterflyKernel, InputTextureID, source);
                    fftShader.SetTexture(butterflyKernel, OutputTextureID, destination);
                    fftShader.Dispatch(butterflyKernel, groups, groups, 1);
                    (source, destination) = (destination, source);
                }
            }

            fftShader.SetTexture(finalizeKernel, HeightSourceID, source);
            fftShader.SetTexture(finalizeKernel, HeightTextureID, output);
            fftShader.Dispatch(finalizeKernel, groups, groups, 1);

            return output;
        }

        public void ComputeDerivatives(
            RenderTexture heightTex, RenderTexture dxTex, RenderTexture dzTex,
            int size, float texelWorldSize, float lambda, float heightScale,
            RenderTexture jacobianTex, RenderTexture slopeTex)
        {
            foamShader.SetTexture(derivativesKernel, HeightTexID, heightTex);
            foamShader.SetTexture(derivativesKernel, DxTexID, dxTex);
            foamShader.SetTexture(derivativesKernel, DzTexID, dzTex);
            foamShader.SetTexture(derivativesKernel, JacobianTextureID, jacobianTex);
            foamShader.SetTexture(derivativesKernel, SlopeTextureID, slopeTex);
            foamShader.SetInt(SizeID, size);
            foamShader.SetFloat(TexelWorldSizeID, texelWorldSize);
            foamShader.SetFloat(LambdaID, lambda);
            foamShader.SetFloat(HeightScaleID, heightScale);

            int groups = ThreadGroups(size);
            foamShader.Dispatch(derivativesKernel, groups, groups, 1);
        }

        public void AccumulateFoam(
            RenderTexture jacobianTex, RenderTexture foamTex,
            int size, float threshold, float growRate, float decayRate, float deltaTime)
        {
            foamShader.SetTexture(accumulateFoamKernel, JacobianTextureReadID, jacobianTex);
            foamShader.SetTexture(accumulateFoamKernel, FoamTextureID, foamTex);
            foamShader.SetInt(SizeID, size);
            foamShader.SetFloat(FoamThresholdID, threshold);
            foamShader.SetFloat(FoamGrowRateID, growRate);
            foamShader.SetFloat(FoamDecayRateID, decayRate);
            foamShader.SetFloat(DeltaTimeID, deltaTime);

            int groups = ThreadGroups(size);
            foamShader.Dispatch(accumulateFoamKernel, groups, groups, 1);
        }

        public void UpdateInteractionFoam(
            RenderTexture interactionTex, ComputeBuffer emitterBuffer, int emitterCount,
            Vector3 oceanOrigin, float oceanWorldSize, int size, float fadeRate, float deltaTime)
        {
            foamShader.SetTexture(injectFoamKernel, InteractionTextureID, interactionTex);
            foamShader.SetBuffer(injectFoamKernel, FoamEmittersID, emitterBuffer);
            foamShader.SetInt(FoamEmitterCountID, emitterCount);
            foamShader.SetVector(OceanOriginID, oceanOrigin);
            foamShader.SetFloat(OceanWorldSizeID, oceanWorldSize);
            foamShader.SetFloat(FoamDecayRateID, fadeRate);
            foamShader.SetFloat(DeltaTimeID, deltaTime);
            foamShader.SetInt(SizeID, size);

            int groups = ThreadGroups(size);
            foamShader.Dispatch(injectFoamKernel, groups, groups, 1);
        }

        public void ClearFoam(RenderTexture foamTex, RenderTexture interactionTex, int size)
        {
            foamShader.SetTexture(clearFoamKernel, FoamTextureID, foamTex);
            foamShader.SetTexture(clearFoamKernel, InteractionTextureID, interactionTex);
            foamShader.SetInt(SizeID, size);

            int groups = ThreadGroups(size);
            foamShader.Dispatch(clearFoamKernel, groups, groups, 1);
        }
    }
}
