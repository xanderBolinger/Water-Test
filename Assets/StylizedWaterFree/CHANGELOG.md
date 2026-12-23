# Release Notes — v1.0.0

Initial Free Edition release, v1.0.0, prepared 2026-11-22.

Included: URP water with depth-aware color/transmission, gentle vertex waves, two animated normal layers, distance-softened detail, Fresnel sky approximation, sun highlights, broken animated intersection foam and guarded screen-space refraction. Separate sand/rock receiver materials supply stylized caustics.

Customer assets: reusable horizontal water prefab; Tropical Lagoon, Calm Blue Ocean and Clear Shallow Water material presets; grouped material controls/tooltips; camera setup/placement helpers; minimal Quick Start, technical Water Test and tropical showcase scenes; reusable tropical environment assets; offline guides and limitations.

Models are supplied as editable COLLADA sources with required import-time attribute and displacement-bound preservation. Textures use lossless PNG sources. The showcase volume profile is retained as a native URP asset. Per-camera rendering capability checks select the appropriate depth/color fallback without changing shared settings.

Verified baseline: Unity 2022.3.62f1, URP 14.0.12, Universal 3D Base camera, Windows DX11, Gamma. Full quality needs camera depth/opaque textures and Copy Depth After Opaques. Not included: planar/scene reflections, underwater rendering, physics/buoyancy, wakes or rivers. See Documentation/KnownLimitations.md before use in another configuration.
