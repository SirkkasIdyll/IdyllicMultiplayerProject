using System.Collections.Generic;
using System.Globalization;
using Game.Client.Systems.UserInterface;
using Game.Temperance.EntityComponentSystem;
using Godot;
using Game.Temperance.Network.Client;
using Game.Temperance.Signals;

namespace Game.Client.Scenes;

public partial class DebugDisplay : Control
{
	public const string ControlName = "DebugDisplay";
	public const string ScenePath = "res://Client/Scenes/DebugDisplay.tscn";
	public const string DebugOptionName = "FPS";
	
	private readonly SignalBus _signalBus = SignalBus.Instance;
	[Export] private RichTextLabel? _textLabel;
	[Export] private RichTextLabel? _valueLabel;
	private string _selectedDebugOption = "";
	
	public override void _Ready()
	{
		_signalBus.ChangeDebugOption += OnChangeDebugOption;
		_signalBus.UpdateDebugLabel += OnUpdateDebugLabel;
		
		_selectedDebugOption = DebugOptionName;
	}

	public override void _UnhandledKeyInput(InputEvent @event)
	{
		base._UnhandledKeyInput(@event);

		if (!@event.IsActionPressed("show_debug"))
			return;

		if (!EntitySystemManager.Instance.TryGetEntitySystem<UserInterfaceSystem>(out var userInterfaceSystem))
			return;
		
		userInterfaceSystem.ToggleUniqueControlVisibility(ControlName);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var signal = new UpdateDebugLabel(_selectedDebugOption)
		{
			TextLabel = _textLabel,
			ValueLabel = _valueLabel
		};
		_signalBus.EmitUpdateDebugLabel(_selectedDebugOption, ref signal);
	}

	private void OnChangeDebugOption(ref ChangeDebugOption args)
	{
		_selectedDebugOption = args.DebugOption;
	}

	private void OnUpdateDebugLabel(string selectedSystem, ref UpdateDebugLabel args)
	{
		if (selectedSystem != DebugOptionName)
			return;

		args.TextLabel?.Clear();
		args.ValueLabel?.Clear();
		
		args.AppendTextAndValue("FPS:", Engine.GetFramesPerSecond().ToString("N0", CultureInfo.InvariantCulture));
		args.AppendTextAndValue("Ping:", ENetClient.Instance.GetPing().ToString());
		args.AppendTextAndValue("Packet Loss:", ENetClient.Instance.GetPacketLoss().ToString("P"));
	}
}

public partial class ChangeDebugOption : UserSignalArgs
{
	public string DebugOption;
}

public partial class UpdateDebugLabel : UserSignalArgs
{
	public string SelectedSystem;
	public RichTextLabel? TextLabel;
	public RichTextLabel? ValueLabel;

	public UpdateDebugLabel(string selectedSystem)
	{
		SelectedSystem = selectedSystem;
	}

	public void AppendTextAndValue(string text, string value)
	{
		TextLabel?.AppendText(text + "\n");
		ValueLabel?.AppendText(value + "\n");
	}
}