using Game.Temperance.EntityComponentSystem;
using Game.Temperance.Network.Buffer;

namespace Game.Temperance.Network;

/// <summary>
/// An EntitySystem that handles player input on both the client and server-side
/// should implement this interface
/// </summary>
public interface INetworkedPlayerInput
{
    /// <summary>
    /// Run solely on the client-side,
    /// write the current state of your controlled entity to the server
    /// 
    /// The various EntitySystems should be updating <see cref="SynchronizedField"/>s in Components
    /// that only the client sets (use Networking.IsServer() to stop the server)
    /// </summary>
    /// <param name="entity">The entity the client is in control of</param>
    /// <param name="clientTick">The client's internally counted physics tick since connecting to the server</param>
    /// <param name="bufferWriter">Helper class for writing packets efficiently</param>
    /// <returns></returns>
    bool TryWriteInput(Entity entity, uint clientTick, ref BufferWriter bufferWriter);

    /// <summary>
    /// Run solely on the server-side,
    /// read incoming client packets and apply changes to the entity based on what the
    /// client is reporting as it's input in specific components
    /// </summary>
    /// <param name="entity">Entity to be updated with info from the packet</param>
    /// <param name="bufferReader">Helper class for interpreting packets</param>
    void ReadInput(Entity entity, ref BufferReader bufferReader);

    /// <summary>
    /// Run solely on the client-side,
    /// replay relevant system actions based on the real state of the things from the server
    /// instead of the client-predicted state
    /// </summary>
    /// <param name="entity">The entity the client is in control of</param>
    /// <param name="lastKnownClientTick">The latest client tick the server is aware of</param>
    void Reconcile(Entity entity, uint lastKnownClientTick);
}