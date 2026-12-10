# Stylized Pirate Shipwrecks & Coastal Debris: Free Sample (v1.0)

**12 free assets** from the Stylized Pirate Shipwrecks & Coastal Debris pack. It's hand-painted, low-poly wreckage for pirate, adventure and survival games, at real-world scale, with Godot-ready GLBs plus FBX and .blend.

| Category | Sample assets |
|---|---|
| Shipwrecks/Modular | Wreck_Hull_Fragment_Beach_01, Wreck_Mast_Fallen_01 |
| Small Boats | Boat_Rowboat_Damaged_01 |
| Coastal Debris | Debris_Barrel_Intact_01, Debris_Crate_Damaged_01, Debris_Planks_Cluster_01, Debris_RopeCoil_Flat_01, Debris_FishingNet_Torn_01, Debris_Bottles_Cluster_01 |
| Nautical Wreckage | Wreckage_Anchor_Rusted_01, Wreckage_Lantern_Damaged_01, Wreckage_ShipWheel_Damaged_01 |

## The full pack
The **full pack has 125 assets**:
- 49 modular wreck pieces: hull sections, ribs, decks, masts, spars, sails, rigging and crow's nests;
- 3 ready-made shipwrecks: beached, shallow-water and cliffside;
- 9 small boats;
- 39 coastal debris props;
- 25 pieces of nautical wreckage: anchors, cannons, wheels, bells, lanterns and chart tables.

It also includes a placement manifest for procedural scattering.

## What's included
| Folder | Contents |
|---|---|
| `Models/<Category>/` | One GLB per asset. Textures are shared through `Textures/Atlases/`. |
| `FBX/<Category>/` | One FBX per asset, using the same atlases. |
| `Blender/Shipwrecks_Coastal_Debris_FreeSample.blend` | The sample assets (Blender 5.2) |
| `Textures/Atlases/` | The 2 shared atlases (2048²). They're the same atlases the full pack uses. |
| `Metadata/assets.json` | Placement data for the sample assets: zones, slope, spacing, collision and MultiMesh hints |
| `Previews/` | The sample board and the cover |

## Quick start
- **Keep the folder layout.** The GLBs and FBXs find the atlases by relative path.
- **Godot 4:** copy the folder into your project. Default import settings work.
- **Unity:**
  - Copy the folder into `Assets/` and use the FBX files, or import the GLBs with glTFast.
  - Set the cloth material (the fishing net) to **Render Face: Both**.
- **Unreal:** import the FBX files with *Import Textures* on, and tick **Two Sided** on the cloth material.
- **Conventions:**
  - Metres, real-world size.
  - +Y up in GLB and FBX.
  - Origins sit at the ground placement point.
  - All materials are opaque.

Made by Zenthrall Games.
