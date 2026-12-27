namespace Game.Temperance.Network.Client;

public enum ReliableClientPacketType : byte
{
    ConnectionVerificationAttempt = 0, // Used for "authenticating" with the server after making initial connection
}

public enum UnreliableClientPacketType : byte
{
    UserInput = 0, // Constantly sends user input to server to verify predictions with authoritative server
}