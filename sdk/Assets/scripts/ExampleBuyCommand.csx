using Dxura.RP.Game;
using System.Threading.Tasks;

/// <summary>
/// /examplebuy: charges the caller's bank and sends the sales tax to the town treasury.
/// </summary>
public sealed class ExampleBuyCommand : ICommand
{
	private const uint Price = 100;

	public string Command => "examplebuy";
	public string Help => "Pays 100 from your bank; the tax goes to the treasury";

	public bool ExecuteHost( Player caller, string[] args, string raw )
	{
		if ( !caller.IsValid() )
		{
			return false;
		}

		_ = Buy( caller );
		return true;
	}

	private async Task Buy( Player caller )
	{
		if ( !await caller.ChargeHost( Price, "Example purchase", true ) )
		{
			if ( caller.IsValid() )
			{
				PlayerExtensions.ChatError( caller, "Not enough money in your bank." );
			}
			return;
		}

		var town = caller.IsValid() ? caller.Scene.Get<Governance>() : null;
		uint tax = 0;
		if ( Config.Current.Game.GovernanceTaxEnabled && town.IsValid() && caller.IsValid() && !town.IsExemptFromTax( caller ) )
		{
			tax = (uint)(Price * town.TaxRate);
		}

		if ( tax > 0 )
		{
			town.AddToGovernmentBalance( tax );
		}

		if ( caller.IsValid() )
		{
			PlayerExtensions.ChatSuccess( caller, $"Paid {Price} from your bank, {tax} of it to the treasury." );
		}
	}
}
