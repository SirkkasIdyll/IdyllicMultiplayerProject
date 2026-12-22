using System.Collections.Generic;
using Game.Client.Scenes;
using Game.Client.Scenes.DebugConsole;
using Godot;
using Game.Temperance.EntityComponentSystem;
using Game.Temperance.Signals;

namespace Game.Client.Systems.UserInterface;

[GlobalClass]
public partial class UserInterfaceSystem : EntitySystem
{
    [InjectedDependency] private readonly ComponentManager _componentManager = null!;
    [InjectedDependency] private readonly EntityManager _entityManager = null!;
    [InjectedDependency] private readonly EntitySystemManager _entitySystemManager = null!;
    [InjectedDependency] private readonly SignalBus _signalBus = null!;
    private CanvasLayer _canvasLayer = new();
    private Dictionary<string, Control> _uniqueControls = [];

    public override void _Ready()
    {
        base._Ready();
        
        AddChild(_canvasLayer);
        _signalBus.DependenciesInjectedSignal += OnDependenciesInjected;
    }

    public void SetUniqueControlVisibility(string controlName, bool visible)
    {
        if (!_uniqueControls.TryGetValue(controlName, out var control))
            return;

        control.Visible = visible;
    }

    public void ToggleUniqueControlVisibility(string controlName)
    {
        if (!_uniqueControls.TryGetValue(controlName, out var control))
            return;
        
        control.Visible = !control.Visible;
    }
    
    public bool TryRegisterUniqueControl(string controlName, string pathToPackedScene)
    {
        var control = GD.Load<PackedScene>(pathToPackedScene).InstantiateOrNull<Control>();
        if (control == null)
            return false;
        
        _canvasLayer.AddChild(control);
        _uniqueControls.Add(controlName, control);
        control.Visible = false;
        return true;
    }

    private void OnDependenciesInjected(ref DependenciesInjectedSignal args)
    {
        TryRegisterUniqueControl(DebugConsole.ControlName, DebugConsole.ScenePath);
        TryRegisterUniqueControl(DebugDisplay.ControlName, DebugDisplay.ScenePath);
        TryRegisterUniqueControl(ConnectToServerScene.ControlName, ConnectToServerScene.ScenePath);
    }
}