using Dxura.RP.Game;
using Dxura.RP.Game.Addons;

/// <summary>
/// Code-only example: created automatically on the core systems object, no content entry needed.
/// Scripts can't declare a namespace, so every type name carries the addon's name to stay unique.
/// </summary>
[AddonService]
public sealed class ExampleWelcomeService : Component, IGameEvents
{
	protected override void OnStart()
	{
		Log.Info( "[Example] Welcome service started" );
	}

	public void OnPlayerJoined( Player player )
	{
		if ( !player.IsValid() )
		{
			return;
		}

		PlayerExtensions.SendMessage( player, "Welcome! Try /visits, the Example tab, and the Coin Flip phone app.", MessageType.Generic );
	}
}
