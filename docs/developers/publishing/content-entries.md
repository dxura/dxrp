---
title: Content Entries
description: Expose addon entities, equipment, systems, and fixtures to game modes with stable references and configuration.
order: 2
---

A content entry is the portal definition that exposes one addon capability to a game mode. It connects display metadata and a stable ID to a prefab or component, optional defaults, and operator-controlled mappings.

Content is a contract between your revision and every game mode that consumes it:

```
Addon
└── Revision
    └── Content entry (author definition)
        └── Game-mode content mapping (operator selection/config)
            └── Runtime consumer
```

Mounting the addon’s s&box package makes code and assets available. It does not select an entry, place an entity, put equipment in a job, or enable a system.

## Content types

| Type | Use it for | Primary reference |
| --- | --- | --- |
| `Entity` | A placeable/spawnable world object derived from `BaseEntity` | World prefab |
| `Equipment` | An item players can equip, deploy, drop, or receive in a loadout | Equipment world prefab |
| `System` | A configurable addon component attached when content is enabled | Component type name |
| `Fixture` | A persistent prefab placed and managed with the placement tool | Fixture prefab |
| `App` | A phone app: a `PhoneApp` subclass with `[PhoneApp( id, ... )]` | The app's id |
| `Emote` | An emote animation players can play; unlocked by Emote items that grant it | Animation sequence name |
| `Vehicle` | Reserved; not used by the game yet | Vehicle prefab |
| `Skin` | A material players put on equipment; unlocked by Skin items that grant it | Material (`.vmat`) |

Equipment can use a secondary reference for its first-person view-model prefab. Systems use a C# type name instead of a prefab path. Fixtures require a `.prefab` primary reference.

Only apps a game mode includes are on the phone; there is no app whitelist or blacklist. Each included app has a game-mode **price** and an **installed by default** switch. Apps not installed by default will be got from the app store (not built yet), so for now they don't appear.

An emote's base config holds its playback settings, which game modes can override:

```json
{ "Repeat": false, "Duration": 3, "HoldLastFrame": false, "CancelOnMove": true }
```

A skin's base config says where it goes. Game modes can override any of it, for example to swap the material or narrow the equipment:

```json
{ "Equipment": [], "ExcludeEquipment": [], "Material": null, "Slots": [], "PerEquipment": {} }
```

- `Equipment`: the equipment it applies to, by addon content id. Empty means every equipment.
- `ExcludeEquipment`: equipment it never applies to, by addon content id.
- `Material`: a material path that replaces the primary reference.
- `Slots`: the equipment's own materials to replace, by file name without extension. Empty replaces all of them; list slots to keep scopes or glass untouched.
- `PerEquipment`: a material per equipment addon content id, for textures made for one model's UVs.

Players choose a skin per equipment from the inventory (**Apply to**). The choice is saved on their machine, checked by the host against their inventory on join, and shown on the world model, view model and dropped weapon. See the [Skin tutorial](/docs/developers/tutorials/skin).

## Stable IDs and references

The portal assigns an ID to a new content entry when the first draft is saved. The addon editor carries that ID into later revisions. Preserve it when editing an existing capability; deleting and recreating the entry creates a different content identity and can leave game modes with an unassigned mapping.

Treat all of these as stable API:

- the content entry ID;
- the `Primary Reference` and `Secondary Reference`;
- the content type;
- config key names; and
- the display name when an operator uses it to identify a mapping.

The primary reference is relative to the **published asset-package root**. If the package contains:

```
entities/kickable-ball/kickable-ball.prefab
```

enter exactly:

```
entities/kickable-ball/kickable-ball.prefab
```

Do not prepend `Assets`, `addons`, `Code`, a network identifier, or the DXRP addon identifier. The same rule applies to an equipment view-model path.

