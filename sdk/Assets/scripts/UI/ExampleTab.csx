using Dxura.RP.Game.UI;
using Sandbox.UI;

/// <summary>Adds the Example page to the tab menu. Providers are discovered automatically.</summary>
public sealed class ExampleTabProvider : ITabMenuSectionProvider
{
	public void RegisterTabMenuSections( TabMenuSectionRegistry registry )
	{
		registry.Register( new TabMenuSectionDefinition
		{
			Id = "example.info",
			Label = "Example",
			Icon = "extension",
			PanelType = typeof( ExampleTab ),
			Order = 70
		} );
	}
}

/// <summary>The Example page. Scripts can't ship Razor, so the panel builds its children in code.</summary>
public sealed class ExampleTab : Panel
{
	public ExampleTab()
	{
		StyleSheet.Load( "/scripts/ui/exampletab.csx.scss" );
		AddClass( "example-tab" );

		AddChild<Label>( "title" ).Text = "Example Addon";
		AddChild<Label>().Text = "This page is added by the SDK's example addon through an ITabMenuSectionProvider.";
		AddChild<Label>().Text = "Try /visits in chat, spawn a Bouncy Ball from the market, or open Coin Flip on your phone.";
	}
}
