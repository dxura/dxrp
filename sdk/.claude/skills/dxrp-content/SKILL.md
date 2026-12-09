---
name: dxrp-content
description: Build DXRP addon content as Breen scripts: entities, equipment, systems, fixtures, phone apps, plus code-only services, chat commands and tab menu pages. Use when implementing any new addon feature; covers which base class or interface to use, the prefab it needs, and the .dxaddon entry that exposes it.
---

# Creating DXRP content

Workshop addons don't ship the C# in `Code/`: every feature is a Breen script (`.csx`) in `Assets/scripts/` (and usually a prefab), then, if operators should select it, a content entry in the `.dxaddon` (see the `dxrp-dxaddon` skill). Working examples of each live in this SDK under `Assets/scripts/` and `Assets/`. For the full walkthroughs use the `dxrp-docs` skill on `developers/breen-scripts` and `developers/tutorials/` (the tutorials are C#: port what they show).

## Pick the kind

| Want | Build | Content entry |
| --- | --- | --- |
| Always-on logic, event hooks | `[AddonService]` `Component`, implement `IGameEvents` hooks | None |
| Chat command | Class implementing `ICommand` (`Command`, `Help`, `ExecuteHost`) | None |
| Tab menu page/action | `ITabMenuSectionProvider` registering a `TabMenuSectionDefinition` | None |
| Spawnable world object | `BaseEntity` subclass on a networked prefab | `Entity` |
| Item players hold/use | `InputWeaponComponent` (or other equipment base) on world + view-model prefabs | `Equipment` |
| Operator-toggled, configurable logic | `BaseSystem`, config read in `OnSystemConfigured()` via `Context.GetConfig<TConfig>()` | `System` |
| Persistent object staff place in the world | `Component, IFixture<TConfig>` on a prefab | `Fixture` |
| Phone app | `PhoneApp` subclass built in code, with `[PhoneApp( id, title, icon )]` | `App` |

Everything is discovered by reflection: no registration lists.

## Conventions

- Scripts can't declare a namespace: start every type name with your addon's name (`ExampleTipsSystem`), since all scripts share one global scope. Import what you use: `using Dxura.RP.Game;`, `using Dxura.RP.Game.Addons;` for `[AddonService]`, `using Dxura.RP.Game.UI;` for UI types.
- A prefab finds a script component by its class name (`"__type": "ExampleBouncyBall"`); renaming the class breaks the prefab.
- Prefix every ID you own with the addon identifier: Store keys (`my-addon:visits:`), tab ids (`my-addon.info`), app ids (`my-addon.coin-flip`), cooldown ids.
- Operator-tunable values go in a config class read via `Context.GetConfig<T>()` in `BaseSystem.OnSystemConfigured`, `IFixture<T>.OnFixtureConfigured`, or `BaseEntity.GetConfig<T>()`, with defaults in `BaseConfig`. Not hard-coded, not `[Property]` only.
- Host authority: game state changes on the host (`Networking.IsHost`, `ExecuteHost`). Physics on entities: the local player takes ownership (`GameObject.Network.TakeOwnership()`) before changing a `Rigidbody`.
- After an `await` on a backend call, re-check `IsValid()` before touching components. Breen can't `await GameTask`.
- Breen limits: no `await` inside `try`/`catch`; a static class holds only methods, consts and `static readonly` fields (keep mutable shared state on one instance referenced by a `static readonly` field); don't `foreach` over a dictionary; call DXRP extension methods statically (`PlayerExtensions.ChatInfo( player, msg )`, not `player.ChatInfo( msg )`); game singletons' `.Current` is unreachable, use `Scene.Get<Governance>()`; `Application` is unavailable; a script type can't derive from a generic base over another script type (`BaseSystem<MyConfig>`). See `developers/breen-scripts`.
- Don't use `.UseHitboxes()` on traces; hitboxes are disabled on dedicated servers.
- Don't put `[AddonService]` on a `System` content type; pick one lifecycle owner.

## Prefabs

- Entity root: networked (`NetworkMode` object), `BaseEntity` subclass with `Rigidbody` assigned, a physics collider, a model renderer. Root tags: `entity` (required), `restricted_entity` (owner-only interaction, use for anything valuable), `pocket_item`, `occludable`, `hands_interact`.
- Fixture: needs a `ModelRenderer`/`SkinnedModelRenderer` (or non-trigger collider) for the placement ghost bounds.
- Prefer creating prefabs in the s&box editor. If writing JSON by hand, copy an existing prefab and give every `__guid` a fresh value.

## UI and phone apps

- Scripts can't ship Razor: build panels in code (`AddChild<Label>( "class" )`, `AddEventListener( "onclick", ... )`) and load the stylesheet beside the script with `StyleSheet.Load( "/scripts/ui/<name>.csx.scss" )`, lowercase. Lay out with flex.
- Apps are created when opened, deleted when left; collapsing the phone keeps it. Keep lasting state in a service, not the panel.
- Badges: `PhoneApps.Badges["id"] = () => count;` Status bar: subclass `PhoneStatusIcon` with `AppId`.
- Only appears when the game mode includes the App content with **Installed by default**.

## Done means

1. Scripts load in the editor without errors and the feature is discovered (log line, menu entry, app tile, spawn menu).
2. The `.dxaddon` entry exists with a fresh, stable `Id` and the exact reference.
3. `scripts/*` is in the project's publishing rules (`Resources` in the `.sbproj`), with any stylesheet, image or sound the UI loads by path.
4. Tested locally via editor injection; host and a second client both behave.
