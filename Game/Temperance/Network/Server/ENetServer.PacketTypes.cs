namespace Game.Temperance.Network.Server;

public enum ReliableServerPacketType : byte
{
    LateJoinSynchronization = 0,
    EntitySpawns = 1,
    NodeDespawns = 2,
    ComponentAdded = 3,
    ComponentRemoved = 4,
    SynchronizeOnChange = 5,
    ChangeControlledNode = 6,
}

public enum UnreliableServerPacketType : byte
{
    StateUpdates = 0
}