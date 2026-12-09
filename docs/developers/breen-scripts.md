---
title: Breen Scripts
description: Prepare, publish, and test scripted DXRP addons with Breen.
order: 3
---

To ship gameplay code in a DXRP Workshop addon, put Breen scripts (`.csx`) in `Assets/scripts/`. This guide covers projects of type `addon` targeting `dxura.rp` on s&box build `26.12.01`; later builds may support more C# features.

## What goes in the package

The editor can compile C# from `Code/`, but the addon package does not ship that assembly. When moving an existing addon to the Workshop, keep the C# sources for reference and port the behaviour players need to `.csx`.

```text
my-addon/
├── my-addon.sbproj
├── Code/                         # optional C# reference sources
└── Assets/
    ├── scripts/
    │   ├── MyAddonSystem.csx
    │   └── UI/
    │       ├── MyAddonPanel.csx
    │       └── MyAddonPanel.csx.scss
    └── addons/myorg/my-addon/
        └── my-addon.dxaddon
```

The `.dxaddon` describes the addon's configuration and content. If your script looks up that configuration by GUID, use the definition's `AddonId`.

The [DXRP SDK](https://github.com/dxura/dxrp/tree/main/sdk) is a working example, with one script per kind in `Assets/scripts/`: a service, a chat command, a configurable system, an entity, a tab menu page and a phone app. Scripts can't declare a namespace, so its type names start with `Example` to stay unique. Do the same with your addon's name.

## Porting C# to Breen

DXRP's C# tutorials show which game APIs to call. When adapting an example, start with one command or service and run it before porting the rest. Two differences matter:

- **At load time**, Breen rejects some C# syntax, including namespace declarations, `using` aliases and `await` inside `try`/`catch`. A script class also can't derive from a generic type over another script type, such as `BaseSystem<MyConfig>`: see [System entries](/docs/developers/publishing/content-entries#system-entries) for the workaround. For mutable state shared by several scripts, put the fields on an instance and keep a `static readonly` reference to it.
- **At runtime**, a script can load successfully and still fail when an action calls a member. For example, `foreach` over a dictionary produced a `KeyValuePair` whose `.Value` Breen could not read. If you already know the key, use `dictionary[key]` directly.

Three C# habits from the tutorials fail at runtime in a script:

- **Extension methods from the game.** Breen binds the `player.Method()` form only for s&box's own helpers, such as `IsValid()`. Call DXRP's as static methods: `PlayerExtensions.ChatInfo( player, "Saved" )`, not `player.ChatInfo( "Saved" )`.
- **`.Current` on a game singleton.** `Governance.Current`, `Chat.Current` and the others are inherited from a generic base that scripts can't reach. Get the component from the scene instead: `player.Scene.Get<Governance>()`.
- **`Application`.** Scripts can't read it. To skip client-only work on a dedicated server, compare with `Player.Local`, which is null there.

For example, to charge a player's bank and send the town's sales tax to the treasury:

```csharp
if ( !await player.ChargeHost( price, "Lemonade", true ) )
{
    PlayerExtensions.ChatError( player, "Not enough money in your bank." );
    return;
}

var town = player.Scene.Get<Governance>();
if ( Config.Current.Game.GovernanceTaxEnabled && town.IsValid() && !town.IsExemptFromTax( player ) )
{
    var tax = (uint)(price * town.TaxRate);
    if ( tax > 0 )
    {
        town.AddToGovernmentBalance( tax );
    }
}
```

For a scripted UI, build the panel in code with `PanelComponent` and put its `.csx.scss` stylesheet beside the script. A listen host is both a server and a player: if you create the panel only when `!Networking.IsHost`, remote clients can see it but the host cannot.

If you're migrating [Store data](/docs/developers/systems/persistence), keep the existing keys and test that the script can read a record written by the old version. For example, an addon kept its JSON format but used a Store write without an expiry because the `DateTimeOffset` argument was unavailable. That changed how long new records were kept, even though old records still loaded.

## Test before release

1. [Run DXRP in the editor](/docs/developers/creating-addons#step-7-test-locally) and try the feature as the local player. The offline Store resets when the session stops.
2. Open the publish preview. Look for each `.csx`, its stylesheet and any fonts, images or sounds the UI loads by path. Add missing files to the publishing rules before uploading.
3. [Attach the revision to a test game mode](/docs/developers/publishing/publishing-addons) and join the server from a clean client. Repeat the same action there with the portal configuration. If it saves data, reconnect after a server restart and check the result.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| Works locally but not on the server | Find the mounted version in the server log. Did that version include the script? |
| `Function ... is unavailable` or `GetMember ... is unavailable` | Check that the named method exists in the shipped script or that Breen exposes the member on the type named in the error. |
| `Call '...' is unavailable on <Type> for these arguments` | If the method is a DXRP extension method, call it on its static class with the object as first argument. |
| `GetMember 'Current' is unavailable on <Type>` | Get the singleton from the scene: `Scene.Get<Type>()`. |
| `Name '...' is unavailable in this script module` | Scripts can't use that type, such as `Application`. Find another member that gives the same answer. |
| A command runs but no UI appears | Check that the panel is created with a valid scene on the machine displaying it. |
| One type is declared twice after manual loading | Compare the two paths in the error. Use the same lowercase, project-relative path as the resource loader. |
