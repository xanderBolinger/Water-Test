# Package Contents

All customer content is inside Assets/StylizedWaterFree/. Required original asset GUIDs and metadata are retained.

| Folder | Included content |
| --- | --- |
| Shaders | Water ShaderLab, shared HLSL, underwater caustic receiver, procedural tropical sky and island surface shader |
| Materials/Water | Tropical Lagoon, Calm Blue Ocean, Clear Shallow Water and the technical test material |
| Materials/Environment | Customer sand/rock caustic templates and technical environment materials |
| Materials/Showcase | Approved art-directed island materials and independent showcase water material |
| Textures | Lossless normal, caustic, sand and existing sky PNG sources with metadata |
| Meshes | Approved-format COLLADA water/seabed/rock models and reusable island geometry |
| Prefabs/Water | Stylized_Water, Ocean_Surface and the retained technical Water_Surface |
| Prefabs/Environment | Reusable tropical art and support geometry paired with materials |
| Scenes | Water_QuickStart, Water_Test and Tropical_Island_Showcase |
| Scripts/Runtime | Runtime assembly definition and per-camera capability detector |
| Editor | Grouped material inspectors, customer setup/placement helpers and required model/image import support |
| Settings/Showcase | The existing URP volume profile and its components, retained as native ScriptableObjects |
| Documentation | Installation, Quick Start, controls, troubleshooting, limitations, installation checklist, model import support and AI/sky provenance |

The customer prefab has no island, camera, light, collider or behavior component. The runtime assembly references Unity Core/Universal Render Pipeline assemblies only. Editor code is excluded from players. No MCP or AI-service connection is required by customers.

Internal reports, publishing checklists, development screenshots, environment-generation/reset utilities, native mesh backups, test harnesses, test binaries, Unity dependency caches and the original concept artwork are excluded. Package Manager dependency metadata declares URP 14.0.12 and the built-in Audio module; their Unity package source code is not bundled in this Assets-folder product.

See ModelFormatMigration.md for required importer support, QuickStart.md for ordinary use and KnownLimitations.md for supported rendering conditions.
