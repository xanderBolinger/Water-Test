# Stylized Water — Free Edition v1.0

A configurable URP water system with a reusable water prefab, three material presets, a minimal setup scene, a technical water test and a tropical island showcase.

Start with [Quick Start](Documentation/QuickStart.md). The verified configuration is **Unity 2022.3.62f1 / URP 14.0.12 / Universal 3D Base camera / Windows DX11 / Gamma**. Full quality requires **camera Depth and Opaque textures On**, and **Universal Renderer Data > Copy Depth Mode > After Opaques**. Import and runtime code do not configure shared project settings.

The system provides depth-aware color/transmission, gentle vertex waves, two scrolling normal layers, distance-softened detail, Fresnel sky approximation, sun highlights, animated intersection foam and guarded screen-space refraction. Separate opaque receiver materials provide stylized underwater caustics.

Customer assets are under Prefabs/Water and Materials/Water. Models use COLLADA; image sources use lossless PNG. Required import support preserves original vertex attributes and water culling bounds. The URP volume profile remains a native ScriptableObject asset. Code is editable ShaderLab/HLSL and C#; no Shader Graph asset is claimed.

The water surfaces are finite: 32 x 32 metres for the customer prefab and 320 x 320 metres for Ocean_Surface. Keep them horizontal, use positive X/Z scale and keep Y scale at 1. There is no underwater-camera mode, buoyancy, collision or fluid simulation. Reflections approximate sky; refraction is screen-space; caustics require the supplied receiver materials with a matching Water Level. Other graphics APIs, platforms, Linear color space and render pipelines are not verified or advertised as supported.

Read [Installation](Documentation/Installation.md), [Controls](Documentation/ShaderControls.md), [Troubleshooting](Documentation/Troubleshooting.md), [Limitations](Documentation/KnownLimitations.md), [Contents](Documentation/PackageContents.md), [Model Import Support](Documentation/ModelFormatMigration.md), and the [Installation Check](Documentation/CleanImportChecklist.md).

See CHANGELOG.md for release notes, Third-Party Notices.txt for dependency provenance and Documentation/AI_Assistance_Disclosure.md for AI assistance details. The archive declares URP 14.0.12 and Unity's built-in Audio module, used by demo camera AudioListeners and setup helpers. Unity resolves their normal dependencies. No paid external assets, MCP, Input System, Cinemachine, AI service or extra renderer feature is required. All effect animation is shader-driven.
