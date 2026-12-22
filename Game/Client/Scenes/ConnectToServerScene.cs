using Game.Client.Systems.UserInterface;
using Game.Temperance.EntityComponentSystem;
using Godot;
using Game.Temperance.Network;

namespace Game.Client.Scenes;

public partial class ConnectToServerScene : Control
{
	public const string ControlName = "ConnectToServer";
	public const string ScenePath = "res://Client/Scenes/ConnectToServerScene.tscn";
	
	[Export] private Button? _connectButton;
	
	// Called when the entity enters the scene tree for the first time.
	public override void _Ready()
	{
		_connectButton?.Pressed += Networking.ConnectToServer;
	}
	
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		base._UnhandledKeyInput(@event);

		if (!@event.IsActionPressed("ui_cancel"))
			return;
			
		if (!EntitySystemManager.Instance.TryGetEntitySystem<UserInterfaceSystem>(out var userInterfaceSystem))
			return;
		
		userInterfaceSystem.ToggleUniqueControlVisibility(ControlName);
	}
}
