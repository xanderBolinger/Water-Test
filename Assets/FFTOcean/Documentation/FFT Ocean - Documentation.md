# FFT Ocean for URP

A GPU ocean built on the Tessendorf FFT method. Waves come from a wind-driven Phillips spectrum, are transformed on the GPU every frame with compute shaders, and are drawn as a displaced mesh that reaches the horizon. Three wave layers (swell, detail and micro ripples) keep the surface sharp from close up to high altitude. Shading includes sky reflections, fresnel, subsurface scatter, sun glitter, whitecap foam, contact foam around objects and foam wakes.

## Requirements

- Unity 6 (6000.0) or newer
- Universal Render Pipeline 17 or newer
- A platform with compute shader support (Windows DX11/DX12, macOS Metal, Vulkan, consoles)
- For contact foam: **Depth Texture** enabled on the URP asset

## Quick Start

1. Open `FFTOcean/Demo/Scenes/FFT Ocean Demo` and press Play.
2. To add an ocean to your own scene, drag `FFTOcean/Runtime/Prefabs/FFT Ocean` into the scene, or:
   1. Create an empty GameObject.
   2. Add **FFT Ocean > Ocean FFT**.
   3. Assign the three compute shaders from `FFTOcean/Runtime/Shaders` and the `FFT Ocean/Ocean Surface` shader.
   4. Optionally assign `FFTOcean/Runtime/Materials/Ocean Surface` to customise colours.

## Demo Controls

| Input | Action |
| --- | --- |
| Space | Toggle between cinematic orbit and free fly |
| Right mouse | Look around (free fly) |
| W A S D | Move (free fly) |
| Q / E | Down / up |
| Left Shift | Move faster |

## Ocean FFT Settings

### Simulation Grid (applied on start)

| Setting | Description |
| --- | --- |
| Size | FFT resolution, a power of two. 256 is a good default, 512 for close-up hero shots. |
| Mesh Resolution | Vertices per side of the centre tile. |
| World Size | Width of one tile in metres. Keep it equal to Patch Length. |

### Waves (live)

| Setting | Description |
| --- | --- |
| Wind Speed | Higher wind produces longer, taller swell. |
| Wind Angle Degrees | Direction the waves travel. |
| Amplitude | Overall wave energy. |
| Patch Length | Physical size of the simulated patch. |
| Gravity | Changes wave speed and dispersion. |
| Wave Speed | Playback speed of the simulation. |

### Detail Waves (live)

| Setting | Description |
| --- | --- |
| Detail Waves | Adds a second, smaller wave layer that moves the mesh. Removes visible tiling and adds chop. |
| Detail Tiling | How many detail patches fit inside one main patch. |
| Detail Strength | Height of the detail layer. |
| Micro Waves | Adds a third layer of tiny ripples used for lighting only. This is what keeps the surface crisp close to the camera. |
| Micro Tiling | How many micro patches fit inside one detail patch. |
| Micro Strength | Strength of the micro ripples. |

### Surface (live)

| Setting | Description |
| --- | --- |
| Displacement Scale | Multiplies wave height and sideways motion. |
| Choppiness | Sharpens crests. Values up to about 1 avoid the surface folding over itself. |

### Foam (live)

| Setting | Description |
| --- | --- |
| Foam Threshold | How compressed the surface must be before foam appears. |
| Foam Grow Rate / Decay Rate | How fast whitecaps build and fade. |
| Foam Cutoff | Hides very faint foam. |
| Foam Noise Scale / Softness / Residue | Bubble pattern, edge softness and the thin film left behind. |
| Foam Color | Tint of all foam. |

### Object Interaction

| Setting | Description |
| --- | --- |
| Contact Foam Width / Strength | Foam ring where geometry pierces the water. Needs the URP Depth Texture. |
| Wake Fade Rate | How quickly foam left by Ocean Foam Emitters fades. Lower values leave longer trails. |
| Max Foam Emitters | How many Ocean Foam Emitters are processed per frame. |

