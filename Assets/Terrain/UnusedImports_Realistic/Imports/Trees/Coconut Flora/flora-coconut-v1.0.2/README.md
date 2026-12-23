# Peak&Tower Flora Coconut Palm

Coconut Palm (*Cocos nucifera*) is a Blender Asset Library.
Plant dimensions use metres.

## Install

1. Extract the entire download to a folder you can keep.
2. In Blender, open **Edit → Preferences → File Paths → Asset Libraries**.
   Add the extracted `Libraries/cocos_nucifera` folder.
3. Open the Asset Browser, select the library, browse Hero or Proxy,
   and drag an asset into your scene.

Keep the library blend and catalog file together. Choose Append as the import method
to work with local copies of the meshes and materials.

## Choose a specimen

- 48 editable collections in one Blender Asset Library.
- Eight stages span Seedling, Growing, Mature, Flowering, Fruiting, Old, Dying and Dead.
- 3 individual shapes per stage in Hero and Proxy tiers. Use the same variant number to match specimens across stages.
- Hero meshes use 1,998–265,488 triangles per collection. Proxy meshes use 378–12,008.
- Mature Hero specimens stand 11.8–12.2 m tall and span 8.74–9.7 m at native scale.
- Node-based materials, embedded previews and searchable catalogs. Tested in Blender 5.3.0.

`Libraries/cocos_nucifera/asset-manifest.json` lists the stage, tier, variant,
height, width and triangle count of every collection.

See `LICENSE.txt` for the usage terms.
For help with the files, email flora@peakandtower.io.

## FBX, OBJ and glTF

`Exchange/` holds one plant of the library, Coconut Palm · Mature · Hero 01, baked for
software that cannot read a Blender library: `cocos_nucifera_mature.fbx`, `cocos_nucifera_mature.obj` with
`cocos_nucifera_mature.mtl`, and `cocos_nucifera_mature.gltf` with `cocos_nucifera_mature.bin`. All three use the PBR maps in
`Exchange/textures/`, PNGs named by relative path, so keep the folder together.
Sizes are in metres with Y up. In the FBX and glTF, one empty named `cocos_nucifera_mature` holds
every part.

It is one plant, not the library's 48 assets: its meshes are static and its
materials baked. Translucency, the back of a leaf and anything below the ground are
left out, and leaves share a few baked patterns rather than each having its own.
