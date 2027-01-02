using System;
using Game.Temperance.Network.Buffer;

namespace Game.Temperance.Network.Client;

public partial class ENetClient
{
    // public Dictionary<uint, Vector3> PredictedPositionHistory = [];
    private void BroadcastUserInput()
    {
        if (ClientControlledEntity == null)
            return;
        
        // PredictedPositionHistory[_clientTick] = ClientControlledEntity.GlobalPosition;
        
        var buffer = new byte[10000];
        var bufferWriter = new BufferWriter(buffer);
        
        // Write packet type
        bufferWriter.WriteInt((byte)UnreliableClientPacketType.UserInput, 0, Networking.MaxPacketTypesPerChannel);

        // Write client tick
        bufferWriter.StoreOrWrite(_clientTick, sizeof(uint) * 8);
        
        // Write input
        if (_entitySystemManager.NetworkedPlayerInput == null)
            return;
        
        if (!_entitySystemManager.NetworkedPlayerInput.TryWriteInput(ClientControlledEntity, _clientTick, ref bufferWriter))
            return;
        
        bufferWriter.FinalWrite(out var byteIndex);
        Array.Resize(ref buffer, byteIndex);
        Send(ENetChannels.UnreliableClient, buffer);
    }
}