---
title: Context Menu
description: Add actions to the menu players open by right clicking something in the world.
order: 8
---

Players hold **Alt** to free the mouse, then right click something in the world to see what they can do with it. Anything that offers actions is outlined under the cursor. If there is only one action, right clicking does it straight away, and a hint by the cursor says what it is.

DXRP itself uses the menu for:

| Right click | Actions |
| --- | --- |
| Player | Give money, message, party invite, view profile |
| Player, as government | Fine, wanted or unwanted, warrant |
| Player, as staff | Go to, bring, return, spectate, freeze, warn, kick |
| Shipment you own | Unpack all, combine with nearby ones |
| Dropped weapon | Pack the same ones nearby into a shipment |

Use it for extra actions. The main thing an object does should stay on the use key.

## 1. Choose where the action goes

| You want to add it to | Use |
| --- | --- |
| Your own component | `IWorldContextActions` |
| Something you don't own, such as a core entity | `IWorldContextProvider` |
| Players, in the tab menu as well | `IPlayerActionProvider` with a `WorldIcon` |

## 2. Add an action to your own component

```csharp
using Dxura.RP.Game.UI;

namespace Dxura.RP.Game.Entities;

public sealed class CrateEntity : BaseEntity, IWorldContextActions
{
    IEnumerable<WorldContextAction> IWorldContextActions.GetContextActions( Player player )
    {
        yield return new WorldContextAction
        {
            Label = "#my_addon.crate.open",
            Icon = "unarchive",
            OnExecute = _ => OpenHost()
        };
    }

    [Rpc.Host]
    private void OpenHost()
    {
        var player = GameUtils.GetPlayerByConnectionId( Rpc.CallerId );
        if ( !player.IsValid() || player.IsDead || !ModalInteractionRange.Contains( player, this ) )
        {
            return;
        }

        // Check a cooldown and the crate's own state, then open it.
    }
}
```

`Label` may be plain text or a localisation token. `Icon` is a [Material Icons](https://fonts.google.com/icons) icon name.

The menu only exists on the client, so hiding or greying out an action protects nothing. An `OnExecute` that calls an RPC must check the caller, distance, cooldown and state on the host. See [Security](/docs/developers/systems/security).

## 3. Add an action to something you don't own

Providers are discovered automatically and need a constructor without parameters. A provider is asked about everything under the cursor, so return early for anything it isn't meant for:

```csharp
namespace Dxura.RP.Game.UI;

public sealed class SaluteContextProvider : IWorldContextProvider
{
    public IEnumerable<WorldContextAction> GetContextActions( GameObject target, Player player )
    {
        if ( target.GetComponent<Player>() is not { } other || other == player
            || other.HasStatus( Constants.CloakStatus ) )
        {
            yield break;
        }

        yield return new WorldContextAction
        {
            Label = "#my_addon.salute",
            Icon = "waving_hand",
            Command = "salute",
            CommandArguments = _ => [other.SteamId.ToString()]
        };
    }
}
```

This one runs a [command](/docs/developers/tutorials/command) instead of its own code. Prefer that where you can: the command brings its own permissions and cooldown, and the action is hidden from players who can't use it.

Never offer anything on a cloaked player. An outline or a menu would give them away.

## 4. Add an action for players to both menus

Actions registered through `IPlayerActionProvider` appear on the selected player in the tab menu. Set `WorldIcon` to list one in the context menu as well:

```csharp
namespace Dxura.RP.Game.UI;

public sealed class MyPlayerActionProvider : IPlayerActionProvider
{
    public void RegisterPlayerActions( PlayerActionRegistry registry )
    {
        registry.Register( new PlayerActionDefinition
        {
            Id = "my-addon.salute",
            Label = "#my_addon.salute",
            Order = 50,
            Command = "salute",
            CanShow = context => !context.TargetPlayer.IsLocalPlayer,
            WorldIcon = "waving_hand"
        } );
    }
}
```

The command receives the target's SteamID unless you set `CommandArguments`.

| Field | What it does in the context menu |
| --- | --- |
| `WorldIcon` | Lists the action there. Leave it out to keep the action in the tab menu only |
| `WorldGroup`, `WorldRange` | The same as `Group` and `Range` below |
| `RequiresText` | Asks for a reason in a dialog first |
| `WorldChatText` | Opens chat with this text already typed, instead of the dialog |

There is no tab menu open at that point, so an action with a `WorldIcon` can't use `context.Panel`.

## 5. Adjust the action

| Field | What it does |
| --- | --- |
| `Command`, `CommandArguments` | Runs a chat command |
| `OnExecute` | Runs code on the client. Ignored when `Command` is set |
| `Prompt` | Asks for an amount of money, some text, or both first |
| `Enabled` | `false` greys the action out. Say what's missing in the label |
| `Group` | Lowest first, with a line between groups. On players, DXRP uses 0, then 5 for police, 10 for staff and 11 for the profile |
| `Range` | How far away it works from. The normal reach if not set |

What the player fills in arrives as a `WorldContextInput`:

```csharp
yield return new WorldContextAction
{
    Label = "#my_addon.donate",
    Icon = "volunteer_activism",
    Prompt = new WorldContextPrompt
    {
        Subject = DisplayName,
        MaxAmount = 5000,
        TextPlaceholder = "#my_addon.donate.note"
    },
    OnExecute = input => DonateHost( input.Amount, input.Text )
};
```

Leave out `MaxAmount` to ask only for text, or `TextPlaceholder` to ask only for an amount. Check both again on the host.

## 6. Test it

- The object is outlined while you hold Alt and point at it.
- The action is missing for players who shouldn't have it.
- It still refuses on the host when the player is too far away, dead or on cooldown.
- A second client sees the right actions, not only the host.

Actions are collected again every 0.25 seconds while something is pointed at, so keep `GetContextActions` cheap.

This is a code-only feature, so it does not need a content entry.
