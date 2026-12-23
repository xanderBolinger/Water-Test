# Quick Start — Stylized Water Free

## Open the demo

1. Use Unity **2022.3.62f1 / URP 14.0.12**, with a **Universal 3D Renderer**. Import the complete StylizedWaterFree folder and its metadata; wait for compilation.
2. Select the active **Universal Renderer Data** asset and check **Copy Depth Mode → After Opaques**. Transparent water needs depth before it draws. A new URP renderer may default to After Transparents. This shared setting needs the project owner's approval; our tools never change it automatically.
3. Save your work, open `Scenes/Water_QuickStart.unity`, then press Play. Its camera already requests **Depth Texture** and **Opaque Texture** locally.
4. Use `Tools > Stylized Water Free > Quick Start Preset` to compare **Tropical Lagoon**, **Calm Blue Ocean** and **Clear Shallow Water**. Expect readable sand/rocks, gentle motion and broken shoreline foam.

For the visual demo open Tropical_Island_Showcase. For technical camera comparisons open Water_Test. The package needs no MCP connection or AI service.

## Add water to your scene

1. Drag `Prefabs/Water/Stylized_Water.prefab` into the Hierarchy, or use `Tools > Stylized Water Free > Add Water To Active Scene` (supports Undo).
2. Move it to your water height. Keep it horizontal with positive scale. It covers 32 × 32 metres; scale X/Z for a larger area. Ocean_Surface provides the larger adaptive ocean mesh. Large stretching eventually reduces wave subdivision quality.
3. Select your rendering Base camera and set Depth Texture and Opaque Texture to On. The undoable `Tools > Stylized Water Free > Enable Depth And Color On Selected Camera` action does this for only the selected camera. Also confirm the renderer's After Opaques depth-copy setting above.
4. Put opaque ground/rocks below the surface and add a directional light. Assign a preset from `Materials/Water/`. Duplicate the preset before editing it, so other surfaces keep their appearance.
5. Save, reopen and check Game view. The prefab does not generate a seabed, light, camera, collider or physics simulation.

## Change its appearance

Hover material labels for tooltips. Begin with **Shallow Color**, **Deep Color**, **Water Density**, **Wave Height**, **Ripple Strength** and **Foam Amount**. Lower density reveals more seabed. Higher roughness softens sun highlights. Foam width measures vertical water/geometry depth difference, so flatter beaches make wider horizontal foam bands.

| Preset | Starting look |
| --- | --- |
| Tropical Lagoon | Balanced turquoise over warm sand |
| Calm Blue Ocean | Cooler blue, stronger absorption, subdued motion |
| Clear Shallow Water | Lower density, restrained waves and distortion |

Material asset edits can persist after Play Mode. Changes made only to the demo renderer during Play Mode revert on Stop. Preset menu actions operate only on the Quick Start scene's single water renderer; assign materials directly in other scenes.

## Underwater caustics

Duplicate `Materials/Environment/Sand_Caustics.mat` or `Rock_Caustics.mat`, assign it to your opaque ground/rocks, and set **Water Level** to the water's world Y. Adjust Caustic Strength, World Scale, Movement and Depth Fade on that receiver material. Other shaders do not receive caustics automatically. Different water heights need separate receiver materials.

Keep the supplied Editor model importer and bounds manifest when importing/reimporting models; they preserve original foliage attributes and water displacement bounds. Ordinary use requires no model editing or environment-generation command.

If water looks uniformly deep or foam is absent, first check renderer **After Opaques** timing, camera Depth/Opaque requests, real geometry depth and Diagnostic View = Off. See [Troubleshooting](Troubleshooting.md), [Material Controls](ShaderControls.md), [Installation](Installation.md) and [Known Limitations](KnownLimitations.md).
