using ENet;
using Game.Temperance.EntityComponentSystem;
using Game.Temperance.Network;
using Game.Temperance.Network.Server;
using Game.Temperance.Signals;
using Godot;

namespace Game.Shared.Systems.Player;

/// <summary>
/// 
/// </summary>
[GlobalClass]
public partial class PlayerSpawnSystem : EntitySystem
{
    [InjectedDependency] private readonly ComponentManager _componentManager = null!;
    [InjectedDependency] private readonly EntityManager _entityManager = null!;
    [InjectedDependency] private readonly EntitySystemManager _entitySystemManager = null!;
    [InjectedDependency] private readonly SignalBus _signalBus = null!;
    
    public override void _Ready()
    {
        base._Ready();
        _signalBus.PeerVerifiedSignal += OnPeerVerified;
    }
    
    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
    }

    private void OnPeerVerified(Peer peer, ref PeerVerifiedSignal signal)
    {
        // TODO: Replace this later with a proper join -> spawn flow
        var temporaryNetworkId = (ushort)_entityManager.EntityNetworkIdDictionary.Count;
        if (EntityManager.Instance.TrySpawnEntity("TestCharacter", new Vector3(0, 2, 0), temporaryNetworkId, out var entity))
            ENetServer.Instance.GivePeerControlOfEntity(peer, entity);
    }
}