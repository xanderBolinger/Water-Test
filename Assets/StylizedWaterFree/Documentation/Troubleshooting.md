# Troubleshooting

| Symptom | Check / adjustment |
| --- | --- |
| Pink water or receiver | Finish compilation; inspect the Console; confirm active URP 14 and complete package import, including Editor/Runtime assembly definitions and HLSL includes. Built-in/HDRP are unsupported. |
| Flat, uniformly colored water | Check actual geometry depth, the active Base camera's Depth/Opaque overrides and Universal 3D Renderer. Reset Diagnostic View to Off. Scene view may differ from Game view. |
| Seabed is hidden | Lower Water Density, verify the seabed is below the surface and try Clear Shallow Water. Absorption is depth-dependent; there is no uniform opacity slider. |
| No shoreline foam | Enable depth, use opaque intersection geometry, check Foam Amount and modestly increase Intersection Depth Width. Transparent geometry generally does not write the sampled depth. |
| Foam is a thick white outline | Reduce width/amount; increase Width Variation moderately. Width is vertical depth, so very flat beaches create wider horizontal bands. |
| Too much shimmer or distant repetition | Lower Ripple Strength and Sun Highlight Strength, raise Roughness, or bring Distance Fade End closer. This is a lightweight periodic wave system, not an ocean simulation. |
| Excessive rock distortion | Lower Refraction Amount. Keep it subtle; screen-space guards cannot solve every silhouette. |
| No caustics | Assign a supplied receiver material, check its Caustic Pattern, Strength, Water Level and the receiving surface's normal/shadows. Above-water surfaces receive none. |
| Caustics stay at the old height | Update Water Level on your duplicated receiver materials when moving the water surface. There is no automatic height binding. |
| Waves disappear or look angular | Use a sufficiently subdivided horizontal mesh. Do not use a plain four-vertex quad for vertex waves. Avoid negative scale and steep/high waves. |
| Objects/particles sort incorrectly | Opaque color does not contain later transparent objects. Avoid overlapping water planes; change the scene composition/sorting or use a different rendering approach for complex transparency. |
| Preset menu reports no/too many water renderers | It operates only in Water_QuickStart with exactly one active water renderer. In custom scenes assign a material directly. |
| A helper refuses to open a demo | Save or close unsaved scenes first. The helper does not discard your work. |
| Missing menu or material inspector | Verify the Editor assembly compiled and lives in the included Editor folder; inspect assembly errors before rebuilding assets. |

Material asset edits may persist after Play Mode. Duplicate supplied presets before experimentation. Never fix a water issue by silently converting the project's pipeline or changing unrelated project settings.

When reporting a problem include Unity/URP version, graphics API, renderer type, camera texture overrides, affected preset, a Game-view screenshot and relevant Console messages. See [Known Limitations](KnownLimitations.md) for unsupported behavior.

## Depth-copy timing — required URP renderer setup

On the active **Universal Renderer Data** asset, set **Copy Depth Mode → After Opaques**. The transparent water needs opaque geometry depth before it draws. A fresh URP 14 renderer can default to After Transparents, which is too late and can produce uniform deep water or missing foam even when the camera's Depth Texture override is On. Camera Depth/Opaque requests alone are insufficient in that configuration.

This is a shared renderer setting: review/approve the change in your own project. Import, runtime code and the selected-camera helper do not alter it. Included scene cameras request Depth/Opaque textures locally. The independent validation project explicitly used After Opaques; the existing development project's renderer settings were not changed. The runtime detector checks camera requests, not depth-copy timing.
