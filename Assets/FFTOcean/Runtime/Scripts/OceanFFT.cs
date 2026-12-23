using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FFTOcean
{
    [DisallowMultipleComponent]
    [AddComponentMenu("FFT Ocean/Ocean FFT")]
    public class OceanFFT : MonoBehaviour
    {
        [Header("Shaders")]
        public ComputeShader spectrumShader;
        public ComputeShader fftShader;
        public ComputeShader foamShader;
        public Shader surfaceShader;

        [Tooltip("Optional. Colours, reflection and glint are copied from this material. Leave empty to use the shader defaults.")]
        public Material surfaceMaterial;

        [Header("Simulation Grid (applied on start)")]
        [Tooltip("FFT resolution of each wave layer. Must be a power of two: 128, 256 or 512.")]
        public int size = 256;

        [Tooltip("Vertices per side of the centre tile.")]
        public int meshResolution = 512;

        [Tooltip("Width of one ocean tile in metres. Keep equal to Patch Length.")]
        public float worldSize = 400f;

        [Header("Waves")]
        [Range(0f, 40f)] public float windSpeed = 20f;
        [Range(0f, 360f)] public float windAngleDegrees = 0f;
        [Range(0f, 60f)] public float amplitude = 20f;
        [Range(50f, 1000f)] public float patchLength = 400f;
        [Range(1f, 20f)] public float gravity = 9.81f;
        [Range(0f, 3f)] public float waveSpeed = 1f;

        [Header("Detail Waves")]
        [Tooltip("Adds a second, finer wave layer for close-up ripples and sun glitter.")]
        public bool detailWaves = true;

        [Tooltip("How many times the detail layer repeats across one tile. Higher gives finer ripples.")]
        [Range(2, 16)] public int detailTiling = 7;

        [Tooltip("Strength of the detail layer relative to a physically matched spectrum.")]
        [Range(0f, 3f)] public float detailStrength = 1f;

        [Tooltip("Adds a third, very fine layer of capillary ripples. Shading only, so it costs no vertices.")]
        public bool microWaves = true;

        [Tooltip("How many times the micro layer repeats across one detail patch.")]
        [Range(2, 16)] public int microTiling = 6;

        [Tooltip("Strength of the micro layer relative to a physically matched spectrum.")]
        [Range(0f, 3f)] public float microStrength = 1f;

        [Header("Surface")]
        [Range(0f, 50f)] public float displacementScale = 20f;

        [Tooltip("Sideways pull relative to wave height. 0.4 to 0.9 gives sharp crests without folding.")]
        [Range(0f, 2f)] public float choppiness = 0.8f;

        [Header("Foam")]
        [Tooltip("Surface compression below this value produces foam. 1 foams on any compression, 0 only on full folds.")]
        [Range(0f, 1.5f)] public float foamThreshold = 0.6f;

        [Range(0f, 20f)] public float foamGrowRate = 1.6f;
        [Range(0f, 5f)] public float foamDecayRate = 3.5f;

        [Tooltip("Foam weaker than this is not drawn. Raise it to remove isolated specks on open water.")]
        [Range(0f, 0.6f)] public float foamCutoff = 0.3f;

        [Range(0.01f, 1f)] public float foamNoiseScale = 0.36f;
        [Range(0.01f, 0.5f)] public float foamSoftness = 0.18f;
        [Range(0f, 1f)] public float foamResidue = 0.45f;
        public Color foamColor = Color.white;

        [Header("Object Interaction")]
        [Tooltip("Width of the foam ring where objects cut the surface. Requires Depth Texture in the URP asset.")]
        [Range(0f, 10f)] public float contactFoamWidth = 3f;

        [Range(0f, 1f)] public float contactFoamStrength = 1f;

        [Tooltip("How quickly wakes left by Ocean Foam Emitters fade. Lower leaves longer trails.")]
        [Range(0.05f, 5f)] public float wakeFadeRate = 0.5f;

        [Tooltip("Maximum number of Ocean Foam Emitters stamped into the foam map each frame.")]
        public int maxFoamEmitters = 32;

        [Header("Wide Ocean")]
        [Tooltip("Rings of tiles around the centre tile. 0 draws a single tile, 4 draws a 9 x 9 grid.")]
        [Range(0, 16)] public int tileRings = 4;

        [Tooltip("Each ring further out halves the mesh resolution, down to this value.")]
        public int minTileResolution = 16;

        [Tooltip("Depth of the curtain hiding seams between tiles of different resolution.")]
        public float tileSkirtDepth = 4f;

        [Tooltip("Flat, shaded water drawn beyond the tiles out to this distance, so the ocean reaches the horizon. 0 disables it.")]
        public float horizonDistance = 20000f;

        [Tooltip("Extra culling bounds so displaced waves are never clipped at the screen edge.")]
        public float boundsPadding = 60f;

        [Tooltip("Keeps the ocean centred under the camera, snapping in whole tiles so the waves never shift.")]
        public bool followCamera = true;

        [Tooltip("Camera to follow. Uses the main camera when empty.")]
        public Camera targetCamera;

        private struct FoamEmitterData
        {
            public Vector3 position;
            public float radius;
            public float strength;
        }

        private static readonly int DisplacementScaleID = Shader.PropertyToID("_DisplacementScale");
        private static readonly int ChoppinessID = Shader.PropertyToID("_Choppiness");
        private static readonly int DetailTilingID = Shader.PropertyToID("_DetailTiling");
        private static readonly int DetailEnabledID = Shader.PropertyToID("_DetailEnabled");
        private static readonly int FoamCutoffID = Shader.PropertyToID("_FoamCutoff");
        private static readonly int FoamNoiseScaleID = Shader.PropertyToID("_FoamNoiseScale");
        private static readonly int FoamSoftnessID = Shader.PropertyToID("_FoamSoftness");
        private static readonly int FoamResidueID = Shader.PropertyToID("_FoamResidue");
        private static readonly int ContactFoamDistanceID = Shader.PropertyToID("_ContactFoamDistance");
        private static readonly int ContactFoamStrengthID = Shader.PropertyToID("_ContactFoamStrength");
        private static readonly int FoamColorID = Shader.PropertyToID("_FoamColor");
        private static readonly int HeightTexID = Shader.PropertyToID("_HeightTex");
        private static readonly int DxTexID = Shader.PropertyToID("_DxTex");
        private static readonly int DzTexID = Shader.PropertyToID("_DzTex");
        private static readonly int SlopeTexID = Shader.PropertyToID("_SlopeTex");
        private static readonly int DetailHeightTexID = Shader.PropertyToID("_DetailHeightTex");
        private static readonly int DetailDxTexID = Shader.PropertyToID("_DetailDxTex");
        private static readonly int DetailDzTexID = Shader.PropertyToID("_DetailDzTex");
        private static readonly int DetailSlopeTexID = Shader.PropertyToID("_DetailSlopeTex");
        private static readonly int MicroSlopeTexID = Shader.PropertyToID("_MicroSlopeTex");
        private static readonly int MicroTilingID = Shader.PropertyToID("_MicroTiling");
        private static readonly int MicroEnabledID = Shader.PropertyToID("_MicroEnabled");
        private static readonly int FoamTexID = Shader.PropertyToID("_FoamTex");
        private static readonly int InteractionTexID = Shader.PropertyToID("_InteractionTex");
        private static readonly int OceanOriginID = Shader.PropertyToID("_OceanOrigin");
        private static readonly int PatchSizeID = Shader.PropertyToID("_PatchSize");

        private OceanComputePipeline pipeline;
        private OceanCascade primary;
        private OceanCascade detail;
        private OceanCascade micro;

        private Texture2D butterflyTex;
        private RenderTexture bufferA;
        private RenderTexture bufferB;
        private RenderTexture foamTex;
        private RenderTexture interactionTex;

        private ComputeBuffer emitterBuffer;
        private FoamEmitterData[] emitterScratch;

        private Material runtimeMaterial;
        private readonly List<Mesh> generatedMeshes = new List<Mesh>();
        private readonly List<GameObject> tileObjects = new List<GameObject>();

        private float simulationTime;

        private float lastWindSpeed;
        private float lastWindAngle;
        private float lastAmplitude;
        private float lastPatchLength;
        private float lastGravity;
        private float lastDetailStrength;
        private int lastDetailTiling;

        private float lastDisplacementScale;
        private float lastChoppiness;
        private float lastFoamCutoff;
        private float lastFoamNoiseScale;
        private float lastFoamSoftness;
        private float lastFoamResidue;
        private float lastContactFoamWidth;
        private float lastContactFoamStrength;
        private Color lastFoamColor;
        private bool lastDetailWaves;
        private int lastShaderDetailTiling;
        private bool lastMicroWaves;
        private int lastShaderMicroTiling;
        private float lastMicroStrength;
        private int lastMicroTiling;
        private bool renderParamsCached;
        private bool initialized;

        public Material RuntimeMaterial => runtimeMaterial;
        public RenderTexture HeightTexture => primary?.HeightTexture;
        public RenderTexture DisplacementXTexture => primary?.DisplacementXTexture;
        public RenderTexture DisplacementZTexture => primary?.DisplacementZTexture;
        public RenderTexture SlopeTexture => primary?.SlopeTexture;
        public RenderTexture DetailSlopeTexture => detail?.SlopeTexture;
        public RenderTexture FoamTexture => foamTex;

        private float Lambda => choppiness * displacementScale;

        private void Start()
        {
            if (!SystemInfo.supportsComputeShaders)
            {
                Debug.LogError("FFT Ocean needs compute shader support, which this platform does not have.", this);
                enabled = false;
                return;
            }

            if (spectrumShader == null || fftShader == null || foamShader == null || surfaceShader == null)
            {
                Debug.LogError("FFT Ocean is missing one or more shader references.", this);
                enabled = false;
                return;
            }

            if (!Mathf.IsPowerOfTwo(size))
            {
                int corrected = Mathf.ClosestPowerOfTwo(Mathf.Max(size, 16));
                Debug.LogWarning($"FFT Ocean size {size} is not a power of two. Using {corrected} instead.", this);
                size = corrected;
            }

            if (!Mathf.Approximately(worldSize, patchLength))
            {
                Debug.LogWarning($"World Size ({worldSize}) differs from Patch Length ({patchLength}). The waves will appear stretched.", this);
            }

            CreateSimulation();
            CreateSurface();

            maxFoamEmitters = Mathf.Max(1, maxFoamEmitters);
            emitterScratch = new FoamEmitterData[maxFoamEmitters];
            emitterBuffer = new ComputeBuffer(maxFoamEmitters, sizeof(float) * 5);

            PushMaterialParams();
            initialized = true;
        }

        private void Update()
        {
            if (!initialized)
            {
                return;
            }

            if (followCamera)
            {
                FollowCamera();
            }

            if (WaveSettingsChanged())
            {
                RegenerateSpectra();
            }

            simulationTime += Time.deltaTime * waveSpeed;

            primary.Simulate(pipeline, simulationTime, gravity, Lambda, displacementScale, butterflyTex, bufferA, bufferB);

            if (detailWaves)
            {
                detail.Simulate(pipeline, simulationTime, gravity, Lambda, displacementScale, butterflyTex, bufferA, bufferB);

                if (microWaves)
                {
                    micro.Simulate(pipeline, simulationTime, gravity, Lambda, displacementScale, butterflyTex, bufferA, bufferB);
                }
            }

            pipeline.AccumulateFoam(primary.JacobianTexture, foamTex, size, foamThreshold, foamGrowRate, foamDecayRate, Time.deltaTime);
            InjectObjectFoam();
            foamTex.GenerateMips();
            interactionTex.GenerateMips();
            runtimeMaterial.SetVector(OceanOriginID, transform.position);

            PushMaterialParams();
        }

        private void CreateSimulation()
        {
            pipeline = new OceanComputePipeline(spectrumShader, fftShader, foamShader);
            primary = new OceanCascade(pipeline, size, 1);
            detail = new OceanCascade(pipeline, size, 11);
            micro = new OceanCascade(pipeline, size, 21);

            butterflyTex = OceanComputePipeline.BuildButterflyTexture(size);
            bufferA = CreateBuffer(RenderTextureFormat.RGFloat, false);
            bufferB = CreateBuffer(RenderTextureFormat.RGFloat, false);

            foamTex = CreateBuffer(RenderTextureFormat.RHalf, true);
            interactionTex = CreateBuffer(RenderTextureFormat.RHalf, true);
            interactionTex.wrapMode = TextureWrapMode.Clamp;
            pipeline.ClearFoam(foamTex, interactionTex, size);

            RegenerateSpectra();
        }

        private void RegenerateSpectra()
        {
            float radians = windAngleDegrees * Mathf.Deg2Rad;
            Vector2 wind = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * windSpeed;

            float tiling = Mathf.Max(2, detailTiling);
            float primaryNyquist = Mathf.PI * size / patchLength;
            float split = primaryNyquist * 0.5f;

            primary.PatchLength = patchLength;
            primary.MinWaveNumber = 0f;
            primary.MaxWaveNumber = split;
            primary.GenerateSpectrum(pipeline, wind, amplitude, gravity);

            float detailLength = patchLength / tiling;
            float detailSplit = Mathf.PI * size / detailLength * 0.5f;

            detail.PatchLength = detailLength;
            detail.MinWaveNumber = split;
            detail.MaxWaveNumber = detailSplit;
            detail.GenerateSpectrum(pipeline, wind, amplitude * tiling * tiling * detailStrength, gravity);

            float microTiles = Mathf.Max(2, microTiling);
            float totalTiling = tiling * microTiles;

            micro.PatchLength = patchLength / totalTiling;
            micro.MinWaveNumber = detailSplit;
            micro.MaxWaveNumber = float.MaxValue;
            micro.GenerateSpectrum(pipeline, wind, amplitude * totalTiling * totalTiling * microStrength, gravity);

            lastMicroStrength = microStrength;
            lastMicroTiling = microTiling;

            lastWindSpeed = windSpeed;
            lastWindAngle = windAngleDegrees;
            lastAmplitude = amplitude;
            lastPatchLength = patchLength;
            lastGravity = gravity;
            lastDetailStrength = detailStrength;
            lastDetailTiling = detailTiling;
        }

        private bool WaveSettingsChanged()
        {
            return windSpeed != lastWindSpeed
                || windAngleDegrees != lastWindAngle
                || amplitude != lastAmplitude
                || patchLength != lastPatchLength
                || gravity != lastGravity
                || detailStrength != lastDetailStrength
                || detailTiling != lastDetailTiling
                || microStrength != lastMicroStrength
                || microTiling != lastMicroTiling;
        }

        private void CreateSurface()
        {
            runtimeMaterial = surfaceMaterial != null ? new Material(surfaceMaterial) : new Material(surfaceShader);
            runtimeMaterial.shader = surfaceShader;
            runtimeMaterial.name = "FFT Ocean (Runtime)";
            runtimeMaterial.SetTexture(HeightTexID, primary.HeightTexture);
            runtimeMaterial.SetTexture(DxTexID, primary.DisplacementXTexture);
            runtimeMaterial.SetTexture(DzTexID, primary.DisplacementZTexture);
            runtimeMaterial.SetTexture(SlopeTexID, primary.SlopeTexture);
            runtimeMaterial.SetTexture(DetailHeightTexID, detail.HeightTexture);
            runtimeMaterial.SetTexture(DetailDxTexID, detail.DisplacementXTexture);
            runtimeMaterial.SetTexture(DetailDzTexID, detail.DisplacementZTexture);
            runtimeMaterial.SetTexture(DetailSlopeTexID, detail.SlopeTexture);
            runtimeMaterial.SetTexture(MicroSlopeTexID, micro.SlopeTexture);
            runtimeMaterial.SetTexture(FoamTexID, foamTex);
            runtimeMaterial.SetTexture(InteractionTexID, interactionTex);
            runtimeMaterial.SetFloat(PatchSizeID, worldSize);

            AssignMesh(gameObject, BuildTileMesh(meshResolution, 0f));

            int floor = Mathf.Max(2, Mathf.Min(minTileResolution, meshResolution));
            var meshPerRing = new Dictionary<int, Mesh>();

            for (int z = -tileRings; z <= tileRings; z++)
            {
                for (int x = -tileRings; x <= tileRings; x++)
                {
                    int ring = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z));
                    if (ring == 0)
                    {
                        continue;
                    }

                    if (!meshPerRing.TryGetValue(ring, out Mesh mesh))
                    {
                        int resolution = Mathf.Max(floor, meshResolution >> ring);
                        mesh = BuildTileMesh(resolution, tileSkirtDepth);
                        meshPerRing[ring] = mesh;
                    }

                    CreateChild($"Ocean Tile {x},{z}", new Vector3(x * worldSize, 0f, z * worldSize), mesh);
                }
            }

            float gridHalfSize = (tileRings + 0.5f) * worldSize;
            if (horizonDistance > gridHalfSize)
            {
                Mesh horizon = OceanMeshGenerator.CreateHorizonRing(gridHalfSize, horizonDistance, worldSize);
                generatedMeshes.Add(horizon);
                CreateChild("Ocean Horizon", Vector3.zero, horizon);
            }
        }

        private void CreateChild(string childName, Vector3 localPosition, Mesh mesh)
        {
            var child = new GameObject(childName)
            {
                hideFlags = HideFlags.DontSave
            };
            child.transform.SetParent(transform, false);
            child.transform.localPosition = localPosition;
            AssignMesh(child, mesh);
            tileObjects.Add(child);
        }

        private Mesh BuildTileMesh(int resolution, float skirtDepth)
        {
            Mesh mesh = OceanMeshGenerator.CreateGrid(resolution, worldSize, skirtDepth);
            Bounds bounds = mesh.bounds;
            bounds.Expand(new Vector3(boundsPadding, boundsPadding * 2f, boundsPadding));
            mesh.bounds = bounds;
            generatedMeshes.Add(mesh);
            return mesh;
        }

        private void AssignMesh(GameObject target, Mesh mesh)
        {
            MeshFilter filter = target.GetComponent<MeshFilter>();
            if (filter == null)
            {
                filter = target.AddComponent<MeshFilter>();
            }

            filter.sharedMesh = mesh;

            MeshRenderer meshRenderer = target.GetComponent<MeshRenderer>();
            if (meshRenderer == null)
            {
                meshRenderer = target.AddComponent<MeshRenderer>();
            }

            meshRenderer.sharedMaterial = runtimeMaterial;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.BlendProbesAndSkybox;
        }

        private void FollowCamera()
        {
            Camera cam = targetCamera != null ? targetCamera : Camera.main;
            if (cam == null || worldSize <= 0f)
            {
                return;
            }

            Vector3 camPosition = cam.transform.position;
            Vector3 position = transform.position;
            float snappedX = Mathf.Round(camPosition.x / worldSize) * worldSize;
            float snappedZ = Mathf.Round(camPosition.z / worldSize) * worldSize;

            if (!Mathf.Approximately(snappedX, position.x) || !Mathf.Approximately(snappedZ, position.z))
            {
                transform.position = new Vector3(snappedX, position.y, snappedZ);
            }
        }

        private void InjectObjectFoam()
        {
            IReadOnlyList<OceanFoamEmitter> emitters = OceanFoamEmitter.Active;
            Vector3 origin = transform.position;
            float half = worldSize * 0.5f;
            int count = 0;

            for (int i = 0; i < emitters.Count && count < emitterScratch.Length; i++)
            {
                OceanFoamEmitter emitter = emitters[i];
                if (emitter == null)
                {
                    continue;
                }

                float strength = emitter.CurrentStrength(origin.y);
                if (strength <= 0.001f)
                {
                    continue;
                }

                float radius = emitter.CurrentRadius;
                Vector3 position = emitter.transform.position;

                if (Mathf.Abs(position.x - origin.x) > half + radius || Mathf.Abs(position.z - origin.z) > half + radius)
                {
                    continue;
                }

                emitterScratch[count++] = new FoamEmitterData
                {
                    position = position,
                    radius = radius,
                    strength = strength
                };
            }

            if (count > 0)
            {
                emitterBuffer.SetData(emitterScratch, 0, 0, count);
            }

            pipeline.UpdateInteractionFoam(interactionTex, emitterBuffer, count, origin, worldSize, size, wakeFadeRate, Time.deltaTime);
        }

        private void PushMaterialParams()
        {
            if (!RenderSettingsChanged())
            {
                return;
            }

            runtimeMaterial.SetFloat(DisplacementScaleID, displacementScale);
            runtimeMaterial.SetFloat(ChoppinessID, choppiness);
            runtimeMaterial.SetFloat(DetailTilingID, Mathf.Max(2, detailTiling));
            runtimeMaterial.SetFloat(DetailEnabledID, detailWaves ? 1f : 0f);
            runtimeMaterial.SetFloat(MicroTilingID, Mathf.Max(2, detailTiling) * Mathf.Max(2, microTiling));
            runtimeMaterial.SetFloat(MicroEnabledID, detailWaves && microWaves ? 1f : 0f);
            runtimeMaterial.SetFloat(FoamCutoffID, foamCutoff);
            runtimeMaterial.SetFloat(FoamNoiseScaleID, foamNoiseScale);
            runtimeMaterial.SetFloat(FoamSoftnessID, foamSoftness);
            runtimeMaterial.SetFloat(FoamResidueID, foamResidue);
            runtimeMaterial.SetFloat(ContactFoamDistanceID, contactFoamWidth);
            runtimeMaterial.SetFloat(ContactFoamStrengthID, contactFoamStrength);
            runtimeMaterial.SetColor(FoamColorID, foamColor);

            lastDisplacementScale = displacementScale;
            lastChoppiness = choppiness;
            lastDetailWaves = detailWaves;
            lastMicroWaves = microWaves;
            lastShaderMicroTiling = microTiling;
            lastShaderDetailTiling = detailTiling;
            lastFoamCutoff = foamCutoff;
            lastFoamNoiseScale = foamNoiseScale;
            lastFoamSoftness = foamSoftness;
            lastFoamResidue = foamResidue;
            lastContactFoamWidth = contactFoamWidth;
            lastContactFoamStrength = contactFoamStrength;
            lastFoamColor = foamColor;
            renderParamsCached = true;
        }

        private bool RenderSettingsChanged()
        {
            return !renderParamsCached
                || displacementScale != lastDisplacementScale
                || choppiness != lastChoppiness
                || detailWaves != lastDetailWaves
                || detailTiling != lastShaderDetailTiling
                || microWaves != lastMicroWaves
                || microTiling != lastShaderMicroTiling
                || foamCutoff != lastFoamCutoff
                || foamNoiseScale != lastFoamNoiseScale
                || foamSoftness != lastFoamSoftness
                || foamResidue != lastFoamResidue
                || contactFoamWidth != lastContactFoamWidth
                || contactFoamStrength != lastContactFoamStrength
                || foamColor != lastFoamColor;
        }

        private RenderTexture CreateBuffer(RenderTextureFormat format, bool mipmapped)
        {
            var texture = new RenderTexture(size, size, 0, format)
            {
                enableRandomWrite = true,
                useMipMap = mipmapped,
                autoGenerateMips = false,
                filterMode = mipmapped ? FilterMode.Trilinear : FilterMode.Bilinear,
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
                Destroy(texture);
                texture = null;
            }
        }

        private void OnDestroy()
        {
            primary?.Release();
            micro?.Release();
            micro = null;
            detail?.Release();
            primary = null;
            detail = null;

            Release(ref bufferA);
            Release(ref bufferB);
            Release(ref foamTex);
            Release(ref interactionTex);

            if (butterflyTex != null)
            {
                Destroy(butterflyTex);
                butterflyTex = null;
            }

            if (emitterBuffer != null)
            {
                emitterBuffer.Release();
                emitterBuffer = null;
            }

            foreach (GameObject tile in tileObjects)
            {
                if (tile != null)
                {
                    Destroy(tile);
                }
            }

            tileObjects.Clear();

            foreach (Mesh mesh in generatedMeshes)
            {
                if (mesh != null)
                {
                    Destroy(mesh);
                }
            }

            generatedMeshes.Clear();

            if (runtimeMaterial != null)
            {
                Destroy(runtimeMaterial);
                runtimeMaterial = null;
            }
        }
    }
}
