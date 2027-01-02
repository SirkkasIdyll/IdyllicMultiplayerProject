using System.Collections.Generic;
using ENet;
using Game.Temperance.Network.Buffer;

namespace Game.Temperance.Network.Server;

public partial class ENetServer
{
    private Dictionary<Peer, uint> _lastInputTickFromPeer = [];
    
    public void ProcessUserInput(Peer peer, ref BufferReader bufferReader)
    {
        if (!_entitiesControlledByPeers.Inverse.TryGetValue(peer, out var networkId))
            return;
            
        // Read client tick and store it as the last input tick received from that particular client
        bufferReader.Read(sizeof(uint) * 8, out var clientTick);
        _lastInputTickFromPeer[peer] = clientTick;
        
        if (!_entityManager.EntityNetworkIdDictionary.Inverse.TryGetValue(networkId, out var entity))
            return;
        
        _entitySystemManager.NetworkedPlayerInput?.ReadInput(entity, ref bufferReader);
    }
}