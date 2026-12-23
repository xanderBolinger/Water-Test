# Model and Texture Import Support

The package includes 25 editable COLLADA (.dae) models and five lossless PNG texture sources. Import the complete folder with its metadata and Editor import support.

## Required importer support

Keep Editor/ImportedModelSettings.cs and ImportedModelBounds.json when importing or reimporting the supplied models. They use supported public ModelImporter/Mesh APIs and do not run in player builds.

Unity 2022.3's COLLADA importer discards COLOR alpha and quantizes RGB. The source files therefore carry exact RG/BA values in temporary UV sets 1/2. They also carry original normals in UV sets 3/4 so that zero normals at degenerate frond tips are not silently changed by the importer. The postprocessor restores those original attributes and removes the transfer UV channels. Colored source meshes originally had no UV0; their dummy UV0 is removed too. Ordinary UV0 on water/seabed meshes is preserved.

The bounds manifest restores original culling bounds, including the water grids' 1 m vertical extent for vertex displacement. Removing this importer or arbitrarily replacing the manifest can change foliage motion, shading or water culling. This is import-time attribute preservation, not a new rendering feature or runtime dependency.

Normal PNGs are imported as Normal Maps with linear sampling. Caustics use linear sampling; sand grain uses sRGB. All four retain repeating mipmapped sampling. The existing sky PNG and the URP VolumeProfile ScriptableObject asset were not unnecessarily converted.

## Reusable prefabs

Customer and technical water prefabs remain included. Ocean_Surface pairs the adaptive mesh with Tropical Lagoon. Support prefabs pair the sloping seabed, underwater stone and island sand shelf with their corresponding materials. Existing palm/plant/flower/rock/shell prefabs retain their material assignments. Included scene assets reference the imported models directly or through these prefabs.
