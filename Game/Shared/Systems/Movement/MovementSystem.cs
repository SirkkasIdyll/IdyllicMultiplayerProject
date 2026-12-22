using System.Collections.Generic;
using Game.Shared.Systems.Visuals;
using Godot;
using Game.Temperance.EntityComponentSystem;
using Game.Temperance.Network;
using Game.Temperance.Network.Client;
using Game.Temperance.Signals;

namespace Game.Shared.Systems.Movement;

[GlobalClass]
public partial class MovementSystem : EntitySystem
{
    [InjectedDependency] private readonly ComponentManager _componentManager = null!;
    [InjectedDependency] private readonly EntityManager _entityManager = null!;
    [InjectedDependency] private readonly EntitySystemManager _entitySystemManager = null!;
    [InjectedDependency] private readonly SignalBus _signalBus = null!;
    
    public override void _Ready()
    {
        base._Ready();

    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
    
        // TODO: TRACK INPUT AT SPECIFIC NETWORK TICK FOR CLIENT CONTROLLED NODE
        // TODO: SOMETHING SOMETHING RECONCILE INCORRECT POSITIONS BUT NOT VISUALS
        _componentManager.GetEntitiesWithComponent<MovementComponent>(out var entities);
        foreach (var entity in entities)
        {
            if (!_componentManager.TryGetComponent<MovementComponent>(entity, out var movementComponent))
                continue;
            
            MoveCharacter((entity, movementComponent));
        }
        
        if (Networking.IsServer() || ENetClient.Instance.ClientControlledEntity == null)
            return;

        var clientEntity = ENetClient.Instance.ClientControlledEntity;
    
        if (!_componentManager.TryGetComponent<MovementComponent>(clientEntity, out var clientMovementComponent))
            return;
        
        var input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        clientMovementComponent.InputDirection = input;
    }

    /// <summary>
    /// An entity has its own position without any physics body at all
    /// And a <see cref="MovementComponent"/> with a physics body that we use to move instead
    /// </summary>
    /// <param name="entity"></param>
    public void MoveCharacter(Entity<MovementComponent> entity)
    {
        var characterBody = entity.Comp.CharacterBody;
        if (characterBody == null)
            return;

        // Movement should always originate from the entity's actual position
        characterBody.GlobalPosition = entity.Owner.GlobalPosition;
        
        characterBody.Velocity = new Vector3
        {
            X = entity.Comp.MovementSpeed * entity.Comp.InputDirection.X,
            Z = entity.Comp.MovementSpeed * entity.Comp.InputDirection.Y
        };

        if (characterBody.Velocity.IsZeroApprox())
            return;
            
        // After movement, we need to sync the parent entity's position with the character body's
        // since it doesn't automatically happen, and the main entity's position is what gets networked
        characterBody.MoveAndSlide();
        entity.Owner.GlobalPosition = characterBody.GlobalPosition;
    }

    /// <summary>
    /// Once you receive the actual position at a specific tick from the server,
    /// re-run all movement from that tick with the now known server position
    /// </summary>
    public void ReplayPredictedMovement(Entity<MovementComponent> entity, Dictionary<uint, Vector2> movementInputHistory, Dictionary<uint, float> movementSpeedHistory)
    {
        // Something is kind of wrong if you don't have both in equal amounts
        if (movementInputHistory.Count != movementSpeedHistory.Count)
            return;
        
        foreach (var (tick, _) in movementInputHistory)
        {
            entity.Comp?.InputDirection = movementInputHistory[tick];
            entity.Comp?.MovementSpeed = movementSpeedHistory[tick];
            MoveCharacter(entity);
        }
    }
}