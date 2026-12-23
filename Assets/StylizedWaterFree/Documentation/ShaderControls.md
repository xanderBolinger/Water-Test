# Water & Caustic Material Controls

The grouped inspector and hover tooltips use friendly names. Names in parentheses are shader property identifiers for scripting. Duplicate a preset before changing it. The technical Tropical_Test material retains its own historical values.

## Colors & water clarity

| Control | What it does / practical advice |
| --- | --- |
| Shallow color (_ShallowColor) | Light scattered into shallow water, combined with the visible seabed. It does not simply paint a uniform transparent sheet. |
| Deep color (_DeepColor) | Color approached with increasing vertical depth. A shallow scene cannot demonstrate the full deep color. |
| Color transition depth (_DepthDistance) | Exponential transition length in metres. Greater values preserve shallow color across deeper areas. |
| Water density (_Clarity) | Absorption multiplier: lower means clearer; higher hides the bottom sooner. This is not a uniform opacity slider. |
| Advanced RGB absorption (_Absorption) | Exponential attenuation per channel per metre. Red generally absorbs fastest. W is unused. Start with the supplied balance. |

Full-quality transmission uses sampled opaque scene color times exp(-absorption × optical depth), plus depth-dependent in-scattering. In that mode output alpha is 1 because the shader already incorporates the transmitted opaque background. This is intentional clear-water rendering, not evidence that transparency is broken. Without opaque color, conventional depth-aware alpha blending is used. Transparent objects drawn later are not in the sampled background.

## Waves & surface detail

| Control | What it does / practical advice |
| --- | --- |
| Wave height (_WaveAmplitude) | Gentle vertex displacement in metres. Four weighted waves sum to at most 1.45 times this value. |
| Wave length / movement (_WaveLength / _WaveSpeed) | Base world wavelength and phase speed. Zero movement freezes vertex waves, not normal maps or foam. |
| Wave direction X/Z (_WaveDirection) | Primary world direction uses vector X/Y fields; Z/W fields are unused. Other waves use unequal directions/frequencies. |
| Ripple strength (_NormalStrength) | Amount of the two sampled normal slopes. Reduce shimmer here before raising roughness excessively. |
| Normal layers A/B (_NormalA / _NormalB) | Independent mipmapped repeating normal maps. Included original textures are 256-square linear RGBA assets. Ordinary Unity-imported normal maps also use Unity's normal unpacking. |
| Layer tiling A/B (_NormalScale) | Vector X/Y are repeats per world metre, one per layer. Lower values create larger patterns. Z/W are unused. |
| Layer scroll (_NormalSpeedA / _NormalSpeedB) | UV movement per second in vector X/Y. Both layers have independent motion; B is rotated. Z/W are unused. |
| Distance fade start/end (_NormalFadeStart / _NormalFadeEnd) | Defaults 30/120 m of horizontal camera distance. Smoothly reduces both sampled and vertex-wave normal slopes toward 12% at End. End is safely clamped above Start. Does not flatten actual displaced geometry or remove all periodicity. |

Use a sufficiently subdivided horizontal surface. Scaling X/Z does not change world-space wavelength/texture size, but it stretches mesh spacing and can eventually make displacement angular. Maximum displacement must fit the mesh bounds: the supplied 32 m mesh has 1 m vertical bounds, adequate for the exposed 0–0.3 m height range.

## Shoreline foam

| Control | What it does / practical advice |
| --- | --- |
| Intersection depth width (_FoamWidth) | Vertical depth difference in metres, not horizontal beach width. Flat beaches spread the band wider. Requires camera depth and opaque geometry. |
| Foam amount (_FoamStrength) | Maximum coverage; zero hides foam. |
| Foam detail scale (_FoamScale) | World frequency of two scrolling noise layers. |
| Foam movement (_FoamSpeed) | Moves foam detail and broad width noise. Zero freezes both. |
| Width variation (_FoamVariation) | Slowly advected low-frequency breakup; 0 makes the width uniform, 0.28 is the customer preset default. |

