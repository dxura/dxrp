using Dxura.RP.Game;
using System.Threading.Tasks;

/// <summary>
/// /visits: a host-handled chat command that keeps a per-player counter in the Store.
/// Found through TypeLibrary, so there's nothing to register.
/// </summary>
public sealed class ExampleVisitsCommand : ICommand
{
	// Prefix Store keys with the addon identifier so they can't collide with another addon's
	private const string Prefix = "example:visits:";

	public string Command => "visits";
	public string Help => "Shows how many times you have used /visits";

	public bool ExecuteHost( Player caller, string[] args, string raw )
	{
		if ( !caller.IsValid() )
		{
			return false;
		}

		_ = Increment( caller );
		return true;
	}

	private async Task Increment( Player caller )
	{
		// The value is plain text: a count needs no JSON
		var key = Prefix + caller.SteamId;
		var stored = await ServerApiClient.GetStore( key );

		var count = 0;
		if ( stored != null )
		{
			int.TryParse( stored, out count );
		}

		count++;
		await ServerApiClient.SetStore( key, count.ToString() );

		// The player may have left while the backend answered
		if ( caller.IsValid() )
		{
			PlayerExtensions.ChatInfo( caller, $"Visit count: {count}" );
		}
	}
}
