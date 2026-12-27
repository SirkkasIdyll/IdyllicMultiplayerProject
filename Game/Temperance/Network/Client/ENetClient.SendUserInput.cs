using System;
using System.Collections.Generic;
using Game.Shared.Systems.Camera;
using Game.Shared.Systems.Movement;
using Game.Temperance.Network.Buffer;
using Game.Temperance.Network.Server;
using Godot;

namespace Game.Temperance.Network.Client;

public partial class ENetClient
{
    // public Dictionary<uint, Vector3> PredictedPositionHistory = [];
    public Dictionary<uint, Vector2> MovementInputHistory = [];
    public Dictionary<uint, float> MovementSpeedHistory = [];
    public Dictionary<uint, Vector2> CameraInputAngleHistory = [];
    public Dictionary<uint, Vector2> CameraInputPositionHistory = [];

    
    private void BroadcastUserInput()
    {
        if (ClientControlledEntity == null)
            return;

        if (!_componentManager.TryGetComponent<MovementComponent>(ClientControlledEntity, out var movementComponent))
            return;

        if (!_componentManager.TryGetComponent<CameraComponent>(ClientControlledEntity, out var cameraComponent))
            return;

        // PredictedPositionHistory[_clientTick] = ClientControlledEntity.GlobalPosition;
        
        var buffer = new byte[10000];
        var bufferWriter = new BufferWriter(buffer);
        
        // Write packet type
        bufferWriter.WriteInt((byte)ReliableServerPacketType.LateJoinSynchronization, 0, Networking.MaxPacketTypesPerChannel);

        // Write client tick
        bufferWriter.StoreOrWrite(_clientTick, sizeof(uint) * 8);

        // Write input vector
        bufferWriter.WriteVector2(movementComponent.InputDirection, -1f, 1f, 0.01f);
        MovementInputHistory[_clientTick] = movementComponent.InputDirection;
        MovementSpeedHistory[_clientTick] = movementComponent.MovementSpeed;
        
        // Write camera angle
        bufferWriter.WriteVector2(cameraComponent.InputAngle, -1f, 1f, 0.01f);
        CameraInputAngleHistory[_clientTick] = cameraComponent.InputAngle;
        
        // Write mouse position for camera
        bufferWriter.WriteVector2(cameraComponent.InputPosition, -1f, 1f, 0.01f);
        CameraInputPositionHistory[_clientTick] = cameraComponent.InputPosition;
        
        bufferWriter.FinalWrite(out var byteIndex);
        Array.Resize(ref buffer, byteIndex);
        Send(ENetChannels.UnreliableClient, buffer);
    }

    private void ReceiveLastKnownTickFromServer(uint clientTick)
    {
        List<uint> ticksToRemove = [];
        foreach (var (tick, _) in MovementInputHistory)
            if (tick < clientTick)
                ticksToRemove.Add(tick);

        foreach (var tick in ticksToRemove)
        {
            MovementInputHistory.Remove(tick);
            MovementSpeedHistory.Remove(tick);
            CameraInputAngleHistory.Remove(tick);
            CameraInputPositionHistory.Remove(tick);
        }
        
        if (ClientControlledEntity != null 
            && _componentManager.TryGetComponent<MovementComponent>(ClientControlledEntity, out var movementComponent)
            && _entitySystemManager.TryGetEntitySystem<MovementSystem>(out var movementSystem)) 
            movementSystem.ReplayPredictedMovement((ClientControlledEntity, movementComponent), MovementInputHistory, MovementSpeedHistory);
    }
}