Use the path as it exists inside the published s&box package. The easiest way to keep entries and paths in sync is to author them in your `.dxaddon` definition and use **Import Definition** on the addon page (see [Creating an Addon](/docs/developers/creating-addons#the-addon-definition-dxaddon)).

## System entries

System entries reference the component by its type's full name. A [Breen script](/docs/developers/breen-scripts) can't declare a namespace, so that is the class name alone, such as `EconomySystem`: give it a prefix unique to your addon. Code compiled into the game uses the namespace-qualified name, such as `MyAddon.Systems.EconomySystem`. A content-managed system is created when its entry is enabled and the package is mounted, and removed when it is disabled.

Derive from `BaseSystem<TConfig>` to receive merged content config:

```csharp
public sealed class EconomySystem : BaseSystem<EconomyConfig>
{
    protected override void OnConfigChanged()
    {
        Log.Info( $"Economy multiplier: {Config.Multiplier}" );
    }
}
```

A Breen script can't derive from `BaseSystem<TConfig>` when `TConfig` is declared in a script. Derive from `BaseSystem` and read the config when the system is configured:

```csharp
public sealed class MyAddonEconomySystem : BaseSystem
{
    public MyAddonEconomyConfig Config { get; private set; } = new MyAddonEconomyConfig();

    protected override void OnSystemConfigured()
    {
        Config = Context.GetConfig<MyAddonEconomyConfig>();
        Log.Info( $"Economy multiplier: {Config.Multiplier}" );
    }
}
```

`Context` exposes the content and addon identities. Addon-wide configuration is separate and should use the stable addon ID:

```csharp
var config = Config.Current.Addon<MyAddonConfig>( MyAddonId );
```

Do not put `[AddonService]` on a content-managed system. `[AddonService]` components are attached independently of the game-mode content selection, so using both mechanisms can create duplicate lifecycle ownership.

## Fixture entries

Fixture entries require a prefab primary reference. DXRP clones the prefab, resolves content config against it, and persists the placed transform in fixture state. Identity is not stored on the spawned object — the content id and config override are passed directly to whatever component on the prefab implements `IFixture`.

When the resolved content config contains values, the placement tool can show an editor prefilled with those values. Placement changes are stored with that fixture and applied after the content base and game-mode config layers.

See the [Fixture](/docs/developers/tutorials/fixture) tutorial for the component, prefab, and config-resolution requirements.

## Entry fields

| Field | Guidance |
| --- | --- |
| **Name** | Human-readable name; keep it recognisable across revisions |
| **Description** | Explain what an operator gets and any dependencies |
| **Type** | `Entity`, `Equipment`, `System`, `Fixture`, `App`, `Emote`, `Vehicle`, or `Skin`; do not change this casually |
| **Primary Reference** | Prefab path, system component type name, or a skin's material path |
| **Secondary Reference** | Optional equipment view-model prefab |
| **Grouping** | Optional category used by consuming UIs |
| **Icon Path** | Optional menu icon path |
| **World Model / Scale** | Optional presentation override |
| **Base Config** | Valid JSON defaults for the component |

## Add an entry to a revision

While editing a draft revision:

1. open **Content** and select **Add Content**;
2. choose the type;
3. enter the name and operator-facing description;
4. set the exact primary and optional secondary references;
5. add valid base config when the component reads one;
6. save the draft; and
7. attach the draft to a test game mode and select the entry.

The entry is revision-specific. A new revision can add, update, or remove entries, but preserve IDs for existing capabilities and explain any migration in the changelog.

## What operators control

After attaching the addon, an operator can:

- choose which entries the game mode includes;
- override the display label and selection-specific config where supported;
- place equipment into jobs and market items;
- place entities in the game mode’s entity list;
- place and manage fixtures; and
- enable a system without changing the author’s package.

Your addon should not assume that every entry is enabled, purchasable, assigned to a job, or available on every server.

## Updating safely

Before publishing a revision:

- keep the existing entry ID when editing an existing feature;
- keep prefab paths stable or ship a migration;
- add config keys with safe defaults instead of renaming existing keys;
- do not silently change the entry type;
- keep content IDs stable in your `.dxaddon` so imports don't create new entries; and
- test a game mode upgrade from the previous revision.

If a content reference changes, expect operators to review **View Changes**, remap the affected content, and resave their game mode. Tell them exactly what changed in the revision changelog.

Next, read [Configuration](/docs/developers/systems/config-resolution) to make `BaseConfig` useful without hard-coding operator choices.