### Wide Ocean

| Setting | Description |
| --- | --- |
| Tile Rings | Rings of tiles drawn around the centre tile. 4 gives a 9 x 9 grid, which is 1.8 km at the default tile size. |
| Min Tile Resolution | Lowest mesh resolution used by distant rings. |
| Tile Skirt Depth | Hides seams between tiles of different detail. |
| Horizon Distance | Distance of the flat outer ring that carries the ocean to the horizon. Keep it below the camera far clip plane. |
| Bounds Padding | Prevents displaced waves being culled at the screen edge. |
| Follow Camera | Keeps the ocean centred under the camera, snapping by whole tiles so the waves never jump. |
| Target Camera | The camera to follow. Uses the main camera when empty. |

## Ocean Foam Emitter

Add **FFT Ocean > Ocean Foam Emitter** to any object that should leave foam on the water, such as boats, swimmers or debris. It is picked up automatically. Emitter foam is drawn inside the centre tile around the ocean origin, so it never repeats across the wider ocean.

| Setting | Description |
| --- | --- |
| Radius | Size of the foam patch in metres. |
| Idle Strength | Foam while the object is still. |
| Speed Strength | Extra foam while moving. This draws the wake. |
| Max Speed | Speed at which Speed Strength is fully applied. |
| Vertical Range | How far from the water level the object still affects the surface. |
| Speed Radius Gain | Widens the trail at speed. |

## Surface Material

Assign a material using `FFT Ocean/Ocean Surface` to the **Surface Material** field to control:

- **Water colour**: Deep Water, Scatter, Scatter Strength, Ambient Strength
- **Reflections**: Reflection Strength, Reflection Tint, Fresnel Power, Roughness
- **Ripples**: Detail Normal Strength, Micro Normal Strength
- **Sun**: Glint Colour, Glint Sharpness, Glint Intensity, Sun Glow (lower sharpness and higher glow give a wider glitter path)
- **Foam**: Foam Colour, Cutoff, Bubble Scale, Edge Softness, Residue, Contact Foam Width and Strength

The component copies this material at runtime, so the asset on disk is never modified.

## Sky Reflections

The water reflects the active reflection probe, falling back to the skybox. For a sky that changes at runtime, add a realtime Reflection Probe set to refresh every frame with an empty culling mask, as in the demo scene. For a static sky, a baked probe or the default skybox reflection is enough.

## Scripting

```csharp
using FFTOcean;

OceanFFT ocean = FindFirstObjectByType<OceanFFT>();
ocean.windSpeed = 30f;
ocean.windAngleDegrees = 45f;
ocean.choppiness = 0.7f;
```

The simulated maps are available through `HeightTexture`, `DisplacementXTexture`, `DisplacementZTexture`, `SlopeTexture`, `DetailSlopeTexture` and `FoamTexture` for use in your own shaders. `RuntimeMaterial` returns the material instance used for rendering.

## Performance

Each wave layer runs 3 inverse FFTs per frame (height and two displacement maps), so all three layers run 9 at the chosen Size, plus foam. At Size 256 this costs well under a millisecond on a mid-range desktop GPU. For lower-end hardware with compute support, set Size to 128, turn off Micro Waves and use 2 or 3 Tile Rings.

## Troubleshooting

- **Pink water**: the project is not using URP, or the URP asset is missing from Graphics settings.
- **No contact foam around objects**: enable Depth Texture on the active URP asset.
- **Waves look stretched**: set World Size equal to Patch Length.
- **Ocean disappears at the screen edge**: raise Bounds Padding.
- **Ocean stops before the horizon**: raise the camera far clip plane or lower Horizon Distance.
- **Reflections look flat or grey**: add a Reflection Probe, or check the scene has a skybox.
- **Surface tears on big waves**: lower Choppiness.
