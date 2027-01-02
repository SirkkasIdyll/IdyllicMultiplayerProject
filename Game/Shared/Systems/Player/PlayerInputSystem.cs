using System.Collections.Generic;
using Game.Shared.Systems.Camera;
using Game.Shared.Systems.Movement;
using Game.Temperance.EntityComponentSystem;
using Game.Temperance.Network;
using Game.Temperance.Network.Buffer;
using Game.Temperance.Signals;
using Godot;

namespace Game.Shared.Systems.Player;

/// <summary>
/// 
/// </summary>
[GlobalClass]
public partial class PlayerInputSystem : EntitySystem, INetworkedPlayerInput
{
    [InjectedDependency] private readonly ComponentManager _componentManager = null!;
    [InjectedDependency] private readonly EntityManager _entityManager = null!;
    [InjectedDependency] private readonly EntitySystemManager _entitySystemManager = null!;
    [InjectedDependency] private readonly SignalBus _signalBus = null!;
    
    public Dictionary<uint, Vector2> MovementInputHistory = [];
    public Dictionary<uint, float> MovementSpeedHistory = [];
    public Dictionary<uint, Vector2> CameraInputAngleHistory = [];
    public Dictionary<uint, Vector2> CameraInputPositionHistory = [];
    
    public override void _Ready()
    {
        base._Ready();
    }
    
    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
    }

    public bool TryWriteInput(Entity entity, uint clientTick, ref BufferWriter bufferWriter)
    {
        if (!_componentManager.TryGetComponent<MovementComponent>(entity, out var movementComponent))
            return false;

        if (!_componentManager.TryGetComponent<CameraComponent>(entity, out var cameraComponent))
            return false;
        
        // Write input vector
        bufferWriter.WriteVector2(movementComponent.InputDirection, -1f, 1f, 0.01f);
        MovementInputHistory[clientTick] = movementComponent.InputDirection;
        MovementSpeedHistory[clientTick] = movementComponent.MovementSpeed;
        
        // Write camera angle
        bufferWriter.WriteVector2(cameraComponent.InputAngle, -1f, 1f, 0.01f);
        CameraInputAngleHistory[clientTick] = cameraComponent.InputAngle;
        
        // Write mouse position for camera
        bufferWriter.WriteVector2(cameraComponent.InputPosition, -1f, 1f, 0.01f);
        CameraInputPositionHistory[clientTick] = cameraComponent.InputPosition;
        return true;
    }

    public void ReadInput(Entity entity, ref BufferReader bufferReader)
    {
        // Read user input
        var movementInput = bufferReader.ReadVector2(-1f, 1f, 0.01f);
            
        // Read camera angle
        var cameraInputAngle = bufferReader.ReadVector2(-1f, 1f, 0.01f);
        var cameraInputPosition = bufferReader.ReadVector2(-1f, 1f, 0.01f);

        if (!_componentManager.TryGetComponent<MovementComponent>(entity, out var movementComponent))
            return;
            
        movementComponent.InputDirection = movementInput;

        if (!_componentManager.TryGetComponent<CameraComponent>(entity, out var cameraComponent))
            return;

        cameraComponent.InputAngle = cameraInputAngle;
        cameraComponent.InputPosition = cameraInputPosition;
    }

    public void Reconcile(Entity entity, uint lastKnownClientTick)
    {
        List<uint> ticksToRemove = [];
        foreach (var (tick, _) in MovementInputHistory)
            if (tick <= lastKnownClientTick)
                ticksToRemove.Add(tick);

        foreach (var tick in ticksToRemove)
        {
            MovementInputHistory.Remove(tick);
            MovementSpeedHistory.Remove(tick);
            CameraInputAngleHistory.Remove(tick);
            CameraInputPositionHistory.Remove(tick);
        }
        
        if (_componentManager.TryGetComponent<MovementComponent>(entity, out var movementComponent) && _entitySystemManager.TryGetEntitySystem<MovementSystem>(out var movementSystem)) 
            movementSystem.ReplayPredictedMovement((entity, movementComponent), MovementInputHistory, MovementSpeedHistory);    }
}