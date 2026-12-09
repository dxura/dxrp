using Dxura.RP.Game;

public sealed class ExampleTipsConfig
{
	public float IntervalSeconds { get; set; } = 300f;
	public List<string> Tips { get; set; } = new List<string>();
}

/// <summary>
/// System content: attached only while a game mode enables the "Tips" entry, which references this class by name.
/// Its config is the entry's BaseConfig merged with the game mode's override, so operators change the tips
/// without touching code. A script can't derive from the generic BaseSystem over its own config
/// type, so it derives from BaseSystem and reads its config when the system is configured.
/// </summary>
public sealed class ExampleTipsSystem : BaseSystem
{
	public ExampleTipsConfig Config { get; private set; } = new ExampleTipsConfig();

	private TimeSince _lastTip;

	protected override void OnSystemConfigured()
	{
		Config = Context.GetConfig<ExampleTipsConfig>();
		Log.Info( $"[Example] Tips: {Config.Tips.Count} tips every {Config.IntervalSeconds}s" );
	}

	protected override void OnUpdate()
	{
		if ( !Networking.IsHost || Config.Tips.Count == 0 || _lastTip < Config.IntervalSeconds )
		{
			return;
		}

		_lastTip = 0;
		var tip = Config.Tips[Game.Random.Int( 0, Config.Tips.Count - 1 )];
		foreach ( var player in GameUtils.Players )
		{
			PlayerExtensions.SendMessage( player, $"Tip: {tip}", MessageType.Generic );
		}
	}
}
