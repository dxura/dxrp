---
title: Runtime Config
description: Change server settings such as the respawn delay from an addon, on top of whatever the server owner configured.
order: 2
---

An addon can change any of the server's settings while the game runs. For example, a city addon could shorten the respawn delay when players pay for a better hospital. Do this through the `RuntimeConfig` on `GameManager`.

Don't assign to `Config.Current.Game` directly. That changes only the host's copy, so clients keep showing the old value, and the next config update wipes it.

Runtime config changes the [server configuration](/docs/developers/systems/config-resolution#two-configuration-systems). It doesn't change addon or content config.

## Example

```csharp
public sealed class HospitalSystem : BaseSystem
{
    // Call on the host when the level changes, and once on start with the saved level.
    private void ApplyHospitalLevel( int level )
    {
        var runtime = Scene.Get<GameManager>().RuntimeConfig;

        if ( level == 0 )
        {
            runtime.Clear( this, nameof( GameConfig.RespawnTime ) );
            return;
        }

        var multiplier = 1f - 0.15f * level;
        runtime.Modify<float>( this, nameof( GameConfig.RespawnTime ), seconds => seconds * multiplier );
    }
}
```

`GameManager.Instance.RuntimeConfig` also works in C#, but [Breen scripts](/docs/developers/breen-scripts) can't reach `Instance`.

With a 30 second respawn delay, level 1 makes it 26 seconds. If the owner then sets 40 in the dashboard, it becomes 34 without the addon doing anything.

## Where it applies

Each layer overrides the one before it:

1. Code defaults
2. Game mode config
3. Server override from the dashboard
4. Runtime config from addons

The result is synced to clients, and [`OnConfigOverride`](/docs/developers/hooks/events/configuration) fires for everyone when it changes. Read the value from `Config.Current.Game` as usual.

## Methods

Everything here is host only. On a client, changes log a warning and do nothing.

| Method | Use |
| --- | --- |
| `Set( owner, key, value, priority )` | Use a fixed value, whatever the owner configured. |
| `Modify<T>( owner, key, modifier, priority )` | Change the configured value, such as 25% less. |
| `Apply( owner, batch => ... )` | Make several changes with one sync. If one is invalid, none apply. |
| `Clear( owner, key )` | Remove your override of one key. |
| `Clear( owner )` | Remove all your overrides. |
| `GetBase<T>( key )` | Read the value before any addon changed it, for text like "30s → 26s". |
| `Entries` | List every override, who set it and its result. |

`Set`, `Modify` and `Apply` return `false` and log the reason if the change is rejected.

```csharp
runtime.Apply( this, batch => batch
    .Set( nameof( GameConfig.RespawnTime ), 60 ) );
```

## Rules

- **Keys:** any setting the server owner can configure, by its `GameConfig` property name. Objects and arrays are replaced as a whole. Some settings are only read once, such as at startup, so changing them later may do nothing.
- **Owner:** pass your own component. It holds one override per key, so a second `Set` or `Modify` replaces the first.
- **Values:** `Set` rejects a value of the wrong type or outside the allowed range. The result of `Modify` is rounded for whole-number settings and clamped to the range.
- **Modifiers:** they run again on every config update, so only calculate and return a value. They receive the configured value, not their own earlier result. If one fails when you add it, the call returns `false` and nothing changes. If it fails on a later config update, it is skipped and logged, and everything else still applies.
- **Frequency:** repeating a `Set` with the same value costs nothing. A `Modify` call always rebuilds the config, so call it when something changes, not on a timer.

### When two addons change the same key

Lower `priority` applies first, then whichever registered first. A `Set` replaces the value so far and a `Modify` changes it. `Set` 60 at priority 0 and a half `Modify` at priority 10 give 30, whichever addon started first. The server logs a warning the first time a key has more than one owner.

## When overrides are removed

- A [System entry](/docs/developers/publishing/content-entries#system-entries) loses its overrides as soon as its addon is disabled in the game mode.
- For any other component, such as an entity, they go within a second of it being destroyed. Call `Clear( this )` in `OnDestroy` to remove them straight away.
- If a lobby's host leaves, the new host starts with no overrides. `OnConfigOverride` fires if that changes the config, so you can apply yours again there.
- Nothing is saved. After a restart, apply your overrides again from your own [saved data](/docs/developers/systems/persistence).

## Troubleshooting

Run `config_runtime` in the host's console to list the overrides.

| Symptom | Check |
| --- | --- |
| `Set` or `Modify` returns `false` | The server log gives the reason, such as an unknown key or a value outside the allowed range. |
| State is `Failing` | The modifier threw or returned an invalid value, or all overrides together are over 60 KB. The log has the error. |
| State is `Inactive` | The current game mode's config doesn't have that key. It applies again if the key comes back. |
| A dashboard setting seems to be ignored | An addon may be overriding it. `config_runtime` shows which one. |
