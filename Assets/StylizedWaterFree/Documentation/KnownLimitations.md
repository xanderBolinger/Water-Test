# Known Limitations

- The verified configuration is Unity 2022.3.62f1 / URP 14.0.12 / Windows DX11 / Gamma, with a Universal 3D Base camera. Other APIs/platforms, Linear color space, other version pairs and mobile performance remain **unverified**.
- Full quality requires camera depth and opaque color on a Universal 3D Base camera. The conservative fallback keeps water visible, with reduced depth/foam/refraction quality. Import and runtime code do not configure user cameras or shared pipeline assets automatically.
- Opaque camera color excludes later transparent particles/glass. Refraction cannot sample off-screen/occluded content or solve arbitrary transparency sorting. Avoid overlapping water planes.
- Reflections are a Fresnel-weighted sunny sky approximation, not planar, screen-space or mirrored scene-object reflections. They do not reproduce the showcase panoramic sky exactly.
- Caustics use animated world-XZ projection in supplied opaque receiver shaders below one configurable horizontal water level. They do not automatically affect other materials or simulate physical focusing, dynamic wave-height interaction or complete water occlusion.
- Water is horizontal, single-sided and intended to be viewed from above. Use yaw rotation and positive X/Z resizing; keep Y scale at 1 for the supplied displacement bounds. Arbitrary tilt and negative scale are unsupported. It casts no shadows and has no underwater mode, collider, buoyancy, swimming physics, wakes, interactive ripples or river flow. Visual displacement does not move or collide with other objects.
- Gentle waves and normal detail remain periodic. Distance attenuation reduces visible repetition, not all repetition. Large mesh stretching reduces displacement fidelity. No tessellation is used.
- Caustic receiver lighting is deliberately lightweight: additional-light, lightmap, baked-GI and all URP Lit features are not implemented.
- These are finite surfaces, not an infinite ocean. The 32 m customer surface has 16,641 vertices / 32,768 triangles. The 320 m adaptive evaluation surface has 66,049 vertices / 131,072 triangles and uses 32-bit indices. The showcase shelf is also dense. These are not measured mobile quality presets.
- Runtime motion is shader-driven. The capability detector runs per rendering camera. Editor profiling includes Unity and MCP activity, so it cannot establish package-only allocations or target-device FPS. Screen copies, transparent overdraw and receiver shading have GPU costs.
- The package uses editable ShaderLab/HLSL, not Shader Graph. Independent Windows DX11 rendering checks do not establish other configurations, a device-specific frame-rate budget or exhaustive long-duration behavior.
- The approved showcase is a stylized interpretation of concept art. Simpler graphic foliage, soft sky and some grazing-angle wave regularity remain visible.

## Depth-copy timing — required URP renderer setup

On the active **Universal Renderer Data** asset, set **Copy Depth Mode → After Opaques**. The transparent water needs opaque geometry depth before it draws. A fresh URP 14 renderer can default to After Transparents, which is too late and can produce uniform deep water or missing foam even when the camera's Depth Texture override is On. Camera Depth/Opaque requests alone are insufficient in that configuration.

This is a shared renderer setting: review/approve the change in your own project. Import, runtime code and the selected-camera helper do not alter it. Included scene cameras request Depth/Opaque textures locally. The runtime detector checks camera requests, not depth-copy timing.

