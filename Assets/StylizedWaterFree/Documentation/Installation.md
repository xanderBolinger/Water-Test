# Installation & URP Requirements

## Supported baseline

The observed test configuration is Unity **2022.3.62f1**, Universal Render Pipeline **14.0.12**, Universal 3D Renderer, Windows **Direct3D 11**, Gamma color space. Unity 2022.3 LTS / URP 14.x is the intended compatibility family. Other patch pairs, Linear color space, platforms and graphics APIs require separate verification.

Built-in, HDRP, the 2D Renderer, overlay-camera integration and underwater camera rendering are unsupported. The archive declares URP 14.0.12 and the built-in Unity Audio module used by demo camera AudioListeners and setup helpers. Unity resolves these dependencies; this asset does not convert the project's pipeline or change shared settings. Start with a compatible URP project.

## Install into a supported project

1. Back up or commit the destination project. Confirm its active Graphics and Quality pipeline assignments use URP.
2. Import the supplied `.unitypackage` using **Assets > Import Package > Custom Package**, or import it through Package Manager > My Assets after obtaining it from the Asset Store. Import the complete `Assets/StylizedWaterFree/` payload with its metadata and allow Unity to resolve the declared dependencies. Do not copy another project's Packages or ProjectSettings.
3. Let Unity finish importing and compiling. Resolve any dependency/assembly errors before opening demos.
4. Open `Scenes/Water_QuickStart.unity` and follow [Quick Start](QuickStart.md).

The only required runtime assembly dependencies are `Unity.RenderPipelines.Core.Runtime` and `Unity.RenderPipelines.Universal.Runtime`, supplied by URP and its normal dependencies. The Editor assembly references the package's Runtime assembly and those two render-pipeline assemblies. No MCP bridge is shipped or required, and no Input System, Cinemachine, paid art or extra renderer feature is needed.

## Required camera configuration

Full-quality depth coloration, foam and guarded refraction need the rendering camera's Depth Texture and Opaque Texture requests enabled. Included cameras have local overrides. Configure your own Base camera explicitly, using its inspector or the selected-camera helper described in Quick Start. No shared settings are changed by import or by the runtime detector.

Without depth, the material uses constant Fallback Depth and disables shoreline foam/refraction. Without opaque color, it uses conventional depth-aware alpha transparency and disables refraction. These fallbacks keep water visible but do not reproduce full-quality clear-water transmission. Depth/opaque copies have a rendering cost; test your target hardware.

Use the [installation checklist](CleanImportChecklist.md) when installing on another machine or project. Other platforms and graphics APIs need separate testing.

## Depth-copy timing — required URP renderer setup

On the active **Universal Renderer Data** asset, set **Copy Depth Mode → After Opaques**. The transparent water needs opaque geometry depth before it draws. A fresh URP 14 renderer can default to After Transparents, which is too late and can produce uniform deep water or missing foam even when the camera's Depth Texture override is On. Camera Depth/Opaque requests alone are insufficient in that configuration.

This is a shared renderer setting: review/approve the change in your own project. Import, runtime code and the selected-camera helper do not alter it. Included scene cameras request Depth/Opaque textures locally. The runtime detector checks camera requests, not depth-copy timing.
