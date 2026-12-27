using System;
using ENet;
using Game.Temperance.Network.Buffer;
using Game.Temperance.Network.Client;
using Game.Temperance.Network.Server;
using Godot;
using Game.Temperance.Signals;
using Environment = System.Environment;

namespace Game.Temperance.Network;

public static class Networking
{
    public static readonly double PhysicsTickLength = (double)1 / Engine.GetPhysicsTicksPerSecond();
    public static readonly TimeSpan PhysicsTickTimeSpan = TimeSpan.FromSeconds(PhysicsTickLength);
    public static readonly double NetworkTickLength = PhysicsTickLength * 2;
    public static readonly TimeSpan NetworkTickTimeSpan = TimeSpan.FromSeconds(NetworkTickLength);
    public const int MaxPacketTypesPerChannel = 15;
    
    public static bool IsServer()
    {
        if (Environment.GetCommandLineArgs().Contains("--server"))
            return true;
        
        if (OS.GetCmdlineUserArgs().Contains("--server"))
            return true;
        
        if (DisplayServer.GetName() == "headless")
            return true;
        
        if (OS.HasFeature("dedicated_server"))
            return true;

        return false;
    }

    public static void ConnectToServer()
    {
        ENetClient.Instance.ToggleConnection(ENetServer.Ip, ENetServer.Port);
    }
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="channel">The channel the packet came from</param>
    /// <param name="peer">The peer who sent the packet</param>
    /// <param name="buffer">The packet</param>
    public static void ProcessPacketFromChannel(ENetChannels channel, Peer peer, byte[] buffer)
    {
        var bufferReader = new BufferReader(buffer);
        var packetType = bufferReader.ReadInt(0, MaxPacketTypesPerChannel);

        if (IsServer())
        {
            var server = ENetServer.Instance;
            switch (channel, packetType)
            {
                case (ENetChannels.ReliableClient, (int)ReliableClientPacketType.ConnectionVerificationAttempt):
                    server.TryClientVerification(peer, ref bufferReader);
                    break;
                case (ENetChannels.UnreliableClient, (int)UnreliableClientPacketType.UserInput):
                    server.ProcessUserInput(peer, ref bufferReader);
                    break;
            }
        }
        else
        {
            var client = ENetClient.Instance;
            switch (channel, packetType)
            {
                case (ENetChannels.ReliableServer, (int)ReliableServerPacketType.LateJoinSynchronization):
                    client.ProcessLateJoinSynchronizationPacket(ref bufferReader);
                    break;
                case (ENetChannels.ReliableServer, (int)ReliableServerPacketType.EntitySpawns):
                    client.ProcessEntitySpawnPacket(ref bufferReader);
                    break;
                case (ENetChannels.ReliableServer, (int)ReliableServerPacketType.NodeDespawns):
                    break;
                case (ENetChannels.ReliableServer, (int)ReliableServerPacketType.ComponentAdded):
                    break;
                case (ENetChannels.ReliableServer, (int)ReliableServerPacketType.ComponentRemoved):
                    break;
                case (ENetChannels.ReliableServer, (int)ReliableServerPacketType.SynchronizeOnChange):
                    break;
                case (ENetChannels.ReliableServer, (int)ReliableServerPacketType.ChangeControlledNode):
                    client.ProcessChangeControlledEntity(ref bufferReader);
                    break;
                case (ENetChannels.UnreliableServer, (int)UnreliableServerPacketType.StateUpdates):
                    client.ProcessStateUpdates(ref bufferReader);
                    break;
            }
        }
    }
}

public class PeerConnectedSignal : UserSignalArgs
{
    private Event NetEvent;
    
    public PeerConnectedSignal(Event netEvent)
    {
        NetEvent = netEvent;
    }
}

public class PeerDisconnectedSignal : UserSignalArgs
{
    private Event NetEvent;
    
    public PeerDisconnectedSignal(Event netEvent)
    {
        NetEvent = netEvent;
    }
}