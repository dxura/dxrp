---
title: Objectives
description: Send objective signals from game code, and ship guides, daily and weekly tasks and milestones with an addon.
order: 8
---

The Objectives system (`game/Code/Systems/Objectives/`) runs guided walkthroughs, rotating daily and weekly tasks, and lifetime milestones. It doesn't know about any particular objective. Game code sends **signals** when a player does something, and objectives defined as config data match against them. Players follow their progress in the **Tasks** phone app and on a HUD tracker.

The system is `System` content in the core addon (`Dxura.RP.Game.ObjectiveSystem`). A game mode without it ignores every signal.

## Kinds

| Kind | Behaviour |
| --- | --- |
| `Guide` | Steps done in order, once. It can start by itself on join until finished or skipped (`Join`) or when the player switches to one of its `Jobs` (`JobChange`). Players can start, skip or replay any guide from the Tasks app. The reward is paid only the first time. |
| `Daily` / `Weekly` | Each player gets `DailyCount` / `WeeklyCount` from the pool every period. One pick is always a task anyone can do. Uses the first step only. |
| `Milestone` | A lifetime counter with `Tiers` (e.g. `[10, 100, 1000]`). The reward is paid at each tier. Uses the first step only. |

Picks are worked out from the player, the period and the pool, not stored, so the host and clients agree without syncing them. A rotating task whose `Jobs` don't match any job in the game mode is never picked.

## Sending signals

Call this on the host wherever something worth counting happens:

```csharp
Objectives.Signal( player, "myaddon.fish.caught", 1, ("fish", fish.Id), ("rarity", "rare") );
```

- The amount adds to the step's count. Money signals pass the dollars.
- Tags are matched by a step's `Match` (case-insensitive, `*` is a wildcard).
- It's safe from worker threads and a no-op without the system.
- For something a player could repeat for free, send `Objectives.GuideSignal` instead: it moves guides on but never counts towards dailies, weeklies or milestones.
- Prefix your signals with your addon (`myaddon.`).

Core signals are in `ObjectiveSignals`:

| Signal | Tags |
| --- | --- |
| `door.bought` | |
| `market.bought` | `item`, `type`, `prefab`, `grouping` (once the item is handed over; free items only move guides on) |
| `money.spent` | `reason` (amount = dollars; paid purchases only: market, doors, meth machines, not ATM or transfers) |
| `salary.received` | (not sent for AFK half pay) |
| `job.changed` | `job` |
| `phone.opened`, `phone.app.opened` | `app` (client reported, so they only advance guides) |

The cook addon sends `cook.*` (`CookObjectives`). The meth addon sends `meth.*` (`MethObjectives`), and every lab machine sends `meth.{machine}.{state}` to its owner when its state changes.

## Shipping objectives with an addon

Add an `Objectives` list to your addon's global config class. The system reads that key from every enabled addon:

```csharp
public class MyAddonConfig
{
	public List<ObjectiveDefinition> Objectives { get; set; } =
	[
		ObjectiveDefaults.Single( "myaddon.daily.fish", ObjectiveKind.Daily, "#myaddon.objectives.daily.fish", "phishing", "myaddon.fish.caught", 10, 500, "fisher" ),
		ObjectiveDefaults.Milestone( "myaddon.milestone.fish", "#myaddon.objectives.milestone.fish", "phishing", "myaddon.fish.caught", [10, 100, 1000], 1000, "fisher" )
	];
}
```

With `GlobalConfigType` set in your `.dxaddon`, the editor copies these defaults into `GlobalBaseConfig`, which is what runs and what game modes override. Text is plain or a `#localization` key, and `{0}` is replaced with the count.

A guide step can point at something in the world with a `Target`: the nearest component of a class (subclasses count, it must be an entity or a door), optionally filtered by owner (`Any`, `Nobody`, `Self`). The HUD shows a marker on it. A step's `Input` shows that action's key next to it, e.g. `TabMenu` or `Phone`.

## Operator settings

The system's content config holds the core objectives, `DailyCount`, `WeeklyCount`, `ResetHourUtc`, `RewardMultiplier` and `Disabled` (ids to leave out, addon ones included). Rewards go to the bank.

Progress is saved per player in the store under `dxura:objectives:player:{steamId}`.
