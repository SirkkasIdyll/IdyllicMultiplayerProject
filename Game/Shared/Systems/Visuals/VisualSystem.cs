using System.Globalization;
using Game.Client.Scenes;
using Game.Shared.Systems.Camera;
using Game.Temperance.EntityComponentSystem;
using Game.Temperance.Network;
using Game.Temperance.Network.Client;
using Game.Temperance.Signals;
using Godot;

namespace Game.Shared.Systems.Visuals;

/// <summary>
/// Controls various visual elements, at the moment deals with the desynchronization of
/// the visual location/rotation of a sprite versus the actual underlying position/rotation of the parent node
/// </summary>
[GlobalClass]
public partial class VisualSystem : EntitySystem
{
    [InjectedDependency] private readonly ComponentManager _componentManager = null!;
    [InjectedDependency] private readonly EntityManager _entityManager = null!;
    [InjectedDependency] private readonly EntitySystemManager _entitySystemManager = null!;
    [InjectedDependency] private readonly SignalBus _signalBus = null!;
    
    public const string DebugOptionName = "Sprite";
    
    public override void _Ready()
    {
        base._Ready();

        _signalBus.UpdateDebugLabel += OnUpdateDebugLabel;
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
    
        if (Networking.IsServer())
            return;
        
        _componentManager.GetEntitiesWithComponent<SpriteComponent>(out var spriteEntities);
        foreach (var entity in spriteEntities)
        {
            if (!_componentManager.TryGetComponent<SpriteComponent>(entity, out var spriteComponent))
                continue;
            
            OrientSpriteToParentRotation((entity, spriteComponent));
            // TODO: Update the visualGlobalTransform first
            entity.VisualGlobalTransform.Origin =
                entity.VisualGlobalTransform.Origin.Lerp(entity.GlobalTransform.Origin, 0.75f);
            spriteComponent.Sprite3D?.GlobalPosition = entity.VisualGlobalTransform.Origin;
        }
    }
    
    private void OnUpdateDebugLabel(string selectedSystem, ref UpdateDebugLabel args)
    {
        if (selectedSystem != DebugOptionName)
            return;
        
        if (Networking.IsServer() || ENetClient.Instance.ClientControlledEntity == null)
            return;

        var entity = ENetClient.Instance.ClientControlledEntity;

        if (!_componentManager.TryGetComponent<SpriteComponent>(entity, out var spriteComponent))
            return;
        
        var horizontalFacing = spriteComponent.Sprite3D?.FlipH == true ? "left" : "right";
        var verticalFacing = spriteComponent.Sprite3D?.Frame == 0 ? "down" : "up";

        args.TextLabel?.Clear();
        args.ValueLabel?.Clear();
        
        args.AppendTextAndValue("Sprite is facing:", "(" + horizontalFacing + ", " + verticalFacing + ")");
        args.AppendTextAndValue("Sprite basis:", entity.Basis.ToString("0.00"));
        args.AppendTextAndValue("Sprite's quaternion:", entity.Basis.GetRotationQuaternion().ToString("0.00"));
        args.AppendTextAndValue("Sprite's basis angle:", entity.Basis.GetRotationQuaternion().GetAngle().ToString("0.00", CultureInfo.InvariantCulture));
    }
}

public partial class UpdateVisualTransform(Entity entity) : UserSignalArgs
{
    private Entity _entity = entity;
}