Foam follows depth intersections, not collision objects or a dynamic wave simulation. Begin with a narrow band and avoid uniformly white outlines.

## Highlights & refraction

Surface Roughness (_Roughness) broadens/softens the directional sun highlight. Sun Highlight Strength (_SunStrength) adjusts its brightness. A water-like base Fresnel reflectivity of 0.02 grows at grazing angles. Sky Reflection Strength (_ReflectionStrength) controls the sunny sky approximation, which does not mirror scene objects or the exact showcase sky panorama.

Refraction Amount (_RefractionStrength) offsets opaque camera color using the surface normal. Keep around 0.002 for subtle distortion. Shallow fading and foreground/depth-discontinuity rejection reduce rock-edge artifacts but cannot supply off-screen or occluded information.

## Compatibility & diagnostics

Use Available Camera Depth/Color (_UseDepth / _UseOpaque) allow those features when supported. They do not request camera textures themselves. Fallback Depth (_FallbackDepth) replaces missing depth with a constant; it cannot reconstruct a shore. Diagnostic View (_DebugView) shows depth, normals, transmission, foam or refraction offset. Return it to Off for ordinary use. Render Queue is an advanced setting; default transparent ordering is intentional.

## Customer preset values

| Parameter | Tropical Lagoon | Calm Blue Ocean | Clear Shallow Water |
| --- | --- | --- | --- |
| Water density | 0.72 | 1.2 | 0.45 |
| Color transition depth | 4.2 m | 3.5 m | 5 m |
| Wave height | 0.03 m | 0.02 m | 0.012 m |
| Wave length | 9.5 m | 8 m | 7 m |
| Ripple strength | 0.20 | 0.15 | 0.12 |
| Roughness | 0.25 | 0.30 | 0.28 |
| Foam depth width | 0.075 m | 0.10 m | 0.075 m |
| Foam amount | 0.86 | 0.65 | 0.72 |
| Refraction | 0.0028 | 0.0020 | 0.0018 |

Presets are starting points; illumination, seabed material and real depth affect their appearance. Caustics use separate receiver materials and do not change when swapping water presets.

## Underwater caustic receivers

Duplicate Sand_Caustics or Rock_Caustics and assign it to opaque geometry. Surface Color/Texture and World Texture Scale control the base surface. Caustic Pattern is the supplied linear 256-square mipmapped R8 texture. Caustic World Scale defaults to 0.10 repeats per world metre; lower is larger. Movement defaults to 0.008. Strength defaults to 0.25 for sand and 0.18 for rock; zero disables the projected light. Depth Fade defaults to 6 m.

**Water Level must match the water's world Y**, initially zero. Light fades below that level with depth, receiver orientation and main-light shadow; surfaces above water receive none. Diagnostic Caustics Only isolates the receiver illumination. The pattern remains on the receiver if the water renderer is hidden: this is projected stylized lighting, not surface specular noise or physical focusing.

## Cost and geometry

The customer prefab is 32 m with 16,641 vertices / 32,768 triangles. Technical Water_Test uses a dense-centred 320 m mesh with 66,049 vertices / 131,072 triangles. The lightweight capability hook sets flags once per rendered camera. All effect movement is shader-driven; there is no per-frame material instantiation, mesh generation or scene search in runtime package code. Depth/opaque copies, transparent overdraw and caustic receivers still cost GPU time. Profile your target hardware before choosing coverage/resolution.

## Depth-copy timing — required URP renderer setup

On the active **Universal Renderer Data** asset, set **Copy Depth Mode → After Opaques**. The transparent water needs opaque geometry depth before it draws. A fresh URP 14 renderer can default to After Transparents, which is too late and can produce uniform deep water or missing foam even when the camera's Depth Texture override is On. Camera Depth/Opaque requests alone are insufficient in that configuration.

This is a shared renderer setting: review/approve the change in your own project. Import, runtime code and the selected-camera helper do not alter it. Included scene cameras request Depth/Opaque textures locally. The independent validation project explicitly used After Opaques; the existing development project's renderer settings were not changed. The runtime detector checks camera requests, not depth-copy timing.
