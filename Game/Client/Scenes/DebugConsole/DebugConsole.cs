using Game.Client.Systems.UserInterface;
using Game.Shared.Systems.Camera;
using Game.Shared.Systems.Visuals;
using Game.Temperance.EntityComponentSystem;
using Game.Temperance.Signals;
using Godot;

namespace Game.Client.Scenes.DebugConsole;

public partial class DebugConsole : Control
{
	[Export] private VBoxContainer? _consoleContainer;
	[Export] private RichTextLabel? _consoleOutput;
	[Export] private LineEdit? _consoleInput;
	
	public const string ControlName = "DebugConsole";
	public const string ScenePath = "res://Client/Scenes/DebugConsole/DebugConsole.tscn";
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_consoleInput?.TextChanged += OnTextChanged;
		_consoleInput?.TextSubmitted += OnTextSubmitted;
	}

	public override void _ExitTree()
	{
		base._ExitTree();

		_consoleInput?.TextChanged -= OnTextChanged;
		_consoleInput?.TextSubmitted -= OnTextSubmitted;
	}
	
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		base._UnhandledKeyInput(@event);

		if (!@event.IsActionPressed("show_console"))
			return;
			
		if (!EntitySystemManager.Instance.TryGetEntitySystem<UserInterfaceSystem>(out var userInterfaceSystem))
			return;
		
		userInterfaceSystem.ToggleUniqueControlVisibility(ControlName);
		_consoleInput?.GrabFocus();
	}

	private void OnTextChanged(string text)
	{
		var splitText = text.Split(' ');
		if (splitText[0][0] != '/')
			return;
		
		
	}

	private void OnTextSubmitted(string text)
	{
		var splitText = text.Split(' ');
		if (splitText[0][0] != '/')
			return;
		
		_consoleOutput?.AppendText(text + "\n");
		var command = splitText[0].Substring(splitText[0].IndexOf('/') + 1);
		switch (command.ToLowerInvariant())
		{
			case "debug":
				if (EntitySystemManager.Instance.TryGetEntitySystem<UserInterfaceSystem>(out var userInterfaceSystem))
					userInterfaceSystem.SetUniqueControlVisibility(DebugDisplay.ControlName, true);
		
				var signal = new ChangeDebugOption();
				signal.DebugOption = splitText[1] switch
				{
					CameraSystem.DebugOptionName => CameraSystem.DebugOptionName,
					DebugDisplay.DebugOptionName => DebugDisplay.DebugOptionName,
					VisualSystem.DebugOptionName => VisualSystem.DebugOptionName,
					_ => signal.DebugOption
				};
				SignalBus.Instance.EmitChangeDebugOption(ref signal);
				break;
		}
		_consoleInput?.Clear();
	}
}