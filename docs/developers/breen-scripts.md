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

## Porting C# to Breen

DXRP's C# tutorials show which game APIs to call. When adapting an example, start with one command or service and run it before porting the rest. Two differences matter:

- **At load time**, Breen rejects some C# syntax, including namespace declarations, `using` aliases and `await` inside `try`/`catch`. For mutable state shared by several scripts, put the fields on an instance and keep a `static readonly` reference to it.
- **At runtime**, a script can load successfully and still fail when an action calls a member. For example, `foreach` over a dictionary produced a `KeyValuePair` whose `.Value` Breen could not read. If you already know the key, use `dictionary[key]` directly.

For a scripted UI, build the panel in code with `PanelComponent` and put its `.csx.scss` stylesheet beside the script. A listen host is both a server and a player: if you create the panel only when `!Networking.IsHost`, remote clients can see it but the host cannot.

If you're migrating [Store data](/docs/developers/systems/persistence), keep the existing keys and test that the script can read a record written by the old version. For example, the Advent Calendar port kept its JSON format but used a Store write without an expiry because the `DateTimeOffset` argument was unavailable. That changed how long new records were kept, even though old records still loaded.

## Test before release

1. [Run DXRP in the editor](/docs/developers/creating-addons#step-7-test-locally) and try the feature as the local player. The offline Store resets when the session stops.
2. Open the publish preview. Look for each `.csx`, its stylesheet and any fonts, images or sounds the UI loads by path. Add missing files to the publishing rules before uploading.
3. [Attach the revision to a test game mode](/docs/developers/publishing/publishing-addons) and join the server from a clean client. Repeat the same action there with the portal configuration. If it saves data, reconnect after a server restart and check the result.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| Works locally but not on the server | Find the mounted version in the server log. Did that version include the script? |
| `Function ... is unavailable` or `GetMember ... is unavailable` | Check that the named method exists in the shipped script or that Breen exposes the member on the type named in the error. |
| A command runs but no UI appears | Check that the panel is created with a valid scene on the machine displaying it. |
| One type is declared twice after manual loading | Compare the two paths in the error. Use the same lowercase, project-relative path as the resource loader. |
