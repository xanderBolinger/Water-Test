# Installation Verification Checklist

Use this checklist in your destination project after installing or upgrading the package. It is a repeatable customer check, not a certification of other platforms or configurations.

- [ ] Use Unity 2022.3.62f1 / URP 14.0.12, Windows DX11 and Gamma for the verified baseline.
- [ ] Import the complete package and allow Unity to resolve declared dependencies. Wait for compilation.
- [ ] Assign a Universal 3D Renderer to the active Graphics/Quality pipeline. Review any shared-setting changes before applying them.
- [ ] Set Universal Renderer Data > Copy Depth Mode > After Opaques.
- [ ] Set the rendering Base camera's Depth Texture and Opaque Texture to On.
- [ ] Open Water_QuickStart and press Play. Check visible underwater rocks, color transitions, wave movement and intersection foam.
- [ ] Compare Tropical Lagoon, Calm Blue Ocean and Clear Shallow Water using the Quick Start preset menu.
- [ ] Open Tropical_Island_Showcase and Water_Test; check the Console for missing references, scripts or shader errors.
- [ ] In your own scene, add Stylized_Water, move it to the required height and resize X/Z. Keep it horizontal with positive scale and Y scale 1.
- [ ] Assign receiver materials to your opaque seabed/rocks and match their Water Level to the surface's world Y.
- [ ] Save/reopen and test Play Mode. Build/run Windows DX11 when validating a shipping application.
- [ ] Profile your application's resolution, water coverage and target hardware before establishing a performance budget.

For another platform, graphics API, color space or Unity/URP version pair, perform separate validation. See Installation.md, Troubleshooting.md and KnownLimitations.md.
