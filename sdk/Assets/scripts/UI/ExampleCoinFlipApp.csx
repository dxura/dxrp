using Dxura.RP.Game.UI;
using Sandbox.UI;

/// <summary>
/// A phone app. The App content entry in example.dxaddon references it by its id, "example.coin-flip".
/// Created each time it's opened and deleted when the user leaves it.
/// </summary>
[PhoneApp( "example.coin-flip", "Coin Flip", "toll", Order = 100, Color = "#ffd60a" )]
public sealed class ExampleCoinFlipApp : PhoneApp
{
	private Label _result;

	public ExampleCoinFlipApp()
	{
		StyleSheet.Load( "/scripts/ui/examplecoinflipapp.csx.scss" );
		AddClass( "coin-flip" );

		_result = AddChild<Label>( "result" );
		_result.Text = "?";

		var flip = AddChild<Panel>( "flip" );
		flip.AddChild<Label>().Text = "Flip";
		flip.AddEventListener( "onclick", () => Flip() );
	}

	private void Flip()
	{
		_result.Text = Game.Random.Int( 0, 1 ) == 0 ? "Heads" : "Tails";
	}
}
