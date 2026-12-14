---
title: Skin
description: Make an equipment skin, ship it as Skin content in an addon, sell it as a store item, and try it in game.
order: 9
---

A skin is a material that players put on their equipment. It goes on the world model, the first-person view model and the weapon when it's dropped. This tutorial makes a "Neon" skin, ships it in an addon and sells it as a store item.

The official skins addon (`addons/official/skins.dxaddon`, with materials under `addons/official/skins/`) is a complete example.

## 1. Make the material

Create a material in your addon's s&box package, for example `skins/neon/skin_neon.vmat`. It has to be in the package, like a prefab, or players' games can't load it. Its file name matters for testing: `/skin` finds a skin by its material's file name, without the `skin_` prefix, so `skin_neon.vmat` is typed as `/skin neon`.

How the material is applied depends on the material:

- **Your own material** is put on the equipment as it is, with its own shader and textures, in place of the equipment's materials. The textures are mapped with the equipment model's own UVs. A tiling pattern works on any model. A texture painted for one model's UVs only looks right on that model (see `PerEquipment` below).
- **The official finishes** (gold, diamond, case hardened, lucky, rusty, banknote) are layered over the equipment's original textures by `shaders/equipment_finish.shader`, so the model's detail shows through. That only happens for those materials' exact paths, so a copy of one of them in your own addon is treated as your own material.

`g_vTexCoordScale` on the material sets how often a tiling texture repeats.

## 2. Add the content entry

Add a content entry to your `.dxaddon` (or on the addon's **Content** tab in the portal):

| Field | Value |
| --- | --- |
| `Type` | `Skin` |
| `Name` | The skin's name, e.g. `Neon`, or a loc key like `#skin.neon.name` (add the phrase to your localization). `/skin` also accepts it. |
| `PrimaryReference` | The material, e.g. `skins/neon/skin_neon.vmat` |
| `BaseConfig` | Where the skin goes (below) |

```json
{
  "Equipment": [],
  "ExcludeEquipment": [],
  "Material": null,
  "Slots": [],
  "PerEquipment": {}
}
```

| Setting | Meaning |
| --- | --- |
| `Equipment` | The equipment it can go on, by **addon content id**: the `Id` of the equipment's content entry, in its `.dxaddon` or on its addon's **Content** tab. Empty means every equipment. |
| `ExcludeEquipment` | Equipment it never goes on, even when `Equipment` is empty. |
| `Material` | A material path that replaces `PrimaryReference`, so a game mode can swap the material without a new addon revision. |
| `Slots` | Which of the equipment's own materials to replace, by file name without extension (e.g. `usp_body`); open the model in the Model Editor to see its materials. Empty replaces all of them. List slots to keep scopes, glass or decals as they are. |
| `PerEquipment` | A different material per equipment addon content id, for textures painted for one model's UVs. |

A skin for one weapon only, painted for its UVs:

```json
{
  "Equipment": ["019f54b2-365e-71b2-b769-12a96f1c1156"],
  "PerEquipment": {
    "019f54b2-365e-71b2-b769-12a96f1c1156": "skins/neon/skin_neon_pistol.vmat"
  }
}
```

The material picked for an equipment is the `PerEquipment` one if there is one, otherwise `Material`, otherwise `PrimaryReference`. A path that doesn't load logs `Skins: material '...' doesn't exist` and leaves the equipment unskinned.

Keep the content's `Id` once it's published: store items and players' saved choices point at it (see [Content Entries](/docs/developers/publishing/content-entries)).

### Equipment with a separate view-model mesh

Most equipment needs nothing extra. If a view model's animated `SkinnedModelRenderer` only drives the animation and the visible mesh is a separate `ModelRenderer`, set that renderer as **Skin Renderer** on the `ViewModel` component, so the skin goes on the mesh players see.

## 3. Try it in game

In the editor, a `.dxaddon` with **Inject In Editor** ticked (the default) is added to the local game mode, so the skin is available straight away. A local session without a server key doesn't check ownership either, so the inventory's **Apply to** works without owning the item.

Hold an equipment it applies to and type:

```
/skin neon
/skin clear
```

`/skin` needs the **Debug Skins** permission (`command.skin`). It puts any of the game mode's skins on the equipment in your hands without owning it, until you get the equipment again (respawn, pickup). Nothing is saved, and the skin isn't left on the weapon when you drop it. Unknown names list the skins that are available.

## 4. Include it in a game mode

Publish the addon revision and add it to the game mode. On the game mode's **Configuration** tab, the skin's settings can be overridden per game mode. **Applies to** and **Exclude** pick equipment by name from the equipment the game mode includes.

## 5. Sell it

Players unlock a skin by owning an item that grants it. In **Inventory**, create an item of type **Skin** and pick the skin content under what it grants (see [Inventory](/docs/operators/addons/inventory)). Then sell the item in the store or the market, or grant it to players directly.

One item unlocks the skin for every equipment it applies to. The item grants the content in every game mode that includes it.

## How players use it

In the inventory, a skin item has **Apply to**. It lists every equipment in the game mode the skin can go on, whether or not the player is carrying it, with **Apply to all** and **Remove from all**. Each equipment has one skin at a time, so picking another skin for it replaces the first. The change shows straight away on what the player carries.

The choice is saved on the player's machine. On join the host checks it against the player's inventory and the game mode, and puts the skin on the equipment it gives them. When the player loses the item (dropped, traded, taken away on the portal), the skin comes off, at the latest on their next respawn.

If the game mode doesn't include the skin, its item shows as unavailable and does nothing.

The inventory and store show the **item's** name and image, not the content's. Set those on the item.

A dropped weapon keeps its skin. Whoever picks it up gets the weapon with that skin, whether or not they own it. A weapon dropped without a skin takes the picker's own choice for that equipment.
