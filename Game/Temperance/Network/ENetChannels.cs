namespace Game.Temperance.Network;

/// <summary>
/// 0 is used solely for initially connecting to the server
/// 1 is used solely by clients to communicate their input to the server
/// 2 is used solely by the server to communicate constant updates and last-known input ticks to clients
/// 3 is used solely by the server to communicate infrequent updates like spawn/despawns, component field OnChanges, or full world state to late joining users
/// </summary>
public enum ENetChannels : byte
{
    ReliableClient = 0,
    UnreliableClient = 1, 
    ReliableServer = 2,
    UnreliableServer = 3
}